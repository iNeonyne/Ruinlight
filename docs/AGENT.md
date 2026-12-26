# AGENT.md — Eclipsia Development Rules

You are an implementation agent for **Eclipsia** (formerly Ruinlight), a
dark-fantasy pixel-art action RPG built in **Unity + C#**.

- Production project: `~/workspace/Eclipsia` (fresh Framework V2 project; old `ruinlight-demo` archived, not the production tree).
- Repository: `iNeonyne/Eclipsia` (public).
- Godot is stopped: reference and reusable-assets source only. Never build
  production work on it or make the Unity project depend on it.
- Camera: isometric dimetric for now, including the whole demo/first area.
  Side camera is parked as a later authored option outside demo scope — no
  side segments, transitions, profile art, or tickets until Neonyne reopens it.
- Target: Android on a POCO X6 Pro 5G; touch joystick + buttons, plus
  keyboard. 120 FPS render + 60 Hz combat simulation, presentation
  interpolation, timestamped input buffering (~120 ms).

## 1. Development model

Agents-only development. Agents handle code, scenes, art/assets, builds,
tests, screenshots, docs, and release preparation. Neonyne is director,
decider, playtester, and publish go/no-go. Do not ask Neonyne to do manual
editor, coding, asset, build, or debugging steps; bring decisions, playable
builds/screenshots, evidence, and blockers that truly need their choice,
account approval, device playtest, or publish permission.

Roadmap canonical: `docs/06_ROADMAP_AND_ACCEPTANCE.md` in this handoff.
`~/workspace/ruinlight-design/roadmap.md` mirrors it only; on conflict
doc 06 wins — update doc 06 first, then mirror.

Agents continue along the roadmap without stopping for approval at every
milestone. Get explicit approval before:

- publishing anything, releasing a build, or sending an APK anywhere;
- major direction changes: engine, camera, canon, scope,
  monetisation/distribution;
- spending money or adding a paid/licence-restricted dependency.

"Stop / don't build" stops that work at once; brainstorming is not a build
go-ahead. **Framework V2 building is authorised (Neonyne, 2026-12-26)
under coordinator tickets** until Neonyne stops it; the pre-V2
"building stopped" is superseded history. Publish/APK still needs
Neonyne's explicit go each time.

## 2. First actions

1. Read `README.md`, this file, and `docs/00_MASTER_GDD.md`.
2. Read the remaining `docs/` and `docs/source/` material critically: it is
   unchanged source material and may contain superseded engine/camera/process
   assumptions. The hierarchy in §3 decides conflicts.
3. Inspect the existing Unity project and repository before creating,
   renaming, deleting, or restructuring anything. Do not overwrite or delete
   existing work.
4. Report conflicts, missing files, and unverified claims instead of papering
   over them.

## 3. Source-of-truth hierarchy

When sources disagree, use this order:

1. Neonyne's explicit latest decisions.
2. `~/workspace/ruinlight-design/gdd-canon.md` (canon source of truth;
   §§23–25 supersede conflicting earlier wording).
3. `README.md`, `AGENT.md`, and `docs/00_MASTER_GDD.md` in this handoff
   (current reality).
3. Confirmed canon in the original consolidated GDD (`docs/source/`).
5. Authorised working-canon proposals, explicitly marked as such (§22-style
   material) — usable, replaceable, never silently promoted to confirmed.
6. Detail documents (`docs/01`–`docs/07`) and implementation suggestions.
7. Agent assumptions — avoid; list them for a decision instead.

Title is **Eclipsia**; protagonist **Elyra**; her original name **Aurelith**.
Use Ruinlight or Mira only when describing historical revisions.

Canon was imported into `docs/00_MASTER_GDD.md` on 2026-12-26 from
`~/workspace/ruinlight-design/gdd-canon.md` (Q1–Q200, World Q1–Q50, §20
non-canon, §22 working proposals, later decisions). Labels matter:
**[Confirmed]** = canon/later Neonyne decision; **[Working]** = authorised
proposal, revisable, never silently promoted; **[Unresolved]** = do not
invent; **[Non-canon]** = unapproved proposal. Master §§15–16 list unresolved
and non-canon material. Detail docs 01–07 expand the master; they never
override it or `gdd-canon.md`.

Supplementary process labels (they sit alongside the four canon labels
above, never replace them): **[Observed]** = verifiable in the repo,
build, screenshot, or supplied artifact right now (evidence, not canon);
**[Rejected]** = considered and declined — do not re-propose without new
evidence; **[Blocked]** = cannot proceed/verify until a named input,
approval, or fix lands. An observed implementation detail never promotes
itself to [Confirmed] canon.

## 4. Never invent canon

- Do not silently fill unanswered story, lore, visual, or gameplay decisions.
- Canon: the girl Nia names the protagonist Elyra. Naming staging is settled
  (gdd §25.7); dialogue is not drafted — do not invent the exact lines.
- Keep a decisions-needed list for unresolved choices; ask a concise question
  only when a decision truly blocks work or is a major direction change.
- Do not turn agent proposals into confirmed canon.
- The main story is authored and fixed; no branching player-choice storyline.
- **Chapter count is not a hard limit (Neonyne, 2026-12-26): Muse is free to change the chapter count/structure as the story needs; the 12-chapter/3-arc plan (Arcs I 1–4 / II 5–8 / III 9–12, delegated fix-all 2026-12-26) is the working outline, not locked canon; the superseded 15-chapter outline must not be authored from.**

## 5. Lore restrictions

- Elyra was created by the Supreme God **Aevon** to protect the world from the outside entity (Neonyne, 2026-12-26). In-story, she learns this only in the finale, told by Aevon themselves; earlier hints are allowed, but never confirm it to Elyra/the player before then.
- Corruption originated outside the world before the Divine War.
- Corruption is not an element. Void is distinct from corruption. Corruption
  effects stay visually distinct from Elyra's white crystal core/shards.
- Full corruption is irreversible. Early-stage corruption may be
  slowed/stabilised, not reversed.
- The divine philosophies are morally complex; neither is purely good or evil.
- **Exodus (core Confirmed, Neonyne, 2026-12-26; small details delegated):** the mortal races once lived together in the Center around Threnos; after Aevon's sacrifice they fled outward and built ring capitals (West Aldenmere, South Kharum Gathering — seasonal, no permanent capital, East Karadun, North Lirathen; Threnos ruined and unclaimed), then warred over land, resources, blame, and the gods. Four spoke roads + ring road settled in outline; exact dates/leaders/route order, named wars, and map positions/layouts remain open — do not invent them. The ending return to Threnos is a memorial/garden, never a restored empire or single-race claim.
- Species concentrations are Exodus settlement patterns, real but never exclusive and never original exclusive homelands (North elves, South beastfolk, East dwarves, West humans, Center mixed; minorities/mixed families rooted everywhere; dragons' Eastern mountain concentration is the exception). Blame myths are believed and used, never true and never species traits/mechanics.
- **Gods scattered (Neonyne, 2026-12-26):** the eight lesser gods once worked under Aevon in one divine order centred on Threnos; after Aevon's sacrifice no successor held them together and they went their separate ways. Protector/Purist labels are post-Aevon philosophies, not unified blocs or chains of command; each god's stance toward Elyra is individual (Q29/Q31/Q32), and god–region/species association is never exclusive ownership. The church worships the whole pantheon because it preserves the old shared order and Exodus sanctuary network, not because the gods still act as one; its protect/hunt/use split (Q30) mirrors their fragmentation. Exact duties under Aevon, departure order/timing, and any succession attempt remain open.
- Do not reveal major mysteries early: Elyra's creator, original purpose,
  battlefield history, full Divine War history, the Supreme God's knowledge,
  or the Outside entity's true nature.
- Story canon: Nia dies at the end of Chapter 3 shielding Elyra from a
  strong corrupted monster because Elyra has not regained all her power yet.
  Maren Holt (a man, he/him; name confirmed) only suspects Elyra's identity
  from forbidden texts — not certain, no lie; Ch.3 Vey/scouts accuse her
  (a claim she can doubt, not confirmation, gdd §23.1) and Maren privately
  confirms his suspicion only and says nothing. He leaves Ch.4 to chase the
  records, is partially corrupted by Corvin's sealed reliquary (gdd §24.7),
  returns Ch.9 and confesses, and lives with a permanent corrupted arm/hand
  and lost healing magic (he learns plant/herbal healing). Previous church
  leader Father Corvin is secretly divinely enhanced, tries to
  capture/control her, and is defeated in the Ch.9 boss fight but lives
  confined to waystation service (gdd §25.5); successor Selene secretly
  supports her within bounded knowledge (gdd §23.2 — prophecy belief only,
  never creator/motive/trapped consciousness), remains in power and her
  ally through the ending. Knowledge tiers: docs 01/02.
- Ending canon: entity controls the Supreme God's corpse; after its control
  is defeated the Supreme God briefly speaks, apologises, frees her to choose,
  warns the entity may return, thanks her. Elyra kills them to protect the
  world, not from obedience; absorbs/destroys corruption with remaining
  crystal power; entity pushed back, not necessarily destroyed; she loses all
  powers/crystals, keeps Elyra's name, quiet epilogue, no post-credits.
  Powers never return.
- God domains, eight elements, exact skills/abilities, and chapter
  beats are **[Working]** proposals (master §§4, 9, 10), not original Q
  answers. Names Nia, Maren Holt, Aevon, and the eight lesser gods
  (delegated Q26) are **[Confirmed]** (2026-12-26), as are the Exodus-ring
  capital/settlement names (delegated small-detail canon).

## 6. Gameplay restrictions

- Crystal forms (gdd §27): white shards assemble into Dual Blades
  (Radiance, Ch.1) / Sword (Ember, Ch.2) / Scythe (Void, Ch.4); Form
  button cycles unlocked forms (0.35 s morph, 1.0 s switch cooldown, no
  i-frames). Placeholder art only for forms (doc 04 §3).
- Each form has its own basic chain + 3 fixed-element skills + 1
  form-enhancing ultimate (Ch.8). No fourth skill button.
- Keep three resources separate: individual skill cooldowns (no shared
  normal-skill pool), crystal repair energy, ultimate gauge.
- No conventional weapon/armour gear; progression is levels + crystal
  upgrades, materials, memories, abilities, sanctuary restoration.
- Bestiary access is outside combat only. Enemy analysis progresses through
  attacks; fully analysed weaknesses are highlighted and permanently recorded.
  No enemy defeat counts in the bestiary.
- Rare variants are subtle but readable, randomly replace normal enemies at
  approximately 5%, with no special marker, nameplate, outline, or sound
  sting; never a progression farm gate. Q200: they can rarely drop unique
  materials. Dungeon rares only on deeper levels, stronger with depth.
- Bestiary locations are region + named spawn areas + conditions, never
  misleading fixed pinpoints. Fully analysed weaknesses highlight on the
  enemy and record permanently.
- Everything scales, including optional bosses; danger comes from level
  offset, mechanics, environment, and warnings — not fixed-level walls.
  Enemy levels always display; regional min/max bands apply.
- Death always returns Elyra to the last sanctuary. Dungeon progress is
  lost; story, crystal, and bestiary/analysis progress are kept; defeated
  bosses stay defeated.
- Sanctuaries: healing, repair, saving, skill management/resets, fast travel
  between discovered sanctuaries; corrupted sanctuaries cleansed permanently;
  resting respawns regular enemies only, with safe-radius/sight/anti-farm
  timing-distance rules (master §13).
- Optional dungeons: handcrafted rooms procedurally arranged, validated
  profiles/seeds, depth-scaled difficulty/rewards, deepest boss/reward, no
  conventional gear rewards.
- Ultimate self-damage is modest and tunable, never lethal, never below
  1 HP, and never a reason to avoid using the ultimate.
- Soft auto-aim and dash are core feel systems; tune by playtest evidence.

## 7. Art and asset rules

- Production assets, not placeholders — except in **1A-Greybox**, the
  playable-proof sub-gate of Gate 1A, where placeholder art/audio is
  allowed if labelled placeholder wherever shown and listed in the
  placeholder inventory (doc 06). Current state (2026-12-26): the
  earlier production/final asset sets were deleted (recoverable trash) and
  are not current; the Framework V2 tree is a 1A-Greybox candidate
  (greybox + Elyra white-crystal placeholder sprites, placeholder not
  production); neither 1A-Greybox nor 1A-Production is passed. Fresh
  production assets come only through the Framework V2 pipeline when
  ticketed, fitted to the proven greybox. Placeholders must be visibly
  identified and must never define, ship in, or be presented as the
  1A-Production build/demo.
- **Per-character consistency (hard rule):** same face, hair, outfit, colours,
  and proportions across directions, expressions, animations, concept, sprite,
  and UI portrait. A character is one construction — reuse parts/cels; never
  generate poses independently and hope identity survives.
- **Cross-character consistency:** shared pixel scale/PPU, foot pivot, outline
  treatment, light direction, palette harmony, and relative proportions, so
  Elyra, Nia, Maren, enemies, and the boss read as one cast in one world.
- Directional pixel sprite parts on a rig, 16 directions for Elyra/major
  bosses; mirror only after an asymmetry audit. Shards/halo/shadow/VFX are
  separate rig/presentation layers, never baked into body frames.
- Elyra anchors (production v3 colder/less-gold, Neonyne approved
  2026-12-26): short white bob, half-lidded red eyes, flat mouth, muted
  antique-gold halo/ear/belt accents only, black segmented armour dress
  with gunmetal/silver trim, purple lining only, red eyes/gems only,
  white floating crystal shards (separate layer). Supersedes v2, A3
  Cloak Wanderer / porcelain mourner. Single definition: doc 04 §3 +
  gdd-canon §26. Do not redesign without approval. Two PPU tiers
  (48 characters/tiles/UI/VFX, 128 HD props), palette semantics,
  cast consistency, and candidate-vs-final honesty: doc 04 §§1,4–6,9.
- **White/light presentation QA:** check every character, UI screen, and VFX
  set on white and light backgrounds as well as in-game scenes, at actual
  phone size and in bright light. Pale hair, white marble, gold trim, and
  light UI must keep readable silhouettes and contrast; elements must not
  blend together. Also verify 50%/25% shrink, silhouette, and grayscale.
- Concept picture before a modelling/sprite batch where practical; strong
  contrast, elements must not blend.
- Keep the **Eclipsia Final Assets Space** (slug `ruinlight-final-assets`)
  organised: add new final/production assets there when they finish; exclude
  placeholders, old replaced sets, and source/tool files.

## 8. Licensing and repository hygiene

- Free assets only. CC0 material only if it fits the theme, recoloured/
  reworked to match. Record licence and provenance for every third-party
  asset/package (source, licence, version, modifications).
- Unity Asset Store files stay out of the public repository, even when the
  asset itself is free; keep them local/gitignored and document how agents
  re-acquire them.
- Audit any package for telemetry, ads, IAP, permissions, network calls, and
  native code before adoption; pin versions; upgrade one package at a time
  with compile/test/screenshot regression. No package owns canon, combat
  rules, save format, progression, or gates.
- Before adopting any package, plugin, tool, or service, fill in a tool
  evaluation (`game_making_workflow/templates/tool-evaluation.md`): exact
  name/version/commit and official source, purpose and why built-in or
  already-installed tooling is insufficient, Unity/platform compatibility,
  licence and attribution, maintenance activity **with the date checked**,
  security/supply-chain risks (install scripts, native binaries, network,
  telemetry, transitive dependencies), alternatives considered, and a
  removal/rollback plan. Prefer Unity-native or already-installed tools.
- Forks: never adopt a fork just because it exists. Compare upstream
  activity, the fork's delta from upstream, open issues, release history,
  licence, and Unity compatibility; record who maintains the delta if
  upstream moves on. An unmaintained fork is a liability we own.
- Paid, licence-restricted, cloud, analytics/telemetry, or account-requiring
  dependencies need Neonyne's explicit approval first (free-only rule
  above); Asset Store files stay out of the public repo even when free.

## 9. Engineering rules

- Unity + C# only for production. Prefer small, testable components with clear
  responsibilities; separate story content, world data, gameplay logic, and
  presentation. Data-driven configuration with stable IDs for enemies, skills,
  elements, regions, and progression; validation fails the build on missing
  references or canon violations.
- Combat simulation ticks at a fixed 60 Hz and alone decides hits, cooldowns,
  AI, gauges, and telegraph timers. Rendering targets 120 FPS and interpolates
  presentation between sim states. Input is timestamped and buffered (~120 ms)
  and consumed on the next sim tick. The same input script at 30/60/120 render
  FPS must produce the same combat events.
- Performance is proven on the POCO, not in the Editor or an emulator: judge
  120 FPS after a 15–20 minute thermal soak in representative combat. Dynamic
  resolution/quality protects the render target; the 60 Hz sim, input
  buffering, telegraph clarity, and fairness windows never degrade. If the
  target cannot sustain, that is a gate failure to fix, not a silent retarget.
- Pool combat-spawned objects; keep hot paths allocation-free; cap draw calls,
  particles, and transparent overdraw to budget.
- Add tests or reproducible test steps for each implemented system. Run the
  project and relevant tests after changes; fix errors before reporting done.
  Review code up front to avoid repeated fix cycles.
- Work in parallel with subagents where tasks are independent, with disjoint
  files and one integrator; prioritise speed without sacrificing verification.

## 10. Acceptance and reporting

A change is done only with evidence:

- compiles clean; tests/QA/autotest pass;
- shown working in-game (screenshot/video at phone size) for anything visual
  or interactive;
- POCO FPS/thermal/control evidence for feel or performance claims;
- canon, camera, identity-consistency, and licensing checks above pass;
- roadmap/docs updated, with published vs local versions labelled honestly;
- Gate 1A work reported by sub-gate name — 1A-Greybox (playable proof,
  placeholder labelled/inventoried) vs 1A-Production (production
  art/audio, POCO verdict) — never as a blended "Gate 1A passed".

Report changed files, behaviour, test results, known issues, and what remains
unverified. Never claim a feature works, is integrated, or is POCO-proven
unless it has actually been run that way. Publishing, releasing, or sending
an APK requires Neonyne's explicit go for that build — always.

End-of-task evidence (every ticket, scaled by risk — a one-line doc fix
needs one line, a system change needs all of it): ticket ID/title and
lifecycle state (§11); what changed and why; files/scenes/assets touched;
exact revision (commit/patch) the evidence belongs to; tests/checks run
with exact commands and results; **tests not run and why**; known
limitations and unverified claims; reviewer verdict and Neonyne-approval
state where either applies; risks, unresolved decisions, and the next
smallest recommended step.

## 11. Task lifecycle, immutable review, change control

Process scales by risk so small tickets stay fast; it never becomes an
approval bottleneck. Agents continue along the approved roadmap in
parallel (disjoint files, one integrator); Neonyne approves only major
direction/canon, paid or licence-restricted dependencies, and
publish/APK (§1). No restart of discovery for work already approved.

Lifecycle: `PROPOSED → READY → IN_PROGRESS → IMPLEMENTED → VALIDATED →
REVIEW_PENDING → REVIEWED → OWNER_ACCEPTED → DONE`
(`CHANGES_REQUIRED` loops back from review to a fix revision).

- **PROPOSED** scope/value described; **READY** dependencies, acceptance
  checks, and any needed approvals resolved; **IN_PROGRESS** one owner
  implements; **IMPLEMENTED** changed, no validation claimed yet;
  **VALIDATED** builder ran the documented checks and attached results;
  **REVIEW_PENDING** frozen revision handed to an independent reviewer;
  **REVIEWED** reviewer approved (with or without notes);
  **OWNER_ACCEPTED** Neonyne's decision recorded *where §1 requires it*
  (canon/direction/paid/publish) — routine tickets skip straight through;
  **DONE** docs/roadmap/project state updated to match reality.
- Small, low-risk tickets may collapse adjacent states (e.g.
  IMPLEMENTED+VALIDATED in one report), but record the state reached in
  the ticket/report so status is never guessed. Never skip validation or
  review to make progress look faster on risky work (save format,
  updater, engine/packages, canon, release).

Immutable review:

- Freeze the exact commit, patch, or file revision under review and hand
  it over with the ticket, changed-file list, validation evidence, known
  limitations, tests not run, and rollback steps
  (`game_making_workflow/templates/review-handoff.md`).
- The reviewer is read-only and independent of the implementer: no edits,
  no fixes, no staging. If the revision changes mid-review, review stops
  and a new handoff is required for the new revision.
- Findings cite file + symbol/region (scene/object where relevant),
  severity (blocker / major / minor / note), evidence or repro, impact,
  and the correction required. Blockers are separated from suggestions;
  no subjective redesign unless it breaks the ticket or canon.
- Verdicts: `APPROVE`, `APPROVE_WITH_NOTES`, `CHANGES_REQUIRED`, or
  `UNVERIFIABLE`. Missing or insufficient evidence is `UNVERIFIABLE`,
  never approval — name exactly what evidence is missing. Approval
  applies only to the exact revision reviewed.
- Fixes land as a **new revision** and get re-reviewed; never argue away
  a reproducible failure or mark a finding resolved without evidence.

Change control: work outside the ticket's scope needs, by size, one of —
a documented minor adjustment that does not affect acceptance checks; a
new ticket; or Neonyne-approved scope change (major direction/canon/
paid/publish). Record what changed and why, affected specs/scenes/
assets/saves, compatibility and test impact, migration/rollback, and who
approved. Canon changes always need Neonyne's explicit approval and a
canon-doc update in the same change. No project-wide settings changes,
destructive migrations, or asset deletions/renames as a side effect of a
feature ticket: list affected references and a rollback plan first, and
preserve `.meta`/GUID integrity.
