# Eclipsia — Lore & World Bible

**Eclipsia** (formerly **Ruinlight**, renamed 2026-12-26) is a dark-fantasy story action RPG. This bible imports the world canon from `~/workspace/ruinlight-design/gdd-canon.md` (Q1–Q200, World Q1–Q50, Neonyne's later decisions, and the §22 working-canon proposals). On any conflict, `gdd-canon.md` and Neonyne's latest explicit decisions win over this bible.

## Canon labels

- **Confirmed:** explicitly established canon (Q / World-Q answers and Neonyne's later decisions).
- **Working-canon proposal:** user-authorised 2026-12-25 (§22 of the canon GDD). Build and write from it, mark it as proposal where the distinction matters, and expect Neonyne may revise it. It is **not** an original Q/World-Q answer.
- **Unresolved:** do not invent. Assistant-proposed ideas in canon §20 that were not authorised remain **non-canon** (World Q49 concentrations settled 2026-12-26 by delegation) and are flagged as such where mentioned.

Source-of-truth order: Neonyne's latest decisions → confirmed canon → working-canon proposals → implementation suggestions → agent assumptions (avoid; list explicitly if unavoidable).

## Current production reality (implementation, not lore)

- **Engine/platform:** Unity + C#, POCO Android (POCO X6 Pro 5G), touch + keyboard. Godot material is stopped/reference/reusable-assets only.
- **Camera:** isometric dimetric only for now; side camera parked as a later authored option, outside demo/first-area scope.
- **Performance:** 120 FPS render + 60 Hz combat simulation, interpolation, input buffering.
- **Current gate:** Gate 1A (formerly Phase 1A) — Chapter 1, *Ashes of the West*, Western Awakening Battlefield slice, in two sub-gates: 1A-Greybox (playable proof, placeholder allowed if labelled) then 1A-Production (production art/audio, POCO verdict); C1 passes only at 1A-Production (doc 06).
- **Development/release:** agents-only development; Neonyne directs/decides/playtests; publishing only on Neonyne's explicit go. Repo: `iNeonyne/Eclipsia`.

## Concept, themes, tone

**Confirmed:** An android girl awakens on an ancient battlefield with no memories and no knowledge of her creator. She was designed able to kill beings that normally cannot die in order to protect the world from the outside entity, free the trapped Aevon, and absorb corruption (finale wording, gdd §23.9) — not created simply to kill the Supreme God. The world combines fallen medieval kingdoms, gothic fantasy, post-apocalyptic fantasy, cosmic horror, beautiful landscapes corrupted by an unknown outside force, and ancient divine civilization with forgotten technology.

**Confirmed themes:** identity and purpose; humanity versus artificial life; sacrifice and redemption; consequences of divine conflict; freedom from one's intended purpose; hope after destruction; whether created beings can surpass their creators.

**Confirmed tone:** tragic, mysterious, hopeful, bittersweet. The main story is fixed and authored — no player-choice branching storylines. Optional exploration, bosses, dungeons, and discoveries exist outside the main story and must not branch or gate it.

## Elyra — protagonist

**Confirmed identity:**

- Android girl; wakes on an ancient battlefield among the remains of thousands of soldiers; no memories at the start; does not know who created her. Creator: **the Supreme God** (**Confirmed, Neonyne 2026-12-26**).
- Purpose: protect the world from the outside entity, free the trapped Aevon, absorb corruption. Designed able to kill beings that normally cannot die.
- **Creator decision (Neonyne, 2026-12-26): the Supreme God created Elyra.** This supersedes the earlier restriction that the Supreme God was not confirmed as creator and must never be implied as such. **Motive (Neonyne, 2026-12-26): to protect the world from the outside entity** — a contingency weapon able to kill gods, free the trapped Supreme God, and absorb corruption. **Reveal (Neonyne, 2026-12-26): Elyra learns the Supreme God created her only in the finale (Ch.12), told by the Supreme God themselves; earlier hints are allowed, but no confirmation before then (Neonyne, 2026-12-26).** **Concealment is private canon (gdd §23.4):** Aevon built her alone/secretly during the Divine War before offering their body as trap, told no lesser god, sealed her dormant/memory-partitioned beneath the Western sanctuary at low output, wake keyed to corruption breaching the West sanctuary network; never stated before the finale.

**Confirmed name arc:** She begins nameless. Nia gives her a temporary, soft, human name — a person's name, not a weapon's. She recovers the Aurelith fragment in Ch.8 and **chooses the name Elyra again herself at the Ch.9 grave prologue**, keeping it as tribute and as her own choice, including after losing her powers in the epilogue. Nia is a Briarford girl; Sister Alba is her aunt/guardian (her mother, Alba's sister, is dead) and Maren, her late mother's friend, was escorting her home from a Millow herb run when they found Elyra (gdd §24.4). Elyra's ordinary want begins at Alba's first meal: she keeps the soup recipe and tries it with each region's ingredients, pursuing a home/table people return to (gdd §24.9).

- **Decided 2026-12-26:** the girl names her **Elyra** (replacing the earlier working name Mira).
- **Confirmed names (Neonyne, 2026-12-26):** the girl is **Nia**; the travelling healer is **Maren Holt**; the Supreme God is **Aevon**. **Working-canon proposal:** original name **Aurelith**, recovered through major memories. **Maren Holt is a man (he/him) (Neonyne correction, 2026-12-26)**; existing Maren sprite/portrait assets may need a visual redo to read male (flagged, not regenerated; building stopped) (see Story Bible for chapter placement).

**Cast scope (delegated, gdd §24.10 — supersedes the earlier 25–35/recurring-cast expansion below in history):** speaking production cast is core five (Elyra, Nia, Maren, Selene, Corvin) + Alba, Vey, Runa, Pip, Branka, Kaizhar, Letha, Jun/Sol (+ gods as shrine/voice beats). **Demoted to local one-scene figures** (names/lore retained, no recurring arc, no separate art batch): Tomas Reed, Old Fen, Master Odo, Soren, Mother Yara, Warden Asha — merged functions: Odo→Branka's guild, Yara→Lirien shrine, Asha→Jun's sanctuary keeping, Fen→Runa's clan memory, Soren→Letha's archive, Tomas→Millow local trade. **West:** Sister Alba, Nia's aunt/guardian (her mother, Alba's sister, is dead), warm village priestess of Seraphine who gives Elyra her first meal; Captain Vey, church scout whose Ch.3 accusation (not confirmation) names Elyra divine weapon/abomination, not evil, follows orders, later doubts; Tomas Reed, local Millow trade only. No art/build yet (building stopped).

**Remaining speaking cast (delegated; demotions per gdd §24.10):** **South:** Runa, wolf beastfolk huntress, blunt, teaches Elyra grief is not weakness; Pip, fox beastfolk kid who stays South and refuses to be kept as Nia-debt (no naming/shield/death parallel). **East:** Branka, dwarf smith who repairs Elyra's crystals/tools (craft care, not gear); Kaizhar, young dragon whose terms reopen the high pass Ch.10. **North:** Letha, elf scholar and healer/guide of the dead. **Center:** Jun, artificial-being farmer/family head and sanctuary keeper; Sol, artificial child (free people, not Elyra's siblings). **Church:** Selene (successor, takes power Ch.9), Father Corvin (previous leader, boss Ch.9). The outside entity has **no name**. Species concentrations remain real but never exclusive. Demoted one-scene locals (Old Fen, Master Odo, Soren, Mother Yara, Warden Asha) retain names/lore only. No art/build yet (building stopped).


- **Naming staging settled (gdd §25.7); Chapter 1 dialogue v1 is drafted in Ink on Neonyne's go.** Use the approved draft/IDs only; later-chapter dialogue is not authorised. Do not invent its wording.

**Confirmed personality progression:** Beginning — cold, reserved, little understanding of emotions, distant, instinctively protective despite not understanding why. Ending — still quiet and reserved, but more expressive and emotionally human; understands relationships and loss; chooses her own purpose rather than following her original programming. The story must preserve her eventual freedom to choose her own purpose.

**Confirmed appearance (production v3 colder/less-gold, Neonyne approved 2026-12-26):** short white bob, half-lidded red eyes, flat mouth, pale porcelain skin, muted antique-gold halo/ear/belt accents only, black segmented armour dress with gunmetal/silver trim, purple lining only, red eyes/gems only, mechanical gloves/legs, white floating crystal shards on a separate layer. A3/porcelain-mourner twin-tail design and v2 are superseded history. Per-character consistency is a hard rule.

### Crystal system (lore-facing summary; mechanics in Gameplay Spec)

**Confirmed:** Floating crystal shards are part of her body, controlled telekinetically; they split, recombine, and reshape into swords, spears, bows, shields, and other forms, offensively and defensively. They are not ordinary equipment. Shards assemble into crystal forms (Dual Blades/Radiance, Sword/Ember, Scythe/Void — gdd-canon §27, Neonyne 2026-12-26); the player switches forms, each form has 3 fixed-element skills + a form-enhancing ultimate, and no skill's element can be changed or re-equipped. The system begins damaged and partly locked; crystals repair/regenerate with a dedicated energy resource; severe damage shows visible mechanical/body damage; at critical health she becomes more aggressive and desperate.

**Confirmed ultimate (per-form, §27):** Eclipse Requiem enhances the current crystal form and locks it for 12 s (Twin Seraphim / Cinder Sovereign / Pale Harvest); shard wings, original divine weapon design glimpsed, terrifying and unstable. More of the original form is revealed as memories return. When it ends, visible body damage remains, repaired with crystal energy. **Balance rule (Neonyne, 2026-12-25):** self-damage is capped tuning data, never punishing, can never kill her or drop her below 1 HP by itself, no permanent loss; upgrades reduce it.

**Working-canon proposal — elements and kit:** Eight elements — Radiance, Verdance, Tide, Stone (Protector-associated) and Ember, Storm, Frost, Void (Purist-associated). Corruption/the Outside is **not** an element; Void (divine absence/ending) is distinct from it. Her three crystal forms carry Radiance, Ember, Void (§27); major abilities carry the other elements into play without new buttons. Exact kit: **Dual Blades** (Radiance, Ch.1; Skill 1 Dawnbrand Arc), **Sword** (Ember, Ch.2; Skill 1 Cinder Halo), **Scythe** (Void, Ch.4; Skill 1 Umbral Lance), each with 3 skills + a form-enhancing **Eclipse Requiem** ultimate (Ch.8); Skill 2/3 names/numbers in gdd §27.3, story beats §28.1; six major abilities — Corruption Severance (Ch.3), Stormstep (Ch.6), Stoneheart Guard (Ch.6), Frostveil (Ch.7), Tidebound Recall (Ch.8), Aegis Bloom (Ch.5). Optional-boss abilities integrate as combo finishers/major-ability variants, never a fourth button.

**Confirmed:** Elements are built into her by her creator, the Supreme God (2026-12-26), locked, and draw on divine-domain powers across both post-Aevon philosophies. A relic/remnant/memory/sanctuary is the **key that resonates an unlock, never the source, and no god grants her power** (gdd §23.8); each unlock resonates and that god notices. Major memories permanently unlock combat abilities; smaller memories reveal lore/personality. Purpose is capped progressively: "made to kill a god" Ch.5, partial Ch.8, free choice Ch.11, creator Ch.12 only — never all early. Unlock chapters: Aegis Bloom Ch.5, Stormstep Ch.6, Eclipse Requiem Ch.8.

## The world — geography

**Confirmed (World Q1–Q14):**

- One enormous continent surrounded by oceans; mostly connected land divided naturally by major mountain ranges, enormous lakes, and inland seas.
- Varied climates; corruption creates strange environmental distortions throughout.
- The geographical center holds the ruins of the ancient divine capital, physically destroyed during the Divine War, leaving enormous ruins surrounded by corrupted wilderness, ruined settlements, and ancient battlefields.
- The Central Region is the most dangerous: dead forests, corrupted wilderness, ruined divine cities, ancient battlefields, enormous craters, reality distortions, dimensional rifts.
- Five major regions, separated by natural barriers (mountain ranges, inland seas, forests):
  - **North** — dense ancient forests, snowy valleys, forgotten ruins.
  - **South** — dry badlands, warm forests, abandoned kingdoms.
  - **East** — vast mountain ranges, deep valleys, ancient fortresses.
  - **West** — coastlines, open plains, ancient settlements. Elyra's awakening and the first slice are here.
  - **Center** — destroyed divine capital and its corrupted surroundings.
- The peoples survive in scattered kingdoms, villages, and the Exodus ring capitals, with fortified regions separated by dangerous corrupted territories.

### The Exodus from Threnos (Neonyne, 2026-12-26)

**Sequence:** shared Threnos under Aevon's order → Divine War breaks that order → Aevon's sacrifice → mortal Exodus and the gods' separate ways in parallel → ring capitals → mortal wars and blame myths.

**Confirmed core:** the mortal races once lived **together in the Center,
in and around Threnos**, the ancient divine capital. After **Aevon's
sacrifice**, they **fled outward and built new capitals** in the outer
regions. Afterwards they **warred with each other over land, resources,
blame, and the gods**. The small details below are delegated small-detail
canon (Muse, 2026-12-26) fleshing out that core; exact Exodus dates,
leaders, route order, and named wars/chronology remain **Unresolved**.

**Shared Center life.** Threnos was a shared home, not five homelands:
mixed households and mixed families, common markets and shared meals,
pantheon shrines and festivals for all the gods, and mixed work crews of
every people maintaining the roads, bridges, aqueducts, and sanctuaries
that joined the Center to the outer lands. Craft, farming, healing, and
record-keeping were shared work, not species-segregated quarters, however
much later blame myths pretend otherwise. Dragons belonged to that shared Center order too — present in and around Threnos, not confined to city streets — before most withdrew to the hidden Eastern peaks in the flight. Artificial beings are the
distinct later case — built by ancient humans using divine technology
(Story Q27), not an original Threnos race and not created by any god;
today they are free people with families everywhere, including the mixed
Center (Jun, Sol), which does not make the Center an artificial-being
homeland. Elyra, created by Aevon, is separate again.

**The flight and the routes.** Aevon's sacrifice — offering their body as
trap/anchor, the entity killing the body and leaving Aevon's consciousness
trapped in the corpse anchoring it — broke Threnos as a home: the capital
lay ruined amid the Divine War's destruction and the corruption around
the Center. Survivors fled outward along the four old shared roads that
ran like spokes from Threnos, with a ring road joining the outer regions:

- **West road** across plains to the coast — humans in the largest numbers.
- **South road** down toward warm forests, springs, and badlands —
  beastfolk clans in the largest numbers.
- **East road** up through mountain passes to the high valleys — dwarves
  in the largest numbers, dragons to the hidden peaks above.
- **North road** through ancient forest to the lakes — elves in the
  largest numbers.

Sanctuaries and bridges on those roads had been kept in common; after the
flight each new capital kept its own stretch, and broken bridges,
corrupted stretches, tolls, and waystation settlements still mark where
groups split, stopped, joined another people's flight, or turned back.
That is why minorities are **rooted** everywhere — mixed families who
stopped on the road, married in, or never left — not only passing traders,
and why the Center itself stayed mixed: some never fled, some returned,
and their descendants are today's mixed survivors.

**Why each race chose its region, and the capitals they founded.** The
four outer capitals form a **ring around ruined Threnos**:

- **West — Aldenmere (humans).** Plains, coast, and farmland to feed a
  people; marble and open ground to rebuild in the familiar classical
  style; the sea as a last escape if corruption followed. Aldenmere was
  founded as a western echo of Threnos, plazas and all. It was later
  wiped out by corruption several centuries ago: now a ruined capital
  with no king, scavengers and church villages in the outer districts,
  remnants and corruption inside (Briarford, Millow, Veywatch Post).
- **South — Kharum Gathering (beastfolk).** Warm forests, springs, and
  hunting grounds; room for clans to move, hunt, and sing their dead
  home; distance from stone courts and divine hierarchy. The clans
  deliberately refused to recreate Threnos, so there is **no permanent
  capital**: Kharum Gathering is the seasonal capital-equivalent,
  communal pots, story fires, and hunt-law (Thornpaw Camp, Slowriver
  Hollow, Dustmarket).
- **East — Karadun Forge-City (dwarves; dragons above).** Defensible
  valleys, ore, and stone; craft as survival and as prayer. Karadun was
  carved in terraces — guilds, lifts, fortress law — and the dragons,
  who took the hidden high peaks (the confirmed Eastern concentration
  exception), are negotiated with at the high gate, never ruled from the
  forge-city (Emberstep, Liftgate, Goldspine Roost). Forges run colder
  after Ashkar's death.
- **North — Lirathen Archive-City (elves).** Ancient forest, lakes, and
  quiet distance; a place to keep what was carried out of Threnos and to
  guide the dead. Lirathen was founded on a frozen lake as an
  archive-city of memory-keepers and healers, its records the ring's
  longest memory of the shared Center (Palewood, Exile's Rest, Tidewatch
  Shore; black ice is corruption in its frozen water).
- **Center — Threnos.** Nobody rebuilt or claimed it. Corruption, rifts,
  and Aevon's corpse made it a ruin and a warning; claiming the divine
  capital would have meant claiming the gods' seat. Mixed survivors live
  in its edges (Garden Rows, Asha's Sanctuary, Crater Market), and the
  ending makes it a memorial and garden, not an empire.

**The wars of the ring.** The mortal wars after the Exodus are distinct
from the gods' Divine War, and their causes are settled: **land** —
border farmland, forest, and passes claimed by refugee peoples;
**resources** — southern springs, eastern ore, northern timber, western
ports and farmland, and relics and divine technology looted from ruins;
**blame** — each people carrying a conflicting blame myth (gdd §7.2.1);
and **the gods** —
loyalty to, or anger at, individual gods, and quarrels over which gods
deserved worship, offerings, or blame after the war. Bridge tolls,
road-keeping, and relic-looting turned those causes into border wars,
abandoned kingdoms, and the deep historical conflicts that still vary by
region. **Blame myths are myths, not truth** — corruption existed before
the Divine War, the gods unknowingly awakened it, and no mortal race
caused it — but they are believed, taught, and used: in the West, elves
sealed the North and hoarded knowledge that could have saved Threnos;
in the North, humans provoked
the gods and then blamed everyone else (North telling); dwarves closed
the mountain gates on fleeing families (Southern songs); beastfolk
burned the shared stores and dragons abandoned the passes (eastern guild
histories); artificial beings scapegoated in several regions; church
histories blame the gods' pride in general (gdd §7.2.1). None is the
truth, none explains corruption, and none may confirm what Aevon did,
what remains in Threnos, or who Elyra is. No myth is a species trait,
and no character must believe their own people's myth.

**The church's role.** The church grew from the sanctuary- and
waystation-keepers who held the Exodus roads: pantheon worship of all
gods preserves the shared Threnos memory against single-blame myths, and
its keepers long held roads, bridges, and sanctuaries as neutral ground,
recorded the Exodus, and mediated between the ring capitals. That is the
role its present split betrays — protect (Selene), hunt (the scouts),
use (Corvin's loyalists, who exploit blame myths for a secret
divine-power agenda that is not doctrine). The church is never monolithic
and never owned the ring; its exact influence over kingdoms remains
non-canon proposal only.

**Concentrations, reconciled.** North elves, South beastfolk, East
dwarves, West humans, Center mixed are **Exodus settlement patterns** —
where the largest fleeing groups settled and founded capitals — real but
**never exclusive** and never original exclusive homelands. Minorities
and mixed families exist in every region because the races began
together, split along shared roads, and kept marrying, trading, and
moving along the ring ever since. Dragons' Eastern mountain
concentration is the confirmed exception. First encounter still does not
imply homeland.

**Ending return.** After the finale the ring returns to Threnos — not to
rebuild the divine capital or crown a successor, but to keep a memorial
and garden where mixed families live again, roads and bridges repaired
and sanctuaries tended in common. The outer capitals remain; no single
race claims the Center. Elyra stays — memorial garden, shared table, quiet life helping people, ending on the meal echoing Alba's first meal (gdd §24.12); any later travel is with people or to help. That is the shared ordinary life beginning again, without gods ruling it. No post-credits; powers never return.

### Region identities (delegated small-detail canon, Neonyne, 2026-12-26)

Mirror of `gdd-canon.md` §7.3.1, which is the source of truth. Species
concentrations are real but **never exclusive** — minorities live in every
region, populations stay mixed, and dragons' Eastern mountain concentration
is the confirmed exception. Regions visibly change after corruption
cleansing and god deaths; they are not static.

- **West — grief and ordinary life.** Warm cracked stone and white marble
  ruins, navy banners, green reclaim over plains/coast/ancient settlements.
  Human villages and scavengers; bread and herb soup, including Elyra's
  first meal with Sister Alba. Corruption: purple pools (distinct from
  Elyra's white crystal core/shards) and remnant soldiers replaying the war.
  Seraphine's secret protection leaves clues the player notices before
  Elyra; Sister Alba is her warm, non-political village priestess.
  Gameplay: readable plains, ruin pockets, Dawnbrand resonance. After
  cleansing, grass and flowers return through the cracked stone.
  Minorities: rooted beastfolk, elf, and artificial-being families/travellers/scavengers — never humans-only.
- **South — grief is not weakness.** Dry badlands and warm forests; amber
  with muted river-teal accents (region palette only — no blue/teal on
  Elyra herself). Beastfolk clans; smoked fish, spiced roots, communal
  pots. Corruption: drought-cracks and thorn beasts. Sylune is
  neutral-life, helping only if Elyra protects the living; Runa teaches
  Elyra grief is not weakness. Gameplay: tracking, hunts, heat/shade
  routes. After cleansing, springs return. Minorities: rooted human, dwarf, elf and artificial-being minorities — never beastfolk-only.
- **East — endurance and pride.** Vast mountains, deep valleys, ancient
  fortresses; slate, ember orange, dragon gold. Dwarves and dragons (the
  confirmed concentration exception); forge bread and mushroom stew.
  Corruption: crystal veins in stone, corrupted dragon-like beings.
  Bramok tests Elyra and respects endurance; Ashkar's Ember presence means
  judgement and the hunt for her as an abomination. Gameplay: vertical
  terraces, forge lifts, dragon terms. After Ashkar's death — a god-death
  cost, not a cleansing reward — Ember warmth/protection is lost, forges
  run colder, and people fear Elyra. Minorities: human, elf, beastfolk, and artificial-being miners/engineers; dragons' Eastern concentration is the exception.
- **North — memory and letting go.** Dense ancient forest, snow valleys,
  frozen lakes; pale mint, white, deep pine. Elves; preserved berries and
  fish broth. Corruption: frozen black ice and memory echoes. Lirien is a
  grief/memory ally; Morvain is the seal threat (freeze/seal Elyra).
  Gameplay: ice paths, memory fragments. After cleansing, meltwater runs
  and blooms open. Minorities: rooted human (incl. demoted one-scene local Mother Yara), dwarf, beastfolk, and artificial-being communities — never elves-only. Corrupted Morvain is killed here Ch.7 (mercy, thaw, world reaction).
- **Center — personhood and choice.** Ruined divine capital, dead forest,
  craters, rifts; ash white, gold, purple. Mixed survivors including
  artificial beings Jun (sanctuary keeper) and Sol as free people (Warden Asha is a demoted one-scene local); shared
  ration gardens. Corruption: reality distortion, including the entity
  mimicking Nia wrongly — never a true resurrection. Aevon's corpse
  anchors the entity (Aevon dead, consciousness trapped); Vexara would use
  Elyra, then discard her. Gameplay: rift routes, sanctuary defence. After
  the ending, gardens and quiet help replace war. Minorities: all species
  present — mixed by definition.

**Unresolved geography:** continent name, exact shape/scale/coastline, proper region names beyond West/South/East/North/Center, inland sea/lake names and positions, mountain positions, river systems, exact road/bridge/passage layouts (the four Exodus spoke roads and ring road are settled in outline), exact Threnos site layout within the Center, exact corrupted-zone location/boundaries, exact map scale and capital/settlement positions (names settled). Exact Exodus dates, leaders, route order, and named post-Exodus wars/chronology are also open. Do not invent these as canon; author them as proposals when needed.

## Travel and map

**Confirmed (World Q24–Q30):** Regions connect through ancient roads, natural routes, and dangerous shortcuts; regions unlock gradually through the main story. Physical travel through connected routes matters; sanctuary fast travel between discovered sanctuaries is also available. The world map is an illustrated (medieval) fantasy map gradually revealing explored areas: Elyra reconstructs it from discovered fragments; NPCs/explorers provide fragments; exploration and landmark discovery reveal more; unexplored territory shows only rough geographical outlines, with landmarks/details requiring exploration.

**Working outline — 12 chapters, route/gating (gdd §22.6/§24.8):** West Ch.1–3 → South Ch.4–5 → East Ch.6 → North Ch.7 → Inland Sea shore Ch.8 → West grave + church lands Ch.9 (church lands lie on the old exodus road between North and East) → East return Ch.10 → Center Ch.11–12; finale is Ch.12. Macro order West → South → East → North → Center; Ch.9–10 are a return leg through unlocked lands, gated in-world: the East high pass is closed to a god-killer after Morvain (Ch.7) until Kaizhar's dragon terms reopen it Ch.10 — visible, explained, reopened by story, never an invisible wall. God deaths: corrupted Morvain Ch.7, normal Ashkar Ch.10 (open challenge, refused stand-down, killed defending people), corrupted Thalor Ch.11, plus Aevon's corpse Ch.12; exactly three lesser gods die. Side quests: **2 per region (10)** (gdd §24.10). The superseded 15-chapter route must not be authored from.

## Western Region — awakening and abandoned kingdom

**Confirmed (World Q15–Q23):**

- Elyra awakens in the Western Region on an ancient battlefield near an abandoned kingdom, surrounded by the remains of thousands of soldiers.
- The battlefield's true history is unknown at first and revealed gradually through exploration, memories, and discoveries. Do not reveal it early.
- The abandoned kingdom was wiped out by corruption several centuries ago; nature has reclaimed much of its territory.
- Its remains: one enormous ruined capital surrounded by abandoned villages; classical-fantasy architecture — elegant castles, marble buildings, grand plazas.
- The ruined capital is mostly peaceful, but dangerous pockets remain hidden throughout.
- Small scavenger/explorer groups inhabit parts of it, searching for ancient divine relics/artifacts, valuable materials/resources, and forgotten knowledge/historical documents.

**Confirmed first slice (Chapter 1, *Ashes of the West*, Gate 1A — 1A-Greybox → 1A-Production):** a small reusable slice of this battlefield — awakening spot, first sanctuary, route marker toward the ruined kingdom, Dawnbrand Arc unlock beat, Nia and Maren's introduction, corrupted battlefield remnant boss arena. War remains, non-graphic reusable soldier-remain clusters, nature reclaiming the field, distant ruined-kingdom silhouettes as background layers (do not build the whole capital yet); readable paths and combat space. Approved style reference locked 2026-12-26: warm cracked stone, white marble ruins/columns with vines, golden sanctuary shrine, navy banners with red cross, helmets/shields/swords among remains, green reclaiming grass, purple corruption pools distinct from Elyra's white crystal core/shards.

**Western identity (delegated small-detail canon, Neonyne, 2026-12-26; §7.3.1):** the West is grief held alongside ordinary life. Warm cracked stone, white marble, navy banners, and green reclaim frame human villages and scavengers living among the ruins; bread and herb soup — Elyra's first meal with Sister Alba, Seraphine's warm non-political village priestess — is ordinary care before loss. Corruption shows as purple pools (never Elyra's white crystals) and remnant soldiers replaying the war; Seraphine's secret protection leaves clues the player can notice before Elyra does. Play stays readable: open plains, ruin pockets, Dawnbrand resonance points. After cleansing, grass and flowers return through the cracked stone. The West is human-concentrated, never human-exclusive: rooted beastfolk, elf, and artificial-being families live in its villages alongside travellers and scavengers; artificial-being repairers mend tools, carts, and scavenged finds.

**Unresolved first-area details:** exact battlefield layout/dimensions, first-sanctuary appearance/placement, remnant boss design/attack set, Dawnbrand unlock presentation, weather/time-of-day/final palette, exact landmark placement.

## Species and civilizations

**Confirmed (World Q31–Q50, with Q49 settled by delegated decision 2026-12-26):**

- Humans plus several distinct fantasy species, each with its own culture/history formed first in shared Threnos, then by the Exodus ring — not original separate territories/homelands. 5–6 major intelligent species plus smaller groups.
- Some species cooperate; others have deep historical conflicts; relationships vary by region, culture, and history.
- Major species were created/shaped by different lesser gods/domains **under Aevon's shared order**; gods intended specific purposes, but species developed beyond their creators' expectations while living together in the Center.
- During the Divine War, some people and communities fought alongside individual gods, others rebelled against divine control; choices split by household and city, never by species bloc.
- After the war: the Exodus from Threnos, ring capitals founded, mortal wars over land/resources/blame/the gods; some settlements collapsed, some peoples nearly went extinct. No species retained an ancestral homeland outside Threnos.
- The races' original shared home was the Center/Threnos (Exodus, Neonyne, 2026-12-26); present concentrations are where Exodus groups settled, and every species also spread across multiple regions. No concentration is an original exclusive homeland.
- Some intelligent species were completely consumed by corruption and disappeared. Fully corrupted beings become monstrous and lose their original intelligence. **Full corruption is irreversible.** Elyra can slow/stabilize early-stage corruption, never reverse it — nothing may cure a fully corrupted being back into who they were. Maren's partial corruption is the visible proof: he lives, present in the epilogue, with a permanent visible cost (Neonyne, 2026-12-26: corrupted arm/hand + lost healing magic, learning plant/herbal healing) — never a cure precedent.
- Six major species: **Humans, Elves, Beastfolk, Dwarves, Dragons, Artificial beings.**
- Five of the six have divine origins in the broader history — created/shaped by lesser gods under Aevon, sharing Threnos as first home, with different Exodus survival histories — **except** artificial beings, who were later built by ancient humans using divine technology, **not directly by gods** (and not by Vexara or any god) **[Story Q27, Neonyne 2026-12-26]**. Elyra is a distinct case — created by Aevon, the Supreme God (2026-12-26). **Artificial beings are now free people Elyra meets, living ordinary lives with families/communities** — proof to her that androids can have lives of their own; they are **not** her siblings, predecessors, or prototypes (Neonyne, 2026-12-26). Their culture and civilization remain **Unresolved**.
- **Dragons:** ancient intelligent beings, part of the old Threnos order, later allied individually with different gods/philosophies or none; primarily inhabit hidden mountain territories in the East; rare. Government/houses/leaders/politics are **Unresolved** (dragon houses/elder leaders/no dragon king are non-canon assistant proposals, §20).
- Broad cultural identities, not stereotypes: Elves — magical scholars; Dwarves — master engineers; Beastfolk — tribal warriors. No individual or community must behave identically.
- Current distribution: humans and beastfolk widespread; elf/dwarf concentrations centred on Lirathen/Karadun with rooted minorities elsewhere; dragons rare (Eastern peaks); artificial beings scattered across the continent.

**Settled — concentrations real, never exclusive (delegated decision, 2026-12-26; Neonyne: “You decide for me”):** North elves, South beastfolk, East dwarves, West humans, Center mixed. The Exodus from Threnos (Neonyne, 2026-12-26) is their origin: the races lived together in the Center, fled outward after Aevon's sacrifice, built the ring capitals, and warred over land, resources, blame, and the gods. Minorities, mixed families, and dissenting communities exist in every region, populations remain mixed, and a species' first encounter does not imply its homeland. Dragons' hidden Eastern mountain concentration is the confirmed exception. No region is any species' exclusive territory, no species is confined to one region, no concentration is an original exclusive homeland, and implementations must not hardcode exclusive species territories. Cultural association with a place, craft, god, or allegiance is association only. Use geographical/cultural relationships instead.

**Non-canon (§20):** dragon houses, Church as most influential institution without controlling every kingdom, proposed political arrangements. Do not treat as approved facts without Neonyne's confirmation.

**Unresolved species details:** physical appearance, lifespans, languages, religion/cultural practices, internal political divisions, specific creator gods (beyond the §22.3 working proposal), population sizes, smaller intelligent species, kingdom/settlement/city names and counts beyond the settled capitals/settlements, and specific political arrangements (general post-Exodus war causes — land, resources, blame myths, gods — are settled).

## Divine civilization, gods under Aevon, and the scattering

**Confirmed structure:** Supreme God Aevon at the top; eight lesser gods with domains/responsibilities **in one shared order centred on Threnos/Center**, later scattered (below).

**Confirmed Divine War:** the one divine order under Aevon broke over humanity and mortal civilization — not a tidy civil war between two unified Protector/Purist factions (gdd §10.2/§23.9). The beliefs later labelled:

- **Protectors:** humanity deserves survival; mortal species should develop independently and have self-determination.
- **Purists:** humanity is flawed and dangerous; mortal civilization is unworthy of continuation; they believe their actions are justified.
- **Neither philosophy is purely good or evil.** Every god believed their course was justified. Never flatten them into good-vs-evil.
- **Confirmed Story Q29 (Neonyne, 2026-12-26):** gods split individually regarding Elyra, not as Protector/Purist blocs; Protector/Purist labels may remain as philosophies, but each god has their own stance toward her. Individual stances are specified god by god, never inferred solely from the label.
- **Confirmed Story Q31 (Neonyne, 2026-12-26):** Seraphine protects Elyra secretly — not openly. **[Superseded in part by gdd §24.6]** recognised by Elyra alone in Ch.9; exact form/motive remain open.

**One order, then scattering [Confirmed core, Neonyne, 2026-12-26].**
Before the fall the eight lesser gods worked **under Aevon in one divine
order centred on Threnos/Center**, each holding a domain as a
responsibility within that shared order — not as a separate divine nation
ruling a separate species homeland. The peoples the lesser gods
created/shaped under that order likewise lived together in and around
Threnos (artificial beings are the later exception, Story Q27). Disagreement
over humanity/mortal civilization, with corruption unknowingly awakened,
broke the order into the Divine War; the beliefs later named
**Protector** and **Purist** divided gods during that breakdown and the
labels hardened after Aevon fell. They are **post-Aevon philosophies, not
unified blocs, armies, or chains of command**, and neither is purely good
or evil. Aevon's sacrifice (Q28) ended any chance of the old order holding:
no successor held the eight together, so they **went their separate ways**,
roughly paralleling the mortal Exodus — Seraphine toward the West/humans,
Sylune the South/beastfolk, Bramok and Ashkar the East (dwarves; dragons),
Lirien the North/shore healers and guides of the dead, Morvain the
North/elves, Thalor no fixed seat (storm, roads, freedom), Vexara the
ruins/endings and no species. Association is never ownership: a god does
not rule a capital, a people is not uniformly loyal to "its" god, and any
god may act far from that association. Each god's stance toward Elyra is
individual (Q29/Q31/Q32). The church's pantheon worship preserves the
memory of the old shared order and the Exodus sanctuary network; it does
not mean the gods still act as one, and its protect/hunt/use split over
Elyra (Q30) mirrors their fragmentation. Exact duties under Aevon,
order/timing of each departure, and whether any god tried to succeed
Aevon remain **Unresolved**; do not early-confirm Aevon's trapped
consciousness or Elyra's creator.

**Confirmed Supreme God:**

- **Dead, consciousness trapped in their corpse** (**Confirmed, Neonyne 2026-12-26**). The outside entity controls the corpse; the trapped consciousness anchors it there, so Elyra's final kill frees the Supreme God and removes the entity's anchor. Cannot normally intervene.
- Sacrificed power to preserve the world from collapse. **Do not claim this sacrifice caused the original corruption** — corruption existed before the Divine War. Whether the sacrifice responded to something worse, and the full truth of it, is revealed late. **Confirmed Q28 (Neonyne A+B, 2026-12-26):** Aevon offered/sacrificed their body as a trap/anchor; the entity killed the body taking the bait, and Aevon's consciousness remained trapped in the corpse anchoring it. After the sacrifice the mortal races fled Threnos outward and built the ring capitals (Exodus, Neonyne, 2026-12-26; see The Exodus from Threnos). Concealment/creation timing is private canon (gdd §23.4): built before Aevon offered their body as trap, sealed dormant beneath the Western sanctuary; never stated before the finale.
- Regrets the destruction caused by the gods; guilt over humanity inheriting the gods' mistakes.
- Believes humanity should eventually surpass the gods.
- Created Elyra (**Confirmed 2026-12-26**) **to protect the world from the outside entity** — a contingency weapon able to kill gods, free the trapped Supreme God, and absorb corruption. Concealment is private canon (gdd §23.4, above): built alone/secretly, no lesser god told, sealed dormant so gods could not control/weaponize her and the entity would not discover her.

**Supreme God Aevon [Confirmed name, Neonyne, 2026-12-26]**; working domain proposal: continuance itself (first light and last silence). Eight lesser gods, one element/domain each, four per post-Aevon philosophy label:

| God | Element / domain | Post-Aevon philosophy | Created/shaped under Aevon, or associated people |
|---|---|---|---|
| **Seraphine** | Radiance — dawn, mercy, beginnings | Protector-leaning | Humans |
| **Sylune** | Verdance — growth, wild life, instinct | Protector-leaning | Beastfolk |
| **Lirien** | Tide — memory, passage, the dead | Protector-leaning | None single; healers, guides of the dead |
| **Bramok** | Stone — craft, endurance, making | Protector-leaning (reluctant) | Dwarves |
| **Ashkar** | Ember — judgement, purification by fire | Purist-leaning | Dragons (allegiance later split) |
| **Thalor** | Storm — freedom, wrath, open sky | Purist-leaning | None single; later labelled Purist-leaning for valuing freedom from mortal claims, not cruelty |
| **Morvain** | Frost — stasis, preservation, perfect memory | Purist-leaning | Elves |
| **Vexara** | Void — absence, endings, silence | Purist-leaning | None; artificial beings built by ancient humans (Story Q27), not created by any god; Elyra separately created by Aevon |

Species association is association only — no exclusive territory, allegiance, capital ownership, or uniform species-wide belief; scattered association (Seraphine West, Sylune South, Bramok/Ashkar East, Lirien North/shore, Morvain North, Thalor unseated, Vexara ruins/endings) never makes a god a region's ruler.

**Unresolved divine details:** exact duties under Aevon, departure order/timing, any succession attempt, relationships beyond §22.3, exact Divine War chronology, specific battles/locations, exact species roles in the war.

## The Outside entity and corruption

**Confirmed origin:** Corruption existed **before** the Divine War. It originated **outside the world**. The gods unknowingly awakened it; they did not create it as a weapon or element. **Goal (Neonyne, 2026-12-26): it wants to consume/overwrite the world and make it part of itself**, transforming it into something resembling its own dimension.

**Confirmed nature (Neonyne, 2026-12-26):** The outside entity is an **intelligent predator, not a mindless force**. It hunts, learns, and can notice Elyra. **First notice (Neonyne Q24, 2026-12-26): it first notices Elyra when Nia dies at the end of Chapter 3 and Elyra's crystals destabilise.** **Why it hunts Elyra (Neonyne Q25 A+C, 2026-12-26): she can kill gods and free Aevon, AND she is a person, not prey — her personhood offends the predator. Absorbing corruption was not chosen as the primary offence.**

**Confirmed manifestation:** invisible corruption gradually changing beings and landscapes; dimensional rifts; distorted geography; monstrous transformations; reality-breaking phenomena. Corruption is **not an element** and must not look like a normal elemental effect: darkened/distorted ground, unnatural growth, environmental distortion, stronger effect reserved for boss encounters — visually distinct from Elyra's white crystal core/shards and crystal effects (white crystal reads as *her*, never corruption) and from Void.

**Confirmed relationship to Elyra:** Her crystal system can absorb and destroy corruption **at terrible cost**; it recognizes the outside entity as an ancient enemy; her body reacts violently to its presence; the entity considers her something that should never have existed; she was designed to kill beings that normally cannot die. Early corruption can be slowed/stabilized (and, per working proposal, severed/cleansed at terrible cost); full corruption is never reversed.

**Confirmed discovery:** The Supreme God concealed Elyra's capability from gods and entity alike. That concealment breaks at the end of Chapter 3: when Nia dies and Elyra's crystals destabilise, the entity first notices her (Neonyne Q24, 2026-12-26).

**Confirmed final manifestation:** The entity merges with the Supreme God's corpse, consumes/transforms it, and takes control; the Supreme God's consciousness remains trapped in the corpse, anchoring the entity there. It briefly manifests near the end before the final confrontation as a constantly changing mass of eyes, limbs, unnatural shapes, transforming anatomy — beautiful/horrifying angelic corpse corrupted beyond recognition. Detailed visual design beyond this is **Unresolved** until approved.

**Unresolved:** exact origin/identity of the outside entity; whether it can return after the ending (final warning says it *may* return; entity is pushed back beyond reality, not necessarily destroyed).

## The religious organization (world-facing summary; story detail in Story Bible)

**Confirmed:** A church grown from the Exodus roads' sanctuary-/waystation-keepers, later centralized under a supreme religious leader, local shrines/priests still serving villages; it never owned the ring capitals. **Doctrine (Neonyne, 2026-12-26): the church worships all gods as a pantheon** — not Supreme-God-only, and humanity replacing the gods is not official doctrine. **Story Q30 (delegated, Muse decision, 2026-12-26): the church is split three ways over Elyra — **protect** her (Selene's circle), **hunt** her (the scouts, including Captain Vey, following orders), and **use** her (Father Corvin's loyalists, pursuing his secret divine-power/human-control agenda). Official doctrine remains pantheon worship of all gods — Protectors and Purists alike are within the pantheon; the split is over Elyra, and Corvin's agenda is secret/personal, not doctrine. The church is never monolithic.** Members interpret Elyra differently — holy weapon, abomination, research/capture subject, key to restoring the world. In Ch.3 Captain Vey's scouts **accuse** Elyra as divine weapon/abomination under orders — a claim she can doubt, not a confirmation (gdd §23.1); Maren privately confirms his suspicion for himself and says nothing. **Father Corvin (previous leader, bounded knowledge, gdd §23.2)** believes gods were flawed, wants to harness divine power under human control, is secretly a human artificially enhanced with divine power, and knows only partial records — a divine weapon able to kill gods exists and can be controlled/used; he does not know Aevon created her, the motive, the trapped consciousness, or the entity's nature. The sealed reliquary that partially corrupts Maren (opened with his healing hand after he leaves Ch.4 to chase the records; Ch.6 unsent letter, Ch.7 missing page) is Corvin's trap (gdd §24.7). Corvin is defeated in the Ch.9 multi-phase boss fight, enhancements progressively revealed then burned out; **he lives confined to waystation service, Vey becomes road-warden (gdd §25.5–25.6)**. **Selene (successor, bounded knowledge, gdd §23.2)** — woman in her 30s, calm/intelligent/diplomatic/elegant — believes from fragmentary prophecy/records Elyra is humanity's hope and must confront the Supreme God; she does not know Aevon created her, the motive, the trapped consciousness, or the entity's nature. Her vow: never make a weapon of a person by laying destiny on her — she withholds interpretation/framing, never safety facts. First contact Ch.6 dead-drop; she takes power Ch.9, remains in power through the ending, and is a warm older-sister ally who treats Elyra as an equal. **Names settled by delegation (2026-12-26):** Father Corvin, Selene. **Unresolved:** church's exact influence over kingdoms (non-canon proposal only).

## Sanctuaries, bosses, dungeons (world rules)

**Confirmed sanctuaries:** Provide healing, repair, saving, skill management, skill-tree resets (resets only here), fast travel between discovered sanctuaries. Some are corrupted and must be cleansed; story events can threaten them; cleansing permanently restores safe zone and all functions. Resting respawns regular enemies, never defeated bosses. Anti-farm rules (Neonyne, 2026-12-25): no respawn inside safe radius/in sight/on the player; re-rest respawn gated by minimum time and/or leaving radius + travelling minimum distance; rare-variant rolls at spawn generation under the same gating, not per rest press. **Death always returns Elyra to the last sanctuary** (dungeons and everywhere) **as a gameplay rule only (Neonyne, 2026-12-26) — no in-world/lore explanation, and story/dialogue/characters must not reference respawning or death-return**; dungeon progress is lost; story, crystal, and bestiary progress are kept; defeated bosses stay defeated. Sanctuary healing/repair/saving/rest remain in-world functions. Exact sanctuary count/locations **Unresolved**.

**Confirmed bosses:** Main bosses are important to the fixed story, can reveal major memories/abilities, have distinct patterns; Chapter 1 boss is the corrupted battlefield remnant (design/attacks Unresolved). Optional bosses are hidden in world/dungeons, can be encountered early, have environmental danger warnings, reward unique crystal skills/abilities and rare materials, and some require specific elements/combo strategies/pattern understanding. **Everything scales, including optional bosses** (Neonyne, 2026-12-25, superseding fixed difficulty): danger comes from data-driven level offset, mechanics/phases, hostile environment, and warnings — never from refusing to scale. Exact optional-boss roster **Unresolved**.

**Confirmed optional dungeons:** Procedurally generated from handcrafted rooms arranged randomly, not fully random geometry. Difficulty, enemy strength, and rewards increase with depth; final boss guards the deepest reward room; unique and rare recurring dungeon bosses; rewards are crystal upgrades/rare materials, never conventional weapons/armor. Room pools, connectors, depth bands, rare-variant depth threshold, scaling, and reward tables are validated, seed-reproducible dungeon-profile data. Rare variants appear in dungeons only on deeper levels and strengthen with depth. Dungeon locations **Unresolved**.

**Confirmed enemy knowledge (lore-facing):** Weaknesses are not revealed automatically; attacking analyzes an enemy and gradually reveals weaknesses/resistances (Q186). Fully analyzed enemies show weaknesses highlighted on them and are permanently recorded in a bestiary accessible only outside combat, with weaknesses, resistances, basic stats, and locations as region + named spawn areas + spawn conditions — never misleading pinpoint guaranteed-spawn points, especially for rares. No defeat counts. Rare variants: different appearance, stronger stats, ~5% random replacement in their regions, more XP/better materials, subtle-but-readable glow/colour shift perceptible at phone size, identified by appearance with **no marker** (no icon, nameplate change, outline, or sound sting), deeper-dungeon only, stronger with depth, and (Q200, decided yes) rarely drop unique materials found nowhere else — never a progression farm gate.

**Confirmed progression frame:** Traditional levels improve health, attack, energy, mobility; XP from combat, exploration, quests, dungeon completion; enemy levels always displayed; enemies scale with Elyra within regional min/max bands. No conventional weapon/armor gear — rewards are crystal upgrades/materials. Exact XP curve/formulas **Unresolved**.

## Mystery pacing — do not reveal early

Review dialogue, UI text, bestiary entries, item/material descriptions, environmental storytelling, and asset naming against this list before anything ships in any slice:

- Elyra's creator, motive, and private-canon concealment (gdd §23.4: Supreme God created her to protect the world; Elyra learns it only in the finale Ch.12, told by Aevon; hints allowed, no earlier confirmation; Selene/Corvin/Maren knowledge is bounded per gdd §23.2 and Vey's Ch.3 naming is accusation, not confirmation).
- Timing of Elyra's creation/concealment (private canon gdd §23.4, never stated before the finale; Q28 settled: Aevon offered body as trap/anchor, entity killed body taking bait, consciousness remained trapped anchoring it; Elyra's finale kill/free removes the anchor).
- Her purpose beyond the caps ("made to kill a god" Ch.5, partial Ch.8, free choice Ch.11, creator/motive Ch.12: protect the world, free trapped Aevon, absorb corruption).
- The battlefield's true history.
- The full history/chronology of the Divine War.
- What the Supreme God knows (including the concealment and its reasons).
- The Outside entity's origin and corruption's true cause, beyond the settled facts (2026-12-26) that it is an intelligent predator, not mindless, wanting to consume/overwrite the world and make it part of itself — including why Elyra offends it (settled Q25 A+C: god-killing/freeing Aevon + person not prey). (First-notice timing settled Q24: end of Ch.3, when Nia dies and Elyra's crystals destabilise; do not reveal this to Elyra early.)

Memories reveal past, purpose, divine connection, and original form progressively. Preserve Elyra's eventual freedom to choose her own purpose in every reveal.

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

## Guardrails — never break silently

- Do not contradict that the Supreme God created Elyra (2026-12-26) or that they are dead with consciousness trapped in the entity-controlled corpse (2026-12-26), confirm the creator before the finale (Ch.12, told by the Supreme God; hints allowed, no earlier confirmation) or reveal the death state early, or change her locked appearance/identity without approval.
- Do not branch the main story, flatten Protectors/Purists into pure good/evil, or cure/reverse full corruption.
- Corruption is not an element; Void ≠ corruption; corruption visuals ≠ Elyra's white crystals.
- Species concentrations are real but never exclusive (delegated decision, 2026-12-26): minorities/dissenting communities everywhere, first encounter ≠ homeland, dragons East concentration exception; broad cultures are tendencies, populations are mixed. Races began together in Threnos; gods began together under Aevon and scattered — neither peoples nor gods own a region/species, and Protector/Purist are philosophies, not blocs.
- Everything scales (including optional bosses); death → last sanctuary (gameplay only, never referenced in story); bosses never respawn.
- Rare variants unmarked; bestiary outside combat only, no defeat counts, no pinpoint spawn claims.
- Ultimate self-damage never punishing/lethal, never below 1 HP.
- Working-canon proposals are revisable and not original Q answers; remaining §20 assistant proposals are non-canon until Neonyne confirms them (World Q49 concentrations settled 2026-12-26 by delegation).
- Unresolved items stay open until Neonyne approves them; author proposals explicitly, never smuggle them in as canon.

**God names (delegated Q26, Muse decision, 2026-12-26): Sylune, Lirien, Bramok, Ashkar, Thalor, Morvain, and Vexara are confirmed canon** — kept because they are distinct, pronounceable, and element-readable. Seraphine was already confirmed.

**Story Q31 (Neonyne, 2026-12-26): Seraphine protects Elyra secretly — not openly.** **[Superseded in part by gdd §24.6]** recognised by Elyra alone in Ch.9; exact form/motive remain open.

**God stances toward Elyra (Story Q31 Neonyne + delegated Q32 Muse decision, 2026-12-26):** Seraphine secretly protects her (not openly; recognised by Elyra alone Ch.9, form/motive open); Sylune is neutral-life — helps only if Elyra protects the living; Lirien is sympathetic, a grief/memory ally; Bramok tests her worth and respects endurance; Ashkar hunts her as an abomination; Thalor is opportunistic, wanting her as a weapon against the entity; Morvain wants cold containment — freeze/seal her; Vexara wants to use Elyra against the entity, then discard her. Individual stances, never Protector/Purist blocs.
**Story Q33 (Neonyne, 2026-12-26): Elyra kills corrupted gods and one normal (uncorrupted) god in the story, plus Aevon's corpse in the finale (freeing Aevon/removing entity anchor). Delegated Q34 (Muse decision, 2026-12-26): the normal god is Ashkar (Ember) — he hunts her as an abomination, refuses to stop, and she kills him in defence of people; the world reacts with fear. Corrupted gods (plural) are separate from Ashkar.**

**Story improvements approved (Neonyne, 2026-12-26 — small-detail canon, Muse handles details):** (1) Nia ordinary life before death: meals, jokes, naming, Elyra's first food (Sister Alba first meal) come before end-of-Ch.3 death so attachment/grief land. (2) Elyra chooses name Elyra again herself at the Ch.9 grave prologue, not only receives it. (3) Maren guilt arc: suspects, says nothing, corrupted arm/hand + lost healing magic is price. (4) Ashkar kill cost: Ember region loses warmth/protection, people fear Elyra. (5) Seraphine secret help leaves clues player notices before Elyra; recognised by Elyra alone Ch.9 (gdd §24.6), form/motive still open. (6) Entity learns: mimics Nia voice (Ch.8 ending beat) then shape (Ch.10) wrongly, predator mimicking prey; never true resurrection/return. (7) Regions visibly change after god deaths and corruption cleansing, not static. (8) Ending quiet life echoes first meal with Sister Alba. No creator early reveal, no respawn story reference.

**Capitals and settlements (delegated small-detail canon, Muse, 2026-12-26) — the Exodus ring around Threnos (Exodus core confirmed, Neonyne, 2026-12-26; see The Exodus from Threnos for shared Center life, routes, founding reasons, wars, blame myths, church role, and ending return):** **West — Aldenmere**, ruined post-exodus capital (human-concentrated, never exclusive), no king, scavengers/church villages in outer districts, remnants/corruption inside; settlements **Briarford** (Sister Alba, first meal), **Millow** (farming, Tomas Reed local one-scene trade — demoted, gdd §24.10), **Veywatch Post** (church scouts/Captain Vey). **South — Kharum Gathering**, no permanent capital, seasonal clan gathering around communal pots/story fires/hunt-law; **Thornpaw Camp** (Runa), **Slowriver Hollow** (Old Fen, demoted one-scene local), **Dustmarket** (Pip). **East — Karadun Forge-City**, dwarf terraced forge-city, guilds/lifts/fortress law, dragons negotiated at high gate, forges colder after Ashkar; **Emberstep** (Branka), **Liftgate** (Master Odo, demoted one-scene local; function merged into Branka's guild), **Goldspine Roost** (Kaizhar). **North — Lirathen Archive-City**, elf archive-city on frozen lake, memory-keepers/healers of dead, black ice; **Palewood** (Letha), **Exile's Rest** (Soren, demoted one-scene local; function merged into Letha's archive), **Tidewatch Shore** (Mother Yara, demoted one-scene local; function merged into Lirien shrine). **Center — Threnos**, ruined divine capital, Aevon corpse/entity anchor finale-gated, mixed survivors, ending memorial/garden not empire; **Garden Rows** (Jun/Sol), **Asha's Sanctuary** (name/lore retained; Warden Asha demoted one-scene local, sanctuary keeping merged into Jun), **Crater Market** (mixed scavengers/pilgrims). Exact map positions remain open; route/gating is settled (gdd §22.6/§24.8: East high pass closed to a god-killer after Morvain Ch.7 until Kaizhar's terms reopen it Ch.10; closed pass visible/explained, never an invisible wall); concentrations never exclusive.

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
   boundaries. Blind test run (gdd §25.11): 26/34 (76.5%) name-stripped without cast functions, gods 16/16, watch Pip/Sol/Jun; retest with speaker functions before any rewrite. Text only, no voice acting; Chapter 1 dialogue v1 exists in Ink, later chapters are not authorised.
6. **Side quests** in `content/side-quests-and-environment.md`:
   **[Superseded by gdd §24.10]** the earlier 3-per-region (15) plan is
   cut to **2 per region (10)**, 5 retired IDs listed there; theme
   mirrors, reason+task+visible change, stable IDs, rewards
   crystal/knowledge/access/world only, no gear/branch endings.
7. **Environmental briefs** same file: first area detailed layers/props
   who-why/subtraction/item descriptions/barks/codex authors + per-region
   briefs. Props without evidence brief are random — brief before greybox art.
8. **Entity beats + unstacking.** Arc I unnoticed (Ch.3 killer not sent
   by entity; first notice destabilisation Q24) → Arc II testing (presses
   allies/sanctuaries, counters spammed skills, sound-only mimicry,
   reaches Morvain/Thalor) → Arc III hunting person (Nia voice wrongly
   refused as Ch.8 ending beat → shape refused Ch.10, Thalor adapted
   weapon Ch.11, Aevon-mimic
   before real Aevon apology/freedom Ch.12). Moves: Selene contact Ch.6
   dead-drop; Aegis Bloom Ch.5 Sylune; Stormstep Ch.6 Thalor trial;
   records split Ch.7 fragment/Ch.9 confession; Maren return Ch.9 church
   chapter (presence Ch.1–4, letters/marginalia/missing page/unsent
   letter, herbal healer Ch.10–12+epilogue); **[Superseded by gdd
   §24.3]** grave visit + choosing the name Elyra again is the Ch.9
   quiet prologue, not stacked into Ch.8; Ch.8 is Tidebound + Eclipse
   Requiem climax alone (+Aurelith fragment, partial purpose);
   catastrophe spread Ch.10–11.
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
Aurelith+Eclipse, partial purpose, creator withheld, Nia-voice mimicry
refused as ending beat); 9 Hollow Choir (West grave prologue — Elyra
chooses her name again — then church lands: Maren return/confession,
Corvin boss, Selene power, Seraphine's protection recognised by Elyra
alone);
10 Dragon's Terms (kill Ashkar defending people, Nia shape refused);
11 Capital of Ruin (kill corrupted Thalor, Vexara refused, free choice);
12 Corpse of God (Aevon-mimic refused, creator revealed by Aevon,
kill/free → absorb → lose powers, quiet epilogue). Older Ch.13–15 /
finale Ch.12 references map to this outline; renumber in one pass
when editing those sections, do not author from old numbering.

## Story review fix-all 12 (delegated 2026-12-26)

Full text gdd-canon §24 (wins on conflict). This document's body and appendix were synced to gdd §22.6/§23/§24 on 2026-12-26 (no claim is made here about other documents): Severance limit; Ch.8/9 unstacked; Nia's Briarford life/Alba aunt/Maren escort; Ashkar open challenge not massacre; Morvain world reaction + Seraphine Ch.9 recognition; Maren corruption = Corvin reliquary opened with healing hand; route/gating Ch.7→10; Elyra soup/table want; cast demotions + 10 side quests + compact voice cards; finale player verbs + absorption body cost; travelling-alone epilogue deleted.

## Story completion (gdd §25, delegated 2026-12-26) + redesign (§26)

12-chapter story complete as authored outline; only deliberate
mysteries remain (entity origin/return, Seraphine form/motive).
Bosses/trials: Ch.1 remnant, Ch.2 Gate-Widow of Aldenmere (laid
down as grave marker), Ch.3 Ashwing corrupted grave-wyvern (not a
true dragon; survives, optional Ch.9 return), Ch.4 Thornmother
(tethers severed, she lives scarred), Ch.5 Ashkar hunt-standard
remnant, Ch.6 Drowned Counterweight (Stoneheart hold, then
Stormstep rift-wind gallery), Ch.7 corrupted Morvain, Ch.8 no boss
— Echo of Aurelith trial, Ch.9 Corvin (lives, waystation
confinement; Vey refuses final hunt order, becomes road-warden),
Ch.10 Ashkar, Ch.11 corrupted Thalor (Vexara refused; free-choice
verbs serve-then-open), Ch.12 Aevon corpse (mimic calls her
Aurelith/offers obedience; real Aevon calls her Elyra/offers
freedom). Naming staging §25.7; Ch.5 "made to kill a god" source =
remnant hunt-brand fragment; dead-drop = meal-token exchange,
Maren letter via Dustmarket caravan tally; Seraphine clues Ch.1
light stays lit / Ch.5 sanctuary lights early / Ch.9 missing
register page; epilogue table Maren/Alba/Selene/Jun/Sol, Vey on
road, Corvin at waystation. Elyra appearance per §26 porcelain
mourner, white crystals — old bob/halo/red-core is history only.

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
