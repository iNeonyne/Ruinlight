# Eclipsia design specs (detail)

Open with `muse.read` before level, VFX, combat, movement, skill-tree
or crystal-upgrade tickets. Numbers are starting defaults to tune by
playtest, within the canon guardrails in `canon-guardrails.md`.

Canon anchors: 2D isometric pixel art (no 3D), no conventional gear,
stats Health / Attack / Energy / Mobility only, fixed skill elements,
everything scales, POCO 120 FPS render over 60 Hz combat simulation,
200 ms timestamped input buffer consumed on simulation ticks.

> Credit: selected methods distilled and rewritten for Eclipsia from
> `awesome-gamedev-agent-skills` (commit `2edd54a`), Copyright 2026
> Abhishek Barali and contributors, Apache-2.0. No source text/code
> reproduced; canon above wins on any conflict.

**Contents**

- Level design
- Camera follow (2026-12-26 camera-systems selective merge)
- Asset pipeline (2026-12-26 create-game-assets selective merge)
- VFX
- Combat and movement tuning
- Skill trees and crystal upgrades
- Balance method (levels, stats, modifiers)
- Procedural arrangement and determinism
- UI/UX and HUD — moved to `ui-systems-specs.md` (read before UI/HUD tickets)
- Systems batch (save/dialogue/input/audio/AI/procedural) — moved to `ui-systems-specs.md` (read before systems tickets)

## Level design

- Lock metrics first (hero radius, dash, melee 2.35 u/120° finisher
  2.75 u/155°, skill ranges, enemy radii, camera at 20:9, punch-hole/touch
  zones never hiding telegraphs); geometry as multiples. Door/corridor
  ≥2.5× hero diameter, exit lanes obstacle-free. Boss arena: dash + slam
  radius + 1 hero width safe floor; telegraph never covers 100% floor
  without timed safe pocket. Pipeline layout blockout → production-asset integration → playtest;
  placeholder art is testing-only and must not define Gate 1A.
- Rooms are compositions, not enemy piles: archetype roles (front-line,
  kiter, caster/area-denial, bruiser, support, shield, summoner, sniper,
  swarm), typed spawn points, waves escalate by combination/terrain, not
  HP inflation. Caps: ≤6 normal live, ≤3 simultaneous telegraphs,
  ≤1 boss + ≤4 adds. Spawn-in 0.35–0.6 s visible, never on player/door
  lane/active telegraph. Hazards neutral, hurt enemies ≥ player, telegraphed.
- Handcrafted rooms, varied occupants; one new terrain/combat rule per
  region taught by signature enemy. Golden path legible (sightlines, light,
  landmark silhouette, map fragments); branches show reward/risk icons
  before choice, loop back forward, optional never gates story, skipping is
  a real choice. Exit direction matches next entry. Intensity sawtooth:
  peak → sanctuary/reward valley → higher peak.
- West slice first: awakening battlefield → ruined capital edge → sanctuary
  → corrupted pockets → first boss/memory. Density over size; no huge empty
  continent. Persistent Unity scene + streamed chunk scenes/Addressables
  or asset bundles, proximity loading with hysteresis/overlap seams,
  region/chapter/dungeon content packs only where profiling proves need.
  Natural barriers gate story unlocks; roads/shortcuts + sanctuary fast
  travel. Illustrated map reveals by exploration/fragments/landmarks;
  unexplored = rough outlines only.
- Dungeons: handcrafted rooms, randomized arrangement, never random geometry.
  Categories entry/combat/elite/hazard/reward/sanctuary-lite/boss; validate
  graphs (reachable boss/reward, no softlock, monotonic depth scaling;
  generate tens of thousands, assert 0 invalid). Depth ↑ difficulty/rewards;
  final boss guards deepest reward.
- Reachability is a state-space search, not a connectivity flood fill:
  nodes plus directed exits, each exit listing needs (story flag, crystal
  ability, cleansed sanctuary, shortcut) and each node its grants; search
  (node, held-grants) pairs so mutually exclusive one-way branches never
  combine into an unwalkable route. Consumables are counts, persistent
  door/shortcut changes are state. A grant behind its own gate fails here
  even when the map looks connected — that is the point.
- Soft-lock sweep: from every reachable node the same search must reach a
  sanctuary, exit or route back; one-way drops, collapsing paths and
  boss lock-ins landing nowhere safe block the ticket. Telegraph
  irreversible moves; re-run both searches after any geometry/gate change.
- Pacing lint as data: beat list beside the layout (room, kind teach/
  combat/rest/reward/climax, intensity 0..1), linted mechanically — teach
  before first combat/climax use of a rule, ≤2 consecutive beats ≥0.7,
  rest/sanctuary immediately before climax, open on teach/rest not a peak.
  Failures are fixed or recorded as deliberate exceptions; spawn density
  and music intensity read the same table so build cannot drift from plan.
- Isometric: dimetric 2:1, cell Y 0.5, 48 px per world unit (legacy
  “48 PPU” scale wording). Foot-centre pivot, Unity sorting layers/order and
  explicit depth bands; verify tile/prop/actor sorting on
  device. Canonical sorting-layer list lives in `isometric-merge.md`
  (Depth sorting and occlusion) — do not restate a second list here.
  Telegraphs above floor, never hidden under player VFX. Foreground
  occluders fade; south walls low/cutaway. Sanctuary before boss, after
  gauntlet, at region entry; corrupted sanctuaries cleansed permanently.
  Death retry fast, no long unskippable sequence.

## Camera follow (2026-12-26 camera-systems selective merge)

Neonyne verdict: camera did not follow. Camera is a gate, not polish.

- Use Cinemachine rig first for follow (already approved package);
  bounds are a **manual view clamp** (below), never Cinemachine
  Confiner2D — the greybox-proven centre-clamp formula is canonical.
  Camera on its own branch, never parented to Elyra
  (inherits bumps, fights interpolation).
- Frame-rate-independent smoothing only: `1 - exp(-rate*dt)` or
  `Vector3.SmoothDamp` in LateUpdate. Fixed `Lerp(pos,target,0.1)` per
  frame is banned — feel changes between 60/120 FPS. Follow the
  interpolated transform (60 Hz sim, 120 FPS render); follow after
  movement resolves, never before (one-frame lag/jitter).
- Deadzone box: focus moves only by overflow beyond the box per axis,
  then lookahead eased toward move direction (direction flips must not
  whip). Small movements ignored, travel led.
- Manual clamp, clamp the view not the centre: centre limits = level
  rect shrunk by half-view at current zoom/aspect; centre on any axis
  where level is smaller than view. Never show outside level/black
  past edge. No Confiner2D (see above).
- Teleport/respawn/sanctuary return: hard-cut and reset smoothing
  state; a smoothed camera slingshotting across the map fails.
- Shake is an additive offset applied last, after follow+lookahead+
  clamp; never written into the follow target. Trauma model in VFX.
- Verify headless then by eye: step follow at dt 1/30 vs 1/120 with a
  target at run speed, trail distance must match within a few px;
  walk all directions, corners, arena edges, boss lock-in; objective/
  landmark visible at decision points; HUD/touch never cover path or
  telegraphs. Screenshot fixed cameras before/after (see workflow).

## Asset pipeline (2026-12-26 create-game-assets selective merge)

Art consistency rules are in SKILL.md; this is production discipline.
Assets fit the proven greybox, never before it (level_design skill).

- Inspect existing screenshots/sprites/import settings before inventing;
  preserve coherent direction unless Neonyne asks redesign.
- Manifest per batch: every asset, state/variant, size/cell, pivot,
  collision role (walkable/blocking/occluder), source, licence,
  approval status. Production vs greybox placeholder separated in the
  manifest, never mixed. Provenance follows the file through atlases
  and renames; free/CC0 only, recoloured to theme.
- Approve one seed (hero asset/style board) at actual game scale over
  a gameplay background before a family. Produce families from the
  approved seed/reference each time, never from the last output
  (drift compounds). Small coherent batches, no one-off prompts.
- Generated art is a draft, never proof: normalize deterministically
  (crop, fixed canvas, shared foot anchor, slice, name, alpha check).
  Reject fake transparency (painted checkerboard/backdrop), halos
  (check over contrasting bg, bleed edge colour), pseudo-pixel art
  (off-grid/blended colours — downscale nearest to true grid, quantize
  to locked palette, colour-count check), drifting sheet grids
  (re-slice fixed canvas), baked text/logos (text stays code-native).
- Tiles: test 3×3 repeat at camera scale before approval; pad/extrude
  atlas edges 1–2 px against bleeding; parallax layers carry no baked
  collision cues.
- Validate in context: contact sheet (white/light/dark/battlefield)
  plus in-game native-size capture; silhouette, scale, seams, palette,
  collision fit. Approval = technical checks + in-engine inspection,
  never prompt result alone. Label concept/mock/contact/in-game and
  placeholder/production for Neonyne every time.

## VFX

Mechanics first, spectacle second: hit confirmed? danger radius? element?
direction? state change? Basic attack never outshines ultimate; replace weak
effects, don't layer. Mobile fill-rate is the budget: screen area of
transparent VFX, not particle count; small hard pixel sparks cheap, big soft
smoke/glow stacking kills GPU.

- Timing: anticipation → impact/overload → dissipation; peak in first ~20%
  life; pixel cadence 12–16 FPS, anticipation 2–3 f, impact 1–2 brightest,
  dissipation 4–8 f. Ramps dark saturated edge → near-white core, ~5 colours,
  one ramp per element game-wide. No outline on flames/glow.
- Fixed colour language, never reassign: enemy telegraph coral/red fill +
  bright edge pulse (+shape/pattern for colourblind); player shards white crystal +
  element edge glow; Radiance gold/white; Ember orange/red dark-red edge; Void
  violet/black white-violet core; ultimate white-crystal shard wings + element flare, biggest effect reserved; heal/repair/sanctuary soft gold motes;
  corruption black/violet rifts + eyes, never player-element colours.
- Hit stack together at contact point: hitstop, shake, flash, particles,
  knockback, SFX. Light 45 ms hitstop/6–12 sparks; skill 4–6 f/10–20;
  heavy 6–9 f/20–30+ring; kill 6–12 f; ult 8–12 f. Shake trauma² (light
  ~0.15, heavy ~0.4, slam ~0.7, decay 0.1–0.25 s, never HUD, slider to 0).
  Flash flat white/hot 60–80 ms. Smear one frame ~50 ms opaque arc, shards
  snap to arc end same frame. Damage numbers pooled/capped, after freeze,
  weakness label small. Dynamic range: biggest feedback ~1 in 10 events.
- Overlap/restore: hitstop, perfect-dodge slow-mo and pause act on local
  clocks (attacker/target/presentation), never global `Time.timeScale`
  stalling the 60 Hz sim, 200 ms buffer, HUD tweens or shake decay. One
  owner arbitrates: a second hit extends to the later deadline at the
  slowest rate, first timer never restores mid-freeze, hit during slow-mo
  never speeds up. Everything returns to rest (trauma→0 on unscaled time,
  flash/squash end values, camera recentred) even on scene change, death
  or mid-effect disable.
- Feel tiers (2026-12-26 game-feel merge): hook real state events
  (hit/landed/picked-up; add event first, never poll), fire one
  proportional bundle per tier from a single call — small (footstep,
  UI tick: tick SFX, no hitstop), medium (normal hit/landing: flash,
  40–60 ms local stop), large (crit/boss/death: flash, ring, number,
  100–150 ms). Start 2–3 channels, add one at a time until it reads;
  pose change beats shake. Ease: overshoot for pops, ease-out settle,
  ease-in anticipation only. Squash/flash/shake on visual child/camera
  offset only, never collision bodies. One hitstop per impact, skip
  during active stop; freezes ≤~150 ms, input buffers through.
  Accessibility: shake 0–100%, reduce-flash (tint instead; large
  flashes ≤3/s), reduce camera motion; reduced+muted still reads.
- Feel restore tests, headless first: two hits 30 ms apart → local rate
  restored only after the longer stop; trauma hits 0 within decay window
  during a freeze; scale/flash tweens end at rest; repeat across scene
  change and actor death. Then playtest readability/nausea/buffered press.
  Shake+flash+camera-motion reduced and muted, outcome still reads.
- Shards: idle orbit 6, no idle trails, never cover face/core. Melee forms
  arc/scythe silhouettes, finisher larger + ring. Skill forms readable by
  silhouette before colour (sword arc / halo ring / lance line; shield
  plates flash on block). Break visible (cracks/missing/fragments), repair
  gold motes + reform flash, sanctuary slow ring, critical HP unstable orbit
  + red pulse. Trails only dash/skills/ult, capped; afterimages 3–5 pooled.
- Telegraph shapes: circle/cone/line/ring; fill = area, edge pulse +
  shrinking inner = time left; drawn radius = true hit radius, ≥2 px outline,
  fill alpha lets floor/enemies show. Pixel sheets: same canvas/pivot every
  cel, 2–4 px gutter, power-of-two, nearest filtering, integer scale.

## Combat and movement tuning

| System | Start | Range |
|---|---:|---:|
| Combat tick | 60 Hz fixed | dt 16.667 ms; 120 FPS render interpolates between sim states; timestamped input buffered (200 ms) and consumed on next tick |
| Input buffer attack/dash/skill | 200 ms | tune by playtest, buffer during hitstop |
| Move accel / stop | 90 ms / 60–100 ms | no startup delay |
| Turn/facing snap | 70 ms | 40–110 ms |
| Basic chain | 3 hits | startup 70/80/110, active 90/100/140, recovery 150/170/260 ms |
| Melee arc/range | 2.35 u, 120° | finisher 2.75 u/155°, point-blank always hits |
| Soft auto-aim cone | 65° half-angle | 45–80°, score angle/distance/threat |
| Step-in lunge | 0.55 u | 0.3–0.9 u, never past reach |
| Dash | 0.32 s, 3.2–4.2 u | i-frames 0.04–0.26 s, CD 0.55 s, 1 charge |
| Perfect dodge | last 90 ms pre-hit | 70–130 ms, slow-mo 0.35× 120–180 ms max 1/0.8 s |
| Hitstop light/heavy/kill | 45/75/110 ms | local freeze, buffer keeps filling |
| Knockback light/heavy | 0.35/0.9 u | steering suspended 120–180 ms |
| Enemy telegraph windup (canonical bands) | light 0.45 s / standard 0.60 s / heavy 0.85 s / signature 1.05 s nominal (27/36/51/63 ticks @60 Hz) | **absolute floor 0.45 s (27 ticks) — no attack, difficulty or phase below it**; tune inside band, never under floor; heavy sits in big-hit 39–60 ticks, signature (boss-only) is the sole band above it |
| Enemy recovery punish | 0.45–0.90 s | boss 0.7–1.3 s |
| Melee attacker tokens | 2 | 1 early, 3 late/boss adds |
| Skill cooldowns | 5/8/12 s placeholder | 4–14 s individual |
| Ultimate gauge fill | 45–75 s skilled | hits/combos/perfect dodge, no passive early |
| Crystal repair | 18–30 energy/shard | sanctuary full repair |

- Swing = startup/active/recovery; hit volume active only, one hit/target/
  swing, swept arc queried each tick (no tunneling). Cancels: attack recovery
  → dash, skill cancels basic recovery, ultimate cancels skill recovery only.
  Commitment gives weight, dash buys safety.
- Combo routes = skill sequences, not weapon switching; tree displays
  connections, cue = shard pulse + button rim + sound tick. Window 0.9–1.4 s
  after hit, 0.45–0.7 s whiff; bonus damage/gauge/repair/finisher.
  Poise: light stagger, bruiser/boss poise break shown as cracks.
- Joystick analog (walk <45%, run >70%, deadzone 0.12–0.18, total smoothing
  lag <100 ms). Dash dir = joystick else facing/aim; through enemies, not
  walls/boss body; corner correction slides around props. I-frames start
  30–50 ms (mobile latency), end before dash ends.
- Soft aim: prefer enemy attacking player → nearest → lowest HP finisher;
  snap facing at startup only, ≤10–20° tracking finisher; no hard lock-on.
  Strength setting Off/Low/Normal/High changes cone/lunge, not damage.
  Whiff: attack facing/joystick dir, step-in only to valid target.
- Buffer priority dash > ultimate > skill > basic (combo-route skill first in
  window). Failed action = grey flash + shake/sound, never silent. Touch
  targets 64–84 dp, dash/basic largest, ultimate separated; left-handed
  mirror, size/opacity options. Reduce-motion scales shake/hitstop/slow-mo,
  never fairness windows.
- Floating joystick: origin anchors where the thumb lands in its zone,
  recentres on release — not a fixed pad to find. Same radial deadzone/
  rescale (no faster diagonals, no per-axis clipping) and named move
  action as stick/keyboard; origin clamped in safe area clear of the
  button cluster; left-handed mirror moves the whole arrangement; button
  touches never steal/reset the stick touch id.
- Binding audit pointer: named actions only — grep raw key/button reads
  outside debug tools, keep zero. Audit (input ticket owns it) fails on
  missing per-device binding, two live actions sharing a binding, or a
  rebind stranding pause access. Buffered presses timestamped, consumed
  once, cleared on death/pause/cutscene/scene change.
- Enemy AI: archetype alphabet, separation steering + boss mass, no stacking,
  exit/sanctuary lanes left open, kiter/caster hysteresis, no point-blank
  cast unless cornered, ranged volleys staggered. Fairness: canonical
  windup bands/floor in the tuning table above (floor 0.45 s = reaction
  250 ms + dodge startup + latency margin). Difficulty = tokens,
  shorter recovery, extra combo step, scaling; any windup multiplier
  (floor 0.85) applies only above the band and never breaches the
  0.45 s floor or shortens a committed telegraph. Boss phases
  signalled silhouette/colour/music.
- Enemy AI contract, five layers, one small value between each: perceive
  → decide → path → steer → animate. Perception writes blackboard facts
  (target, last-known position, can-see, heard-at) on a staggered 5–10 Hz
  timer, cheapest first (squared distance, facing cone, then ray to
  chest/head); decide reads only facts, never raycasts; path returns
  waypoints on the coarsest workable graph; steer makes velocity; animate
  presents, owns no decisions. "Dumb AI" is usually a layer doing
  another's job: state raycasting, pathfinding every tick, steer ignoring path.
- Hysteresis everywhere thresholds flip state: aggro/give-up and kiter
  close/retreat use different enter/exit distances plus ~0.3–0.5 s minimum
  time in state. Shared exits (dead/stunned/poise-broken) live in one
  parent; transitions queue and apply after the tick, never re-enter from
  enter/exit hooks; first state uses the same transition path. Scripted
  transition log: sustained >~2/s per agent = missing hysteresis band.
- Last-known, not omniscient: losing sight sends the enemy to the
  last-known position to search briefly, then give up — never live
  position through walls. First reaction delayed ~0.2–0.5 s (or awareness
  meter, faster close-in) so the player reacts first; hearing is posted
  events with loudness radius, not polling.
- Path/steer budgets: repath on ~1-cell target move or every 0.25–0.5 s,
  staggered under a per-tick search budget; many-to-one uses one shared
  flow field; precomputed connected regions reject unreachable goals
  before they flood the graph. Steering spends a force budget by priority
  (avoid → separate → follow path) so opposing wants cannot cancel into a
  wall freeze; separation via spatial hash; waypoint advance within
  max(radius, speed×tick); diagonals never cut corners (both orthogonal
  neighbours open).
- Stuck recovery: <~0.5 u progress in 2 s → repath; two failed repaths →
  change state (new goal, guard point, off-screen despawn), never grind
  in view. Headless roster-through-arena check fails unrecovered stalls;
  then watch one run with state/cone/path drawn.
- Tick architecture: fixed 1/60 accumulator (60 Hz combat simulation),
  interpolation alpha, clamp debt 0.20–0.25 s / 12–15 ticks. Input timestamped → next tick. Deterministic
  combat state; presentation interpolates; hitstop freezes local clocks only.
  QA: same input script at 30/60/120 render FPS (test cadences, not
  shipping caps — caps in `performance-and-packages.md`) → same
  damage/events.

## Skill trees and crystal upgrades

- Three trunks (Offensive/Defensive/Mobility), 5 tiers, 3 columns (conditional
  /core/risk-combo), 18–24 nodes/tree full game (9–12 slice), 1 capstone/tree,
  3–5 cross-links total. No strict upgrades, no prerequisite taxes, every
  prerequisite useful alone. Node jobs: ~50% stat (conditional preferred),
  ~30% verb, ~15% rule, ~5% capstone; verb/rule hold most power.
- Builds first: Dawn Executioner, Crystal Bastion, Eclipse Dancer + hybrids;
  every node serves a build, teaches a system, or opens a route.
- Bans: element change, 4th button, manual switching, mandatory core verbs
  (move/dash/repair/ult access), cooldown reduction >35% total, repair nodes
  making shard damage irrelevant, ultimate nodes outside ult track (small
  gauge modifiers OK), one skill best vs everything.
- Economy starting point: 1 point/level + story/memory grants; costs T1/T2=1,
  T3/T4=2, capstone=3; materials gate verb/rule/capstone only; rare/optional
  materials unlock optional branches, never mandatory progression. Respec
  sanctuary-only, free/cheap, preview before confirm. UI shows owned/
  available/tier-locked/story-locked/cost/exact effect/route connections.
- Combo-route data shared combat ↔ tree UI; discovered shown fully,
  undiscovered silhouettes + icons until tutorial/challenge. Route record:
  sequence, window, cancels, target rule, VFX/audio cue, damage/element,
  tree modifiers. Build validation: routes reference real skills, displayed
  connections resolve.
- Crystal tracks separate in data/UI/save/balance: integrity (shard count/
  break resistance/repair speed), forms (behaviour per skill, never element),
  ultimate (duration/damage/reduced self-damage), major abilities (5–7
  memories, permanent). Form upgrades change verbs, not +damage ladders.
- Node schema: `id, treeId, tier, column, job, prerequisiteIds, crossLinkIds,
  exclusiveGroupId, pointCost, materialCosts[], storyGateFlag, chapterGate,
  effectId, effectParams, affectedSkillIds/ElementIds, comboRouteIds,
  uiIconId/NameKey/DescriptionKey, balanceTags`. Save stable IDs/ranks only.
  Build fails if: element/button violation, missing refs, capstone without
  tier investment, caps exceeded (CDR/repair/ult/damage), story boss needs
  unobtainable element, mandatory material only from rare/optional/deep sources.

## Balance method (levels, stats, modifiers)

Salvage boundary: method only — no conventional gear, rarity, affixes,
pity or STR/AGI/INT attributes in Eclipsia. Growth is levels + crystal
progression + skill-tree nodes over Health/Attack/Energy/Mobility;
elements fixed, everything scales.

- Design from target outcomes, derive numbers after: minutes per level,
  hits to kill a same-level normal, hits survived, boss time-to-kill,
  ultimate cadence. XP-to-next = expected XP/min at that level × minutes
  target, sourced from story/memory grants and combat. Everything scales,
  so targets are equal-level and checked across the curve; growth shows
  in verbs/options, not out-levelling content into triviality.
- Per-level table as build check: one generated row per level (four stats,
  hits-to-kill/survive, minutes to next, expected enemy/boss values) from
  the same data combat reads; fail rows outside target bands, report
  outliers. Display formats the same rounded value combat uses.
- Ratio mitigation, never subtractive: damage × K/(K+mitigation), K = the
  mitigation that halves damage, so stacking nears but never reaches
  immunity; percentage reductions capped well under 100%; variance narrow
  (±10% start) for predictable hits-to-kill; round once, at the end.
- Base plus modifier stack, recomputed, never edited in place: base →
  flat → summed percentages → clamp. Same-kind percentages sum (+20% and
  +30% = +50%); multiplication only across deliberate separate layers.
  Modifiers are removed by source id only (node/crystal form/buff/debuff),
  never by value, so identical buffs expire independently and removal
  restores exact prior derived stats — test apply/remove of every source
  for bit-exact return. Max-Health changes keep one current-Health rule
  (absolute clamped or ratio) everywhere; respec is never a free heal.

## Procedural arrangement and determinism

Seeded dungeon arrangement/placement only; geometry stays handcrafted.

- Own the randomness: a dedicated seeded PRNG passed explicitly to every
  chooser — no global generator, time or frame inputs. Ship our own small
  PRNG (fixed integer arithmetic, e.g. 64-bit splitmix-style in C#
  `ulong`) so seeds survive engine/runtime/library updates; pin first
  outputs for a known seed in a test; bounded draws reject out-of-range
  values instead of biased modulo.
- Child seeds per purpose (roguelike salvage, this only): stable-hash
  (master seed, purpose, depth) into independent layout/occupants/rewards/
  decoration streams, so a decoration roll never reshuffles rooms and
  fight outcomes cannot shift later floors. Fixed hash algorithm, never
  per-process randomised string hashing; iterate sorted while generating.
- Versioning: saves record seed + generator version (or the generated
  result). A version bump must not reinterpret an old seed into a
  different dungeon mid-playthrough; old versions reproduce or migrate.
- Validate before accepting: flood-fill from entry; boss/reward reachable;
  key/ability order sound under the state-space search; no soft-lock;
  safe spawn; monotonic depth scaling. Reject to next derived seed or
  repair and re-validate; cap placement attempts; log reject rate (above
  a few percent, fix the generator, not the rejection loop).
- 200-seed sweep gate: ≥200 seeds per dungeon/depth, each generated twice
  with identical digests, zero validation failures, distinct layouts near
  seed count, distribution (rooms/depth/rewards) in band; re-run in a
  fresh process and compare digests. Tune on one fixed seed, then sweep.


## UI/UX and systems batch (moved)

The UI/UX and HUD section and the Systems batch section (save
integrity, dialogue, input rebinding and accessibility, audio mix and
adaptive music, enemy AI promotion gate, procedural additions) moved
verbatim to `ui-systems-specs.md` in this folder (2026-12-26
optimization). Open that file before UI, HUD, save, dialogue, input,
audio or enemy-AI tickets. Older pointers to "design-specs UI/UX",
"design-specs Systems batch" or "design-specs Audio" mean those
sections there.

## Visual QA matrix, camera residuals, smallest experiment (top-shortlist/yuki001 fold 2026-12-26)

- Visual QA capture: overlay HUD capture, popup coverage, settle
  before shot, crop/colour/contrast probes, Roslyn traps, clone
  batchmode Linux xvfb (llvmpipe layout only, never perf verdict).
  Capture matrix resolution/safe-area/accessibility; findings in
  BLOCKING table. Accessibility capture per ui-systems-specs
  (≥48dp, sp 100/200%, flash/motion reduction, auto-pause).
- One CellToWorld centre mapping for tiles/anchors/telegraphs/
  picking (GetCellCenterWorld trap); foot pivot, Sort Point=Pivot,
  transparency axis, marker validation (detail isometric-merge).
  Manual camera view clamp per area (never Confiner2D, Camera
  follow above), sprite parallax, Impulse shake; pixel-perfect
  extension needs POCO slow-pan test vs interpolation before adoption.
  VFX ceilings, integer-snap particles, decal cap, juice-toggle test;
  reject PixelLab/MCP/iOS, global timeScale hitstop.
- Design-review smallest experiment: every critique ends with smallest
  falsifiable prototype/playtest settling top finding (one greybox
  room, one encounter fixture, one blind diary run), pass/fail stated
  before running; findings without experiment are opinion. Rank
  risk × cost-to-test, cheapest high-risk first.
