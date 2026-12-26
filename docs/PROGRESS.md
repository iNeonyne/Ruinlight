# Eclipsia — Progress
- 2026-12-26 story polish pass (gdd §28, no dialogue): forms in story, Elyra agency/false belief/wrong hypothesis, Nia want, entity learning chain, Vexara-before-Thalor, finale home closed, stale canon literal fixes; outlines + docs 01/02 + guardrails synced, GitHub pushed, Docs Space refresh parent action.
- 2026-12-26 bigger West map greybox started (Neonyne): 128x128u region around Gate 1A opening, 13 zones/17 POIs/294 placeholder props (banner road, Briarford, Millow, Veywatch, Aldenmere approach, graves/corruption secrets, Banner Road Shrine sanctuary), 16 streaming cells integrated (CellPartition+WestCellLoader, global collision, residency activation; Addressables later), no-climb enforced. Proof compile 6/6, self-tests 15/15, validators 65/65 + validate_west_map ALL PASS. Placeholder only, Gate 1A unchanged, final map size open.
- 2026-12-26 crystal forms canon/docs update (Neonyne decision: Dual Blades/Sword/Scythe, each 3 skills + form-enhancing ultimate, placeholder art only): gdd-canon §27 CRYSTAL FORMS added (supersedes old 3-skill/no-manual-switching loadout; Dawnbrand/Cinder/Umbral become Skill 1 of their form, beats/numbers kept) + §4.3 supersession pointer; handoff docs 03 (crystal weapon/skills/input), 00 (weapon system + loadout table), 04 (form visuals, placeholder-only), 07 (settled line) updated; roadmap doc 06 crystal-forms tickets CF-1..CF-5 (Gate 1A-Greybox unchanged: Dual Blades+Dawnbrand only; CF-2 form-switch/HUD wiring; Sword C2; Scythe C4; ult variants C8) and mirrored identical to ruinlight-design/roadmap.md; eclipsia_game_dev SKILL.md guardrail replaced. Docs only in this ticket — no code/art/GitHub/Docs Space (parent syncs).
- 2026-12-26 new apps in workflow (Neonyne: "Include the new apps in the workflow"): inklecate (Ink compile gate, no dialogue drafting), gitleaks (secret audit before every GitHub push), scrcpy (POCO playtest recording, separate from FPS/thermal verdict runs), spright (QA/web atlases only, Unity SpriteAtlas in-engine), astcenc (non-pixel ASTC only), jsfxr (deterministic SFX, seed recorded), uv/uvx (agent Python on demand) now wired into handoff docs 00-07 apps line, roadmap doc 06 + mirror, eclipsia_game_dev + game_making_workflow + unity_android_game_builds skills; versions/paths/licences stay in tools/APPS.md. Also fixed stale "Building remains stopped" rework footer in docs 00-05/07 to Framework V2 authorised wording. Docs Space + GitHub synced.
- 2026-12-26 fix audit item 2 — scope budget added (designer/docs; no gameplay code, no roadmap files edited): **production caps now in `eclipsia_game_dev` SKILL.md §Scope budget + ticket-checklist ledger item — 12 chapters (3 arcs×4; Neonyne may still change count by decision, never by silent accretion), 5 regions/no 6th, 4 named settlements per region, 15 sanctuaries (3/region, ≤2 new/chapter, Ch.1/finale 1), 24 enemy base families (≤2 new/chapter, finale 0; ≤1 rare + 1 corrupted variant each), ≤11 main bosses (Ch.8 Echo trial boss-free) + 5 optional (1/region incl. Ashwing), 10 side quests (2/region, ≤1 new unlock/chapter, finale 0), ≤2 newly speaking characters/chapter, ≤80 new production asset manifest entries/chapter (100 region-debut/finale, 40 pure revisit; sub-caps 12 env prop/tile families, 4 VFX sets, 1 music track, 12 SFX; frames/directions don't multiply, placeholders scheduled for production count). Cut rules if over, in order: freeze+count in units (>90% forecast warns, >100% stops new starts in that category) → cut optional first (quest→environmental beat, optional boss→variant/rematch, sanctuary/settlement merged) → reuse/reskin → merge/demote (one-scene local precedent §24.10) → defer to post-launch only with no story/save/progression dependency → budget raise last, explicit Neonyne/coordinator decision naming equal cut or accepted cost, future-chapter borrowing names repayment chapter, no cap evasion by splitting, no cross-category offset without explicit swap. Never cut canon beats, telegraphs, sanctuary save/death loop, accessibility, art consistency or 120 FPS/60 Hz to meet budget; cut breadth before depth/quality. Roadmap/doc 06 intentionally untouched in this ticket — coordinator to sync if wanted; Docs Space refresh is a parent action.**

- 2026-12-26 ticket D docs/GitHub prep (game_making_workflow, gardener/designer; no gameplay code edited): **folder READMEs stale-fixed — project README (NEXT-GATE-NOTES items 14–18: HUD/Placeholder cast+enemy+environment/Tools-suite layout, touch-primary controls untested on device, `run_validators.py`+`run_self_tests.sh` verify, full package pins, gate identity = greybox/feel-proof serving Phase 1A, integrator-wiring status), root README + AGENTS.md (12-chapter working outline not lock, §26 porcelain-mourner white crystals superseding red/coral, build not paused), docs README (docs/source handoff-only, Final Assets frozen, wiring state), story arc1–3 READMEs banner-labelled superseded §22/15-chapter packs (Nia Ch.2, Aevon-not-creator etc. contradict §23–§25 — history only, do not author from). Mechanics difficulty decision note: presets Story/Standard/Relentless reconciled to OPEN pending Neonyne in gdd §5.7 (was 'adopted as working direction'), doc 03 item 4, doc 07 + DECISIONS_NEEDED (options: approve / principles-only+defer numbers / single difficulty+assists; tune Standard baseline, no preset UI until decided). Roadmap doc 06 STATE + roadmap.md mirror synced identical. [ran: python3 Tools/run_validators.py → PASS 65/65]; game code + skills already identical between ~/workspace/Eclipsia / custom-skills and eclipsia-upload staging, so GitHub push is docs-only WIP-safe snapshot (secret-audited), no publish/APK. Docs Space `eclipsia-docs` refresh needed (seed 17: doc 06 STATE, doc 03 difficulty, doc 07 note, mechanics proposal, PROGRESS/CHANGELOG, READMEs) — parent action, depth-2 cannot edit Space.**
- 2026-12-26 integrator wiring (next gate): **combat loop, enemy loop, boss and HUD wired; dash 3.6u/0.32s, input buffer 200ms; self-tests 9/9 suites, validators 65/65; Unity licence dead — no Play proof. Placeholder environment set: 20 sprites, labelled placeholder (not production art). Roadmap doc 06 STATE + `roadmap.md` mirror synced identical; Docs Space `eclipsia-docs` refreshed verbatim (seed 16, incl. mechanics proposal). Gate 1A not passed, no POCO/APK/publish.**
- 2026-12-26 next-gate docs stale cleanup (ticket C, gardener/designer; audit `~/workspace/Eclipsia/Docs/NEXT-GATE-NOTES.md` items 1–13 in scope, README items 14–18 are another ticket): **roadmap doc 06 STATE digest refreshed to Framework V2 truth — fresh project `~/workspace/Eclipsia` built (greybox, combat, attack/save/sanctuary/streaming, HUD, enemies, Elyra Option A porcelain-mourner white-crystal placeholder), self-tests 954/954 headless [integrator proof], Gate 1A NOT passed, no POCO/APK/publish, old assets deleted/archived, story 12-chapter working outline no dialogue; building authorisation scope stated (V2 building authorised under coordinator tickets, publish/APK/spend/delete still explicit go; pre-V2 "building stopped" superseded history); gate identity clarified (greybox/placeholder ≠ Gate 1A, placeholder must not ship in gate build, placeholder-dialogue exception superseded); R0 packaging proof recorded not-done/no-waiver open risk; one roadmap C1–C12 chapter gates, Phase 2–9 arc phases demoted to history (requirements retained); canon revision line added (§26 Elyra redesign latest, difficulty presets still open); Final Assets Space frozen/history until new V2 finals; stale unlabelled "Current reality" paragraph deleted. `roadmap.md` mirror synced identical, SHA-256 `5a440098efe1458e590f593464ca035e7ef8d8ac9dce5ef53390f8062959d0d4` both files [ran: sha256sum + cmp → identical]. Mechanics proposal: §11 items marked individually (applied repair-energy/neutral shards/cap 50/free respec/time-only death/ult Ch.8; difficulty presets STILL OPEN; scope counts deferred/trimmable), §4/§5/§6/§7 titles updated, walk corrected 2.6→3.2 u/s to match live `ElyraMetrics`/`ElyraController`, dash discrepancy flagged unresolved (live 2.6u/0.16s vs `DashRules` 3.6u/0.32s, buffer 120 vs 200 ms — integrator to align before feel verdict), 12 chapters labelled working outline not lock, campaign route labelled simplified summary vs settled doc 06 route, enemy-module limits + §10 fixtures-as-criteria-not-results stated. No GitHub push and no Docs Space edit in this ticket (coordinator does both).**
- 2026-12-26 Framework V2 integrator proof (final sync): **compile 6/6 (55 sources, 0 errors / 0 warnings), self-tests 954/954, EditMode 16/16 headless, mutations 5/5, streaming seam stall 0. Attack/save/sanctuary/streaming in fresh Unity project `~/workspace/Eclipsia` (repo `game/`); headless proof only — Gate 1A not passed, no POCO proof, no production art, Addressables scene loader still pending. Roadmap doc06 STATE + `roadmap.md` mirror, mechanics plan, READMEs, PROGRESS/CHANGELOG synced; code+docs secret-scanned and uploaded to GitHub `iNeonyne/Eclipsia`. Docs Space `eclipsia-docs` refresh is a parent action (cannot update from depth-2 subagent). No publish, no APK.**

- 2026-12-26 Framework V2 mechanics implemented, compile pending integrator: **attack (`Core/Combat` + `Gameplay/Combat/ElyraAttackVerb`, 3-hit shard chain), save (`Core/Save`, atomic/versioned/backup), sanctuary (`Gameplay/Sanctuary`, discover/rest/fast-travel/death-return) and streaming (`Core/Streaming` residency authority + `Gameplay/Streaming` adapter, fake loader — no Addressables scene loader yet) landed in fresh Unity project `~/workspace/Eclipsia` with framework-free self-tests. [unproven: Unity compile + self-test verdict pending integrator — no compile/POCO claim yet.] Roadmap doc06 STATE refreshed, `roadmap.md` mirror synced identical; mechanics-plan status, READMEs, PROGRESS/CHANGELOG updated; docs + game code uploaded to GitHub `iNeonyne/Eclipsia`; Docs Space `eclipsia-docs` refresh requested. No publish, no APK.**

- 2026-12-26 Elyra redesign (Neonyne decision, Option A porcelain mourner): **Elyra redesigned from scratch — silver twin-tails, cracked porcelain face, black torn dress with dark red lining, white crystal core/shards (white crystals, not red; dark red is lining only). Supersedes old locked short bob / gold halo / purple lining / red-core design (`main-character-locked.png` history only). Recorded gdd-canon §26 (§2.2 marked superseded, story unchanged), handoff docs 00/04, eclipsia_game_dev SKILL anchors + canon-guardrails. Fresh concept approval + identity sheet/turnaround required before new Elyra art; old-design assets are replaced sets. No building.**

- 2026-12-26 Framework V2 started (ticket D, designer/docs): **Framework V2 start-from-0 kicked off per `framework-v2/PROPOSAL.md` (canon/story, Elyra identity, isometric pixel 48 PPU, Unity+C# Built-in RP, 120 FPS + 60 Hz sim kept; Phase 1A gate now reached via R0 audit/packaging proof → greybox proof → Gate 1A). Old Unity project archived to recoverable trash `20261226-053205` — no longer the production project, do not build in it. Assets were deleted earlier 2026-12-26 (recoverable trash); fresh art only via Framework V2 pipeline when ticketed. Docs/skills uploaded to GitHub (`iNeonyne/Eclipsia`). Roadmap doc06 STATE digest added at top and `roadmap.md` mirror synced identical; pre-Framework-V2 snapshot retained as history. Docs only — no building code, no APK published/sent.**

- 2026-12-26 story completion (delegated, gdd §25): **story done as authored outline, no dialogue drafts (Neonyne). Bosses Ch.2 Gate-Widow, Ch.4 Thornmother (lives scarred), Ch.6 Drowned Counterweight, Ch.8 no boss/Echo trial; Corvin lives confined, Vey lives road-warden; naming staging Ch.1; Ashwing grave-wyvern killer, optional Ch.9 return; Ch.11 verbs serve-then-open; staging slots closed; blind voice test 26/34 (76.5%, gods 16/16, watch Pip/Sol/Jun, retest with functions before dialogue). Remaining: deliberate mysteries (entity origin/return, Seraphine form/motive) + production detail. Roadmap doc06+mirror synced. No building.**

- 2026-12-26 doc sync pointer: **latest delegated canon/working outline is `gdd-canon.md` §23 (lore fix-all) + §24 (story fix-all 12) — 12-chapter outline Arcs I 1–4 / II 5–8 / III 9–12, finale Ch.12; they supersede conflicting earlier entries below (history not rewritten).** Roadmap doc06 Phase 4/5/6 = Ch.1–4/5–8/9–12, mirror synced; skill/guardrails/DECISIONS synced. No building.

- 2026-12-26 Exodus + gods-scattered Chapter 1 flags: **draft v2 flagged only (stays draft, placeholder dialogue stays in demo, no dialogue rewrite/integration): Exodus/gods-scattering hints and contradictory blame myths only, no early Aevon/entity/creator reveal; ruined capital = Aldenmere (West post-exodus), not Threnos/Center; concentrations never exclusive; gods under Aevon then separate ways, individual stances, pantheon church never monolithic; sanctuary waystation hint; Dawnbrand sanctuary/relic/remnant resonance; respawn lines cut. Q1–Q34 kept.** No building, docs Space not refreshed.
- 2026-12-26 delegated exodus small details (canon §7.2.1): **shared mixed Threnos/Center life; exodus in waves along four old shared roads; why humans/beastfolk/dwarves/dragons/elves mostly chose West/South/East/North, artificial beings scattered, mixed families left everywhere and in the Center; Aldenmere/Kharum/Karadun/Lirathen founding; war causes over land/water/tolls/relics/blame/gods; contradictory blame myths (none true, no early Elyra/Aevon reveal); church's practical pantheon exodus role; mixed-crew roads/bridges; ending return as memorial/garden + repaired road/bridge, not empire.** Exact routes/sites/dates open. No building.
- 2026-12-26 story decision (Neonyne): **the races originally lived together in the Center, in and around Threnos, the original mixed capital. After Aevon's sacrifice and death they fled outward and built the post-exodus regional capitals Aldenmere (West), Kharum (South), Karadun (East), and Lirathen (North), then fought wars over land, resources, blame, and the gods. Present species concentrations are a result of the exodus/resettlement, not primordial exclusive homelands; minorities remain in every region and mixed survivors remain in the Center. Ring map: Threnos/Center in the middle, four regions/post-exodus capitals around it; exact sites/routes/borders open.** No building.
- 2026-12-26 story improvements approved (Neonyne, small-detail canon): **Nia ordinary life/meals/jokes/naming/first food before death; Elyra re-chooses name after Nia dies; Maren guilt/corrupted-arm price; Ashkar kill costs Ember warmth/protection, people fear Elyra; Seraphine secret-help clues player sees first; entity mimics Nia voice/shape wrongly; regions change after god deaths/cleansing; ending quiet life echoes Sister Alba first meal.** No building, Docs Space not refreshed.
- 2026-12-26 delegated Q34 (Muse decision): **normal god Elyra kills is Ashkar (Ember) — hunts her as abomination, refuses to stop, she kills him in defence of people; world reacts with fear. Corrupted gods plural separate.** No building.
- 2026-12-26 story decision Q31 (Neonyne): **Seraphine protects Elyra secretly — not openly.** Exact form, motive, and reveal timing remain open; No building.
- 2026-12-26 story decision Q33 (Neonyne): **Elyra kills corrupted gods and one normal (uncorrupted) god in the story, plus Aevon's corpse in the finale. Which normal god settled in delegated Q34: Ashkar.** No building.
- 2026-12-26 delegated Q32 (Neonyne: "You decide the gods"): **God stances (Q31+delegated Q32, 2026-12-26): Seraphine secretly protects; Sylune neutral-life, helps if Elyra protects living; Lirien sympathetic grief/memory ally; Bramok tests worth/respects endurance; Ashkar hunts as abomination; Thalor opportunistic weapon vs entity; Morvain freeze/seal containment; Vexara use against entity then discard. Individual, not factions.** No building.

- 2026-12-26 story decision Q30 (delegated, Muse decision): **church split three ways over Elyra — protect (Selene), hunt (scouts/Captain Vey following orders), use her (Father Corvin's loyalists, secret divine-power/human-control agenda). Official doctrine remains pantheon worship of all gods; Corvin's agenda is secret/personal, not doctrine; church never monolithic.** No building.

- 2026-12-26 story decision Q29 (Neonyne): **gods split individually regarding Elyra, not as Protector/Purist blocs; Protector/Purist labels may remain as philosophies, but each god has their own stance toward her.** Individual stances specified in Q31/Q32. No building.

- 2026-12-26 story decision Story Q27 (Neonyne): **artificial beings were built by ancient humans, now free people/families; distinct from Elyra's Aevon creation, not her siblings/predecessors.** Culture/civilisation still open. No building.
- 2026-12-26 story decision Q25 (Neonyne, A+C): **entity hunts Elyra because she can kill gods/free Aevon AND she is a person, not prey — her personhood offends the predator.** Absorbing corruption not chosen as primary offence. No building.
- 2026-12-26 story decision Q23 (Neonyne): **Nia dies shielding Elyra from a strong corrupted dragon-like monster — not necessarily a true dragon; exact species/name/staging open — because Elyra has not regained all her power yet.** No building.
- 2026-12-26 story decision Q24 (Neonyne): **the outside entity first notices Elyra when Nia dies at the end of Chapter 3 and Elyra's crystals destabilise.** Why it hunts her since settled Q25 A+C (god-killing/freeing Aevon + person not prey). No building.

- 2026-12-26 story decision Q22 (Neonyne): **Maren's suspicion becomes confirmation when church scouts (Captain Vey, Ch.3 working outline) name Elyra as the Supreme God's weapon.** Before that he only suspects from forbidden texts, is not certain, and does not lie. No building.

- 2026-12-26 workflow merge (Neonyne approved selective merge of eclipsia-development-kit v1.3): **grafted review-freeze/UNVERIFIABLE lifecycle+change control, quality/accessibility/narrative checklists, level collision/sorting/scene-hygiene/validator guidance, and spec templates into handoff docs/AGENT and game_making_workflow + eclipsia_game_dev skills, adapted in own wording. Kit canon, hybrid-3D, Phase 0 restart, approval bottleneck and second docs tree NOT imported; kit archived as reference at ~/workspace/eclipsia-kit-review/. Building remains stopped.**

- 2026-12-26 delegated surprise cast (Neonyne: "You make all the character spice me"): **South Runa/Old Fen/Pip; East Branka/Kaizhar/Master Odo; North Letha/Soren/Mother Yara; Center Jun/Sol/Warden Asha; successor Selene, previous leader Father Corvin, entity unnamed. Total named ≈30.** No building/art.

- 2026-12-26 delegated decision (Neonyne: "You decide for me"): **cast expansion target 25–35 named characters; West cast added — Tomas Reed (scavenger merchant), Sister Alba (Seraphine priestess, Elyra's first meal), Captain Vey (church scout who later doubts).** No building/art.

- 2026-12-26 story decision (Neonyne): **no 15-chapter hard limit — Muse is free to change chapter count/structure as the story needs; 15 chapters/3 arcs is a working outline, not locked.** Stale handoff README/AGENT creator/Maren lines corrected to current canon. No game building.

- 2026-12-26 story decision (Neonyne): **after the ending, Elyra lives a quiet life helping people; her powers/crystals are gone and she keeps the name Elyra.** No building.

- 2026-12-26 story decision (Neonyne): **Maren's permanent cost = corrupted arm/hand AND he cannot use healing magic anymore; he starts learning healing via plants/herbal medicine.** He lives, present in epilogue; future post-corruption sprite variant flagged, no art/build now.

- 2026-12-26 story decision (Neonyne): **names Nia, Maren Holt, and Aevon (Supreme God) confirmed canon** — keep all three; no longer working-name proposals. No building.

- 2026-12-26 story decision (Neonyne): **outside entity wants to consume/overwrite the world and make it part of itself** — an intelligent predator, not merely ruling or feeding. Why Elyra offends it unresolved; notice timing since settled Q24 (first notices her when Nia dies end of Ch.3 and her crystals destabilise). No building.

- 2026-12-26 story decision (Neonyne): **Nia dies at the end of Chapter 3 shielding Elyra from a strong corrupted monster, because Elyra has not regained all her power yet.** Exact monster identity/staging open. No building.

- 2026-12-26 story decision (Neonyne): **Elyra can eat/drink/rest and learns to enjoy food/rest as part of becoming a person** — not merely optional functions or bodily needs.
- 2026-12-26 story decision (Neonyne): **church successor is a warm older-sister ally** — genuinely protective of Elyra as a person, not merely political/useful. Differentiate from Maren (intimate, fallible, guilty); successor is warm, steady, protective without using her. Her name remains unresolved.
- 2026-12-26 story decision (Neonyne): **Maren only suspects Elyra's identity from forbidden texts** — not certain, no lie; confirmation timing unresolved.
- 2026-12-26 correction (Neonyne): **Maren is a man (he/him)**. Existing Maren sprite/portrait assets may need a visual redo to read male — flagged only, not regenerated (building stopped).
- 2026-12-26 story decision (delegated by Neonyne — “You decide for me”): **species concentrations are real but never exclusive** — North elves, South beastfolk, East dwarves, West humans, Center mixed; minorities/dissenting communities everywhere; first encounter ≠ homeland; dragons' Eastern mountain concentration is the confirmed exception.

- 2026-12-26 story decision (Neonyne): **Maren lives with a permanent visible cost from partial corruption and is present in the epilogue**; exact cost since settled 2026-12-26 (corrupted arm/hand + lost healing magic, learning plant/herbal healing — see above), must never read as a cure/loophole.
- 2026-12-26 story decision (Neonyne): **Elyra learns the Supreme God created her only in the finale (Ch.14–15), told by the Supreme God themselves; earlier hints are allowed, but no confirmation before then (Neonyne, 2026-12-26)**.
- 2026-12-26 story decision (Neonyne): **the Supreme God created Elyra to protect the world from the outside entity** — a contingency weapon able to kill gods, free the trapped Supreme God, and absorb corruption. Reveal timing then unresolved, since settled finale-only Ch.14–15 (see above); concealment logic unresolved.
- 2026-12-26 story decision (Neonyne): **death→sanctuary respawn is gameplay only, no in-story explanation** — story/dialogue/characters must not reference respawning/death-return; sanctuary heal/repair/save/rest remain in-world; Chapter 1 draft return-from-death lines flagged non-canon to cut.
- 2026-12-26 story decision (Neonyne): **church worships all gods (pantheon)** — not Supreme-God-only, and humanity replacing the gods is not official doctrine. Previous leader's human-control agenda is secret/personal; internal factions since settled by delegated Story Q30 (protect/hunt/use split; pantheon doctrine official).
- 2026-12-26 story decision (Neonyne): **outside entity is an intelligent predator**, not mindless — it hunts, learns, and can notice Elyra. Goal since settled 2026-12-26: consume/overwrite the world and make it part of itself (see above); why it hunts her since settled Q25 A+C; notice timing since settled Q24 (first notices her when Nia dies end of Ch.3 and her crystals destabilise).
- 2026-12-26 story decision (Neonyne): **Supreme God is dead, consciousness trapped in the entity-controlled corpse**; Elyra's kill frees them/removes the entity's anchor, then she absorbs corruption with remaining crystal power, and only then loses powers/crystals. Story Q28 (Neonyne A+B, 2026-12-26): Aevon offered/sacrificed their body as a trap/anchor for the outside entity; the entity killed Aevon's body taking the bait, and Aevon's consciousness remained trapped in the corpse, anchoring the entity there. Concealment/creation timing unresolved. Canon ending order fixed.
- 2026-12-26 story decision (Neonyne): **artificial beings are free people Elyra meets**, living ordinary lives — showing her androids can have lives of their own. Not her siblings/predecessors; distinct from her Supreme-God creation.
- 2026-12-26 story decision: Radiance goddess renamed **Seraphine** (former working name Ilyra) to avoid Elyra collision.

Live status, updated 2026-12-26. Canonical roadmap (Neonyne, 2026-12-26):
handoff `docs/06_ROADMAP_AND_ACCEPTANCE.md` — it replaced the previous
roadmap; `roadmap.md` here is its synced copy. Detail: `framework.md`.

## Current gate

**Phase 1A — Western Awakening Battlefield slice** (Chapter 1, *Ashes of the West*)
in Unity. **Demo not ready yet**: integration running; no new Android APK or
in-game screenshot set verified yet. Neonyne chose to wait for this demo rather
than take the older placeholder-art v0.1.2 APK.

## Done

- **Story decision (Neonyne, 2026-12-26): Dawnbrand unlock changed** —
  wakes via sanctuary/relic/remnant resonance in Ch.1, not by protecting
  Nia; Cinder Halo Ch.2 is the first protection choice. Chapter 1 draft
  Scene 6 flagged rewrite. Canon/handoff/decisions/skill updated. No building.

- **Story decision (2026-12-26, delegated by Neonyne to Muse): Nia dies
  at the end of Chapter 3**, superseding the Chapter 2 working outline.
  Cinder Halo protection succeeds in Ch.2; Ch.3 adds church scouts/Maren
  pressure and more shared life. Mechanism later settled 2026-12-26 (Neonyne):
  Nia shields Elyra from a strong corrupted monster because Elyra has not
  regained all her power yet. Canon, handoff 00/02/07,
  decisions, changelog, skill updated. No building.
- **Story decision (Neonyne, 2026-12-26): the Supreme God created Elyra**,
  superseding unknown-creator canon. Motive/reveal timing/concealment
  unresolved. Canon, handoff 00/01/02/07, decisions, and skill updated.
  Building stopped by Neonyne 2026-12-26; no rebuild/publish.

- Canon/framework/roadmap/plan aligned; game renamed **Eclipsia**;
  repo renamed to `iNeonyne/Eclipsia` (public, v0.1.0 release carried over,
  old Ruinlight URL redirects). Source not pushed; publish needs explicit go.
- Production first-area assets (not placeholders), all in Elyra's sprite style:
  - Elyra: 16-direction idle, walk/run, actions, portraits, shards/VFX.
  - Nia + Maren, enemy + boss: unified-style sprites/portraits/state sets.
  - Environment: battlefield tiles, marble ruins, sanctuary, banners,
    war remains, nature, corruption, backdrop layers.
  - VFX: Dawnbrand, crystal, combat, sanctuary, corruption, telegraphs.
  - UI kit: HUD, buttons/icons, boss bar, dialogue, ECLIPSIA logo, app icon.
  - Audio: 4 seamless loops (battlefield/sanctuary/combat/boss) + 24 SFX,
    original synthesis, QA clean.
  - Presentation QA: white/light/dark/battlefield readability, import settings.
- Eclipsia Final Assets Space: organized, dark theme, 826 assets incl. audio
  previews; add new final assets there as they finish.
- Unity free package layer imported/pinned (2D tools, Input System,
  Cinemachine, Addressables, Ink) + DOTween 1.3.045 verbatim/gitignored;
  provenance in `~/workspace/ruinlight-demo/THIRD_PARTY.md`.
  Blocked: Virtual Joystick Pack + PixelBattleText (Asset Store account
  download); Better Rule Tiles paid/skipped; URP VFX Lite deferred (Built-in RP).
- Unity compile clean (0 errors / 0 warnings) during integration;
  742 final-art PNGs imported into the Unity project.
- Dialogue: system/UI/portraits + 4 placeholder beats (Nia/Maren awakening,
  sanctuary, Dawnbrand). Neonyne decided 2026-12-26 to keep placeholder
  dialogue for the demo. Chapter 1 draft v2
  (`content/chapter1-ashes-of-the-west-draft.md`) stays a draft — lore may
  change, not locked canon/final dialogue; do not integrate it into the
  demo yet.

## In progress

- Unity first-area integration: production assets + UI + audio into the playable
  slice (movement, melee shards, dash, Dawnbrand, sanctuary, enemy/boss, HUD,
  death → sanctuary), ECLIPSIA title/product rename, autotest, screenshots
  (incl. white/light/dark/battlefield), local Android APK, review.

## Next

1. Integration evidence: screenshots + autotest + APK; show Neonyne, ask before
   sending/publishing.
2. POCO Gate 1A playtest: fluidity, controls, UI safe area, FPS/thermals,
   sanctuary/bestiary/death/combo cues, audio balance.
3. Resolve open items in `DECISIONS_NEEDED.md` as they block content.
4. Roadmap continues after Gate 1A (regions/sanctuaries/dungeons, skill trees,
   arcs) — publishing still explicit go only.

- 2026-12-26: awesome-gamedev-agent-skills selective merge done (~750 distilled lines + 183-line 3D reference-only appendix, Apache-2.0 credit, 3 audit scripts fixture-tested/vendored). No router/install/game-loop/gear; building HELD.

- 2026-12-26 delegated Q26: god names Sylune, Lirien, Bramok, Ashkar, Thalor, Morvain, Vexara confirmed canon (distinct, pronounceable, element-readable).

- 2026-12-26 delegated region improvements recorded (summary in SKILL.md/canon-guardrails.md/DECISIONS_NEEDED.md): West coast/plains/Seraphine/home, South badlands-warm forest/Sylune+Ashkar/survival, East mountains-fortresses/Bramok+Thalor/endurance, North forest-snow/Morvain+Lirien/memory, Center ruined divine capital/Aevon+Vexara/truth — each with distinct biome/palette/culture/food/corruption/god/gameplay/theme and visible post-god-death/cleansing change. Concentrations real but never exclusive; minorities everywhere; cast unchanged. No Docs refresh; building still held.
- 2026-12-26 delegated capitals/settlements recorded: West Aldenmere/Briarford/Millow/Veywatch Post, South Kharum Gathering/Thornpaw Camp/Slowriver Hollow/Dustmarket, East Karadun/Emberstep/Liftgate/Goldspine Roost, North Lirathen/Palewood/Exile's Rest/Tidewatch Shore, Center Threnos/Garden Rows/Asha's Sanctuary/Crater Market. Exact map positions open; Docs Space not refreshed (batched).


**Gods under Aevon, then separate ways (Neonyne, 2026-12-26):** The eight lesser gods once worked under Supreme God Aevon in one divine order centred on Threnos/Center, each with a domain/responsibility. After Aevon's sacrifice/death (body offered as trap, entity killed it, consciousness trapped anchoring entity), no successor held them together: they went their separate ways into regions, peoples and philosophies. Protector/Purist labels are post-Aevon philosophies, not unified blocs or chains of command; each god's stance toward Elyra is individual (Q29/Q31/Q32). Their separation parallels the mortal exodus from Center, regional capitals and wars: gods, peoples and blame myths diverged together, but associations are never exclusive ownership of a species/region. Church reconciliation: the church worships the whole pantheon because it preserves the old shared order and exodus sanctuary network, not because the gods still act as one; its protect/hunt/use split over Elyra (Q30) mirrors the gods' own fragmentation. Exact duties under Aevon, order/timing of each god's departure, and whether any tried to succeed Aevon remain open; do not early-confirm Aevon's trapped consciousness or Elyra's creator.

- 2026-12-26 lore review fix-all delegated ("You fix these all"): gdd-canon §23 + handoff 00/01/02/07 + guardrails; 12-chapter working outline; voice cards core five; 15 side quests + environmental briefs. No building.

- 2026-12-26 story review fix-all 12 (delegated): gdd §24 recorded; 12-chapter sync in gdd §22.6/doc02/doc06+mirror; Severance limit, unstacking, Nia life, Ashkar challenge, Morvain reaction, Maren reliquary cause, route gating, soup/table want, cast demotions/10 quests/compact voice cards, finale verbs/cost, travelling-alone deleted. No building. Docs/Roadmap Spaces need batch refresh.
- 2026-12-26 rework applied to roadmap doc06+mirror, handoff 00-07; AGENTS apps pending permission; no building.

- 2026-12-26: Story asset list made at Neonyne's request (`story-asset-list.md`): cast/variants, bosses/enemies, forms/skills, 5 regions/settlements/props/dungeons, chapter staging, UI/VFX/audio, gate order, open items. Planning list not canon; deleted assets counted as not existing; placeholder-only current state stated. Roadmap doc 06 STATE bullet + mirror updated.

- 2026-12-26 Chapter 1 dialogue v1 (Neonyne: "Write chapter 1 dialog first"): `content/dialogue/chapter1.ink` 103 lines/7 knots, stable IDs, inklecate 1.2.1 compile clean, readable `chapter1-dialogue.md` generated, blind voice attribution 17/20 (85%). Canon staging §25.7/§28 held (resonance unlock, no "El" in Ch.1, hint tier only, no respawn). Not integrated into Unity yet; later chapters await go.
- 2026-12-26 Chapter 1 dialogue game format + Ink runtime (Neonyne: "Make sure the dialog fit a game format"): 9 triggered scenes (boss split intro/outro, each knot ends DONE, #trigger on first line), box budget <=100 chars/<=18 words (longest 94/18, 2 localisation warnings), 1 one-shot acceptance choice, `Tools/validate_dialogue.py` PASS 14/14 + inklecate compile gate, `GAME-FORMAT.md` spec. Vendored official Ink runtime only (MIT, pinned 4011b8c, no compiler/editor), DialogueSession (seen-flags exactly-once, skip marks seen) + placeholder DialogueBox (safe-area box, speaker plate, stage italic, typewriter tap-complete/advance, choices, Skip; sim paused + HUD hidden). Greybox triggers wired: boot wake/first-fight, sanctuary meet, resonance sanctuary+naming, clearing boss intro, boss-death outro; first_meal/chapter1_close defined not fired (no Alba interaction yet). Proof: compile 7/7 assemblies, DialogueSelfTests PASS, real chapter1.json walked 103 lines/1 choice/9 triggers under Mono. Unity Play/POCO box feel unproven; no publish/APK.
