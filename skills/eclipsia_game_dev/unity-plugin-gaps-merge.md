# Unity plugin gaps merge (2026-12-26)

Source: tjboudreaux/cc-plugin-unity-gamedev via SkillMD (21 skills, MIT).
Own wording, gaps only. No install/plugin/router/scripts/code copied.
Most of the plugin duplicates existing merges (Addressables, Cinemachine,
NavMesh, ScriptableObjects, state machines, mobile optimisation, test
framework, physics, animation) or promotes packages Eclipsia has not
approved (Wwise, Sentry, UniTask, Animancer, FlowCanvas, MemoryPack,
PrimeTween, VContainer, Behavior Designer, GAS) — those need a
tool-evaluation ticket + Neonyne go, free-only rule applies; paid ones
(FlowCanvas/Behavior Designer/Animancer) are out. Three real gaps:

## 1. Object pooling (UnityEngine.Pool, built-in)
- Pool anything spawned at combat frequency: projectiles/shard VFX,
  damage numbers, telegraph decals, audio one-shot sources, enemy
  spawn shells. Instantiate/Destroy in the 60 Hz sim path is a hitch.
- Use built-in `UnityEngine.Pool.ObjectPool<T>` (collectionCheck on in
  dev builds to catch double-release), prewarm at sanctuary/region
  load to the encounter budget (≤6 enemies, ≤3 telegraphs), cap max
  size and destroy overflow — pools are memory, count them in budgets.
- Reset contract on release: clear status (burn/mark), timers, target
  refs, event subscriptions, velocity, scale/alpha; a pooled object
  must be indistinguishable from fresh. Test: spawn→release→spawn
  state-equality fixture.
- Collection pools for per-tick queries (enemies-in-range lists):
  get/clear/release, never retain references across ticks.

## 2. Profiler markers + frame timing evidence
- Static readonly `ProfilerMarker` per hot system (combat tick, enemy
  loop, streaming residency, HUD update), `Auto()` scope so exceptions
  can't leave a marker open. Marker names are stable IDs — renaming
  breaks comparisons across builds.
- `FrameTimingManager` for device evidence: capture CPU main/render
  thread + GPU + present-wait separately; present-wait high = vsync/
  thermal bound, not code. Report p50/p95/worst, not averages, against
  the 120 FPS render / 60 Hz sim budgets. Feature-check first; absent
  timings are "unproven", never zero.
- Hitch census: count frames over 2× budget with worst-frame stamp,
  separate from FPS verdict runs (capture perturbs thermals — see
  device-evidence merge).

## 3. uGUI cost: canvas split + list virtualisation
- Split canvases by update frequency: static frames/background,
  semi-dynamic buttons/icons, per-frame HUD (HP/cooldowns). One dirty
  element rebuilds its whole canvas — never put per-frame text on the
  static canvas.
- raycastTarget off for every non-interactive graphic; audit in the
  UI proof pass.
- Long lists (bestiary, inventory, quest log) virtualise: fixed pool
  of row views = visible + 2 buffer, recycle on scroll, bind data by
  index; content height from data count, not child count. Rows are
  pooled objects — same reset contract as §1.
- Text updates only on value change (cache last value); cooldown/HP
  numbers update at display precision, not every sim tick.
