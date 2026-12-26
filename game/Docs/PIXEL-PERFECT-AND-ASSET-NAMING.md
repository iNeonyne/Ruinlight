# Pixel-perfect camera + asset naming/folder standard

Bible-gap ticket 4/5, 2026-12-26. Status: implemented + headless-verified;
**not** device-verified, no APK/publish. Existing camera contract kept:
follow/deadzone/lookahead/view-clamp (`CameraRigMath`, untouched), 60 Hz
sim / 120 FPS render, two PPU tiers (48 / HD 128, doc 04 §6).

## Pixel-perfect camera

Files: `Assets/Core/PixelPerfectCameraMath.cs` (pure maths),
`Assets/Core/PixelPerfectCameraSelfTests.cs`,
`Assets/Tests/EditMode/PixelPerfectCameraTests.cs`, wiring in
`Assets/Presentation/GreyboxCamera.cs`, mirror validator
`Tools/validate_pixel_perfect_camera.py`.

Behaviour:

- Ortho half-height is solved from the display height (render scale 1)
  so one 48-PPU texel is an exact integer number of screen pixels,
  **only** if the view-height deviation from the designed 6.0 stays in
  band: shrink ≤10% (never hide much more: telegraphs/landmarks), grow
  ≤15% (hero readability/streaming). Outside the band the exact designed
  ortho is kept and only snapping applies; `GreyboxCamera.IsIntegerScale`
  reports this honestly, and boot logs the solved values.
- The presented centre (rig + shake, shake still last) is snapped to the
  screen-pixel grid (1/(48·k) units at scale k) **inside** the clamp
  bounds — clamp wins at edges, interior is grid-stable, so a slowly
  moving camera cannot leave the world at a fractional pixel (shimmer/
  crawl). Rig state itself is never snapped, so smoothing cannot
  accumulate snap error; actor sprites still move smoothly at 120 FPS
  (sprite-position snapping would judder movement and is not done).
- Re-solve only on a real display-size change. Dynamic-resolution ladder
  steps do not pop the ortho; the snap grid follows effective pixels.

Measured at phone resolutions (landscape, render scale 1):

| Resolution | Mode | Ortho half-height | Deviation | 48-tier texel | HD texel | View (units) |
|---|---|---|---|---|---|---|
| 2712×1220 (POCO X6 Pro class) | integer k=2 | 6.354 | +5.9% | 2.00 px | 0.75 px | 28.2×12.71 |
| 2400×1080 | integer k=2 | 5.625 | −6.2% | 2.00 px | 0.75 px | 25.0×11.25 |
| 2340×1080 | integer k=2 | 5.625 | −6.2% | 2.00 px | 0.75 px | 24.4×11.25 |
| 1920×1080 | integer k=2 | 5.625 | −6.2% | 2.00 px | 0.75 px | 20.0×11.25 |
| 2640×1200 | integer k=2 | 6.250 | +4.2% | 2.00 px | 0.75 px | 27.5×12.50 |
| 1600×720 budget | snapped fallback | 6.000 | 0% | 1.25 px | 0.47 px | 26.7×12.00 |
| 3120×1440 flagship | snapped fallback | 6.000 | 0% | 2.50 px | 0.94 px | 26.0×12.00 |

Exact view height + integer scale + full-screen fill: pick two. 720p
integer would grow the view +25% (k=1, hero 72 px) or shrink −37.5%
(k=2); 1440p would grow +25% (k=2) or shrink −16.7% (k=3, hides
telegraphs). Both are outside the safe band, hence fallback. Widening
the band is a design/QC decision, not a silent camera change.

### Measured conflicts — flagged, not silently resolved

1. **Two PPU tiers cannot both be integer on a phone.** Integer texels
   for 48 and 128 need screen-pixels-per-unit = lcm(48,128) = 384, a
   4608 px-tall render for the 12-unit view. The camera grids to the 48
   tier (characters/tiles/UI/VFX/crystal — movement and fairness);
   HD 128 props resample at 0.75 screen px/texel (k=2) under point
   filtering. Fixing this means changing a tier (doc 04 §6 open gap,
   Elyra ≈192 px proposal unapproved) — Neonyne/QC decision.
2. **Dynamic resolution vs integer texels.** The quality ladder's render
   scale 0.85 (floor 0.65) breaks integer scaling (POCO effective texel
   1.70 px). Current behaviour: no view pop, grid follows effective
   pixels, `IsIntegerScale` goes false. Ladder owner to decide whether
   pixel-perfect outranks the render-scale lever or vice versa.
3. **Streaming half-width assumption.** POCO solved half-view width is
   ≈14.1 u vs `StreamingConfig.CameraHalfWidth` = 6.0×2.17 ≈ 13.0 u
   (already under at the designed ortho on 2.22-aspect panels).
   Streaming ticket to re-derive; camera does not change streaming.
4. **Doc 05 stale line.** Handoff doc 05 "Pixel-art rendering" still says
   "one PPU game-wide: 48", contradicting doc 04 §6 two locked tiers.
   Integrator to fix doc 05; this ticket followed doc 04 + ticket text.
5. **Legacy import metas.** Of 1042 PNG metas at audit: PPU 48 ×235,
   128 ×295, 100 (Unity default) ×512; filter point ×530, bilinear ×512.
   Runtime `Sprite.Create` paths may override PPU, but import metas do
   not uniformly match doc 04 §6. Not mass-edited here (parallel art
   tickets, QC scope); new assets are held to the import contract by
   the naming validator below.
6. `com.unity.2d.pixel-perfect` 5.0.0 is in the manifest but **not**
   adopted: its component would fight the rig's ortho ownership and
   dynamic resolution, and upscale-RT mode adds a blit at 120 FPS.
   The custom maths above is the contract; adopting the package is a
   separate evaluated ticket if ever wanted.

Limits: headless maths/wiring proof only. No POCO capture, so on-device
shimmer, readability at ortho 6.354, and thermal/120 FPS are unproven.
Shake at a level bound is now truncated to the clamp range by the
snap-within-bounds step (≤ shake amplitude, only at edges).

## Asset naming/folder standard (new assets only)

Files: `Tools/asset_naming_manifest.json` (standard + registry +
grandfather list), `Tools/validate_asset_naming.py`.

| Prefix | Meaning | Category folder | PPU tier | Extensions |
|---|---|---|---|---|
| `ENV_` | environment set pieces/backgrounds | `Environment` | 48 | png/webp |
| `TIL_` | tiles/ground | `Tiles` | 48 | png/webp |
| `PROP_` | props (only HD-eligible prefix) | `Props` | 48 or 128 | png/webp |
| `CHAR_` | characters/enemies/boss | `Characters` | 48 | png/webp |
| `VFX_` | effects/telegraphs | `VFX` | 48 | png/webp |
| `CRY_` | crystal shards/forms (white) | `Crystal` | 48 | png/webp |
| `UI_` | HUD/menus/icons/fonts | `UI` | 48 | png/webp/ttf/otf |
| `ANIM_` | animation clips/controllers | `Animation` | n/a | anim/controller |

- Grammar: `PREFIX_Subject[_Token...][_NN].ext` — PascalCase subject,
  alphanumeric tokens, direction tokens uppercase (`N NE E SE S SW W
  NW`), frame index exactly two digits, no spaces/double underscores.
  Example: `CHAR_Elyra_Walk_SE_03.png` (supersedes doc 04's lowercase
  `char_elyra_walk_se_03_cape_back.png` example for new files; the
  metadata requirements there still apply).
- Canonical root `Assets/Art/<Folder>/`. Existing integration roots
  `Assets/Presentation/Production/` and `Assets/Resources/Production/`
  remain allowed while loading uses them, but the category folder
  segment is still required (e.g. `Assets/Resources/Production/UI/UI_HudBtnBasic.png`).
- HD 128 is `PROP_`-only and must declare `declaredWorldHeight` in the
  registry (doc 04 §6); the validator rejects HD creep to other
  prefixes. New PNG import meta must be Sprite type, declared PPU,
  point filter, no compression on any platform.
- **Legacy grandfathering:** 1048 in-scope files (png/webp/anim/
  controller/ttf/otf under `Assets/`, excluding `ThirdParty`) are
  listed per-file in `legacyGrandfather.paths` at adoption. They keep
  their names/GUIDs — **no mass rename**. Every in-scope file must be
  grandfathered or registered in `newAssets`; anything else fails, as
  do stale grandfather entries and duplicate new basenames
  (`Resources.Load` ambiguity). Placeholders cannot register
  (status must be candidate/production/final).
- Out of scope (no prefix specified): audio (keeps `sfx_/amb_/music_`),
  scenes, prefabs, materials, code.

Registering a new asset = add the file + one `newAssets` entry, e.g.
`{"path": "Assets/Art/Props/PROP_SanctuaryShrine.png", "prefix": "PROP",
"ppuTier": 128, "declaredWorldHeight": 3.2, "status": "candidate"}`,
then run `python3 Tools/validate_asset_naming.py`.
`--write-grandfather` re-snapshots the legacy list and is an explicit
integrator adoption act only — never a way to silence a failure.

Adoption note: parallel tickets were landing assets while this was
written. The integrator must re-check the snapshot at merge time (any
asset that landed after adoption either registers as new or is
consciously grandfathered in the adoption act), then register both
validators in `Tools/run_validators.py` EXTRA list and
`PixelPerfectCameraSelfTests` in `Tools/run_self_tests.sh` suites —
those shared runners were deliberately not edited here (disjoint files).

## Verification (this ticket)

- `bash Tools/run_self_tests.sh` — all assemblies compile (Core/Data/
  InkRuntime/Gameplay/Presentation/Editor/Tests/PlayModeTests),
  25/25 existing suites pass.
- `PixelPerfectCameraSelfTests.RunAll()` standalone under Unity Mono —
  PASS; mutation check (grow band 0.15→0.30 in a copy) fails 6 checks,
  so the suite actually guards the band.
- `python3 Tools/validate_pixel_perfect_camera.py` — 16/16;
  `--self-test` 4/4. Existing `validate_camera.py` — 8/8 (follow/clamp
  unchanged).
- `python3 Tools/validate_asset_naming.py` — 9/9 (1048 grandfathered,
  0 new, 0 unregistered); `--self-test` 15/15 synthetic good/bad cases.
