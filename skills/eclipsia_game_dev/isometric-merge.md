# Isometric selective merge (2026-12-26)

> **Two PPU tiers (2026-12-26, supersedes any single-tier PPU48 statement below):** 48 characters/tiles/UI/VFX; 128 HD detailed props with declared height. See `pixel-rig-spec.md`.

Own wording, gaps only. Eclipsia: Unity, dimetric 2:1, PPU 48,
foot-centre pivot, continuous movement (not tile-stepping),
open-world cells invisible. Existing rules win: one
`CellToWorld` centre mapping (tea-x), Sort Point=Pivot +
transparency axis, canonical sorting layers below, foot-box
collision, greybox first. No router, Godot, or Canvas renderer.
Map source of truth: Tiled authoring, Unity import (Map data).

## Coordinate authority (grid math)

- One derived transform owns placement, telegraphs, picking and
  path conversion; the imported Unity `Grid`/`Tilemap` is that
  runtime transform (authored in Tiled, see Map data) —
  never hand-roll a second grid↔screen formula beside it.
  Reference shape only: screen offset grows with (col−row)
  horizontally and (col+row) vertically at half tile size.
- No magic pixel offsets to make it "look right": offsets break
  on resize/zoom/aspect. Fix tile W/H (2:1), origin and anchor
  (cell centre for Eclipsia) in the tile spec, derive the rest.
- Round-trip test is a gate: cell → world → screen → cell
  returns the original cell, including negative coordinates,
  map edges and diamond corners. Picking uses the inverse
  transform with explicit rounding; unrounded picking selects
  the wrong cell near edges. Tall-sprite picking resolves to
  its footprint/interact volume, not sprite alpha, unless the
  interact design says otherwise.

## Depth sorting and occlusion

**Canonical sorting-layer list (single source; other files point
here, never restate):**
Background → Ground → GroundDecals (contact shadows/telegraphs) →
WorldPropsLow → Actors (Y-sorted props/actors within the band;
multi-part actor under one sortable root) → WorldPropsHigh → VFX →
UIWorld (level/weakness labels, floating text) → UI.

- Sort key comes from the anchor/footprint, never sprite
  centre or raw screen Y alone. For multi-tile props and
  buildings the key is the front-most (southmost) occupied
  tile; centre-keyed buildings draw over Elyra standing
  behind their front wall and under her in front of it.
- Deterministic tie-breaks: depth, then height band, then
  stable ID — never creation order that changes per load.
  Static props sort once; movers re-sort on movement (Unity
  transparency sorting does this; do not add a per-frame
  manual sort of the whole scene).
- Very tall structures: split into stackable slices, low/
  cutaway south walls, or fade foreground occluders (existing
  rule) — pick per building in greybox, not after art.
- Proof: walk all four sides plus diagonal corners of a tree,
  wall, building, stairs and terrace edge; sorting correct in
  front, behind and beside, at dash speed, no popping.

## Footprint before art (buildings/props)

- Every building/prop declares before generation: footprint
  in tiles (W×D), height-to-base ratio, anchor at the
  front-bottom of the footprint, collision = footprint (not
  sprite bounds), contact shadow separate from the sprite.
- Eyeballed footprints break collision and sorting together;
  a beautiful building with no tile footprint is not an asset.
- One style/light/scale across a set (existing seed/manifest
  discipline); verify a character in front of and behind each
  building type before the set is production.

## Seamless terrain

- Seamlessness is shape consistency before texture: every
  ground tile in a set shares the exact diamond geometry,
  edge profile and thickness; vary only the surface. Mixed
  shapes/angles cannot be textured into seamlessness.
- Nothing baked into a ground tile that breaks tiling: no
  edge rim/trim that doubles at borders, no stray props,
  buildings or shadows. Decoration is a separate layer.
- Proof: 3+ terrain types together in one test map at native
  size, slow pan across borders and streaming-cell seams —
  no seam, gap, colour step or halo. Judge in motion, not
  only in a still (shimmer rule).

## Tile design and autotiling (art structure)

- Choose the neighbour scheme by corner needs, and count the
  art cost before painting: cardinal-only (4-bit, 16 tiles)
  is cheap but concave corners read wrong; conditional-
  diagonal (47-tile) is the default for Eclipsia terrain
  transitions; full 8-neighbour blob only if generated, never
  hand-painted tile by tile.
- Transition inventory per terrain pair before art: cardinal
  edges, outer (convex) corners, inner (concave) corners,
  T/X junctions (skip only by recorded decision). Missing
  inner corners are the classic "missing piece" bug.
- Modular base + composite decoration: autotiled ground
  layer, larger decoration sprites spanning tiles on top,
  foreground accents last. Decoration spanning tiles needs
  explicit collision footprint and sort anchor (above).
- Interior variants break repetition: 3–5 variants of the
  fully-surrounded tile, weighted (common dominant, rare
  rare), chosen by deterministic seeded hash of cell
  coordinates — never re-rolled per load, or the world
  flickers between visits and streaming reloads.
- Atlas bleeding: 1–2 px padding/extrude around tiles;
  sub-pixel placement gaps are tested under the real camera
  (interpolation vs pixel-snap decision), not assumed away.
- 9-slice only for stretchy walls/panels with fixed corners;
  never stretch pixel tiles non-integer to fit a layout.

## Pathfinding on the iso grid

- Search in grid coordinates over a walkable layer, never in
  screen pixels. Declare 4-way or 8-way neighbours; 8-way
  diagonals never cut a blocked corner (both adjacent
  cardinals must be passable) or units clip through walls.
- Admissible heuristic matched to movement (octile for
  8-way); bounded search with a node budget — unbounded
  search on an open-world cell freezes the frame. Repath
  when map or target changes, not every tick.
- Path returns grid tiles, converted through the one mapping;
  smoothing/string-pulling only with line-of-sight plus
  foot-radius collision sweep, or smoothed paths hug corners
  Elyra/enemies cannot actually pass.
- Eclipsia guardrail: grid path is a guide for AI steering;
  continuous collision/steering stays final authority. Elyra
  never tile-steps. (A* oracle rule already in `ui-systems-specs.md`.)

## Map data

- Layers stay separate: ground, transitions, objects,
  walkable/collision, height. Gameplay metadata (type,
  walkable, cost, height band) lives apart from visuals;
  tiles referenced by stable ID/atlas index, never raw pixel
  coordinates. Version the format; validate dimensions and
  index range on load, fail loudly.
- **Source of truth (canonical): Tiled authoring, Unity import.**
  `.tmx`/`.tsx` in the repo are the authored map source (apps
  pipeline: Tiled maps, LDtk cut); Unity `Grid`/`Tilemap` scenes in
  Addressables streaming cells are the generated runtime
  representation — imported/regenerated, never hand-edited as a
  second source that can drift from Tiled. Importer adoption
  (SuperTiled2Unity candidate or custom) still needs its
  PPU48/dimetric proof ticket + Neonyne go (`2d-skills-merge.md`);
  until it lands, hand-built Tilemap greybox is provisional test
  geometry, not map canon.

## Rejected

Router/meta-skill, Godot TileMapLayer/Y-sort APIs, Canvas2D
renderer and its performance rules, ComfyUI/SDXL prompts,
checkpoints, LoRAs and farm-game painterly style, 8-direction
character generation (Elyra is 16-dir part rig), pan/zoom
camera (follow camera is locked), hex/square grids,
platformer slopes, LDtk/Tilesetter adoption without a
tool-evaluation ticket, install scripts. (Tiled itself is the
canonical map authoring tool — Map data above; only its Unity
importer route is gated.)

## Pixelfx-iso gaps (2026-12-26 selective merge)
Own wording from faustobdls/pixelfx_iso (MIT, HEAD 6ea0fed);
gaps only — projection/sorting/depth already held above.
- **Height is data, not drawing:** every prop/VFX/telegraph
  carries a ground footprint + height band (zScale in tile
  units). A raised effect sorts and collides by its ground
  footprint, never by where its pixels land on screen; a
  shard arc over a wall is legal only if its footprint path
  is. Height bands named (ground / waist / overhead), not
  free floats, so sorting tie-breaks stay deterministic.
- **Volumetric VFX in iso:** effects built as stacked iso
  layers/extruded shapes (top lightest, sides stepped darker,
  locked light) read as volume; a flat billboard slash reads
  pasted-on. Convert a 2D effect by re-projecting its shape
  onto the ground plane + height layers, not by rotating the
  sprite. Telegraphs stay ground-projected and exact —
  volume never widens/narrows the true hit footprint.
- **Pitched acts:** a character act pitched toward/away from
  camera (lunge, knockback, falling) keeps foot anchor on the
  ground point and foreshortens by the 2:1 ratio; shadow stays
  at the ground point, separating as height rises — that
  separation is the height cue, so never bake it into sprite.
- Reject: pixelfx CLI/library adoption, its tile size (16px
  half-tile) vs Eclipsia PPU48 contract, 8-direction acts
  (Elyra 16-dir part rig), scripts/install.
