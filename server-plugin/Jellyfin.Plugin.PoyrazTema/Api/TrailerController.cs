using MediaBrowser.Controller.Library;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Jellyfin.Plugin.PoyrazTema.Api;

/// <summary>Fragman durumu, fragmanı olmayanlar, hemen arama ve elle bağlantı (yalnızca yönetici).</summary>
[ApiController]
[Route("PoyrazTema/Trailers")]
[Authorize(Policy = "RequiresElevation")]
public class TrailerController : ControllerBase
{
    private readonly ILibraryManager _library;
    private readonly ThemeFinder _finder;

    public TrailerController(ILibraryManager library, ThemeFinder finder)
    {
        _library = library;
        _finder = finder;
    }

    [HttpGet("Status")]
    public ActionResult<IEnumerable<ThemeRecord>> Status()
    {
        return Ok(TrailerStore.Load().Values.OrderByDescending(r => r.When));
    }

    [HttpGet("Missing")]
    public ActionResult Missing([FromQuery] string? q)
    {
        var store = TrailerStore.Load();
        var all = FindTrailersTask.Missing(_library, Plugin.Instance!.Configuration);
        var list = all
            .Where(i => string.IsNullOrWhiteSpace(q)
                || i.Name.Contains(q.Trim(), StringComparison.CurrentCultureIgnoreCase)
                || (i.OriginalTitle ?? string.Empty).Contains(q.Trim(), StringComparison.CurrentCultureIgnoreCase))
            .OrderByDescending(i => i.DateCreated)
            .Take(150)
            .Select(i =>
            {
                store.TryGetValue(i.Id.ToString("N"), out var r);
                var dir = FindThemesTask.FolderFor(i, out var why);
                return new
                {
                    ItemId = i.Id.ToString("N"),
                    i.Name,
                    Year = i.ProductionYear,
                    Type = i is MediaBrowser.Controller.Entities.TV.Series ? "Dizi" : "Film",
                    Status = dir == null ? "skipped" : (r?.Status ?? "waiting"),
                    Message = dir == null ? why : r?.Message,
                    Folder = dir ?? (i is MediaBrowser.Controller.Entities.TV.Series ? i.Path : i.ContainingFolderPath),
                };
            });
        var skipped = all.Count(i => FindThemesTask.FolderFor(i, out _) == null);
        return Ok(new { Total = all.Count - skipped, Skipped = skipped, Items = list });
    }

    /// <summary>Tek bir yapımın fragmanını hemen bul ve indir.</summary>
    [HttpPost("Find")]
    public async Task<ActionResult<ThemeRecord>> Find([FromQuery] string itemId, CancellationToken ct)
    {
        if (!Guid.TryParse(itemId, out var id))
        {
            return BadRequest("itemId gerekli.");
        }

        var item = _library.GetItemById(id);
        if (item == null)
        {
            return NotFound();
        }

        var dir = FindThemesTask.FolderFor(item, out var why);
        if (dir == null)
        {
            return BadRequest(why ?? "Klasör bulunamadı.");
        }

        ThemeRecord rec;
        try
        {
            var pick = await FindTrailersTask.PickAsync(_finder, item, ct).ConfigureAwait(false);
            if (pick == null)
            {
                rec = FindThemesTask.Rec(item, "notfound", null, null, "Uygun fragman bulunamadı. Bağlantıyı elle verebilirsin.");
            }
            else
            {
                await _finder.DownloadTrailerAsync(pick.Value.Url, dir, Plugin.Instance!.Configuration.TrailerHeight, ct).ConfigureAwait(false);
                rec = FindThemesTask.Rec(item, "found", pick.Value.Url, pick.Value.Title, null);
                _library.QueueLibraryScan();
            }
        }
        catch (Exception e)
        {
            rec = FindThemesTask.Rec(item, "error", null, null, e.Message);
        }

        TrailerStore.Put(rec);
        return Ok(rec);
    }

    /// <summary>Verilen YouTube bağlantısını fragman olarak indirir (eskisinin yerine).</summary>
    [HttpPost("Set")]
    public async Task<ActionResult> Set([FromQuery] string itemId, [FromQuery] string url, CancellationToken ct)
    {
        if (!Guid.TryParse(itemId, out var id) || string.IsNullOrWhiteSpace(url))
        {
            return BadRequest("itemId ve url gerekli.");
        }

        var item = _library.GetItemById(id);
        if (item == null)
        {
            return NotFound();
        }

        var dir = FindThemesTask.FolderFor(item, out var why);
        if (dir == null)
        {
            return BadRequest(why ?? "Klasör bulunamadı.");
        }

        try
        {
            var old = Path.Combine(dir, "trailers", "trailer.mp4");
            if (System.IO.File.Exists(old))
            {
                System.IO.File.Delete(old);
            }

            await _finder.DownloadTrailerAsync(url.Trim(), dir, Plugin.Instance!.Configuration.TrailerHeight, ct).ConfigureAwait(false);
            TrailerStore.Put(FindThemesTask.Rec(item, "manual", url.Trim(), null, null));
            _library.QueueLibraryScan();
            return Ok();
        }
        catch (Exception e)
        {
            TrailerStore.Put(FindThemesTask.Rec(item, "error", url.Trim(), null, e.Message));
            return BadRequest(e.Message);
        }
    }

    [HttpPost("Retry")]
    public ActionResult Retry([FromQuery] string itemId)
    {
        var d = TrailerStore.Load();
        d.Remove(itemId);
        TrailerStore.Save(d);
        return Ok();
    }
}
