# Eclipsia Chapter 1 — West environment FINAL set

**Label:** FINAL production assets (Neonyne final-only scope 2026-12-26),
wired in-engine at authored PPU48 scale 1, no placeholder fallback.
Remaining gates: cast-wide side-by-side, POCO thermal/FPS, Neonyne verdict.
No characters. E-04 sanctuary shrine and E-11 Alba interior are out of this
set (other scope). SPEC: `ruinlight-design/chapter1-assets/SPEC.md` E-01..E-14.

## Contents (40 assets: 35 Must, 5 Should)

- **Tiles 14** (96×48 iso diamond, PPU 48, centre pivot): stone +b, dirt +b,
  crater (E-01), grass +b (E-08), road (E-02), sanctuary marble +b (E-03),
  village plaza (E-10), graves ground (E-12 Should), corruption ground
  (E-05), field (E-13 Should).
- **Props 26**: column + broken (E-06, 96×192/96×128), navy banner red cross
  + torn (E-09, 96×184), wagon (E-07, 192×128), tree/dead tree (E-08,
  128×192), bush, grass tuft (E-08), rubble (E-07), grave (E-12 Should),
  houses Briarford (E-10 Must) / Millow (E-13 Should) / Veywatch (E-14
  Should) 192×192, signpost (E-09), fence + NE variant (E-10), marble wall
  + NE variant (E-06), marble gate (E-06, 192×256), market stall (E-10,
  128×128), corruption pool + corruption crystal + white crystal cluster
  (E-05), stairs + terrace edge (E-03). Other props 96×128.
- Sheets: `ch1_environment_tiles_sheet.png` (7×2 × 96×48),
  `ch1_environment_props_sheet.png` (5 cols, 192×256 cells, common pivot
  row y=216; per-asset rects in JSON).
- `preview.png` / `preview_evidence.png` (true-relative-scale sparse mock +
  white/dark/light-marble/battlefield strips + 100/50/25% shrink + greyscale +
  ground-value colour/greyscale strip), `preview_contact_white.png`,
  `preview_contact_dark.png`, `preview_mock_scene.png` (1700x980, scale=1.0 all props).
- `ch1_environment_production.json` — full manifest (family, priority,
  placeholder key, size, pivot px/normalized, footprint, collision, palette,
  colour/alpha counts, legacy scale multiplier).
- `generate_ch1_environment.py` — regenerable source (flat ramp pixel
  shapes authored at 1×; no downscaled painting, no gradients/AA).

Installed to `Assets/Presentation/Production/Environment/` (individual PNGs
+ sheets + JSON, pixel-import .meta: PPU 48, point, no compression).
**Wired** by integrator: Resources/Production/Environment copies + ProductionArt.Environment, scale 1, _b/_ne variants, fail-loudly on missing.

## Loader mapping (placeholder key → production id)

Same id as the placeholder key for every in-use key, except:
`prop_banner` is the intact navy/red-cross banner (torn variant =
`prop_banner_torn`, replaces unused `prop_banner_navy`);
`tile_stone_b`/`tile_grass_b`/`tile_sanctuary_floor_b` replace the unused
`*_b` placeholder variants; `tile_dirt_path_b`, `prop_fence_wood_ne`,
`prop_wall_marble_ne` are new (no placeholder key — NE variants for Y-axis
wall/fence segments, use instead of stretching/rotating).
Not covered here: `prop_sanctuary_shrine` (E-04), `cast_*`, `boss_remnant`,
`prop_marker_villager` (characters, deferred).

⚠ **Scale authority = authored PPU48.** Loader wired at scale 1.
Authored size/pivot/footprint at PPU 48 are the inputs;
`legacy_scale_multiplier` in JSON is reference only (96/width) and must NOT
be applied on top of a native-PPU48 loader (QC-ENVIRONMENT scale risk).

## QC-ENVIRONMENT top-issue fixes (2026-12-26, re-QC pending)

Road is now brightest ground (mean lum. road 221 > sanctuary 187 > stone 153
> dirt 130 > grass 114); sanctuary weathered one step down, gold inlay only
on `tile_sanctuary_floor_b`. Terrace re-authored as low retaining lip module
with broken balustrade; stairs = landing + slab treads + stringers.
Corruption desaturated/darkened (pool mean sat. 0.56, lum. 48);
`prop_crystal_corruption` re-shaped as hooked organic thorn growth (id/key
retained for loader mapping, silhouette is not crystal). Gate >=4px padding
(all props >=4px), duplicate gate banners removed. Wagon = war wagon (stake
rails, shield, spear shafts, big spoked wheels, low cargo). Grass/tree
desaturated, canopy volume shading. Torn banner unmistakable (rip, hole,
fray strips; 3107px diff vs intact). Navy/red leaks removed: stall sage
awning, Veywatch steel plaque, plaza stone ring, gate blank shields.
Houses darker/weathered, muted roofs, stone foundation, per-village
silhouette (Briarford/Millow/Veywatch proportions differ). Baked ground
diamonds/sparkles removed (grave/rubble/crystals). NOT done (SPEC extras,
out of this ticket): missing Must variants, E-04/E-11, autotile/ford,
POCO/cast-wide gates remain; FINAL label per Neonyne direction, not yet in Final Assets Space.

## QC self-check

- 0 semi-alpha pixels in all 40 sprites; ≤20 opaque colours per asset
  (89 across the whole set, shared material ramps); 1px dark-plum outline
  `#1A0F24` on props, shade-step edges on tiles (no per-tile outline).
- Locked light above/front-left (left faces lighter) incl. NE variants.
- Palette semantics: white crystals only; purple = corruption only;
  red = heraldic cross only; gold = sanctuary inlay/trim/lantern accents;
  navy = banner guidance. Backgrounds narrower than characters.
- Readable on white and dark contact sheets (white crystal/marble keep
  outline+shade step on white; navy/dead tree keep value step on dark).
- Still needed before "production": Neonyne verdict, cast-wide side-by-side
  at game size, in-game sorting/collision walk-test, POCO check. SPEC
  variants not in this batch (autotile transitions, ford stones, E-11
  interior, mill/palisade/tower Should dressing) remain open.
