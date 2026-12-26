# PLACEHOLDER environment art — Framework V2 ticket B

**Placeholder only. Not production art. Do not add to the Final Assets Space.**
Old production assets were deleted 2026-12-26 and were not restored or reused;
this set was generated from scratch for the greybox S-curve
(crater → sanctuary → clearing).

- Isometric dimetric 2:1, **PPU 48**, point filter, no compression (see `.png.meta`)
- Ground tiles 96×48 diamond, pivot centre, detail kept off edges (seamless)
- Props foot-centre pivot (8 px foot row), 1 px dark-plum outline,
  light above/front-left, separate contact shadows
- West palette: warm cracked stone, white marble + vines, golden shrine,
  navy banners with red cross (**red rationed to the banner only**),
  green reclaiming grass, **purple corruption pools — no white**
  (white crystals belong to Elyra)
- `env_placeholder_manifest.json`: name, size, pivot, footprint (tiles),
  occluder, blocking, palette hexes
- Regenerate: `make_env_placeholder.py.txt` (deterministic, seeded;
  note it rewrites `.meta` GUIDs — re-run only before wiring references)
- Validate: `validate_env_placeholder.py.txt` (palette / isolated-pixel /
  seam / red-ration / alpha checks)
- Contact sheet for verdict: `~/workspace/your_files/eclipsia-env-placeholder/`

## PLACEHOLDER environment set (16 sprites, this ticket)

Simple readable procedural set matching Elyra A (porcelain mourner: silver,
black/red lining, WHITE crystals) + Western battlefield. Placeholder only,
not production, not for Final Assets Space, no code integration done.

- Tiles 96x48 iso diamond, pivot centre (48,24): `tile_stone`, `tile_grass`,
  `tile_dirt_path`, `tile_sanctuary_floor`, `tile_crater`
- Props 96x128 cell, foot pivot (48,120), sort by foot Y: `prop_column`,
  `prop_banner` (navy, red cross), `prop_wagon`, `prop_tree`, `prop_bush`,
  `prop_grass_tuft`, `prop_rubble`, `prop_grave`, `prop_sanctuary_shrine`
  (gold pediment, white crystal, red lining drape), `prop_corruption_pool`
  (purple, distinct from white crystals/red), `prop_white_crystal_cluster`
- 1px dark-plum outline #2B1A2E, front-left light, 48 PPU, transparent alpha,
  baked soft contact shadow under props
- Generator: `generate_placeholder_environment.py` (deterministic PIL,
  seeded; regenerates PNGs + json + sheets + validation)
- Pivots/roles/grid: `environment_placeholder.json`
- Resources sheet (clean 4x4 grid, 96x128 cells, tiles centred):
  `Assets/Resources/Placeholder/environment_placeholder_sheet.png`
- Labelled show sheet (white + dark): `~/workspace/your_files/placeholder-art/environment-sheet.png`
- Validation: 16 assets (5 tiles + 11 props), exact sizes, alpha present,
  plum outline present, blue-dominant 2.97% (navy banner only), teal 0.00%

## PLACEHOLDER West set (16 sprites, West map props pass)

Fills the West kinds that rendered grey quads. Same style/palette/pivots
as above; placeholder only, not production, not for Final Assets Space.

- Props 96x128, foot pivot (48,120): `prop_house_briarford` (cream +
  terracotta roof), `prop_house_millow` (timber + straw roof, grain
  sacks), `prop_house_veywatch` (stone + slate roof, navy banner),
  `prop_signpost`, `prop_gate_marble`, `prop_wall_marble`,
  `prop_fence_wood` (wall/fence repeat along long footprints in the
  builder), `prop_marker_villager` (generic stand-in, not a character),
  `prop_tree_dead`, `prop_stall_market`, `prop_crystal_corruption`
  (**purple** — white crystals stay Elyra's)
- Tiles 96x48 iso diamond: `tile_field`, `tile_corruption_ground`,
  `tile_village_plaza`, `tile_graves_ground`, `tile_road`
- Generator: `generate_west_placeholder.py` (deterministic PIL; also
  writes `.meta` files, the Resources sheet and the contact sheet)
- Pivots/roles/grid: `west_placeholder.json`; Resources sheet:
  `Assets/Resources/Placeholder/west_placeholder_sheet.png`
- Mapping (zone/kind -> sprite, pure + self-tested):
  `Assets/Data/PlaceholderVisualMap.cs`; validate:
  `Tools/validate_west_placeholder.py`
- Contact sheet (PIL replica, light + dark + zone vignettes, NOT a Unity
  screenshot): `~/workspace/your_files/west-placeholder/west-placeholder-contact-sheet.png`
- Validation: 16 assets (5 tiles + 11 props), exact sizes, plum outline,
  diamond-clipped tiles, blue-dominant 3.26% (navy banner only), teal 0%
