# Eclipsia — Decisions Needed

Only genuinely open items are listed. Do not silently decide these; update
this document when Neonyne confirms an answer. Agents bring options,
prototypes, screenshots, and playtest evidence; Neonyne decides. Judge from
play at gates where possible instead of blocking work on paper.

## Decision records and status labels

For a major decision (canon, scope, architecture, defaults that change
game feel, anything expensive to reverse), record it with the template at
`~/workspace/custom-skills/game_making_workflow/templates/decision-record.md`
— options considered, decision, reason, and what would reopen it — and
link or summarise the record here. Small in-scope choices do not need a
record; do not turn this into approval-seeking for every step.

Alongside Confirmed / Working-canon proposal / Unresolved, use these
supplementary labels where they fit, so status is never overstated:

- **OBSERVED:** seen in a build, screenshot, or playtest, with the
  evidence named — an observation is not canon and not approval.
- **REJECTED:** considered and turned down (by Neonyne, or by a recorded
  decision); do not re-propose it without new evidence or Neonyne asking.
- **BLOCKED:** cannot proceed until a named blocker clears (a decision,
  a dependency, a device check, or building being stopped); name the
  blocker and what unblocks it. Blocked is not done and not skipped-over.

## Working-canon proposals — build from, review at gates

These are **not unresolved blockers** and not original Q answers. They were
user-authorised 2026-12-25 (gdd-canon §22) and Neonyne may revise them:
eight gods' domains and Protector/Purist philosophy labels (god names
themselves are confirmed, delegated Q26; the labels are philosophies, not
blocs — Q29), 8-element roster,
Dawnbrand Arc/Cinder Halo/Umbral Lance/Eclipse Requiem, six major abilities,
chapter titles/beats/route, plus delegated lore/story fix-alls gdd §23–§25 (12-chapter outline Arcs I 1–4 / II 5–8 / III 9–12, finale Ch.12; Ch.3 accusation not confirmation; Selene/Corvin bounded knowledge; concealment private canon §23.4; unlocks Dawnbrand 1, Cinder 2, Severance 3, Umbral 4, Aegis Bloom 5, Stoneheart+Stormstep 6, Frostveil 7, Tidebound+Eclipse 8, grave prologue 9; god deaths Morvain 7 / Ashkar 10 / Thalor 11; route/gating §24.8; demoted six + 10 side quests §24.10; no journey-begins ending §24.12). Elyra/Aurelith, Eclipsia title, and names **Nia**, **Maren Holt**, and **Aevon** (Supreme God) are confirmed canon (Neonyne, 2026-12-26). Review kit at 1A-Production (mechanics at 1A-Greybox) and chapter beats before Arc I authoring;
the final chapter is Ch.12 “Corpse of God / Eclipsia” (gdd §24); the old Chapter 15 “Ruinlight” title is retired after the
game became Eclipsia. Assistant-proposed §20 ideas remain non-canon.

## Open — mechanics difficulty presets (decision note, 2026-12-26)

- **Status: OPEN / Unresolved — needs Neonyne approval.** Proposal
  (mechanics-plan §5/§11.4): Story / Standard / Relentless presets as
  slider bundles; assists never lock story or rewards; no hidden
  rubber-banding. The other §11 mechanics decisions were applied
  2026-12-26 (repair-energy healing, neutral basic shards, level cap
  50, free sanctuary respec, time-only death penalty, ult Ch.8);
  difficulty was explicitly **not** in that applied set.
- **Why a note was needed:** gdd §5.7 and doc 03 listed presets
  alongside applied decisions ("adopted as working direction"),
  while the proposal and doc 06 STATE say still open / not canon.
  Ticket D reconciled the wording to OPEN everywhere; no decision
  was taken by agents.
- **Options for Neonyne (one-by-one, at a gate with playtest feel):**
  approve presets as proposed; approve principles only (assists
  never lock story/rewards, no rubber-banding) and defer preset
  names/numbers; or reject presets in favour of a single tuned
  difficulty + granular assists. Until then: build/tune the single
  Standard baseline, keep numbers data-driven so presets remain
  possible, and do not ship preset UI or claim difficulty options.
- **Parallel implementation observed (2026-12-26, Ticket B):**
  `Assets/Core/Difficulty/DifficultyPresets.cs` landed in
  `~/workspace/Eclipsia` during this docs ticket (Story / Standard /
  **Hard** + Custom sliders; assists never lock story/rewards, no
  hidden dynamic difficulty, balance tuned at Standard). That is
  proposal-in-code, **not** Neonyne approval and not canon; it also
  renames Relentless→Hard. It was deliberately **not** included in
  Ticket D's docs-only GitHub push (WIP parallel code). Coordinator/
  Neonyne verdict still needed on: presets at all, Hard vs
  Relentless naming, and whether Ticket B's numbers become the
  approved bundles. Until then the OPEN status above stands.

## Decide for Gate 1A (1A-Greybox → 1A-Production)

Gate 1A is two sequential sub-gates (doc 06): **1A-Greybox** (playable
proof, placeholder allowed if labelled) then **1A-Production**
(production art/audio, POCO verdict). Layout/pacing/combat decisions
below are judged from 1A-Greybox play; art/audio/accessibility-default
and feel decisions from the 1A-Production POCO verdict. C1 passes only
at 1A-Production.

1. **Final Chapter 1 dialogue — later, not demo.** Neonyne decided
   2026-12-26: keep placeholder dialogue beats for the demo. Chapter 1
   draft v2 stays a draft — lore may change, not locked canon/final
   dialogue; do not integrate its dialogue into the demo yet. Elyra naming
   staging is settled (gdd §25.7); its dialogue wording is part of that
   later pass (no dialogue drafts for now). Do not confirm that the Supreme God created her before the finale:
   Elyra learns the Supreme God created her only in the finale (Ch.12), told by the Supreme God themselves; earlier hints are allowed, but no confirmation before then (Neonyne, 2026-12-26). Do not early-reveal her purpose or battlefield history.
2. **Opening sequence.** Playable immediately vs short authored intro, length
   and content.
3. **Dialogue presentation.** Confirm portrait + dialogue box primary vs
   in-world/combination, touch/safe-area behaviour.
4. **Sanctuary flow.** Activation, heal/repair/save/skill/fast-travel
   presentation and rest presentation. (Death-respawn presentation is gameplay-only UI/system feedback — decided 2026-12-26: no story explanation or dialogue reference.) Exact first
   sanctuary appearance/placement also open.
5. **Boss design.** Corrupted remnant phases/triggers, attacks/telegraphs,
   adds, signalling.
6. **Dawnbrand unlock staging.** Trigger settled 2026-12-26 (Neonyne:
   change it so it does not repeat Cinder Halo's protecting-Nia beat):
   Dawnbrand wakes via sanctuary/relic/remnant resonance in Ch.1;
   Cinder Halo Ch.2 is the first protection choice for Nia. Still open:
   exact resonance source, transformation staging, tutorial/first use,
   fixed Radiance communication. Chapter 1 draft Scene 6 flagged rewrite.
7. **Layout/pacing.** Exact battlefield dimensions/layout, route, encounter
   density/composition, branches, landmark placement.
8. **Weather/time/palette.** First-area weather, time of day, final palette
   within locked style; roots/rooftops/ambient particles are art-production
   gaps to prototype, not canon decisions unless they change direction.
9. **Audio/accessibility defaults — open decision.** Judge existing
   loops/SFX on POCO, and decide, against the accessibility checklist in
   `03_GAMEPLAY_SPEC.md`: which options ship in the 1A-Production build vs later
   phases (input remapping, hold/toggle, scalable UI/text range,
   subtitles/speaker IDs, reduced shake/flashes/VFX, visual alternatives
   to audio cues, contrast/colour-vision support, damage numbers/VFX
   density, left-handed layout/UI scale, aim-assist strength), and the
   **default value** of each shipped option. Defaults that change game
   feel (shake, flash, aim assist) are Neonyne's call from POCO play, not
   an agent assumption; until decided, treat the checklist as a review
   target, not implemented behaviour.

   **Audio options to decide inside this same item** (adapted in
   original wording from `gamedev-skills-review/repo` commit `2edd54a`,
   Apache-2.0: `audio-design`; architecture in doc 05): which volume
   sliders ship (Master/Music/SFX/Ambience/UI/Voice) and their defaults;
   whether dialogue ducking of music/ambience is on by default and how
   deep; the loudness target to approve from POCO listening (proposal:
   about −18 LUFS integrated, true peak ≤ −1 dBTP — a proposal to
   judge, not a settled value); SFX variation intensity (take pools,
   pitch/volume jitter) for repeated combat sounds; and how far
   adaptive music goes in the demo (fixed loops vs intensity layers/
   bar-quantized segment switches vs stingers only). FMOD/Wwise are
   **not** options here — unapproved middleware; the choice is within
   Unity's built-in mixer. Judge on the POCO speaker and headphones;
   defaults that change game feel remain Neonyne's call.

## Decide before relevant later phase

- Church faction detail beyond the settled split and settled origin
  (Exodus-road sanctuary-/waystation-keepers; pantheon worship preserving
  the shared Threnos memory, not the gods acting as one): exact faction
  names, membership, relative strength, and the church's influence over
  kingdoms.
  (Settled delegated Story Q30, Muse decision, 2026-12-26: church split
  protect (Selene) / hunt (scouts/Captain Vey under orders) / use her
  (Corvin loyalists, secret divine-power agenda); official doctrine is
  pantheon worship of all gods, Corvin's agenda secret/personal, not
  doctrine. Successor's stance settled 2026-12-26: warm older-sister ally,
  genuinely protective of Elyra as a person — not merely
  political/useful; differentiate from Maren's intimate, fallible, guilty
  bond. Knowledge bounded, gdd §23.2: Selene believes from fragmentary
  prophecy Elyra is humanity's hope and must confront the Supreme God —
  she does not know creator/motive/trapped consciousness/entity nature;
  vow is to withhold interpretation/framing, never safety facts; dead-drop
  contact Ch.6, takes power Ch.9. Corvin knows only partial control
  records — a god-killing weapon exists and can be controlled/used — not
  creator/motive/trapped consciousness; boss Ch.9 Hollow Choir, defeated
  but lives confined to waystation service, Vey becomes road-warden
  (gdd §25.5–25.6). Maren:
  suspicion → private confirmation at Vey's Ch.3 accusation, says nothing.)
- Exact XP/level curve; health/attack/energy/mobility formulas; balance,
  scaling bands, drop rates (data placeholders until tuned).
- Final enemy roster/types/attacks, unique variants, detailed bestiary UI.
- Exact optional-boss roster/locations/rewards.
- Exact sanctuary count/locations; cleansing method/presentation (do not
  assume crystal absorption is the method); skill-tree reset cost/scope;
  ultimate upgrade currency/source.
- Exact map only: continent name, proper region names, coastline,
  seas/lakes, mountain/river placement, exact road/bridge/passage layouts
  and capital/settlement positions, Threnos site layout and corrupted-zone (chapter route/gating is settled, gdd §24.8 — West 1–3 → South 4–5 → East 6 → North 7 → Inland Sea 8 → West grave + church lands 9 → East return 10 via Kaizhar reopening the pass closed after Morvain → Center 11–12, visible/explained gating never invisible walls; only exact positions/layouts are open) and corrupted-zone
  boundaries, specific political arrangements. (Capital/settlement names
  are settled — Aldenmere, Kharum Gathering, Karadun, Lirathen, Threnos
  and their listed settlements; the Exodus core and the four spoke roads
  plus ring road are settled in outline, Neonyne, 2026-12-26; exact
  Exodus dates, leaders, route order, and named post-Exodus
  wars/chronology remain open. Region identities — biome, palette,
  culture, food, corruption, god, gameplay, theme, visible change,
  minorities — are settled delegated small-detail canon, 2026-12-26; see
  the table under Settled below and docs 00/02.)
- Species appearance, lifespans, languages, religion/culture beyond the
  settled region identities below, internal
  politics, specific creator gods beyond §22 proposal, populations, smaller
  species, artificial-being civilisation. (Origin/relationship settled
  Story Q27 2026-12-26: built by ancient humans, now free people/families she meets living ordinary lives, not
  siblings/predecessors, distinct from Elyra's Aevon creation. Species concentrations settled 2026-12-26 by
  delegated decision: real but never exclusive — North elves, South
  beastfolk, East dwarves, West humans, Center mixed; minorities, mixed
  families, and dissenting communities everywhere; first encounter ≠
  homeland; dragons' Eastern mountain concentration is the confirmed
  exception. Their origin is the Exodus from Threnos, settled below.)
- Divine detail beyond the settled outline (eight lesser gods once under
  Aevon in one order centred on Threnos, separate ways after Aevon's
  sacrifice, no successor — Settled below): exact duties under Aevon,
  order/timing of each god's departure, whether any tried to succeed
  Aevon, relationships, Divine War chronology/battles, and species war
  roles beyond §22 proposal.
- Exact positions of the settled capitals/settlements (identities/names
  settled below) and any further settlement identities, boss/dungeon
  locations, and exact staging of world changes per story event (direction
  of regional change is settled in the table below).
- Dungeon profile parameters beyond data-driven room/depth/reward rules;
  rare-variant dungeon spawn chance.
- Post-epilogue play/save/world behaviour.

## Intentionally unresolved — do not invent

- ~~How concealment fits creation~~ — **settled, no longer unresolved
  (labelled history): concealment is private canon, gdd §23.4** — during
  the Divine War, after the gods unknowingly awakened the entity and
  Aevon understood it, Aevon built Elyra alone/secretly before offering
  their body as trap (Q28); no lesser god told; sealed dormant,
  memory-partitioned beneath the Western Awakening Battlefield sanctuary
  at low output; wake keyed to corruption breaching the West sanctuary
  network; no custodian/instructions; three deniable traces (soldier
  ring Ch.1, sanctuary resonance, Maren text + Vey accusation Ch.3).
  Authors author from it; never stated to Elyra/player before Ch.12.
  (Settled 2026-12-26: the Supreme God
  created Elyra to protect the world from the outside entity — a
  contingency weapon able to kill gods, free the trapped Supreme God, and
  absorb corruption; Elyra learns the Supreme God created her only in the finale (Ch.12), told by the Supreme God themselves; earlier hints are allowed, but no confirmation before then (Neonyne, 2026-12-26). Supersedes unknown-creator canon.)
- ~~Concealment/creation timing relative to Aevon's death~~ — settled
  private canon §23.4 (above), before the trap/death. (Q28 settled 2026-12-26, Neonyne A+B: Aevon offered body as trap/anchor, entity killed body taking bait, consciousness remained trapped anchoring it. State settled 2026-12-26:
  dead, consciousness trapped in the corpse the entity controls;
  Elyra's kill frees them and removes the entity's anchor, then she
  absorbs corruption with remaining crystal power, and only then loses
  her powers/crystals.)
- ~~Exact species/name/staging of the dragon-like monster for Nia's death~~
  — **settled (gdd §25.8): Ashwing, a corrupted grave-wyvern, not a true
  dragon, not sent by the entity; optional Ch.9-return boss.** (Q23,
  Neonyne: strong corrupted dragon-like monster, not necessarily a true dragon.) (Mechanism settled
  2026-12-26, Neonyne: **Nia shields Elyra from it and dies at the end
  of Chapter 3, because Elyra has not regained all her power yet**
  (limit settled gdd §24.2: Cinder Ch.2 brief/local/anticipated success,
  capped output cannot sustain it at that scale Ch.3; Severance severs
  only slow/anchored corruption in places/objects/remnants, channelled —
  cannot purge a fast lethal wound in a living body). Timing was delegated to Muse and
  supersedes the Chapter 2 working outline; Ch.2 Cinder Halo protection
  succeeds; Ch.3 adds church scouts/Maren suspicion pressure and more
  shared life. Story/characters never reference respawning — death→
  sanctuary is gameplay only, no explanation, decided 2026-12-26.)
- Exact origin/identity of outside entity. Why it hunts Elyra settled Q25 A+C (Neonyne, 2026-12-26): she can kill gods/free Aevon AND she is a person, not prey — her personhood offends the predator; absorbing corruption not chosen as primary offence.
  (Settled 2026-12-26: intelligent predator that hunts/learns/notices
  Elyra, not a mindless force, wanting to consume/overwrite the world
  and make it part of itself — Neonyne. Q24 settled 2026-12-26: it
  first notices Elyra when Nia dies at the end of Chapter 3 and her
  crystals destabilise.)
- Whether outside entity can return after ending.
- Maren's permanent cost is settled (Neonyne, 2026-12-26): **a corrupted arm/hand and the loss of his healing magic; he starts learning healing via plants/herbal medicine**;
  he lives and is present in the epilogue. It must never read as a
  cure/loophole in full-corruption irreversibility. **Maren is a man
  (he/him) (Neonyne correction, 2026-12-26); existing Maren
  sprite/portrait assets may need a visual redo to read male, and a
  future post-corruption variant with the corrupted arm/hand will be
  needed — both flagged, not regenerated (building stopped).**
  (Settled 2026-12-26: he only suspects from forbidden texts, is not
  certain, and does not lie about knowing; Q22 as bounded by gdd §23.1 —
  Captain Vey/scouts Ch.3 **accuse** Elyra as divine weapon/abomination,
  a claim she can doubt; Maren privately confirms for himself only and
  says nothing. Cause settled §24.7: leaves Ch.4 to chase the records,
  Ch.6 unsent letter / Ch.7 missing page trace him to a sealed Corvin
  reliquary holding a corrupted crystal fragment, opened with his healing
  hand; returns partially corrupted and confesses Ch.9; herbal healer
  Ch.10–12 + epilogue; never returns healthy.)

These may remain mysteries; absence of an answer is not a production blocker.

## Settled — not decisions

Unity + C# (`~/workspace/ruinlight-demo`, repo `iNeonyne/Eclipsia`; Godot
reference/reusable-assets only); isometric dimetric for now, side camera
parked; POCO X6 Pro 5G touch + keyboard, safe-area/punch-hole; 120 FPS
render + 60 Hz combat, interpolation, ~120 ms buffering, thermal ladder;
48×72 hero in 96×128 cell, 48 PPU, foot pivot, point filtering/no compression;
production first-area assets/UI/audio done, Unity integration in progress/not
POCO-proven; crystal forms (gdd §27, Neonyne 2026-12-26: Dual Blades/Radiance Ch.1, Sword/Ember Ch.2, Scythe/Void Ch.4, each 3 skills + form-enhancing ultimate Ch.8, Form-button switching, placeholder art only — settled, not open), fixed elements, separate resources,
hit-to-reveal bestiary, ~5% unmarked rares with Q200 unique drops, everything
scales, death to last sanctuary (gameplay only, no in-story explanation/reference), no conventional gear, fixed authored story (chapter count not a hard limit — Neonyne, 2026-12-26; **12ch/3 arcs, finale Ch.12**, is the working outline Muse may change as the story needs — labelled history: superseded 15-chapter outline, do not author from it); unlocks Dawnbrand 1 / Cinder 2 / Severance 3 (limit §24.2) / Umbral 4 / Aegis 5 / Stoneheart+Stormstep 6 / Frostveil 7 / Tidebound+Eclipse 8 / grave 9; god deaths Morvain 7, Ashkar 10, Thalor 11 + Aevon 12; route/gating §24.8; side quests 2/region (10); no journey-begins/travelling-alone ending;
**building stopped (Neonyne, 2026-12-26) until Neonyne says to resume**;
agents-only development; free assets only/licence provenance/Asset Store
files out of repo; Final Assets Space upkeep; publishing explicit go only. Elyra's body settled 2026-12-26: she can eat/drink/rest and learns to enjoy food/rest as part of becoming a person (not merely optional/needs). Nia's death settled 2026-12-26: end of Ch.3, shielding Elyra from a strong corrupted dragon-like monster (Q23; not necessarily a true dragon) because Elyra has not regained all her power yet (Ashwing the corrupted grave-wyvern, gdd §25.8). Names **Nia**, **Maren Holt**, and **Aevon** confirmed canon 2026-12-26. Elyra's post-ending life settled 2026-12-26: powers/crystals gone, she keeps the name **Elyra** and lives a quiet life helping people. **Chapter count is not a hard limit (Neonyne, 2026-12-26): Muse is free to change the chapter count/structure as the story needs; the 12-chapter/3-arc plan (Arcs I 1–4 / II 5–8 / III 9–12, delegated fix-all 2026-12-26) is the working outline, not locked canon.**

- **Cast expansion (delegated decision, 2026-12-26):** Neonyne asked for more characters and delegated the choice ("You decide for me"). Target cast size was **25–35 named characters** (core + gods + 2–3 per region + recurring figures), added region by region — **superseded in scope by gdd §24.10:** speaking production cast is core five + Alba, Vey, Runa, Pip, Branka, Kaizhar, Letha, Jun/Sol (+ gods as shrine/voice beats); Tomas, Old Fen, Master Odo, Soren, Mother Yara and Warden Asha are demoted to local one-scene figures (names/lore retained, no recurring arc, no separate art batch; merged functions Odo→Branka's guild, Yara→Lirien shrine, Asha→Jun's sanctuary keeping, Fen→Runa's clan memory, Soren→Letha's archive, Tomas→Millow local trade). **West cast added:** **Tomas Reed** (demoted, §24.10), a funny cowardly scavenger and local merchant who sells relics/maps; **Sister Alba**, a warm village priestess of Seraphine (not church-political) who gives Elyra her first meal; and **Captain Vey**, a church scout hunting Elyra in Chapter 3 who is not evil, follows orders, and later doubts. No art/build for these characters yet (building stopped).

**Remaining cast (delegated surprise, Neonyne 2026-12-26: "You make all the character spice me"):** Muse creates the rest. **South:** **Runa**, wolf beastfolk huntress, blunt, teaches Elyra grief is not weakness; **Old Fen** (demoted, §24.10), tortoise beastfolk storyteller; clan-memory function merged into Runa; **Pip**, fox beastfolk kid thief who steals Elyra's food and refuses to be kept as Nia-debt (no naming/shield/death parallel; stays South). **East:** **Branka**, dwarf smith who repairs Elyra's crystals/tools (craft care, not gear); **Kaizhar**, young dragon of split allegiance; **Master Odo** (demoted, §24.10), dwarf engineer; function merged into Branka's guild. **North:** **Letha**, elf scholar and healer/guide of the dead; **Soren** (demoted, §24.10), elf exile archer, archive function merged into Letha; **Mother Yara** (demoted, §24.10), human tide-guide, function merged into the Lirien shrine — a minority presence proving North is not elves-only. **Center:** **Jun**, artificial-being farmer and family head; **Sol**, artificial child (free people, not Elyra's siblings); **Warden Asha** (demoted, §24.10), mixed survivor; sanctuary keeping merged into Jun. **Church names settled by delegation:** successor **Selene**, previous leader **Father Corvin**. The outside entity has **no name**. Species concentrations remain real but never exclusive. Total named cast ≈30 on paper, but production speaking cast is the §24.10 list above. Side quests **2 per region (10 total)**, cut from 3 per region (15) by §24.10. No art/build yet (building stopped).

- **God names (delegated Q26, Muse decision, 2026-12-26): Sylune, Lirien, Bramok, Ashkar, Thalor, Morvain, and Vexara are confirmed canon** — kept because they are distinct, pronounceable, and element-readable. Seraphine was already confirmed.

- Story Q28 (Neonyne A+B, 2026-12-26): Aevon offered/sacrificed their body as a trap/anchor for the outside entity; the entity killed Aevon's body taking the bait, and Aevon's consciousness remained trapped in the corpse, anchoring the entity there.
- Story Q29 (Neonyne, 2026-12-26): gods split individually regarding Elyra, not as Protector/Purist blocs; Protector/Purist labels may remain as philosophies, but each god has their own stance toward her.
- Story Q30 (delegated, Muse decision, 2026-12-26): the church is split three ways over Elyra — **protect** her (Selene's circle), **hunt** her (the scouts, including Captain Vey, following orders), and **use** her (Father Corvin's loyalists, pursuing his secret divine-power/human-control agenda). Official doctrine remains pantheon worship of all gods — Protectors and Purists alike are within the pantheon; the split is over Elyra, and Corvin's agenda is secret/personal, not doctrine. The church is never monolithic.
- Story Q31 (Neonyne, 2026-12-26): Seraphine protects Elyra secretly — not openly. Exact form/motive remain open; recognition by Elyra alone Ch.9 settled gdd §24.6.

- **God stances toward Elyra (Story Q31 Neonyne + delegated Q32 Muse decision, 2026-12-26):** Seraphine secretly protects her (not openly; form/motive open, recognised by Elyra alone Ch.9 §24.6); Sylune is neutral-life — helps only if Elyra protects the living; Lirien is sympathetic, a grief/memory ally; Bramok tests her worth and respects endurance; Ashkar hunts her as an abomination; Thalor is opportunistic, wanting her as a weapon against the entity; Morvain wants cold containment — freeze/seal her; Vexara wants to use Elyra against the entity, then discard her. Individual stances, never Protector/Purist blocs.
- **Story Q33 (Neonyne, 2026-12-26): Elyra kills corrupted gods and one normal (uncorrupted) god in the story, plus Aevon's corpse in the finale (freeing Aevon/removing entity anchor). Delegated Q34 (Muse decision, 2026-12-26): the normal god is Ashkar (Ember) — he hunts her as an abomination, refuses to stop, and she kills him in defence of people; the world reacts with fear. Corrupted gods (plural) are separate from Ashkar. Placement settled gdd §23.3: corrupted Morvain Ch.7 North, normal Ashkar Ch.10 East return, corrupted Thalor Ch.11 Center — exactly three lesser gods die + Aevon's corpse Ch.12; Seraphine, Sylune, Lirien, Bramok, Vexara survive.**

**Story improvements approved (Neonyne, 2026-12-26 — small-detail canon, Muse handles details):** (1) Nia ordinary life before death: meals, jokes, naming, Elyra's first food (Sister Alba first meal) come before end-of-Ch.3 death so attachment/grief land. (2) Elyra chooses name Elyra again herself after Nia dies, not only receives it. (3) Maren guilt arc: suspects, says nothing, corrupted arm/hand + lost healing magic is price. (4) Ashkar kill cost: Ember region loses warmth/protection, people fear Elyra. (5) Seraphine secret help leaves sanctuary-light clues player notices before Elyra; Elyra alone recognises it Ch.9 (§24.6); form/motive still open. (6) Entity learns: mimics Nia voice/shape wrongly, predator mimicking prey; never true resurrection/return. (7) Regions visibly change after god deaths and corruption cleansing, not static. (8) Ending quiet life echoes first meal with Sister Alba. No creator early reveal, no respawn story reference.

- **The Exodus from Threnos (core confirmed, Neonyne, 2026-12-26; small
  details delegated small-detail canon, Muse, 2026-12-26) — settled, not
  a decision:** the mortal races once lived **together in the Center, in
  and around Threnos** — mixed households and families, common markets
  and meals, pantheon shrines and festivals, mixed crews keeping the
  shared roads, bridges, and sanctuaries. Artificial beings are the
  distinct later case (built by ancient humans, Story Q27), free people
  everywhere now, not an original Threnos race. After **Aevon's
  sacrifice** (body offered as trap/anchor; entity killed the body;
  consciousness trapped in the corpse), survivors **fled outward** along
  four old shared spoke roads from Threnos, joined by a ring road, and
  **built capitals in a ring around the ruined Center**: **West
  Aldenmere** (humans — plains, coast, farmland, marble, sea escape;
  classical echo of Threnos, later corruption-ruined, no king), **South
  Kharum Gathering** (beastfolk — warm forest, springs, hunting grounds,
  refusal of a throne-city; seasonal gathering as capital-equivalent, no
  permanent capital), **East Karadun Forge-City** (dwarves — defensible
  valleys, ore, stone, terraced guilds/lifts; dragons on hidden peaks
  above, negotiated at the high gate, Eastern concentration the
  exception), **North Lirathen Archive-City** (elves — forest, lakes,
  quiet, records carried out; frozen-lake archive-city). Threnos itself
  was never rebuilt or claimed. Groups split, stopped at waystations,
  joined other flights, stayed, or returned, so **minorities and mixed
  families are rooted in every region** and the Center stayed mixed;
  concentrations are Exodus settlement patterns, **real but never
  exclusive** and never original exclusive homelands. The ring then
  **warred over land, resources, blame, and the gods** (border land and
  passes; springs, ore, timber, ports, relics/divine technology; blame
  myths, gdd §7.2.1; loyalty/anger toward individual gods) — mortal wars distinct from the Divine War. **Blame myths
  are believed and used, never true** (corruption predates the Divine
  War; gods unknowingly awakened it; no mortal race caused it) and never
  species traits. The **church** grew from Exodus-road sanctuary- and
  waystation-keepers: pantheon worship preserves shared Threnos memory,
  keepers held roads/bridges/sanctuaries neutral and mediated between
  capitals; the protect/hunt/use split and Corvin's exploitation of
  blame myths betray that role, and church influence over kingdoms stays
  non-canon proposal only. **Ending return:** memorial and garden at
  Threnos, mixed families in the ruins, roads/bridges repaired, outer
  capitals remain, no race claims the Center, no empire. Still open:
  exact Exodus dates, leaders, route order, named wars/chronology, and
  exact map positions/route layouts.

### Region identities — settled, not a decision

**Delegated small-detail canon (2026-12-26):** Neonyne approved Muse handling small details; the region identities below are settled detail to author/build from. Species concentrations are real but never exclusive — Exodus settlement patterns around the ring, not original exclusive homelands (see The Exodus from Threnos above). Capital/settlement names are settled (capitals list below); exact map positions and route layouts remain open.

| Region | Biome & palette | Culture & food | Corruption & god(s) | Gameplay & theme | Visible change & minorities |
|---|---|---|---|---|---|
| **West** | Coast, plains, white-marble battlefield and ruined kingdom; warm cracked stone, gold shrine, navy/red banners, reclaiming green, purple corruption pools distinct from Elyra's white crystals | Human villages and scavengers; ordinary hospitality and shared meals, bread and soup, Sister Alba's first meal for Elyra | Corruption pockets in battlefield and sanctuary; Seraphine (Radiance) protects Elyra secretly, leaving sanctuary-light clues, never openly; Elyra alone recognises it Ch.9, form/motive open | Awakening, sanctuary, Dawnbrand resonance (Ch.1), Cinder Halo protecting Nia (Ch.2, succeeds), Vey accusation + Severance limit + Nia's death (Ch.3), grave return (Ch.9 prologue); grief begins inside ordinary life | Cleansing brings grass, safer villages and a tended grave; rooted beastfolk, elf and artificial families present alongside travellers/scavengers, never humans-only |
| **South** | Dry badlands and warm forest with springs; ochre/amber dust, deep-green canopy, clear spring water | Beastfolk communities, hunts, songs and communal fires; grilled food and fruit, food shared and stolen in play | Corruption taints springs, early corruption stabilised never reversed; Sylune (Verdance) is neutral-life and helps only if Elyra protects the living, with Ashkar remnant/hunt-sign only (Ch.5; Ashkar himself is Ch.10 East) | Umbral Lance (Ch.4) and Aegis Bloom (Ch.5, Sylune), hunting/tracking country; grief as strength, Runa teaching grief is not weakness | Cleansed springs run clear and forest regrows, mourning carried in song; rooted human, dwarf, elf and artificial minorities present, never beastfolk-only |
| **East** | Vast mountains, deep valleys, fortresses and mines; slate and iron, forge orange, pale peaks | Dwarf engineers/smiths and hidden dragons; craft as care, oaths and endurance tests; dense stews and preserved forge meals | Corruption in deep mines and fortress roots; Bramok (Stone) tests Elyra's worth and respects endurance, Ashkar (Ember) hunts her as an abomination, dragons split | Stoneheart Guard (Ch.6) and Stormstep (Ch.6, Thalor's trial — the opening corruption later uses), fortress and dragon negotiation; East high pass closed to a god-killer after Morvain (Ch.7) until Kaizhar's dragon terms reopen it (Ch.10) — visible, explained gating, never an invisible wall; endurance and earned worth | After Ashkar is killed Ch.10 (open challenge at the high gate/Emberstep outskirts, refusing stand-down; people endangered by fight heat/corruption drawn, not a chosen massacre) defending people, Ember warmth/protection is lost, hearths and forges run colder and people fear Elyra; rooted human, elf, beastfolk and artificial minorities present, never dwarves-only; dragons' Eastern concentration the exception |
| **North** | Ancient forest, snowy valleys and inland-sea shore; dark pine, snow white, ice/tide blue, archive stone | Elf scholars, healers and guides of the dead; memory-keeping; hot broth, tea and preserved berries | Corruption held in frost and stasis, Morvain's (Frost) preservation gone wrong and wanting Elyra frozen/sealed — corrupted Morvain killed Ch.7 (mercy); Lirien (Tide) is a sympathetic grief/memory ally | Frostveil (Ch.7), Tidebound Recall + Eclipse Requiem climax (Ch.8, Inland Sea shore), frozen archive and Tide shrine; memory, keeping versus releasing | Morvain's death thaws the North and hardens church hunt orders, splits elves gratitude/fear, and makes other gods notice her unlocks (Ch.7 world reaction); loosened stasis and cleansing bring melt, running rivers and thawing places/memories, not instant spring; Mother Yara (demoted one-scene, §24.10) the human tide-guide and dwarf, beastfolk and artificial communities present, never elves-only |
| **Center** | Ruined divine capital, craters, dead forest and corrupted wilderness; broken divine white/gold, ash grey, distortion purple/black, garden green | Mixed survivors and artificial-being families such as Jun and Sol, Jun keeping sanctuary (Warden Asha demoted one-scene, §24.10); farming in ruins and shared garden meals | Strongest corruption and rifts; corrupted Thalor killed at the storm-rift gate Ch.11, Vexara's use-then-discard refused; the entity acts through Aevon's corpse, Aevon's trapped consciousness anchoring it, creator reveal in the Ch.12 finale only | Distortions, last sanctuaries and final choice; personhood, Elyra and artificial beings are people, not weapons, prey or siblings | Cleansing and the finale let gardens spread through the ruins toward quiet ordinary life echoing the first meal; all species present and mixed is the norm, no exclusive territory |

**Capitals and settlements (delegated small-detail canon, Muse, 2026-12-26) — the Exodus ring around Threnos (Exodus core confirmed, Neonyne, 2026-12-26):** **West — Aldenmere**, ruined post-exodus capital (human-concentrated, never exclusive), no king, scavengers/church villages in outer districts, remnants/corruption inside; settlements **Briarford** (Sister Alba, first meal), **Millow** (farming, Tomas Reed local trade — demoted one-scene, §24.10), **Veywatch Post** (church scouts/Captain Vey). **South — Kharum Gathering**, no permanent capital, seasonal clan gathering around communal pots/story fires/hunt-law; **Thornpaw Camp** (Runa), **Slowriver Hollow** (Old Fen — demoted one-scene, §24.10), **Dustmarket** (Pip). **East — Karadun Forge-City**, dwarf terraced forge-city, guilds/lifts/fortress law, dragons negotiated at high gate, forges colder after Ashkar; **Emberstep** (Branka), **Liftgate** (Master Odo — demoted one-scene, §24.10), **Goldspine Roost** (Kaizhar). **North — Lirathen Archive-City**, elf archive-city on frozen lake, memory-keepers/healers of dead, black ice; **Palewood** (Letha), **Exile's Rest** (Soren — demoted), **Tidewatch Shore** (Mother Yara — demoted). **Center — Threnos**, ruined divine capital, Aevon corpse/entity anchor finale-gated, mixed survivors, ending memorial/garden not empire; **Garden Rows** (Jun/Sol), **Asha's Sanctuary** (Jun keeping sanctuary; Warden Asha demoted one-scene, §24.10), **Crater Market** (mixed scavengers/pilgrims). Exact map positions/routes remain open; concentrations never exclusive.


### Gods under Aevon, then separate ways — settled, not a decision

**Gods under Aevon, then separate ways (Neonyne, 2026-12-26):** The eight lesser gods once worked under Supreme God Aevon in one divine order centred on Threnos/Center, each with a domain/responsibility. After Aevon's sacrifice/death (body offered as trap, entity killed it, consciousness trapped anchoring entity), no successor held them together: they went their separate ways into regions, peoples and philosophies. Protector/Purist labels are post-Aevon philosophies, not unified blocs or chains of command; each god's stance toward Elyra is individual (Q29/Q31/Q32). Their separation parallels the mortal exodus from Center, regional capitals and wars: gods, peoples and blame myths diverged together, but associations are never exclusive ownership of a species/region. Church reconciliation: the church worships the whole pantheon because it preserves the old shared order and exodus sanctuary network, not because the gods still act as one; its protect/hunt/use split over Elyra (Q30) mirrors the gods' own fragmentation. Exact duties under Aevon, order/timing of each god's departure, and whether any tried to succeed Aevon remain open; do not early-confirm Aevon's trapped consciousness or Elyra's creator.

### Lore review fix-all — settled by delegation, not a decision

## Lore review fix-all (delegated by Neonyne, 2026-12-26 — "You fix these all")

Delegated canon/working outline. Supersedes conflicting earlier wording
below/above on these points; Neonyne's explicit Q1–Q34 decisions stand.
No building authorised by this section.

1. **Ch.3 naming is accusation, not confirmation.** Captain Vey/scouts
   accuse Elyra as "divine weapon/abomination" under orders; Elyra hears
   a claim from people hunting her and can doubt it. Maren privately
   confirms his suspicion for himself only and says nothing — deepening
   guilt. Creator/motive confirmed only in finale, told by Aevon.
2. **Selene/Corvin knowledge bounded.** Selene believes from fragmentary
   prophecy/records Elyra is humanity's hope and must confront the
   Supreme God; she does **not** know Aevon created her, motive, trapped
   consciousness, or entity nature. Her vow: never make a weapon of a
   person by laying destiny on her — she withholds interpretation/framing,
   never safety facts; cost is trust/political ground, answered for if
   Elyra names the silence. Corvin knows only partial records: a divine
   weapon able to kill gods exists and can be controlled/used; he does
   not know creator/motive/trapped consciousness. Three silent knowers
   differentiated: Maren (identity suspicion→private confirmation),
   Selene (prophecy belief), Corvin (control records).
3. **God deaths placed.** Exactly three lesser gods die + Aevon's corpse;
   no invented gods (eight-god/eight-element canon). **Morvain** corrupted
   #1, North Ch.7 Frozen Archive — seal stance played uncorrupted first,
   corruption exploits preservation-gone-wrong; kill = mercy, thaw follows.
   **Ashkar** normal god, East return Ch.10 Dragon's Terms — challenges Elyra openly at the high gate/Emberstep outskirts and refuses stand-down; people are endangered by the fight's heat and the corruption it draws, not by a chosen massacre — she kills him defending them (gdd §24.5); forges/hearths colder, fear.
   South Ch.5 keeps only Ashkar remnant/hunt-sign. **Thalor** corrupted
   #2, Center Ch.11 storm-rift gate — Ch.6 opportunistic help aiming
   Elyra at entity is the opening corruption uses. Seraphine, Sylune,
   Lirien, Bramok, Vexara survive; corrupting Vexara would blur
   Void ≠ corruption. Corruption exploits a stance, never creates/excuses it.
4. **Aevon timing (private canon, never stated before finale).** During
   Divine War, after gods unknowingly awakened entity and Aevon understood
   it, Aevon built Elyra alone/secretly before offering body as trap
   (Q28); no lesser god told. Sealed dormant, memory-partitioned
   (Aurelith/purpose behind major memories, skills behind resonance)
   beneath Western Awakening Battlefield sanctuary, low output so entity/
   gods never noticed. Wake keyed to corruption breaching West sanctuary
   network — trap failing — partly locked so waking would not flare; no
   custodian/instructions. Three deniable traces: outward-facing soldier
   ring Ch.1; sanctuary resonance lighting for her (Seraphine ambiguity);
   Maren text + Vey accusation Ch.3. **Corruption hard limits:** not
   element/Void/red-coral; full corruption irreversible, partial only
   slowed/stabilised/severed at cost (Maren permanent); cannot create/
   resurrect a person, mimicry always wrong; gods corrupted only via
   domain-misuse opening over time; attention finite/anchored, learns
   only what corruption/hosts observe; Elyra absorption capacity/cost,
   finale consumes crystal power; sanctuaries cleansable permanently,
   graves/scars remain.
5. **Voice cards core five** in `content/voice-cards-core.md` (Nia first,
   Elyra, Maren, Selene, Corvin): observable markers, fixed address
   (Nia "El" unique), accepted+rejected lines, stress crack, knowledge
   boundaries, blind test 20 lines. Text only, no voice acting.
6. **Side quests** in `content/side-quests-and-environment.md`: theme
   mirrors, reason+task+visible change, stable IDs, rewards
   crystal/knowledge/access/world only, no gear/branch endings.
   *(Labelled history: §23 originally set 3 per region (15); superseded
   by gdd §24.10 — **2 per region (10 total)**, 5 retired IDs listed
   there. Author from 10, not 15.)*
7. **Environmental briefs** same file: first area detailed layers/props
   who-why/subtraction/item descriptions/barks/codex authors + per-region
   briefs. Props without evidence brief are random — brief before greybox art.
8. **Entity beats + unstacking.** Arc I unnoticed (Ch.3 killer not sent
   by entity; first notice destabilisation Q24) → Arc II testing (presses
   allies/sanctuaries, counters spammed skills, sound-only mimicry,
   reaches Morvain/Thalor) → Arc III hunting person (Nia voice wrongly refused as Ch.8 ending
   beat → shape refused Ch.10, per §24.3 superseding §23's Ch.9–10, Thalor adapted weapon Ch.11, Aevon-mimic
   before real Aevon apology/freedom Ch.12). Moves: Selene contact Ch.6
   dead-drop; Aegis Bloom Ch.5 Sylune; Stormstep Ch.6 Thalor trial;
   records split Ch.7 fragment/Ch.9 confession; Maren return Ch.9 church
   chapter (presence Ch.1–4, letters/marginalia/missing page/unsent
   letter, herbal healer Ch.10–12+epilogue); Aurelith fragment/Eclipse/
   purpose-partial Ch.8 climax after Tidebound, grave visit + choosing
   the name Elyra again Ch.9 quiet prologue (§24.3 supersedes §23's
   grave-in-Ch.8); catastrophe spread Ch.10–11. Route/gating §24.8:
   North 7 → Inland Sea 8 → West grave + church lands 9 → East return 10
   only when Kaizhar's terms reopen the high pass closed to a god-killer
   after Morvain → Center 11–12; visible/explained, never invisible wall.
   Pip stays South, refuses being kept as Nia-debt, no naming/shield/death
   parallel. Artificial beings chain per region → Jun/Sol payoff, Q27
   human-built, not siblings. Skill ontology: elements built in by Aevon
   and locked; relic/remnant/memory/sanctuary is key not source, never a
   god granting power; each unlock resonates, that god notices (Dawnbrand
   Seraphine, Cinder Ashkar, Umbral Vexara, Aegis Sylune, Stoneheart
   Bramok, Stormstep Thalor, Frostveil/all notice Morvain death,
   Tidebound Lirien, Eclipse all+entity).
9. **Doc cleanup:** finale wording = protect world/free trapped Aevon (not
   "created to kill them/waited"); Arc II = breaking/scattering, not
   divine civil war blocs; final chapter title Eclipsia, not Ruinlight;
   artificial beings post-Exodus human-built (Q27) reconciles Threnos
   lines; Maren never "returns healthy".

**Chapter count decided (delegated): 12-chapter working outline**,
Arcs I 1–4 / II 5–8 / III 9–12, superseding 15-chapter outline as
working outline (still not hard canon; count free per Neonyne).
1 Ashes of the West; 2 Marble Ruin (Cinder succeeds); 3 What the Dead
Leave (Vey accusation, Severance, Nia dies end, entity notices);
4 Kingdom of Dust (Umbral, Pip refusal, Maren leaves); 5 Ember Remnant
(Aegis, Ashkar remnant, made to kill a god); 6 Fortresses of Stone
(Stoneheart, Stormstep, Selene dead-drop); 7 Frozen Archive (kill
corrupted Morvain, Frostveil); 8 Inland Sea/Eclipse Memory (Tidebound,
Aurelith fragment+Eclipse climax, purpose partial, creator withheld,
Nia-voice mimicry ending beat); 9 Hollow Choir (grave prologue/choosing
name Elyra again, Maren return/confession, Corvin boss, Selene power,
Seraphine recognition) — §24.3 supersedes §23 summary's grave-Ch.8/
voice-Ch.9;
10 Dragon's Terms (kill Ashkar defending people, Nia shape refused);
11 Capital of Ruin (kill corrupted Thalor, Vexara refused, free choice);
12 Corpse of God (Aevon-mimic refused, creator revealed by Aevon,
kill/free → absorb → lose powers, quiet epilogue; no journey-begins/
travelling-alone ending, §24.12). Older 15-chapter/Ch.13–15 references
(labelled history) map to this outline; finale is Ch.12; do not author
from old numbering.

## Story review fix-all 12 (delegated 2026-12-26)

Full text gdd-canon §24 (wins on conflict): 12-chapter sync done; Severance limit; Ch.8/9 unstacked; Nia's Briarford life/Alba aunt/Maren escort; Ashkar open challenge not massacre; Morvain world reaction + Seraphine Ch.9 recognition; Maren corruption = Corvin reliquary opened with healing hand; route/gating Ch.7→10; Elyra soup/table want; cast demotions + 10 side quests + compact voice cards; finale player verbs + absorption body cost; travelling-alone epilogue deleted.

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
publish/APK
explicit go each time. Outline decision: selective 1px dark-plum outline
wins (2px chunk grid rejected for outline; chunky clusters still allowed).
No-parry: Stoneheart/Frostveil are modifiers, not parry/perfect-dodge verbs.
