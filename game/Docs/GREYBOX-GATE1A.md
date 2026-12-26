# Gate 1A greybox — design + contracts (Framework V2 ticket A)

Status: greybox code + headless geometry proof. Not art, not a build,
not playtested on device. Placeholder visuals must not define Gate 1A.

## Metrics (ElyraMetrics, re-measure after any movement change)
- Hero 48×72 px in 96×128 cell @ 48 PPU = 1.0×1.5 u, foot-centre pivot.
- Foot box 0.60×0.36 u (only collision footprint), walk 3.2, run 5.2,
  dash 2.6 u / 0.16 s / 0.55 s cooldown, interact 1.4 u.
- Sim 60 Hz fixed + render interpolation, 120 ms input buffer, 120 FPS target.
- Camera ortho half-height 6, deadzone half 1.6×1.0, lookahead 1.2.
- Stair widths 2.0 / 2.4 u (≥2.5× foot width); required traversal ≤0.7× capability.

## Layout grammar
S-curve critical path, one landmark (golden shrine, sanctuary terrace),
intensity sawtooth 0.15 teach → 0.35 → 0.10 rest → 0.50 → 0.90 climax.
Resonance gate blocks causeway until shrine resonance (Dawnbrand unlocks
by sanctuary resonance, canon); gate is seen blocked before it opens.
No random scatter: every prop guides, blocks, landmarks, or teaches height.

## Contracts
- **Collision:** foot box vs authored footprint AABBs, axis-separated slide,
  band-scoped (tall props block all bands). No physics engine owns gameplay.
- **Height:** bands 0/1/2; stairs interpolate, terraces set band, retaining
  walls (tall) seal every non-stair edge.
- **Sorting:** foot-Y key `-(x+y) - height·lift·1.8`, front-most (min x+y)
  corner for multi-tile props; contact shadows under props and Elyra.
- **Camera:** deadzone overflow + eased lookahead + view clamp (not centre),
  `1-exp(-rate·dt)` smoothing in LateUpdate on interpolated position,
  hard-cut snap on teleport/respawn. Cinemachine pinned; adoption later
  must preserve this contract.
- **Input:** semantic `ElyraInput` only; keyboard/gamepad adapter now,
  touch joystick with HUD ticket. Screen→ground conversion in adapter.

## Evidence
`Tools/validate_gate1a_geometry.py`: BFS at 0.25 u with foot box + bands —
gate closed reaches shrine, causeway/clearing sealed; gate open reaches
clearing + boss approach. Zone-graph flag order, manifest/asmdef/GUID and
C# balance checks included. EditMode NUnit tests mirror core contracts.

## Known greybox approximations (fix in art/integration tickets)
- Ground/terrace/stair/pool/shadow shapes are exact iso footprints
  (sheared quads through IsoMath, Framework V2 integration); terrace
  still sorts as one layer (-900+band·10).
- Prop bodies are single-value quads sized from footprint; no front/side faces.
- HUD wired (repair 25 / Dawnbrand / ultimate presses; Cinder/Umbral
  locked); one Ch.1 enemy pack wired (threat 9, 1 token, strikes
  consumed + logged, no damage priced yet, no LOS model). No audio yet;
  Nia/Maren are marker quads.
- POCO/device check not yet run; headless compile + screenshot only.

## Depth pass (2026-12-26, Neonyne: "doesn't feel flat")
Placeholder/greybox only; production art replaces silhouettes, rules stay.
- **Height reads:** terraces extrude cliff faces on both front edges
  (left lighter, right darker, locked front-left light, gradient to
  base); stairs get dark risers under every tread; raised tiles tint
  lighter than ground.
- **Prop volume:** grey walls/props render two front faces (left full
  value, right 0.62x) + top cap diamond at full height; placeholder
  sprites keep their authored shading.
- **Shadows:** directional cast shadow (footprint stretched back-right,
  length scales with prop height, alpha 0.20) + darker contact shadow
  (alpha 0.38) under every prop; actors keep contact diamonds.
- **Ground value:** deterministic per-tile tint variation (coord hash,
  stable across streaming cells) so the plane is never one flat sheet.
- **Layers/parallax:** `DepthLayers` background ruined skyline + mist
  (sorting -2000, parallax 0.35, low contrast) and foreground edge
  occluders (sorting 9000, parallax 1.12, alpha 0.35, corners only,
  never centre/telegraphs/HUD); snap on respawn/fast-travel jumps.
- Sorting/collision/footprints unchanged. Compile + self-tests
  15/15, validators 65/65. Unity Play/POCO feel still unproven.
