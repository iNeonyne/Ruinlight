# Eclipsia — Master Game Design Document

**Canon imported:** 2026-12-26, from `~/workspace/ruinlight-design/gdd-canon.md`
(consolidated Q1–Q200 + World Q1–Q50 + §20 non-canon proposals + §21 agent
instructions + §22 user-authorised working-canon proposals + Neonyne's later
decisions through 2026-12-26). That file remains the source of truth on any
conflict; this master is the complete working summary. Detail lives in
`01_LORE_WORLD_BIBLE.md`, `02_STORY_BIBLE.md`, `03_GAMEPLAY_SPEC.md`,
`04_ART_ASSET_BIBLE.md`, `05_TECHNICAL_DESIGN_UNITY.md`,
`06_ROADMAP_AND_ACCEPTANCE.md`, `07_DECISIONS_NEEDED.md`, and `docs/source/`.

**Labels used throughout:**

- **[Confirmed]** — original Q/World-Q canon or a later explicit Neonyne decision.
- **[Working]** — user-authorised working-canon proposal (§22, 2026-12-25, plus
  Elyra rename 2026-12-26). Build/write from it; Neonyne may revise it; it is
  not an original Q answer and never overrides confirmed canon.
- **[Unresolved]** — genuinely open; do not invent silently.
- **[Non-canon]** — assistant-proposed (§20); not approved fact.

**Title:** Eclipsia **[Confirmed, 2026-12-26]** (formerly Ruinlight; §22.1
proposal to keep Ruinlight is superseded). Repository `iNeonyne/Eclipsia`.
**Genre:** dark-fantasy action RPG. **Story:** fixed authored main story, no branching player-choice storyline **[Confirmed]**. **Chapter count is not a hard limit (Neonyne, 2026-12-26): Muse is free to change the chapter count/structure as the story needs; the 12-chapter/3-arc plan (Arcs I 1–4 / II 5–8 / III 9–12, delegated fix-all 2026-12-26) is the working outline, not locked canon.**
**Presentation:** isometric dimetric pixel art for now; side camera parked as
a later authored option outside demo scope **[Confirmed, 2026-12-26]**.
**Engine:** Unity + C#, project `~/workspace/ruinlight-demo`; Godot stopped,
reference/reusable-assets only **[Confirmed, 2026-12-26]**.
**Platform/controls:** Android, POCO X6 Pro 5G; touch joystick + buttons,
keyboard fallback. **Performance target:** 120 FPS render + 60 Hz combat
simulation, interpolation, ~120 ms input buffering **[Confirmed]** — target,
not yet POCO-proven.
**Current gate:** Gate 1A (formerly Phase 1A), Chapter 1 *Ashes of the
West*, Western Awakening Battlefield slice — split into **1A-Greybox**
(playable proof, placeholder allowed if labelled) then
**1A-Production** (production art/audio, POCO verdict); C1 passes only
at 1A-Production (doc 06). Full-game GDD scope does not inflate the demo; demo scope
does not shrink the GDD **[Confirmed]**.

---

## 1. High concept, themes, tone **[Confirmed]**

An android girl awakens on an ancient battlefield among the
remains of thousands of soldiers, with no memories and no knowledge of her
creator. Creator **[Confirmed, Neonyne 2026-12-26]: the Supreme God**
(supersedes earlier unknown-creator canon), who created her **to protect
the world from the outside entity** — a contingency weapon able to kill
gods, free the trapped Supreme God, and absorb corruption. **Reveal [Confirmed, Neonyne 2026-12-26]: Elyra learns the Supreme God created her only in the finale (Ch.12), told by the Supreme God themselves; earlier hints are allowed, but no confirmation before then (Neonyne, 2026-12-26).** Concealment is **private canon** (gdd §23.4): Aevon built her alone/secretly during the Divine War before offering their body as trap, told no lesser god, and sealed her dormant/memory-partitioned beneath the Western sanctuary at low output. She was designed able to kill beings that normally cannot die in order to **protect the world, free the trapped Aevon, and absorb corruption** — not created simply to kill the Supreme God. The game follows her discovery
of the world, her identity, and freedom to choose a purpose beyond the one
assigned to her.

World ingredients: fallen medieval kingdoms, gothic fantasy, post-apocalyptic
fantasy, cosmic horror, beautiful natural landscapes corrupted by an outside
force, ancient divine civilization and forgotten technology. Gameplay combines
fast action combat with tactical ability management, elemental interactions,
enemy observation, and skill combos.

Themes: identity and purpose; humanity versus artificial life; sacrifice and
redemption; consequences of divine conflict; freedom from one's intended
purpose; hope after destruction; whether created beings can surpass their
creators. Tone: tragic, mysterious, hopeful, bittersweet.

First-area look **[Confirmed, locked 2026-12-26]**: warm cracked stone
battlefield, white marble ruins/columns with vines, golden sanctuary shrine,
navy banners with red cross, helmets/shields/swords among remains, green
reclaiming grass, purple corruption pools visually distinct from Elyra's
white crystal core/shards. Reference:
`~/workspace/ruinlight-design/first-area-style-reference.webp`.

## 2. Protagonist

### Identity **[Confirmed]**

- Android girl, wakes nameless and memoryless on the Western
  battlefield, not knowing her creator. Creator: **the Supreme God**
  **[Confirmed 2026-12-26]**.
- Designed able to kill beings that normally cannot die; purpose: protect
  the world from the outside entity, free the trapped Aevon, absorb
  corruption (finale wording, gdd §23.9).
- **Creator:** the Supreme God created Elyra **[Confirmed, Neonyne
  2026-12-26]**, superseding the earlier "creator unknown / never state
  the Supreme God created her" restriction. **Motive [Confirmed,
  Neonyne 2026-12-26]: protect the world from the outside entity** — a
  contingency weapon able to kill gods, free the trapped Supreme God, and
  absorb corruption. **Reveal [Confirmed, Neonyne 2026-12-26]: Elyra learns the Supreme God created her only in the finale (Ch.12), told by the Supreme God themselves; earlier hints are allowed, but no confirmation before then (Neonyne, 2026-12-26).** Concealment is private canon, finale-only reveal (gdd §23.4/§24).

### Name **[Confirmed/Working]**

- Nia gives her a soft, human temporary name; she recovers the Aurelith
  fragment in Ch.8 and **chooses the name Elyra again herself at the
  Ch.9 grave prologue**, keeping it as tribute and as her own choice
  **[Confirmed/gdd §24.3]**.
- Kept name **Elyra**, original name **Aurelith** **[Working; Elyra decided
  2026-12-26 replacing Mira]**. Naming staging settled (gdd §25.7);
  Chapter 1 dialogue v1 is drafted in Ink and is the only authorised dialogue source so far — do not invent or extend later-chapter lines.

### Appearance **[Confirmed, production v3 colder/less-gold — Neonyne approved 2026-12-26]**

Latest approved production v3, colder/less-gold: short white bob,
half-lidded red eyes, flat mouth, pale porcelain skin, thin muted
antique-gold halo circlet + red forehead gem, round antique-gold ear
units, black segmented armour dress with gunmetal/silver trim (gold
only on halo/ears/belt clasp), purple lining only, red chest gem,
mechanical gloves/legs, white floating crystal shards on a separate
layer. Purple = lining only; red = eyes/gems only. The A3 Cloak
Wanderer / porcelain-mourner twin-tail design and v2 are superseded
history (gdd-canon §26). The integrated 48-frame sheet is a base
8-direction idle/walk set, not the complete 109-frame character
deliverable. Do not redesign without approval; identity sheet and
turnaround remain the gate for future production batches.

Per-character consistency is a hard rule for Elyra and every major character:
same face, hair, outfit, colours, proportions across directions, expressions,
animations, concept, sprite, UI portrait. Cross-cast consistency too: shared
pixel scale/PPU, foot pivot, outline, light, palette harmony. Production
scale: hero body 48×72 px in 96×128 px cell, one PPU game-wide (48),
foot-centre pivot, integer scaling/nearest-neighbour **[Confirmed]**.
Directional pixel sprite parts on a rig, 16 directions for Elyra/major
bosses. White/light presentation QA at phone size for every character/UI/VFX.

### Personality **[Confirmed]**

Beginning: cold, reserved, little understanding of emotions, distant,
instinctively protective. Ending: still quiet/reserved, more expressive and
emotionally human, understands relationships and loss, chooses her own
purpose rather than following programming. **Body / ordinary life [Confirmed, Neonyne 2026-12-26]:** Elyra can eat, drink, and rest, and she learns to enjoy food and rest as part of becoming a person — not merely as optional functions or bodily needs (Neonyne, 2026-12-26).

## 3. Crystal weapon system **[Confirmed]**

Floating crystal shards are part of Elyra's body, telekinetically controlled:
split, recombine, reshape into swords, spears, bows, shields and other forms,
offensive and defensive. Melee crystal shards are the core weapon. Not
ordinary equipment.

- **Crystal forms (gdd §27, Neonyne 2026-12-26; supersedes "no manual
  weapon switching"):** shards assemble into **Dual Blades** (Radiance,
  Ch.1), **Sword** (Ember, Ch.2) or **Scythe** (Void, Ch.4), each with
  its own basic chain, 3 skills and a form-enhancing ultimate (Ch.8).
  Tap Form to cycle unlocked forms (0.35 s morph, 1.0 s switch cooldown,
  no i-frames); cooldowns persist across forms, ult gauge shared,
  ultimate locks the form. Placeholder art only for forms for now.
- System begins damaged and partly locked. Crystals repair/regenerate with a
  dedicated energy resource. Severe damage shows visible mechanical/body
  damage; at critical health she becomes more aggressive/desperate.
- Ultimate transformation temporarily enhances all crystal abilities, armour
  transforms, original divine-weapon design becomes visible, terrifying and
  unstable — it represents her original divine-weapon design. More of the original form is
  revealed as memories return. When it ends, visible body damage remains and
  crystal energy repairs it.
- Ultimate self-damage **[Confirmed balance rule]**: modest, capped tuning
  data, never punishing, never lethal, never below 1 HP by itself, no
  permanent loss; upgrades reduce it. Using the ultimate must always feel
  worth it.
- Ultimate upgrades: duration, damage/effectiveness, reduced body damage.

## 4. Elements, skills, abilities

### Elements

- Every crystal form/skill has a permanently fixed element **[Confirmed]**.
  Player cannot equip, change, or upgrade-change a skill's element. Each
  element has different forms/skills.
- Elements are built into her by her creator, the Supreme God (2026-12-26)
  and locked; they draw on divine domains and eventually span both
  post-Aevon philosophies (Protector and Purist). A relic/remnant/memory/
  sanctuary is the **key that resonates an unlock, never the source, and
  no god grants her power** (gdd §23.8); each unlock resonates and that
  god notices **[Confirmed]**.
- Roster of eight **[Working]**: Radiance, Verdance, Tide, Stone
  (Protector-associated); Ember, Storm, Frost, Void (Purist-associated).
- **Corruption/the Outside is not an element [Confirmed]** and must never
  read as one; Void (divine absence/endings) is distinct from corruption.
  Corruption visuals stay distinct from Elyra's white crystal core/shards.

### Loadout **[Confirmed structure; Working exact kit]**

Per crystal form (gdd §27): **3 skills + 1 form-enhancing ultimate** on
the HUD (basic/dash/3 skills/ult + Form button; no fourth skill button).
Individual cooldowns persist across forms, no shared normal-skill energy
pool, ult gauge shared. Form unlock grants basic chain + Skill 1;
Skill 2/3 via crystal/skill-tree milestones in the same arc; ultimates
unlock through the Ch.8 major memory. Optional-boss unique abilities
integrate as combo finishers/major-ability variants, never a fourth
button **[Working]**.

| Form | Element / unlock | Skills (S1/S2/S3) | Ultimate (Ch.8) |
|---|---|---|---|
| **Dual Blades** | Radiance, Ch.1 | Dawnbrand Arc / Twinfall Cross / Radiant Waltz | Eclipse Requiem: Twin Seraphim |
| **Sword** | Ember, Ch.2 | Cinder Halo / Emberfall Cleave / Forgeheart Aegis | Eclipse Requiem: Cinder Sovereign |
| **Scythe** | Void, Ch.4 | Umbral Lance / Reaper's Toll / Grave Orbit | Eclipse Requiem: Pale Harvest |

### Skill trees, combos, memories **[Confirmed]**

- Three trees: Offensive, Defensive, Mobility; linear + optional branching.
  Resets only at sanctuaries.
- Flexible skill use; certain authored sequences trigger special attacks, not
  every combination. Tree displays connections; players learn via
  experimentation, visual cues, tutorials, combat challenges.
- ~5–7 major abilities total. Major memories permanently unlock combat
  abilities; smaller memories reveal lore/personality. Keys: major boss
  fights, divine ruins, relics, story events (key, not source — above).
  Purpose is capped progressively: "made to kill a god" Ch.5, partial
  Ch.8, free choice Ch.11, creator Ch.12 only.
- Six major abilities **[Working]**, carrying remaining elements without new
  buttons: **Corruption Severance** (Ch.3; severs slow, anchored
  corruption in places/objects/remnants, channelled at crystal cost —
  shown on the corrupted sanctuary pool; it **cannot purge fast
  corruption in a living body**, which is why Nia cannot be saved,
  gdd §24.2; never reverses full corruption); **Aegis Bloom** (Verdance,
  Ch.5, Sylune resonance; shield Elyra/allies, restore repair energy on
  perfect play); **Stoneheart Guard** (Stone, Ch.6; crystal shield
  no-parry modifier: absorbs one hit, staggers/opens combo); **Stormstep** (Storm,
  Ch.6, Thalor's trial — the opening corruption later uses; dash-strike,
  extra dash charge, Storm echo through marked enemy); **Frostveil**
  (Frost, Ch.7; dash Frost echo slows/freezes attackers (no perfect-dodge verb), Frost echo);
  **Tidebound Recall** (Tide, Ch.8; recall shards through enemies,
  clean combo partially refunds last cooldown). Eclipse Requiem unlocks
  Ch.8 as that chapter's climax alone (gdd §24.3).

## 5. Combat **[Confirmed]**

Philosophy: fast action + tactical skill management + elemental knowledge +
enemy observation + dodging/counters + skill sequences/combos. Rewards
timing, awareness, understanding enemy behaviour. Dash and soft auto-aim are
core feel systems.

Three separate systems, never merged:

1. **Normal skills** — individual cooldowns, no shared pool.
2. **Crystal repair** — dedicated energy to repair/regenerate crystals.
3. **Ultimate** — separate gauge and duration. Gauge fills through
   consecutive attacks without taking damage, skill combos/chains, perfect
   dodges, counters.

Enemies have elemental weaknesses, resistances, defensive patterns encouraging
specific elements/combo routes. Weaknesses are not revealed automatically.

### Enemy analysis and bestiary (Q186–Q191) **[Confirmed]**

- Attacking automatically analyses an enemy, gradually revealing weaknesses
  and resistances. No separate scan button unless later decided.
- Fully analysed enemies have weaknesses highlighted directly on them;
  weaknesses/resistances are permanently recorded in the bestiary.
- Bestiary accessible **outside combat only**. Entries: elemental weaknesses,
  resistances, basic stats. Locations shown as region + named spawn areas +
  spawn conditions — never misleading fixed pinpoints implying guaranteed
  spawns, especially for rares. **No defeat counts.**

### Rare variants (Q192–Q200) **[Confirmed]**

- Different appearance, stronger stats; randomly replace normal enemies in
  their regions at ~5% spawn chance.
- More XP and better upgrade materials. **Q200 decided yes (2026-12-25):**
  rare variants can rarely drop unique materials found nowhere else — a
  pleasant surprise, never a progression farm gate.
- Visual difference subtle but genuinely readable at phone size (glow/colour
  shift with shape/glow redundancy, not colour alone). Identified by
  appearance only: **no marker, icon, nameplate change, outline, sound sting.**
- In dungeons only on deeper levels, stronger with depth. Dungeon-specific
  spawn chance **[Unresolved]**.

## 6. Progression and scaling **[Confirmed]**

- Traditional levels improving health, attack power, energy, mobility.
  XP from combat, exploration, quests, dungeon completion. Exact curve and
  formulas **[Unresolved]** (tuning data).
- Levels + crystal progression; **no conventional weapon/armour gear.**
  Rewards: crystal upgrades, materials, memories, abilities, map fragments,
  sanctuary restoration.
- Enemy levels always displayed above enemies. Enemies scale with Elyra's
  level within regional min/max bands. **Everything scales, including
  optional bosses [Confirmed, 2026-12-25]**, superseding fixed optional-boss
  difficulty. Danger comes from data-driven level offset, mechanics/phases,
  hostile environment, and environmental warnings — not fixed-level walls.

## 7. World (World Q1–Q30) **[Confirmed]**

One enormous continent surrounded by oceans, mostly connected land divided by
mountain ranges, enormous lakes, inland seas; varied climates; corruption
distortions throughout. Open-world exploration with optional bosses and
procedural dungeons. Geographical centre: ruins of the ancient divine
capital, physically destroyed in the Divine War, surrounded by corrupted
wilderness, ruined settlements, ancient battlefields. Central Region is most
dangerous: dead forests, corrupted wilderness, ruined divine cities,
battlefields, enormous craters, reality distortions, dimensional rifts.

Five regions, separated by natural barriers:

- **North:** dense ancient forests, snowy valleys, forgotten ruins.
- **South:** dry badlands, warm forests, abandoned kingdoms.
- **East:** vast mountain ranges, deep valleys, ancient fortresses; dragons
  primarily in hidden Eastern mountain territories.
- **West:** coastlines, open plains, ancient settlements. Game starts here.
- **Central:** destroyed divine capital and corrupted surroundings.

### The Exodus from Threnos **[Confirmed core, Neonyne, 2026-12-26; small details delegated]**

The mortal races once lived **together in the Center, in and around
Threnos**, the divine capital — one shared home, not separate exclusive
homelands. Shared life meant mixed households and families, common markets,
pantheon shrines and festivals, and mixed work crews keeping the roads,
bridges, and sanctuaries that joined the Center to the outer lands.
Dragons belonged to that shared Center order too — present in and around
Threnos, not confined to city streets — before most withdrew to the
hidden Eastern peaks in the flight (the concentration exception below).
Artificial beings are the distinct later case (built by ancient humans with
divine technology, Story Q27), not an original Threnos race; they are free
people scattered everywhere now, including the Center.

**Sequence:** shared Threnos under Aevon's order → Divine War breaks that
order → Aevon's sacrifice → mortal Exodus and the gods' separate ways in
parallel → ring capitals → mortal wars and blame myths. After
**Aevon's sacrifice** — Aevon offering their body as trap/anchor for
the outside entity, which killed the body and left Aevon's consciousness
trapped in the corpse — the survivors **fled outward from Threnos and built
new capitals in a ring around the ruined Center**:

- **West — Aldenmere (humans):** open plains, coast, and farmland, with
  marble to rebuild in a familiar classical style and the sea as a last
  escape if corruption followed. Founded as a western echo of Threnos;
  later wiped out by corruption centuries ago and now a ruined capital
  with no king.
- **South — Kharum Gathering (beastfolk):** warm forests, springs, and
  hunting grounds, away from stone courts and divine hierarchy. The clans
  refused to recreate Threnos, so their capital-equivalent is a seasonal
  gathering around communal pots, story fires, and hunt-law — no permanent
  capital and no throne.
- **East — Karadun Forge-City (dwarves, with dragons above):** defensible
  mountain valleys, ore, and stone for craft. Terraced forge-city of
  guilds and lifts, with dragons negotiated with at the high gate.
  Dragons' hidden Eastern mountain concentration is the confirmed
  exception; their allegiance later split.
- **North — Lirathen Archive-City (elves):** ancient forest, lakes, and
  quiet distance in which to preserve what was carried out of Threnos.
  Archive-city on a frozen lake, kept by memory-keepers and healers of
  the dead.
- **Center — Threnos:** left ruined. No race rebuilt or claimed it as a
  successor capital; corruption, rifts, Aevon's corpse, and mixed
  survivors remain there.

Four old shared roads ran like spokes from Threnos to the ring capitals,
joined by a ring road between the outer regions; sanctuaries and bridges
along them were kept in common before the Exodus, and each capital later
kept (or neglected, taxed, or fought over) its own stretch. Broken
bridges, corrupted stretches, and waystation settlements mark where the
flight split — some families stopped, joined another people's flight, or
stayed in the Center, which is why **minorities and mixed families are
rooted in every region**, not only passing traders. Today's concentrations
(West humans, South beastfolk, East dwarves, North elves, Center mixed)
are the result of where the largest Exodus groups settled — **real, never
exclusive**, and never original exclusive homelands.

The ring then warred with itself: mortal wars after the Exodus, distinct
from the gods' Divine War, over **land** (border farmland, forest, passes),
**resources** (springs, ore, timber, ports, and relics/divine technology
looted from ruins), **blame** (each region carrying a conflicting blame myth, gdd §7.2.1 —
myths, not truth: corruption predates the Divine War and the gods
unknowingly awakened it, and no myth may confirm Aevon's state or
Elyra's creator), and **the gods** (loyalty to, or anger at, individual
gods). The church grew from the sanctuary- and
waystation-keepers of the Exodus roads: pantheon worship preserves the
shared Threnos memory, its keepers long held roads, bridges, and
sanctuaries as neutral ground and mediated between capitals — which makes
its present protect/hunt/use split over Elyra, and Corvin's use of blame
myths, a fall from that role. Exact Exodus dates, leaders, route order,
and named wars/chronology remain open; do not invent them as canon.

**Ending return:** after the finale, people return to Threnos to make a
memorial and garden, not an empire — no single race claims the Center,
the ring capitals remain, roads and bridges are repaired, and mixed
families live in the ruins again (Garden Rows). Elyra's quiet life helping
people echoes the shared ordinary life Threnos once had.

### Region identities

**Delegated small-detail canon (2026-12-26):** Neonyne approved Muse handling small details; the region identities below are settled detail to author/build from. Species concentrations are real but never exclusive — they are Exodus settlement patterns around the ring, not original exclusive homelands (see The Exodus from Threnos above). Capital/settlement names are settled (capitals list at the end of this document); exact map positions and route layouts remain open (see `07_DECISIONS_NEEDED.md`).

| Region | Biome & palette | Culture & food | Corruption & god(s) | Gameplay & theme | Visible change & minorities |
|---|---|---|---|---|---|
| **West** | Coast, plains, white-marble battlefield and ruined kingdom; warm cracked stone, gold shrine, navy/red banners, reclaiming green, purple corruption pools distinct from Elyra's white crystals | Human villages and scavengers; ordinary hospitality and shared meals, bread and soup, Sister Alba's first meal for Elyra | Corruption pockets in battlefield and sanctuary; Seraphine (Radiance) protects Elyra secretly, leaving clues, never openly; recognised by Elyra alone Ch.9, form/motive open | Awakening, sanctuary, Dawnbrand resonance, Cinder Halo protecting Nia; grief begins inside ordinary life | Cleansing brings grass, safer villages and a tended grave; rooted beastfolk, elf and artificial families present alongside travellers/scavengers, never humans-only |
| **South** | Dry badlands and warm forest with springs; ochre/amber dust, deep-green canopy, clear spring water | Beastfolk communities, hunts, songs and communal fires; grilled food and fruit, food shared and stolen in play | Corruption taints springs, early corruption stabilised never reversed; Sylune (Verdance) is neutral-life and helps only if Elyra protects the living, with Ashkar-remnant pressure | Umbral Lance (Ch.4) and Aegis Bloom (Ch.5); Ashkar remnant/hunt-sign only in Ch.5 (he dies Ch.10, East return); hunting/tracking country; grief as strength, Runa teaching grief is not weakness | Cleansed springs run clear and forest regrows, mourning carried in song; rooted human, dwarf, elf and artificial minorities present, never beastfolk-only |
| **East** | Vast mountains, deep valleys, fortresses and mines; slate and iron, forge orange, pale peaks | Dwarf engineers/smiths and hidden dragons; craft as care, oaths and endurance tests; dense stews and preserved forge meals | Corruption in deep mines and fortress roots; Bramok (Stone) tests Elyra's worth and respects endurance, Ashkar (Ember) hunts her as an abomination, dragons split | Stoneheart Guard (no-parry shield modifier), fortress and dragon negotiation; endurance and earned worth | Stoneheart Guard and Stormstep unlock here Ch.6; Ashkar is killed Ch.10 on the East return, defending people after his open challenge and refused stand-down, after which Ember warmth/protection is lost, hearths and forges run colder and people fear Elyra; rooted human, elf, beastfolk and artificial minorities present, never dwarves-only; dragons' Eastern concentration the exception |
| **North** | Ancient forest, snowy valleys and inland-sea shore; dark pine, snow white, ice/tide blue, archive stone | Elf scholars, healers and guides of the dead; memory-keeping; hot broth, tea and preserved berries | Corruption held in frost and stasis, Morvain's (Frost) preservation gone wrong and wanting Elyra frozen/sealed; Lirien (Tide) is a sympathetic grief/memory ally | Frostveil and Tidebound Recall, frozen archive and Tide shrine; memory, keeping versus releasing | Loosened stasis and cleansing bring melt, running rivers and thawing places/memories, not instant spring; rooted human (incl. demoted one-scene local Mother Yara), dwarf, beastfolk and artificial communities present, never elves-only; corrupted Morvain is killed here Ch.7 (mercy, thaw follows, world reaction hardens) |
| **Center** | Ruined divine capital, craters, dead forest and corrupted wilderness; broken divine white/gold, ash grey, distortion purple/black, garden green | Mixed survivors and artificial-being families such as Jun (sanctuary keeper) and Sol; Warden Asha is a demoted one-scene local; farming in ruins and shared garden meals | Strongest corruption and rifts; the entity acts through Aevon's corpse, Aevon's trapped consciousness anchoring it, creator reveal in the finale only | Distortions, last sanctuaries and final choice; personhood, Elyra and artificial beings are people, not weapons, prey or siblings | Cleansing and the finale let gardens spread through the ruins toward quiet ordinary life echoing the first meal; all species present and mixed is the norm, no exclusive territory |

The peoples survive in scattered kingdoms/villages and the ring capitals,
fortified regions separated by dangerous corrupted territories.

### Awakening and abandoned Western kingdom **[Confirmed]**

Elyra awakens in the West on an ancient battlefield near an abandoned kingdom,
among remains of thousands of soldiers; battlefield's true history unknown at
first, revealed gradually. Kingdom wiped out by corruption several centuries
ago, nature-reclaimed: one enormous ruined capital surrounded by abandoned
villages, classical fantasy (elegant castles, marble buildings, grand
plazas), mostly peaceful with dangerous hidden pockets. Scavengers/explorers
inhabit parts, seeking divine relics/artifacts, materials/resources,
forgotten knowledge/documents. Do not build the whole capital in the demo.

### Travel and map **[Confirmed]**

Regions connect via ancient roads, natural routes, dangerous shortcuts;
unlock gradually through main story. **Route/gating (gdd §22.6/§24.8):**
West Ch.1–3 → South Ch.4–5 → East Ch.6 → North Ch.7 → Inland Sea shore
Ch.8 → West grave + church lands Ch.9 (church lands on the old exodus
road between North and East) → East return Ch.10 → Center Ch.11–12.
The East high pass is closed to a god-killer after Morvain (Ch.7) until
Kaizhar's dragon terms reopen it Ch.10 — visible, explained, reopened
by story, never an invisible wall. Physical travel plus sanctuary fast
travel between discovered sanctuaries. Map is an illustrated fantasy map
gradually revealing explored areas; Elyra reconstructs it from fragments;
NPCs/explorers provide fragments; exploration/landmarks reveal more.
Unexplored territory shows rough outlines only. Exact scale, coastline,
rivers, roads, settlement positions **[Unresolved]**.

## 8. Species and civilizations (World Q31–Q50)

- Humans plus several fantasy species, each with its own culture and
  history **formed first in shared Threnos and then by the Exodus ring** —
  not original separate territories/homelands; 5–6 major intelligent
  species plus smaller groups **[Confirmed]**. Cooperation/conflict varies
  by region, culture, history.
- Major species were created/shaped by different lesser gods/domains
  **under Aevon's shared order**, with intended purposes, then developed
  beyond their creators' expectations while living together in the Center.
  In the Divine War some fought for gods, others rebelled. Afterwards:
  Exodus, ring capitals, mortal wars, collapse of some settlements,
  near-extinction for some. No species "retained" an ancestral homeland
  outside Threnos; present concentrations are Exodus settlement patterns.
- Some species were completely consumed by corruption and disappeared. Fully
  corrupted beings become monstrous and lose original intelligence; **full
  corruption is irreversible**. Elyra can slow/stabilise early corruption,
  never reverse it **[Confirmed]**.
- Six major species **[Confirmed]**: humans, elves, beastfolk, dwarves,
  dragons, artificial beings. All have divine origins broadly, but
  **artificial beings were later built by ancient humans using
  divine technology, not directly by gods [Story Q27, Neonyne 2026-12-26].** They are **free people Elyra
  meets, living ordinary lives with families/communities** — showing her androids can have lives of
  their own; **not** her siblings/predecessors, and distinct from her
  Aevon creation **[Confirmed, Neonyne 2026-12-26]**. Their culture and civilization **[Unresolved]**.
- Dragons: ancient, intelligent, part of the old Threnos order, later
  allied individually with different gods/philosophies or none;
  primarily hidden Eastern mountains. Government/houses/leaders
  **[Unresolved/Non-canon proposals]**.
- Broad cultural identities **[Confirmed]**: elves magical scholars, dwarves
  master engineers, beastfolk tribal warriors — tendencies formed in
  Threnos and sharpened by each capital, not uniform behaviour or species
  essences. Distribution: humans/beastfolk widespread, elf/dwarf
  concentrations centred on Lirathen/Karadun but with rooted minorities
  elsewhere, dragons rare (Eastern peaks), artificial beings scattered.
- Regional population concentrations (North elves, South beastfolk, East
  dwarves, West humans, Center mixed) are **real but never exclusive**
  **[Settled, delegated decision 2026-12-26 — Neonyne: “You decide for
  me”]**. They come from the Exodus from Threnos (Neonyne, 2026-12-26):
  the races once lived together in the Center, fled outward after
  Aevon's sacrifice, and built the ring capitals, so minorities and mixed
  families are rooted everywhere and the Center stayed mixed.
  First encounter ≠ homeland. Dragons' Eastern mountain concentration is
  the confirmed exception. **Regions are never exclusive species
  territories, and no concentration is an original exclusive homeland.**

## 9. Divine civilization, corruption, entity

### Gods and Divine War **[Confirmed; Aevon confirmed name, other names/domains Working]**

Supreme God Aevon above eight lesser gods with domains/responsibilities
in one shared order (see scattering below). The Divine War was that order
breaking over humanity and mortal civilization — not a tidy civil war
between two unified Protector/Purist factions (gdd §10.2/§23.9); the
beliefs later labelled:

- **Protectors:** mortals deserve survival, independent development,
  self-determination.
- **Purists:** humanity flawed/dangerous, mortal civilization unworthy of
  continuation, their actions justified.

Neither philosophy is purely good or evil. **[Confirmed Story Q29, Neonyne, 2026-12-26]** Gods split individually regarding Elyra, not as Protector/Purist blocs; Protector/Purist labels may remain as philosophies, but each god has their own stance toward her; do not write either label as a uniform bloc toward her. **[Confirmed Story Q31, Neonyne, 2026-12-26]** Seraphine protects Elyra secretly — not openly. **[Superseded in part by gdd §24.6]** her secret protection is recognised by Elyra alone in Ch.9 (sanctuary-light clues pay off; never confirms creator/motive); exact form/motive remain open.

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
Aevon remain **[Unresolved]**; do not early-confirm Aevon's trapped
consciousness or Elyra's creator.

Supreme God is **dead, consciousness trapped in their corpse**
(**[Confirmed, Neonyne 2026-12-26]**); the outside entity controls the
corpse and the trapped consciousness anchors it there. They cannot normally
intervene. They sacrificed power to preserve the world from collapse,
regret the gods' destruction, and believe humanity should eventually
surpass the gods. **The sacrifice did not cause the original corruption** —
corruption predates the Divine War. **[Confirmed Q28, Neonyne A+B, 2026-12-26]** Aevon offered/sacrificed their body as a trap/anchor; the entity killed the body taking the bait, and Aevon's consciousness remained trapped anchoring it. Concealment/creation timing is **private canon** (gdd §23.4): built alone/secretly during the Divine War before Aevon offered their body as trap, sealed dormant beneath the Western sanctuary; never stated before the finale.

Names: Supreme God **Aevon [Confirmed name, Neonyne, 2026-12-26]** —
domain working proposal: continuance; knew of Elyra's hidden capability
and concealed her; Aevon is Elyra's creator (2026-12-26). Other god names
**[Confirmed, delegated Q26, 2026-12-26]**; domains **[Working]**.
Post-Aevon philosophy labels — Protector: **Seraphine** Radiance/dawn/mercy (humans), **Sylune**
Verdance/growth/wild life (beastfolk), **Lirien** Tide/memory/passage (no
single species; guide of dead, patron of healers), **Bramok**
Stone/craft/endurance (dwarves; reluctant Protector). Purist: **Ashkar**
Ember/judgement/purification (dragons, allegiance later split), **Thalor**
Storm/freedom/wrath (no single species; joined for freedom), **Morvain**
Frost/stasis/preservation (elves), **Vexara** Void/absence/endings (no
species; artificial beings built by ancient humans (Story Q27), not created by Vexara or any god —
Elyra, created by the Supreme God, is a distinct case).

### Outside entity and corruption **[Confirmed]**

- Corruption existed before the Divine War, originated outside the world;
  gods unknowingly awakened it. **Entity goal [Confirmed 2026-12-26]:
  consume/overwrite the world and make it part of itself**, transforming
  it into something resembling its dimension.
- **Entity nature [Confirmed 2026-12-26]: an intelligent predator, not a
  mindless force** — it hunts, learns, and can notice Elyra. **First
  notice [Confirmed Q24, Neonyne, 2026-12-26]: when Nia dies at the end
  of Chapter 3 and Elyra's crystals destabilise.** **Why it hunts Elyra (Neonyne Q25 A+C, 2026-12-26): she can kill gods and free Aevon, AND she is a person, not prey — her personhood offends the predator. Absorbing corruption was not chosen as the primary offence.**
- Manifestations: invisible corruption changing beings/landscapes,
  dimensional rifts, distorted geography, monstrous transformations,
  reality-breaking phenomena. Visual language: darkened/distorted ground,
  unnatural growth, environmental distortion; stronger effects for bosses;
  never Elyra's white crystals.
- Elyra's crystals can absorb/destroy corruption at terrible cost; system
  recognises entity as ancient enemy; her body reacts violently; entity
  considers her something that should never have existed.
- Supreme God knew her hidden capability and concealed her so other gods
  could not control/weaponise her and the entity would not discover her.
  That concealment breaks at the end of Ch.3, when Nia dies and Elyra's
  crystals destabilise and the entity first notices her (Q24). The entity
  merges/consumes/transforms the Supreme God's corpse; the Supreme God's consciousness
  remains trapped in the corpse, anchoring the entity there. Near the end it briefly manifests as constantly changing
  masses of eyes, limbs, unnatural shapes.
- Entity origin/identity and whether it can
  return after the ending **[Unresolved]**. (Notice timing settled Q24:
  first notices Elyra at the end of Ch.3, when Nia dies and her crystals
  destabilise.)

## 10. Story structure **[Confirmed arcs; Working chapter beats]**

- **Arc I — Awakening (Ch.1–4):** awakening, Nia/Maren/Alba ordinary life,
  Vey's accusation (not confirmation), Nia's death end of Ch.3, grief
  carried South, Maren leaves to chase the records.
- **Arc II — Revelation (Ch.5–8):** Aegis Bloom Ch.5 with revelation capped
  at "made to kill a god"; Stoneheart/Stormstep and Selene dead-drop
  Ch.6; corrupted Morvain killed Ch.7 and the world reacts; Tidebound +
  Eclipse Requiem climax Ch.8, partial purpose, creator withheld.
- **Arc III — Truth (Ch.9–12):** grave prologue and church lands Ch.9
  (Maren's confession, Corvin boss, Selene takes power); Ashkar killed
  defending people Ch.10; corrupted Thalor killed and free choice
  Ch.11; finale Ch.12 — creator revealed by Aevon, kill/free → absorb →
  lose powers, quiet epilogue.

Chapter endings vary: major bosses, revelations, dramatic world changes,
significant protagonist changes. Reveal mysteries progressively; never
early-reveal creator, battlefield history, full Divine War history, or
entity's true nature. Purpose is capped: "made to kill a god" Ch.5,
partial Ch.8, free choice Ch.11, creator Ch.12 only.

Chapter beats **[Working, 12 chapters, gdd §22.6]**. Route: West Ch.1–3 →
South Ch.4–5 → East Ch.6 → North Ch.7 → Inland Sea shore Ch.8 → West
grave + church lands Ch.9 (church lands on the old exodus road between
North and East; East high pass closed to a god-killer after Morvain
until Kaizhar's terms reopen it Ch.10) → East return Ch.10 → Center
Ch.11–12. Macro order West → South → East → North → Center; Ch.9–10 are
a return leg through unlocked lands, gated in-world as above, never
invisible walls. Side quests: **2 per region (10)** (gdd §24.10).

1. *Ashes of the West* (West) — Elyra wakes; Nia (Briarford girl returning
   from a Millow herb run; Sister Alba is her aunt/guardian, Maren her
   late mother's friend escorting her home) names her; first sanctuary;
   Dawnbrand via resonance; remnant boss. First meal at Alba's table;
   Elyra keeps the soup recipe — her ordinary want begins.
2. *The Marble Ruin* (West) — Aldenmere/villages; Cinder Halo unlocks
   protecting Nia and **succeeds** (brief, local, anticipated shield);
   ordinary shared life; Nia's place in Briarford shown, not told.
3. *What the Dead Leave* (West) — Vey's scouts **accuse** Elyra as divine
   weapon/abomination (a claim she can doubt; Maren privately confirms
   his suspicion for himself and says nothing). Corruption Severance
   learned on a corrupted sanctuary pool, limit shown: slow/anchored
   corruption in places/objects only, channelled, never a fast lethal
   wound in a living body. Nia shields Elyra from the corrupted
   dragon-like monster and dies end of chapter because Elyra's capped
   output cannot sustain Cinder at that scale and Severance cannot purge
   the wound (gdd §24.2); crystals destabilise; entity first notices her
   (Q24). Alba grieves her too; grave at Briarford. Killer is Ashwing, a corrupted grave-wyvern, not a true dragon, and the
   entity did not send it (gdd §25.8); story never references
   gameplay respawning.
4. *Kingdom of Dust* (South) — grief carried south; Umbral Lance; Pip
   refuses to be kept as Nia-debt; Maren leaves to chase the records
   (seed of his corruption, gdd §24.7); Elyra tries Alba's soup with
   South ingredients and fails kindly.
5. *The Ember Remnant* (South) — Ashkar remnant/hunt-sign only; Aegis
   Bloom (Sylune resonance); revelation capped at "made to kill a god";
   Seraphine clue (sanctuary light) the player can notice.
6. *Fortresses of Stone* (East) — Stoneheart Guard; Stormstep (Thalor's
   trial — the opening corruption later uses); Selene dead-drop contact;
   Maren's unsent letter arrives.
7. *The Frozen Archive* (North) — kill **corrupted Morvain** (mercy; thaw
   follows); Frostveil; **world reaction**: church hunt orders harden,
   elves split gratitude/fear, gods notice her unlocks; Maren's missing
   page found.
8. *The Inland Sea / Eclipse Memory* (North shore) — Tidebound Recall;
   **Eclipse Requiem alone as climax**; Aurelith name fragment; purpose
   partial, creator withheld. Ending beat: entity tries Nia's **voice**,
   wrongly, and is refused.
9. *The Hollow Choir* (West grave → church lands) — quiet grave prologue:
   Elyra chooses the name Elyra again herself. Maren returns partially
   corrupted and confesses (cause gdd §24.7); Corvin boss; Selene takes
   power; Seraphine's secret protection recognised by Elyra alone.
10. *The Dragon's Terms* (East return) — Kaizhar's terms reopen the pass;
    **Ashkar challenges Elyra openly**, refuses stand-down, people
    endangered by fight heat/corruption drawn; she kills the one normal
    god defending them; forges colder, fear. Nia **shape** mimicry refused.
11. *Capital of Ruin* (Center) — kill **corrupted Thalor** at the
    storm-rift gate; Vexara's use-then-discard refused; Elyra's free
    choice, earned by the home/table want pursued since Ch.1–2.
12. *Corpse of God / Eclipsia* (Center → epilogue) — Aevon-mimic refused
    in gameplay; real Aevon reveals creator/motive; player-verb
    kill/free → absorb (cost gdd §24.11) → lose powers; quiet meal/
    garden epilogue echoing Alba's first meal. She stays; no
    post-credits, powers never return.

## 11. Girl, healer, religious organization **[Confirmed; Nia/Maren Holt confirmed names]**

**Cast scope (delegated, gdd §24.10 — supersedes the earlier 25–35/recurring-cast expansion below in history):** speaking production cast is core five (Elyra, Nia, Maren, Selene, Corvin) + Alba, Vey, Runa, Pip, Branka, Kaizhar, Letha, Jun/Sol (+ gods as shrine/voice beats). **Demoted to local one-scene figures** (names/lore retained, no recurring arc, no separate art batch): Tomas Reed, Old Fen, Master Odo, Soren, Mother Yara, Warden Asha — merged functions: Odo→Branka's guild, Yara→Lirien shrine, Asha→Jun's sanctuary keeping, Fen→Runa's clan memory, Soren→Letha's archive, Tomas→Millow local trade. **West:** Sister Alba, Nia's aunt/guardian (her mother, Alba's sister, is dead), warm village priestess of Seraphine who gives Elyra her first meal; Captain Vey, church scout whose Ch.3 accusation (not confirmation) names Elyra divine weapon/abomination, not evil, follows orders, later doubts; Tomas Reed, local Millow trade only. No art/build yet (building stopped).

**Remaining speaking cast (delegated; demotions per gdd §24.10):** **South:** Runa, wolf beastfolk huntress, blunt, teaches Elyra grief is not weakness; Pip, fox beastfolk kid who stays South and refuses to be kept as Nia-debt (no naming/shield/death parallel). **East:** Branka, dwarf smith who repairs Elyra's crystals/tools (craft care, not gear); Kaizhar, young dragon whose terms reopen the high pass Ch.10. **North:** Letha, elf scholar and healer/guide of the dead. **Center:** Jun, artificial-being farmer/family head and sanctuary keeper; Sol, artificial child (free people, not Elyra's siblings). **Church:** Selene (successor, takes power Ch.9), Father Corvin (previous leader, boss Ch.9). The outside entity has **no name**. Species concentrations remain real but never exclusive. Demoted one-scene locals (Old Fen, Master Odo, Soren, Mother Yara, Warden Asha) retain names/lore only. No art/build yet (building stopped).



### Nia **[Confirmed name, Neonyne, 2026-12-26]**

Brave, stubborn Briarford girl. Sister Alba is her aunt/guardian (her
mother, Alba's sister, is dead); Maren was her mother's friend and is
escorting her home from a Millow herb run when they find Elyra. She runs
messages/herbs, has a place at Alba's table and in the village, names
Elyra, and shares ordinary life (meals, jokes, errands) in Ch.1–2 before
she **dies at the end of Ch.3 shielding Elyra** from the corrupted
dragon-like monster — because Elyra's capped output cannot sustain
Cinder Halo at that scale and Severance cannot purge a fast lethal wound
in a living body (gdd §24.2). She is grieved by Alba and Briarford, not
only Elyra/Maren; her grave is at Briarford, visited in the Ch.9 quiet
prologue where Elyra chooses her name again. The entity later mimics her
voice (Ch.8 ending beat) and shape (Ch.10) wrongly — never a true
resurrection/return.

### Maren Holt **[Confirmed name, Neonyne, 2026-12-26]**

**Maren is a man (he/him) (Neonyne correction, 2026-12-26).** Existing
Maren sprite/portrait assets may need a visual redo to read male —
flagged, not regenerated (building stopped). Travelling healer, late
friend of Nia's mother, escorting Nia home when they find Elyra. He
**only suspects Elyra's identity** from forbidden texts describing an
ultimate divine weapon. In Ch.3 Captain Vey's scouts **accuse** Elyra as
divine weapon/abomination under orders — an accusation Elyra can doubt,
not a confirmation (gdd §23.1); Maren privately confirms his suspicion
for himself only and **says nothing**, deepening his guilt. After Nia's
death he leaves in Ch.4 to chase proof in the records (Ch.6 unsent
letter, Ch.7 missing page trace him to a sealed Corvin reliquary holding
a corrupted crystal fragment, which he opens with his healing hand —
partial corruption takes that arm/hand and his healing magic, gdd
§24.7; Corvin owns the trap, Maren owns the choice). He returns in Ch.9
partially corrupted, lies, then confesses. **Maren lives (Neonyne,
2026-12-26)** with the permanent visible cost — corrupted arm/hand +
lost healing magic, learning plant/herbal healing — present Ch.10–12
and in the epilogue, never "returns healthy". Future post-corruption
Maren sprite variant flagged; no art/build now.

### Religious organization **[Confirmed]**

Church grown from the Exodus roads' sanctuary-/waystation-keepers (see §7),
later centralized under a supreme leader, with local shrines/priests (e.g.
Sister Alba) still serving villages; it never owned the ring capitals. **Doctrine (Neonyne, 2026-12-26):
worships all gods as a pantheon** — not Supreme-God-only, and humanity
replacing the gods is not official doctrine. Members see Elyra as holy
weapon, abomination, research/capture subject, or key to restoring the
world. **Story Q30 (delegated, Muse decision, 2026-12-26): the church is split three ways over Elyra — **protect** her (Selene's circle), **hunt** her (the scouts, including Captain Vey, following orders), and **use** her (Father Corvin's loyalists, pursuing his secret divine-power/human-control agenda). Official doctrine remains pantheon worship of all gods — Protectors and Purists alike are within the pantheon; the split is over Elyra, and Corvin's agenda is secret/personal, not doctrine. The church is never monolithic.**

**Previous leader — Father Corvin (bounded knowledge, gdd §23.2):**
believes gods were flawed and their mistakes destroyed the world; wants
to harness divine power and restore the world under human control.
Secretly a human artificially enhanced with divine power, identity
hidden from church. He knows **only partial records**: a divine weapon
able to kill gods exists and can be controlled/used — he does **not**
know Aevon created her, the motive, the trapped consciousness, or the
entity's nature. He fears her and tries to capture/control her; the
sealed reliquary that corrupts Maren is his trap. Defeated by Elyra in the
Ch.9 multi-phase boss fight, enhancements progressively revealed then
burned out; **he lives** confined to guarded waystation service, and Vey
refuses his final hunt order and becomes a road-warden (gdd §25.5–25.6).

**Successor: Selene** (name settled by delegation, 2026-12-26), woman in
her 30s; calm, intelligent, diplomatic, elegant; traditional
robes/refined clothing, subtle symbols. **Bounded knowledge (gdd
§23.2):** she believes from fragmentary prophecy/records that Elyra is
humanity's hope and must **confront** the Supreme God; she does **not**
know Aevon created her, the motive, the trapped consciousness, or the
entity's nature. Her vow: never make a weapon of a person by laying
destiny on her — she withholds interpretation/framing, never safety
facts, and answers for the silence if Elyra names it. First contact is a
Ch.6 dead-drop; she takes power in Ch.9 after Corvin's fall and remains
in power through the ending. **Warm older-sister ally (Neonyne,
2026-12-26): genuinely protective of Elyra as a person, not merely
political or because Elyra is useful.** Differentiate from Maren
(intimate, fallible, guilty): Selene is warm, steady, and protective
without using her; treats Elyra as an equal, genuine affection, teases
her; Elyra is confused by jokes and takes some literally. Knows of Nia's
sacrifice, never raises it unless Elyra does.

## 12. Final boss and ending **[Confirmed]**

Final boss: corrupted corpse of the Supreme God — beautiful, horrifying,
angelic, corrupted beyond recognition — controlled by the outside entity,
with the Supreme God's consciousness trapped inside, anchoring the entity
there (Neonyne, 2026-12-26).

Finale staging is player verbs (gdd §24.11): refuse the **Aevon-mimic**
in gameplay → reach the corpse → real Aevon speaks and reveals
creator/motive (created Elyra **to protect the world from the outside
entity**; told by Aevon themselves, Ch.12, no earlier confirmation) →
the player performs the kill/free (sustained input at the core, not
cutscene only) → absorb corruption as a defended channel → lose powers.
Aevon feels guilt/regret, believes humanity should surpass gods, and
apologises for her suffering, reassuring her she is free to choose her
purpose and thanking her; the entity may return. Elyra kills/frees Aevon
**to protect the world, not out of obedience** — Aevon is already dead,
so this frees the trapped consciousness and removes the entity's anchor.
Absorption pushes the entity back beyond reality (not necessarily
destroyed) at a body cost beyond power loss: crystals crack and go dark,
core scar, dulled senses, trembling hands, real need for food/rest —
fragile/mortal in body, not only disarmed. Cleansed sanctuaries are
permanent local anchors that lower the final load; without them the
absorption would have consumed her. Only after absorption does she lose
all powers; she instinctively tries to summon crystals, nothing happens,
and she feels relief at freedom from weaponhood.

Epilogue **(Neonyne, 2026-12-26; gdd §24.12)**: Elyra **stays** — keeps
the name **Elyra**, lives a quiet life helping people among the mixed
families returning to Threnos's memorial garden (no race claims the
Center, no empire rebuilt, ring capitals remain), shared table and
memorial garden, ending on the quiet meal echoing Alba's first meal —
the soup/table want earned. Any later travel is with people or to help,
stated plainly. No post-credits; powers never return.

## 13. Sanctuaries, bosses, dungeons **[Confirmed]**

### Sanctuaries

Provide healing, repair, saving, skill management, skill-tree resets, fast
travel between discovered sanctuaries. Some are corrupted and must be
cleansed; story events can threaten them. Cleansing permanently restores safe
zone and all functions. Resting respawns regular enemies, never defeated
bosses. Anti-farm rules: no respawn inside safe radius, in sight, or on top
of player; repeat resting only re-triggers after minimum time and/or leaving
radius and travelling minimum distance; nearby spawns stay clear until player
leaves; rare rolls happen at spawn generation under same gating, not per rest
press. Values are tuning data. Exact count/locations **[Unresolved]**.

**Death always returns Elyra to the last sanctuary** — dungeons and
everywhere. Dungeon progress is lost; story progress, crystal progress
(unlocks/upgrades/abilities), bestiary/analysis progress are kept; defeated
bosses stay defeated. **Gameplay only (Neonyne, 2026-12-26): no in-story
explanation; story/dialogue/characters must not reference respawning or
death-return.** Sanctuary healing/repair/saving/rest remain in-world.

### Bosses

Main bosses are important to fixed story, can reveal major memories/abilities,
have distinct patterns. Ch.1 boss: corrupted battlefield remnant, exact
design/attacks **[Unresolved]**. Optional bosses hidden in world and
dungeons, encounterable early, environmental warnings, everything scales with
level offset/mechanics/environment as danger. Rewards: unique crystal
skills/abilities, rare skill-tree materials. Some require specific elements,
combo strategies, pattern knowledge. Exact optional roster **[Unresolved]**.

### Optional dungeons

Procedurally generated from handcrafted rooms arranged randomly, not fully
random geometry. Difficulty/rewards increase with depth; stronger enemies
deeper; final boss guards deepest reward room. Unique and rare recurring
dungeon bosses drop crystal upgrades and rare materials; no conventional
weapons/armour. Room categories/pools, connector rules, depth bands, rare
threshold, scaling, reward tables are validated dungeon-profile data,
reproducible from seed, completable with deepest room/boss reachable and no
soft-locks. Death loses dungeon progress, returns to last sanctuary.

## 14. First area / Gate 1A (1A-Greybox → 1A-Production) **[Confirmed]**

Playable Western Awakening Battlefield slice of Chapter 1 *Ashes of the West*:
awakening spot, Nia/Maren introduction, first sanctuary, route marker,
Dawnbrand Arc unlock (sanctuary/relic/remnant resonance, Neonyne
2026-12-26), bounded exploration/combat, corrupted battlefield
remnant boss arena. War remains, non-graphic reusable soldier-remain clusters,
nature reclaiming field, distant ruined-kingdom background layers; readable
paths and combat space; do not build whole capital/region. Judged in two
sub-gates (doc 06): **1A-Greybox** proves the slice plays (layout/camera/
collision/sorting, combat, sanctuary/death loop, boss, touch layout) with
placeholder art/audio allowed if labelled and inventoried;
**1A-Production** then fits production assets (Elyra, Nia, Maren, enemy,
boss, environment, VFX, UI, audio) to the proven greybox, ships no
placeholder, and is judged by Neonyne's POCO playtest. Current state is
doc 06's STATE digest; nothing is POCO-proven until run/profiled on device. Still open: exact layout/dimensions, sanctuary appearance/placement,
boss design/attacks, Dawnbrand unlock staging/tutorial (trigger settled:
resonance, not protecting Nia), weather/time/final
palette, landmark placement, naming-scene dialogue, opening/dialogue
presentation details (see `07_DECISIONS_NEEDED.md`).

Agents continue along the roadmap without per-milestone approval stops.
Publishing/sending an APK and major direction changes need Neonyne's explicit
go. Agents-only development; production assets not placeholders in
1A-Production (labelled placeholders allowed only in 1A-Greybox); free assets
only with licence/provenance; Asset Store files out of public repo; keep
Eclipsia Final Assets Space organised with new final assets.

## 15. Unresolved **[Unresolved — do not invent]**

- Geography: continent name/shape/scale/coastline, proper region names
  beyond West/South/East/North/Center, inland seas/lakes names and
  positions, mountain ranges, rivers, exact road/bridge/passage layouts
  (the four Exodus spoke roads and ring road are settled in outline),
  exact Threnos site layout within the Center, corrupted-zone boundaries.
  Exodus core is settled (Neonyne, 2026-12-26); exact Exodus dates,
  leaders, route order, and named post-Exodus wars/chronology are open.
- Kingdoms/cities: names beyond the settled capitals/settlements
  (Aldenmere, Kharum Gathering, Karadun, Lirathen, Threnos and their
  listed settlements), exact kingdom count, and specific political
  arrangements; the general post-Exodus war causes — land, resources,
  blame myths, and the gods — are settled.
- Species: appearances, lifespans, languages, religion/culture, internal
  politics, specific creator gods beyond §22.3 proposals, population sizes,
  smaller species, artificial-being civilization.
- Divine: exact duties under Aevon, departure order/timing and any
  succession attempt, relationships beyond §22.3, exact Divine War
  chronology, battles/locations, species' exact war roles. (Settled:
  one order under Aevon in Threnos, then separate ways; Protector/Purist
  are post-Aevon philosophies, not blocs.)
- Story geography: main settlements beyond proposed route, boss/sanctuary/
  dungeon locations, world changes during major events.
- Enemy/combat: final roster, types/attack patterns, unique variants,
  detailed bestiary interface, dungeon rare spawn chance.
- Systems: XP/level curve and attribute formulas, optional boss roster,
  sanctuary count/locations, entity origin, whether entity can return.
  (Settled, not unresolved: creator/motive/concealment — Supreme God
  created Elyra to protect the world, private-canon concealment gdd
  §23.4, finale-only reveal Ch.12 told by Aevon; Aevon dead with
  consciousness trapped in the entity-controlled corpse.)
- Names settled by delegation 2026-12-26: Father Corvin and Selene.
- First area: layout, sanctuary appearance, boss design/attacks, Dawnbrand
  staging/tutorial (resonance trigger settled 2026-12-26), weather/time/palette, landmark placement, naming dialogue.

## 16. Non-canon proposals **[Non-canon, §20]**

Do not treat as approved fact: dragon houses/elder leaders/no dragon king and their god/philosophy relationships;
church as most influential institution without controlling every kingdom;
regional political arrangements. (Artificial-being origin/relationship settled 2026-12-26 Q27: built by ancient humans, now free people/families she meets living ordinary lives, not
siblings/predecessors, distinct from Elyra's Aevon creation. Species concentrations likewise settled 2026-12-26
by delegated decision: real but never exclusive, minorities/dissenting
communities everywhere, first encounter ≠ homeland, dragons East exception.)
Superseded by §22 working proposals and kept only as history: species
creator-god domain guesses and earlier chapter-route suggestion.

## 17. Implementation priorities **[Confirmed guidance]**

Gate 1A first — 1A-Greybox playable proof before final art batches,
1A-Production (production art/audio, POCO verdict) before content
scale/other regions:
movement/basic combat, crystal transformations, fixed-element skills,
individual cooldowns, crystal repair, ultimate gauge/transformation, enemy
analysis/bestiary data, enemy scaling/regional limits, sanctuary functions,
one representative region and small enemy set before expanding world.

World/content data-driven with separate structures for regions, settlements,
kingdoms, species, god philosophies/stances, gods, sanctuaries, dungeons, bosses, enemy
types/variants, map fragments, story chapters. Story content separate from
world data and gameplay systems. Memories reveal information progressively;
preserve Elyra's eventual freedom to choose her own purpose.

Acceptance: compiles clean, tests pass, shown in-game at phone size, POCO
evidence for feel/performance, unverified work labelled unverified, known
issues documented. See `06_ROADMAP_AND_ACCEPTANCE.md`.

**God names (delegated Q26, Muse decision, 2026-12-26): Sylune, Lirien, Bramok, Ashkar, Thalor, Morvain, and Vexara are confirmed canon** — kept because they are distinct, pronounceable, and element-readable. Seraphine was already confirmed.

- Story Q28 (Neonyne A+B, 2026-12-26): Aevon offered/sacrificed their body as a trap/anchor for the outside entity; the entity killed Aevon's body taking the bait, and Aevon's consciousness remained trapped in the corpse, anchoring the entity there.
- Story Q29 (Neonyne, 2026-12-26): gods split individually regarding Elyra, not as Protector/Purist blocs; Protector/Purist labels may remain as philosophies, but each god has their own stance toward her.
- Story Q30 (delegated, Muse decision, 2026-12-26): the church is split three ways over Elyra — **protect** her (Selene's circle), **hunt** her (the scouts, including Captain Vey, following orders), and **use** her (Father Corvin's loyalists, pursuing his secret divine-power/human-control agenda). Official doctrine remains pantheon worship of all gods — Protectors and Purists alike are within the pantheon; the split is over Elyra, and Corvin's agenda is secret/personal, not doctrine. The church is never monolithic.
- Story Q31 (Neonyne, 2026-12-26): Seraphine protects Elyra secretly — not openly. **[Superseded in part by gdd §24.6]** recognised by Elyra alone in Ch.9; exact form/motive remain open.

- **God stances toward Elyra (Story Q31 Neonyne + delegated Q32 Muse decision, 2026-12-26):** Seraphine secretly protects her (not openly; recognised by Elyra alone Ch.9, form/motive open); Sylune is neutral-life — helps only if Elyra protects the living; Lirien is sympathetic, a grief/memory ally; Bramok tests her worth and respects endurance; Ashkar hunts her as an abomination; Thalor is opportunistic, wanting her as a weapon against the entity; Morvain wants cold containment — freeze/seal her; Vexara wants to use Elyra against the entity, then discard her. Individual stances, never Protector/Purist blocs.
- **Story Q33 (Neonyne, 2026-12-26): Elyra kills corrupted gods and one normal (uncorrupted) god in the story, plus Aevon's corpse in the finale (freeing Aevon/removing entity anchor). Delegated Q34 (Muse decision, 2026-12-26): the normal god is Ashkar (Ember) — he hunts her as an abomination, refuses to stop, and she kills him in defence of people; the world reacts with fear. Corrupted gods (plural) are separate from Ashkar.**

**Story improvements approved (Neonyne, 2026-12-26 — small-detail canon, Muse handles details):** (1) Nia ordinary life before death: meals, jokes, naming, Elyra's first food (Sister Alba first meal) come before end-of-Ch.3 death so attachment/grief land. (2) Elyra chooses name Elyra again herself at the Ch.9 grave prologue, not only receives it. (3) Maren guilt arc: suspects, says nothing, corrupted arm/hand + lost healing magic is price. (4) Ashkar kill cost: Ember region loses warmth/protection, people fear Elyra. (5) Seraphine secret help leaves clues player notices before Elyra; recognised by Elyra alone Ch.9 (gdd §24.6), form/motive still open. (6) Entity learns: mimics Nia voice (Ch.8 ending beat) then shape (Ch.10) wrongly, predator mimicking prey; never true resurrection/return. (7) Regions visibly change after god deaths and corruption cleansing, not static. (8) Ending quiet life echoes first meal with Sister Alba. No creator early reveal, no respawn story reference.

**Capitals and settlements (delegated small-detail canon, Muse, 2026-12-26) — the Exodus ring around Threnos (Exodus core confirmed, Neonyne, 2026-12-26):** **West — Aldenmere**, ruined post-exodus capital (human-concentrated, never exclusive), no king, scavengers/church villages in outer districts, remnants/corruption inside; settlements **Briarford** (Sister Alba, first meal), **Millow** (farming, Tomas Reed local one-scene trade — demoted, gdd §24.10), **Veywatch Post** (church scouts/Captain Vey). **South — Kharum Gathering**, no permanent capital, seasonal clan gathering around communal pots/story fires/hunt-law; **Thornpaw Camp** (Runa), **Slowriver Hollow** (Old Fen, demoted one-scene local), **Dustmarket** (Pip). **East — Karadun Forge-City**, dwarf terraced forge-city, guilds/lifts/fortress law, dragons negotiated at high gate, forges colder after Ashkar; **Emberstep** (Branka), **Liftgate** (Master Odo, demoted one-scene local; function merged into Branka's guild), **Goldspine Roost** (Kaizhar). **North — Lirathen Archive-City**, elf archive-city on frozen lake, memory-keepers/healers of dead, black ice; **Palewood** (Letha), **Exile's Rest** (Soren, demoted one-scene local; function merged into Letha's archive), **Tidewatch Shore** (Mother Yara, demoted one-scene local; function merged into Lirien shrine). **Center — Threnos**, ruined divine capital, Aevon corpse/entity anchor finale-gated, mixed survivors, ending memorial/garden not empire; **Garden Rows** (Jun/Sol), **Asha's Sanctuary** (name/lore retained; Warden Asha demoted one-scene local, sanctuary keeping merged into Jun), **Crater Market** (mixed scavengers/pilgrims). Exact map positions remain open; route/gating is settled (gdd §22.6/§24.8: East high pass closed to a god-killer after Morvain Ch.7 until Kaizhar's terms reopen it Ch.10; closed pass visible/explained, never an invisible wall); concentrations never exclusive.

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
