# Eclipsia Chapter 1 — Environment QC (E-01…E-14)

**Date:** 2026-12-26 · **Reviewer role:** QC reviewer, environment only
(no characters graded) · **Class claimed:** production-candidate ·
**Overall verdict: FAIL (production) / PASS (placeholder-replacement
subset, pending fixes below).** Do not enter Final Assets Space yet.

**Inspected:** `~/workspace/your_files/ch1-environment-production/preview.png`
(1400×1197, mock scene + white/dark strip — not in-game),
`ch1_environment_props_sheet.png` (960×1536), `ch1_environment_tiles_sheet.png`
(672×96), `preview_contact_white.png`, `preview_contact_dark.png`,
`ch1_environment_production.json`, `README.md`; graded against
`SPEC.md` §1 + E-01…E-14 and `QC-RUBRIC.md` §2–§9. Loader risk checked
against `~/workspace/Eclipsia/Assets/Gameplay/GreyboxLevelBuilder.cs`
`PropScale`/`BuildWallSegments`. No in-game, POCO, cast-wide, sorting or
collision walk-test was available to this review, so QC-SORT/QC-INT/
QC-PERF and rubric §2 cast gate are **unproven**, which alone blocks
PASS (production) under rubric §1/§9.9.

## Measured passes (independent re-measure, all 40 PNGs)

- 14 tiles all 96×48, centre pivot; props at declared sizes; PPU 48 in
  JSON and installed `.meta` (`spritePixelsToUnits: 48`, pivots match
  JSON). No PPU exception — the shrine-v2 pixel-density failure
  (rubric §10.2) is **not** repeated here.
- **0 semi-alpha pixels in every sprite**; 4–20 opaque colours per
  asset (78 set-wide). True 1× flat-ramp pixel shapes, not a downscaled
  painting. Rubric §6 craft gate passes.
- 1 px dark-plum `#1A0F24` outline on props; tiles use shade-step edges
  with no per-tile outline, per SPEC §3. White crystal cluster is
  genuinely white (`#FFFFFF` dominant) with lavender shade — fixes the
  placeholder beige-crystal debt (rubric §10.5). Purple is confined to
  corruption assets; heraldic red cross on navy banners is correct.
- White/dark contact sheets cover all 40 assets and most read on both:
  marble/column/gate keep outline+shade on white; banner/dead tree/
  corruption keep a value step on dark. No baked grey shadow ellipses
  in sprites (mock-scene shadows are a separate preview layer, as
  labelled).

## Preview.png as QC evidence: FAIL

- Title text is cropped at the right edge ("…separate preview laye").
- The mock scene is overcrowded and scale-incoherent: gate dwarfs the
  house, banner ≈ house height, column reads tiny beside the gate,
  fence crosses the house roof, stall hides behind the white crystal,
  wagon crates dominate the left half. It proves neither relative
  scale, sorting, nor placement density, and must not be shown to
  Neonyne as a representative scene. Rebuild it at true relative scale
  with breathing room, or drop it and show the contact sheets.
- The white/dark strip shows only 8 assets at tiny size; the full
  contact sheets are the real §5 evidence. No light-marble or
  battlefield background, no 50%/25% shrink, greyscale or
  colour-vision pass was supplied (rubric §4–§5 incomplete).

## Per-family verdicts

"Delivered subset" = art quality of what is in the set. "Family" =
SPEC E-row completeness at production quality. A family FAILs if
Must variants are missing, however good the subset is.

| ID | Delivered subset | Family | Reasons / required fixes |
|---|---|---|---|
| E-01 Battlefield tiles | Conditional PASS | **FAIL** | Stone/dirt/crater read warm and quiet, but only 5 tiles: no cracked-earth ×3 set, dead-grass overlays, crater rim/edge, scatter decals, or autotile edges to E-02/E-08. Every tile is a two-tone diagonal split, so tiling repeat/checker is obvious in the mock scene; add interior detail that breaks the split and pan-test 3+ terrains. Stone vs dirt vs road values are too close (see E-02). |
| E-02 Road/causeway/ford | FAIL | **FAIL** | Only `tile_road` delivered — no corner/worn, causeway edge, ford stones/water, broken pieces. Road is **not** the brightest ground (sanctuary floor is, road ≈ stone), so value guidance fails SPEC E-02 and would fail greyscale route legibility. Lighten road one clear value step above stone/dirt. |
| E-03 Sanctuary terrace | FAIL | **FAIL** | Marble tiles pass, but the gold diamond inlay repeats on every tile and becomes a loud pattern, not a sparing inlay. `prop_terrace_edge` reads as a tall white block/building with balustrade sticks, not a terrace lip/retaining edge, and is wildly out of scale in the mock. Stairs float as a detached flight with no landing/wall junction. Missing worn marble, retaining-wall straight/corner/end (wall is filed under E-06), broken balustrade. Re-author terrace edge as a low lip module; test height-band read at 50% shrink. |
| E-04 Sanctuary shrine | — | **FAIL (absent)** | Excluded from this set by scope. Shrine v2 remains FAIL (production sprite) per rubric §10.2 with the PPU-96 decision unresolved in SPEC E-04. Nothing here closes it. |
| E-05 Corruption | FAIL | **FAIL** | Pool shape (irregular organic edge, black core) is right, but the whole family is over-saturated magenta-violet (`#9D4EDD`/`#C77DFF` at large area) — it out-shouts telegraph coral and characters, breaking the background value/saturation hierarchy (SPEC §1, rubric §2). `prop_crystal_corruption` is a **purple crystal** in silhouette, violating rubric §3/§9.1 (white is the only crystal colour) even though SPEC E-05 names "corruption crystal" — resolve by re-shaping as organic spikes/cracked growth, not faceted crystal. Missing darkened-ground ×3 (only 1 tile), pool large/pulse frames, spikes ×3, front-edge wall, cleansed/scarred variant. Corruption tile is a full saturated diamond; edge transitions will read as a checkerboard. |
| E-06 Marble ruins | Conditional PASS | **FAIL** | Column/broken/wall/gate are the strongest props: iso volume, locked light, marble reads on white and dark. But: gate (192×256) touches both canvas edges and the bottom (bbox 0,13–192,256) — no padding, atlas bleed risk (SPEC §1 padding ≥4 px); gate banners duplicate E-09 guidance on a landmark; missing fallen segments, wall corner/broken, arch, clearing-pillar damage variants, sealed-door state check. Column vines are green dots — simplify or enlarge (rubric §4 detail noise). |
| E-07 War remains | FAIL | **FAIL** | Only wagon + rubble. Wagon reads as stacked crates/sacks on wheels, not a war wagon; no helmets (incl. hero wake helmet), shields, weapon fragments, armour pieces, remains clusters, stakes. This family carries the wake-scene storytelling and is effectively unstarted. |
| E-08 Vegetation | FAIL | **FAIL** | Grass tiles/tuft/bush are too saturated and bright vs characters (placeholder debt from rubric §10.5 only partly fixed); tree canopy is a flat blob, bush a flat mound, tuft neon blades — flat cut-outs, not 3D-like volume. Only 1 tuft/1 bush/1+1 trees vs ×4/×3/×2+×2, no vines, moss, orchard, herb bundles, flowers, sway frames. White-crystal cluster is mis-filed here in part (E-05/E-08) and has **baked gold sparkles** (VFX baked into prop) plus a baked dirt-diamond base — remove both; sparkle is V-03/V-04, base fights sorting. |
| E-09 Route guidance | PASS (core) | **FAIL** | Banner is correct and instantly readable (navy, red cross, shape carries in greyscale); signpost has no readable text, correct. But torn banner is near-identical to intact (tiny notch — torn state unreadable at game size), and hung banner, mile shrine, marker stones, sway frames are missing. Reserved-accent audit fails elsewhere in the set: market stall's navy/white awning and Veywatch house's navy sign + red cross spend the guidance signal on decoration (SPEC E-09/E-10: one navy banner max in Briarford). |
| E-10 Briarford village | FAIL | **FAIL** | One house (not ×3 variants; Alba's distinct warm-window/herb-garden house not identifiable), stall, fence pair, plaza tile. Missing village shrine, well, crates/barrels/sacks, fence corner/gate, dirt yard. House style is cute flat vector-like with a saturated terracotta roof that dilutes red's signal family and sits oddly against the dark-fantasy marble/corruption props — style-family risk vs shrine concept (rubric §9.10). Plaza tile has a reddish centre diamond — another red accent with no meaning. |
| E-11 Alba interior | — | **FAIL (absent)** | Excluded by scope; meal/register/bed/door/hearth all still missing. Chapter spine cannot play `ch1_briarford`/`ch1_close` at production quality without it. |
| E-12 Graves (Should) | FAIL | **FAIL** | 1 grave + ground tile only; missing ×4 stones, memorial slab, flowers, broken markers, front-boundary stakes. Grave has a baked ground diamond (sorting/placement fights the tile beneath). Correctly no Nia grave. If graves ship in Ch.1 this becomes Must and blocks. |
| E-13 Millow (Should) | FAIL | **FAIL** | House is a palette recolour of Briarford (same silhouette) + field tile; no mill, silo, tally board, crop rows, hay bales, cart. SPEC §0.1 env sub-cap (≤12) is already exceeded by E-13/E-14 — coordinator budget decision still required before batching. Distinct-by-silhouette rule (SPEC E-13) not met. |
| E-14 Veywatch/Aldenmere (Should) | FAIL | **FAIL** | House recolour only (blue-grey roof + navy/red-cross sign — guidance colours as house decoration); no palisade, tower, register post, approach dressing. Ch.1 access decision (open vs foreshadow) still open per SPEC. Same sub-cap issue as E-13. |

## Cross-cutting fixes (priority order)

1. **Saturation/value hierarchy:** desaturate grass, tuft, bush,
   corruption magenta, terracotta roof; backgrounds must sit narrower
   than characters (rubric §2). Re-check beside placeholder cast at
   game size — not yet done.
2. **Signal-colour leaks:** navy stall awning, Veywatch sign, plaza red
   diamond, gold sparkles on white crystal, gold inlay on every
   sanctuary tile. One meaning per hue (SPEC §1).
3. **Baked bases/sparkles:** grave, rubble, both crystal clusters sit
   on baked ground diamonds; remove so foot-Y sorting and tile
   blending work. Several sprites touch canvas edges (gate, stairs,
   pool, stall, corruption crystal) — add padding, re-export.
4. **Style family:** houses/stall/wagon are flat and cute; marble/
   corruption are sharper and darker. One family must win before
   batching the missing variants, judged side-by-side with the shrine
   concept and placeholder cast (rubric §2/§9.10).
5. **Completeness:** this set is 40 assets covering the placeholder
   keys, not the SPEC families. Autotile transitions, ford, E-07
   remains, E-11 interior, E-04 shrine states, and most variant counts
   remain open — the README admits this; the "production" label must
   stay "production-candidate" until closed or explicitly fenced out
   of the shipped area (SPEC §0 Should rule).

## Scale-multiplier risk: HIGH — do not wire as documented

`legacy_scale_multiplier = 96/width` (houses/gate/wagon 0.5,
tree/stall 0.75, rest 1.0) only preserves placeholder **width**. It
does not preserve height, pivot, or authored world size, and the
loader it patches is not a uniform cell scale:

- `PropScale` is per-kind: house scale derives from footprint
  (clamp 1.1–1.9), gate from footprint (0.9–2.2), column is
  **non-uniform** (x capped 1.35, y up to 2.4 — it will stretch the
  new 96×192 column vertically), grave is fixed 0.6. Multiplying
  these by 96/width compounds two unrelated heuristics.
- Walls/fences bypass `PropScale` entirely: `BuildWallSegments` uses
  its own height-derived scale and segment step, and never selects
  the `_ne` variants — Y-axis segments will render with the wrong
  sprite at the wrong step until that path is taught both.
- Height drift at multiplier: house 192×192×0.5 → 96×96 (placeholder
  slot 96×128, 25% shorter); wagon → 96×64 (half height); tree
  128×192×0.75 → 96×144 (taller than slot); column/banner at
  multiplier 1.0 are 192/184 px tall vs 128 slot (1.5×/1.44×).
  Footprints in JSON also disagree with sprite size (house declared
  4.5×3 tiles = 216 px wide at PPU 48 vs 192 px sprite; gate 4×0.6).
- Pivot semantics differ per asset (normalised y 0.087–0.229, front
  corner below pivot), so equal width ≠ equal ground contact;
  sorting/collision must be walk-tested per kind, not assumed.
- Double-count trap: if the production loader ever renders at native
  PPU 48 (scale 1) **and** `PropScale` still applies, landmarks
  render 2× oversized; if it applies the multiplier to a native-size
  sprite, they render at placeholder size and the authored detail is
  wasted. Pick one authority — authored world size at PPU 48 with
  `PropScale` retired for production keys (as already done for the
  shrine via `ShrineScale`) — and record it in the manifest.

**Required before integration:** per-kind scale/pivot table signed off
against authored footprints, `_ne` selection + segment step fixed in
`BuildWallSegments`, in-game screenshot at POCO size for
house/gate/column/banner/tree/wagon/stall/wall/fence, and a sorting
walk-test (QC-SORT). Until then this set is safe only as labelled
placeholder-replacement art in a test scene.

## Verdict summary

- **PASS (production): none.** Blocked by missing Must variants
  (E-01/02/03/05/06/07/08/09/10), absent E-04/E-11, unproven
  cast-wide/in-game/POCO gates, and the scale-multiplier risk.
- **PASS (placeholder-replacement subset):** tiles, column/broken,
  banner/signpost, wall pair, gate (with padding fix) may replace
  placeholders in greybox, labelled candidate, once scale handling
  above is decided.
- **FAIL / rework first:** corruption crystal silhouette + saturation,
  terrace edge, wagon, vegetation saturation/flatness, house style,
  road value, torn banner, baked bases/sparkles, preview mock scene.

---

## Re-QC of fixed set (2026-12-26, independent, environment only)

**Grade: CANDIDATE (production-candidate) — PASS as candidate /
placeholder-replacement subset; still FAIL (production), not Final
Assets.** No characters graded. Re-measured all 40 PNGs in
`~/workspace/your_files/ch1-environment-production/` + preview/contact
sheets; README fix claims checked, not trusted.

### Top issues: verified fixed

- **Road value (E-02):** mean luminance road 221 > sanctuary 187 >
  plaza 178 > stone 154 > dirt 131 > grass 111 > corruption 34.
  Road is now brightest ground by a clear step; greyscale strip in
  `preview.png` confirms route legibility. Gold inlay only on
  `tile_sanctuary_floor_b`.
- **Saturation hierarchy:** grass/tuft/bush/tree mean sat. 0.38–0.42,
  lum. 100–111 (muted olive, no neon); corruption pool lum. 52 /
  sat. 0.55, thorn growth lum. 62, ground tile lum. 34 — dark, no
  longer out-shouting. Houses muted/weathered (roofs #9A6A54 /
  thatch #BEA26C / slate #68798E).
- **Corruption silhouette (E-05):** `prop_crystal_corruption` is now
  hooked organic thorns, not a faceted purple crystal. White crystal
  stays white (#FFFFFF dominant), sparkles gone.
- **Signal leaks:** navy and signal-red pixels occur **only** in the
  two banners (measured); stall awning sage, Veywatch plaque steel,
  plaza stone ring, gate banners removed (blank shields).
- **Terrace/stairs (E-03):** terrace edge is a low retaining lip with
  broken balustrade; stairs have landing + slab treads. Reads at
  50% shrink; 25% is silhouette-only (acceptable).
- **Wagon (E-07 subset):** reads as war wagon — big spoked wheels,
  stake rails, shield, spear shafts, low cargo.
- **Torn banner (E-09):** unmistakable — 3,107 px differ from intact
  (1,077 silhouette), rip/hole/fray visible at 50%.
- **Padding/baked bases:** every prop ≥4 px padding all sides (gate
  9/9/8/11); grave/rubble ground diamonds removed. 0 semi-alpha,
  ≤20 colours/asset, PPU 48 unchanged.
- **Preview evidence:** rebuilt — sparse true-relative-scale mock
  (title uncropped), white/dark/light-marble/battlefield strips,
  100/50/25% shrink, greyscale, ground-value strip. Showable to
  Neonyne as labelled candidate mock, not in-game.
- **Scale documentation:** README/JSON now state scale authority =
  integrator, `legacy_scale_multiplier` reference-only, must not
  stack on native PPU 48. Documentation risk closed; loader itself
  still unwired (see blockers).

### Remaining / partial (do not block candidate grade)

- White crystal cluster still sits on a small baked dark oval base
  (README "removed" is only partly true) — remove or declare as
  ground-contact rock before production.
- Houses differ by proportion/roof (silhouette diff 2,282–4,517 px)
  but share one cute iso-box template; style-family vs marble/
  corruption improved, not settled — Neonyne verdict + cast-wide
  side-by-side still required (no characters in this review).
- Tiles still show two-tone diagonal splits (stone/dirt); tiling
  repeat/checker and autotile transitions unproven — pan-test in
  game. Corruption ground is still a full dark diamond; edge
  transitions will checker without variants.
- Column vines are larger green blobs, still detail noise at size.
- Banner (184 px) ≈ house height in mock — authored, but confirm
  intended landmark scale in game.

### Still blocking PASS (production)

Unchanged from verdict above: missing Must variants (E-01/02/03/05/
06/07/08/09/10), absent E-04 shrine + E-11 interior, no in-game /
POCO / sorting / collision / cast-wide proof, loader scale/pivot
table + `_ne` wall/fence selection not yet implemented or tested.
Candidate set may replace placeholders in greybox, labelled
candidate; do not enter Final Assets Space yet.
