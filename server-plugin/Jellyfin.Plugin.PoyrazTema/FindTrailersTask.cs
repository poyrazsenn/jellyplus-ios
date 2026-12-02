using Jellyfin.Data.Enums;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Model.Tasks;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.PoyrazTema;

/// <summary>Pano → Zamanlanmış Görevler: "Eksik fragmanları indir" (her gece 04:00, ayarlarda açıksa).</summary>
public class FindTrailersTask : IScheduledTask
{
    private readonly ILibraryManager _library;
    private readonly ThemeFinder _finder;
    private readonly ILogger<FindTrailersTask> _log;

    public FindTrailersTask(ILibraryManager library, ThemeFinder finder, ILogger<FindTrailersTask> log)
    {
        _library = library;
        _finder = finder;
        _log = log;
    }

    public string Name => "Eksik fragmanları indir";

    public string Key => "PoyrazTemaTrailers";

    public string Description => "Fragmanı olmayan film ve dizilerin fragmanını trailers/ klasörüne indirir (Poyraz Player detay sayfasında oynatır).";

    public string Category => "Poyraz Tema";

    public IEnumerable<TaskTriggerInfo> GetDefaultTriggers()
    {
        return new[]
        {
            new TaskTriggerInfo { Type = TaskTriggerInfoType.DailyTrigger, TimeOfDayTicks = TimeSpan.FromHours(4).Ticks },
        };
    }

    public static bool HasTrailer(string dir)
    {
        var t = Path.Combine(dir, "trailers");
        if (Directory.Exists(t) && Directory.EnumerateFiles(t).Any())
        {
            return true;
        }

        return Directory.EnumerateFiles(dir).Any(f =>
        {
            var n = Path.GetFileNameWithoutExtension(f).ToLowerInvariant();
            return n == "trailer" || n.EndsWith("-trailer", StringComparison.Ordinal) || n.EndsWith(".trailer", StringComparison.Ordinal);
        });
    }

    /// <summary>Fragmanı olmayan yapımlar (kendi klasöründe olmayan filmler de "atlandı" olarak).</summary>
    public static List<BaseItem> Missing(ILibraryManager library, Configuration.PluginConfiguration cfg)
    {
        var kinds = new List<BaseItemKind>();
        if (cfg.Movies)
        {
            kinds.Add(BaseItemKind.Movie);
        }

        if (cfg.Series)
        {
            kinds.Add(BaseItemKind.Series);
        }

        if (kinds.Count == 0)
        {
            return new();
        }

        return library.GetItemList(new InternalItemsQuery { IncludeItemTypes = kinds.ToArray(), IsVirtualItem = false, Recursive = true })
            .Where(i =>
            {
                var d = FindThemesTask.FolderFor(i, out var why);
                return (d != null && !HasTrailer(d)) || (d == null && why != null);
            })
            .ToList();
    }

    public async Task ExecuteAsync(IProgress<double> progress, CancellationToken cancellationToken)
    {
        var cfg = Plugin.Instance!.Configuration;
        if (!cfg.Trailers)
        {
            _log.LogInformation("Poyraz Tema: fragman indirme kapalı (eklenti ayarlarından açılabilir)");
            return;
        }

        var kinds = new List<BaseItemKind>();
        if (cfg.Movies)
        {
            kinds.Add(BaseItemKind.Movie);
        }

        if (cfg.Series)
        {
            kinds.Add(BaseItemKind.Series);
        }

        if (kinds.Count == 0)
        {
            return;
        }

        await _finder.EnsureToolAsync(cancellationToken).ConfigureAwait(false);
        var store = TrailerStore.Load();
        var todo = new List<(BaseItem Item, string Dir)>();
        foreach (var item in _library.GetItemList(new InternalItemsQuery { IncludeItemTypes = kinds.ToArray(), IsVirtualItem = false, Recursive = true }))
        {
            var dir = FindThemesTask.FolderFor(item, out _);
            if (dir == null || HasTrailer(dir))
            {
                continue;
            }

            if (store.TryGetValue(item.Id.ToString("N"), out var r) && r.Status != "found"
                && DateTime.UtcNow - r.When < TimeSpan.FromDays(Math.Max(1, cfg.RetryDays)))
            {
                continue;
            }

            todo.Add((item, dir));
        }

        todo = todo.OrderByDescending(t => t.Item.DateCreated).Take(Math.Max(1, cfg.TrailerMaxPerRun)).ToList();
        _log.LogInformation("Poyraz Tema: {Count} yapım için fragman aranacak", todo.Count);
        var got = 0;
        for (var i = 0; i < todo.Count; i++)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var (item, dir) = todo[i];
            try
            {
                var pick = await PickAsync(_finder, item, cancellationToken).ConfigureAwait(false);
                if (pick == null)
                {
                    TrailerStore.Put(FindThemesTask.Rec(item, "notfound", null, null, "Uygun fragman bulunamadı."));
                }
                else
                {
                    await _finder.DownloadTrailerAsync(pick.Value.Url, dir, cfg.TrailerHeight, cancellationToken).ConfigureAwait(false);
                    TrailerStore.Put(FindThemesTask.Rec(item, "found", pick.Value.Url, pick.Value.Title, null));
                    got++;
                    _log.LogInformation("Poyraz Tema: {Name} fragmanı indirildi", item.Name);
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception e)
            {
                _log.LogWarning(e, "Poyraz Tema: {Name} fragmanı alınamadı", item.Name);
                TrailerStore.Put(FindThemesTask.Rec(item, "error", null, null, e.Message));
            }

            progress.Report((i + 1) * 100.0 / todo.Count);
            await Task.Delay(TimeSpan.FromSeconds(3), cancellationToken).ConfigureAwait(false);
        }

        if (got > 0)
        {
            _library.QueueLibraryScan();
        }
    }

    /// <summary>Önce metadata'daki (TMDB) YouTube fragmanı, yoksa YouTube araması.</summary>
    public static async Task<(string Url, string? Title)?> PickAsync(ThemeFinder finder, BaseItem item, CancellationToken ct)
    {
        var remote = item.RemoteTrailers?
            .Select(t => t.Url)
            .FirstOrDefault(u => !string.IsNullOrEmpty(u) && (u.Contains("youtube.com", StringComparison.OrdinalIgnoreCase) || u.Contains("youtu.be", StringComparison.OrdinalIgnoreCase)));
        if (remote != null)
        {
            return (remote, "TMDB fragmanı");
        }

        var names = new List<string> { item.Name };
        if (!string.IsNullOrWhiteSpace(item.OriginalTitle) && !string.Equals(item.OriginalTitle, item.Name, StringComparison.OrdinalIgnoreCase))
        {
            names.Insert(0, item.OriginalTitle);
        }

        var year = item.ProductionYear;
        var isSeries = item is MediaBrowser.Controller.Entities.TV.Series;
        Candidate? best = null;
        double bestScore = 0;
        foreach (var q in new[] { $"{names[0]} {year} official trailer", $"{item.Name} {(isSeries ? "dizi" : "film")} fragman" })
        {
            foreach (var c in await finder.SearchAsync(q, 6, ct).ConfigureAwait(false))
            {
                var s = ThemeFinder.ScoreTrailer(c, names, year);
                if (s > bestScore)
                {
                    bestScore = s;
                    best = c;
                }
            }

            if (bestScore >= 75)
            {
                break;
            }
        }

        return bestScore >= 60 && best != null ? (best.Url, best.Title) : null;
    }
}
