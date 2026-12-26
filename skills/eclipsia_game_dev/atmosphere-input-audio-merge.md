# Atmosphere / input / audio gaps merge (2026-12-26, batch 2/5)

Own wording, gaps only. Existing rules win: isometric pixel sprites, no 3D
models in game, Built-in RP, 120 FPS render / 60 Hz sim, text-only dialogue,
no voice acting. Check current building state in roadmap/status.

## Touch gestures
- Semantic actions first (move/attack/dash/skill/ult/interact); every device
  binds to actions, never device-specific gameplay code. One device releasing
  must not clear another device's held input.
- Track each touch pointer independently so stick + buttons work together;
  cancel/lost-capture/pause/background all funnel to one release path that
  zeroes stick and buttons (no stuck movement after interruption).
- Floating stick anchored where thumb lands in left zone, deadzone ~10-18%
  radius, response curve tuned on POCO; buttons opposite side, thumb-sized,
  spacing so one thumb cannot hit two. Mock layout at real phone size first.
- Gestures only where they beat buttons: no swipe-to-dash if it can misfire
  during combat; any gesture needs a button equivalent (accessibility).
- Verify: simultaneous move+attack+dash, interruption recovery, safe-area/
  punch-hole, one-thumb menus.

## Pathfinding (advanced)
- Two layers kept separate: global search (where) occasional/throttled,
  local steering+avoidance (how) per sim tick. Never repath every frame:
  repath on goal change, target moved >1 cell, or staggered 0.25-0.5s with a
  per-frame search budget; many agents to one goal = one flow field.
- Grid A* on walkable layer in grid coords (not screen pixels), octile
  heuristic for 8-way, diagonals forbidden through blocked corners, node
  budget cap, connected-region labels reject unreachable goals instead of
  flooding the map. String-pull smoothing; path guides AI only, Elyra moves
  continuously (never tile-stepped).
- Terrain costs (corruption pools, shallow water) as weights >=1 so heuristic
  stays admissible; dynamic blockers invalidate cached paths by cell version.
- Fixtures: corner-cut, unreachable, dynamic blocker, crowd-to-one-goal,
  admissibility vs Dijkstra on random grids. No NavMesh adoption without
  tool-evaluation ticket (existing rule).

## Weather
- Weather is authored per region/chapter state, not random simulation:
  clear/rain/ash-fall/snow/wind as named states with transition duration,
  saved with world state, deterministic on reload.
- Layers: far particles, near particles, ground response (ripples/puddles as
  sprite swaps), audio bed, palette grade. Cap particle counts in budget;
  weather never hides telegraphs (contrast check in worst weather) and never
  changes combat fairness unless a designed encounter says so in its spec.
- Region identity: West ash/rain, South dust wind, East ember drift, North
  snow, Center wrong stillness/rift motes. Reduced-motion setting cuts
  particle density.

## Day/night
- Authored time-of-day per chapter/beat by default (story lighting), optional
  slow cycle only where design approves; one canonical time value, events at
  thresholds (dawn/dusk) for NPC schedules/ambience, saved/restored exactly.
- Palette-grade keyframes (dawn/day/dusk/night) lerped, sprites stay readable:
  signal colours and corruption purple keep meaning at night; sanctuary light
  becomes landmark. No real sun/shadow simulation for sprites; contact
  shadows unchanged, grade does the work.
- Night never a difficulty tax by default: enemy fairness/telegraph rules
  identical; darkness is mood + guidance, not hidden information.

## Water
- Pixel water as animated tile/sprite layers: base, moving highlight band,
  shore foam edge, reflection fake (darkened flipped silhouette strip for
  landmarks only). Shallow = walkable with splash particles + slower move
  only if spec'd; deep = blocker with clear edge read.
- Tide region (Lirien) gets authored tide states tied to beats, not physics.
  Waterline sorting by foot-Y like other props; ripples spawn on footstep
  events, pooled.

## Lighting / post
- Built-in RP: grade via palette LUT/overlay quads, vignette, bloom fake via
  additive glow sprites (existing). One grade stack order: world grade ->
  weather grade -> danger pulse -> UI untouched.
- Every grade checked on POCO in bright room + dark room; telegraph/signal
  colours measured after grade, not before. Post never blurs pixel art
  (point sampling preserved), no depth-of-field on gameplay.

## Cutscene staging
- Cheapest control loss first: in-play guidance -> walk-and-talk -> full
  cutscene only for what player cannot do/must not miss. Beat in one line:
  what changes for player after scene.
- Shot list per scene (establish/relate/emphasise/react), keep screen
  direction consistent (180-degree line), vary shot size, last shot blends
  back to gameplay camera without jump.
- Skippable always; skip lands in identical end state (flags/positions/
  items). One restore path for finish/skip/error/death: camera, input, HUD,
  grade, audio all restored. Text dialogue only, phone-readable boxes.
- Length budget: non-interactive time small share of session; boss reveals
  short. No generated video cutscenes (identity drift, cost).

## Camera cinematics
- Scripted moves: one spline + one ease per shot, look-at curve separate,
  constant-velocity paths, cuts over whip pans, no roll. Return-to-gameplay
  blend timed and tested from every entry position.
- Cinematic camera never breaks sorting/occlusion proof: check occluders at
  shot extremes; foreground fade if Elyra hidden >0.5s.

## Music composition
- Score as data: tempo/key/sections in whole bars, stems (pad/bass/lead/
  percussion/texture) so adaptive layers crossfade on bar lines (existing
  adaptive rules). Region motifs + Elyra motif, god motifs as variations.
- Compose to loop seamlessly: section loops measured, tail reverb wrapped,
  loudness normalised, phone-speaker check (lead/bass audible small).
- Stingers one-off (unlock/boss/death) separate from loops; silence is a
  valid layer (Center).

## Sound synthesis
- Procedural SFX as recipes (oscillator/noise/envelope/filter params) baked
  to files at build/authoring time, not runtime synth cost on POCO.
- Every effect starts immediately (no late attack), layered low+mid+high so
  phone speaker keeps the knock; measured loudness/clipping, variants with
  pitch jitter pooled, voice budget caps simultaneous copies.
- Free/local tools only; no paid generation services. Original sounds only,
  no imitation of existing games/composers.
