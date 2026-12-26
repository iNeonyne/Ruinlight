# Eclipsia — Development Roadmap & Acceptance Criteria
- 2026-12-26 Neonyne verdict gate REMOVED, QC decides final: asset final promotion is now independent QC pass (checker≠maker: Consistency side-by-side + measured QC rubric + in-engine Playtest sorting/readability, device proof where applicable — touch/HUD, audio mix, VFX/combat perf, animation feel, streaming/thermal; static props/tiles owe no per-asset device proof). Neonyne informed, may reject/reopen; publish/APK/spend/delete/canon-identity remain Neonyne gates. Regrade (QC-RUBRIC §13, doc04 §1/§9, SPEC §9/E-04, eclipsia_game_dev + game_making_workflow skills/teams/art-team/orchestration/workflow-deltas updated): **HD-10 props FINAL (10 kinds incl. shrine idle/resonance/secured)** — 10/10 measured re-QC PASS, consistency contact/in-game, sorting walk-test 10/10 + Unity screenshots; **no POCO proof claimed**, Gate 1A-Production still owed/not passed. FAIL final honestly: Elyra v3 incomplete 48/109 + density gap, HD sweep/tiles/cast/enemies/boss/forms (independent re-QC/placement/single-pose), UI + audio (device proof owed), VFX all FAIL, PPU-48 env rejected, human-look concept-only. Strictly-final 0→10; Final Assets Space add is coordinator action. No publish/APK.
- 2026-12-26 Ch1 HD PASS props integrated + HD scale standard locked: **HD props PPU128, point/no compression, foot pivot (0.5, 0.02), declared world heights vs Elyra 1.5u — wagon 3.2u, white crystal 2.4u, dead tree/grave 3.6u, signpost 2.2u, stall 3.2u, bush 1.6u, well 2.8u, Briarford house 4.0u (shrine 4.0u/tree 3.0u authored unchanged); footprint/collision/sorting unchanged for existing props, new wagon/well/bush props authored.** PASS props only per independent QC; FAIL tiles/VFX/props not integrated. Proof compile 8/8, self-tests 20/20, validators 65/65 + west_map ALL PASS, Unity screenshots your_files/ch1-hd-props-briarford-screenshot.png + ch1-hd-props-graves-screenshot.png. Gate 1A not passed; no publish/APK.
- 2026-12-26 repair audit (PR #1, adapted): Elyra production v3 is the current approved identity; its integrated 48-frame 8-direction idle/walk sheet is a base set, not the 109-frame full-character target. Shrine runtime is the 354×512 HD sprite at 128 PPU with idle/resonance/secured state variants delivered as final-candidates (scale/alpha flicker pulse); shrine v3 animated sheets are historical/replaced. Shrine validator and E-04 docs target the HD asset + state variants. Gate 1A remains not passed; no device verdict or APK/publish.

- 2026-12-26 Ch1 art honesty correction: **strictly-final assets = 0.** HD detailed-pixel props @ **PPU 128** integrated as final-candidates pending verdict (shrine single-sprite/no state frames, tree, Briarford house, wagon, white crystal, dead tree, signpost, stall, bush, well); Elyra **production v3 colder/less-gold** @ PPU 48 integrated (candidate, cast gate pending). PPU-48 env set Neonyne rejected ("way too bad") still renders where HD doesn't cover — candidate/rejected, NOT final. HD tiles FAIL 12/12, VFX FAIL all sets, gate/banner/column/pool/rubble/fence FAIL not integrated. UI/audio candidates conditional. Characters placeholder. Gate 1A not passed; no publish/APK/Final Assets.
> **Canonical roadmap (Neonyne, 2026-12-26):** this handoff roadmap replaces
> the previous roadmap. Canonical source:
> `~/workspace/eclipsia-handoff-review/Eclipsia_Agent_Handoff/docs/06_ROADMAP_AND_ACCEPTANCE.md`
> (working docs used onward). `~/workspace/ruinlight-design/roadmap.md` is a
> synced copy of this document — edit the canonical handoff doc first, then
> sync the copy; on any conflict between the two copies, the handoff doc wins.
> Canon itself still lives in `~/workspace/ruinlight-design/gdd-canon.md`
> and wins over this roadmap on story/design conflicts.
> **Canon revision line (2026-12-26, cite this one):** Q1–Q200 + World
> Q1–Q50 base; §22 authorised working-canon proposals; §23 lore fix-all;
> §24 story fix-all 12; §25 story completion (12-chapter working outline,
> Ch.1 dialogue v1 drafted 2026-12-26 on Neonyne's go); §26 Elyra redesign — current production v3 colder/less-gold, white crystals
> (A3 porcelain-mourner/twin-tail concept superseded); **§27 crystal forms (Dual Blades/Sword/
> Scythe, Neonyne 2026-12-26) is the latest canon section** and
> supersedes the old 3-skill/no-manual-switching loadout (see Crystal
> forms tickets below; Gate 1A-Greybox scope unchanged). Mechanics decisions applied 2026-12-26 to
> gdd §§3.3/4.3/4.5/5.7/6.1 (see STATE digest); difficulty presets are
> still open and are not canon. Live status:
> `~/workspace/ruinlight-design/PROGRESS.md` and `CHANGELOG.md`;
> open decisions: `07_DECISIONS_NEEDED.md` in the handoff package.

## STATE digest (2026-12-26 — Framework V2 + Chapter 1 parallel-ticket integration (gameplay/West/dialogue/performance); neither 1A-Greybox nor 1A-Production passed)

Cold-start orientation; this digest supersedes the snapshot below where
they conflict (snapshot retained as pre-Framework-V2 history). Live
detail: `~/workspace/ruinlight-design/PROGRESS.md` / `CHANGELOG.md`.

- **Chapter 1 parallel-ticket integration 2026-12-26 (integrator proof at
  merge freeze: compile 8/8 assemblies, self-tests 20/20 suites,
  validators 65/65, `validate_west_map` ALL PASS (313 props),
  `validate_dialogue` 14/14, EditMode 27/27, real Unity screenshot
  capture world visible with 1,117 active renderers vs 2,000 budget —
  placeholder greybox editor capture, not a device result):**
  - *Gameplay:* `remnant_broken` granted only on boss defeat
    (GameSaveSession / `ElyraController.GrantRemnantBroken` /
    GreyboxBootstrap; clearing entry grants nothing, asserted in
    WestMapSelfTests + `validate_west_map`), boss arena-corner reset,
    objective-stick fix, teleport zone sync, sanctuary
    radius/no-aggro/autosave at any sanctuary.
  - *West:* Aldenmere vista precinct sealed pre-boss via
    `gate_aldenmere_checkpoint` keyed to `remnant_broken` (blocker
    disabled on boss defeat), boundary walls as per-cell segments,
    313 props, banner-road shrine POI aligned to its prop
    (38.15,-6.2; west-side touch within the 3u rest radius). Baked
    Addressables proof-subset cell scenes regenerated with merged
    ground; Addressables content bundle not rebuilt.
  - *Dialogue:* Alba interaction wired, `first_meal` +
    `chapter1_close` fire (all 9 triggers), staging gate, chain fix,
    Briarford autosave boundary, objective updates.
  - *Performance:* sliced/pooled cell builds, cliff cache, zero-alloc
    streaming tick, `RectBroadphase` (collision ~295→~2 candidates),
    quality-ladder wiring, 1,117 renderers vs 2,000 budget.
  Unproven: POCO FPS/thermal/feel and device playtest. **Gate 1A
  (1A-Greybox and 1A-Production) not passed**; no publish, no APK.
  Elyra A3 production art is separate-agent WIP, not in this sync.
- **Current position: Framework V2 greybox + mechanics code landed
  and integrator-proven headless (2026-12-26).** Fresh Unity
  6000.3.31f1 project at `~/workspace/Eclipsia` (repo copy: `game/` in
  `iNeonyne/Eclipsia`): Gate 1A greybox (crater → sanctuary terrace →
  causeway → remnant clearing, exact iso footprints, Elyra controller
  60 Hz sim + interpolation, camera rig, touch HUD, Ch.1 enemy pack),
  Elyra white-crystal placeholder sprite set (placeholder, not
  production art), and the mechanics modules below. Gate 1A (Western
  Awakening Battlefield) is split into two sequential sub-gates —
  **1A-Greybox** (playable proof, placeholder allowed) then
  **1A-Production** (production art/audio, POCO verdict) — and
  **neither is passed**: no playable-proof verdict, no POCO verdict,
  no production art, no APK.
- **Integration sync 2026-12-26 (4 tickets landed, coordinator-verified:
  `run_self_tests.sh` 20/20 suites ALL GREEN, validators 65/65,
  `validate_west_map` + `validate_west_placeholder` ALL PASS):**
  - *CF-2 crystal form switching + HUD wiring — DONE* (headless/editor
    proof only; placeholder form art only). Suites went 19/19 → 20/20
    with the wiring tests. No POCO/Play feel proof; Gate 1A scope/verdict
    unchanged (Dual Blades + Dawnbrand in Ch.1).
  - *West placeholder props/tiles — DONE (placeholder, not production
    art):* 16 new placeholder sprites + `PlaceholderVisualMap` mapping
    West props/tiles to placeholder visuals.
  - *Addressables loader proof — proof subset DONE, remainder unproven:*
    `com.unity.addressables` 2.7.4 was already pinned (no new package);
    2x2 proof cells, Linux editor bundle 592 KB, editor PlayMode load
    283 ms (`Docs/ADDRESSABLES-PROOF.md` in the Unity project).
    Unproven remainder: Android-player content, POCO runtime
    load/unload + frame/thermal under streaming, full 16-cell
    generation, delta persistence through real scene unload. Library
    bundles are build output and are not committed.
  - *Open-world performance audit + pooling + budgets — DONE:*
    `Docs/PERFORMANCE-BUDGETS.md`. **Ground merge landed 2026-12-26:**
    ground/terrace tiles combine into ≤2 meshes per cell (was 1024
    tile renderers/cell, ~10k in the 3x3 ring); real Unity screenshot
    capture logged 1,151 active renderers vs the 2000 budget
    (placeholder greybox editor capture). No device FPS/thermal claim.
  Honest labels: placeholder art, no POCO/Play feel proof, Gate 1A
  (1A-Greybox and 1A-Production) **not passed**, no publish, no APK.
- **Implemented in code [integrator proof 2026-12-26: compile 6/6 (55 sources, 0 errors / 0 warnings), self-tests 954/954, EditMode 16/16 headless, mutations 5/5, streaming seam stall 0]:**
  - *Attack* — `Assets/Core/Combat/` (stats, fixed-element skill
    catalog + independent cooldowns, dash, telegraphs, TTK/balance,
    validator) + `AttackChain`/`HitResolution` and
    `Assets/Gameplay/Combat/ElyraAttackVerb.cs` (3-hit shard chain
    90/100/140% ATK over 70 ticks, 120 ms buffer, soft-aim arc,
    one hit per target per swing); enemy roles/tokens/brains in
    `Assets/Gameplay/Enemies/`.
  - *Save* — `Assets/Core/Save/`: versioned envelope + SHA-256,
    refuse-newer, migrations, atomic write + backup fallback, corrupt
    quarantine, separate throttled autosave. Pure C#, no package owns
    the format.
  - *Sanctuary* — `Assets/Gameplay/Sanctuary/`: discover / rest-heal /
    fast-travel gating / death-return state machine on stable IDs,
    wired to save sync; death→last sanctuary is gameplay only.
  - *Streaming* — `Assets/Core/Streaming/` pure residency authority
    (predictive load ring, pins/refcounts, epoch, delta persistence by
    stable ID, seam-walk simulation) + `Assets/Gameplay/Streaming/`
    adapter (`ICellLoader`, fake loader, `StreamingDirector`); Addressables
    loader proof subset landed 2026-12-26 (see integration bullet) —
    residency scaffolding + proof cells, not production content.
  Each module carries framework-free self-tests (`RunAll()`).
  **Integrator proof (2026-12-26): compile 6/6 (55 sources, 0 errors / 0 warnings), self-tests 954/954, EditMode 16/16 headless, mutations 5/5, streaming seam stall 0.**
  Headless proof only — not POCO, APK, production-art, 1A-Greybox or
  1A-Production proof.
- **Bigger West map greybox started (Neonyne, 2026-12-26):** 128x128u
  West region around the Gate 1A opening (`Assets/Data/WestMapLevel.cs`:
  13 zones, 17 POIs, 313 placeholder props (count updated at Chapter 1 integration); banner road, Briarford,
  Millow, Veywatch Post, Aldenmere approach/gate vista (Gate-Widow stays
  Ch.2), graves + corruption-front secrets; second sanctuary Banner Road
  Shrine rest-wired). Streaming cells integrated: 16 cells of 32u
  (`CellPartition` + `WestCellLoader` + `StreamingDirector` ground-plane
  provider; global collision/heightfield, residency-driven cell visual
  activation — greybox proof, Addressables memory streaming still later).
  No-climb enforced (stairs only gain height; clearing north gap is a
  one-way drop). Proof: compile 6/6, self-tests 15/15 suites,
  validators 65/65 + `validate_west_map.py` ALL PASS (resonance gate
  closed = clearing unreachable). Master list `Docs/WEST-MAP.md`,
  preview `~/workspace/your_files/west-map/west-map-greybox-preview.png`
  (placeholder, not production/Unity screenshot). Gate 1A scope/verdict
  unchanged; final West map size open (128u ~25s crossing, dense).
- **Story asset list (Neonyne, 2026-12-26):**
  `~/workspace/ruinlight-design/story-asset-list.md` — full production
  manifest needed for the story: cast (29 named + entity, variants),
  bosses/trials/enemy families, crystal forms/skills/abilities, 5
  regions/settlements/tiles/props/dungeons, chapter-unique staging,
  UI/HUD/icons/map/bestiary/skill trees, VFX, music/SFX/ambience,
  gate order and open items. Planning list, not canon; scope caps bind
  each chapter ticket; deleted pre-restart assets count as not existing.
- **Ticket D docs/GitHub prep (2026-12-26):** folder READMEs stale-fixed
  (project README audit items 14–18: layout incl. HUD/Placeholder/Tools
  suite, touch-primary controls, full package pins, gate identity,
  integrator-wiring status; root/AGENTS/docs READMEs: 12-chapter working
  outline not a lock, §26 white-crystal Elyra, Final Assets frozen;
  story arc1–3 packs banner-labelled superseded §22/15-chapter history,
  not to author from). Difficulty presets reconciled to **OPEN pending
  Neonyne** in gdd §5.7, doc 03, doc 07 and `DECISIONS_NEEDED.md`
  (decision note with options; no agent decision taken). Validators
  `[ran: python3 Tools/run_validators.py → PASS 65/65]`; game code and
  skills were already identical to the repo staging, so this push is
  docs-only (WIP-safe while parallel tickets edit code). Docs Space
  `eclipsia-docs` refresh (seed 17) is a parent action — depth-2
  subagent cannot edit the Space; refresh notes in PROGRESS.
- **Integrator wiring done (2026-12-26, next gate):** combat loop,
  enemy loop, boss and HUD wired; dash 3.6 u / 0.32 s with 200 ms input
  buffer; self-tests 9/9 suites, validators 65/65. Unity licence dead —
  no Play-mode proof. Placeholder environment set: 20 sprites, labelled
  placeholder (not production art). Neither 1A-Greybox nor
  1A-Production is passed; no POCO verdict, no APK, no publish
  without Neonyne's explicit go.
- **Old project archived:** the previous Unity project was archived to
  recoverable trash `20261226-053205` (2026-12-26) and production/final
  assets were deleted earlier that day (recoverable trash). Neither is
  the production tree; fresh art only via the Framework V2 pipeline
  (greybox → style lock → pilot → batch). Elyra's current approved
  identity is production v3 colder/less-gold (short white bob, half-lidded
  red eyes, black segmented armour dress, gunmetal/silver trim, purple
  lining only, white separate crystals; gdd §26). The A3 porcelain-mourner
  twin-tail concept is superseded history. The integrated 48-frame
  idle/walk sheet is a base set, not the full character animation set.
- **GitHub:** docs, skills and Framework V2 game code uploaded to
  `iNeonyne/Eclipsia` (2026-12-26); coordinator handles uploads
  (hourly/after milestones, secret-audit first — Neonyne, 2026-12-26).
  **No publish, no APK release** — publishing or sending any build
  still needs Neonyne's explicit go for that build.
- **Building authorisation scope (current, supersedes every
  "building stopped / remains stopped / held" line below, which are
  pre-Framework-V2 history):** Framework V2 building is authorised and
  in progress under coordinator-dispatched tickets in
  `~/workspace/Eclipsia` (greybox, combat, attack/save/sanctuary/
  streaming, HUD, enemies, Elyra production v3 48-frame base sheet integrated
  (8-dir idle/walk; remaining actions and cast-wide art deferred). Still needing Neonyne's explicit go each time:
  publish/APK release or sending a build, spending, and deletions
  beyond the already-approved old-asset cleanup. A new "stop" from
  Neonyne stops building at once, as before.
- **Gate identity (audit items 1+4, settled for docs):** Gate 1A is
  two sequential sub-gates, never one blended verdict.
  **1A-Greybox** is the playable proof of the Western slice —
  layout/camera/collision/sorting, combat, sanctuary/death loop,
  boss, touch layout — with placeholder art/audio **allowed** if
  labelled placeholder wherever shown and listed in a placeholder
  inventory. **1A-Production** fits production art/audio to that
  proven greybox and is judged on the POCO (Neonyne's verdict).
  The current tree is a 1A-Greybox *candidate* state — grey
  primitives, placeholder Elyra sprites (labelled placeholder, not
  production), Nia/Maren markers, **no dialogue**. That is **not**
  1A-Greybox passed (no playable-proof evidence yet), **not**
  1A-Production passed, and **not** C1 passed. Placeholder art/audio
  must not ship in a 1A-Production build, be presented as production,
  or enter the Final Assets Space; the old placeholder-dialogue demo
  exception is superseded for Framework V2 — story is the 12-chapter
  working outline with no dialogue for now. Passing 1A-Greybox
  authorises production art/audio fitted to the proven layout; it
  does not pass C1 and does not authorise content scale-up.
- **Packaging proof sequencing (audit item 2):** R0 Android packaging
  proof has **not** been done in the fresh project and no waiver is
  recorded `[unproven: no APK built from ~/workspace/Eclipsia]`.
  Greybox/HUD/combat code landed ahead of it; that deferral is an open
  risk, not a pass. An installable-APK packaging proof is required
  before a 1A-Greybox verdict (a packaging/smoke proof only — it is
  not the POCO feel/thermal verdict, which belongs to
  1A-Production) — do not inherit the v0.1.3 packaging-surprise
  failure mode.
- **Final Assets Space frozen:** slug `ruinlight-final-assets` is
  frozen/history until the Framework V2 art pipeline (greybox → style
  lock → pilot → batch) produces new final/production assets. Old
  final assets were deleted; do not add placeholders, replaced sets,
  or source/tool files, and do not treat its old contents/counts below
  as current.
- **One roadmap:** sequencing is **C1–C12 chapter gates** (Chapter 1 =
  Gate 1A first, as 1A-Greybox → 1A-Production; C1 is complete only
  when 1A-Production passes). The Phase 2–9 / arc-gate plan further down is
  demoted to history — its content/acceptance requirements survive as
  inputs to the chapter gates, but it is not a parallel roadmap and
  its phase numbers must not be cited as current sequencing.
- **Binding decisions:** agents-only development; Neonyne directs,
  decides, playtests, publish go/no-go. Canon in `gdd-canon.md` (§25
  story, §26 Elyra) wins on story/design conflict; doc 06 is the only
  roadmap, `roadmap.md` its identical mirror. Mechanics §11 decisions
  applied (repair-energy converter, neutral basic shards, level cap 50,
  free sanctuary respec, time-only death penalty, ult Ch.8);
  **difficulty presets still open** (not applied, needs Neonyne
  approval); remaining scope counts stay trimmable/deferred proposal.
  Canon revision: gdd §26 (Elyra redesign) is latest — see header. No side camera, Godot
  production, gear/parry/stamina/lock-on, placeholder art/audio in
  1A-Production builds (labelled placeholder allowed only in
  1A-Greybox), or dialogue drafting for now.
- **Blockers / open:** Addressables remainder
  (Android-player content, POCO streaming proof, full 16 cells — proof
  subset done, see integration bullet); sanctuary respawn-point authoring;
  Elyra concept/identity sheet; Android packaging proof (not done, no
  waiver — above), 1A-Greybox playable proof and the 1A-Production
  POCO verdict still ahead; difficulty
  presets open; movement-tune split to align before any feel verdict
  (live controller `ElyraMetrics`: walk 3.2 u/s, dash 2.6 u / 0.16 s;
  combat `DashRules`: dash 3.6 u / 0.32 s, input buffer 200 ms vs
  controller 120 ms — code discrepancy flagged in mechanics proposal
  §2, integrator to pick one tune).
- **Next up:** regenerate Addressables cell scenes with merged ground
  before the next content build, then next-gate tickets under the
  coordinator (code, art and docs cleanup in parallel, disjoint files). 1A-Greybox and
  1A-Production both remain **not passed**: no playable-proof or
  POCO verdict, no APK, no publish, no production art yet.

## Current status snapshot (2026-12-26, pre-Framework-V2 — history)

> History only. Everything in this snapshot — old project path, demo
> versions, production-asset counts, Final Assets Space contents, and
> "building stopped" — is superseded by the STATE digest above. Do not
> cite it as current reality.

- **Current gate: Phase 1A** Western Awakening Battlefield slice in Unity
  (`~/workspace/ruinlight-demo`, product “Eclipsia Demo v0.1.3”); isometric
  dimetric for now, side camera parked; 120 FPS render + 60 Hz combat.
- Production assets integrated: Elyra, environment, unified Nia/Maren/
  enemy/boss, VFX, UI kit/ECLIPSIA logo/app icon, audio (4 loops + 24 SFX);
  742 final-art PNGs imported; Final Assets Space (slug
  `ruinlight-final-assets`) organized, 826 assets incl. audio previews.
- **Dialogue:** placeholder beats ship in the demo (Neonyne decision
  2026-12-26 — Nia/Maren awakening, sanctuary intro, Dawnbrand unlock);
  final Chapter 1 dialogue later, not a Gate 1A blocker, labelled known
  issue. Chapter 1 draft v2
  (`~/workspace/ruinlight-design/content/chapter1-ashes-of-the-west-draft.md`)
  stays a draft — lore may change, not locked canon, not integrated yet.
- **Demo build status:** compile clean; Linux autotest PASS (QaChecks
  0 failures; first area/sanctuary/dialogue/Dawnbrand/boss telegraph/final
  art); screenshot set captured incl. title, awakening, sanctuary,
  dialogue, Dawnbrand, boss arena, white/light/dark/battlefield
  presentation (`~/workspace/your_files/ruinlight-demo/shots-firstarea-final/`).
  **New Android APK not done yet:** Android packaging failed in Gradle
  resolving `com.android.application 9.1.1` (plugin download/cache, not
  game code); local-cache workaround/rebuild was in progress when **Neonyne stopped building (2026-12-26: "Stop building") — building remains stopped until Neonyne says to resume** [history: superseded for Framework V2 scope, see STATE authorisation], and any partial fix edits from that pass are untested. Not POCO-proven;
  Gate 1A verdict still needs Neonyne's POCO playtest.
- **Building stopped; publishing: explicit go only.** [history:
  building authorisation now per STATE digest] Building was
  stopped until Neonyne said to resume (2026-12-26). Separately, no
  publish and no APK in chat for any build without Neonyne's explicit go
  for that build. Historical builds: v0.1.0 published GitHub
  release (pre-canon, placeholder art); v0.1.1/v0.1.2 local only,
  unpublished; source not pushed. Repo `iNeonyne/Eclipsia` (renamed from
  Ruinlight 2026-12-26, old URL redirects).
- Packages: free Unity layer pinned (2D tools, Input System, Cinemachine,
  Addressables, Ink) + DOTween 1.3.045 verbatim/gitignored,
  presentation-only. Blocked: Virtual Joystick Pack + PixelBattleText
  (Asset Store account download); Better Rule Tiles paid/skipped; URP
  Flipbook VFX Lite deferred (Built-in RP). Packages never skip Gate 1A.
- Godot project/fork research: stopped/reference/reusable-assets only
  (Neonyne stayed with Unity 2026-12-26).
- **Canon rework recorded (2026-12-26), no scope change:** the Exodus from
  Threnos (races once together in the Center, fled outward after Aevon's
  sacrifice, built the ring capitals Aldenmere / Kharum Gathering /
  Karadun / Lirathen around ruined Threnos, warred over land, resources,
  blame, and the gods) and the gods scattered (eight lesser gods once
  under Aevon in one order centred on Threnos, separate ways after the
  sacrifice, no successor; Protector/Purist are philosophies, not blocs)
  are settled in docs 00/01/02/07 and propagated to docs 03/04/05 and this
  roadmap. Gate 1A scope was unchanged and building remained stopped
  at that point [history: superseded, see STATE digest].

**Current reality:** see STATE digest at top — fresh Framework V2
project `~/workspace/Eclipsia`, greybox + mechanics built and
integrator-proven headless (954/954 self-tests); Elyra production v3
48-frame base sheet integrated (8-dir idle/walk), with full character
actions and cast-wide approval still outstanding; old project/assets
deleted/archived; neither 1A-Greybox nor 1A-Production passed, no
POCO/APK/publish. This paragraph supersedes the older pre-V2 snapshot.

**Working model:** agents-only development — agents handle code, scenes,
art/assets, builds, tests, screenshots, docs, and release preparation;
Neonyne directs, decides, playtests, and gives publish go/no-go. Work
proceeds in parallel within the approved scope; escalate genuine decisions
(see `07_DECISIONS_NEEDED.md`), blockers, and publish permission — do not
stop and wait for approval at every step, and do not expand scope silently.
Publishing/release requires Neonyne's explicit go for that build. The
Final Assets Space (slug `ruinlight-final-assets`) is **frozen/history**
until Framework V2 produces new final/production assets; when it
unfreezes, only those new finals go in, kept organized — placeholders,
old/replaced sets, and source/tool files are excluded.

## Canon scope and labels

Full-game canon is a fixed authored story (no branching), five regions,
sanctuaries, optional bosses/dungeons, crystal progression, and no
conventional gear. Settled canon now includes the Exodus ring and the
scattered gods (above; docs 00/01/02, doc 07 Settled): concentrations are
Exodus settlement patterns, real but never exclusive and never original
homelands; blame myths are believed, never true, never species traits;
the church's pantheon worship preserves the old shared order and Exodus
sanctuary network without the gods acting as one, and its protect/hunt/use
split (Q30) mirrors their fragmentation. **Working-canon proposals (§22)**
— 8 elements, exact kit/abilities, chapter beats/route, god domains — are
buildable replaceable data, not original Q answers; god names are
confirmed (delegated Q26) and capital/settlement names are settled
delegated small-detail canon. **Unresolved** — exact map positions/route
layouts, Exodus dates/leaders/route order, named post-Exodus wars, gods'
exact duties under Aevon / departure order and timing / any succession
attempt, formulas, rosters, sanctuary count/locations, entity origin —
must not be invented as canon (creator is settled: Aevon, finale-only
reveal; Story Q1–Q34 stand as recorded in doc 07). Assistant-proposed
§20 ideas are not canon. Demo scope remains only the Western slice.

## Current gate — Gate 1A (= C1; formerly Phase 1A): Western Awakening Battlefield slice, in two sub-gates

Gate 1A is **split into two sequential sub-gates** (audit item 1).
They are judged separately, in order, and neither verdict may be
borrowed from the other:

1. **1A-Greybox — playable proof, placeholder allowed.** Proves the
   slice *plays*: layout, camera, collision/sorting, combat,
   sanctuary/death loop, boss, touch layout. Placeholder art/audio
   (grey primitives, placeholder sprites, markers, silence or temp
   audio) is allowed here only, labelled placeholder wherever shown
   and listed in a placeholder inventory attached to the build.
2. **1A-Production — production art/audio, POCO verdict.** Fits
   production art/audio to the proven greybox, ships no placeholder,
   and is judged by Neonyne's playtest on the POCO X6 Pro 5G
   (fluidity, controls, 120 FPS thermals, sanctuary/bestiary/death
   loop). **C1 passes only when 1A-Production passes**; content
   scale-up waits for that verdict.

Passing 1A-Greybox authorises production art/audio production fitted
to the proven layout (greybox → style lock → pilot → batch) and
fixes; it does not pass C1, does not prove feel/thermals/readability
of final art, and must never be reported as "Gate 1A passed" without
the sub-gate name. Any layout/mechanics change after 1A-Greybox
reopens the affected greybox checks, and 1A-Production re-runs the
greybox acceptance on the production build — production dressing
must not hide a layout, collision, sorting or telegraph regression.

The playable Unity opening of Chapter 1, *Ashes of the West*, before
any content scale-up:

- Elyra awakens among soldier remains near the abandoned Western kingdom.
- Meets Nia and travelling healer Maren; first sanctuary established.
- Crystal system damaged/partly locked; **Dawnbrand Arc** unlocks.
- Basic enemy encounters with hit-to-reveal analysis; corrupted battlefield
  remnant boss encounter; Chapter 1 completion state.
- Bounded exploration/combat only — do not build the full capital or region.
- Dialogue: **Chapter 1 v1 drafted** (Neonyne, 2026-12-26;
  `content/dialogue/chapter1.ink`, inklecate-compiled, blind test
  17/20), not yet integrated into Unity and not a Gate 1A-Greybox
  blocker; later chapters await Neonyne's go. The pre-V2
  placeholder-dialogue demo exception remains superseded.
- Touch joystick + buttons (keyboard also supported), safe-area/punch-hole
  correct on the POCO X6 Pro 5G; 120 FPS render + 60 Hz combat simulation
  with interpolation and ~120 ms input buffering; thermal/dynamic-quality
  ladder active. (Target in 1A-Greybox; proven on device only in
  1A-Production.)

Exact opening, naming staging, sanctuary flow, boss phases, Dawnbrand
unlock presentation, and layout/pacing are the open decisions in
`07_DECISIONS_NEEDED.md` — build around them without inventing canon;
judge layout/pacing/combat from 1A-Greybox play and final feel/art
from the 1A-Production POCO verdict.

### 1A-Greybox acceptance (playable proof; placeholder allowed)

All of the following, with evidence attached to the build. Production
art/audio, cast consistency, final readability, sustained FPS/
thermals and Neonyne's feel verdict are **not** required here and
must not be claimed from greybox evidence:

- **Fresh-save playthrough** start → sanctuary → boss →
  sanctuary/completion with no soft-locks, no blocking bugs, and
  death returning Elyra to the last sanctuary. Placeholder markers
  for Nia/Maren and temp staging are acceptable; the beats and state
  transitions must be real, not scripted past.
- **Level/camera proof:** critical path legible at every fork, one
  West landmark orienting the slice, foot-box collision and foot-Y
  sorting walk-tested against every prop type (no clipping, no
  invisible walls), camera follow/deadzone/lookahead/clamp tested in
  all directions and at arena edges, room-graph gating/soft-lock
  check (Dawnbrand resonance) passing.
- **Skill elements immutable at runtime**: Dawnbrand Arc is always
  Radiance (Dual Blades form, gdd §27 — the only form in Gate 1A;
  Form button hidden); no element swapping, no fourth skill slot.
- **Independent resources**: individual skill cooldowns, crystal
  repair energy, and ultimate gauge operate and display separately;
  ultimate self-damage never drops Elyra below 1 HP; bestiary is
  closed during combat; rare variants (if present) are unmarked with
  no sound sting. Telegraphs readable by shape/value/motion at phone
  size in placeholder form — final-art readability is re-judged in
  1A-Production, and no telegraph may rely on placeholder audio.
- **Compile + autotest**: clean Unity compile; automated tests pass,
  including cooldown independence, resource separation, analysis,
  save/load, and sanctuary behaviour; same input script at 30/60/120
  render FPS gives the same combat outcomes.
- **APK packaging proof**: installable Android build (ARM64/IL2CPP)
  with version/build identity recorded and install/smoke-launch
  evidenced, labelled a greybox/placeholder build; published vs local
  labelled honestly; no publish/send without explicit go. This
  proves packaging only — it is not a POCO feel, touch or thermal
  verdict.
- **Touch layout**: joystick walk/run bands, dash/attack/skill/
  ultimate buttons, and interact reachable and responsive with
  buffering (Editor/simulated input acceptable evidence here);
  phone-size screenshots showing HUD and touch controls inside the
  safe area, clear of the punch-hole; touch zones never hide
  telegraphs; left-handed mirror works. Final touch feel is judged
  on the POCO in 1A-Production.
- **Placeholder inventory**: every placeholder asset, marker, temp
  sound and missing system listed with its 1A-Production replacement;
  every screenshot/video labelled greybox/placeholder. No placeholder
  enters the Final Assets Space or is presented as production.
- **Known issues** documented with the build, honestly labelled
  (including everything not yet POCO-proven), with no claim presented
  as verified that was only checked headless or in the Editor.

### 1A-Production acceptance (production art/audio; POCO verdict)

All of the following, with evidence attached to the build.
1A-Greybox must already have passed, and its acceptance is re-run on
the production build (playthrough, resources, compile/autotest,
save/load, sanctuary, camera/collision/sorting) — a production
regression reopens the affected greybox check:

- **Production art, no placeholder shipped**: fresh Framework V2
  production assets (greybox → style lock → pilot → batch; old
  production assets were deleted) for Elyra, Nia, Maren, enemies,
  boss, environment, VFX and UI, fitted to the proven greybox.
  Placeholder inventory audited to zero in the shipped build.
- **Production audio**: music/ambience/SFX/UI audio per the audio
  acceptance below (mixer routing, loudness, telegraph cues with
  visual counterparts), listened to on POCO speaker and headphones.
  No temp/silence placeholders remain.
- **Screenshots**: in-game captures at phone size showing production
  assets, HUD, and touch controls inside the safe area, clear of the
  punch-hole, labelled production with build version.
- **Readability**: Elyra/Nia/Maren/enemy/boss identities consistent
  per-character and cross-character (one sprite style family);
  white/light/dark/battlefield presentation checks pass; contact
  shadows ground every actor; binary alpha edges; telegraphs
  readable at phone size in bright and low light.
- **APK**: installable Android build (ARM64/IL2CPP) with
  version/build identity and checksum recorded; published vs local
  labelled honestly; no publish/send without Neonyne's explicit go
  for that build.
- **POCO proof**: on the POCO X6 Pro 5G, after a 15–20 minute thermal
  soak in representative combat — sustained 120 FPS render target
  (median/p95/worst frame reported), 60 Hz tick within budget,
  quality-ladder steps and render scale logged, temperature/battery
  drain recorded. A sustained miss after the ladder is a gate
  failure to fix, not a silent retarget.
- **Touch verdict**: joystick walk/run bands, dash/attack/skill/
  ultimate buttons, and interact all reachable and responsive with
  buffering on the POCO; touch zones never hide telegraphs;
  left-handed mirror works.
- **Known issues** documented with the build, honestly labelled,
  with no claim presented as verified that was only checked in the
  Editor.

Gate verdict (fluidity, controls, 120 FPS thermals,
sanctuary/bestiary/death loop, production readability) comes from
Neonyne's POCO playtest of the 1A-Production build, before content
scale-up. Only then is Gate 1A / C1 passed.

## Cross-discipline acceptance and evidence matrix

A gate or phase does not pass because the project compiles, an autotest is
green, or a screenshot looks right in isolation. For Gate 1A, evidence is
split by sub-gate: 1A-Greybox evidence covers gameplay/combat mechanics,
level/camera/collision/sorting, save, compile/autotest, APK packaging and
touch layout in placeholder form; 1A-Production adds art, animation/VFX,
audio, readability and POCO evidence on the production build. Evidence
from one sub-gate never substitutes for the other. Each area below needs its
own evidence attached to the build/report; evidence states what was
actually checked, on what build, and where (Editor, Linux autotest, or
POCO). A check that was **skipped is not a pass** — record it as skipped
or blocked, with the reason, and never present Editor-only results as
POCO-proven.

| Area | Minimum evidence before calling it done |
|---|---|
| Gameplay | Spec reference, reproducible playthrough/test, input and edge cases (buffering, cancel windows, death loop) |
| Combat | Telegraph/readability review at phone size, hit/interruption behaviour, cooldown/resource independence verified |
| Narrative | Canon label and source for each beat, quest-state and re-entry/skip/save-load review, any dialogue (none for now in V2) labelled by status; no early creator/trapped-consciousness confirmation, no Exodus history dump, blame myths never presented as truth, gods/church never written as unified blocs |
| Art | In-camera capture (not just the asset file), import settings, per-character and cross-cast consistency, white/light/dark/battlefield presentation, source/licence recorded |
| Animation/VFX | Timing and readability in motion, sorting/occlusion, reduced shake/flash/VFX settings reviewed |
| Enemy/boss | State/phase coverage, telegraphs and recovery windows, arena bounds, exploit/soft-lock checks, scaling behaviour |
| Level | Navigation/collision/sorting checks plus a full traversal/encounter playthrough; a validator reports only what it actually checks — passing missing-reference checks does not make a scene "valid" |
| UI | Resolution/safe-area/punch-hole, touch and keyboard routes, accessibility checklist (Gameplay Spec), empty/error states |
| Save | The save acceptance tests below, all passing or explicitly waived |
| Architecture | Dependencies, lifecycle, and ownership reviewed (design detail lives in doc 05; acceptance here is that the review happened and findings are resolved or waived) |
| Build | Reproducible build from a clean state, version/build identity recorded, smoke test on target |
| Release | The release checklist below, including Neonyne's explicit publish/APK go for that build |

### Test separation — use the lightest test that proves the claim

- **Static/editor checks:** clean compile, missing scripts/references,
  duplicate or invalid stable IDs, invalid content data, scene/prefab
  validation, import warnings/broken assets. Proves structure only.
- **EditMode tests:** pure rules — skill/cooldown/resource maths,
  progression prerequisites, quest-state transitions, save
  serialization/migration logic, content validators. Proves logic, not
  feel or presentation.
- **PlayMode tests:** movement/collision, combat and damage, skill
  activation, enemy state transitions, dialogue/quest progression, scene
  transitions and persistence, UI/input switching, same input script at
  30/60/120 render FPS giving the same combat outcomes.
- **Manual/visual review:** readability at phone size, pixel stability,
  sorting/occlusion, VFX clarity, animation timing, accessibility,
  moment-to-moment comprehension. A green suite never substitutes for
  looking at and playing the game.
- **Target-device (POCO X6 Pro 5G):** installable APK, touch controls,
  safe area, sustained 120 FPS render / 60 Hz simulation with median/p95/
  worst frame, thermal soak, battery/temperature, load times. Gate
  verdicts that depend on feel, thermals, or touch come from Neonyne's
  POCO playtest, not from Editor or autotest results.

Record with every result: build/version, commit or source state, test
environment, pass/fail/**skipped** counts, failure reproduction steps, and
screenshots/video where the claim is visual. Skipped or blocked tests are
listed with reasons and counted as not proven.

### Save acceptance tests (criteria; implementation design is doc 05)

All of the following must behave safely — no crash, no silent wipe of
progress, no soft-lock — before a build with saving is called done:

- **Fresh:** first launch with no save creates a clean profile and starts
  the opening correctly.
- **Overwrite:** starting over / overwriting an existing save asks first
  and replaces exactly what it says it replaces.
- **Interrupted:** killing the app mid-save (and mid-load) leaves either
  the old or the new save intact and loadable, never a half-written one.
- **Missing:** a deleted/missing save file (or missing slot) is treated
  as "no save", not an error state.
- **Old schema:** a save from an older version migrates forward, or is
  refused with a clear player-facing message — never silently corrupted
  or partially applied.
- **Unknown IDs:** quest/item/skill/enemy IDs the current build does not
  know are preserved or safely set aside, not a crash and not a reason to
  discard the whole save.
- **Corrupt:** a damaged/truncated save is detected, the player is told,
  and any backup/recovery path offered actually restores a playable
  state; story/crystal/bestiary progress rules (kept through death) still
  hold after recovery.

### Performance and audio acceptance

(Adapted in original wording from `gamedev-skills-review/repo` commit `2edd54a` (Apache-2.0): `performance-optimization`, `audio-design`.)
Design budgets live in doc 05; this is the evidence bar. These are
criteria — no performance/audio result is claimed here until measured
on the POCO.

**Performance — measure, fix one bottleneck, re-measure:** (POCO
performance evidence is a 1A-Production requirement; 1A-Greybox may
record headless/sim-cost regression numbers only and must not claim
sustained FPS, thermals or touch feel.)

- Repeatable worst-case route saved (fixed seed/input script:
  sanctuary → exploration → multi-enemy combat → combo/ultimate →
  boss), profiled in a release-like build on the POCO X6 Pro 5G, not
  the Editor. Report frame time in ms (median/p95/worst), not FPS
  alone — a fixed FPS reading hides both improvement and regression.
- CPU-vs-GPU triage recorded before fixing: main/render thread vs GPU
  time decides whether the fix is simulation/AI/allocations/draw
  submission or overdraw/shader/render-scale. Fixing the non-limiting
  side is not progress; a change smaller than run-to-run spread
  (≥3 runs, same route/device) is noise, kept or reverted on numbers.
- Budgets enforced, not aspirational: 120 FPS render (8.33 ms) with
  60 Hz sim, tick/draw-call/particle/allocation budgets from doc 05,
  ~0 B/frame steady-state GC in combat, 20–30% thermal headroom.
  First-use hitches (shader/VFX/enemy first appearance) checked on a
  cold run, not only after caches warm.
- Sustained, not cold: 15–20 minute thermal soak, first vs last
  minute compared, quality-ladder steps/render scale/temperature/
  battery logged. A sustained miss after the ladder is a gate
  failure, never a silent retarget to 90/60 or an "Ultra"-style
  quality tier that bypasses the ladder.
- Headless/autotest frame checks may gate regressions in script/sim
  cost only; they cannot establish GPU time, thermals, touch, or
  pacing — those claims need the POCO run, labelled as such.

**Audio — routed, measured, listened to:** (production-audio
acceptance for 1A-Production; 1A-Greybox may use labelled temp audio
or silence, and no telegraph may rely on it.)

- Inventory evidence: every AudioSource routes to a named mixer group
  (Master/Music/MusicDuck/SFX/Ambience/UI/Voice); none bypasses
  sliders. Slider→dB mapping and mute-at-zero verified per slider;
  ducking never overwrites the player's Music setting and does not
  pump after dialogue lines.
- Loudness measured over a captured representative session against
  the target Neonyne approves in doc 07 item 9 (proposal ≈−18 LUFS
  integrated, true peak ≤ −1 dBTP); no clipping at the busiest
  moment, quiet transitions still audible, loop seams click-free.
- Repeated SFX vary (take pool/no immediate repeat/pitch-volume
  jitter) with capped polyphony; rare variants have no sound sting;
  telegraph cues audible at default sliders with visual counterparts.
- Adaptive music (to the scope doc 07 approves): intensity layers
  don't oscillate at thresholds, segment switches land on bar/phrase
  boundaries, stingers don't break the loop. Listened to on POCO
  speaker and headphones; anything not heard/tested is reported as
  such. No FMOD/Wwise — Unity built-in mixer only.

### Release checklist (any build leaving the workspace)

- Scope is the approved scope for that build; known issues listed and
  honestly labelled, including any placeholder content and anything not
  POCO-proven; no known blocker shipped silently. A 1A-Greybox build
  leaving the workspace is labelled greybox/placeholder in its name,
  notes and screenshots, never as the demo or a production build; a
  1A-Production build ships no placeholder (inventory audited to zero).
- **Privacy/permissions:** Android permissions are the minimum the build
  needs, each justified; any data collection or external service is
  disclosed and approved before release, not after.
- **Localization/accessibility:** shipped strings checked (fallback
  behaviour included), accessibility defaults as decided in doc 07
  verified on device.
- **Attribution/licences:** credits complete; licences/provenance recorded
  for code, packages, fonts, art, and audio; Asset Store restricted files
  stay out of the public repo; no secrets in repo or artifact.
- **Artifact identity:** version, build target, and **checksum** recorded
  so the exact file Neonyne approved is the exact file released.
- **Rollback:** a documented rollback/fix-forward path exists before
  publishing (previous good build identified, save compatibility with it
  stated).
- **Owner sign-off and publish go:** Neonyne's explicit go for *that*
  build is required to publish or send an APK — sign-off on scope or a
  previous build's go does not carry over.
- **Waivers:** Neonyne may waive a non-critical checklist item only
  explicitly, with the reason and the risk accepted recorded next to the
  build. A waiver never covers the publish/APK go itself, canon
  guardrails, or describing untested/skipped work as tested.

## Chapter-by-chapter roadmap (12-chapter working outline, fix-all 2026-12-26)

One playable increment per chapter, story order, tracing gdd §23–§24 /
doc 02 outline; invents no canon. **Chapter count is not a hard limit
(Neonyne, 2026-12-26)** — 12 chapters / 3 arcs (I 1–4, II 5–8, III 9–12)
is the current working outline. **Delivery is C1–C12 chapter gates**
(one gate per chapter, in story order; C1 = Gate 1A, delivered as
1A-Greybox → 1A-Production and complete only when 1A-Production passes).
Foundation work (streaming, progression, packaging proof) is ticketed
inside/before the chapter gate that needs it, not as separate arc
phases. The old Phase 2–9 arc-gate sequencing is history (see "Later
phases" below). Building authorisation: see STATE digest. **Route (gdd §24.8):** North Ch.7 →
Inland Sea Ch.8 → West grave + church lands Ch.9 (church lands on the old
exodus road between North and East) → East return Ch.10 only when
Kaizhar's dragon terms reopen the high pass, closed to a god-killer after
Morvain (visible, explained, reopened by story — never an invisible wall)
→ Center Ch.11–12. Every chapter is built greybox-first, but its
gate verdict inherits the **1A-Production** acceptance bar/evidence
matrix above (production art/audio, POCO verdict) — a chapter greybox
alone never passes its gate. Acceptance below is the
chapter-specific addition. Bosses settled gdd §25 (no TBD slots).

### Arc I — Awakening (Chapters 1–4)

#### C1 — Chapter 1 — Ashes of the West (West)

- **Player goal:** wake, meet Nia/Maren, first sanctuary, Dawnbrand.
- **Boss:** corrupted battlefield remnant. **Ability:** Dual Blades form + Dawnbrand Arc (gdd §27; Gate 1A scope unchanged, placeholder form art only).
- **Story beat:** Nia names her; Alba first meal; recipe want begins.
- **Acceptance:** 1A-Greybox playable proof first (seamless slice; camera follow/clipping/sorting proven; placeholder allowed, labelled), then 1A-Production (production art/audio, POCO verdict); Nia/Alba/Maren voice cards pass blind test before dialogue authoring; C1 passes only at 1A-Production.

#### C2 — Chapter 2 — The Marble Ruin (West)

- **Player goal:** explore Aldenmere/villages, protect Nia.
- **Boss:** Gate-Widow of Aldenmere (corrupted gate-warden statue; Cinder shields Nia from falling masonry). **Ability:** Sword form unlock + Cinder Halo (succeeds); form-switch/HUD wiring ticket CF-2 lands before/with C2.
- **Story beat:** ordinary life; Nia's Briarford place.
- **Acceptance:** Cinder shield readable, brief/local limit taught in play; inherited 1A-Production bar applies.

#### C3 — Chapter 3 — What the Dead Leave (West)

- **Player goal:** scouts, cleanse sanctuary, survive dragon-like monster.
- **Boss:** Ashwing, corrupted grave-wyvern (Nia dies shielding Elyra; survives, optional Ch.9-return boss). **Ability:** Corruption Severance (limit shown).
- **Story beat:** Vey accusation doubted; Maren silent; entity notices.
- **Acceptance:** Severance limit playable before death; accusation staging never confirms creator; inherited 1A-Production bar applies.

#### C4 — Chapter 4 — Kingdom of Dust (South)

- **Player goal:** cross badlands, beastfolk clans.
- **Boss:** Thornmother (sever corruption tethers; she lives scarred). **Ability:** Scythe form unlock + Umbral Lance (ticket CF-4).
- **Story beat:** Pip refusal; Maren leaves; soup attempt.
- **Acceptance:** South side quests 2 only; Pip not Nia replacement in voice/art; inherited 1A-Production bar applies.

### Arc II — Revelation (Chapters 5–8)

#### C5 — Chapter 5 — The Ember Remnant (South)

- **Player goal:** Ashkar remnant, stabilise corruption.
- **Boss:** Ashkar remnant. **Ability:** Aegis Bloom.
- **Story beat:** made to kill a god; Seraphine clue.
- **Acceptance:** remnant never Ashkar himself; clue noticeable, deniable; inherited 1A-Production bar applies.

#### C6 — Chapter 6 — Fortresses of Stone (East)

- **Player goal:** fortresses, lifts, dragon sighting.
- **Boss:** Drowned Counterweight (corrupted lift-engine; hold platform, then rift-wind gallery). **Ability:** Stoneheart Guard + Stormstep.
- **Story beat:** Selene dead-drop; Maren unsent letter.
- **Acceptance:** two unlocks spaced by play, not stacked cutscene; inherited 1A-Production bar applies.

#### C7 — Chapter 7 — The Frozen Archive (North)

- **Player goal:** archive, thaw routes.
- **Boss:** corrupted Morvain (killed, mercy). **Ability:** Frostveil.
- **Story beat:** world reaction to first god death; missing page.
- **Acceptance:** thaw/world-state change visible; church/elf/god reactions in barks/quests; inherited 1A-Production bar applies.

#### C8 — Chapter 8 — The Inland Sea / Eclipse Memory (North shore)

- **Player goal:** Tide shrine, memory dive.
- **Boss:** none by design — Echo of Aurelith memory trial. **Ability:** Tidebound Recall + Eclipse Requiem climax (all three form ultimates unlock, ticket CF-5).
- **Story beat:** Aurelith fragment; Nia-voice mimicry refused.
- **Acceptance:** Eclipse alone as climax; mimicry wrong in voice-card terms; inherited 1A-Production bar applies.

### Arc III — Truth (Chapters 9–12)

#### C9 — Chapter 9 — The Hollow Choir (West grave → church lands)

- **Player goal:** grave choice, church stronghold.
- **Boss:** Father Corvin (defeated, lives confined to waystation service; Vey refuses hunt order, becomes road-warden). **Ability:** —.
- **Story beat:** name chosen again; Maren confession; Selene power; Seraphine recognised.
- **Acceptance:** grave quiet beat separate from boss; Maren cause traceable to Ch.6–7 clues; inherited 1A-Production bar applies.

#### C10 — Chapter 10 — The Dragon's Terms (East return)

- **Player goal:** reopen pass, defend Emberstep/Karadun.
- **Boss:** Ashkar (normal god, killed defending people). **Ability:** —.
- **Story beat:** Nia-shape refused; forges colder, fear.
- **Acceptance:** Ashkar open challenge, no chosen massacre; cold-forge world state; inherited 1A-Production bar applies.

#### C11 — Chapter 11 — Capital of Ruin (Center)

- **Player goal:** storm-rift gate, ruined capital.
- **Boss:** corrupted Thalor (killed). **Ability:** —.
- **Story beat:** Vexara refused; free choice earned.
- **Acceptance:** free-choice verbs serve-then-open (cook/serve soup, eat, open Threnos gate herself), not cutscene/menu; inherited 1A-Production bar applies.

#### C12 — Chapter 12 — Corpse of God / Eclipsia (Center → epilogue)

- **Player goal:** refuse mimic, free Aevon, absorb, go home.
- **Boss:** Aevon's corpse (entity-controlled). **Ability:** — (powers lost).
- **Story beat:** creator revealed by Aevon; quiet meal/garden.
- **Acceptance:** finale verbs playable in order; absorption cost visible; no travelling-alone epilogue; inherited 1A-Production bar applies.

### Crystal forms tickets (gdd §27, Neonyne 2026-12-26)

Design: `~/workspace/ruinlight-design/crystal-forms/DESIGN.md`.
**Placeholder art only for forms** (Neonyne) until production form art
passes the identity-sheet/turnaround gate; placeholder form art is
labelled placeholder and never enters Final Assets.

- **CF-1 Gate 1A-Greybox — unchanged scope:** Dual Blades + Dawnbrand
  Arc only (Ch.1). No Form button (hidden with one form), no Sword/
  Scythe, no ultimates in 1A-Greybox or 1A-Production.
- **CF-2 Form-switch / HUD wiring — DONE 2026-12-26** (landed ahead of
  C2; headless/editor proof, placeholder form art only, no POCO/Play
  feel proof; Gate 1A verdict unchanged):
  Form button cycles unlocked forms; 0.35 s morph (21 ticks) cancelling
  basic recovery only, no i-frames, 1.0 s switch cooldown; skill/ult
  buttons show current form's kit; per-skill cooldowns persist/tick
  across forms; shared ult gauge; ultimate locks form (HUD shows why);
  save/load of unlocked forms + current form; tests for cooldown
  persistence, morph cancel rules, ult lock. Placeholder form art only.
- **CF-3 Sword form (C2):** Ember basic chain 90/100/140, Cinder Halo
  (S1, existing beat/numbers), Emberfall Cleave + Forgeheart Aegis
  unlock milestones in Arc I; first real form-switch teaching beat.
- **CF-4 Scythe form (C4):** Void basic chain 110/120/170 wide arcs,
  Umbral Lance (S1, existing beat/numbers), Reaper's Toll + Grave Orbit
  milestones; mark/harvest loop acceptance vs Sword/Dual Blades parity.
- **CF-5 Ultimate variants (C8):** Eclipse Requiem Twin Seraphim /
  Cinder Sovereign / Pale Harvest (400% burst, 12 s +35% / 2× cooldown
  speed, form locked, shard wings); form DPS parity ±10%/60 s check;
  no boss requires a specific form.

## Later phases (HISTORY — superseded sequencing, requirements retained)

> Demoted 2026-12-26 (next-gate docs cleanup): Phase 2–9 arc gates are
> **not** the roadmap anymore — C1–C12 chapter gates above are. This
> section is kept only so its content/acceptance requirements (open
> world, progression, art/audio completion, release plumbing,
> post-launch) are not lost; fold each requirement into the chapter
> gate that needs it. Do not cite phase numbers as current sequencing,
> and do not run this as a parallel plan.

- **Phase 2 — Open-world foundation:** five-region Exodus-ring
  data/geography (West proven first): ring capitals/settlements as settled
  data (Kharum Gathering a seasonal capital-equivalent, never a permanent
  capital; Threnos unclaimed), four spoke roads + ring road with authored
  broken/corrupted/tolled/guarded stretches, shortcuts/dangerous routes,
  story region unlocks, fragment map, species/settlement data as
  concentrations with rooted minorities and no exclusive territories,
  church sanctuary network/corrupted cleansing/fast travel, individual
  god-stance data with no Protector/Purist bloc state, blame-myth lore
  flagged believed-but-false, procedural handcrafted-room dungeons,
  optional bosses, enemy ecology/analysis/bestiary/rare variants,
  world-state save/migration. Addressables: superseded by Framework V2 framework (persistent base + Addressables cells; loader proof subset done 2026-12-26, remainder unproven — see STATE digest).
  **Gate 2:** unaided POCO route discover → cleanse sanctuary → fast travel →
  dungeon → death loses dungeon progress → sanctuary; locked region truly
  unreachable; map/bestiary locations correct; rares ~5% unmarked and absent
  from shallow dungeon levels; optional-boss warning/scaling; streaming
  FPS/thermal soak; no soft-locks or respawn violations; data validation
  rejects exclusive territories, bloc state, Kharum-as-permanent-capital,
  and myth-as-trait encodings. Phase 2
  acceptance additions (adapted in original wording from
  `gamedev-skills-review/repo` commit `2edd54a`, Apache-2.0:
  `game-ai`, `save-systems`, `performance-optimization`): enemy AI
  layer split proven in the open world — perception blackboard,
  last-known/search (no through-wall omniscience), stuck test passing
  in every region/dungeon profile (progress-or-repath, never stuck
  forever), transition-flicker log clean, pathing respects the same
  footprints as the player with no corner-cutting; world-state save
  corpus loads through the migration chain (one real save per shipped
  version, unknown IDs preserved, autosave never clobbering manual
  saves); streaming route profiled CPU-vs-GPU with the performance
  acceptance above at region scale, not only in the first area.
- **Phase 3 — Progression:** levels/XP sources, Offensive/Defensive/Mobility
  trees with combo links and sanctuary-only resets, crystal upgrades/
  materials, memories/major abilities, ultimate separate upgrades, visible
  crystal/body damage and repair loop, tutorials/challenges for combos,
  analysis, rares, dodge/counter, sanctuaries. **Gate 3:** full sanctuary →
  explore/dungeon → rewards → progression → sanctuary loop on POCO; adding a
  skill/element/combo/ability is data-only; fixed elements/reset restriction
  cannot be bypassed.
- **Phase 4 — Arc I Awakening (Ch.1–4):** fixed story content from
  gdd §23–§24 / §22.6 outline beats, West expansion around ruined
  Aldenmere and its settlements (Briarford/Millow/Veywatch Post), South
  Ch.4 (Pip refusal, Maren leaves), girl/healer canon beats, corrupted
  sanctuary, enemy/boss families, fixed skill/memory grants, optional
  dungeons/bosses without main-story gating. The Exodus is revealed
  progressively (ring-peoples battlefield, church waystations), never as
  an early dump and never confirming Elyra's creator; Ch.3 Vey is an
  accusation Elyra can doubt, not confirmation (§23.1). **Gate 4:**
  Ch.1–4 end-to-end POCO playthrough, pacing/balance verdict, no
  branching/invented lore/soft-locks.
- **Phase 5 — Arc II Revelation (Ch.5–8):** divine history investigation
  around the ring (South Ch.5 Ember Remnant/Aegis, East Ch.6 fortresses/
  Stoneheart/Stormstep/Selene dead-drop, North Ch.7 Frozen Archive/
  corrupted Morvain killed, Inland Sea Ch.8 Tidebound + Eclipse climax
  alone), Exodus songs, guild memory, archive records, further
  story-unlocked regions, remnants/relics/memories, deeper optional
  content, mid-game balance. Selene/Corvin knowledge stays bounded
  (§23.2); no church-leader boss or successor-ally payoff in this phase
  (that is Ch.9, Phase 6). Gods are met as
  scattered individuals with their own stances (Q29/Q31/Q32) and the
  church's protect/hunt/use split mirrors their fragmentation;
  Protector/Purist philosophies are never simplified to good vs evil or
  written as unified blocs, and regions visibly change after cleansing
  and god deaths (e.g. colder forges after Ashkar, Q33/Q34).
  **Gate 5:** Ch.1–8 continuity save end-to-end, revelation/pacing verdict,
  FPS/thermal soak at mid-game density.
- **Phase 6 — Arc III Truth (Ch.9–12) and ending:** West grave + church
  lands Ch.9 (name chosen again, Maren confession, Corvin boss, Selene
  power, Seraphine recognised by Elyra alone), East return Ch.10 via the
  dragon-terms-reopened high pass (route: gdd §24.8; Ashkar open
  challenge, killed defending people, no chosen massacre), Center/
  divine capital Ch.11–12 (corrupted Thalor Ch.11, free choice),
  final memories/elements, hardest optional content, entity-controlled
  Supreme God corpse final boss, choice to kill to protect the world (never
  obedience; Aevon-as-creator revealed only in the finale, by Aevon), corruption absorbed/destroyed, entity
  pushed back, powers/crystals lost, quiet epilogue keeping Elyra's name, no
  post-credits. The return to Threnos is a memorial and garden — mixed
  families in the ruins, roads/bridges repaired, ring capitals remaining,
  no single race claiming the Center and no empire restored. **Gate 6:** Ch.9–12 + ending from carried save,
  full-story completion (working outline Ch.9–12; chapter count is not a hard limit — Neonyne, 2026-12-26), canon checklist sign-off.
- **Phase 7 — Art/audio/UI completion:** remaining regions/characters/enemies/
  bosses/VFX/audio/UI/accessibility, concept-first per batch, per-character
  and cross-cast consistency, white/light/dark/battlefield QA, Final Assets
  Space upkeep (Space frozen/history until new V2 finals exist — see STATE digest). Exodus/gods art follows doc 04: shared Threnos root with
  regional divergence, mixed populations in every region, no
  Protector/Purist team colours or bloc iconography, Kharum with no
  permanent-capital architecture. **Gate 7:** phone-size
  readability/silhouette/telegraph and performance evidence across
  representative content. Phase 7
  acceptance additions (adapted in original wording from
  `gamedev-skills-review/repo` commit `2edd54a`, Apache-2.0:
  `create-game-assets`, `audio-design`, `input-systems`): every
  production asset has a complete manifest record (identity/technical/
  visual locks/source-licence-provenance/verification fields, doc 04)
  with measured QA (size/alpha/colour checks + contact sheet beside
  native-size capture) — no manifest, no production status; audio
  passes the audio acceptance above across representative regions/
  bosses, not only the first area; accessibility verified on POCO
  including ≥4.5:1 text contrast (doc 03), binding audit clean
  (doc 05), and the defaults Neonyne decided in doc 07 item 9.
- **Phase 8 — Release plumbing:** versioning, save migration, small pack/
  delta updater with exact sizes and consent, licence/secret audit, rollback/
  fix-forward, store/release preparation. **Gate 8:** updater proven end to
  end on POCO without routine whole-APK download; publish only on explicit go.
- **Phase 9 — Post-launch:** fixes/approved additions only after Gate 8;
  powers never return, no post-credits retcon, entity return remains
  unresolved unless Neonyne decides, side camera only on explicit go.

Each chapter gate (C1–C12) inherits the 1A-Production acceptance bar
(each chapter greybox-first internally, placeholder labelled, but the
gate verdict is production + POCO): fresh-save playthrough of its slice,
immutable elements, independent resources, clean compile and autotest,
phone-size production screenshots, installable APK, production art/audio
with no placeholder shipped, POCO FPS/thermal/touch/readability evidence
and Neonyne's verdict, and documented known issues.

## Scope discipline

The full game spans five regions. **Chapter count is not a hard limit (Neonyne, 2026-12-26): Muse is free to change the chapter count/structure as the story needs; the 12-chapter/3-arc plan (Arcs I 1–4 / II 5–8 / III 9–12, delegated fix-all 2026-12-26) is the working outline, not locked canon.** The current demo gate
is only the small Western slice, judged as 1A-Greybox (playable proof,
placeholder allowed) then 1A-Production (production art/audio, POCO
verdict); do not scale content on a greybox pass alone. Do not expand demo scope to all regions or
chapters, do not confuse full-game GDD scope with current-gate scope, and do
not build side-camera content. Free assets/packages only, with licence and
provenance recorded; Asset Store restricted files stay out of the repo;
approved packages/DOTween are presentation/implementation help only and own
no gameplay rules.

## Rework applied (Neonyne approved 2026-12-26)

Proposal `~/workspace/ruinlight-design/rework-proposal/PROPOSAL.md` is now
applied direction. Keep game/canon/story/Elyra locked; re-sequence build:
R0 resume audit -> R1 Gate 1A-Greybox -> 1A-Production -> R2 thin streaming slice -> C1-C12 chapter
gates (not arc gates), region packs just-in-time, dialogue one arc ahead
(undrafted until Neonyne says), APK proof every gate, greybox/camera/
collision/sorting contracts before art, validators before APK. Framework:
3 layers (pure-C# rules/presentation/validated data), persistent base +
Addressables cells cut from authored greybox, dedicated camera rig,
foot-box collision + foot-Y sorting. Apps one-per-job (detail/versions/
licences/paths: `~/workspace/tools/APPS.md`): LibreSprite sprites,
Sculta-first props (Blender fallback), Tiled maps (LDtk cut), Inkscape
icons, LMMS music, Audacity clean, ffmpeg capture, PIL validator/packer,
oxipng lossless PNG shrink, Git LFS large binaries. Added 2026-12-26 and
wired into the workflow (Neonyne): inklecate Ink compile gate before Unity
import (compiler readiness only — no dialogue drafting until Neonyne says),
gitleaks secret audit before every GitHub push, scrcpy POCO mirror/record
for playtest evidence (separate from FPS/thermal verdict runs), spright
QA/web/external atlas sheets only (Unity SpriteAtlas stays in-engine),
astcenc ASTC encode/QA for non-pixel textures only unless a ticket proves
otherwise on device, jsfxr deterministic SFX synth (record seed+params,
clean in Audacity/ffmpeg), uv/uvx agent Python scripts on demand.
Cut/park: scatter-as-design, invisible walls, URP/DOTS/DI/NavMesh/FMOD
(ticket+go), multiplayer/live-ops, Play/press spend until channel chosen,
optional content cap 1/arc until C8. Building authorisation is as in
the STATE digest (Framework V2 building authorised under coordinator
tickets; the pre-V2 "building stopped" is superseded history);
publish/APK explicit go each time. Outline decision: selective 1px dark-plum outline
wins (2px chunk grid rejected for outline; chunky clusters still allowed).
No-parry: Stoneheart/Frostveil are modifiers, not parry/perfect-dodge verbs.
