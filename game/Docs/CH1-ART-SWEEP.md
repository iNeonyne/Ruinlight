# Eclipsia Ch1 ART ALL-ASSETS sweep — 2026-12-26

**Update 2026-12-26: verdict gate removed; strictly-final = 10** (HD-10 props, QC-RUBRIC §13). Everything below remains HD **candidate** pending independent re-QC/placement/device-where-applicable. No placeholders added;
no publish/APK. Skills: `eclipsia_game_dev` + SPEC/QC-RUBRIC
(HD tier PPU128, density 110–240, §3.1 palette semantics hard).

## Parallel-work guard
Timestamps checked before/after: `GreyboxLevelBuilder.cs` 10:57 UTC,
`ProductionArt.cs` 10:58 UTC (grass c/d + transitions landing),
`DepthLayers.cs` 10:49 UTC — **none edited by this sweep**. New work
is isolated: `Assets/Gameplay/ArtSweepArt.cs` (loader/catalogue),
`Assets/Editor/ArtSweepScreenshot.cs`, new PNGs under
`Assets/Presentation/Production/<cat>/` + `Assets/Resources/Production/`
(byte copies), missing UI PNGs copied into `Resources/Production/UI/`
(existing 16 byte-identical, untouched). Integrator merges
ArtSweepArt keys into the prop table / level placement — interior
staging (cutaway vs scene, SPEC §10.3) is still an open decision, so
E-11/L-04 assets are integrated as loadable candidates, not placed
in the authored level.

## This sweep — 72 new HD candidates
4 generated HD detailed-pixel sheets (magenta-keyed, hard alpha,
dark-plum outline, palette-fixed: helmet plume desaturated, vivid
purple 0.0%, bright-red 0.0% after muting wood/roof/amber) +
derived states. Measured QC (`manifest.json`, `qc-summary.json`):
**72 assets, 0 QC fails** — semi-alpha 0 on all props (soft alpha
only glow/shadow/fade/night-pool exceptions), effective density
128–213 px/unit (in 110–240 band), vivid purple 0.0%, bright red
0.0% (banner crosses muted heraldic, navy = banner only).
Contact sheets on white/dark/marble/battlefield:
`contact-{white,dark,marble,battlefield}.png` — silhouettes hold on
white and dark; night variants read as night, not corruption.
Real Unity screenshot (2400×1080, exit 0, no MISSING):
`unity-art-sweep.png` / `unity.log` — E-11 interior staged in-engine
(hearth/shelves/table+steam/bench/register/bed/door, floorboards+rug)
with torn banner, broken column, helmet, grave, terrace stairs,
fence gate, orchard tree, wake heart crystal, night shrine point.
`validate_no_placeholders.py` PASS (22 prop + 16 tile keys HD).

New: E-11 table/bench/hearth+pot/bed/register open+closed/door
open+closed/shelves/floorboards/rug · L-04 night grade overlay,
light/window pools, shrine point, night variants (table/hearth/
bed/door/Alba house) · V-04 dust/leaves/steam/hearth-flame/splash
(×3 frames each), contact shadows S/L, occluder fade mask, sway
frames (grass/hung banner/orchard) · terrace stairs/balustrade/
wall-corner (+NE), fence gate (+NE) · torn/hung banner, broken
column, grave variant, memorial slab, hero helmet, shield+sword,
grass tuft, herb bundle, orchard tree, ford stones, mile shrine,
wake heart crystal · Briarford house B + Alba house, crates/barrels,
village shrine · Millow mill+silo · Veywatch palisade (+NE)+tower ·
F-08 West map fragment (1024², labelled). UI: 98 missing sprites
copied to Resources (114/114 now loadable; was 16).

## Per-entry status (45 = E14+V4+F9+G1+H12+L5)
C = candidate integrated · P = partial candidate · — audio/UI prior QC.

| ID | Status | Note |
|---|---|---|
| E-01 battlefield tiles | P→C | HD dirt/stone/crater wired (parallel); dead-grass/scatter/autotile edges still thin |
| E-02 road/ford | P→C | HD road wired; ford stones now HD candidate; corner/causeway-edge variants missing |
| E-03 terrace | P→C | HD marble + cliff (parallel) + stairs/balustrade/wall-corner HD now; placement/sorting owed |
| E-04 shrine | C | HD idle/resonance/secured, verdict/device pending |
| E-05 corruption | P | HD pool+tile+crystal wired; spikes/front-edge/cleansed missing |
| E-06 ruins | P→C | HD column/gate/wall + broken column now; arch/fallen/pillar variants missing |
| E-07 war remains | P→C | HD wagon/rubble + helmet/shield-sword now; armour/stakes/remains clusters missing |
| E-08 vegetation | P→C | HD tree/bush/grass a–d (parallel) + tuft/herb/orchard+sway now; vines/moss/shrub variants missing |
| E-09 guidance | C | HD banner/signpost + torn/hung/mile-shrine now; marker stones missing |
| E-10 Briarford | C | HD house/stall/well/signpost/fence + house B/Alba house/crates/village shrine/fence gate now |
| E-11 Alba interior | **C (was missing)** | Full set above; staging decision + placement owed |
| E-12 graves | C | HD grave/dead tree/graves tile + variant/memorial now |
| E-13 Millow | P→C | HD house + mill/silo now; tally/crops/hay/cart missing; env sub-cap decision owed |
| E-14 Veywatch | P→C | HD house + palisade/tower now; register post/approach dressing missing; access decision owed |
| V-01 crystal/blades | P | Re-authored arcs/slash candidate; shard/dash/death sheets prior FAIL items partly remain |
| V-02 feedback/telegraph | P | Exact-shape telegraph/boss candidate; hit-spark sheet unchanged |
| V-03 sanctuary/corruption | C | Heal re-authored; pool/glow/gate conditional-pass prior |
| V-04 ambient | **C (was FAIL)** | Separate dust/leaves/steam/flame/splash/shadows/fade-mask now, ×3 frames; wiring/thermal owed |
| F-01 HUD | C | PASS-conditional prior QC; sprites now all in Resources |
| F-02 dialogue | C | PASS-conditional; name-plate fixed prior |
| F-03 title/menu | C | Logo fixed prior; backdrop/device proof owed |
| F-04 sanctuary menu | C | Single-node honest prior |
| F-05 cards | P | Plates exist; chapter-complete wiring owed |
| F-06 boss/objective | C | Markers distinct prior |
| F-07 icons | C | Prior QC pass-conditional |
| F-08 screens/map | P→C | Tree nodes + West map fragment now; bestiary/status screens wiring owed |
| F-09 font | C | Liberation OFL + atlas prior; TMP SDF at wiring |
| G-01 music | C | PASS-conditional, listening verdict owed |
| H-01..H-12 SFX/ambience | C | PASS-conditional (12 sets), mix/device owed |
| L-01 wake | P→C | Greybox + heart crystal HD now; banner framing placement owed |
| L-02 resonance gate | C | HD gate dresses it; flag-order proof prior |
| L-03 arena/vista | P | Pillars/pools/terrace candidates; backdrop silhouette missing |
| L-04 night close | **C (was missing)** | Grade/pools/shrine point/night variants now; close-scene wiring owed |
| L-05 streaming dressing | P | Depth skyline/foreground HD (parallel); seam dressing/occluder placement owed |

## Remaining gaps (honest)
Placement/wiring for E-11/L-04/V-04/variants into authored level
(integrator, after staging decision); E-01/E-02/E-05/E-06/E-07/E-08/
E-13/E-14 variant tails above; V-01/V-02 sheet tails; F-05/F-08
wiring; Elyra PPU48-vs-HD density gap; cast single-pose (parallel
no-placeholder HD cast, outside SPEC 45); POCO thermal/FPS/touch;
independent re-QC (maker≠checker); Neonyne verdict. Table/bed read
small vs door/hearth at declared heights in the Unity shot — scale
is a verdict item. **Strict-final remains 0.**
