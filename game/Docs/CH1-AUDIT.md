# Chapter 1 integration audit — 2026-12-26 ~09:15 UTC

> **SUPERSEDED SNAPSHOT — corrected 2026-12-26 (production-art/docs
> consistency audit).** The body below is the 09:15 UTC state and is
> retained as history only; do not quote it as current. Current truth:
> - **Elyra production v3** (colder, less gold; Neonyne approved),
>   48 frames 8-dir idle×2+walk×4, 96×128 @ **PPU 48**, foot pivot
>   0.5/0.125, integrated, runtime copy hash-identical
>   (md5 `9c3e6865…`). v2/A3 = replaced sets. Human-look/low-health
>   robot-reveal = concept candidate only, **not integrated, not canon**.
> - **Two PPU standards, both locked:** characters/tiles/UI/VFX at
>   **PPU 48** (Elyra 48×72 px = 1.5 u); HD detailed-pixel props at
>   **PPU 128**, point/no-compression, foot pivot (0.5, 0.02), one
>   declared world height per prop kind, scale =
>   declared ÷ (heightAbovePivotPx ÷ 128) — never per-instance.
>   Known inconsistency: Elyra's pixel density (PPU 48) differs from
>   HD props (PPU 128); re-authoring Elyra ≈192 px tall was proposed
>   by QC and has **not** been done or approved. Decide before the
>   next character batch; do not claim one density game-wide.
> - **HD props integrated (final-candidates, pending Neonyne verdict,
>   sorting/collision walk-test, device check):** shrine
>   (354×512, single sprite — **no idle/resonance/secured state
>   frames**; v3 state set is a replaced set, never swapped in),
>   ancient tree, Briarford house, war wagon, white crystal cluster,
>   dead-tree/grave, signpost, market stall, briar bush, well
>   (8 QC-PASS props + shrine/tree/house).
> - **Not final, honestly:** strictly-final (QC-passed + verdict +
>   Final-Assets-eligible) count is **0**. The PPU-48 environment set
>   wired earlier was rejected by Neonyne ("way too bad") — it is a
>   rejected/candidate set still rendering where HD props don't cover
>   (tiles, walls, columns, banners, corruption pool, Millow/Veywatch
>   houses, graves), **not** "FINAL wired". HD tiles FAIL 12/12 and
>   VFX FAIL all sets (independent QC 9/31 PASS); gate/banner/column
>   FAIL (clipped), corruption pool/rubble FAIL (purple crystal
>   shapes), fence FAIL (no join system) — none integrated as HD.
> - UI (113) + audio are production **candidates** conditional on
>   verdict/listening/device. Cast/enemies/boss remain placeholder.
> - Gate 1A not passed; no publish/APK/Final Assets entry.

Snapshot audit only (parallel agents were landing files; shrine v2 landed
09:13 UTC during the audit). No code/art edited. Skills read:
`eclipsia_game_dev`, `unity_android_game_builds` (fast routes).
Gate 1A is **not** passed: this is a playable greybox/placeholder slice
with one production character, not a production Chapter 1.

**Scope change (2026-12-26): assets/level only — do not make characters.
Character art is deferred; existing placeholders stay** (Elyra improved
production body as-is, Nia/Maren/Alba/enemy/boss placeholders as-is; no
new cast/enemy/boss art, no Elyra combat-animation batch, no portraits).
Gaps below are re-prioritised accordingly; character items are listed
once as deferred, not as blockers. Level detail: `Docs/CH1-LEVEL-QC.md`.

## Verified this audit (cheap, headless)

- `bash Tools/run_self_tests.sh` → Roslyn compile **8/8 assemblies OK**,
  self-tests **20/20 suites PASS** (incl. Chapter1, Dialogue, WestMap,
  PlaceholderVisual, Integrator/boss, Save, Streaming, Addressables).
- `python3 Tools/run_validators.py` → **PASS 65/65**.
- `python3 Tools/validate_west_map.py` → **ALL PASS** (313 props,
  13 zones, 17 POIs; sanctuary→Briarford route, Aldenmere vista sealed
  pre-boss / open post-boss, no soft-lock found by BFS).
- `python3 Tools/validate_west_placeholder.py` → **ALL PASS**.
- Not run: Unity PlayMode, POCO, APK build. Existing APK
  `Builds/ticketc-proof/Eclipsia-0.1.0-ticketc-proof.apk` (07:39 UTC)
  predates dialogue/West/Alba/production Elyra — **stale, do not ship**.
  Addressables bundle also predates the 09:12 regenerated West cell
  scenes (`Docs/ADDRESSABLES-PROOF.md`).

## What is wired

- **Elyra improved (production v2): YES, wired.** 8 dirs × idle2+walk4,
  96×128 @48 PPU, foot pivot; runtime sheet
  `Resources/Placeholder/elyra_placeholder_sheet.png` is hash-identical
  to `Presentation/Production/Elyra/elyra_production_sheet.png`
  (md5 `e3b9ddc1…`), loaded by `ElyraPlaceholderSprite` (legacy names).
  16-facing quantised onto 8 rows. No attack/dash/hit/death/interact
  frames; floating shards/weapon are placeholder diamond quads
  (`GreyboxBootstrap.BuildFormPlaceholder`), not the white-shard layer.
- **Dialogue: YES, all 9 triggers wired** (`DialogueSession` +
  vendored Ink runtime + `Resources/Dialogue/chapter1.json.txt` +
  OnGUI `DialogueBox`, sim pauses, seen-flags persist via story flags):
  `game_start`+`first_combat` (fresh chain only), `meet_nia_maren`
  (sanctuary zone), `sanctuary_resonance`+`name_accept` (shrine),
  `remnant_boss_intro` (clearing), `remnant_boss_outro` (boss death),
  **`first_meal` + `chapter1_close` (Alba)**: proximity to
  `marker_alba` in `briarford`, gated naming→boss→meal, close chains
  onto meal finish/skip, quit-mid-close recovers at Alba, HUD objective
  override ("Travel to Briarford…" → "Chapter 1 complete…"), autosave
  between scenes. No talk verb/button — proximity only; early visit
  fires nothing (by design). Alba visual = generic villager placeholder
  sprite, warm-tinted; no Alba art.
- **Boss: logic YES, art placeholder/static.** `BossRemnant` anchored
  at `remnant_boss` prop: 3 phases, Sweep/Slam/Pool telegraphs (≤3,
  wall-clipped diamonds), arena engage/reset, HP = 60 s realised DPS,
  reward once, `remnant_broken` + Aldenmere checkpoint gate + outro +
  autosave on death, cleared-save restore. Visual is the static
  placeholder `Boss(0)` prop sprite — frames 1–4 (idle/windup/strike/
  telegraph) exist but are never swapped; boss never moves/animates,
  and the prop sprite stays after death (cell visual, not boss view).
- **West props/tiles: YES, all placeholder.** 128×128, 313 props,
  every kind mapped by `PlaceholderVisualMap` → environment/west
  sheets (houses per settlement, dead trees, purple corruption
  crystals, wall/fence segments, zone tiles); Nia/Maren markers use
  placeholder cast sheet frame S-idle-0 only (static, no idle/walk
  animation in world); Alba/Vey/Tomas = tinted generic villager.
  Streaming: 16 cells, Addressables proof subset 4 cells + fallback
  loader for 12; ground merged (≤2 renderers/cell).
- **Systems wired:** 60 Hz sim + interpolation, dash, Dual Blades basic
  chain, Dawnbrand unlock at shrine, repair/ultimate pools, touch HUD
  (OnGUI) + keyboard/gamepad, 1 enemy pack (5, crater only) with
  brains/telegraphs/tokens, sanctuary rest/respawn (2 sanctuaries),
  versioned save/autosave at safe boundaries, difficulty pricing
  (proposal, no settings UI), objective chain crater→boss
  (`Chapter1Slice`, terminal at boss; Briarford close is HUD/dialogue
  only, not a chain step), debug OnGUI line always visible.

## Production vs placeholder inventory

Production (only): Elyra v2 (above; A3 set retained as replaced
history, old porcelain placeholder frames also retained) and shrine
candidates — **neither shrine is wired**: `sanctuary_shrine.png`
(192×256, "production": true) and `sanctuary_shrine_v2.png`
(384×512, "production_candidate", **no .meta files yet**, PPU decision
96=same size vs 48=double-size landmark unresolved in its JSON).
All shrines in game still render placeholder `PropShrine` from the
environment sheet. No Resources copy / loader path for production props.

Placeholder (everything else): Nia+Maren (48 frames each), 4 enemy
families (16 frames each — **not even wired**: live enemies render as
coloured `UnitSprite` quads, enemy sheet unused), boss (5 frames,
frame 0 only), environment 48 + west 16 sprites/tiles, crystal-form
quads, HUD/dialogue OnGUI (no font/icons), DepthLayers.
**Absent entirely:** audio (0 clips, no AudioSource code), VFX
particles, title/pause/settings/map/fast-travel UI (fast-travel logic
exists, no UI caller), XP/level-up gain (fields persist, nothing
grants), production cast/enemy/boss/environment/UI art, cutscene
staging (dialogue is text box over live scene; Nia/Maren/Alba don't
move or face Elyra).

## Gaps blocking finishing Chapter 1 (assets/level scope, prioritised)

Deferred by scope change — **not blockers, do not start**: all character
art (Nia/Maren/Alba/Vey/Tomas, enemy families, boss, Elyra
attack/dash/hit/death frames + shard layer, portraits, cast-wide
consistency/Final Assets character check). Existing placeholders stay
exactly as wired above. (Wiring the already-existing enemy/boss
placeholder frames instead of coloured quads/static frame 0 is
integration, not character creation — optional P1 below.)

P0 — level/assets, chapter cannot be called finished without these:
1. **Shrine v2 unwired + undecided**: add .meta (pixel import policy:
   point, no compression, nPOT none), decide PPU 96 (same world size)
   vs 48 (double-size landmark), wire a production-prop loader path
   (today only `Resources/Placeholder/*` sheets load; all 4 shrine
   props render placeholder `PropShrine`), decide first-sanctuary-only
   vs all shrines, then regenerate Addressable West cells + rebuild
   bundle (bundle already predates the 09:12 cell regeneration).
2. **West environment production assets missing** — shrine is the only
   candidate; everything else placeholder. In-use set needing
   production versions (29 keys): tiles stone/grass/dirt/sanctuary/
   crater/field/corruption/plaza/graves/road (10); props column,
   banner, tree, dead tree, rubble, grave, corruption pool, white
   crystal, corruption crystal, houses Briarford/Millow/Veywatch,
   signpost, marble gate, marble wall, wood fence, market stall (18,
   + shrine). Plus grey-volume-only level dressing with no sprite at
   all: terrace/cliff faces, stair treads/risers, contact/cast
   shadows, DepthLayers background/foreground. Unused placeholder
   extras (wagon, bush, grass tuft, broken/marble column, navy
   banner, tile variants a/b) need a use-or-cut call before batching.
   Map-size decision (128 u ≈ 25 s crossing, QC-08) must land before
   production batching — stretching coordinates invalidates leg budgets.
3. **Level content empty / teach broken** (`CH1-LEVEL-QC.md` QC-01/02):
   crater teach pack (5, threat 9) aggros on spawn; approach, banner
   road, graves, corruption front, Aldenmere approach, wilds have zero
   encounters despite combat intensity labels; post-boss Alba leg is
   ~19 s of nothing. Needs encounter cards per zone (existing enemy
   placeholders, ≤6 live / ≤3 telegraphs) or honest relabel + space cut.
4. **No end-to-end proof**: no fresh-save PlayMode/POCO playthrough
   crater→shrine→boss→Briarford→close; compile/self-tests only.
   APK (07:39) + Addressables bundle stale; re-prove packaging after
   asset/level integration, then POCO touch/FPS/thermal + streaming
   seam sweep (12/16 cells still fallback synchronous build, QC-05).

P1 — level/assets finish quality:
5. Banner-road shrine respawn regression (QC-03: boss runback doubles
   after resting there — hint or shortcut); boss arena north-drop
   read + instant aggro on stair entry (QC-04); ZoneAt overlap strips
   (QC-07); validator suite: `validate_gate1a_geometry.py` red on
   brace-balance false positives, `run_validators.py` runs only 4/9
   validators (QC-09).
6. Audio assets absent (0 clips/code): music, SFX, telegraph sounds.
7. UI assets absent: HUD/dialogue are OnGUI text (no font/icons/
   panels), debug OnGUI line always visible, no title/pause/settings/
   map/fast-travel screens (fast-travel logic exists, no UI caller),
   no interact prompt at Alba/shrine.
8. Optional integration of existing character placeholders: enemy
   sheet frames instead of coloured quads, boss frame swaps + prop
   removal on death. No new character art.
9. Chapter-complete state: chain step/save flag for the close (today
   only `dialogue_seen.chapter1_close` + HUD text); docs stale
   (README + `Chapter1Slice` header still describe placeholder
   Elyra/dialogue labels/Gate1A-only level — refresh, doc 06 first).

P2 — later gates: full 16-cell Addressables, CellBuildScheduler
wiring, delta persistence through real unload, XP/progression,
bestiary, side quests, Briarford terrace height.
