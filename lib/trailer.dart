import 'dart:async';

import 'package:connectivity_plus/connectivity_plus.dart';
import 'package:flutter/material.dart';
import 'package:media_kit/media_kit.dart';
import 'package:media_kit_video/media_kit_video.dart';

import 'api.dart';
import 'nav.dart';
import 'theme_music.dart';
import 'widgets.dart';

const kTrailerModes = {'on': 'Açık', 'wifi': 'Sadece Wi-Fi', 'off': 'Kapalı'};

/// Detay sayfasının üst görseli; sunucuda yerel fragman varsa (Poyraz Tema → trailers/)
/// 2 sn sonra Netflix gibi sessiz oynatır. Görünmezken, oynatıcı açıkken ve arka planda durur.
class TrailerBackdrop extends StatefulWidget {
  final String itemId;
  final String? trailerId;
  final Widget image;
  final double height;
  final EdgeInsets buttonPad;
  const TrailerBackdrop({super.key, required this.itemId, required this.trailerId, required this.image, required this.height, this.buttonPad = const EdgeInsets.all(14)});
  @override
  State<TrailerBackdrop> createState() => _TrailerBackdropState();
}

class _TrailerBackdropState extends State<TrailerBackdrop> with WidgetsBindingObserver {
  Player? player;
  VideoController? vc;
  Timer? wait;
  bool shown = false, ended = false, muted = true, active = true;
  ScrollPosition? pos;
  StreamSubscription? sub;

  @override
  void initState() {
    super.initState();
    WidgetsBinding.instance.addObserver(this);
    playerOpen.addListener(_sync);
    _schedule();
  }

  @override
  void didUpdateWidget(TrailerBackdrop old) {
    super.didUpdateWidget(old);
    if (old.trailerId != widget.trailerId && player == null) _schedule();
  }

  @override
  void didChangeDependencies() {
    super.didChangeDependencies();
    final p = Scrollable.maybeOf(context)?.position;
    if (p != pos) {
      pos?.removeListener(_sync);
      pos = p?..addListener(_sync);
    }
    _sync();
  }

  bool get _visible {
    if (!mounted || playerOpen.value || !TickerMode.of(context)) return false;
    if (!(ModalRoute.of(context)?.isCurrent ?? true)) return false;
    final px = pos?.hasPixels == true ? pos!.pixels : 0.0;
    return px < widget.height * .6;
  }

  void _sync() {
    final v = _visible && active;
    final p = player;
    if (p == null) return;
    if (v && !ended && !p.state.playing) {
      p.play();
    } else if (!v && p.state.playing) {
      p.pause();
    }
  }

  @override
  void didChangeAppLifecycleState(AppLifecycleState s) {
    active = s == AppLifecycleState.resumed;
    _sync();
  }

  Future<bool> _allowed() async {
    final m = Api.I.trailerMode;
    if (m == 'off') return false;
    if (m == 'on') return true;
    try {
      final c = await Connectivity().checkConnectivity();
      return c.contains(ConnectivityResult.wifi) || c.contains(ConnectivityResult.ethernet);
    } catch (_) {
      return false;
    }
  }

  void _schedule() {
    wait?.cancel();
    if (widget.trailerId == null) return;
    wait = Timer(const Duration(seconds: 2), _start);
  }

  Future<void> _start() async {
    if (!mounted || player != null || widget.trailerId == null || !await _allowed() || !mounted) return;
    if (!_visible) {
      // görünür olunca tekrar dene
      wait = Timer(const Duration(seconds: 2), _start);
      return;
    }
    final api = Api.I;
    final p = Player(configuration: const PlayerConfiguration(bufferSize: 8 * 1024 * 1024, title: ''));
    final c = VideoController(p, configuration: const VideoControllerConfiguration(enableHardwareAcceleration: true));
    player = p;
    vc = c;
    await p.setVolume(0);
    sub = p.stream.completed.listen((done) {
      if (done && mounted) {
        setState(() {
          shown = false;
          ended = true;
        });
      }
    });
    await p.open(Media('${api.url}/Videos/${widget.trailerId}/stream?static=true&ApiKey=${api.token}'));
    try {
      await c.waitUntilFirstFrameRendered.timeout(const Duration(seconds: 15));
    } catch (_) {
      return;
    }
    if (!mounted) return;
    setState(() => shown = true);
    _sync();
  }

  void _toggleMute() {
    final p = player;
    if (p == null) return;
    if (ended) {
      setState(() {
        ended = false;
        shown = true;
      });
      p.seek(Duration.zero);
      p.play();
      return;
    }
    setState(() => muted = !muted);
    p.setVolume(muted ? 0 : 100);
    // fragmanın sesi açılınca tema müziği sussun
    if (!muted) ThemeMusic.I.stop(ifOwner: widget.itemId);
  }

  @override
  void dispose() {
    wait?.cancel();
    sub?.cancel();
    pos?.removeListener(_sync);
    playerOpen.removeListener(_sync);
    WidgetsBinding.instance.removeObserver(this);
    player?.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final c = vc;
    return Stack(fit: StackFit.expand, children: [
      widget.image,
      if (c != null)
        AnimatedOpacity(
          opacity: shown ? 1 : 0,
          duration: const Duration(milliseconds: 700),
          curve: Curves.easeOut,
          child: IgnorePointer(
            child: Video(controller: c, controls: NoVideoControls, fit: BoxFit.cover, fill: Colors.transparent),
          ),
        ),
      if (c != null && (shown || ended))
        Align(
          alignment: Alignment.bottomRight,
          child: Padding(
            padding: widget.buttonPad,
            child: GlassIcon(
              ended ? Icons.replay_rounded : (muted ? Icons.volume_off_rounded : Icons.volume_up_rounded),
              size: 34,
              tooltip: ended ? 'Fragmanı yeniden oynat' : (muted ? 'Fragmanın sesini aç' : 'Fragmanın sesini kapat'),
              onTap: _toggleMute,
            ),
          ),
        ),
    ]);
  }
}

/// Yerel fragmanlardan ilki (Poyraz Tema'nın indirdiği ya da elle konmuş)
String? pickTrailer(List<J> local) => local.isEmpty ? null : '${local.first['Id']}';
