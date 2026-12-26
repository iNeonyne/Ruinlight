# Eclipsia performance budgets — open world, pooling, streaming safeguards

Status: **budgets + audit + pooling infrastructure, now wired into
bootstrap/streaming loader (performance-wiring ticket 2026-12-26).
Placeholder greybox, not production, not a POCO result.** No FPS/thermal number in this
document is measured on device; every budget is a target to prove in
the thermal soak (below). POCO X6 Pro 5G target: **120 FPS render +
60 Hz sim**, quality ladder by panel divisor **120 → 60 → 40** (never
90 on a 120 Hz panel), never reduce sim/input/telegraph fairness.
Skill source: `eclipsia_game_dev/performance-and-packages.md` +
`device-evidence-and-property-testing-merge.md`; level rules:
`level_design` open-world/streaming + `poi-placement-merge.md`.
Code mirror: `Assets/Gameplay/Performance/PerformanceBudgets.cs`
(same numbers, headless-tested — edit both together).

World facts this is priced against (`Docs/WEST-MAP.md`): West map
128×128 u, 16 streaming cells of 32 u, 313 greybox props (parsed by
`Tools/validate_west_map.py`), residency logic proven headless,
cell visuals activate/deactivate today; Addressables loader is a
separate ticket.

## Audit findings, ranked (2026-12-26, code-read + counts, unmeasured)

### 1. Active renderer count: ground merge LANDED — 1,151 active in capture (budget 2,000)

`GreyboxLevelBuilder.BuildGround` creates **one GameObject +
SpriteRenderer per 1×1 u ground tile**: 1024 tiles/cell. Props add
2 renderers (pool), 3 (placeholder-sprite prop: cast shadow + contact
shadow + body) or 5 (grey-volume prop: 2 shadows + 2 faces + top).
Counted per cell: 1050–1184 nodes (worst C2,2: 43 props, 160 prop
renderers, 1184 total). A 3×3 active ring (LoadRadius 1) is
9×1024 = 9216 ground renderers + ~827 prop renderers ≈ **10,043
active renderers** the camera pipeline must cull/sort every frame,
while the camera (ortho half-height 6 u, ~13 u half-width) sees only
a few hundred tiles. Same-texture ground sprites may batch into few
draw calls, but CPU culling/sorting/submission is per renderer, and
per-tile `sr.color` variation + prop sorting orders break batches.
**Fixed 2026-12-26 (ground-merge ticket):** `GreyboxLevelBuilder`
now collects ground + terrace-top tiles into combined meshes grouped
by sheet texture, sorting order and 32×32 world chunk (one streaming
cell), preserving exact sprite quad size/UV/per-tile vertex tint.
Per cell: ≤2 ground renderers (was 1024); grey fallback merges to 1.
Runtime meshes are freed on cell unload (`MergedGroundMeshOwner`).
Proof: compile 8/8 assemblies, self-tests 20/20, real Unity
screenshot capture logged **1,151 active renderers (23 merged ground
chunks)** vs the 2,000 budget (`Docs/greybox-gate1a-screenshot.png`,
placeholder greybox, editor capture — not a device result).

### 2. Synchronous cell build + Destroy/rebuild churn

`WestCellLoader` builds a whole cell (~1050–1184 `new GameObject` +
`AddComponent`) synchronously inside one `Load` command, and the
manager can issue several Load commands in one tick; `Unload`/
`CancelLoad` `Destroy(root)` the whole subtree, so border re-entry
rebuilds ~1100 nodes from scratch. Activation budget (2 cells/tick)
bounds `SetActive`, not build. Unmeasured spike; the loader header
already flags it. **Fixed (wiring ticket):** `WestCellLoader` now plans each cell via
`GreyboxLevelBuilder.BeginCellVisuals` (weighted steps: 1 unit ~=
1 renderer node or ~8 ground-tile merge iterations; typical cell
233–331 units, worst observed 527) and drives it through
`CellBuildScheduler` at 128 work units per 60 Hz Pump tick, in the
manager's nearest-first Load order. DataReady reports only when the
build is complete AND simulated latency elapsed, so a partial cell
never activates; cancel/unload returns pooled prop/shadow/diamond/
cliff nodes to `PerformancePoolHost` (prewarmed 160+160 at bootstrap
load boundary, play mode only — editor bake never pools) instead of
Destroy-ing every node. Editor capture: 9 ring cells built in
2–5 slices each, most 4–9 ms total build CPU in editor after sprite
lookup caching (first cell / terrace cell higher: first-use sheet/
shader/JIT; editor numbers, not POCO). Active renderers in capture
**1,117 (23 merged ground chunks) vs 2,000 budget**; screenshot
byte-identical before/after the sprite-cache change.

### 3. Per-tick allocations in streaming residency (60 Hz)

**Fixed (wiring ticket):** `StreamingManager.TickInto` /
`BumpEpochInto` / `ComputeDesiredInto` with reused desired/toLoad/
toActivate/resident/cancelled buffers and delegate-free insertion
sorts (identical command order, proven over a 600-tick walk against
`Tick`); `StreamingDirector` reuses one command buffer and caps its
accumulator at 0.25 s; `WestCellLoader`/`FakeCellLoader` pending
sweeps are manual loops. Resident/active counts are O(1) counters.
Measured (Mono harness, stationary ring): **0 B allocated over
6,000 steady-state ticks**, ~4.7 µs/tick. Allocating `Tick`/
`BumpEpoch`/`ComputeDesired` wrappers remain for tests/simulation.

### 4. Global linear scans per tick (no spatial partition)

**Fixed (wiring ticket):** `RectBroadphase` (8 u spatial hash,
large-rect side list, stamp dedupe, caller-reused candidate list)
behind the same `CollisionWorld.Move/IsFree`,
`LineOfSightWorld.Query` and `HeightField.HeightAt/IsOnStair`
signatures; sets stay global across seams, exact narrowphase rules
unchanged (graze/heights/endpoint exemption/escape-if-inside,
nearest-hit and first-stair ties break on insertion index).
`Find(id)` is a dictionary lookup. Shrine prop cached at
`ElyraController.Initialise`; sanctuary POIs+ radii cached at
bootstrap Awake; height sampled once per movement tick.
Equivalence vs brute force proven in `PerformanceSelfTests` over
the West sets. Measured (20,000 random samples, Mono): blockers
**295 -> avg 1.98 candidates** (max 22), occluders **147 -> avg
2.07** (max 20), height avg 0.09. `ZoneAt` still scans 13 zones
per tick (cheap, Data-owned; revisit if zones grow).

### 5. Fake shadows + parallax overdraw; no shadow maps (good)

No lights/shadow maps exist; mesh renderers set
`shadowCastingMode=Off, receiveShadows=false`. Cost is fake-shadow
**count and transparency**: 2 transparent diamond renderers per prop
(~586 map-wide, ~180 in a 3×3 ring) plus pool diamonds, all
alpha-blended over ground. `DepthLayers` adds 24 quads: 3 mist bands
34 u wide (large soft transparent coverage = overdraw) + foreground
edge silhouettes at sorting 9000, parallax in LateUpdate (cheap,
camera cached). Budget: merge contact+cast shadow into the prop
sprite/mesh at production art; mist coverage capped, first cosmetic
cut on the ladder.

### 6. Placeholder textures violate the pixel rules (import settings)

All 6 `Resources/Placeholder/*.png.meta`: `textureType: 0` (Default,
not Sprite), `filterMode: 1` (Bilinear; code re-sets Point after
load), `enableMipMap: 1` (pixel rule: mips off), platform
`textureFormat: -1` (Automatic → Android block compression of pixel
sheets; pixel rule: uncompressed). Sheets total 208 KB on disk,
~11.4 MB as RGBA32 (~15 MB with mips) if uncompressed; everything
under `Resources/` ships whether loaded or not, and
`PlaceholderArt` caches sheets + sliced sprites forever (enemy
64 sprites, cast 48×2, environment 16+16). Placeholder-only, but
the import preset must be fixed before production sheets land
(PlaceholderArt ticket owns the files). Runtime `Sprite.Create`
slicing also duplicates the environment sheet (foot-pivot + centre-
pivot sets).

### 7. Leaks / unbounded caches in the builder

**Fixed (wiring ticket):** cliff/riser meshes are shared from a
bounded cache (512, exact geometry+colour key; authored faces hit
on every rebuild), diamond cache bounded at 512 likewise; overflow
meshes are job-tracked and destroyed on cell return/unload with an
owner-component backstop. Ground-merger group key is a struct (was
a string allocation per tile) with a last-group cache; tile/prop
sprite lookups are cached by visual key. `UnitSprite`/
`DiamondSprite` textures remain process-life statics (intended,
single owner: GreyboxLevelBuilder).

### 8. Per-frame presentation costs (bootstrap/HUD, parallel-owned)

`GreyboxBootstrap.Update`: sim accumulator (capped 0.25 s, good),
`SyncEnemyViews`/`SyncBossViews` set sortingOrder/positions per
rendered frame, `PushHudState` per frame, `Debug.Log` string
concatenation on combat events (allocation + log I/O; strip or
conditional-compile in release). `TouchHud` draws via **IMGUI
OnGUI** (layout+repaint events, no batching) — CF-2 ticket owns the
replacement; budget below assumes it lands. `StreamingDirector`
accumulator is **uncapped**: a long hitch runs many residency ticks
in one frame (Elyra/bootstrap cap at 0.25 s; director should too).
**Partly fixed (wiring ticket):** bootstrap now owns
`PerformancePoolHost` + `FrameTimingCapture` + `FrameStats` +
`QualityLadder`: panel Hz detected, FPS cap from the divisor
ladder, render scale via `ScalableBufferManager` +
`Camera.allowDynamicResolution`, dialogue caps at 60 FPS and
restores the ladder cap, markers wrap sim/enemy/HUD/streaming/
cell-build sections. Ladder auto-steps **only on mobile** from
FrameTimingManager CPU main-thread work time (never the vsync
interval, never in editor). Shadow/post steps are honest no-ops
today (blob shadows, no post); cosmetic particle cap is recorded
for admission when particles land. Still open: IMGUI HUD
replacement (CF-2), release `Debug.Log` stripping, Optimized Frame
Pacing verification on device.

### 9. What is already right (keep)

No `Instantiate`/`Destroy` in combat steady state; enemy/telegraph
views pre-created once in bootstrap; `CombatLoop` reuses result/
target buffers; LOS/collision queries allocation-free; HUD touch
polling reuses arrays; one camera; blob/fake shadows only;
activation budget + hysteresis + epoch cancel in residency logic;
telegraph/enemy caps enforced in Core (6/3).

## Budgets

### Frame (120 Hz panel; ladder 120 → 60 → 40)

| Item | Budget |
|---|---:|
| Frame presentation | 8.33 ms (120 FPS); 16.67 ms at 60; 25.00 ms at 40 |
| Sustained work (after thermal soak) | **≤5.4 ms** (~65% of refresh) |
| Cold/peak work allowance | 6–7 ms |
| Sim tick (60 Hz, every other frame) | ≤2.5 ms typical, ≤3.5 ms p95 |
| Main-thread render+UI | ≤4 ms typical |
| Draw calls (combat) | ≤100 preferred, ≤120 hard |
| Active renderers | ≤2000 (merged ground: 1,151 in editor capture; device unmeasured) |
| Allocation, steady combat/streaming | **0 B/frame, 0 B/sim tick**; spikes are bugs |

Typical split of the sustained 5.4 ms on a tick frame (ceilings are
not simultaneously additive — if the tick hits its ceiling another
slice shrinks or the ladder steps):

| Slice | ms |
|---|---:|
| Sim tick (combat+enemies+boss+movement) | 1.8 |
| Streaming residency + cell-build slice | 0.5 |
| HUD/UI | 0.5 |
| Render submission (cull/sort/batch) | 1.6 |
| Present/other | 1.0 |

### Streaming / cells

| Item | Budget |
|---|---:|
| Cell size | 32 u (crossing ~6.2 s at run 5.2 u/s) |
| Active cells | ≤9 (3×3 LoadRadius ring) + quest/sanctuary pins |
| Resident built cells | ≤13 (active ring + one hysteresis row). `UnloadRadius 2` permits 25 in an unbounded region — loader ticket must cap or re-justify with POCO data |
| Active props | ≤220 (greybox worst 9-cell ~213); ≤48/cell (authored worst 43) |
| Cell build slice | ≤128 nodes/frame and ≤0.5 ms/frame; worst cell ≈162 renderer nodes after merge (1024-tile CPU merge loop still synchronous — measure build ms) |
| Cell load+activate | ≤500 ms target, ≤1500 ms assumed worst (replace with measured); predictive horizon ~2 s |
| Cell activate toggle | ≤1 ms (`SetActive` subtree; measure — 1100-node subtree today) |
| Activation budget | ≤2 cells/tick (existing config), current cell first |

### Combat population (fairness — ladder never cuts these)

Live enemies **≤6** (+ boss/adds per encounter card), concurrent
telegraphs **≤3**, telegraph fill ≤25% screen, damage numbers ≤24
live, afterimages ≤5, additive glows ≤12. Particles **≤300 live
normal, ≤500 absolute peak incl. ult/boss**, ≤100/emitter;
ambient/weather inside the same cap, suppressed first.

### Pools (prewarm = budget, hard max, overflow destroyed)

| Pool | Prewarm | Max |
|---|---:|---:|
| Telegraph nodes | 3 | 3 (+boss pool per encounter card) |
| Enemy view nodes | 6 | 6 + adds |
| Damage numbers | 24 | 24 |
| Afterimages | 5 | 5 |
| Cell prop/shadow sprite nodes | 160 (worst cell) | 512 |
| Cell mesh nodes (diamond/shadow/cliff) | 160 | 512 |
| Sprite nodes total | — | 1024 |

Reset contract on release (status/timers/target refs/subscriptions/
velocity/scale/alpha/sprite/sorting/transform), collectionCheck in
editor/dev, double/foreign release refused + counted, idle shed on
low memory (active telegraphs/feedback never shed). Pools retain
memory while idle: counted above, never pooled speculatively.

### Textures / atlases

Pixel sprites/tiles/UI/telegraphs: **uncompressed, point-filtered,
mipmaps off, 48 PPU, Read/Write off**, packed by co-use
(`atlas_hero_core`, `atlas_enemies_<region>`, `atlas_world_<region>`,
`atlas_ui_core`, `atlas_vfx_combat`, …), page ≤2048×2048, padding
≥4 px, rotation/tight-packing off for pixel pages, only resident
region/encounter atlases in memory. Non-pixel art: ASTC (4×4
UI/faces/portraits, 6×6 default, 8×8 large environment), compressed
once at the atlas. Audit **effective imported format** on Android
target, not Inspector intent; a texture the GPU cannot sample is
CPU-decompressed to RGBA32 at load. `Resources/` near-empty in
production (everything there ships + indexes at startup);
placeholder sheets leave with the placeholder inventory.

### Quality ladder (in order; log every step)

1. Render scale −0.05 steps (default dynamic 0.75–0.85, floor ~0.65)
   — only helps GPU-bound; if CPU-bound skip to submission/UI cuts.
2. Cosmetic VFX/particle caps (300 → 150 → 75), damage-number rate.
3. Shadow resolution/distance → blob shadows (already blob: cut
   fake-shadow count/coverage).
4. Post/bloom off.
5. VFX density tier, glow count.
6. FPS cap by panel divisor: 120 → 60 → 40 (90 Hz panel 90 → 45 →
   30; 60 Hz panel 60 → 30). **Never 90 on a 120 Hz panel.**

Never reduce: 60 Hz sim, input polling/timestamp/200 ms buffer,
interpolation, telegraph clarity/duration, enemy fairness,
hit-feedback minimums. Menus/sanctuary/dialogue may cap 60 FPS;
combat/exploration target 120. Recover upward when cool (asymmetric
hysteresis in `QualityLadder`: 60 hot frames down, 600 cool up).

## How each budget is measured

Evidence by question, cheapest first; every capture records package
id, build hash/version, device, refresh rate, thermal/battery state
and route — a trace without that header is not comparable.

| Question | Evidence | Reading rule |
|---|---|---|
| Frame/tick ms vs budget? | `PerfMarkers` (stable names: `Eclipsia.SimTick`, `.EnemyLoop`, `.StreamingResidency`, `.CellBuildSlice`, `.HudUpdate`, `.PoolGetRelease`) in Unity Profiler on a Development build on the POCO | Never Editor/Deep Profile numbers as results. p50/p95/worst + missed-refresh count, never average FPS |
| CPU vs GPU vs present-wait? | `FrameTimingCapture` (`FrameTimingManager`: cpuMain/cpuRender/gpu) | Present-wait high = vsync/thermal, not code. Absent timings = unproven, never zero |
| Presenting evenly? | `gfxinfo` frame stats over the same route | Jank census only; pair with a trace before fixing |
| Why did this frame stall? | Perfetto system trace over the exact route | Main/render slices around the missed frame; claim frame-timeline detail only if those tracks are present |
| Which native code burns CPU? | Simpleperf on the device build | Symbols of that exact build only |
| Memory / leak / kill? | `meminfo` snapshot pairs at fixed route points; Addressables handle ledger (non-zero after cell eviction = leak) | One snapshot proves size, never a leak |
| Allocation spikes? | Profiler `GC.Alloc` call stacks across preceding frames | Collection pays for earlier ticks; spike with no collector = shader first-use/streaming/sync |
| Cell load/activate ms? | `Eclipsia.CellBuildSlice` marker + residency trace crossing every seam both ways, diagonally, dashing, standing on border | Cell crossing (~6.2 s) must stay clearly longer than worst load+activate |
| Draw calls / batches? | Frame Debugger + Profiler rendering stats; Editor draw/SetPass counts are the stable relative numbers | Atlases cut binds; batches judged by measurement |
| Texture format/memory? | Android-target import audit + Memory Profiler snapshot diff | Pixel whitelist expected RGBA32; any non-whitelisted RGBA32 or silent ETC2 fallback fails |

**Verdict runs are separate from capture runs.** Profiling,
screen-recording (scrcpy) and trace capture perturb thermals and
never double as the FPS/thermal verdict. Thermal gate: cool device,
battery >50%, brightness fixed, Game Turbo state recorded; route
sanctuary → exploration → multi-enemy combat → combo/ultimate →
boss → bestiary/tree UI → sanctuary, soak 15–20 min, 10–15 min
cooldown between captures. Record median/p95/worst frame, tick ms,
draw calls, allocations/GC, memory, render scale, ladder steps,
temperature/battery drain. Fail: sustained <120 FPS in combat after
ladder, tick over budget, allocation spikes, unexplained draw calls,
sorting errors, unreadable telegraphs. Cold-start shader/atlas
warmup is tested cold (fresh install/cleared cache, first cast of
each skill, first ult, first boss telegraph), warmed behind
load/sanctuary.

## Landed in this ticket

`Assets/Gameplay/Performance/` (new files only):

- `PerformanceBudgets.cs` — budgets as code + particle admission +
  cell-node estimates + `Validate()` (pure, headless-tested).
- `QualityLadder.cs` — divisor ladder, step order, fairness
  invariants, hot/cool hysteresis, step log (pure).
- `FrameStats.cs` — ring buffer, p50/p95/worst, missed-refresh,
  hitch census >2× budget (pure, no per-frame allocation).
- `CellBuildScheduler.cs` — bounded build slices, nearest-first,
  epoch cancel, dedupe (pure).
- `PoolContracts.cs` — `IPoolResettable`/`IPoolStateSnapshot` +
  state-equality check (pure).
- `ComponentPool.cs` — `UnityEngine.Pool.ObjectPool<T>` wrapper:
  prewarm, reset-on-release, hard max/overflow-destroy,
  collectionCheck in dev, double/foreign release refused, idle shed.
- `PooledNodes.cs` — `PooledSpriteNode`, `PooledMeshNode`,
  `PerformancePoolHost` (prewarm-all, `Application.lowMemory` shed).
- `PerfMarkers.cs` — stable `ProfilerMarker`s + `FrameTimingCapture`.
- `PerformanceSelfTests.cs` — headless suite (budgets, ladder,
  stats, scheduler, reset-contract fake).
- `PoolStateEqualitySelfTest.cs` — real-GameObject spawn→dirty→
  release→spawn equality + double-release + overflow (EditMode;
  compile-checked headless, not executed headless).
- `Tools/run_self_tests.sh` — suite registered + Unity-facing files
  excluded from pure phase (minimal edit; parallel tickets also
  edit this file — integrator merges).

## Wiring landed (performance ticket 2026-12-26) + remainder

Landed: bootstrap pool host/prewarm + frame timing/stats + ladder
apply + markers + dialogue 60 FPS cap; sliced pooled cell build in
`WestCellLoader`; alloc-free streaming tick; spatial broadphase for
collision/LOS/height; cliff/diamond mesh cache bounds; shrine +
sanctuary caching. Proof: self-tests 20/20 suites, EditMode 27/27,
validators 65/65, Unity capture 1,117 active renderers, identical
screenshot hash across the sprite-cache change. No APK/publish.

Still left (other tickets):
1. **PlaceholderArt:** import preset (Sprite type, Point, mips off,
   uncompressed pixel sheets), leave `Resources/` with placeholders.
2. **Combat/HUD (CF-2):** damage numbers/telegraph/VFX spawns via
   pools at the prewarm counts above; IMGUI HUD replacement;
   particle admission via `PerformanceBudgets.AdmitParticles`;
   strip event `Debug.Log` concatenation in release.
3. **Production art:** fake-shadow merge into prop sprite/mesh;
   mist coverage cap as first cosmetic ladder cut.
4. **Device:** POCO soak verdict (below) incl. whether 128 work
   units/tick fits the 0.5 ms slice budget on IL2CPP, ladder
   behaviour, Optimized Frame Pacing, draw calls/overdraw.

## Unproven remainder

POCO FPS/thermal, cell build/activate ms on device, draw calls/
batching, GPU/overdraw, texture memory and ladder behaviour on
device are all **unproven until the POCO soak**. Headless/editor
proof covers budget arithmetic, ladder logic, scheduler pacing +
grants, frame-stat maths, pool reset contract (fake + EditMode
real GameObjects), broadphase equivalence + candidate counts,
streaming alloc-free ticks, sliced cell build completing in
capture, and active renderer count. Editor build-CPU timings are
relative evidence only.
