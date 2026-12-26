# Eclipsia Ch1 — QC: UI (SPEC F) + Audio (SPEC G/H)

Date 2026-12-26. Reviewer: QC subagent. Sources: `SPEC.md` §5 (F-01..F-09),
§6 (G-01, H-01..H-12), `QC-RUBRIC.md` §§2–6,9 (palette semantics, white/dark
test, labelling). Inspected visually: `preview_hud_mock_1920x1080.png`,
`preview_dialogue_mock_1920x1080.png` (both **mocks, not in-game**),
`sheet_buttons_{dark,light}.png`, `sheet_icons_markers_dark.png`,
`logo_eclipsia.png`. Measured: `ui_manifest.json` (113 assets, all files
present), `audio_registry.json` (98 assets, all present; 13 OGG loop copies
unregistered — see A6), WAV peak/duration/rate re-measured for all 98,
loop-seam sample deltas, ffmpeg ebur128 spot LUFS. **Cannot hear**: taste,
timbre distinctness, motif quality, blind-listen tests are Neonyne/device
verdicts, not graded here. No characters reviewed (deferred, SPEC §2).

## Verdict

| Set | Verdict |
|---|---|
| UI `ch1-ui-production` (113 sprites) | **FAIL (production candidate)** — asset family is coherent and mostly complete, but the HUD mock contradicts Ch.1 lock rules, the dialogue name plate is broken, and purple signal discipline fails rubric §3. Fixable without re-authoring the family; re-QC after fixes. |
| Audio `ch1-audio` (98 files, G-01 + H-01..H-12) | **PASS (production candidate, conditional)** — registry, loudness tiers, loop seams and SPEC coverage verify by measurement; conditional on Neonyne listening verdict + in-game mix test (QC-AUD/INT cannot close from files alone). Small gaps listed, none blocking candidate status. |

Neither set is wired; nothing here is a build/publish go-ahead. PASS
(candidate) ≠ Final Assets until Neonyne verdict + device screenshot/mix.

---

## UI — what passes

- **Family coherence (rubric §2):** one black-plate/gold-trim/white-crystal
  language across buttons, bars, plates, icons, markers; buttons read
  identically on dark and light sheets (dark plate carries them on white —
  §5 white test passes for buttons/icons).
- **Coverage:** 9 buttons × normal/pressed/disabled (+8 locked, interact has
  no locked — acceptable, interact is contextual), cooldown veil, ready
  ring, HP/repair/ult/boss/enemy bars with frame+fill+ghost, shield overlay,
  LOW pulse frame, repair cost tick, ult locked fill, stick base/knob,
  dialogue plate/name/choice/backlog + skip/auto/backlog icons, menu/save/
  sanctuary/card/boss-nameplate plates, toggles/slider, 8 map markers,
  material/element/corruption/status icons, tree nodes (F-08 Should),
  damage-number atlas, app icon 1024. Manifest complete, sizes consistent
  (buttons 256 master, icons 128).
- **HUD mock readability:** centre third clear, labels under every button
  (colour never alone), HP pale green-white / repair gold per F-01, cooldown
  veil + "3.2" seconds readable in greyscale terms, objective line labelled
  with distance.
- **Dialogue mock:** white body text on near-opaque dark plate (≥7:1 target
  plausible), advance chevron clear, placeholder text honestly labelled.

## UI — fails / fixes (in priority order)

1. **[Hard, F-01] HUD mock shows the wrong Ch.1 kit.** FORM button is shown
   (SPEC: hidden in Ch.1, no invisible tap target), ULTIMATE bar is full and
   labelled "ULTIMATE READY" (SPEC: locked, CH.8 reason), SKILL 2 shows a
   cooldown and SKILL 3 is live (SPEC: locked, CRYSTAL UPGRADE reason), and
   no lock glyph/reason text appears anywhere. The locked-state sprites
   exist — the mock (the thing Neonyne judges) must show the Ch.1 state:
   hide FORM, lock Skill2/3/Ult with reason labels, ult gauge locked-grey.
   Also missing from mock: sanctuary-safe indicator, interact prompt,
   repair READY/cost-tick read. "SKILL 2" label overlaps the DASH button.
2. **[Hard, F-02] Speaker name is clipped by its plate.** "NIA" sits half
   below the name plate, overlapping the box frame — a text-anchor bug in
   the mock (and a warning for wiring). Fix anchor; re-render mock with a
   long name (MAREN) and a stage line (no plate, italic) to prove both.
   Skip/auto/backlog controls are absent from the mock — show them.
3. **[Hard, rubric §3] Purple is used as general UI trim.** Every button
   carries a purple arc, dash chevron and form arrows are purple, dialogue
   plate has a purple rule, sanctuary icon arch is purple. Rubric §3:
   purple = corruption or Elyra's lining only; as decoration it reads as
   corruption — worst on the sanctuary icon (gold = safe) and dash (player
   action). SPEC F-01 allows ult white-violet and boss-bar corruption
   violet only. Recolour trim arcs/chevrons to gold/white-crystal family;
   keep violet strictly on boss bar/marker, corruption icon, locked-ult
   fill. (README's "purple lining trim only" claim does not hold visually.)
4. **[F-03] Logo is weak and off-spec.** Hollow dark-plum outline letters
   (fill vanishes on white, outline vanishes on the dark title backdrop),
   no gold in the wordmark, tiny crystal under a rule. SPEC: white crystal
   + gold on dark plum. Rework: filled white/gold letters, crystal as a
   letterform or above-word mark, proof on dark + light.
5. **[F-06/F-07] Markers are near-identical diamonds.** Objective,
   sanctuary, fast-travel, secret, settlement, player markers differ only
   by small inner glyph/colour — at 32 px / greyscale they will blur
   (QC-READ). Enemy-pack marker is a red X: red outside telegraph/gems/
   heraldic cross (rubric §3) and reads as "wrong/closed", not "enemies".
   Boss marker (purple diamond + red dot) is the only distinct one.
   Differentiate silhouettes (house/shrine/flag/arrow shapes), drop red X.
6. **[F-09] Font not delivered.** DejaVu Sans Bold used for logo/atlas, but
   no licence file, no body/italic/bold set, no SDF/atlas export in the
   folder — README admits this. F-09 is Must; close it or explicitly defer
   with the wiring ticket. (Logo rework in #4 should not bake in DejaVu.)
7. **[Process] Supersampled edges:** buttons measure ~4,000–4,900 unique
   colours (AA gradients) — fine for a UI tier *if* that exception to the
   pixel-craft rules is recorded (manifest notes "UI tier, not 48PPU"),
   but point-filtering AA sprites in Unity will shimmer at non-integer
   scale. Integrator note: bilinear for UI tier, or re-export flat. Decide
   and record; don't silently mix.
8. **[F-04] Dialogue mock header** reads "Sanctuary — rest / repair / fast
   travel" unqualified; Ch.1 has one sanctuary, fast travel locked/
   single-node honestly. Mock text should not promise the network.
9. Minor: repair button top-right in HUD mock is small/unlabelled vs the
   ≥64 dp + label rule; joystick is oversized relative to buttons and
   overlaps a pool decal; bars are very long (label outside bar wastes
   safe-area width) — check against 2400×1080 safe insets (mock is
   1920×1080, punch-hole side unproven).

Not graded (needs device/wiring): multitouch, slide-off cancel, mirrored
layout, telegraph-under-touch-zone, typewriter/skip behaviour, +30%
pseudolocalisation, text-scale — all QC-A11Y/INT at integration.

---

## Audio — what passes (measured)

- **Registry integrity:** 98/98 assets present; every WAV re-measured:
  48 kHz, duration and peak match registry (0 mismatches). Seeds, triggers,
  visual twins, licence ("original synth, project-owned") on every row —
  QC-AUD paperwork complete. No voices, no samples.
- **Loudness tiers are sane and ordered as SPEC wants:** boss telegraphs
  loudest (−2.0/−2.5 dBFS peak; slam −1.5), enemy telegraphs −3.0, Dawnbrand
  impact −2.5 (= loudest player sound, tied heavy-hit), UI quietest
  (−8…−16), footsteps −18. Spot LUFS confirms README: explore stem
  −18.2 LUFS, boss stem −18.1, battlefield ambience −23.1 (≈5 LU under
  music — bed, not competitor).
- **Loops:** all 13 loops (5 stems 26.667 s, ambience 40–60 s, hum/pool)
  have small seam deltas (−37…−81 dBFS; combat/close stems digital-zero at
  seam). Ambience lengths meet H-10's 60 s for battlefield; others 40 s
  (SPEC says "seamless loops", no length — acceptable).
- **Coverage vs SPEC:** G-01 one track/5 stems/72 BPM/8-bar (cap respected,
  H-13 folded); H-03 swing+hit ×4 + finisher; H-04 cast/arc/impact/ready;
  H-05 all 12 feedback sounds; H-06 4 roles × 5; H-07 boss rise/3
  telegraphs/slam/sweep/stagger/defeat; H-08 hum/resonance/assembly/heal/
  cleanse/menu; H-09 pool loop/gate open+denied/pickup/level-up/interact;
  H-10/11/12 beds incl. interior night. Visual twin named per sound.

## Audio — gaps / fixes

1. **[H-02] Footsteps ×2 per surface, SPEC asks ×3** (6 surfaces × 3).
   Add a third take per surface or record a spec deviation; pitch jitter
   ±3% (README hook) partially covers repetition.
2. **[H-02] No landing/skid** one-shot. Add or explicitly cut.
3. **[H-01] No distinct choice/skip/unlock-card sounds** (tap/confirm/
   cancel/denied/advance/save only). Unlock card especially is a story
   beat (F-05) — add a motif stinger (counts as G-01 variant, cap-safe).
4. **[H-08] No secured-steady tone / repair-in-sanctuary confirm**
   distinct from heal/save (repair sounds live in H-05 — acceptable if
   documented; secured tone missing outright).
5. **[Mix risk, G-01] Combat stem layers over explore:** summed peak
   measured −0.54 dBFS before any SFX — telegraphs at −2…−3 dBFS on top
   will clip without the ducking/limiter the README promises. Integrator
   must implement tier-1 ducking + master limiter and prove it in the
   boss/combat mix; consider −3 dB stem headroom re-export.
6. **[Registry] 13 OGG loop copies are unregistered** (registry lists WAV
   masters only). Register OGGs as the shipping files with codec/bitrate,
   or state WAV-master→OGG derivation in the registry header. Also
   `loudness_report` referenced in registry header does not exist as a
   field — embed the LUFS numbers or drop the reference.
7. Minor: ambience RMS identical −27/−28/−30 dBFS suggests formulaic
   normalisation — fine, but Neonyne listening check should confirm beds
   don't feel samey; sanctuary hum peak −21.8 dBFS is very quiet vs
   dialogue (intended "quietest safe space" — verify audible at all on
   POCO speaker).

Not graded (cannot hear / not wired): motif memorability, telegraph
blind-listen distinctness per role, ready-chime vs save-chime confusion,
loop-seam audibility in context, speaker vs headphone balance, stem
crossfades, dialogue ducking — QC-AUD/INT + Neonyne verdict.

---

## Recommended next steps

1. UI fix pass: Ch.1-state HUD mock (hide FORM, lock Skill2/3/Ult + reasons),
   name-plate anchor, purple-trim recolour, logo rework, marker silhouettes,
   F-09 font+licence. Then re-QC (whole set, per rubric) + Neonyne verdict.
2. Audio: add H-01 unlock stinger, H-02 third footstep takes + landing,
   H-08 secured tone; register OGGs; decide stem headroom. Then Neonyne
   listening verdict before wiring.
3. Both: device proof at integration (POCO screenshot at phone size, mix
   test with ducking) before either enters Final Assets as production.

---

## Re-QC (independent, 2026-12-26, after fix pass ~09:26–09:28)

Reviewer: independent re-QC subagent. Re-inspected visually:
`preview_hud_mock_1920x1080.png`, `preview_dialogue_mock_1920x1080.png`,
`preview_logo_proof.png`, `preview_markers_proof.png` (all mocks/proofs, not
in-game). Re-measured: `ui_manifest.json` (113 assets, 0 missing), purple
pixel scan of every UI sprite, `audio_registry.json` (111 assets; every WAV
peak/duration re-measured, 0 mismatches), 13/13 OGG shipping copies present,
font folder contents. Cannot hear — listening verdict remains Neonyne's.
No characters reviewed.

### Verdict

| Set | Verdict |
|---|---|
| UI `ch1-ui-production` (113 sprites) | **PASS (production candidate, conditional)** — all three hard fails (#1–#3) and #4–#8 verified fixed; conditional on Neonyne verdict + POCO/device screenshot at wiring. |
| Audio `ch1-audio` (111 files) | **PASS (production candidate, conditional)** — gaps #1–#4 and #6 closed by measurement; #5 headroom documented as integrator requirement (not re-exported); conditional on Neonyne listening verdict + in-game mix test. |

PASS (candidate) ≠ Final Assets, ≠ wired, ≠ build/publish go-ahead.

### UI fix verification (vs fails above)

1. **[#1 F-01] Fixed.** HUD mock now shows the Ch.1 kit: FORM button absent,
   SKILL 2/3 locked with lock glyph + "Crystal Upgrade" reason, ULT locked
   grey-hatched + "CH.8" (bar and button), sanctuary-safe indicator,
   INTERACT — Resonate prompt, REPAIR · READY with cost tick on the repair
   bar. No label overlaps.
2. **[#2 F-02] Fixed.** "MAREN" sits fully inside the name plate; stage line
   shown italic with no plate; SKIP/AUTO/BACKLOG controls present and
   labelled.
3. **[#3 rubric §3] Fixed, measured.** Purple scan (hue 250–310°, sat>0.35)
   over all sprites: purple >0.5% of opaque pixels only in `bar_boss_fill`
   (99%), `marker_boss` (92%), `icon_corruption` (27%) — exactly the allowed
   corruption set. Button arcs, dash chevrons (now gold/white), dialogue
   rule and sanctuary arch are gold/white-crystal.
4. **[#4 F-03] Fixed.** Logo is filled gold serif with navy outline + white
   crystal above the wordmark; proof shows it readable on dark and on white.
   Residual: proof backdrop is navy-black, not SPEC's dark plum, and the
   crystal's right facet is pale lavender-blue (reads as crystal shading,
   not corruption) — Neonyne taste call, not a blocker.
5. **[#5 F-06/F-07] Fixed.** Markers proof: 8 distinct silhouettes
   (arrow+ring / arch / crystal pin / spiked star / house / portal ring /
   key / claw slashes), labelled, shown at 32 px and greyscale on dark and
   light; enemy pack is white claw slashes, red X gone. Boss marker is the
   only purple one.
6. **[#6 F-09] Closed except wiring step.** Liberation Sans
   regular/italic/bold/bold-italic + Liberation Serif Bold, SIL OFL 1.1
   `LICENSE.txt` present, bitmap atlas + metrics exported, coverage record
   in `FONT-README.md` (✓/⚠ absent — documented, use icon sprites).
   TextMeshPro SDF generation remains a wiring-time step, explicitly
   recorded — acceptable, not silently half-closed.
7. **[#7 Process] Recorded.** Manifest `filtering_decision`: AA UI tier =
   bilinear + mipmaps in Unity; world pixel sprites stay point/PPU48.
8. **[#8 F-04] Fixed.** Dialogue header now reads "Fast travel: single node
   (locked in Ch.1)" — no longer promises the network.
9. **[#9 Minor] Mostly fixed.** Repair button is full-size and labelled
   READY. Residual mock defect: repair-bar text "REPAIR 55 · READY" is
   clipped by the fill edge ("…REA" visible) — mock text layout; wiring
   must keep bar labels clear of the fill (label above/outside or shorten).
   2400×1080 safe-inset / punch-hole proof still outstanding (mock is
   1920×1080) — device check at integration. Stick base and fast-travel
   marker carry a steel-blue/navy ring (navy is rubric-allowed; watch it
   doesn't read as a signal colour in game).

Still open (not candidate-blocking): F-08 illustrated map fragment not
authored (Should; frame + markers only, recorded in README/manifest);
multitouch/mirroring/text-scale/pseudolocalisation at integration
(QC-A11Y/INT).

### Audio gap verification (vs gaps above)

1. **[H-02] Closed.** Footstep take 3 added for all 6 surfaces (18 step
   files total), each −18 dBFS peak, registry rows with seed/trigger/visual
   twin; peaks/durations re-measured exact.
2. **[H-02] Closed.** `sfx_landing` (−9 dBFS, 0.28 s) and `sfx_skid`
   (−11 dBFS, 0.45 s) added and registered.
3. **[H-01] Closed.** `sfx_ui_choice` (−11), `sfx_ui_skip` (−12) and
   `sfx_unlock_card` (−6 dBFS, 2.8 s, registered as H-01/G-01 motif
   variant — cap-safe, not a new track) added.
4. **[H-08] Closed.** `sfx_sanctuary_secured` (−8 dBFS, 2.0 s) and
   `sfx_sanctuary_repair_confirm` (−8 dBFS, 1.2 s, distinct row/trigger
   from heal/save) added.
5. **[Mix risk] Documented, not fixed.** Registry `mix_headroom` records
   the −0.54 dBFS summed-stem peak and the integrator requirement
   (tier-1 ducking + master limiter, proven in boss/combat mix, or −3 dB
   stem re-export). Stems were not re-exported in this pass — this remains
   a wiring gate, not a candidate blocker.
6. **[Registry] Closed.** `ogg_shipping` registers all 13 OGG copies as
   shipping files with derivation stated (13/13 present on disk);
   `loudness_report` now embeds the LUFS numbers (−18.2/−18.1/−23.1).
7. Minor (samey beds / quiet sanctuary hum) unchanged — listening check.

Registry integrity: 111/111 assets present, all WAV peaks/durations match
registry (0 mismatches on re-measure). New sounds sit in sane tiers
(UI −11/−12, unlock stinger −6 as a story beat, footsteps −18).

### Remaining gates before Final Assets

1. Neonyne verdict: UI mocks/proofs (incl. logo backdrop/crystal facet,
   steel-blue ring) + audio listening pass.
2. Wiring: TMP SDF from Liberation TTFs; bar-label-vs-fill layout;
   tier-1 ducking + limiter proven in combat/boss mix (or −3 dB stems).
3. Device proof: POCO screenshot at phone size (2400×1080 insets,
   punch-hole side) + speaker/headphone mix check.
