# Eclipsia Chapter 1 — First-Area Benchmark Polish + QA Gate

Ticket 5/5 (bible-gap), 2026-12-26. Scope: Western Awakening
Battlefield / Briarford first area. Owner files only:
`Docs/CH1-BENCHMARK.md` (this checklist) + `Tools/validate_benchmark.py`
(read-only gate). No gameplay/art/camera/tile files edited by this
ticket; parallel tickets own tiles, architecture, materials+animation,
camera+naming. No APK, no publish, no push.

Skills used: `eclipsia_game_dev`, `level_design`, `game_making_workflow`.
Authority: handoff doc 04 (Art & Asset Bible) + doc 06 (Roadmap &
Acceptance, Gate 1A-Greybox → 1A-Production). Note: there is no
"bible §16" in the current handoff (doc 04 ends at §12); the ten
benchmark categories in the ticket — iso, modular, sorting, navigation,
readable characters, HD environment, materials, atmosphere, crystal
FX, performance — are mapped below to doc 04 §§1–12 + doc 06 acceptance.
If a §16 is added later, re-map B-01…B-10 to it; do not invent one.

## Verdict (honest labels, doc 04 §1)

**BENCHMARK NOT PASSED. Gate 1A (both sub-gates) not passed.**
Strictly-final = **10** (HD-10 props only, doc 04 §9). Everything else
in the first area is **candidate** or **FAIL-final**, however good it
looks in a capture. Candidate ≠ final; static ≠ runtime ≠ visual ≠
device; a skipped check is not a pass (doc 06).

Gate script, run 2026-12-26:
`python3 Tools/validate_benchmark.py` → **26 PASS / 11 WARN
(candidate/unproven) / 5 FAIL, exit 1.** The 5 FAILs are the benchmark
blockers in §3; the WARNs are manual/device/candidate items no script
can pass. Do not weaken the script to go green — fix the game or
update doc 04/06 with QC evidence, then re-run.

## 1. Existing validators — run, not assumed (2026-12-26)

| Validator | Result | Evidence / note |
|---|---|---|
| `run_validators.py --all` core (greybox, collision/sorting, camera, combat) | **PASS 80/80** | camera trail spread 0.060u @30/60/120 FPS; telegraphs fair; caps ≤6 live/≤3 telegraphs |
| `validate_dialogue.py` | PASS 14/14 | 2 localisation-length warnings |
| `validate_difficulty_chapter1.py` | PASS 12/12 | |
| `validate_gate1a_geometry.py` | PASS (ALL PASS) | QC-09 brace-balance fix holds |
| `validate_level_walk.py` | PASS 10/10 | |
| `validate_west_map.py` | PASS (ALL PASS) | 313 props, spine/spokes/cadence, vista sealed pre-boss |
| `validate_candidate_integration.py` | PASS | 53 sprites, 35 UI, 26 audio keys, ~59 placement ids |
| `validate_no_placeholders.py` | PASS | 22 prop + 16 tile keys HD-covered, hard alpha, no placeholder loader |
| `validate_audio.py` | PASS 15/15 | candidate; only 27/111 clips wired by literal-key scan |
| `validate_modular_walls.py` | PASS | module presence + hard alpha only (parallel ticket) |
| `validate_shrine.py` | **FAIL exit 1** | 1 check: "SPEC E-04 states HD state variants delivered as candidates" — idle/resonance/secured HD files exist in `Assets/Resources/Production/`, spec text lags. Docs/spec fix, not a render bug; owner: shrine/spec ticket |
| `validate_west_placeholder.py` | **FAIL, crashes** | Reads deleted `Assets/Gameplay/PlaceholderArt.cs` → FileNotFoundError. Stale validator from before the no-placeholders pass; retire or repair so `--all` is trustworthy. `validate_benchmark.py` FAILs on this deliberately |
| `validate_benchmark.py` (new) | **26 PASS / 11 WARN / 5 FAIL** | this ticket; `--all-validators` delegates to the above |

## 2. Benchmark checklist B-01…B-10

Status key: ✅ measured pass · 🟡 candidate/unproven (WARN) ·
❌ FAIL-final / blocking · ⬜ manual/device evidence still owed.
Every ✅ names its evidence; anything without evidence is 🟡/⬜.

### B-01 Isometric correctness (doc 04 §2, §6) — ✅ static, ⬜ visual
- ✅ 2:1 dimetric: HD tiles 256×128; `IsoMath.GroundToRender` is the
  single authority; ground = sheared iso quads in
  `GreyboxLevelBuilder.cs`, not screen rectangles [benchmark script].
- ✅ Two PPU tiers declared: characters/tiles/UI/VFX 48, HD props 128,
  point filter, no compression, foot pivots (doc 04 §6; grass metas
  verified PPU128/filterMode 0/compression 0).
- 🟡 Elyra-vs-HD density gap open (≈192px re-author proposed, **not
  approved**) — decide before next character batch; do not silently
  change either tier.
- ⬜ Pixel stability / integer scaling at POCO resolution, in motion.

### B-02 Grass + ground not flat (Neonyne) — ✅ wiring, 🟡 look
Verified, not redone (grass passes already landed):
- ✅ Variants `tile_hd_grass_a/b/c/d` + `tile_hd_grass_field` wired in
  `ProductionArt.cs`; transitions grass→dirt/road/corruption wired;
  placement by `PatchNoise` + hash `GrassVariant` in
  `PlaceholderVisualMap.cs` (patches, not checker parity); fringe tile
  beside road ribbon. 7 grass/transition files binary alpha.
- ✅ `grass_tuft_hd` + `grass_tuft_hd_sway` present (Vegetation/);
  ambient grass-sway VFX sheet present.
- ✅ Ground has height: authored height bands (crater 0 / sanctuary
  terrace 1 / clearing 2), `Stair()` links, no-climb/drop-only rule,
  `cliff_strata_hd` cliff/riser/tread, terrace cliff faces + base AO
  diamonds, contact + cast shadows per prop [benchmark script +
  builder grep]. Flat single-plane ground is not the current state.
- 🟡 Whether it *reads* not-flat (value hierarchy ground<props<chars,
  height edges, shadow grounding) at phone size with HUD is a visual
  judgement: fixed-camera Unity captures before/after, same positions,
  phone size (level_design screenshot discipline). Existing captures
  (`Docs/candidate-integration-*-unity.png`, 2400×1080 editor) are
  candidate evidence, not a benchmark pass and not POCO.
- 🟡 Grass candidate, not final: independent re-QC + 3×3 repeat at
  game scale + side-by-side vs HD-10 still owed (doc 04 §§8–9).

### B-03 Modular architecture — 🟡 candidate
- ✅ Modules present + hard alpha: `marble_wall_hd(_ne)`,
  `wood_fence_hd(_ne)`, `fence_post_hd`, `terrace_wall_corner_hd`
  (+ terrace stairs/balustrade candidates wired per
  `Docs/CH1-CANDIDATE-INTEGRATION.md`); `validate_modular_walls.py` PASS.
- 🟡 Join/corner/end-cap completeness, NE/NW symmetry, placement
  coverage (no grey-volume fallback reachable — loud magenta instead),
  and in-engine sorting at joins: candidate, playtest-owed.
- ❌/open: rooftops + roots are doc 07 open decisions (doc 04 §§9,11) —
  do not invent final designs in a polish ticket.

### B-04 Sorting / occlusion (doc 04 §7) — ✅ data, ⬜ engine
- ✅ Depth bands contracted: floor < telegraph < decal < ysorted <
  vfx < floating_text < ui [greybox.json]; foot-point sorting via
  `IsoMath.SortingOrder` (4 call sites in builder; footprint-centre
  anchor, front-most tile for multi-tile props);
  `validate_collision_sorting.py` in the 80/80 core pass.
- ⬜ Walk-behind / in-front / crossing every tall-prop type, stairs and
  terraces, multi-part actor grouping, foreground occluder fade,
  telegraph/VFX banding, foot-row tie stability — in engine at
  gameplay scale. Note `occluder_fade_mask_hd` deliberately unplaced
  (flat purple rectangle in capture; needs shader/alpha ramp).

### B-05 Navigation / level (level_design; doc 06 1A-Greybox) — ✅ topology, ❌ feel items
- ✅ Greybox data BFS: every POI reachable from spawn [benchmark
  script]; West map validator ALL PASS (313 props, flag-ordered spine
  crater→sanctuary/Dawnbrand→causeway→clearing, vista sealed pre-boss,
  one-way drop + return, no soft-lock found in `Docs/CH1-LEVEL-QC.md`).
- ✅ Camera data model: clamp-view-not-centre, deadzone, lookahead,
  frame-rate-independent follow (trail spread 0.060u), landmark visible
  at 7/7 decision points [validate_camera.py]. Camera *feel* is the
  parallel camera ticket + device, not this gate.
- ❌ Open level-QC findings (owner: level ticket, do not bury):
  QC-01 teach crater aggros on spawn (5-pack, first fight);
  QC-02 West combat-empty outside crater (intensity labels lie);
  QC-03 Banner Road shrine respawn regression trap;
  QC-04 boss arena exit open pre-kill / instant aggro on entry;
  QC-05 streaming hitch unproven (Addressables 2×2 subset only);
  QC-07 zone-rect overlaps make `ZoneAt` order load-bearing;
  QC-08 128u dense-region vs open-world feel undecided.
- ⬜ Uncoached playtest probe (hesitations, wrong turns, deaths by
  location) — none recorded; required before art sign-off.

### B-06 Readable characters (doc 04 §§3,5,7) — ❌ FAIL-final
- ✅ Elyra production v3 base integrated (48 frames, 8-dir idle/walk,
  96×128 @PPU48, candidate); 22 HD cast/enemy/boss `*_hd.png`
  candidates in `CastHD/`; no placeholder cast reachable.
- ❌ Cast/enemies/boss = single south-facing pose (breath idle +
  attack lean, flip to facing): **no 8-direction sheets, no cast walk
  cycles** [benchmark script: 0 directional files]. Elyra 48/109-frame
  target: no attack/dash/hit/death body frames. Doc 04 §9: Elyra and
  cast candidates **FAIL final**.
- ⬜ Cast-wide side-by-side (proportions, head size, pixel density,
  outline, face language, palette, light) on white / light marble /
  dark / battlefield, actual size + enlarged, with HUD/touch. Identity
  sheets with five anchors before any new batch (doc 04 §5).
- Human-look Elyra: concept candidate only, not integrated, not canon.

### B-07 HD environment (doc 04 §§6,9,11) — ✅ HD-10 final, 🟡 rest candidate
- ✅ Strictly-final HD-10 present in `Production/Final10/` (shrine,
  gate, banner, Briarford house, column, tree, wagon, corruption pool,
  white crystal cluster, road/sanctuary tiles) — the **only** Final
  Assets-eligible set; adding to the Space is a coordinator action.
- 🟡 457 production PNGs / 73 environment PNGs / 158 Resources PNGs
  (counted 2026-12-26) are candidates: independent re-QC, placement/
  wiring tails, variant completeness owed. Art-sweep 72 candidates
  measured 0 QC fails at asset level (`Docs/CH1-ART-SWEEP.md`) — that
  is not final promotion (maker ≠ checker, playtest, device-where-
  applicable; doc 04 §1).
- 🟡 Organisation: `tile_hd_crater/graves` filed under `CastHD/`, not
  `Environment/` [benchmark WARN] — naming ticket, not a render bug.
- 🟡 `Assets/Presentation/Placeholder/` still on disk (unreachable,
  replaced set) — label/remove by owner ticket so it cannot be
  re-wired; placeholders never ship in 1A-Production.

### B-08 Materials / palette semantics (doc 04 §4) — 🟡 candidate
- ✅ Material families present: grass, dirt, stone road, marble plaza,
  corruption, crater, graves tiles [benchmark script]; warm cracked
  stone / white marble + vines / golden shrine / navy banner + red
  cross / green reclaiming grass / purple corruption pools is the
  locked style reference to judge against.
- 🟡 Per-asset palette measurement (white = only crystal colour;
  purple = corruption or Elyra lining only; red = eyes/gems/telegraph/
  heraldic cross; gold limits; navy limits; QC-RUBRIC §3.1 percentages)
  owed in independent re-QC for every candidate set. Presence ≠ pass.
- ⬜ 3D-pixel volume by eye per family (top/side faces, thickness,
  bevels, stepped shading, contact shadow) at gameplay scale;
  ≥3:1 local value contrast for gameplay-critical shapes; colour never
  the only carrier of critical information.

### B-09 Atmosphere + crystal FX (doc 04 §§4,9,11) — 🟡 / ❌ VFX final
- ✅ 48 VFX PNGs: crystal/Dual Blades, combat/telegraph, sanctuary/
  corruption, ambient sets present; Dawnbrand + telegraph sheets
  present; form candidates `form_dual_blades/sword/scythe_hd` present;
  depth skyline/foreground HD present; ambient dust/leaves/steam/
  splash/hearth wired in candidate integration; night variants +
  interior cutaway staged (candidate).
- ❌ **All 4 VFX sets FAIL final grading** (doc 04 §9): fix list +
  whole-set independent re-QC + in-engine telegraph radius measurement
  (drawn = true hit radius, never under player VFX/touch zones) +
  POCO FPS/thermal owed. Crystal form art remains placeholder-rule
  until the doc 04 §5 gate passes, HD candidates notwithstanding.
- 🟡 Weather/day-night/lighting not locked (doc 07); night grade is a
  flat overlay sprite, mist band quad + pool hazard diamond + shadow
  diamonds are retained procedural elements — label them candidate,
  do not call the atmosphere final. Shards must stay a separate rig
  layer in motion, never baked, never covering face/core (manual gate).

### B-10 Performance (doc 06 perf acceptance) — ✅ editor budget, ❌ device
- ✅ Ground merge landed: 1,117–1,151 active renderers in editor
  capture vs 2,000 budget (`Docs/PERFORMANCE-BUDGETS.md`); pooled/
  sliced cell builds, quality ladder 120→60→40 wired (recorded).
- ❌ **No POCO proof**: no 15–20 min thermal soak, sustained 120 FPS
  render + 60 Hz sim (median/p95/worst frame ms), touch verdict,
  audio speaker/headphone mix, or Neonyne playtest recorded. Editor
  numbers must never be presented as device results.
- ⬜ Worst-case route profile (sanctuary→exploration→multi-enemy→
  combo/ult→boss), CPU-vs-GPU triage, cold-run first-use hitches,
  seam sweep frame p95/max (QC-05), draw calls ≤100 preferred/≤120
  hard in combat, ~0 B/frame steady GC — all device-owed.

## 3. Exact remaining gaps (benchmark blockers, in order)

1. **Characters FAIL-final** (B-06): 8-dir cast/enemy/boss sheets +
   walk cycles; Elyra remaining ~61 frames (attack/dash/hit/death…);
   Elyra-vs-HD density decision; cast side-by-side gate.
2. **VFX FAIL-final** (B-09): re-QC all 4 sets, telegraph measurement
   in engine, crystal rig in motion, POCO perf.
3. **Gate 1A not passed** (B-05/B-10): QC-01…QC-05, QC-07, QC-08;
   uncoached playtest; APK packaging proof current build; POCO
   thermal/touch/audio verdict (1A-Production). No publish/APK send
   without Neonyne's explicit go for that build.
4. **Candidate re-QC** (B-02/B-03/B-07/B-08): independent checker
   (≠ maker) consistency + measured rubric + in-engine playtest for
   grass/tiles, modular joins, HD env, materials/palette, UI (113),
   audio (27/111 wired); rooftops/roots/weather doc 07 decisions.
5. **Validator hygiene**: retire/repair `validate_west_placeholder.py`
   (crashes on deleted file); fix SPEC E-04 text so
   `validate_shrine.py` passes; then `run_validators.py --all` +
   `validate_benchmark.py --all-validators` are one trustworthy gate.
   Consider wiring `validate_benchmark.py` into `--all` (integrator
   owns `run_validators.py`; not edited here to avoid parallel clash).

## 4. How to run the gate / promote an item

```sh
cd ~/workspace/Eclipsia
python3 Tools/validate_benchmark.py                  # fast static gate
python3 Tools/validate_benchmark.py --all-validators # + delegated suite
python3 Tools/run_validators.py --all                # existing suite
```

Promotion candidate → final (doc 04 §1, no Neonyne verdict awaited;
Neonyne may reject/reopen): independent QC = (1) consistency
side-by-side, (2) measured QC rubric, (3) in-engine playtest
(sorting/collision/readability, real Unity screenshots at phone size),
(4) device proof where applicable (touch/HUD, audio mix, VFX/combat
perf+telegraphs, animation feel, streaming/thermal). Record evidence
with build/source state, environment (Editor/headless/POCO),
pass/fail/skipped counts; label every image concept/mock/contact
sheet/in-game screenshot + placeholder/candidate/final + local/
published. Update this file, doc 04 §9 and doc 06 STATE together when
a FAIL clears — the script reads doc 04/06 gate state, so stale docs
keep the gate red on purpose.
