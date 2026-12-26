# Eclipsia Ch1 candidate integrator pass — 2026-12-26

Candidates that were loadable but unused are now placed/wired in
the actual Chapter 1 game. Everything remains **candidate**
(independent QC decides final; 10 HD props final per QC-RUBRIC
§13). No placeholders added, no publish/APK. Grass-team files
(`GreyboxLevelBuilder.cs`, `ProductionArt.cs`, `DepthLayers.cs`)
were not edited; integration is additive.

## Interior staging decision (E-11, was open SPEC §10.3)

**Cutaway alcove, not a separate scene.** During `first_meal`
(day) and `chapter1_close` (night) dialogue at Sister Alba's
marker in Briarford, the interior set is staged around the
marker — floorboards/rug tiles, hearth, shelves, table+bench,
register desk, bed, door (open meal / closed night), steam +
hearth-flame ambient — and hidden when the scene ends. Night
persists after the close is seen (chapter-complete rest) with
night variants, light/window pools, village shrine point and a
camera-locked night-grade sprite. Rationale: one seamless
streaming world, proximity dialogue, no door/transition verb; a
scene load would break streaming/save/Alba-recovery for two
beats. Visual only: authored collision/LOS/sorting untouched,
village unchanged outside the beats. `occluder_fade_mask_hd`
deliberately not placed (read as a flat purple rectangle in the
Unity capture; needs a shader/alpha ramp).

## What is wired

- **World placements (43):** Alba house (+night, door) and
  Briarford house B as house variants, fence gate, crates,
  village shrine, orchard trees (sway), herbs; Millow mill+silo;
  Veywatch tower + palisade (+NE); grave variant, memorial slab,
  hero helmet, shield+sword, torn banners; wake heart crystal,
  broken column, hung banner (sway), mile shrine, ford stones,
  grass tufts (sway); terrace stairs/balustrade/wall-corner
  (+NE variants); contact shadows. Data:
  `Assets/Gameplay/CandidateIntegration.cs` (pure, validated
  against authored level: unique, in bounds, clear of blocking
  footprints except declared house overlays).
- **Ambient VFX (V-04):** dust (crater/graves), leaves
  (Briarford/Millow orchards), splash (well/ford), steam +
  hearth flame (interior) — 3-frame cycle in
  `CandidateIntegrationView`.
- **UI (35 sprites):** dialogue plate/name-plate/choice
  plate/advance chevron/skip icon; HUD bar frames/fills/ghosts
  (HP/repair/ult/boss, low-HP pulse frame, locked ult fill),
  objective plate+icon, stick base/knob, locked/pressed
  variants for every HUD button; West map screen (map button /
  M key: panel plate, `west_map_fragment_hd`, sanctuary/
  settlement/boss/objective/player markers, close icon);
  interact prompt at Alba; chapter-complete card (card plate,
  logo, sanctuary-safe icon) on close seen.
- **Audio (26 keys newly hooked):** zone ambience switching
  (Briarford day, road/ruins, Aldenmere approach, sanctuary hum,
  corruption pool, battlefield), interior hearth/night loops,
  music stems by place/stage (explore/sanctuary/close; boss/
  combat stems stay bootstrap-owned), footsteps by surface
  (grass/dirt/stone/marble/wood interior/ford, 3 takes each),
  dialogue advance/choice/skip, UI confirm/cancel, interact
  prompt/confirm, unlock card + save confirm. Wired clip count by the audio validator's literal-key scan
  rises 19/111 -> 27/111, plus zone-mapped and variant-take keys
  it does not count (footstep takes, ambience/stem mapping);
  enemy/boss telegraph sets remain bootstrap territory.

## Proof

- `bash Tools/run_self_tests.sh` — all assemblies compile,
  **22/22 suites PASS** incl. new `CandidateIntegrationSelfTests`
  (placements vs West level, staging state, audio mapping).
- `python3 Tools/validate_candidate_integration.py` — PASS
  (54 sprites + ambient frames, 35 UI, 26 audio keys all exist
  as loadable Resources); wired into `run_validators.py --all`.
- Real Unity screenshots (2400×1080, exit 0, no MISSING):
  `Docs/candidate-integration-night-unity.png` (98 candidate
  nodes active) and `Docs/candidate-integration-meal-unity.png`
  (94 active) via `CandidateIntegrationScreenshot.Capture`
  (`-candidateStage night|meal`) in the actual game scene.

## Honest limits

Map overlay does not pause the sim (bootstrap owns pause);
night grade is a flat overlay sprite, not lighting; house
variants overlay authored houses (generic sprite beneath);
table/bed scale vs door/hearth remains the known verdict item;
POCO thermal/touch/audio-mix and independent re-QC still owed
before any of this is final.
