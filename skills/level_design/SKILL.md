# Level Design — greybox first

## Contract

- **Purpose:** isometric level design, greybox, navigation, encounters spaces.
- **Activation:** level/map/arena/hub/dungeon/open-world, flat/clipping/camera. Routing: `../SKILL_ROUTING.md`.
- **Required inputs:** player metrics, zone brief, project canon if any.
- **Procedure:** greybox, playtest uncoached, art last.
- **Constraints:** no clipping, camera follows, no soft-lock, depth readable.
- **Expected outputs:** greybox + playtest evidence.
- **References (load selectively):** `poi-placement-merge.md`, `open-world-streaming.md`, `settlement-and-natural-world-design.md`, `world-region-production-system.md`, `../../docs/ART_AND_LEVEL_DESIGN_BENCHMARK.md` (mandatory for Eclipsia environment art, composition, wall/terrain kits or first-area improvements).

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

Index: `~/workspace/custom-skills/INDEX.md`. Flat/clipping/camera → Depth/camera section below. POI/open-world placement → `poi-placement-merge.md`. Cities, settlements or natural regions → `settlement-and-natural-world-design.md` and `world-region-production-system.md`. Eclipsia map → also `../eclipsia_game_dev/isometric-merge.md` and `../../docs/ART_AND_LEVEL_DESIGN_BENCHMARK.md`. Combat numbers → not here, project skill.

- [Rule zero](#rule-zero)
- [Pipeline with gates](#pipeline-with-gates)
- [Layout grammar](#layout-grammar)
- [Guidance without arrows](#guidance-without-arrows)
- [Pacing and encounters](#pacing-and-encounters)
- [Depth, camera, collision, sorting (2.5D/isometric)](#depth-camera-collision-sorting-25disometric)
- [Visual iteration method (screenshot discipline)](#visual-iteration-method-screenshot-discipline)
- [Open world: seamless chunks, invisible streaming](#open-world-seamless-chunks-invisible-streaming)
- [POI placement: quantitative method](#poi-placement-quantitative-method-2026-12-26)
- [Settlement and natural-world design](#settlement-and-natural-world-design)
- [World-region production system](#world-region-production-system)
- [Unity world-building gaps (2026-12-26 selective merge)](#unity-world-building-gaps-2026-12-26-selective-merge)
- [World/level/open-world gaps (2026-12-26 selective merge)](#worldlevelopen-world-gaps)
- [Secrets and rewards](#secrets-and-rewards)
- [Playtest evidence](#playtest-evidence)
- [Anti-patterns](#anti-patterns)
- [Checklist](#checklist)
- [Top-shortlist additions](#top-shortlist-additions)
- [Isometric / encounter summaries](#isometric--encounter-summaries)
- [Reference](#reference)


## Eclipsia comparative art and level-design standard

For Eclipsia environment art, wall/terrain kits, area composition, encounter layout or first-area improvements, read `../../docs/ART_AND_LEVEL_DESIGN_BENCHMARK.md` before proposing changes. Use its benchmark set as a source of principles, not assets to imitate:
- Children of Morta: rich isometric environment craft, animation quality and modular wall geometry.
- Hyper Light Drifter: silhouette/value hierarchy and restrained visual signals.
- Eastward: environmental storytelling and material-specific detail.
- Unsighted: meaningful loops, multiple approaches and spatial reward.

Translate those principles into Eclipsia's own palette, Elyra identity, 256 PPU world-art standard, first-area reference and pure-2D constraints. Do not copy another game's art motifs or introduce generic procedural clutter.

A level-art proposal must identify: focal landmark, route grammar, quiet combat ground, story evidence, secondary silhouette, material language, optional branch payoff and repetition risks. A level proposal must also prove route graph, actor fit, camera framing, collision/sorting, telegraph visibility and uncoached playtest behavior. More detail alone is not an improvement.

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

Continuous movement, invisible streaming cells, no room walls; meaningful POI pull roughly every 30s travel, p90 dead time <=45s. Detail: `open-world-streaming.md` (open for streaming/cell/Addressables tickets; Addressables timing for Eclipsia is owned by `../eclipsia_game_dev/performance-and-packages.md` — not a Gate 1A blocker).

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

## World/level/open-world gaps

Detail: `open-world-gaps.md` (open for open-world/settlement/master-list tickets).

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

## Settlement and natural-world design

Read `settlement-and-natural-world-design.md` for natural landform, ecology, site selection, city districts, street hierarchy, regional morphology and lore-shaped recovery. Read before placing or redesigning any named settlement or expanding a region.

## World-region production system

Read `world-region-production-system.md` for the gated canon → landform → anchors → routes → districts → ecology → greybox → art workflow, agent roles and region/city PR evidence. Use `templates/region-design-brief.md` and `templates/settlement-brief.md` as required planning inputs.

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
- [ ] Landmark hierarchy, route grammar, authored story evidence and intentional negative space
- [ ] Repetition audit: no distinctive prop/landmark stamping or random scatter
- [ ] Optional branches show a promise and deliver a meaningful payoff
- [ ] Combat-safe ground, telegraph visibility and dodge clearance verified at phone size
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

## Isometric / encounter summaries

Detail: `isometric-encounters-summary.md` and canonically `../eclipsia_game_dev/isometric-merge.md` / `../eclipsia_game_dev/encounters-balance-merge.md` for Eclipsia numbers. Open only for iso-math or arena/dungeon tickets.

## Reference

- `templates/greybox-brief.md` in this folder: one-page zone brief (metrics, graph, beats, camera, checks, playtest log). Open it when starting a level/zone layout.
- `templates/region-design-brief.md`: macro landform, ecology, canon and route planning. Use before POI placement in a new region.
- `templates/settlement-brief.md`: founding logic, city/district morphology, streets and gameplay graph. Use for every named settlement.
- `settlement-and-natural-world-design.md` and `world-region-production-system.md`: detailed design standard and production gates.
- `THIRD_PARTY.md` in this folder: sources/licences for the selective merges above. Open it when crediting or re-checking a source.
