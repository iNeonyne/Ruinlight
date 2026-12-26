# Level Design — greybox first

Use for any game level, zone, arena, hub or dungeon layout: blockout/
greybox, metrics, landmarks, pacing, gating, camera/collision/sorting
readability, secrets, playtest diagnosis (lost, flat, random, clipping).
Not mechanics/economy, story writing, or engine tooling alone.
Distilled in own wording 2026-12-26 from awesome-gamedev-agent-skills
level-design (Apache-2.0), rsc/agent-harness level-design (MIT listing)
and gamestack level-design (MIT) — see THIRD_PARTY.md. No router,
no wholesale install; this skill is the selective merge.

## Contents

## Fast route

Index: `~/workspace/custom-skills/INDEX.md`. Flat/clipping/camera → Depth/camera section below. POI/open-world placement → `poi-placement-merge.md`. Eclipsia map → also `eclipsia_game_dev` `isometric-merge.md`. Combat numbers → not here, project skill.

- [Rule zero](#rule-zero)
- [Pipeline with gates](#pipeline-with-gates)
- [Layout grammar](#layout-grammar)
- [Guidance without arrows](#guidance-without-arrows)
- [Pacing and encounters](#pacing-and-encounters)
- [Depth, camera, collision, sorting (2.5D/isometric)](#depth-camera-collision-sorting-25disometric)
- [Visual iteration method (screenshot discipline)](#visual-iteration-method-screenshot-discipline)
- [Open world: seamless chunks, invisible streaming](#open-world-seamless-chunks-invisible-streaming)
- [POI placement: quantitative method](#poi-placement-quantitative-method-2026-12-26)
- [Unity world-building gaps (2026-12-26 selective merge)](#unity-world-building-gaps-2026-12-26-selective-merge)
- [World/level/open-world gaps (2026-12-26 selective merge)](#worldlevelopen-world-gaps-2026-12-26-selective-merge)
- [Secrets and rewards](#secrets-and-rewards)
- [Playtest evidence](#playtest-evidence)
- [Anti-patterns](#anti-patterns)
- [Checklist](#checklist)
- [Top-shortlist additions](#top-shortlist-additions)
- [Isometric specifics (2026-12-26 selective merge)](#isometric-specifics-2026-12-26-selective-merge)
- [Encounters/dungeons additions (2026-12-26)](#encountersdungeons-additions-2026-12-26)
- [Reference](#reference)


## Rule zero

Space plays before it is pretty. Art on an unproven layout is the most
expensive work on the layout most likely to change. Never dress, model
or texture a space not yet proven fun and readable in greybox.
Random prop scatter is not level design.

## Pipeline with gates

1. **Metrics block first.** Measure the real controller, not formulas:
   body/foot collider size, walk/run speed, dash distance+cooldown,
   attack/skill ranges, enemy telegraph radius, camera view size at
   target aspect, interact radius. Write numbers down; size every
   corridor, door, gap, arena and prop footprint as multiples.
   Required traversal ≤ ~0.7× measured capability; ~0.95× only for
   optional challenge. Re-measure after any movement change.
2. **Blockout.** Primitives/grey tiles at true scale, true collision,
   no materials/props. Question: does it flow, can I find my way,
   are distances/timings right? Gate: traversal + critical path work.
3. **Greybox.** Neutral value materials, placeholder light/shadow,
   stand-in enemies/interactables, height layers. Question: does it
   read, do encounters work, is pacing right? Gate: playtest holds.
4. **Playtest uncoached.** Watch silently; hesitation = readability
   gap, wrong turn = navigation gap, repeated death = telegraph/
   arena gap, skipped branch = reward-signposting gap. "Where do I
   go?" is the finding, never answer it mid-test.
5. **Art pass last**, serving the proven layout. Re-run every check
   after any geometry change; art must strengthen guidance, not hide it.

Iterate blockout↔playtest many times; changing a grey box is minutes.

## Layout grammar

- **Critical path** always legible from every decision point; optional
  branches loop back forward, avoid dead-end backtracking. Breadcrumb
  side routes with a visible reward at the mouth.
- **Room/zone graph as data:** nodes, exits (direction as usable:
  two-way vs one-way drop), what each exit needs, what each node
  grants. Validate reachability tracking held keys/abilities in order
  — connectivity alone passes while a key sits behind its own door.
  Also check every one-way landing can return to save/exit. Any
  failure is a soft-lock; fix before art.
- **Gating with intent:** keys, abilities, story resonance, one-way
  drops (telegraphed before committing). Never hide mandatory
  progression like a secret. Consumable keys/re-locking doors need
  explicit state in the graph check.
- **Structure types:** linear, loop, hub-and-spoke, gated shortcut
  (best secret reward: reshapes the level), arena chain. Pick per
  zone purpose; write it in the brief.

## Guidance without arrows

- **One landmark per area** (tower, shrine, spire, banner road):
  large distinct silhouette the player orients by; self-locating
  beats a minimap. Frame it in arches/doorways at decision points.
- **Sightlines steer:** reveal objective at the decision moment,
  block distracting views, converging lines (roads, rails, banners,
  light shafts) point along the intended route.
- **Light/value leads:** path/objective/exit brightest and highest
  contrast; dead ends dim. Placeholder lighting is a greybox tool.
- **Reserved accent:** one colour/trim means exactly "interact / go
  here", never decorative. Inconsistent affordances lie to the player:
  what looks climbable/walkable/blocking must behave that way always.
- **Deny wrong turns visually** (dim gap, rubble, not-a-path material)
  rather than invisible collision. Lost player = readability bug,
  not player error; fix space before adding waypoint arrows/text.

## Pacing and encounters

- **Intensity graph for the whole level** as data: beats with type
  (teach/rest/combat/climax) and intensity 0–1. Sawtooth trending up:
  peak → breather (safe, low stimulus, save/restock) → higher peak.
  Check: no long high runs, rest before climax, opens with teach.
  Sustained peak = fatigue/flat noise; sustained calm = boredom.
- **Teach through space:** introduce (safe, cannot kill) → develop
  (real, low stakes) → twist (rule bends) → combine (mastery test).
  Never test a mechanic first where it kills.
- **Arena = composition × space × objective × resources.** Match
  sightline/lane length to threat range; melee needs room to flank,
  ranged needs lanes+cover rhythm; chokepoints need release valves;
  height/terraces for pressure and reward; resources placed to pull
  movement through space, not camping. Vary encounter length/spacing.
- Contrast modes: open↔tight, combat↔traversal↔quiet, fast↔slow.

## Depth, camera, collision, sorting (2.5D/isometric)

- Flat = same value everywhere + no height + no shadow. Fix in
  greybox: ground darkest, props mid, characters brightest; raised
  terraces/walls/stairs/cliffs with readable edges; background layer
  (ruins/mist, lower contrast), foreground occluders (sparse, never
  hiding gameplay), contact shadows under every actor/prop.
- **Collision contract per object:** footprint = foot box only, not
  sprite bounds. Every prop declares walkable/blocking/occluder.
  Test walk routes hugging every prop type; clipping through or
  invisible walls both fail.
- **Sorting by foot Y** (pivot at feet), tested walking behind/in
  front of tall props, stairs and terraces. Sorting bugs are level
  bugs, not art polish.
- **Camera is level design:** follow with deadzone (focus moves only
  by overflow beyond the box) + eased lookahead in move direction,
  manual clamp of the view (not centre, never Confiner2D) to level
  bounds, frame-rate-
  independent smoothing (`1-exp(-rate*dt)`/SmoothDamp, LateUpdate,
  interpolated target at 60 Hz sim/120 FPS render), hard-cut on
  teleport/respawn, shake as offset last. Never parented to player,
  never fixed per-frame lerp. Test all directions + corners + arena
  edges, headless trail-distance at two frame rates; objective/
  landmark visible at decision points; HUD/touch zones never cover
  the critical path or telegraphs. If camera does not follow, the
  level is broken regardless of art. Detail: `../eclipsia_game_dev/design-specs.md`
  Camera follow section (camera-systems selective merge 2026-12-26).

## Visual iteration method (screenshot discipline)

Distilled 2026-12-26 from Serion89/gamedev (MIT) + create-game-assets
(Apache-2.0), own wording. For flat/random/mish-mash verdicts:

1. Fixed cameras: same scenes/positions before and after, phone size.
   No moving the goalposts between shots.
2. Name what is wrong in plain words first (value, height, shadow,
   palette, clutter, path) — diagnosis before changes.
3. Change one thing at a time; batch only proven-independent fixes.
4. Show before/after side by side with frame time + renderer/draw
   counts; if the new look costs performance, optimise it back.
5. Work from Neonyne's reference picture, not generic "better".
   Agent cannot hear/feel: audio, controls, fun need Neonyne/device.
6. Assets: approve seed at game scale, families from seed not last
   output, manifest with collision role/licence/status, reject fake
   transparency/pseudo-pixel/halos, contact sheet + in-game native
   capture before calling production.

## Open world: seamless chunks, invisible streaming

Neonyne direction 2026-12-26: Eclipsia is open world, not small
room chunks the player feels. Chunks exist only as a loading
unit; the player walks one continuous world. Distilled own
wording from Nice-Wolf unity-level-design (MIT), jammyfu
world-streaming (MIT) and Godot open-world concepts (LGPL-3.0,
concepts only, Godot specifics stripped) — THIRD_PARTY.md.

- **Cell = load unit, never a room.** Partition each region into
  spatial cells sized from measured traversal: a cell crossing at
  run/dash speed must take clearly longer than its worst measured
  load+activate time on POCO, with margin. Author in greybox as
  one continuous layout first, cut into cells after; paths,
  landmarks, arenas and sightlines ignore cell borders.
- **Overlap seams.** Neighbouring cells overlap by at least the
  camera half-view plus lookahead, so ground/props/occluders
  exist on both sides of every border before crossing. Shared
  border props have one owner cell and stable IDs — never
  duplicated, never popping at the seam. Test walking every seam
  both ways, diagonally, dashing, and standing on the border.
- **Predictive residency.** Load set = current cell + neighbours
  in view + cells the player will enter within ~2 s at current
  velocity (dash included) + quest/sanctuary pins. Radius alone
  is not a guarantee; size from authored max speed × measured
  load latency. Prioritise collision/ground, then gameplay
  actors, then decoration/audio.
- **Hysteresis.** Unload radius larger than load radius, plus a
  minimum residency time, so border pacing never thrashes
  load/unload. Bounded activation queue: spread instantiation
  over frames inside a ms budget, never one big synchronous
  spike; deferred activation until collision-ready.
- **States, one authority.** Requested → data-ready →
  collision-ready → active are separate gates; one streaming
  manager owns residency, refcounts shared dependencies, dedupes
  shared atlases/materials. Stale requests (fast travel, death,
  direction reversal) are cancelled/invalidated by epoch, never
  activated late.
- **Unity route:** persistent base scene (player, camera, HUD,
  managers) + Addressables additive cell scenes, async load/
  unload, handles released on eviction. No synchronous scene
  loads in traversal, no loading screen inside a region.
  Fast travel/death: prepare and validate destination cell
  first, keep source recoverable until commit, hard-cut camera.
- **Failure is visible, not silent:** if residency cannot keep
  up, slow traversal honestly (gate, sanctuary transition) —
  never invisible walls, missing floor, or silent time dilation.
- **POI density over map size (canonical cadence).** A meaningful
  POI/landmark/encounter/secret/story beat (minor tier or above,
  `poi-placement-merge.md`) roughly every **30 s of route travel**
  (target; p90 dead time ≤45 s inside declared density — micro
  pulls every ~10–15 s are signposts, not POI payoffs, and do not
  reset this clock); empty walking is a design bug. Illustrated
  map reveals by exploration/landmarks; POI discovery persists.
- **Delta persistence.** Save only changes (collected, cleansed,
  opened, defeated, discovered) keyed by stable IDs, never whole
  cell state. Persist dirty-cell deltas before eviction or pin
  the cell; a collected reward never respawns because its cell
  reloaded. Cross-cell actors transfer ownership atomically
  under stable IDs; quest-pinned entities are never evicted.
- **Distance behaviour:** far cells resident-but-inactive;
  AI/physics/animation tick rates scale with distance and stop
  outside active range, but telegraph fairness in active combat
  never degrades. No floating origin/HLOD needed at Eclipsia
  scale unless measurements say otherwise.
- **Proof:** residency trace on POCO (resident vs active cells,
  queue backlog, activation latency, peak memory, frame-time
  p95/max while sprinting/dashing across seams and fast
  travelling). Greybox the streaming with grey cells first:
  seamless feel proven before art, same gates as layout.

## Unity world-building gaps (2026-12-26 selective merge)
Own wording from scenario-labs/skills
`scenario-unity-world-building` (MIT, HEAD 2089362); gaps
only — greybox/streaming/residency already held above.
- **Structure → regenerable content → proof:** authored
  structure first, generated dressing must be regenerable
  from seed/rules (never hand-edits inside generated output
  that a regen would silently erase), then proof tour.
- **Fit proof, three bodies:** character fits every space
  (radius/height/slope/step), camera fits every doorway/
  occluder gap at follow extremes, player can reach every
  required point — raycast/NavMesh-path/capture evidence,
  not eyeballing. A space failing any fit is a layout bug,
  not an art problem.
- **Level gym:** one small test scene holding every
  traversal/combat verb at min/max metrics (narrowest gap,
  tallest terrace, longest dash) reused as regression proof
  whenever controller/camera metrics change.
- **Streaming only if measured:** split cells/proxies only
  when scene report + POCO memory/frame data demand it;
  gate = seam sweep returns memory to baseline, integrate
  marker inside frame budget. Reject: Terrain/heightmap/
  ProBuilder/Splines adoption (2.5D sprites, Built-in RP),
  URP assumptions, Scenario MCP/scripts/install.

## World/level/open-world gaps (2026-12-26 selective merge)

Own wording from rondorkerin/gamestack `open-world-design`
(MIT) and jarrodmedrano/jarrod-claude-skills `level-design`
(MIT; Burgess open-world planning + hiding linearity) —
THIRD_PARTY.md. Gaps only: landmarks, sightlines, reserved
accent and POI density already held above.

**Exploration pull (attractor loop, not waypoint push).**
- Chain attractors: from every POI arrival point, at least
  one next thing worth investigating is already visible
  (silhouette, motion, light, smoke, sound) before any map
  check. Audit by standing at each POI in greybox and
  listing what pulls next; an arrival with no onward pull
  is a dead node, fix the sightline not the HUD.
- Curiosity contract: anything that looks promising pays
  off on arrival (content, resource, knowledge or a view
  that reveals the next pull). One empty hilltop/ruin
  teaches the player to stop exploring — never dress a
  lure with nothing behind it.
- Occluder masses (triangle rule, isometric form): a tall
  ruin, terrace or tree mass partly hides what is behind
  it, promising more than it shows; route around it or up
  its stairs resolves the curiosity and earns the vantage.
  Fully visible = no pull; fully hidden = no promise.
- Wonder→fear gradient: spatial pacing across a region,
  not just encounter intensity — safe/warm near sanctuary
  and settlement, stranger and more dangerous with
  distance/depth, readable before it is lethal.
- Icon-vomit test: map/HUD marks only what the player has
  discovered or been told in-world; if playtesters follow
  markers instead of looking at the world, remove markers
  before adding guidance. Checklist disclosure turns
  exploration into task management.

**Signal colour registry.** Extends the single reserved
accent into a written table, one meaning per hue, audited
per region: e.g. interact/go, sanctuary/safe, danger/
corruption, secret anomaly — each with its Eclipsia palette
value, never used decoratively, never two meanings sharing
a hue. Corruption purple and Elyra's white crystals stay
distinct from every signal. Test at phone size, in
greyscale (value/silhouette must still carry it) and for
colour-vision deficiency (shape/motion backup cue).

**Burgess master list (world planning as data).** Three
living artifacts, updated every pass, none of them a
second canon tree:
1. World map: subregions, anchor locations, orienting
   landmarks, natural boundaries (cliff, water, corruption
   front) preferred over artificial walls.
2. Master list table: every location one row — stable ID,
   coordinates/cell, region, type, footprint, difficulty,
   quest/story link, landmark it orients by, status/pass,
   owner. Scatter-plot rows over the map image and filter
   by type/difficulty/status to see clustering, dead zones
   and over-dense checklist areas before building them.
3. Directory: one short page per location — purpose,
   status, walkthrough of the intended experience, known
   issues, to-do. A location with no directory entry does
   not get built; a stale entry is a planning bug.
Density is declared per subregion type (settlement dense,
wilds sparse, battlefield in between), not uniform —
the canonical ~30 s POI cadence (above) is the travel-feel
check inside each declared density, not a global quota.

**Hiding linearity (chapter spine inside open world).**
The story route may be fixed; the player must still feel
they chose it. Techniques, in preference order: real
micro-choice (fork that rejoins, order of two objectives,
route width with optional detours that pay), narrative
lures (visible goal/story hook pulling forward), in-world
signage and signal colour, a guide/companion or a fleeing
enemy to follow, and only rarely time pressure. Barriers
that enforce the spine must be diegetic and legible before
commitment — collapsed bridge, corruption wall, cliff,
guarded gate with a stated reason. Never invisible walls,
flimsy barriers a hero could step over, arbitrary locked
doors, or blocking a path only as the player approaches
it. Test: uncoached players describe the route as their
own choice; "on rails" comments or repeated testing of
the barrier = redesign the lure/barrier, not more markers.

## POI placement: quantitative method (2026-12-26)

Detail: `poi-placement-merge.md` in this folder — open it
before placing POIs/settlements/routes in any region.
Gaps only, own wording (THIRD_PARTY.md): POI tiers
(anchor/major/minor/micro, anchors authored story-first,
scatter last and never over authored sites); suitability
scoring with hard rejects + per-type weights and a recorded
reason per winner; spacing in path travel time, not
Euclidean; Poisson-disc masked candidates with variable
radius from declared density, deterministic by stable ID;
dead-time coverage heatmap (p50/p90/max, cold zones fixed
or explicitly justified); route network = Delaunay
candidates → spanning backbone + loop edges → A* terrain
cost with reuse discount for shared trunks, road hierarchy
spoke/ring → local → desire line; visibility graph gate
(no orphan arrivals, no payoff-less lures, decision
census); encounter pockets as habitat POIs; staged
validation gates (graph → spacing/coverage → visibility →
plausibility → streaming → greybox playtest), stop at first
failure, heatmaps at fixed scale/legend as evidence.

## Secrets and rewards

Reward observation, not pixel-hunting: breadcrumb (glint, seam,
out-of-place object, visible impossible geometry). Best optional
reward behind biggest optional risk, both visible before committing;
critical path rewarding alone. Vary: power, resources, lore,
shortcut, spectacle.

## Playtest evidence

Record: first confusing fork, hesitations, wrong turns, deaths by
location, skipped branches, time without a decision, cold zones
never entered. Fix by re-lighting/landmark/reward or cutting space.
Self-test cold (no debug aids, deliberate wrong turn + recovery)
plus one uncoached tester/agent probe before art sign-off.
Static ≠ runtime ≠ visual ≠ device; skipped check ≠ pass.

## Anti-patterns

Art-first; random scatter; obvious-to-author; waypoint patch over
readability failure; flat pacing; backtrack padding; teaching by
killing; accent colour everywhere; unfindable secrets; eyeballed
metrics; invisible collision; dressing before playtest.

## Checklist

- [ ] Metrics measured from real controller, written, geometry in multiples
- [ ] Blockout proven before greybox, greybox proven before art
- [ ] Graph reachability + soft-lock + one-way return checks pass
- [ ] Critical path legible at every fork; one landmark per area
- [ ] Intensity sawtooth, breather before climax, teach-first beats
- [ ] Arena sightlines/flanks/release valves match threat ranges
- [ ] Value hierarchy, height layers, contact shadows: not flat
- [ ] Foot-box collision + foot-Y sorting walk-tested, no clipping
- [ ] Camera follow/deadzone/lookahead/clamp tested all directions
- [ ] Uncoached playtest logged; hesitations/deaths/skips fixed in grey
- [ ] Secrets breadcrumbed, mandatory path never hidden
- [ ] Open world: cells invisible, overlap seams walk-tested,
      predictive load + hysteresis, no pop-in/hitch on POCO
- [ ] POI/landmark cadence ~30 s route travel (p90 ≤45 s);
      delta persistence by
      stable ID survives cell unload/reload and fast travel
- [ ] Attractor loop: every POI arrival shows a next pull;
      every lure pays off; markers discovered-only, no icon vomit
- [ ] Signal colour registry: one meaning per hue, greyscale +
      colour-vision backup cue, corruption/Elyra hues distinct
- [ ] Master list + directory current; scatter plot shows no
      undeclared dead zones or checklist clusters
- [ ] Linear spine hidden by choice/lures/diegetic barriers;
      no invisible/flimsy barriers, no "on rails" in playtest
- [ ] POI tiers budgeted; anchors authored with founding
      reason, scatter seeded/masked, never over authored sites
- [ ] Suitability + travel-time spacing + dead-time coverage
      heatmap pass; cold zones fixed or justified in writing
- [ ] Route graph: backbone + loops, shared trunks, junction
      pulls visible; visibility graph has no orphan arrivals

## Top-shortlist additions
Cell-centre mapping, manual camera view clamp per area (never
Confiner2D — `../eclipsia_game_dev/design-specs.md` Camera follow),
marker validation, visual QA capture matrix, accessibility findings.

## Isometric specifics (2026-12-26 selective merge)

Detail: eclipsia_game_dev/isometric-merge.md. Gaps only:
round-trip cell↔world↔screen picking gate (negative/edge/
corner cells), no magic offsets; multi-tile props/buildings
sort by front-most occupied tile with deterministic tie-breaks,
walk-tested four sides + diagonal corners; footprint in tiles
+ anchor + collision declared before prop/building art;
seamless terrain = identical diamond shape/edge first, surface
second, nothing tiling-breaking baked in, 3+ terrains panned
together; autotile scheme chosen by corner needs (47-tile
default, cardinal-only concave corners wrong), transition
inventory counted before painting, interior variants seeded
by cell hash never re-rolled on reload; pathfinding in grid
coords over walkable layer, diagonals never cut blocked
corners, bounded search, smoothing only with foot-radius
sweep, grid path guides steering not replaces it; map layers
ground/transition/objects/walkable/height separate, stable
tile IDs, versioned+validated, scene stays source of truth.
No router/Godot/Canvas/ComfyUI.

## Encounters/dungeons additions (2026-12-26)
Detail: eclipsia_game_dev/encounters-balance-merge.md. Encounter
card + one pressure source at a time, role = distinct answer,
spawn fairness (visible/told, telegraph cap by arrival), arena
sized from boss projected reach + two escape routes, dungeon
role-graph (loop + optional branch, route past optional boss),
carve order hazards→connectors→crossings→interiors, clearance
erosion proof, separate RNG streams, cutaway from same data.

## Reference

- `templates/greybox-brief.md` in this folder: one-page zone brief (metrics, graph, beats, camera, checks, playtest log). Open it when starting a level/zone layout.
- `THIRD_PARTY.md` in this folder: sources/licences for the selective merges above. Open it when crediting or re-checking a source.
