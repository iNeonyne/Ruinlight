# Eclipsia — Story Bible

**Eclipsia** (formerly **Ruinlight**, renamed 2026-12-26) is a fixed, authored story action RPG. **Chapter count is not a hard limit (Neonyne, 2026-12-26): Muse is free to change the chapter count/structure as the story needs; the 12-chapter/3-arc plan (Arcs I 1–4 / II 5–8 / III 9–12, delegated fix-all 2026-12-26) is the working outline, not locked canon.** Chapter numbers below refer to that working outline and may shift. This bible imports the narrative canon from `~/workspace/ruinlight-design/gdd-canon.md` (Q1–Q200, World Q1–Q50, Neonyne's later decisions, §22 working-canon proposals, §23 lore-review and §24 story-review delegated fix-alls). On any conflict, `gdd-canon.md` and Neonyne's latest explicit decisions win over this bible. World detail lives in the Lore & World Bible; mechanics in the Gameplay Spec.

## Canon labels

- **Confirmed:** explicitly established canon (Q / World-Q answers and Neonyne's later decisions).
- **Working-canon proposal:** user-authorised 2026-12-25 (§22). Chapter titles, chapter-by-chapter beats, gods/domains, exact skills/abilities and their chapter placement are proposals: author from them, mark them where the distinction matters, expect Neonyne may revise them. They are **not** original Q answers.
- **Unresolved:** do not invent. §20 assistant proposals not covered by the §22 authorisation remain **non-canon**.

Source-of-truth order: Neonyne's latest decisions → confirmed canon → working-canon proposals → suggestions → assumptions (avoid; list explicitly).

## Current production reality (implementation, not story)

- Unity + C#, POCO Android, touch + keyboard; isometric dimetric only for now, side camera parked outside demo/first-area scope — do not write side-camera story segments for the current slice.
- 120 FPS render + 60 Hz combat simulation. Current gate: Gate 1A (formerly Phase 1A), Chapter 1 *Ashes of the West* Western Awakening Battlefield slice, in two sub-gates: 1A-Greybox (playable proof, placeholder allowed if labelled) then 1A-Production (production art/audio, POCO verdict); C1 passes only at 1A-Production (doc 06).
- Agents-only development; Neonyne directs/decides/playtests; publishing only on explicit go. Repo `iNeonyne/Eclipsia`.
- Chapter 1 draft v2 (`~/workspace/ruinlight-design/content/chapter1-ashes-of-the-west-draft.md`) stays a draft (Neonyne, 2026-12-26): lore may change, it is not locked canon or final dialogue, and its dialogue must not be integrated into the demo yet — superseded as the dialogue source by `content/dialogue/chapter1.ink` (Ch.1 dialogue v1, authorised by Neonyne 2026-12-26, inklecate-compiled, blind voice test 17/20); later chapters' dialogue not yet authorised. Game format: `content/dialogue/GAME-FORMAT.md` (9 triggered scenes, <=100 chars/<=18 words per box line, choices <=3 acceptance verbs, validator `Eclipsia/Tools/validate_dialogue.py`); Ink runtime + placeholder dialogue box integrated in greybox 2026-12-26, first_meal/chapter1_close triggers defined but not fired until Alba interaction exists.

## Narrative rules

**Confirmed:**

- Main story is fixed and authored; **no player-choice branching storylines**.
- Optional exploration, bosses, dungeons, and discoveries add context outside the main story; they must not branch it or gate it.
- Tone: tragic, mysterious, hopeful, bittersweet.
- Themes: identity/purpose, humanity vs artificial life, sacrifice/redemption, consequences of divine conflict, freedom from intended purpose, hope after destruction, whether created beings can surpass their creators.
- Memories and world history reveal progressively. Major memories permanently unlock combat abilities; smaller memories reveal lore/personality. Memory sources: major boss fights, divine ruins, relics, story events.
- Chapter endings vary: major bosses, revelations, dramatic world changes, significant changes to Elyra.
- The story must preserve Elyra's eventual freedom to choose her own purpose — she kills the Supreme God to protect the world, not out of obedience.
- Death→last sanctuary is **gameplay only (Neonyne, 2026-12-26)**: no in-story explanation, and story/dialogue/cutscenes/character knowledge must never reference respawning or death-return. Characters do not know Elyra returns from death. (Progress kept/lost rules live in gameplay docs.)

## Mystery pacing — do not reveal early

Review dialogue, cutscenes, UI text, bestiary, item text, and environmental storytelling against this list:

- **Elyra's creator** — **the Supreme God** (**Confirmed, Neonyne 2026-12-26**), superseding earlier unknown-creator canon and the ban on presenting the Supreme God as creator. Elyra does not know this at the start. **Motive (Neonyne, 2026-12-26): to protect the world from the outside entity** — a contingency weapon able to kill gods, free the trapped Supreme God, and absorb corruption. **Reveal (Neonyne, 2026-12-26): Elyra learns the Supreme God created her only in the finale (Ch.12), told by the Supreme God themselves; earlier hints are allowed, but no confirmation before then (Neonyne, 2026-12-26).** **Concealment is private canon (gdd §23.4):** Aevon built Elyra alone/secretly during the Divine War, before offering their body as trap, told no lesser god, and sealed her dormant/memory-partitioned beneath the Western Awakening Battlefield sanctuary at low output; wake was keyed to corruption breaching the West sanctuary network. Authors know this; it is never stated to Elyra/player before the finale.
- **Her purpose (finale wording, gdd §23.9)** — protect the world from the outside entity, free the trapped Aevon, and absorb corruption; designed able to kill beings that normally cannot die. Not created simply to kill the Supreme God. Working outline caps the revelation at “made to kill a god” (Ch.5), purpose only partial at the Ch.8 Eclipse memory, free choice Ch.11, creator/motive confirmed only Ch.12 (gdd §24.3). Creator = Supreme God, motive = protect the world from the outside entity (2026-12-26); Elyra learns the Supreme God created her only in the finale (Ch.12), told by the Supreme God themselves; earlier hints are allowed, but no confirmation before then (Neonyne, 2026-12-26).
- **The battlefield's true history** — unknown at first, revealed gradually.
- **The full Divine War history/chronology** — revealed across Arc 2–3, never dumped early.
- **What the Supreme God knows** — including concealing Elyra from gods and entity, and why: private canon for authors (gdd §23.4), withheld from Elyra/player until Aevon tells her in Ch.12; only deniable traces before (soldier ring Ch.1, sanctuary resonance, Maren text + Vey accusation Ch.3).
- **The Outside entity's origin and corruption's true cause** — corruption predates the Divine War, came from outside, gods unknowingly awakened it; Maren's records trace only his road to Corvin's reliquary trap (Ch.6 unsent letter, Ch.7 missing page, Ch.9 return/confession; gdd §23.8/§24.7) — they never reveal creator, motive, trapped consciousness, or entity nature. Settled 2026-12-26: it is an intelligent predator, not mindless, wanting to consume/overwrite the world and make it part of itself; why Elyra offends it settled Q25 A+C (god-killing/freeing Aevon + person not prey), hidden from Elyra early; first-notice timing settled Q24 (Neonyne, 2026-12-26): it first notices Elyra when Nia dies at the end of Ch.3 and her crystals destabilise — not to be revealed to Elyra early.

Corruption guardrails hold in every chapter: not an element, Void distinct from it, full corruption irreversible, early corruption only slowed/stabilized (severed/cleansed at terrible cost per working proposal), Elyra's crystal absorption always at terrible cost.

## Knowledge tiers — who may know what (organised from gdd §23.1–§23.4, §24.3; no new canon)

| Tier | Who | May know / believe | Must not know or confirm early |
|---|---|---|---|
| Private canon (authors only) | Authors; Aevon | Creator, motive, concealment/sealing, trapped consciousness, entity nature (gdd §23.4) | Never stated to Elyra/player before the Ch.12 finale, told by Aevon |
| Elyra / player | Elyra, player | Hints and deniable traces only; purpose capped: "made to kill a god" Ch.5, partial Ch.8, free choice Ch.11 (gdd §24.3). Player may notice Seraphine's clues before Elyra; Elyra alone recognises them Ch.9 | Creator/motive, trapped consciousness, full Divine War truth — confirmed only Ch.12 |
| Suspicion | Maren | Suspects from forbidden texts she is the ultimate divine weapon; Ch.3 privately confirms his suspicion for himself only and says nothing (gdd §23.1) | Creator, motive, or the accusation's truth; never certain before Ch.3, never a liar about knowing |
| Prophecy belief | Selene | Believes from fragmentary prophecy/records Elyra is humanity's hope and must confront the Supreme God; withholds interpretation/framing, never safety facts (gdd §23.2) | Aevon created her, motive, trapped consciousness, entity nature |
| Partial records | Corvin | A god-killing divine weapon exists and can be controlled/used (gdd §23.2) | Creator, motive, trapped consciousness, entity nature; his agenda is secret, not doctrine |
| Orders / accusation | Captain Vey and scouts | Accuse Elyra as divine weapon/abomination under orders in Ch.3 — a claim she can doubt (gdd §23.1) | Any confirmation of creator/motive; do not grant them private-canon knowledge |
| Lesser gods | Seraphine, Sylune, Lirien, Bramok, Ashkar, Thalor, Morvain, Vexara | Individual stances toward Elyra (Q29/Q31/Q32); each notices her unlock resonance (gdd §23.8); Seraphine protects secretly, form/motive open | No lesser god was told of her creation/concealment (gdd §23.4); never infer stance from Protector/Purist label |
| Entity | Outside entity (unnamed) | Intelligent predator; first notices Elyra at Nia's death end of Ch.3 (Q24); learns only what corruption/hosts observe (gdd §23.4) | Did not send Ashwing (gdd §25.8); mimicry is always wrong, never resurrection |
| Public / regional cast | Alba, regional cast, ordinary people | Local life, blame myths (believed, never true, gdd §7.2.1), church interpretations of Elyra | Creator/motive/trapped consciousness; no character references death-respawn (gameplay only) |

Where a character's knowledge is not specified above, do not grant them
private-canon knowledge to fill a scene; that would be new canon.

## Protagonist arc — Elyra

**Confirmed:** Android girl, wakes on the ancient battlefield among thousands of soldiers' remains, no memories, created by the Supreme God (2026-12-26; she does not know it) to protect the world from the outside entity, free the trapped Aevon, and absorb corruption; designed able to kill beings that normally cannot die. Crystal shards are part of her body (split/recombine/reshape; auto-transform per skill; no manual switching; fixed skill elements); system begins damaged/partly locked; repair via dedicated energy; severe damage visible on her body; critical health makes her more aggressive/desperate. Ultimate reveals her original divine-weapon design — terrifying, unstable, armour transformed — with balanced, never-punishing self-damage (never below 1 HP).

**Confirmed name arc:** Begins nameless. The young girl gives her a temporary soft, human name. She later discovers her original name through memories and chooses to keep the girl's name as a tribute — through the ending and epilogue.

- **Decided 2026-12-26:** girl names her **Elyra** (replacing working name Mira).
- **Confirmed names (Neonyne, 2026-12-26):** girl **Nia**; healer **Maren Holt**; Supreme God **Aevon**. **Working-canon proposal:** original name **Aurelith**, name fragment recovered at the Ch.8 Eclipse memory; Elyra chooses the name Elyra again herself at the Ch.9 grave prologue (gdd §24.3).
- **Naming staging settled (gdd §25.7); Ch.1 dialogue drafted** in `content/dialogue/chapter1.ink` v1 (Neonyne, 2026-12-26) — implementation uses those lines/IDs, does not invent wording.

**Confirmed personality:** Start — cold, reserved, little understanding of emotions, distant, instinctively protective. End — still quiet/reserved, more expressive, more emotionally human, understands relationships and loss, chooses her own purpose over her programming. Appearance (latest approved production v3, gdd §26): short white bob, half-lidded red eyes, flat mouth, pale porcelain skin, muted antique-gold halo/ear/belt accents, black segmented armour dress with gunmetal/silver trim, purple lining only, red eyes/gems only, mechanical gloves/legs, and separate white floating crystal shards. The Option A porcelain-mourner/twin-tail design is superseded history; per-character consistency is a hard rule. **Body / ordinary life (Neonyne, 2026-12-26):** Elyra can eat, drink, and rest, and she learns to enjoy food and rest as part of becoming a person — not merely as optional functions or bodily needs (Neonyne, 2026-12-26).

**Confirmed grief arc (girl's death):** Initially Elyra understands the physical event, not its emotional significance; her crystals destabilize and attack nearby; she carries the girl's body; the healer helps her. Over time she processes grief through memories and relationships, learns emotions, periodically visits the girl's grave, and eventually accepts the death while preserving the memory. The successor knows of the sacrifice and never raises it unless Elyra does.

## Supporting cast

**Cast expansion (delegated decision, 2026-12-26):** Neonyne asked for more characters and delegated the choice ("You decide for me"). Target cast size was **25–35 named characters** (core + gods + 2–3 per region + recurring figures), added region by region — **superseded in scope by gdd §24.10:** speaking production cast is core five + Alba, Vey, Runa, Pip, Branka, Kaizhar, Letha, Jun/Sol (+ gods as shrine/voice beats); Tomas, Old Fen, Master Odo, Soren, Mother Yara and Warden Asha are demoted to local one-scene figures (names/lore retained, no recurring arc, no separate art batch; merged functions Odo→Branka's guild, Yara→Lirien shrine, Asha→Jun's sanctuary keeping, Fen→Runa's clan memory, Soren→Letha's archive, Tomas→Millow local trade). **West cast added:** **Tomas Reed** (demoted, §24.10), a funny cowardly scavenger and local merchant who sells relics/maps; **Sister Alba**, a warm village priestess of Seraphine (not church-political) who gives Elyra her first meal; and **Captain Vey**, a church scout hunting Elyra in Chapter 3 who is not evil, follows orders, and later doubts. No art/build for these characters yet (Framework V2 building authorised; art via identity-sheet gate).

**Remaining cast (delegated surprise, Neonyne 2026-12-26: "You make all the character spice me"):** Muse creates the rest. **South:** **Runa**, wolf beastfolk huntress, blunt, teaches Elyra grief is not weakness; **Old Fen** (demoted, §24.10), tortoise beastfolk storyteller; clan-memory function merged into Runa; **Pip**, fox beastfolk kid thief who steals Elyra's food and refuses to be kept as Nia-debt (no naming/shield/death parallel; stays South, gdd §23.8/§24). **East:** **Branka**, dwarf smith who repairs Elyra's crystals/tools (craft care, not gear); **Kaizhar**, young dragon of split allegiance; **Master Odo** (demoted, §24.10), dwarf engineer; function merged into Branka's guild. **North:** **Letha**, elf scholar and healer/guide of the dead; **Soren** (demoted, §24.10), elf exile archer, archive function merged into Letha; **Mother Yara** (demoted, §24.10), human tide-guide, function merged into the Lirien shrine — a minority presence proving North is not elves-only. **Center:** **Jun**, artificial-being farmer and family head; **Sol**, artificial child (free people, not Elyra's siblings); **Warden Asha** (demoted, §24.10), mixed survivor; sanctuary keeping merged into Jun. **Church names settled by delegation:** successor **Selene**, previous leader **Father Corvin**. The outside entity has **no name**. Species concentrations remain real but never exclusive. Total named cast ≈30 on paper, but production speaking cast is the §24.10 list above (demoted six are one-scene local figures). Side quests are **2 per region (10 total)**, cut from 3 per region (15) by §24.10. No art/build yet (Framework V2 building authorised; art via identity-sheet gate).



### Nia — the young girl

**Confirmed:** Brave, stubborn Briarford girl — Sister Alba is her aunt/guardian (her mother, Alba's sister, is dead), Maren her late mother's friend escorting her home from a Millow herb run when they find Elyra (gdd §24.4) — who gives Elyra the temporary name, travels with her early, has a place at Alba's table and in the village (one ordinary-life scene Ch.1–2 required; Alba and Briarford grieve her too, grave at Briarford), and **dies at the end of Ch.3 shielding Elyra from Ashwing, a corrupted grave-wyvern (not a true dragon), because Elyra has not regained all her power yet (Neonyne Q23, 2026-12-26; §25.8)**. **Confirmed name (Neonyne, 2026-12-26): Nia**. **Decided 2026-12-26 (Neonyne delegated — "You decide for me"; Muse decided): sacrifice ends Chapter 3**, superseding the earlier Chapter 2 working outline — Ch.1 naming/ordinary life, Ch.2 Cinder Halo protection succeeds, Ch.3 church scouts/Maren suspicion pressure and more shared life before the loss. Grave established after her death. Mechanism settled (Neonyne, 2026-12-26; limit gdd §24.2; staging §25.8): she shields Elyra from **Ashwing, a corrupted grave-wyvern** (Q23; not a true dragon) at dusk at Briarford's edge, drawn by the sanctuary-pool severing's crystal flare — consequence, not entity direction. Elyra chooses Nia over pursuit; Maren/villagers drive Ashwing off with bell and fire; it survives scarred as an optional Ch.9-return boss, never gating. Elyra tries and cannot save her — Cinder Halo's Ch.2 success was a brief, local, anticipated shield and her capped output cannot sustain it at that scale (crystals crack; Maren stops her hand), and Corruption Severance, shown Ch.3 on the sanctuary pool, severs only slow/anchored corruption in places/objects/remnants, channelled at crystal cost — it cannot purge fast corruption in a living body/lethal wound without severing living tissue. The limit is the world's, not her failure of love. Ashwing was not sent by the entity. Story/characters never reference gameplay respawning (meta constraint only). Naming staging settled §25.7 (above).

### Maren Holt — travelling healer

**Maren is a man (he/him) (Neonyne correction, 2026-12-26).** Existing Maren sprite/portrait assets may need a visual redo to read male — flagged, not regenerated (Framework V2 building authorised; art via identity-sheet gate).

**Confirmed:** Recognizes the crystal system's divine connection. **Maren only suspects Elyra's identity (Neonyne, 2026-12-26)** from forbidden religious texts describing an ultimate divine weapon — he is not certain and does not lie about knowing. **Ch.3 is accusation, not confirmation (gdd §23.1):** Captain Vey/scouts accuse Elyra as “divine weapon/abomination” under orders — a claim from people hunting her that she can doubt; Maren privately confirms his suspicion for himself only and says nothing, deepening his guilt. Creator/motive are confirmed only in the finale, told by Aevon. Texts are preserved under ancient temples, by secret religious orders, in scattered forbidden libraries, and through the healer's family for generations. The healer's mission connects to divine ruins; he studies ancient texts to restore the world; he discovers corruption is worse than expected. After Nia's death he leaves (Ch.4) to chase proof in the records — seed of his corruption (gdd §24.7): Ch.6 unsent letter and Ch.7 missing page trace him to a sealed Corvin reliquary holding a corrupted crystal fragment, which he opens with his healing hand; partial corruption takes that arm/hand and his healing magic (Corvin owns the trap, Maren owns the choice, guilt owns the silence). He returns **partially corrupted** in Ch.9 and confesses; the records reveal only the reliquary trap and his choice (Ch.7 missing page / Ch.9 confession), never creator/motive/entity nature. He is present Ch.1–4, then letters/marginalia/missing page/unsent letter, then herbal healer Ch.10–12 + epilogue; never “returns healthy”. Partial/early corruption being survivable never weakens full-corruption irreversibility. **Maren lives (Neonyne, 2026-12-26):** his partial corruption leaves a permanent visible cost — **a corrupted arm/hand and the loss of his healing magic; he starts learning healing via plants/herbal medicine** — and he is present in the epilogue. The cost stays visible/permanent so partial corruption never reads as a cure or loophole in full-corruption irreversibility. Future post-corruption Maren sprite variant flagged; no art/build now. **Confirmed name (Neonyne, 2026-12-26): Maren Holt. Working outline (gdd §22.6/§23–§24):** suspicion pressure and Vey's accusation Ch.3 (Maren privately confirms, says nothing); leaves to chase the records Ch.4; unsent letter arrives Ch.6; missing page found Ch.7; returns partially corrupted and confesses Ch.9. Pronouns settled: he/him (Neonyne, 2026-12-26); family detail beyond canon: do not invent as confirmed.

### The religious organization

**Confirmed:** Church grown from the Exodus roads' sanctuary-/waystation-keepers, later centralized under a supreme religious leader, local shrines/priests still serving villages; it never owned the ring capitals. **Doctrine (Neonyne, 2026-12-26): worships all gods as a pantheon** — not Supreme-God-only, and humanity replacing the gods is not official doctrine. Members interpret Elyra as holy weapon, abomination, research/capture subject, or key to restoring the world — the church is internally divided, never monolithic. **Story Q30 (delegated, Muse decision, 2026-12-26): the church is split three ways over Elyra — **protect** her (Selene's circle), **hunt** her (the scouts, including Captain Vey, following orders), and **use** her (Father Corvin's loyalists, pursuing his secret divine-power/human-control agenda). Official doctrine remains pantheon worship of all gods — Protectors and Purists alike are within the pantheon; the split is over Elyra, and Corvin's agenda is secret/personal, not doctrine. The church is never monolithic.**

**Previous leader — Confirmed:** Believes the gods were flawed and their mistakes destroyed the world; wants to harness divine power to restore the world under human control. Secretly a human artificially enhanced with divine power; identity hidden from the church; fears her; tries to capture/control her. **Knowledge bounded (gdd §23.2):** Corvin knows only partial records — a divine weapon able to kill gods exists and can be controlled/used; he does **not** know Aevon created her, the motive, the trapped consciousness, or the entity's nature. Defeated by Elyra in a major multi-phase boss fight, enhancements progressively revealed then burned out; **he lives** (gdd §25.5, supersedes older killed line): Selene strips his office, opens his records, confines him to guarded waystation service. Vey refuses his final hunt order and becomes a road-warden (§25.6). **Working outline:** Ch.9, *The Hollow Choir* (West grave prologue → church lands), church stronghold; Selene takes power after. **Name settled by delegation (2026-12-26): Father Corvin.**

**Successor — Confirmed:** Woman in her 30s named **Selene** (delegated 2026-12-26). Calm, intelligent, diplomatic, elegant; traditional church robes/refined clothing with subtle religious symbols. Close friends with the previous leader but opposed their methods; secretly sabotaged their experiments; suspected, never proven. Secretly supports Elyra. **Knowledge bounded (gdd §23.2):** Selene believes from fragmentary prophecy/records that Elyra is humanity's hope and must confront the Supreme God; she does **not** know Aevon created her, the motive, the trapped consciousness, or the entity's nature. Her vow: never make a weapon of a person by laying destiny on her — she withholds interpretation/framing, **never safety facts**; the cost is trust/political ground, answered for if Elyra names the silence. **Never directly tells her** she must kill the Supreme God — Elyra discovers the truth herself. Remains in power through the ending. Relationship: **warm older-sister ally (Neonyne, 2026-12-26) — genuinely protective of Elyra as a person, not merely political or because Elyra is useful.** Differentiate from Maren (intimate, fallible, guilty): the successor is warm, steady, and protective without using her. Treats Elyra as an equal, genuine affection, protective older-sister bond, sometimes teases her; Elyra is confused by jokes and takes them literally; knows of Nia's sacrifice, never raises it unless Elyra does. **Working outline:** secret contact by dead-drop Ch.6; takes power Ch.9 after Corvin; remains ally through ending.

### Gods under Aevon, then scattered; Supreme God; entity (story roles)

**Confirmed:** Divine civilization — Supreme God Aevon above eight lesser gods with domains in one shared Threnos order. Divine War: that order breaking/scattering over humanity/mortal civilization (not Protector/Purist civil-war blocs; gdd §23.9). **Protector** belief — mortals deserve survival, independent development, self-determination. **Purist** belief — humanity flawed/dangerous, mortal civilization unworthy of continuation, actions believed justified. Neither purely good or evil; every god believed their course justified. **Confirmed Story Q29 (Neonyne, 2026-12-26):** gods split individually regarding Elyra, not as Protector/Purist blocs; Protector/Purist labels may remain as philosophies, but each god has their own stance toward her. **Confirmed Story Q31 (Neonyne, 2026-12-26): Seraphine protects Elyra secretly — not openly;** sanctuary-light clues the player can notice (Ch.5) pay off when Elyra alone recognises the protection in Ch.9 (gdd §24.6); exact form/motive remain open, and it never confirms creator/motive. Species — who had lived together in Threnos — fought for gods or rebelled; post-war came the Exodus, ring capitals, and mortal wars (collapse of settlements, near-extinction for some; some species fully consumed by corruption and disappeared).

**One order, then scattering (Neonyne, 2026-12-26).** The eight lesser
gods once worked **under Aevon in one divine order centred on
Threnos/Center**, domains held as responsibilities in that shared order,
and the peoples they created/shaped lived together there (artificial
beings later, Story Q27). The Divine War was that order breaking over
humanity/mortal civilization as corruption was unknowingly awakened;
Protector/Purist name the beliefs that divided them, labels hardening
after Aevon fell — **post-Aevon philosophies, never unified blocs or
chains of command**, neither purely good or evil. After Aevon's sacrifice
(Q28) no successor held them together: they went their separate ways,
roughly paralleling the mortal Exodus (Seraphine West, Sylune South,
Bramok/Ashkar East, Lirien North/shore, Morvain North, Thalor unseated,
Vexara ruins/endings), but association is never ownership of a region,
capital, or species, and stances toward Elyra stay individual
(Q29/Q31/Q32). Pantheon worship preserves the old shared order's memory,
not a present divine unity; the church's protect/hunt/use split (Q30)
mirrors the scattering. Exact duties under Aevon, departure order/timing,
and any succession attempt are **Unresolved**; never early-confirm
Aevon's trapped consciousness or Elyra's creator. Reveal this
progressively — shared Threnos first as ordinary-life traces, scattering
and blame myths region by region, full chronology late.

**Confirmed Supreme God:** **Dead, consciousness trapped in their corpse** (**Neonyne, 2026-12-26**); the outside entity controls the corpse and the trapped consciousness anchors it there, so Elyra's final kill frees them and removes the anchor. Cannot normally intervene. Sacrificed power to preserve the world from collapse (this did **not** cause original corruption), regrets the gods' destruction, believes humanity should surpass the gods, knew of Elyra's hidden capability and concealed her from other gods (who might control/weaponize her) and the entity (which might discover her). **Confirmed name (Neonyne, 2026-12-26): Aevon. Working proposal:** domain of continuance itself. Creator of Elyra (2026-12-26). **Confirmed Q28 (Neonyne A+B, 2026-12-26):** Aevon offered/sacrificed their body as a trap/anchor; the entity killed the body taking the bait, and Aevon's consciousness remained trapped in the corpse anchoring it. **Concealment/creation timing is private canon (gdd §23.4):** built alone/secretly during the Divine War before Aevon offered their body as trap (Q28), sealed dormant beneath the Western sanctuary, no lesser god told — never stated before the finale.

**Lesser gods (names confirmed delegated Q26, 2026-12-26; domains/philosophy labels working):** Protector-labelled Seraphine (Radiance/humans), Sylune (Verdance/beastfolk), Lirien (Tide/no single species, healers/guides of dead), Bramok (Stone/dwarves, reluctant); Purist-labelled Ashkar (Ember/dragons, allegiance split), Thalor (Storm/no single species, freedom not cruelty), Morvain (Frost/elves), Vexara (Void/no species; artificial beings built later by ancient humans (Story Q27), not by any god). Association only — no exclusive territories, allegiances, or capital ownership; the scattered gods do not rule the ring.

**Confirmed Outside entity/corruption:** Pre-Divine-War, outside origin, gods unknowingly awakened it; **intelligent predator, not mindless (Neonyne, 2026-12-26) — it hunts, learns, and can notice Elyra**; **goal (Neonyne, 2026-12-26): consume/overwrite the world and make it part of itself**, transforming it into its dimension; manifests as invisible corruption, rifts, distorted geography, monstrous transformations, reality-breaking phenomena. Elyra's crystals absorb/destroy it at terrible cost and recognize it as ancient enemy; her body reacts violently; it considers her something that should never have existed. **It first notices her when Nia dies at the end of Chapter 3 and her crystals destabilise (Neonyne Q24, 2026-12-26).** It merges/consumes/transforms the Supreme God's corpse, traps the Supreme God's consciousness in the corpse as its anchor, and briefly manifests near the end as constantly changing eyes/limbs/unnatural shapes. Origin/identity and post-ending return **Unresolved**; why it hunts her settled Q25 A+C: she can kill gods/free Aevon and she is a person, not prey (pushed back beyond reality, not necessarily destroyed; warning it may return).

## Region identities

**Delegated small-detail canon (2026-12-26):** Neonyne approved Muse handling small details; the region identities below are settled detail to author/build from. Species concentrations are real but never exclusive — Exodus settlement patterns around the ring, not original exclusive homelands (see The Exodus in the story below). Capital/settlement names are settled (capitals list at the end of this document); exact map positions and route layouts remain open (see `07_DECISIONS_NEEDED.md`).

| Region | Biome & palette | Culture & food | Corruption & god(s) | Gameplay & theme | Visible change & minorities |
|---|---|---|---|---|---|
| **West** | Coast, plains, white-marble battlefield and ruined kingdom; warm cracked stone, gold shrine, navy/red banners, reclaiming green, purple corruption pools distinct from Elyra's white crystals | Human villages and scavengers; ordinary hospitality and shared meals, bread and soup, Sister Alba's first meal for Elyra | Corruption pockets in battlefield and sanctuary; Seraphine (Radiance) protects Elyra secretly, leaving sanctuary-light clues, never openly; Elyra alone recognises it Ch.9, form/motive open | Awakening, sanctuary, Dawnbrand resonance (Ch.1), Cinder Halo protecting Nia (Ch.2, succeeds), Vey accusation + Severance limit + Nia's death (Ch.3), grave return (Ch.9 prologue); grief begins inside ordinary life | Cleansing brings grass, safer villages and a tended grave; rooted beastfolk, elf and artificial families present alongside travellers/scavengers, never humans-only |
| **South** | Dry badlands and warm forest with springs; ochre/amber dust, deep-green canopy, clear spring water | Beastfolk communities, hunts, songs and communal fires; grilled food and fruit, food shared and stolen in play | Corruption taints springs, early corruption stabilised never reversed; Sylune (Verdance) is neutral-life and helps only if Elyra protects the living, with Ashkar remnant/hunt-sign only (Ch.5; Ashkar himself is Ch.10 East) | Umbral Lance (Ch.4) and Aegis Bloom (Ch.5, Sylune), hunting/tracking country; grief as strength, Runa teaching grief is not weakness | Cleansed springs run clear and forest regrows, mourning carried in song; rooted human, dwarf, elf and artificial minorities present, never beastfolk-only |
| **East** | Vast mountains, deep valleys, fortresses and mines; slate and iron, forge orange, pale peaks | Dwarf engineers/smiths and hidden dragons; craft as care, oaths and endurance tests; dense stews and preserved forge meals | Corruption in deep mines and fortress roots; Bramok (Stone) tests Elyra's worth and respects endurance, Ashkar (Ember) hunts her as an abomination, dragons split | Stoneheart Guard (Ch.6) and Stormstep (Ch.6, Thalor's trial — the opening corruption later uses), fortress and dragon negotiation; East high pass closed to a god-killer after Morvain (Ch.7) until Kaizhar's dragon terms reopen it (Ch.10) — visible, explained gating, never an invisible wall; endurance and earned worth | After Ashkar is killed Ch.10 (open challenge at the high gate/Emberstep outskirts, refusing stand-down; people endangered by fight heat/corruption drawn, not a chosen massacre) defending people, Ember warmth/protection is lost, hearths and forges run colder and people fear Elyra; rooted human, elf, beastfolk and artificial minorities present, never dwarves-only; dragons' Eastern concentration the exception |
| **North** | Ancient forest, snowy valleys and inland-sea shore; dark pine, snow white, ice/tide blue, archive stone | Elf scholars, healers and guides of the dead; memory-keeping; hot broth, tea and preserved berries | Corruption held in frost and stasis, Morvain's (Frost) preservation gone wrong and wanting Elyra frozen/sealed — corrupted Morvain killed Ch.7 (mercy); Lirien (Tide) is a sympathetic grief/memory ally | Frostveil (Ch.7), Tidebound Recall + Eclipse Requiem climax (Ch.8, Inland Sea shore), frozen archive and Tide shrine; memory, keeping versus releasing | Morvain's death thaws the North and hardens church hunt orders, splits elves gratitude/fear, and makes other gods notice her unlocks (Ch.7 world reaction); loosened stasis and cleansing bring melt, running rivers and thawing places/memories, not instant spring; Mother Yara (demoted one-scene, §24.10) the human tide-guide and dwarf, beastfolk and artificial communities present, never elves-only |
| **Center** | Ruined divine capital, craters, dead forest and corrupted wilderness; broken divine white/gold, ash grey, distortion purple/black, garden green | Mixed survivors and artificial-being families such as Jun and Sol, Jun keeping sanctuary (Warden Asha demoted one-scene, §24.10); farming in ruins and shared garden meals | Strongest corruption and rifts; corrupted Thalor killed at the storm-rift gate Ch.11, Vexara's use-then-discard refused; the entity acts through Aevon's corpse, Aevon's trapped consciousness anchoring it, creator reveal in the Ch.12 finale only | Distortions, last sanctuaries and final choice; personhood, Elyra and artificial beings are people, not weapons, prey or siblings | Cleansing and the finale let gardens spread through the ruins toward quiet ordinary life echoing the first meal; all species present and mixed is the norm, no exclusive territory |

## The Exodus in the story (Neonyne, 2026-12-26)

**Confirmed core:** the mortal races once lived **together in the Center,
in and around Threnos**; after **Aevon's sacrifice** they **fled outward
and built new capitals**; then they **warred over land, resources, blame,
and the gods**. Small details here are delegated small-detail canon
(Muse, 2026-12-26), consistent with the Lore & World Bible; exact Exodus
dates, leaders, route order, and named wars remain open.

**What Elyra walks through.** Her route — West Ch.1–3 → South Ch.4–5 → East Ch.6 → North Ch.7 → Inland Sea shore Ch.8 → West grave + church lands Ch.9 (church lands on the old exodus road between North and East; East high pass closed to a god-killer after Morvain until Kaizhar's terms reopen it Ch.10) → East return Ch.10 → Center Ch.11–12 (macro West → South → East → North → Center; Ch.9–10 a return leg through unlocked lands, gated in-world, never invisible walls) — is a journey **around the Exodus ring and back to its origin**:
Aldenmere (ruined human capital), Kharum Gathering (beastfolk seasonal
gathering, no permanent capital), Karadun Forge-City (dwarves, dragons
negotiated at the high gate), Lirathen Archive-City (elves), and finally
Threnos itself. Each capital was founded for a reason she can read in the
place: humans chose western plains, coast, farmland, and marble, and
built a classical echo of Threnos; beastfolk chose southern warm forest,
springs, and hunting grounds and refused a throne-city; dwarves chose
eastern defensible valleys, ore, and stone, with dragons on the hidden
peaks above (the concentration exception); elves chose northern forest,
lakes, and quiet, and carried the records out. The old shared roads and
bridges between them — four spokes from Threnos and a ring road, once
kept in common with sanctuaries along them — are now broken, corrupted,
tolled, or guarded, and travelling them is travelling the flight in
reverse.

**How it is revealed.** Progressively, never as an early history dump, and
never confirming Elyra's creator before the finale: a western battlefield
whose dead were ring peoples fighting over land and relics; Runa's clan memory of Divine War and Exodus songs in the South (Old Fen demoted one-scene, §24.10); Karadun's guild memory of
closed passes and dragon terms; Lirathen's archive, the ring's longest
record of shared Threnos life; church waystation records and Selene's
pantheon keeping of the shared memory. Each region tells the Exodus with
its own **blame myth** (gdd §7.2.1) — in the West, elves sealed the North
and hoarded knowledge; in the North, humans provoked the gods; Southern
songs say dwarves closed the mountain gates; eastern guild histories say
beastfolk burned the shared stores and dragons abandoned the passes;
artificial beings scapegoated in several regions; church histories blame
the gods' pride in general. The myths are
believed and used (Corvin's loyalists exploit them; Captain Vey's orders
grow from them), but they are **not truth**: corruption predates the
Divine War, the gods unknowingly awakened it, and no mortal race caused
it. War causes Elyra meets in the present still rhyme with the old ones —
land, springs and ore and timber and ports, relic-looting, bridge and
road control, blame, and loyalty or anger toward the gods — while mixed
families and rooted minorities in every region quietly disprove every
myth: the races began together, split along shared roads, and never
actually separated. No character must believe their own people's myth,
and no myth is a species trait.

**Church and ending.** The church grew from the sanctuary- and
waystation-keepers of the Exodus roads; pantheon worship preserves the
shared Threnos memory, and its keepers long held roads, bridges, and
sanctuaries neutral and mediated between capitals — the role the
protect/hunt/use split over Elyra betrays. The ending is a **return, not
a restoration**: people come back to Threnos to keep a memorial and
garden (Garden Rows), mixed families living in the ruins, roads and
bridges repaired, outer capitals remaining, and **no single race
claiming the Center** and no empire rebuilt. Elyra's quiet life helping
people echoes both her first meal with Sister Alba and the shared
ordinary life Threnos once had — personhood and choice, not a throne.

## Three-arc structure and chapter outline

**12-chapter working outline (delegated fix-all 2026-12-26, gdd §23–§24;
count still not hard canon). Arcs I 1–4 / II 5–8 / III 9–12.**
Route: West Ch.1–3 → South Ch.4–5 → East Ch.6 → North Ch.7 → Inland
Sea shore Ch.8 → West grave + church lands Ch.9 (church lands lie on the
old exodus road between North and East; the East high pass is closed to
a god-killer after Morvain until Kaizhar's dragon terms reopen it Ch.10)
→ East return Ch.10 → Center Ch.11–12. Macro order West → South → East →
North → Center; Ch.9–10 are a return leg through unlocked lands, gated
in-world as above, never invisible walls.

1. **Ashes of the West** (West) — Elyra wakes; Nia (Briarford girl
   returning from a Millow herb run; Sister Alba is her aunt/guardian,
   Maren her late mother's friend escorting her home) names her; first
   sanctuary; Dawnbrand via resonance; remnant boss. First meal at
   Alba's table; Elyra keeps the soup recipe — her ordinary want begins.
2. **The Marble Ruin** (West) — Aldenmere/villages; boss the
   Gate-Widow of Aldenmere (§25.1, laid down as grave marker, not
   looted); Cinder Halo unlocks protecting Nia from falling
   masonry and **succeeds** (brief, local, anticipated shield);
   ordinary shared life; Nia's place in Briarford shown, not told.
3. **What the Dead Leave** (West) — Vey's scouts **accuse** Elyra as
   divine weapon/abomination (claim she can doubt; Maren privately
   confirms, says nothing). Corruption Severance learned on a corrupted
   sanctuary pool, with its limit shown: slow/anchored corruption in
   places/objects only, channelled, never a fast lethal wound in a
   living body. Nia shields Elyra from the corrupted dragon-like
   monster and dies end of chapter because Elyra's incomplete output
   cannot sustain Cinder at that scale and Severance cannot purge the
   wound; crystals destabilise; entity first notices her (Q24). Alba
   grieves her too; grave at Briarford.
4. **Kingdom of Dust** (South) — grief carried south; boss the
   Thornmother (§25.2: Umbral Lance severs her corruption tethers,
   she lives scarred and freed); Pip refuses to be kept as
   Nia-debt; Maren leaves to chase the records (seed of his
   corruption, §24.7); Elyra tries Alba's soup with South
   ingredients and fails kindly.
5. **The Ember Remnant** (South) — corrupted Ashkar hunt-standard
   remnant only (§25.10), never Ashkar; Aegis Bloom (Sylune);
   revelation capped at "made to kill a god" from the remnant's
   hunt-brand fragment; Seraphine clue: a second sanctuary lights
   before she reaches it.
6. **Fortresses of Stone** (East) — boss the Drowned
   Counterweight (§25.3): Stoneheart Guard holding the lift
   platform, then Stormstep crossing the rift-wind gallery
   (Thalor's help, hook included — the opening corruption later
   uses); Selene dead-drop via meal-token exchange; Maren's
   unsent letter arrives with a Dustmarket caravan tally.
7. **The Frozen Archive** (North) — kill **corrupted Morvain** (mercy;
   thaw follows); Frostveil; **world reaction**: church hunt orders
   harden, elves split gratitude/fear, gods notice her unlocks;
   Maren's missing page found.
8. **The Inland Sea / Eclipse Memory** (North shore) — Tidebound
   Recall; **no boss by design** (§25.4): Echo of Aurelith trial
   endured/refused until **Eclipse Requiem alone as climax**
   breaks it; Aurelith name fragment; purpose partial, creator
   withheld. Ending beat: entity tries Nia's **voice**, wrongly,
   and is refused.
9. **The Hollow Choir** (West grave → church lands) — quiet grave
   prologue: Elyra chooses the name Elyra again herself (Ashwing
   optional return boss, never gating). Maren returns partially
   corrupted and confesses (cause §24.7); Corvin boss — **he
   lives**, confined to waystation service (§25.5); Vey refuses
   the final hunt order, becomes road-warden (§25.6); Selene
   takes power; Seraphine's secret protection recognised by Elyra
   alone (missing register page, §25.10).
10. **The Dragon's Terms** (East return) — Kaizhar's terms reopen the
    pass; Nia **shape** mimicry at the high gate refused before
    the challenge (§25.10); **Ashkar challenges Elyra openly**,
    refuses stand-down, people endangered by fight heat/corruption
    drawn; she kills the one normal god defending them; forges
    colder, fear.
11. **Capital of Ruin** (Center) — kill **corrupted Thalor** at the
    storm-rift gate; Vexara's use-then-discard refused; Elyra's
    free choice as player verbs **serve, then open** (§25.9: cook
    and serve Alba's soup at the Garden Rows table, eat, then open
    the Threnos heart gate herself, shards lowered), earned by
    the home/table want she has pursued since Ch.1.
12. **Corpse of God / Eclipsia** (Center → epilogue) — Aevon-mimic
    refused in gameplay (it calls her Aurelith, offers obedience;
    real Aevon calls her Elyra, offers freedom, §25.10); real
    Aevon reveals creator/motive; player-verb kill/free → absorb
    (cost §24.11) → lose powers; epilogue table Maren/Alba/
    Selene/Jun/Sol, Vey on the road, Corvin at his waystation
    (§25.10), meal echoing Alba's first. No travelling-alone
    ending, no post-credits.

## Final boss and ending

**Confirmed final boss (Ch.12 finale, player verbs — gdd §24.11):** refuse the Aevon-mimic in gameplay → reach the corpse → Aevon speaks, creator/motive revealed → player performs the kill/free (sustained input at the core, not cutscene only) → absorb corruption as a defended channel → lose powers. Corrupted corpse of the Supreme God — beautiful but horrifying angelic figure, corrupted beyond recognition, controlled by the outside entity, the Supreme God's consciousness trapped inside, anchoring the entity there (Neonyne, 2026-12-26). Entity briefly manifests near the end in constantly changing form before the confrontation.

**Confirmed defeat/revelation:** Defeating the entity's control removes corruption from the body. The Supreme God briefly regains consciousness and speaks: Elyra was created to protect the world from the outside entity — able to kill gods, free Aevon's trapped consciousness, and absorb corruption; Aevon, dead with consciousness trapped in the entity-controlled corpse anchoring it, wanted her to discover the truth and choose freely before fulfilling that purpose. (Creator/motive/reveal decided 2026-12-26: the Supreme God created Elyra to protect the world from the outside entity; Elyra learns the Supreme God created her only in the finale (Ch.12), told by the Supreme God themselves; earlier hints are allowed, but no confirmation before then (Neonyne, 2026-12-26).) They feel guilt/regret, regret humanity inheriting the gods' mistakes, believe humanity should surpass the gods, and are sorrowful she must kill them.

**Confirmed final decision:** The Supreme God apologizes for her suffering, reassures her she is free to choose her purpose, warns the entity may return, and thanks her for saving the world. Elyra hesitates, then kills the Supreme God **to protect the world, not out of obedience**. The Supreme God is already dead, so the kill frees their trapped consciousness and removes the entity's anchor.

**Confirmed corruption resolution / loss of powers (order fixed 2026-12-26):** After killing/freeing the Supreme God, she uses her remaining crystal power to absorb and destroy the world's corruption; this consumes the divine energy sustaining her abilities; the entity is pushed back beyond reality, not necessarily destroyed. Absorption cost beyond power loss (§24.11): crystals crack and go dark, core scar, dulled senses, trembling hands, real need for food/rest — fragile/mortal in body, not only disarmed; each cleansed sanctuary is a permanent local anchor lowering the final load (without them absorption would have consumed her), so sanctuary cleansing was never pointless. Only after that absorption does she lose all powers and crystals completely and become an ordinary android. She instinctively tries to summon the crystals; nothing happens. She feels relief at being free from weaponhood. Powers never return in the epilogue; do not write post-ending restoration.

**Confirmed epilogue (Neonyne, 2026-12-26):** With her powers/crystals gone, Elyra keeps the girl's name (**Elyra**) and lives a quiet life helping people — first among the mixed families returning to Threnos's memorial garden (no race claims the Center, no empire rebuilt, ring capitals remain) — she stays, helps, and shares the table she learned to want (gdd §24.9/§24.12); any later travel is with people or to help, stated plainly. **No post-credits scene, no travelling-alone ending (§24.12):** she stays — memorial garden, shared table, quiet life helping people; ends on the meal echoing Alba's first meal.

## Story-adjacent world rules (continuity checks)

- **Sanctuaries:** healing, repair, saving, skill management, skill-tree resets (only here), fast travel between discovered sanctuaries; some corrupted, cleansing permanently restores them; story events can threaten them; resting respawns regular enemies only, with anti-farm radius/timing gating. Count/locations Unresolved. Death-respawn at sanctuaries is gameplay only and must not be referenced in story/dialogue.
- **Bosses:** main bosses serve the fixed story and can reveal memories/abilities with distinct patterns; optional bosses hidden/early-encounterable with environmental warnings, unique crystal/material rewards, element/combo/pattern demands. **Everything scales**, optional bosses included, via level offset/mechanics/environment/warnings.
- **Dungeons:** optional, handcrafted rooms randomly arranged, depth-scaled difficulty/rewards, deepest final boss, crystal/material rewards only, no conventional gear; death loses dungeon progress only.
- **Species/regions:** five regions (North forests/snow/ruins, South badlands/warm forests/abandoned kingdoms, East mountains/valleys/fortresses, West coasts/plains/settlements, Center ruined divine capital); six species (humans, elves, beastfolk, dwarves, dragons, artificial beings); species concentrations real but never exclusive (delegated decision, 2026-12-26: North elves, South beastfolk, East dwarves, West humans, Center mixed; minorities, mixed families, and dissenting communities everywhere, first encounter ≠ homeland, dragons East concentration exception) because they are Exodus settlement patterns — the races lived together in Threnos/Center, fled outward after Aevon's sacrifice, built the ring capitals (Aldenmere, Kharum Gathering, Karadun, Lirathen around Threnos), and warred over land, resources, blame myths, and the gods (Neonyne, 2026-12-26; blame myths are believed, never true, and never species traits); mixed populations, broad cultures not stereotypes; artificial beings built by ancient humans with divine technology, not by gods (Story Q27) — **now free people Elyra meets living ordinary lives with families/communities**, showing her androids can have lives of their own; not her siblings/predecessors, distinct from her Aevon creation (Neonyne, 2026-12-26).
- **Map/travel:** illustrated map reconstructed from fragments/NPCs/landmarks; rough outlines unexplored; physical routes plus sanctuary fast travel; regions unlock through story.
- **Enemy knowledge:** hit-to-analyze, bestiary outside combat only, region+spawn-area+conditions locations, no defeat counts, unmarked ~5% rare variants with readable subtle difference and rare unique-material drops, never a farm gate.

## Unresolved story items — do not invent

- Creator/concealment are **not** unresolved for authors — private canon gdd §23.4 (built alone/secretly during the Divine War before the trap, sealed dormant beneath the Western sanctuary, no lesser god told; never stated before the Ch.12 finale). (Settled 2026-12-26: the Supreme God created Elyra to protect the world from the outside entity — a contingency weapon able to kill gods, free the trapped Supreme God, and absorb corruption; Elyra learns the Supreme God created her only in the finale (Ch.12), told by the Supreme God themselves; earlier hints are allowed, but no confirmation before then (Neonyne, 2026-12-26)); concealment/creation timing relative to Aevon's death settled §23.4/Q28 (Q28: Aevon offered body as trap/anchor, entity killed body taking bait, consciousness remained trapped anchoring it); outside entity origin/identity (why Elyra offends it settled Q25 A+C: god-killing/freeing Aevon + person not prey; settled 2026-12-26: intelligent predator, not mindless, wanting to consume/overwrite the world and make it part of itself; Q24 first-notice timing: end of Ch.3, when Nia dies and Elyra's crystals destabilise); whether entity returns after ending.
- Naming staging settled §25.7; Chapter 1 dialogue v1 is drafted in Ink, while later-chapter dialogue is not authorised; Father Corvin/Selene names settled by delegation; successor's exact history beyond bounded knowledge (gdd §23.2). Selene/Corvin/Maren knowledge bounds are settled §23.2 — do not give any of them creator/motive/trapped-consciousness knowledge.
- Continent name, proper region names, and kingdom/settlement/city names beyond the settled Exodus-ring capitals/settlements; specific political arrangements and named post-Exodus wars/chronology (general causes — land, resources, blame, gods — settled); sanctuary/dungeon/boss locations and counts; main settlements visited beyond working route.
- Exact duties under Aevon, gods' departure order/timing, any succession attempt, relationships beyond §22.3 proposal; Divine War chronology, battles, species war roles. (Settled: one Threnos order under Aevon, then separate ways; Protector/Purist are post-Aevon philosophies, not blocs.)
- Species appearance/lifespans/languages/religion/politics/populations; smaller species; artificial-being civilization (origin/relationship settled Story Q27 2026-12-26: built by ancient humans, now free people/families Elyra meets, not siblings/predecessors, distinct from Elyra's Aevon creation); dragon government.
- How the world changes during major story events beyond proposal beats; final enemy/boss rosters and patterns; first-area layout/sanctuary/boss/unlock/weather/palette details.
- Non-canon until confirmed: dragon houses/elders/no dragon king, Church influence scope, regional political arrangements (§20). (World Q49 concentrations settled 2026-12-26 by delegated decision: real, never exclusive.)

## Narrative production pipeline (how a beat becomes playable)

Process only — this section adds no canon. Work each chapter/quest in this
order, and do not skip ahead to implementation from a beat summary:

1. **Beat map:** list the player-facing beats in order, what the player
   learns/feels at each, its canon label (Confirmed / Working-canon
   proposal / Unresolved), and what must *not* be revealed yet (see
   Mystery pacing). Unresolved beats stay marked unresolved; do not fill
   gaps with invented dialogue or staging.
2. **Quest graph:** turn beats into quest/stage nodes with prerequisites,
   entry conditions, completion conditions, world-state/flag changes,
   rewards/unlocks, and what happens on failure (retry in this fixed
   authored story — never a branching storyline). Optional content hangs
   off the graph; it never gates or branches the main path.
3. **Dialogue script:** exact lines per node with speaker, portrait/
   animation cues, conditions, and consequences. Only Neonyne-approved
   final wording is final; anything else is clearly marked placeholder
   (`TEMP`) and labelled as such in build notes.
4. **Implementation map:** each beat/node mapped to its scene, trigger,
   flags, sanctuary/enemy/boss dependencies, and save points, so a beat
   can be traced from script to game and back.
5. **Re-entry and playthrough review:** play the sequence start to finish,
   then re-enter it the ways a player can — save/load mid-quest, leave and
   return to the area, skip dialogue/cutscene, die and return to the last
   sanctuary (gameplay only; story text never references it), revisit
   after completion. State changes, rewards, and unlocks must apply
   exactly once; skipping presentation must never skip consequences, and
   re-entry must never duplicate rewards, replay one-time beats as if new,
   or soft-lock the quest.

**Stable IDs:** every quest, stage, dialogue node/line, speaker, and
story flag carries a stable ID that is never reused for different content
and never renamed without a save/localization migration note. IDs are how
script, implementation, save data, and test cases refer to the same beat.

**Ink authoring checklist** (Adapted in original wording from `gamedev-skills-review/repo` commit `2edd54a` (Apache-2.0): `dialogue-systems`).
Ink is the approved dialogue tool (see doc 05 for the runtime contract);
this checklist governs how story content is written in it. It changes no
canon: the main story stays fixed and authored, with no branching
storylines — choices are local flavour/acknowledgement that rejoin the
same beat, never divergent plot.

- **Sticky vs once-only choices:** hub/repeatable menus (talk again, ask
  about topics, leave) use sticky choices so the menu never empties
  itself; one-time story beats use once-only choices so they cannot
  replay as if new. Audit every hub for this before integration.
- **Choice text brackets:** text in brackets shows only in the choice,
  text before it shows in both choice and output, text after it only in
  the output — check each choice reads correctly in both places and
  never prints twice or not at all.
- **Line IDs from day one:** Ink has no built-in line IDs, so every line
  carries a stable `#id:` tag matching the stable-ID rule above;
  display text is looked up from string tables by ID, never keyed by
  the literal line, so localization is not a rewrite. `TEMP` placeholder
  lines keep IDs too but stay excluded from localization hand-off.
- **Costs/consequences on the transition:** any cost, reward, unlock, or
  flag change that must happen exactly once sits on the choice/
  transition, not on a revisitable knot; idempotent writes may live on
  the knot. Re-entering a knot must never re-pay or re-grant.
- **Read counts as seen-flags:** knot/stitch visit counts may gate
  repeat-visit variants ("you again" lines); declare real variables for
  anything the save/quest system must own — dialogue variables never
  become a second quest authority (doc 05).
- **Compile gate:** every `.ink` file compiles clean with the Ink
  compiler (non-zero exit on error fails the check) and each choice path
  is walked once in test before the content is called integrated;
  dead ends (no next, choices, or end) are authoring errors, not
  stalls to discover in play.
- **Mystery pacing still governs:** Ink conditions/tags/IDs visible to
  the player must not early-reveal creator, purpose, or entity truths
  (see Mystery pacing); hints only, no confirmation before the finale.

**Localization fallback:** a missing translated string falls back to the
source-language line (marked for translation), never to a blank box, a raw
ID shown to the player, or a crash; missing voice/audio falls back to
subtitles continuing normally. Placeholder (`TEMP`) lines are excluded
from localization hand-off until they become approved final text.

**Current narrative status (2026-12-26, consolidated):**

- Chapter 1 draft v2 is a **draft only** — not locked canon, not final
  dialogue, and **not integrated** into the demo; the demo ships clearly
  labelled placeholder dialogue, and final Chapter 1 dialogue is a later
  pass.
- Unlocks (gdd §22.6/§23–§24): **Dawnbrand Arc** Ch.1 by
  sanctuary/relic/remnant resonance; **Cinder Halo** Ch.2 first protection
  choice for Nia, succeeds (brief/local/anticipated); **Corruption
  Severance** Ch.3 with its limit shown; **Umbral Lance** Ch.4; **Aegis
  Bloom** Ch.5; **Stoneheart Guard + Stormstep** Ch.6; **Frostveil** Ch.7;
  **Tidebound Recall + Eclipse Requiem** Ch.8. Elements are built in by
  Aevon and locked — relic/remnant/memory/sanctuary is the key, never a
  god granting power; each unlock resonates and that god notices.
- Route/god deaths: West 1–3 → South 4–5 → East 6 → North 7 (kill
  corrupted **Morvain**) → Inland Sea 8 → West grave + church lands 9
  (Corvin boss, Selene takes power; East high pass closed to a god-killer
  after Morvain) → East return 10 (Kaizhar's terms reopen pass; kill
  normal **Ashkar** defending people) → Center 11 (kill corrupted
  **Thalor**) → finale 12. Exactly three lesser gods die + Aevon's
  corpse; Seraphine, Sylune, Lirien, Bramok, Vexara survive.
- **Aevon**, the Supreme God, created Elyra to protect the world from the
  outside entity; Elyra learns this **only in the finale (Ch.12 of the
  working outline), told by Aevon** — hints allowed, no earlier
  confirmation.
- **Maren Holt is a man** who only *suspects* Elyra's identity from
  forbidden texts (not certain, does not lie about knowing). Ch.3 Vey's
  naming is an **accusation, not confirmation** (gdd §23.1) — Maren
  privately confirms for himself and says nothing; he leaves Ch.4 to
  chase the records, opens Corvin's sealed reliquary with his healing
  hand (§24.7), returns partially corrupted and confesses Ch.9; he lives,
  with a permanent corrupted arm/hand and lost healing magic, and learns
  plant/herbal healing instead (herbal healer Ch.10–12 + epilogue).
- **Selene/Corvin knowledge bounded (gdd §23.2):** Selene believes from
  fragmentary prophecy Elyra is humanity's hope and must confront the
  Supreme God (dead-drop contact Ch.6, takes power Ch.9); Corvin knows
  only partial control records. Neither knows creator, motive, trapped
  consciousness, or entity nature.
- **Nia dies at the end of Chapter 3**, shielding Elyra from Ashwing,
  a corrupted grave-wyvern, not a true dragon (Q23; staging
  §25.8; Ashwing survives as optional Ch.9-return boss). Elyra tries and
  cannot save her: capped output cannot sustain Cinder at that scale and
  Severance cannot purge a fast lethal wound in a living body (§24.2).
- Church: successor **Selene**, previous leader **Father Corvin**; the
  church worships all gods as a pantheon and is split three ways over
  Elyra — protect (Selene), hunt (scouts/Captain Vey under orders), use
  her (Corvin loyalists, secret divine-power agenda) (delegated Story
  Q30, Muse decision, 2026-12-26).
- Speaking production cast (gdd §24.10): core five + Alba, Vey, Runa,
  Pip, Branka, Kaizhar, Letha, Jun/Sol (+ gods as shrine/voice beats);
  Tomas, Old Fen, Master Odo, Soren, Mother Yara, Warden Asha demoted to
  local one-scene figures. Side quests **2 per region (10)**. **Chapter
  count is flexible** — 12 chapters / 3 arcs (finale Ch.12) is the working
  outline, not a hard limit; no journey-begins/travelling-alone ending.
- **Building is stopped** (Neonyne, 2026-12-26) until Neonyne says to
  resume; narrative authoring above is planning, not a build go-ahead.

## Guardrails — never break silently

- Supreme God is Elyra's creator (Neonyne, 2026-12-26) and is dead with consciousness trapped in the entity-controlled corpse (Neonyne, 2026-12-26); Elyra's kill frees them/removes the anchor, then she absorbs corruption with remaining crystal power, and only then loses powers/crystals. Motive (2026-12-26): protect the world from the outside entity. Do not confirm creator before the finale (Ch.12, told by the Supreme God; hints allowed, no earlier confirmation — Neonyne, 2026-12-26) or early-reveal motive/death state; Q28 death mechanism settled (Aevon offered body as trap/anchor, entity killed body taking bait, consciousness remained trapped anchoring it); concealment/creation timing is private canon (gdd §23.4) — author from it, never state it before the finale.
- No branching main story; optional content never gates/branches it; no post-credits scene; powers never return after ending.
- Protectors/Purists never pure good/evil and never uniform blocs toward Elyra (Story Q29: each god has their own stance; labels are post-Aevon philosophies only, from the one Threnos order under Aevon before the scattering); races likewise began together in Threnos — concentrations are Exodus patterns, never exclusive homelands, and no god owns a region/species; church never monolithic — split protect/hunt/use over Elyra (delegated Story Q30), pantheon doctrine official, Corvin's agenda secret/not doctrine; Selene/Corvin knowledge stays bounded (gdd §23.2) and Selene never tells Elyra she must kill the Supreme God (withholds interpretation, never safety facts); Ch.3 naming is accusation, not confirmation (§23.1); Seraphine's protection is secret, never open (Story Q31), recognised by Elyra alone Ch.9 (§24.6), form/motive not to be invented.
- Nia's death, grief arc, grave visits, and kept name are load-bearing; do not soften, undo, or reveal the sacrifice's full emotional meaning to Elyra instantly.
- Full corruption irreversible; Maren lives with a permanent visible cost from partial corruption (corrupted arm/hand + lost healing magic, learning plant/herbal healing) and is present in the epilogue (Neonyne, 2026-12-26) — never a cure precedent; corruption ≠ element ≠ Void.
- Mystery pacing list governs every chapter, including marketing/UI/bestiary text.
- Working chapter beats/titles/names are proposals; confirmed beats inside them (Nia death, healer path, leader boss, successor support, finale) are not optional.

**God names (delegated Q26, Muse decision, 2026-12-26): Sylune, Lirien, Bramok, Ashkar, Thalor, Morvain, and Vexara are confirmed canon** — kept because they are distinct, pronounceable, and element-readable. Seraphine was already confirmed.

**Story Q31 (Neonyne, 2026-12-26): Seraphine protects Elyra secretly — not openly.** Exact form/motive remain open; recognition by Elyra alone Ch.9 settled gdd §24.6.

**God stances toward Elyra (Story Q31 Neonyne + delegated Q32 Muse decision, 2026-12-26):** Seraphine secretly protects her (not openly; form/motive open, recognised by Elyra alone Ch.9 §24.6); Sylune is neutral-life — helps only if Elyra protects the living; Lirien is sympathetic, a grief/memory ally; Bramok tests her worth and respects endurance; Ashkar hunts her as an abomination; Thalor is opportunistic, wanting her as a weapon against the entity; Morvain wants cold containment — freeze/seal her; Vexara wants to use Elyra against the entity, then discard her. Individual stances, never Protector/Purist blocs.
**Story Q33 (Neonyne, 2026-12-26): Elyra kills corrupted gods and one normal (uncorrupted) god in the story, plus Aevon's corpse in the finale (freeing Aevon/removing entity anchor). Delegated Q34 (Muse decision, 2026-12-26): the normal god is Ashkar (Ember) — he hunts her as an abomination, refuses to stop, and she kills him in defence of people; the world reacts with fear. Corrupted gods (plural) are separate from Ashkar. Placement settled gdd §23.3: corrupted Morvain Ch.7 North, normal Ashkar Ch.10 East return, corrupted Thalor Ch.11 Center — exactly three lesser gods die + Aevon's corpse Ch.12; Seraphine, Sylune, Lirien, Bramok, Vexara survive.**

**Story improvements approved (Neonyne, 2026-12-26 — small-detail canon, Muse handles details):** (1) Nia ordinary life before death: meals, jokes, naming, Elyra's first food (Sister Alba first meal) come before end-of-Ch.3 death so attachment/grief land. (2) Elyra chooses name Elyra again herself at the Ch.9 grave prologue, not only receives it. (3) Maren guilt arc: suspects, says nothing, corrupted arm/hand + lost healing magic is price. (4) Ashkar kill cost: Ember region loses warmth/protection, people fear Elyra. (5) Seraphine secret help leaves sanctuary-light clues player notices before Elyra; Elyra alone recognises it Ch.9 (§24.6); form/motive still open. (6) Entity learns: mimics Nia voice/shape wrongly, predator mimicking prey; never true resurrection/return. (7) Regions visibly change after god deaths and corruption cleansing, not static. (8) Ending quiet life echoes first meal with Sister Alba. No creator early reveal, no respawn story reference.

**Capitals and settlements (delegated small-detail canon, Muse, 2026-12-26) — the Exodus ring around Threnos (Exodus core confirmed, Neonyne, 2026-12-26; see The Exodus in the story):** **West — Aldenmere**, ruined post-exodus capital (human-concentrated, never exclusive), no king, scavengers/church villages in outer districts, remnants/corruption inside; settlements **Briarford** (Sister Alba, first meal), **Millow** (farming, Tomas Reed local trade — demoted one-scene, §24.10), **Veywatch Post** (church scouts/Captain Vey). **South — Kharum Gathering**, no permanent capital, seasonal clan gathering around communal pots/story fires/hunt-law; **Thornpaw Camp** (Runa), **Slowriver Hollow** (Old Fen — demoted one-scene, §24.10), **Dustmarket** (Pip). **East — Karadun Forge-City**, dwarf terraced forge-city, guilds/lifts/fortress law, dragons negotiated at high gate, forges colder after Ashkar; **Emberstep** (Branka), **Liftgate** (Master Odo — demoted one-scene, §24.10), **Goldspine Roost** (Kaizhar). **North — Lirathen Archive-City**, elf archive-city on frozen lake, memory-keepers/healers of dead, black ice; **Palewood** (Letha), **Exile's Rest** (Soren — demoted), **Tidewatch Shore** (Mother Yara — demoted). **Center — Threnos**, ruined divine capital, Aevon corpse/entity anchor finale-gated, mixed survivors, ending memorial/garden not empire; **Garden Rows** (Jun/Sol), **Asha's Sanctuary** (Jun keeping sanctuary; Warden Asha demoted one-scene, §24.10), **Crater Market** (mixed scavengers/pilgrims). Exact map positions/routes remain open; concentrations never exclusive.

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
   element/Void/Elyra's white crystals (§26); full corruption irreversible, partial only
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

## Story completion (gdd §25) — audit note

§25 bosses/fates/staging are synced into the chapter outline
above (Gate-Widow, Thornmother, Drowned Counterweight, Ch.8 Echo
trial/no boss, Corvin lives, Vey road-warden, naming, Ashwing,
serve-then-open, clue/route forms, epilogue measure, travel
companions Runa/Branka-Kaizhar/Letha/Maren). Remaining open items
are deliberate mysteries only: entity origin/return, Seraphine
form/motive. Ch.1 dialogue v1 drafted (Neonyne, 2026-12-26; `content/dialogue/chapter1.ink`, blind attribution 17/20 = 85%); later chapters not yet authorised. Elyra appearance per §26.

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

## Story polish (gdd §28) — 2026-12-26

Delegated outline polish; beats authored in
`content/chapter-outlines-detail.md`, decision record gdd §28.
Crystal forms enter the story (Dual Ch.1 body change, Sword Ch.2
mid-fight + switch learned, Scythe Ch.4 harvest-shape refusal,
Echo cycles forms Ch.8, Ember Sword burns after Ashkar Ch.10,
Void Scythe kept while Vexara refused Ch.11, forms fail to
assemble Ch.12). Elyra drives the route under a named false belief
(strong/useful enough earns her place); wrong artificial-origin
hypothesis Ch.5–9. Nia has her own want (Millow run / healer's
place). Silent knowers pay on-page; Selene's silence-naming is
unconditional and costly. Entity learning chain planted; refusal
verbs differ (recognition / non-reaching / name-freedom); shape
mimicry off the high gate. Vexara's offer moves before Thalor and
tempts with maker-answers/table safety. Gods pay costs, not
notices. Finale: absorption threat is corruption surging to the
anchorless core; Garden Rows is the chosen home, Briarford grave
visited not duplicated. `sq_east_cold_forge` Ch.10 only.

## Chapter 1 dialogue v1 — 2026-12-26

Neonyne authorised dialogue starting with Chapter 1. `content/dialogue/chapter1.ink` (103 tagged lines, stable IDs, 7 knots: wake → first fight → found → sanctuary/Dawnbrand/Dual Blades → naming → remnant boss → Briarford meal → close) compiles clean with inklecate 1.2.1; readable script `content/dialogue/chapter1-dialogue.md` is generated from it. Voice bands: Elyra 5.3, Nia 9.4, Maren 12.5, Alba 8.9 avg words/line; blind attribution 17/20 (85%, target ≥80%). Guardrails held: hint tier only, Dawnbrand by resonance not protection, no "El" in Ch.1 (§25.7), no respawn/creator/entity reference. Not yet integrated into Unity; later chapters await Neonyne's go.
