# Eclipsia performance and packages (detail)

**Contents**

- Optimization: 120 FPS target
- Free Unity package layer (approved 2026-12-26)
- Perf triage, shader admission, build-size discipline (selective graft)
- Build speed (pointer)
- Systems batch residuals (2026-12-26 selective merge)
- Unity mobile sustained selective merge (2026-12-26, gaps only)
- Batch 5 gaps: battery/thermal, compression, atlasing (2026-12-26)

Open with `muse.read` before optimization, profiling, build, updater
or Unity package tickets.

## Optimization: 120 FPS target

**Target: 120 FPS render + 60 Hz combat simulation** (Neonyne decision,
2026-12-26; supersedes the earlier 120 Hz simulation target). POCO panel
is 120 Hz, so presentation gets an 8.33 ms frame budget while combat/world
simulation ticks fixed at 60 Hz (dt 16.667 ms, normally every other rendered
frame). Presentation interpolates transforms/shard orbit/VFX between the
previous and current sim states; simulation alone decides hits, cooldowns,
AI, gauges, and telegraph timers. Input is timestamped at touch/poll rate,
buffered 200 ms, and consumed on the next sim tick, so buffering — not a
faster tick — absorbs the ≤16.7 ms quantization. This is the design target,
not a burst number: judge after 15–20 min thermal soak in representative
combat. Dynamic resolution/quality protects the render target; fairness
systems and the 60 Hz sim never degrade.

### Budgets (prove by profiling, not promises)

| Area | Budget |
|---|---:|
| Frame (120 FPS) | 8.33 ms total; aim 6–7 ms cold for thermal headroom |
| Combat tick (60 Hz) | ≤2.5 ms typical, ≤3.5 ms p95; tick frame (tick + render/UI) still inside 8.33 ms |
| Main thread render+UI | ≤4 ms typical inside frame |
| Draw calls combat | ≤100 preferred, ≤120 hard; audit in Unity Profiler/Frame Debugger and on-device frame data |
| Live enemies | ≤6 normal + boss/adds per encounter caps; AI staggered |
| Particles (canonical cap) | ≤300 live normal, **≤500 live absolute worst case incl. ult/boss peak** (supersedes earlier higher peak allowance); ≤~100/emitter, ≤12 additive glows; ambient/weather inside the same cap, first suppressed |
| Telegraph fill coverage | ≤25% screen; damage numbers ≤24 live; afterimages ≤5 |
| GC alloc combat | ~0 B/frame steady state; spikes are bugs |
| Texture memory | per-region/encounter atlases resident only |
| Base APK | ≤150 MB early; region pack ≤50–100 MB; data pack ≤1 MB |

If 120 FPS cannot sustain after soak on a build, that is a gate failure to
fix (resolution/VFX/overdraw), not a silent retarget. Battery saver may use
a divisor cap from the ladder below only as explicit user setting.

### How to hit 8.33 ms

- Unity render pipeline/quality tiers chosen by POCO profiling,
  dynamic resolution as first lever:
  render scale 0.75–0.85 default dynamic (floor ~0.65, ceiling 1.0),
  scale steps 0.05. Render scale scales game view, UI stays native.
  HDR/post/MSAA only where a named effect proves need and the frame
  budget survives; blob/fake shadows default, post minimal (cheap
  bloom/vignette only), 1 camera, 1–2 fullscreen passes max.
- Overdraw is #1 GPU killer: opaque/alpha-clipped pixel sprites, small
  additive sparks, capped glow area, no large soft transparent stacks,
  no fullscreen UI transparency layers. QA overdraw/fill on device and with Unity profiling views where available.
- Atlases by co-use: `atlas_hero_core`, `atlas_hero_ult`, `atlas_enemies_<region>`,
  `atlas_boss_<id>`, `atlas_world_<region>`, `atlas_ui_core`,
  `atlas_vfx_combat`, `atlas_portraits`. Page ≤2048×2048, padding ≥4 px,
  verify identity colours on device; pixel sprites/tiles stay
  uncompressed, mipmaps off for pixel sprites/tiles/UI. Pixel
  crispness: nearest filtering, 48 px/world-unit scale,
  integer scaling, render-scale shimmer test on device per character.
- Sorting layers: canonical list in `isometric-merge.md` (Depth
  sorting and occlusion) — do not restate a second list here.
  Stable depth-band formula with a deterministic tie-breaker;
  debug sorting visualiser mandatory. Rare variants palette/part swaps from
  same atlas, never double memory for 5%.
- Pool everything spawned in combat (shards, forms, sparks, telegraphs,
  damage numbers, pickups, enemies, audio one-shots, UI rows): prewarm at
  load/sanctuary/transition, reset on get, caps = budgets, cull cosmetics
  before gameplay-critical telegraphs/feedback. No scene
  instantiation/freeing, string formatting, node-tree searches, or
  avoidable allocations in tick steady state; cache component references,
  reuse arrays/buffers, and keep hot C# allocation-free.
- CPU: AI staggered by distance, off-screen sleep, steering/path budgets;
  deterministic 2D/isometric hit shapes preferred over physics; no per-enemy
  per-frame physics queries. UI: split static/dynamic Control trees,
  update on change, pool rows, hide inactive panels.
- Streaming: Unity scenes and Addressables/asset-bundle content packs by
  region/chapter/dungeon where needed; saved content-state per
  release for small updates, strict load/unload lifetime, profile
  memory on unload cycles.
- Build/updater: Unity Android export (ARM64, IL2CPP), audit
  shaders/import settings, no duplicate pack assets. Manifest: version,
  versionCode, buildId, pack hashes/sizes, min app version, save compat.
  Order: data/content pack → delta patch → full APK only with explicit
  consent + exact size; never merge "Pack update"/"App update" wording.
  Updater never deletes saves; migration tested from previous public version.

### Dynamic quality / thermal ladder (in order)

1. Render scale −0.05 steps to floor.
2. Cosmetic VFX/particle caps, damage-number frequency.
3. Shadow resolution/distance → blob shadows.
4. Post-processing/bloom.
5. VFX density tier; glow count.
6. FPS cap, panel-divisor ladder only, as last-resort thermal
   protection or explicit battery mode; recover upward when cool,
   log every step: 120 Hz panel 120 → 60 → 40; 90 Hz panel
   90 → 45 → 30; 60 Hz panel 60 → 30. **Never 90 FPS on a 120 Hz
   panel** (non-divisor, uneven presentation). Sim stays 60 Hz at
   every step; interpolation absorbs the render cadence.

Never reduce: 60 Hz sim tick, input polling/timestamping/buffering, interpolation, telegraph clarity/
duration, enemy fairness, hit feedback minimums. Expose settings: quality,
FPS cap, render scale auto/manual, VFX density, damage numbers, shake,
reduce motion, high-contrast telegraphs, left-handed, UI scale.
Menus/sanctuary/dialogue may cap 60 FPS (static UI at 120 wastes heat);
combat/exploration target 120.

### Thermal gate (every playable slice)

Cool device, battery >50%, brightness fixed, Game Turbo state recorded.
Route: sanctuary → exploration → multi-enemy combat → combo/ultimate →
boss → bestiary/tree UI → sanctuary, soak 15–20 min. Record median/p95/worst
frame, tick ms, draw calls, allocations/GC, memory, render scale, quality-ladder steps,
temperature/battery drain. Fail if: sustained <120 FPS target in combat
(after ladder), tick over budget, allocation spikes, unexplained draw calls,
sorting errors, unreadable telegraphs, identity drift, update size over budget.
Change one variable at a time; compare before/after.

## Free Unity package layer (approved 2026-12-26)

- Free only. Official 2D Animation/Sprite/PSD/Aseprite/Pixel Perfect/
  Tilemap+Extras, Input System, Cinemachine, Addressables, and Ink were
  in `Packages/manifest.json` at last check; DOTween 1.3.045 imported
  verbatim from official Demigiant download 2026-12-26
  (`Assets/Plugins/Demigiant/`, gitignored, keep unmodified — licence
  bars distributing modified versions); Virtual Joystick Pack and
  PixelBattleText verified free but pending/blocked on Asset Store
  account download. Better Rule Tiles is paid/skipped; URP
  Flipbook VFX Lite is deferred while the project is Built-in RP.
- Packages are implementation help only: no package owns canon, story
  branching, combat timing/rules, save format, progression, or gates.
  Input System feeds the 200 ms buffer/60 Hz sim; Cinemachine follow
  stays isometric with manual view clamp, no Confiner2D
  (`design-specs.md` Camera follow; side camera parked); Pixel Perfect/camera mapping must be revalidated for 256 PPU world sprites
  presentation and white/light readability; Addressables is for Phase 2/8
  content packs, not a Gate 1A blocker; Ink is dialogue text, while JSON
  quest/encounter packs and flags remain authority unless deliberately
  migrated.
- Pin versions, update `THIRD_PARTY.md`, keep Asset Store restricted
  files out of the public repo/mirror, audit telemetry/ads/IAP/
  permissions/network/native code, measure APK size, and upgrade one
  package at a time with compile/autotest/screenshot/POCO regression.

## Perf triage, shader admission, build-size discipline (selective graft)

> Distilled and rewritten in our own words for Eclipsia from `awesome-gamedev-agent-skills`
> (performance-optimization, shader-programming and unity-build-size skills), commit
> `2edd54a2af7234030770e862b155057df79988be`, Apache-2.0, Copyright 2026 Abhishek Barali and contributors.
> Eclipsia budgets above win on any conflict.

### Triage: CPU-bound or GPU-bound, by measurement

- Turn the symptom into milliseconds: 120 FPS render is an 8.33 ms frame, the 60 Hz sim tick has its own
  budget above. A fixed FPS reading hides change, so record frame time, tick time and p95/p99 slow frames on
  a repeatable worst-case route (multi-enemy combat, ultimate, boss telegraphs), saved as a test scene or
  input trace.
- Profile a release-like Development build with the Profiler attached on the POCO, never the Editor or Deep
  Profile numbers as results. Separate working from waiting: CPU main thread, render thread, GPU frame time
  and present/sync stalls. The slower side sets the rate; fixing the other side changes nothing.
- Diagnostic runs may lift caps/VSync for headroom; restore player settings and verify at the real cap.
  Android defaults to 30 FPS if the target frame rate is unset; set it deliberately.
- Fix the single biggest cost, preferring doing less work (cache, partition, run less often, cull cosmetics)
  over polishing a hot line. Change one variable at a time, re-measure the same route at least three runs,
  and keep or revert on the numbers; a change smaller than run-to-run spread is noise.
- Periodic hitches: inspect `GC.Alloc` call stacks and collector work across the preceding frames, since a
  collection pays for allocations made by many earlier ticks. Steady-state combat stays at ~0 B/frame;
  reusable buffers and pools are the fix. A spike with no collector activity is not a GC problem; look at
  shader first use, streaming or sync.
- Report hardware, build, route, before/after typical and p95 frame time, bottleneck and fix; label
  Editor/headless-only numbers as still needing the POCO soak.

### First-use shader hitch and shader admission

- First use of an effect, enemy or material can hitch while shader variants/pipelines compile, then vanish
  on the second run because the driver cached them. Test cold: fresh install or cleared cache, first cast of
  each skill, first ultimate, first boss telegraph.
- Warm what combat will need during load/sanctuary behind the loading screen: instantiate pooled effects
  once, render each admitted material/variant combination off-screen or hidden, and preload the region's
  atlases. Experimental pipeline-state tracing/warming APIs are not adopted without a ticket, POCO evidence
  and Neonyne's approval.
- Admission rule for any new shader/effect: named gameplay or identity need, fragment cost argued in texture
  samples and screen coverage, POCO frame-time delta measured in the busy route, and a cheaper fallback
  tier. Few samples, prefer `mix`/`step`/`smoothstep`/`clamp` over per-pixel branches, and remember
  `discard`/alpha-test can cost more on tiled mobile GPUs and disables early depth rejection, so keep cutout
  area small.
- Precision: coordinates and time need high precision on mobile or they shimmer and step; wrap time before
  it grows large. Drive scroll and pulse from absolute time, not per-frame accumulators, so 120 Hz
  presentation and 60 Hz sim agree. Check parameter endpoints numerically (dissolve at 0 shows no edge
  colour, at 1 hides all) and give outlines a transparent margin plus atlas UV clamping so neighbours don't
  bleed.
- Compile-check every shader, then inspect in motion on light and dark backgrounds at phone size; a desktop
  capture cannot establish POCO GPU behaviour or pixel readability.

### Build-size discipline, with the pixel exemption

- Pin what is actually limited first (APK download, installed size, region pack, patch size) and record its
  current size as the baseline. Measure what ships from the Build Report: categories say what kind of data
  dominates, the asset list says which files; those sizes are uncompressed and are not the download size, so
  always compare against the limited file itself. Addressables bundle contents are absent from the player
  report; use its own report.
- Cross-check the report against the project: an asset no shipped scene or bundle references costs nothing,
  while everything under `Resources` ships whether loaded or not and `StreamingAssets` is copied byte for
  byte, including stale leftovers.
- Fix the biggest category first, one category at a time, smallest change first, so the next measurement
  shows what each fix bought: audio (Vorbis for music/ambience, ADPCM for short effects, mono where stereo
  adds nothing), oversized non-pixel textures (max size per platform), duplicated pack assets, debug
  folders.
- Pixel exemption: hero/cast sprites, tiles, UI pixel art and telegraph shapes are never shrunk, resampled
  or block-compressed to chase size. New world-space sprites are authored at 256 PPU, point-filtered, uncompressed, no mipmaps
  off, packed in co-use atlases at or under 2048x2048. Size wins come from atlas discipline (only resident
  region/encounter atlases, no duplicate frames, palette/part swaps for variants), audio and pack layout,
  not from degrading pixels.
- Prove it: rebuild into an empty output folder, re-read the report, report before/after as numbers for the
  limited file, then launch the build as players get it, reach gameplay and inspect anything that was
  shrunk.

## Build speed (pointer)

Build wall-clock discipline lives in
`~/workspace/ruinlight-demo/Tools/BUILD_SPEED.md` (missing/deleted — do not block on it; use this file + `unity-6000.3-notes.md`) — formerly read before any
build/package ticket once Neonyne resumes building. In brief: preserve
Gradle/IL2CPP caches (`Library/`, Gradle user home, same exported
project), reuse the Gradle daemon, batch all fixes before one
compile/autotest, one full rebuild per milestone (plus an early
packaging smoke only when packaging changed), screenshot once in one
labelled pass, Unity licence failure falls back to Gradle-direct
packaging of the already-exported project (labelled as not including
post-export changes), pin `GRADLE_USER_HOME=/home/hatch/.gradle` because
root builds otherwise miss `init.gradle` under `/root/.gradle`, and
package offline against `~/workspace/unity-toolchain/local-maven` with
one batched online prefetch only for genuine gaps.

## Systems batch residuals (2026-12-26 selective merge)

Distilled own wording from awesome-gamedev performance-optimization
and audio-design (Apache-2.0, commit 2edd54a); the bulk was already
grafted above.

- Per-asset ceilings beside subsystem budgets: max atlas/texture/
  particle/VFX cost per enemy, boss and region pack, checked at
  import/merge so regressions surface before the thermal route.
- Automated frame-time regression gate: repeatable worst-case route
  reporting typical + p95/p99 ms, failing only on large regressions,
  explicitly unable to prove GPU time, first-use hitches or pacing;
  the POCO soak remains the verdict.
- Pooled objects still cost while idle: pools retain memory, so cap
  by budget and fully disable physics, callbacks, timers and
  coroutines when idle; never pool speculatively without measured
  allocation/destruction cost.
- Cheapening an effect keeps the look: before/after captures at phone
  size in the busy moment, comparing brightest accent, Elyra's
  outline and motion readability — not only ms saved.
- Loudness is measured on a capture, not editor meters (peaks only):
  record a busy combat stretch plus a quiet transition, measure
  integrated loudness/true peak offline (EBU R128-style), target in
  `ui-systems-specs.md` Audio. Anything the agent could not hear is labelled
  as needing Neonyne/device judgement.

## Unity mobile sustained selective merge (2026-12-26, gaps only)

Operational detail behind the already-merged ~65% sustained
headline; budgets, thermal ladder, pooling and POCO gate above
stand. Check current building state in roadmap/status before running.

- Sustained vs cold budget, reconciled: 6-7 ms is a cold/peak
  allowance inside the 8.33 ms refresh; sustained planning
  target is ~5.4 ms CPU+GPU work (65% of 8.33) so the frame
  fits after thermal clock drop. At 60 FPS fallback the same
  rule gives ~10.8 ms sustained, sim tick unchanged. Judge
  work-time, not presented interval (vsync quantises); a missed
  120 Hz refresh presents at 60, so count missed-refresh frames
  beside median/p95/worst. Separate short-burst captures from
  the 15-20 min soak, allow 10-15 min cooldown between device
  captures, test ladder logic with synthetic thermal events,
  not only a hot phone.
- Ladder step must match the bound: render scale only helps a
  GPU-bound frame; if CPU-bound (tick/UI/submission, plausible
  at 1804 renderers pre-SpriteAtlas), skip resolution and cut
  draw submission, UI updates, VFX simulation, AI. Name the
  bound from the soak trace before choosing the step. Editor
  timings are relative evidence only; draw/SetPass counts are
  the stable Editor numbers.
- Audit effective imported format, not Inspector intent: a
  texture the GPU can't sample is CPU-decompressed to RGBA32 at
  load. Android-target import audit with explicit pixel
  whitelist: pixel sprites/tiles/UI/telegraphs are expected
  RGBA32, point-filtered, uncompressed, mips off — audit passes
  those, fails any non-whitelisted RGBA32 or silent ETC2
  fallback. Non-pixel art ASTC (4x4 UI/faces/portraits, 6x6
  default, 8x8 large environment); crunch does nothing on ASTC.
  Lock with import presets/AssetPostprocessor; re-check atlas
  page format once SpriteAtlas lands. Audio buckets likewise:
  mono SFX <=22,050 Hz, ADPCM short clips (<~200 KB), streaming
  only above ~400 KB, WAV sources.
- ANR/backgrounding: nothing heavy in OnApplicationPause — no
  synchronous save flush, no SDK work; checkpoint earlier,
  auto-pause only. Stagger init to after first interactive
  frame/milestones, never first Awake. Main-thread blockage ~5 s
  is the ANR tripwire. On next launch, read/log previous exit
  reason into diagnostics so a backgrounding kill is
  distinguishable from a crash.
- Splash/startup budget: Resources index and first-scene Awake
  run under the splash — keep Resources/ near-empty, boot scene
  minimal, defer Addressables catalogue + first content load
  async after first frame, measure cold-start-to-interactive on
  the POCO as a gated number.
- Reproducible release / keystore: passwords from env vars/
  secret store at build time only — never repo, ProjectSettings
  or GUI-only state; release build fails closed if signing env
  absent, never falls back to debug keystore. Verify the built
  artefact, not settings: Development Build off, not debuggable,
  signer fingerprint matches expected, native symbols included
  from the first upload (Play cannot symbolicate earlier
  crashes). Measure shipped size from the artefact, never
  BuildReport totalSize.
- Version checks vs pinned 6000.3.31f1: verify in the exported
  project, don't assume — Gradle 9.1.0 / AGP 9.0.0 (6000.3.17f1+),
  min API 25, GameActivity default, 16 KB-page-aligned engine
  libs. Explicitly set target API, package id, APK-vs-AAB
  (template defaults are Automatic/APK/placeholder); target API
  36 is a Play requirement from 2026-08-31, re-date-check at
  release and only if Play is chosen. Check every native .so
  for 16 KB alignment (p_align 0x4000). Gradle edits via
  IPostGenerateGradleAndroidProject can go stale under
  incremental builds — clean build after manifest/plugin
  changes. Complements the offline/proxy Gradle fixes, not a
  duplicate.
- Quality-level trap (Built-in RP): a batch Android build can
  report the PC quality level — record/assert active quality
  level + build target in every audit/capture, exclude PC tiers
  from Android. URP advice that does NOT apply on Built-in RP:
  Depth Priming, Native RenderPass, Store Actions, per-tier URP
  assets, URP HDR settings — do not import URP to obtain them.
  Transferable only: no depth/opaque passes unless sampled, soft
  shadows off/blob shadows, one camera (each extra enabled
  camera can cost ~1 ms CPU on low-end mobile), HDR/post off
  unless a named effect proves need. Adaptive Performance not
  adopted without a ticket; custom ladder stands.
- Reject: store/IAP/ads/double-charge machinery, Scenario
  MCP/install/scripts, iOS/Xcode, Device Simulator as proof
  (POCO gate governs), safe-area/touch detail already held.

## Batch 5 gaps: battery/thermal, compression, atlasing (2026-12-26)

Own wording, gaps only; sustained budget, thermal ladder/gate,
effective-format audit and pixel exemption above stand.

- **Refresh-rate arithmetic before battery claims:** a target rate
  that does not divide the panel refresh presents unevenly; caps
  follow the canonical panel-divisor ladder above (120 Hz POCO:
  120/60/40, never 90 — verify presented cadence on device),
  enable Optimized Frame
  Pacing on Android, and record presented cadence, not just
  `targetFrameRate`. Menus/dialogue/bestiary: lower cap or
  on-demand rendering while input stays responsive; restore full
  rate before combat/exploration and prove the restore in the route.
  Never change screen brightness for the player.
- **Battery is a route measurement:** report drain per 15–20 min
  soak route at fixed brightness/refresh alongside frame data;
  a cooler ladder step that costs telegraph clarity is a fail, and
  backgrounded/paused states must stop render/sim work (checkpoint
  earlier, nothing heavy on pause — ANR rule above).
- **Adaptive Performance is a sensor candidate, not a policy:**
  Unity 6.3 core feature with Android providers; adoption needs its
  own ticket proving its thermal signals beat the custom ladder's
  synthetic-event tests on the POCO. Until then, do not add the
  package or let it fight the ladder.
- **Compress once, at the atlas:** source sprites keep the pixel
  whitelist; non-pixel pages take their ASTC format on the atlas,
  not per-sprite double compression. Audit atlas occupancy and
  resident-but-unused sprites (analyzer-style report): low occupancy
  or many unused residents = regroup by co-use, not bigger pages.
  Variant (lower-res) atlases only for a named lower tier, never
  as a silent POCO downgrade.
- **Packing settings are pixel risks:** rotation and tight packing
  can break whole-pixel alignment/pivots and alpha dilation can
  fringe outlines — default off for pixel pages unless a capture
  at native size on light/dark proves no bleed, shimmer or pivot
  shift. Padding ≥4 px stands; Read/Write off unless script reads
  pixels. Include-in-build and late-bound atlas requests are
  checked in the player, not assumed from the Editor.
- Reject: 30 FPS battery defaults, iOS/PVRTC tables, URP-only
  settings, draw-call promises from atlasing alone (atlases cut
  texture binds; batches/SetPass judged by measurement).


## Graphics API, target API 36, low memory, Addressables updates, manifest, pooling/profiling (final-gap/plugin/top-shortlist fold 2026-12-26)

Nothing here alone authorises a build, package, SDK or migration.
Unapproved plugin packages (UniTask/VContainer/Wwise/Sentry/
Animancer/FlowCanvas/MemoryPack/PrimeTween/Behavior Designer/GAS)
need tool-evaluation ticket + Neonyne go, free-only; paid ones out.

### Vulkan/GLES decision (record, don't inherit)
- Record in build checklist: Vulkan first, OpenGL ES 3 fallback,
  Auto Graphics API off. Verify what pinned 6000.3.31f1 project
  actually ships before claiming either. Both APIs = larger build +
  shader variants each; budget build size, warm variants/PSOs per
  API (GLES-warmed proves nothing about Vulkan first-cast hitch).
- vkQuality plugin (device/GPU/driver check, forces GLES Android ≤9
  or no Vulkan 1.1) is candidate ticket only — native plugin +
  launch-path + licence check need Neonyne go.
- Acceptance: POCO soak on API POCO actually selects (log
  `SystemInfo.graphicsDeviceType`), plus one forced-GLES run; frame
  p95, missed-refresh, first-ultimate hitch compared. Silent fallback
  reported as GLES evidence, not Vulkan.
- Built-in RP deprecated-but-supported through Unity 6.7 LTS: stays
  Built-in, no URP migration without Neonyne; editor pin + pipeline
  share end-of-life window, so upgrade past 6.7 LTS is automatically
  a pipeline-migration ticket, never patch bump. Prefer pipeline-
  neutral new tech (data/sim/Addressables/input).
- Perf residuals: declared PPU tier (48 / HD 128), Point, uncompressed pixel pages (ASTC
  non-pixel only), whole-pixel foot pivot, judge shimmer in motion,
  A/B pixel-snap vs 120 FPS interpolation; 2D lights split batches
  by sorting layers (few layers, cost by fill); name bound first,
  device verdict, 0 B/frame GC, hitch markers, shader warmup, one
  camera; EnhancedTouch, safe-area, ANR/startup budget. Reject
  MCP/platformer/IAP/ads/iOS, GPU Resident Drawer default. Profiling
  markers/FrameTiming/memory diff, ReadWrite off, `.material` ban.
  Unresolved conflicts flagged (UI PPU, landscape match, headroom):
  existing Eclipsia wins until tested — values unchanged here.

### Target API 36 behaviour (re-date-check at release)
- Edge-to-edge mandatory (opt-out removed): proof every screen
  landscape with cutout + gesture bar (dialogue/pause/save slots,
  not just HUD) behind safe-area anchors.
- Predictive back default: `onBackPressed` not called, `KEYCODE_BACK`
  not dispatched targeting API 36 on Android 16 — re-prove "Back
  escapes menus" via Input System on Android 16 device/emulator;
  manifest opt-out (`enableOnBackInvokedCallback=false`) is expiring
  bridge, not fix.
- Large screens: orientation/resizability locks ignored ≥600 dp
  smallest-width, games exempt via `android:appCategory` — verify
  merged manifest declares it; still screenshot tablet/foldable aspect.

### Low memory + runtime-object ownership
- Subscribe once `Application.lowMemory`; pre-written shed order:
  distant-cell decoration → cached portraits/bestiary art → pooled
  cosmetic VFX → non-resident atlases. Never telegraphs, hero/enemy
  atlases, save data. Checkpoint first if safe boundary near.
- `Resources.UnloadUnusedAssets()` is a hitch: sanctuary/loading
  boundaries only, never combat or in callback mid-frame; queue for
  next safe boundary, log it ran.
- Runtime Unity objects manual memory: every `new Mesh/Material/
  Texture2D/RenderTexture` (and `renderer.material` copies) named
  owner + `Destroy` on pool/scene teardown; managed GC won't free
  native side. Addressables handle ledger in QA builds (load site,
  address, release site); non-zero after cell eviction = leak.
- Incremental GC measured decision only: enable if POCO traces show
  collection pauses despite zero-alloc combat; record before/after p95.

### Addressables content updates + distribution authority
- Archive `addressables_content_state.bin` with every player build
  reaching anyone, tagged version/versionCode (joins symbols/mapping
  per-release archive); losing it makes every fix a full package update.
- Group by change frequency: static (cannot-change, few large,
  in-package) vs dynamic (can-change, small, remote); pack mode is
  update-size decision, belongs in two-version updater test.
- Remote catalog path effectively immutable once shipped: version per
  client version, keep previous catalog+bundles for rollback-by-
  pointer, hashed bundle names vs CDN stale cache; rollback rehearsed.
- Addressables Analyze duplicated deps pre-release; remote content
  only code/shaders already in shipped player; test updates against
  actual release build, never Editor session.
- One distribution authority per channel: Play Asset Delivery
  (AAB packs, base ~200 MB — re-verify) only on Play route;
  GitHub/APK route can't use it; custom updater (data pack → delta →
  full APK) is third model. Pick before group layout hardens; never
  PAD + custom updater for same content.

### Manifest / IPC surface (audit merged artefact, not source XML)
- Allow-list exported components: explicit `android:exported`,
  `false` unless intended (launcher usual only `true`); new exported
  component from plugin = finding until justified in writing.
- Deep links/share intents if added: parameters untrusted — validate
  scheme/host/path, typed ID parse, never file path/reflection from
  URI segment, never forward received Intent; malformed → safe screen.
- Save export/import narrowest route: SAF picker preferred;
  FileProvider path limited to export subdir, read grant only,
  revoked after transfer; never share save directory.
- No WebView default (adding = security ticket); `PendingIntent`s
  immutable unless mutation proven; cleartext off, HTTPS endpoints
  with privacy inventory updated same change. Backup/data-extraction
  rules explicit: include saves+settings, exclude caches/device IDs/
  tokens, verified in artefact.

### Object pooling + profiler/frame-timing evidence
- Pool combat-frequency spawns (projectiles/shard VFX, damage
  numbers, telegraph decals, audio one-shots, enemy shells);
  Instantiate/Destroy in 60 Hz sim path is a hitch. Built-in
  `UnityEngine.Pool.ObjectPool<T>`, collectionCheck on in dev,
  prewarm at sanctuary/region load to encounter budget (≤6 enemies,
  ≤3 telegraphs), cap max, destroy overflow; pools counted in memory.
- Reset contract on release: clear status/timers/target refs/event
  subscriptions/velocity/scale/alpha — indistinguishable from fresh;
  spawn→release→spawn state-equality fixture. Collection pools for
  per-tick queries: get/clear/release, never retain across ticks.
- Static readonly `ProfilerMarker` per hot system (combat tick,
  enemy loop, streaming residency, HUD), `Auto()` scope; marker
  names stable IDs (rename breaks cross-build comparison).
- `FrameTimingManager` device evidence: CPU main/render + GPU +
  present-wait separately (present-wait high = vsync/thermal, not
  code); p50/p95/worst not averages vs 120 FPS/60 Hz budgets;
  feature-check first, absent timings "unproven" never zero. Hitch
  census frames over 2× budget with worst-frame stamp, separate from
  FPS verdict runs (capture perturbs thermals).
- Rejected: URP/HDRP/SRP-Batcher/Shader-Graph perf claims, player-data
  SDKs, vkQuality/PAD without tickets, installers/MCP/editor-control,
  pentest tooling as workflow, Play Integrity/anti-cheat/obfuscation
  theatre offline single-player, iOS material, 30 FPS defaults.
