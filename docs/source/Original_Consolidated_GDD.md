# Game Design Document — Consolidated Agent Handoff

**Document status:** Working design foundation — **full-game GDD** (see scope note below)  
**Coverage:** Original game design through Q200 (**Q200 decided 2026-12-25**), plus world-building through World Q50, plus Neonyne's decisions of 2026-12-25 and the user-authorised working-canon proposals in §22
**Genre:** Dark fantasy action RPG  
**Story structure:** 15 major chapters, divided into 3 arcs

> Source of truth. Treat confirmed decisions as canon. Do not silently change them, fill unanswered questions with assumptions, treat assistant-proposed ideas as canon, or contradict established lore. This consolidated handoff supersedes the earlier Current Canon document where it expands or clarifies it.
>
> **Scope (Neonyne, 2026-12-25): this GDD describes the full game** — 15 chapters, five regions, all systems. The demo / small build remains a **small Western slice** of it (awakening area, one sanctuary, bounded exploration/combat, one boss); demo scope does not shrink the GDD, and GDD scope does not inflate the demo.
>
> **Working-canon proposals (user-authorised 2026-12-25):** Neonyne authorised Muse to create the previously undecided content listed in §22 (title, names, gods/domains/factions, elemental roster, exact 3 normal skills + ultimate, major abilities, chapter beats) as **working canon proposals**. They are marked as such wherever they appear: usable for design/build decisions, revisable by Neonyne, and **not** original Q/World-Q answers. Assistant-proposed ideas that were *not* authorised remain non-canon in §20.

---

# 1. PROJECT OVERVIEW

## 1.1 Game concept

A dark fantasy action RPG following an android girl of unknown origin who awakens on an ancient battlefield.

She was designed to kill beings that normally cannot die. Her original purpose is to kill the Supreme God, but she begins the story without memories or knowledge of her purpose.

The world combines:

- Fallen medieval kingdoms.
- Gothic fantasy.
- Post-apocalyptic fantasy.
- Cosmic horror.
- Beautiful natural landscapes corrupted by an unknown outside force.
- Ancient divine civilizations and forgotten technology.

The game combines fast action combat with tactical ability management, elemental interactions, enemy observation, and skill combos.

## 1.2 Core themes

- Identity and purpose.
- Humanity versus artificial life.
- Sacrifice and redemption.
- The consequences of divine conflict.
- Freedom from one's intended purpose.
- Hope after destruction.
- Whether created beings can surpass their creators.

## 1.3 Narrative direction

The main story is fixed and authored. There are no player-choice branching storylines.

The game has 15 major chapters divided into three arcs:

1. Awakening — Chapters 1–5.
2. Revelation — Chapters 6–10.
3. Truth — Chapters 11–15.

Optional exploration, bosses, dungeons, and discoveries exist outside the main story.

The overall tone is tragic, mysterious, hopeful, and bittersweet.

## 1.4 Title

**Working-canon proposal (user-authorised 2026-12-25): keep _Ruinlight_.**
It is already one mysterious word, it fuses the game's two poles — the ruined
world and the light she carries through it (hope/rebirth after destruction,
freedom from weaponhood) — and keeping it avoids a costly rename of repo,
folders, and builds for no gain. It remains a proposal Neonyne can replace;
until then use it as the title in docs and builds. See §22.1.

---

# 2. THE PROTAGONIST

## 2.1 Identity

- An android girl of unknown origin.
- Wakes on an ancient battlefield among the remains of thousands of soldiers.
- Has no memories when the story begins.
- Does not know who created her.
- Her original purpose was to kill the Supreme God.
- Designed to kill beings that normally cannot die.

**Critical lore restriction:** The Supreme God is not confirmed to be her creator. Do not state that the Supreme God created her.

## 2.2 Appearance

Use the locked reference image
`~/workspace/ruinlight-design/main-character-locked.png` as the canonical
appearance (Neonyne, 2026-12-25). It merges the earlier silver-hair / crescent
/ cape direction with the locked robot design:

- Short white/silver bob, red eyes and red/coral core, black/purple/gold robot gothic armour-cloth with segmented panels and exposed mechanical joints, a gold halo/crescent-like ornament (halo arc merging with the crescent motif), cape/cloth panels where they stay readable at sprite size, and floating crystal shards.
- No blue/teal on the character; simplify tiny gold filigree for sprite
  readability, preserving the large readable shapes (white/silver bob, gold
  halo-crescent arc, red core, black coat/armour-cloth, purple lining and
  crystal shards, robot joints).
- Elegant but intimidating.

Do not redesign the protagonist's identity or appearance without approval.

## 2.3 Personality progression

At the beginning:

- Cold and reserved.
- Little understanding of emotions.
- Distant from other people.
- Instinctively protective despite not understanding why.

At the ending:

- Still quiet and reserved.
- More expressive.
- More emotionally human.
- Understands relationships and loss.
- Chooses her own purpose rather than following her original programming.

## 2.4 Name

She begins nameless.

A young girl gives her a temporary name. It should be soft and human, contrasting with the protagonist's origin as a weapon.

Later, the protagonist discovers her original name through recovered memories but chooses to keep the girl's name as a tribute.

**Working-canon proposal (user-authorised 2026-12-25, §22.2):** the girl
names her **Mira** — soft, human, a name for a person, not a weapon. Her
original name, recovered through memories, is **Aurelith**. She keeps
**Mira** as a tribute. These are proposals, not original Q answers.

---

# 3. CRYSTAL WEAPON SYSTEM

## 3.1 Core concept

The protagonist's main weapon consists of floating crystal shards that are part of her body.

They are controlled telekinetically and can:

- Split apart.
- Recombine.
- Change shape.
- Form swords, spears, bows, shields, and other weapons.
- Be used offensively and defensively.

The crystals are not ordinary equipment. They are integrated into her body.

## 3.2 Weapon transformations

Weapon transformations happen automatically through skill animations.

The player does not manually switch weapons.

Each skill determines its own weapon form.

Each weapon form has an associated element.

## 3.3 Damage and repair

- The crystal system begins damaged and partially locked.
- Crystals can be repaired and regenerated using a dedicated energy resource.
- Severe damage causes visible mechanical or body damage.
- At critical health, the protagonist becomes more aggressive and desperate.

## 3.4 Ultimate transformation

The ultimate temporarily enhances all crystal abilities.

During activation:

- Her armor transforms.
- Her original divine weapon design becomes visible.
- Her appearance becomes terrifying and unstable.
- The transformation represents her original purpose as a divine weapon.

As memories are recovered, more of the original form is revealed.

When the ultimate ends, visible body damage remains. Crystal energy is used to repair it.

**Balance rule (Neonyne, 2026-12-25): ultimate self-damage is balanced,
never punishing.** It is capped tuning data (a modest share of health and/or
repair-energy debt), it can never kill her or drop her below 1 HP by itself,
it causes no permanent loss, and upgrades reduce it further. Using the
ultimate must always feel worth it; the cost is flavour and a repair beat,
not a reason to hoard the gauge.

Ultimate upgrades can improve:

- Duration.
- Damage and effectiveness.
- Reduction of damage to the protagonist's body.

---

# 4. ELEMENTS AND ABILITIES

## 4.1 Element system

Every crystal weapon form has an element.

Elements include conventional and unique types. **Working-canon proposal
(user-authorised 2026-12-25, §22.4): eight elements** — Radiance, Verdance,
Tide, Stone (Protector-associated) and Ember, Storm, Frost, Void
(Purist-associated). Corruption/the Outside is **not** an element and must
never be presented as one; Void (divine absence/ending) is distinct from it.
The three normal skills carry Radiance, Ember, and Void — matching her
gold/red/purple palette and spanning both factions from early on. The other
five elements reach the player through the major abilities (§4.6, §22.5) as
combo finishers, dash/guard echoes, and status effects, so enemy
weaknesses/resistances can span all eight without adding skill buttons.

The elements are built into the protagonist by an unknown creator and draw on powers associated with divine domains.

She can eventually use elements associated with both divine factions:

- Protectors.
- Purists.

She obtains divine elements through:

- Defeating powerful divine remnants.
- Finding divine relics.
- Recovering memories associated with gods and their domains.

## 4.2 Fixed skill elements

Every skill has a permanently fixed element.

The player cannot:

- Equip a different element separately.
- Change a skill's element.
- Change an element through upgrades.

Each element has completely different weapon forms and skills.

## 4.3 Loadout

- Three normal skills.
- One ultimate.

Normal skills have individual cooldowns.

There is no shared energy pool for normal skill activation.

**Working-canon proposal (user-authorised 2026-12-25, §22.5) — the exact
kit:**

| Slot | Skill | Fixed element | Crystal form | Role |
|---|---|---|---|---|
| Normal 1 (Ch.1) | **Dawnbrand Arc** | Radiance | Greatblade | Fast close/mid arcs; combo starter; analysis builds fastest on Radiance hits |
| Normal 2 (Ch.2) | **Cinder Halo** | Ember | Orbiting shard ring / shield-burst | Defensive AoE, knockback, interrupts; protects others, not only herself |
| Normal 3 (Ch.4) | **Umbral Lance** | Void | Spear/bow | Piercing line shot; long range; marks targets for combo finishers |
| Ultimate (Ch.9 memory) | **Eclipse Requiem** | Radiance + Void (eclipse) | All forms enhanced; shard wings | Transformation (§3.4); every skill gains its eclipse variant for the duration |

Optional-boss unique crystal abilities integrate as **combo-route
finishers / major-ability variants**, never as a fourth skill button or an
equip/swap system (working-canon proposal, same authorisation).

## 4.4 Skill unlocking

- Normal skills unlock at fixed story points.
- The ultimate unlocks through a major recovered memory.
- Skill upgrades are obtained through a skill tree.
- Major memories permanently unlock combat abilities.
- Smaller memories primarily reveal lore and personality.

## 4.5 Skill trees

Three separate skill-tree categories:

- Offensive.
- Defensive.
- Mobility.

The trees combine linear upgrades and optional branching paths.

Skill-tree resets are only available at sanctuaries.

## 4.6 Skill combos

The player can use skills flexibly.

Certain sequences trigger special attacks.

Not every combination connects into a special combo.

The skill tree displays possible connections.

Players learn combos through:

- Experimentation.
- Visual cues.
- Tutorials.
- Combat challenges.

There are approximately 5–7 major abilities across the game.

**Working-canon proposal (user-authorised 2026-12-25, §22.5): six major
abilities**, each carrying one of the remaining elements (or anti-corruption)
into combos without new buttons:

1. **Corruption Severance** (Ch.3) — absorb/sever early corruption and
   cleanse corrupted sanctuaries, at the canon terrible cost; breaks
   corruption shields. Never reverses full corruption.
2. **Stormstep** (Ch.5, Storm) — lightning dash-strike; extra dash charge;
   dashing through a marked enemy triggers a Storm echo.
3. **Stoneheart Guard** (Ch.6, Stone) — crystal shield parry; perfect parry
   staggers and opens a combo window.
4. **Frostveil** (Ch.7, Frost) — perfect dodge slows/freezes attackers
   briefly; Frost echo on the next skill.
5. **Tidebound Recall** (Ch.8, Tide) — recall shards through enemies,
   partially refunding the last skill's cooldown on a clean combo.
6. **Aegis Bloom** (Ch.11, Verdance) — protective bloom that shields Mira
   and nearby allies and restores crystal-repair energy on perfect play.

## 4.7 Memory-based progression

Major memories can be obtained through:

- Major boss fights.
- Divine ruins.
- Relics.
- Story events.

Memories reveal:

- The protagonist's past.
- Her original purpose.
- Her connection to divine civilization.
- Her original weapon form.

---

# 5. COMBAT SYSTEM

## 5.1 Combat philosophy

Combat combines:

- Fast action.
- Tactical skill management.
- Elemental knowledge.
- Enemy observation.
- Dodging and counters.
- Skill sequences and combos.

The game rewards timing, awareness, and understanding enemy behavior.

## 5.2 Three separate combat systems

Keep these systems distinct:

**Normal skills**

- Individual cooldowns.
- No shared skill energy pool.

**Crystal repair**

- Dedicated energy resource.
- Used to repair and regenerate the crystal system.

**Ultimate**

- Separate activation gauge.
- Separate duration.
- Not the same resource as crystal repair or skill cooldowns.

## 5.3 Ultimate gauge

The gauge fills through:

- Consecutive attacks without taking damage.
- Skill combos and chains.
- Perfect dodges.
- Counters.

## 5.4 Enemy elemental interactions

Enemies have:

- Elemental weaknesses.
- Elemental resistances.
- Defensive patterns.

These encourage specific elemental choices and combo routes.

## 5.5 Enemy analysis

Enemy weaknesses are not immediately revealed.

**Q186 — Confirmed:** Attacking an enemy automatically analyzes it and gradually reveals its weaknesses and resistances.

**Q187 — Confirmed:**

- Fully analyzed enemies have weaknesses highlighted directly on them.
- Their weaknesses and resistances are permanently recorded in a bestiary.

**Q188 — Confirmed:** The bestiary can only be accessed outside combat.

**Q189 — Confirmed:** Each bestiary entry contains:

- Elemental weaknesses.
- Elemental resistances.
- Basic enemy stats.

**Q190 — Confirmed, clarified 2026-12-25:** The bestiary displays exact
enemy locations in the sense of **region + named spawn areas + spawn
conditions** (e.g. dungeon depth band, corruption state, story phase) where
the type can be found. It must not show misleading fixed pinpoint points
that imply a guaranteed spawn — especially for rare variants, which are
random replacements, not placed at fixed rare points.

**Q191 — Confirmed:** The bestiary does not track enemy defeat counts.

## 5.6 Rare enemy variants

**Q192 — Confirmed:** Rare variants have different appearances and stronger stats.

**Q193 — Confirmed:** They randomly replace normal enemies in their regions.

**Q194 — Confirmed:** Their approximate spawn chance is 5%.

**Q195 — Confirmed:** They reward more XP and better upgrade materials.

**Q196 — Confirmed, clarified 2026-12-25:** Their visual differences are
subtle but **readable**: a distinct glow and/or colour shift (e.g. glowing
eyes, altered palette) that is genuinely perceptible at phone size in combat
lighting, with shape/glow redundancy, not colour alone.

**Q197 — Confirmed:** Players identify them through their appearance. **No
marker** — no icon, nameplate change, outline, or sound sting.

**Q198 — Confirmed:** Rare variants can appear in dungeons, but only on deeper levels.

**Q199 — Confirmed:** Dungeon rare variants gain stronger stats as dungeon depth increases.

**Q200 — Decided (Neonyne, 2026-12-25): yes.** Rare variants can drop
**unique materials rarely** — a low-chance drop (tuning data) of materials
found nowhere else, on top of their extra XP and better ordinary materials.
The rarity must stay a pleasant surprise, not a farm gate: no progression
step may require grinding rare variants.

---

# 6. CHARACTER PROGRESSION

## 6.1 Levels and attributes

Traditional character levels.

Attributes:

- Health.
- Attack power.
- Energy.
- Mobility.

## 6.2 Experience

XP sources:

- Combat.
- Exploration.
- Quests.
- Dungeon completion.

## 6.3 Enemy levels and scaling

- Enemy levels are always displayed above enemies.
- Enemies scale with the protagonist's level.
- Regional minimum and maximum levels limit scaling.
- All bosses scale with the protagonist's level.

**Everything scales, including optional bosses (Neonyne, 2026-12-25).**
This **supersedes** the earlier fixed optional-boss difficulty decision:
optional bosses are no longer fixed-level walls. They can still be dangerous
through a **level offset** above the scaled baseline (data, e.g. +N levels
within/above the regional band), harder mechanics and phases, and hostile
environments — and environmental warnings still signal danger before
engagement. Danger comes from design, not from refusing to scale.

---

# 7. THE WORLD

## 7.1 General geography

**World Q1 — Confirmed:** One enormous continent surrounded by oceans.

**World Q2 — Confirmed:** The continent is mostly connected land, with:

- Major mountain ranges.
- Enormous lakes.
- Inland seas.

These features naturally divide the continent into regions.

**World Q3 — Confirmed:** The continent has varied climates, with corruption creating strange environmental distortions throughout it.

## 7.2 Central landmark

**World Q4 — Confirmed:** The geographical center contains the ruins of the ancient divine capital.

**World Q5 — Confirmed:** The ancient capital was physically destroyed during the Divine War, leaving enormous ruins.

**World Q6 — Confirmed:** Its surroundings contain:

- Corrupted wilderness.
- Ruined settlements.
- Ancient battlefields.

**World Q14 — Confirmed:** The Central Region is the most dangerous region and includes:

- Dead forests.
- Corrupted wilderness.
- Ruined divine cities.
- Ancient battlefields.
- Enormous craters.
- Reality distortions.
- Dimensional rifts.

## 7.3 Five major regions

**World Q8 — Confirmed:** Five major geographical regions.

**World Q9 — Confirmed:** North, South, East, West, and Central.

Natural barriers such as mountain ranges, inland seas, and forests separate them.

### North

**World Q10 — Confirmed:**

- Dense ancient forests.
- Snowy valleys.
- Forgotten ruins.

### South

**World Q11 — Confirmed:**

- Dry badlands.
- Warm forests.
- Abandoned kingdoms.

### East

**World Q12 — Confirmed:**

- Vast mountain ranges.
- Deep valleys.
- Ancient fortresses.

### West

**World Q13 — Confirmed:**

- Coastlines.
- Open plains.
- Ancient settlements.

### Center

The destroyed divine capital and its corrupted surroundings form the Central Region.

## 7.4 Human survival

**World Q7 — Confirmed:** Humanity survives in scattered kingdoms and villages, with fortified regions separated by dangerous corrupted territories.

## 7.5 Protagonist's awakening location

**World Q15 — Confirmed:** The protagonist awakens in the Western Region, on an ancient battlefield near an abandoned kingdom, surrounded by the remains of thousands of soldiers.

**World Q16 — Confirmed:** The battlefield's true history is unknown at first and revealed gradually through exploration, memories, and discoveries.

## 7.6 The abandoned Western kingdom

**World Q17 — Confirmed:** The abandoned kingdom was wiped out by corruption.

**World Q18 — Confirmed:** It fell several centuries ago, and nature has reclaimed much of its territory.

**World Q19 — Confirmed:** Its remains consist of one enormous ruined capital surrounded by abandoned villages.

**World Q20 — Confirmed:** Its architecture was classical fantasy:

- Elegant castles.
- Marble buildings.
- Grand plazas.

**World Q21 — Confirmed:** The ruined capital is mostly peaceful, but dangerous pockets remain hidden throughout it.

**World Q22 — Confirmed:** Small groups of scavengers and explorers inhabit parts of the ruined capital.

**World Q23 — Confirmed:** These groups search for:

- Ancient divine relics and artifacts.
- Valuable materials and resources.
- Forgotten knowledge and historical documents.

---

# 8. WORLD TRAVEL AND MAP

## 8.1 Connections between regions

**World Q24 — Confirmed:** The regions connect through a mixture of:

- Ancient roads.
- Natural routes.
- Dangerous shortcuts.

**World Q25 — Confirmed:** Regions unlock gradually through the main story.

**World Q26 — Confirmed:** Players physically travel through connected roads and routes. Sanctuary fast travel is also available.

## 8.2 World map presentation

**World Q27 — Confirmed:** The map is an illustrated fantasy map that gradually reveals areas as the player explores.

**World Q28 — Confirmed:** The protagonist reconstructs the world map from discovered fragments.

**World Q29 — Confirmed:**

- NPCs and explorers provide map fragments.
- Exploration and discovering landmarks reveal additional areas.

**World Q30 — Confirmed:** Unexplored territory shows rough geographical outlines, but landmarks and details require exploration.

## 8.3 Map design rules

- The world map is an illustrated medieval fantasy map.
- Unexplored territory has rough geographical outlines.
- Explored areas reveal landmarks and geographical details.
- NPCs and explorers can provide map fragments.
- Discovering landmarks reveals additional areas.
- The protagonist gradually reconstructs the map.
- Sanctuary fast travel is available between discovered sanctuaries.
- Physical travel remains important.
- Exact map scale, coastline, rivers, roads, and settlement positions remain undecided.

---

# 9. SPECIES AND CIVILIZATIONS

## 9.1 Major intelligent species

**World Q31 — Confirmed:** The world has humans and several distinct fantasy species. Nonhuman civilizations have their own cultures, histories, territories, and kingdoms.

**World Q32 — Confirmed:** There are 5–6 major intelligent species, alongside smaller groups.

**World Q33 — Confirmed:**

- Some species cooperate.
- Others have deep historical conflicts.
- Relationships vary by region, culture, and history.

**World Q34 — Confirmed:** The major intelligent species were created by different gods, each associated with a particular domain.

**World Q35 — Confirmed:** Gods intended specific purposes for their creations, but those species developed beyond their creators' expectations.

**World Q36 — Confirmed:** During the Divine War, some species fought for the gods, while others rebelled against divine control.

**World Q37 — Confirmed:** After the Divine War, different species experienced different fates:

- Some civilizations collapsed.
- Some became scattered.
- Some rebuilt.
- Some nearly went extinct.

**World Q38 — Confirmed:** Some species retain ancestral homelands, while others are spread across multiple regions.

**World Q39 — Confirmed:** Some intelligent species were completely consumed by corruption and disappeared.

**World Q40 — Confirmed:** Species fully consumed by corruption become monstrous creatures and lose their original intelligence.

**World Q41 — Confirmed:** Full corruption is irreversible.

**World Q42 — Confirmed:** The protagonist can slow or stabilize early-stage corruption, but cannot reverse it.

## 9.2 Six major species

**World Q43 — Confirmed:** The major species roster is:

1. Humans.
2. Elves.
3. Beastfolk.
4. Dwarves.
5. Dragons.
6. Artificial beings.

## 9.3 Species origins

**World Q44 — Confirmed:** All six species have divine origins in the broader history, but their creator gods, ancestral homelands, and survival histories differ.

Important distinction: Artificial beings were later created by ancient civilizations using divine technology. They were not directly created by gods.

## 9.4 Artificial beings

**World Q45 — Confirmed:** Artificial beings were created by ancient civilizations using divine technology.

Their exact origins, culture, and relationship to the protagonist remain to be developed.

## 9.5 Dragons

**World Q46 — Confirmed:** Dragons were ancient intelligent beings who formed alliances with different gods and divine factions.

**World Q50 — Confirmed:** Dragons primarily inhabit hidden mountain territories in the East.

Their exact government, houses, leaders, and political structure are not yet user-confirmed.

## 9.6 Elves, dwarves, and beastfolk

**World Q47 — Confirmed:**

- Elves: magical scholars.
- Dwarves: master engineers.
- Beastfolk: tribal warriors.

These are broad cultural identities, not a requirement that every individual or community behaves identically.

## 9.7 Current population distribution

**World Q48 — Confirmed:**

- Humans and beastfolk are widespread.
- Elves and dwarves are isolated.
- Dragons are rare.
- Artificial beings are scattered across the continent.

**World Q49 — Assistant-proposed working distribution, not explicitly user-selected:**

|Region|Suggested population concentration|
|---|---|
|North|Elves|
|South|Beastfolk|
|East|Dwarves|
|West|Humans|
|Center|Mixed survivors and ruins|

These are population concentrations, not exclusive territories. Dragons remain concentrated in hidden Eastern mountain territories, and artificial beings are scattered.

---

# 10. DIVINE CIVILIZATION

## 10.1 Structure

The divine civilization was organized:

- Supreme God at the top.
- Lesser gods with specific domains and responsibilities.
- Competing factions with different beliefs about mortal life.

## 10.2 Divine War

The divine civilization destroyed itself in a civil war over humanity and mortal civilization.

Two main factions:

**Protectors**

- Believe humanity deserves survival.
- Believe mortal species should develop independently.
- Believe mortals should have self-determination.

**Purists**

- Believe humanity is flawed and dangerous.
- Believe mortal civilization is unworthy of continuation.
- Believe their actions are justified.

Neither faction is purely good or evil.

## 10.3 Supreme God

- Still exists after the Divine War.
- Cannot normally intervene.
- Sacrificed power to preserve the world from collapse.
- Regrets the destruction caused by the gods.
- Believes humanity should eventually surpass the gods.

Do not claim the Supreme God's sacrifice caused the original corruption. Corruption existed before the Divine War.

## 10.4 Species and the gods

The major intelligent species have divine origins, with different creator gods and domains.

**Working-canon proposal (user-authorised 2026-12-25, §22.3):** Supreme God
**Aevon** above eight lesser gods, four per faction, each bound to one
element/domain. Protectors: **Ilyra** (Radiance/dawn/mercy — humans),
**Sylune** (Verdance/growth/wild life — beastfolk), **Lirien**
(Tide/memory/passage — no single species; guide of the dead, patron of
healers), **Bramok** (Stone/craft/endurance — dwarves; reluctant Protector).
Purists: **Ashkar** (Ember/judgement/purification — dragons, whose allegiance
later split), **Thalor** (Storm/freedom/wrath — no single species; joined the
Purists for freedom from mortal claims, not cruelty), **Morvain**
(Frost/stasis/preservation — elves), **Vexara** (Void/absence/endings — no
species; artificial beings were **not** created by Vexara or any god).
Neither faction is purely good or evil; every god believed their course was
justified. Full table in §22.3. These names/domains are proposals, not
original Q answers.

---

# 11. THE OUTSIDE ENTITY AND CORRUPTION

## 11.1 Origin

- Corruption existed before the Divine War.
- It originated outside the world.
- The gods unknowingly awakened it.
- It wants to consume the world and transform it into something resembling its own dimension.

## 11.2 Manifestation

Corruption manifests through:

- Invisible corruption gradually changing beings and landscapes.
- Dimensional rifts.
- Distorted geography.
- Monstrous transformations.
- Reality-breaking phenomena.

## 11.3 Protagonist's relationship with corruption

- Her crystal system can absorb and destroy corruption at terrible cost.
- The crystal system recognizes the outside entity as an ancient enemy.
- Her body reacts violently to its presence.
- The entity considers her something that should never have existed.
- She was designed to kill beings that normally cannot die.

## 11.4 Entity discovery

The Supreme God knew about the protagonist's hidden capability.

The Supreme God concealed it because:

- Other gods might control or weaponize her.
- The outside entity might discover her existence.

The entity eventually discovers her after taking control of the Supreme God's corpse.

## 11.5 Final manifestation

The entity merges with the Supreme God's corpse, consumes and transforms it, and takes control.

Fragments of the Supreme God's consciousness remain trapped.

The entity briefly manifests near the end before the final confrontation.

Its appearance is constantly changing:

- Masses of eyes.
- Limbs.
- Unnatural shapes.
- Constantly transforming anatomy.

---

# 12. STORY STRUCTURE

## Arc 1 — Awakening (Chapters 1–5)

Main subjects:

- Protagonist awakens on the battlefield.
- Meets the young girl and travelling healer.
- Discovers the world and its dangers.
- Begins restoring locked abilities.
- Learns basic survival and combat.
- Starts investigating her identity.

## Arc 2 — Revelation (Chapters 6–10)

Main subjects:

- Divine civil war history.
- The religious organization.
- The protagonist's connection to divine civilization.
- The previous religious leader.
- Recovery of major memories.
- Discovery of her original purpose.

## Arc 3 — Truth (Chapters 11–15)

Main subjects:

- Major catastrophe.
- Truth about the gods.
- The protagonist's hidden origin and purpose.
- The outside entity.
- The Supreme God.
- Corruption resolution.
- Final choice and epilogue.

Chapter endings vary and can include:

- Major bosses.
- Revelations.
- Dramatic world changes.
- Significant changes to the protagonist.

**Working-canon proposal (user-authorised 2026-12-25, §22.6):** a concise
chapter-by-chapter beat outline for all 15 chapters / 3 arcs, including
region-unlock order (West → South → East → North → Center) and where skills,
major abilities, and the ultimate unlock. It is a proposal to author from,
not original Q answers, and it preserves every confirmed beat above.

---

# 13. THE YOUNG GIRL AND HEALER

## 13.1 The girl

**Working-canon proposal (user-authorised 2026-12-25, §22.2):** the girl is
**Nia**; the travelling healer is **Maren Holt**.

A brave, stubborn young girl finds the protagonist alongside a travelling healer.

She gives the protagonist a temporary name and travels with her early in the story.

She dies early while sacrificing herself to save the protagonist.

## 13.2 Protagonist's reaction

Initially:

- The protagonist understands the physical event.
- She does not understand the emotional significance.
- Her crystals destabilize and attack nearby.
- She carries the girl's body.
- The healer helps her.

Over time:

- She processes grief through memories and relationships.
- Learns emotions.
- Periodically visits the girl's grave.
- Eventually accepts the girl's death while preserving her memory.

## 13.3 The healer

The healer recognizes the crystal system's divine connection.

They recognize the protagonist from forbidden religious texts describing her as an ultimate divine weapon.

These texts are preserved:

- Under ancient temples.
- By secret religious orders.
- In scattered forbidden libraries.
- Through the healer's family for generations.

The healer has a mission connected to divine ruins and studies ancient texts to restore the world.

They discover that corruption is worse than expected.

The healer joins the religious organization to gain forbidden knowledge, disappears for a long time, and returns at a critical chapter partially corrupted but physically healthy.

Initially, the healer lies about what happened, then confesses.

They discovered records revealing the true cause of corruption.

---

# 14. THE RELIGIOUS ORGANIZATION

## 14.1 Structure and beliefs

A centralized church led by a supreme religious leader.

Its members interpret the protagonist differently:

- Holy weapon.
- Abomination.
- Research or capture subject.
- Key to restoring the world.

## 14.2 Previous leader

Believes the gods were flawed and their mistakes destroyed the world.

Wants to harness divine power to restore the world under human control.

Secretly:

- Is a human artificially enhanced with divine power.
- Keeps their identity hidden from the church.
- Discovers the protagonist's true purpose.
- Fears her and tries to capture or control her.

They are killed in a major multi-phase mid-game boss fight during Chapters 6–10.

Their enhancements are progressively revealed during the fight.

## 14.3 Successor

A woman in her 30s with a normal human name.

Characteristics:

- Calm.
- Intelligent.
- Diplomatic.
- Elegant.
- Wears traditional church robes and refined clothing with subtle religious symbols.

She was close friends with the previous leader but opposed their methods.

Secretly sabotaged their experiments. The previous leader suspected her but had no proof.

## 14.4 Successor's knowledge

She:

- Secretly supports the protagonist.
- Knows the truth of ancient divine civilization.
- Believes the protagonist is humanity's last hope.
- Believes the protagonist must kill the Supreme God.
- Never directly tells the protagonist this.
- Remains in power through the ending.

The protagonist discovers the truth herself.

## 14.5 Relationship with protagonist

- Treats the protagonist as an equal.
- Has genuine affection for her.
- Protective older-sister-like bond.
- Sometimes teases her.
- The protagonist is confused by jokes and sometimes takes them literally.
- Knows about the girl's sacrifice but never brings it up unless the protagonist does.

---

# 15. FINAL BOSS AND ENDING

## 15.1 Final boss

The final boss is the corrupted corpse of the Supreme God.

Appearance:

- Beautiful but horrifying.
- Angelic figure.
- Corrupted beyond recognition.

The outside entity controls the corpse.

Fragments of the Supreme God's consciousness remain trapped inside.

## 15.2 Defeat

Defeating the entity's control removes corruption from the body.

The Supreme God briefly regains consciousness and speaks to the protagonist.

The Supreme God reveals:

- The protagonist was created to kill them.
- They had waited since the ancient war.
- They wanted her to fulfill her purpose but discover the truth first.

This does not mean the Supreme God created her.

The Supreme God:

- Feels guilt and regret.
- Regrets humanity inheriting the gods' mistakes.
- Believes humanity should surpass the gods.
- Is sorrowful that the protagonist must kill them.

## 15.3 Final decision

The Supreme God apologizes for the protagonist's suffering, reassures her that she is free to choose her purpose, warns that the entity may return, and thanks her for saving the world.

The protagonist hesitates but ultimately kills the Supreme God to protect the world, not out of obedience.

## 15.4 Loss of powers

After killing the Supreme God:

- The protagonist loses all powers.
- Crystal abilities disappear completely.
- The crystals disappear.
- She becomes an ordinary android.

She instinctively tries to summon the crystals, but nothing happens.

She feels relief at being free from weaponhood.

## 15.5 Corruption resolution

After killing the Supreme God, she uses remaining crystal power to absorb and destroy the world's corruption.

This consumes the divine energy sustaining her abilities.

The entity is pushed back beyond reality, not necessarily destroyed.

## 15.6 Epilogue

The protagonist travels alone beyond the kingdoms.

She:

- Keeps the girl's name.
- Seeks a quiet life.
- Helps ordinary people.
- Forms friendships.
- Begins a new journey with her own purpose.

No post-credits scene.

The game ends as her journey begins.

---

# 16. SANCTUARIES

Sanctuaries provide:

- Healing.
- Repair.
- Saving.
- Skill management.
- Skill-tree resets.
- Fast travel between discovered sanctuaries.

Some sanctuaries are corrupted and must be cleansed.

Story events can threaten sanctuaries.

Cleansing a sanctuary:

- Permanently restores it as a safe zone.
- Restores all sanctuary functions.

Resting:

- Respawns all regular enemies.
- Does not respawn defeated bosses.

**Respawn radius/timing anti-farm rules (Neonyne, 2026-12-25; values are
data):**

- Enemies never respawn inside a sanctuary's safe radius, in the player's
  sight, or on top of the player.
- Resting again only re-triggers respawn after a minimum time **and/or**
  after the player has left the sanctuary radius and travelled a minimum
  distance — resting in a loop at one sanctuary must not farm the same
  spawns (or re-roll rare variants) instantly.
- Spawn points near a sanctuary stay clear until the player leaves the
  area; rare-variant rolls happen at spawn generation under the same
  anti-farm gating, not per rest press.

**Death (Neonyne, 2026-12-25): death always returns her to the last
sanctuary** — in dungeons and everywhere else. Dungeon progress (rooms,
depth, run state) is lost; **story progress, crystal progress (unlocks,
upgrades, major abilities), and bestiary/analysis progress are kept.**
Defeated bosses stay defeated.

---

# 17. BOSSES

## 17.1 Main bosses

- Important to the fixed main story.
- Can reveal major memories and abilities.
- Have distinct combat patterns.

## 17.2 Optional bosses

- Hidden throughout the world.
- Also appear in optional dungeons.
- Can be encountered early.
- Environmental warnings indicate danger.
- **Scale with the protagonist like everything else (2026-12-25,
  superseding fixed difficulty)**, with a data-driven level offset,
  mechanics, and environment providing the extra danger (§6.3).

Rewards:

- Unique crystal skills or abilities.
- Rare skill-tree upgrade materials.

Some optional bosses require:

- Specific elements.
- Particular combo strategies.
- Understanding of attack patterns.

---

# 18. OPTIONAL DUNGEONS

## 18.1 Generation

Procedurally generated dungeons.

Generation uses handcrafted rooms arranged randomly, rather than fully random geometry.

## 18.2 Difficulty and rewards

- Difficulty increases with depth.
- Stronger enemies appear deeper.
- Rewards improve with depth.
- Final boss guards the deepest reward room.

**Data-driven dungeon rules (Neonyne, 2026-12-25):** room categories and
pools, connector rules, depth bands, the "deeper levels" rare-variant
threshold, enemy/variant scaling per depth, and reward tables per depth are
all **dungeon-profile data**, validated before entry (completable, deepest
room/boss reachable, no soft-locks) and reproducible from seed. New dungeon
types are new profiles, not new code.

## 18.3 Bosses

Dungeon content includes:

- Unique dungeon bosses.
- Rare recurring bosses.

Bosses drop:

- Crystal upgrades.
- Rare upgrade materials.

No conventional weapons or armor are dungeon rewards.

## 18.4 Death

Dying anywhere — dungeon or open world — returns the protagonist to the
last sanctuary (§16). Dying in a dungeon also removes dungeon progress;
story, crystal, and bestiary progress are kept.

## 18.5 Rare enemy variants

Rare variants:

- In dungeons, can spawn in deeper levels only (region spawns per §5.6).
- Become stronger as dungeon depth increases.
- Have a 5% approximate spawn chance in their normal regions.
- Their dungeon-specific spawn chance has not been separately established.

---

# 19. WORLD-BUILDING DETAILS STILL UNDECIDED

The following details must remain open until the user approves them.

## Geography

- Continent name.
- Exact continent shape and scale.
- Exact coastline.
- Names of the five regions.
- Names and positions of inland seas and lakes.
- Mountain range positions.
- River systems.
- Roads, bridges, and natural passages.
- Exact location of the divine capital.
- Exact location and boundaries of the corrupted zone.

## Kingdoms and cities

- Names of human kingdoms.
- Names of elven settlements.
- Names of dwarven city-states.
- Names of beastfolk territories.
- Names of dragon territories.
- Names of major cities and villages.
- Political relationships and conflicts.
- Exact number of kingdoms.

## Species

- Physical appearance of each species.
- Lifespans.
- Languages.
- Religion and cultural practices.
- Internal political divisions.
- Specific creator gods.
- Current population sizes.
- Smaller intelligent species.
- Whether artificial beings have their own civilization.

## Divine civilization

- Divine hierarchy details beyond §22.3.
- Relationships between gods beyond §22.3.
- Exact chronology of the Divine War.
- Specific battles and locations.
- Exact roles of species during the war.
( God names/domains/factions are a working-canon proposal, §22.3. )

## Story geography

- Main settlements visited (chapter route/beats are proposed in §22.6).
- Boss locations.
- Sanctuary locations.
- Dungeon locations.
- How the world changes during major story events.

## Enemy and combat

- Final enemy roster.
- Enemy types and attack patterns.
- Unique enemy variants.
- Detailed bestiary interface and presentation.
( Elemental roster is now a working-canon proposal, §22.4; Q200 is decided
yes, §5.6. )

## Other undecided design details

- Exact experience/level curve and health/attack/energy/mobility formulas.
- Exact optional boss roster.
- Exact number and locations of sanctuaries.
- Exact identity/history of protagonist's creator.
( Title, names, gods/domains, elemental roster, exact skills/ultimate, major
abilities, and chapter beats are working-canon proposals in §22,
user-authorised 2026-12-25 — revisable by Neonyne, not original Q answers.
Dungeon room/depth/reward rules are data-driven profiles, §18.2. )
- Exact origin/identity of outside entity.
- Whether outside entity can return after ending.

---

# 20. ASSISTANT-PROPOSED IDEAS — NOT CONFIRMED CANON

The following were proposed as reasonable extensions during world-building. They must not be treated as user-approved facts without confirmation.
Items 9–12 (species creator-god domains) and 14 (chapter route) have since
been **superseded by the user-authorised working-canon proposals in §22**
(2026-12-25) and are kept here only as history. **All other items remain
non-canon** — the 2026-12-25 authorisation did not cover them.

1. Elves are concentrated in the North.
2. Beastfolk are concentrated in the South.
3. Dwarves are concentrated in the East.
4. Humans are concentrated in the West.
5. The Central Region has mixed survivors and ruins.
6. Dragons are organized into several independent houses, each led by an elder.
7. There is no single dragon king.
8. The proposed dragon houses have different historical relationships with the Protectors and Purists.
9. Elves originated from a god associated with knowledge and nature.
10. Dwarves originated from a god associated with craftsmanship.
11. Beastfolk originated from a god associated with life and instinct.
12. Humans originated from a god associated with creation and civilization.
13. The Church is the most influential organized religious institution, but does not control every kingdom.
14. The proposed chapter-by-chapter regional route in Section 9 of the previous planning proposal is only a suggested route.
15. Proposed political arrangements for each region are not final.
16. The exact relationship between artificial beings and the protagonist remains open.

World Q49 population distribution is also assistant-proposed and not explicitly user-selected.

---

# 21. DEVELOPMENT AGENT INSTRUCTIONS

## Canon preservation

Treat every item explicitly marked confirmed in this document as established design.

Do not:

- Make the Supreme God the confirmed creator of the protagonist.
- Change the protagonist's canonical appearance.
- Turn the main story into a branching narrative.
- Make the divine factions purely good and evil.
- Make corruption reversible after complete transformation.
- Merge crystal repair energy, skill cooldowns, and ultimate gauge into one resource.
- Add manual weapon switching.
- Allow the player to change a skill's fixed element.
- Make the bestiary accessible during combat.
- Add enemy defeat counts to the bestiary.
- Add special markers to rare variants.
- Make optional bosses fixed-difficulty again — everything scales
  (2026-12-25); danger comes from level offset, mechanics, environment, and
  warnings.
- Treat assistant-proposed ideas (§20) as approved canon, or treat the §22
  working-canon proposals as original Q answers / unchangeable — they are
  user-authorised proposals Neonyne may revise.
- Put a marker on rare variants, pinpoint bestiary locations as guaranteed
  spawn points, or make ultimate self-damage punishing/lethal.

## Implementation priorities

For prototype and early development:

1. Implement protagonist movement and basic combat.
2. Implement crystal weapon transformations.
3. Implement fixed-element skills.
4. Implement individual skill cooldowns.
5. Implement crystal repair energy.
6. Implement ultimate gauge and transformation.
7. Implement enemy analysis and bestiary data.
8. Implement enemy scaling and regional level limits.
9. Implement sanctuary functions.
10. Build one representative region and a small set of enemy types before expanding the world.

## World implementation

The world should be data-driven where practical.

Keep separate data structures for:

- Regions.
- Settlements.
- Kingdoms.
- Species.
- Factions.
- Gods.
- Sanctuaries.
- Dungeons.
- Bosses.
- Enemy types.
- Enemy variants.
- Map fragments.
- Story chapters.

Do not hardcode the five regions as exclusive species territories.

Use geographical and cultural relationships instead.

## Narrative implementation

Keep story content separate from world data and gameplay systems.

The protagonist's memories should reveal information progressively.

Do not reveal major mysteries too early:

- Her creator.
- Her original purpose.
- The battlefield's true history.
- The full history of the Divine War.
- The Supreme God's knowledge.
- The outside entity's true nature.

The story must preserve the protagonist's eventual freedom to choose her own purpose.

---

# 22. WORKING-CANON PROPOSALS (user-authorised 2026-12-25)

> Everything in this section was created by Muse under Neonyne's explicit
> authorisation of 2026-12-25 to fill previously undecided content. These are
> **working canon proposals**: build and write from them, mark them as
> proposals in player-facing/internal material where the distinction
> matters, and expect Neonyne may revise any of them. They are **not**
> original Q/World-Q answers. Confirmed canon elsewhere in this document
> still wins on any conflict. In particular: **the Supreme God did not
> (as far as anyone knows) create Mira** — her creator remains unknown.

## 22.1 Title

**_Ruinlight_** — keep the working title as the proposed final title. One
mysterious word; ruin + light = a destroyed world and the hope/rebirth she
carries through it, and freedom from weaponhood at the end. Keeping it also
avoids renaming repo/folders/builds.

## 22.2 Names

| Who | Proposed name | Note |
|---|---|---|
| Protagonist (kept name) | **Mira** | Given by the girl; soft and human, a person's name, not a weapon's. She keeps it after learning her original name. |
| Protagonist (original name) | **Aurelith** | Recovered through major memories (Ch.9); the name her makers used. |
| Young girl | **Nia** | Brave, stubborn; names Mira; dies early sacrificing herself (Ch.2). |
| Travelling healer | **Maren Holt** | Recognises the crystal system from forbidden texts; family kept them for generations. |
| Supreme God | **Aevon** | Above both factions; sacrificed power to preserve the world; regrets the gods' destruction. Not confirmed as Mira's creator. |

Church previous leader and successor names are **not** proposed here and
remain undecided.

## 22.3 Gods, domains, factions

Eight lesser gods, one element/domain each, four per faction. Neither
faction is purely good or evil.

| God | Element / domain | Faction | Created / associated species |
|---|---|---|---|
| **Ilyra** | Radiance — dawn, mercy, beginnings | Protector | Humans |
| **Sylune** | Verdance — growth, wild life, instinct | Protector | Beastfolk |
| **Lirien** | Tide — memory, passage, the dead | Protector | None single; healers and guides of the dead |
| **Bramok** | Stone — craft, endurance, making | Protector (reluctant) | Dwarves |
| **Ashkar** | Ember — judgement, purification by fire | Purist | Dragons (allegiance later split) |
| **Thalor** | Storm — freedom, wrath, the open sky | Purist | None single; joined for freedom, not cruelty |
| **Morvain** | Frost — stasis, preservation, perfect memory | Purist | Elves |
| **Vexara** | Void — absence, endings, silence | Purist | None. Artificial beings were made later by ancient civilisations with divine technology — not by Vexara or any god. |

**Aevon**, the Supreme God, stands above the factions: continuance itself —
the first light and the last silence. Aevon knew of Mira's hidden capability
and concealed her from the other gods and the outside entity; that does not
make Aevon her creator.

## 22.4 Elemental roster (8)

Radiance, Verdance, Tide, Stone (Protector-associated); Ember, Storm, Frost,
Void (Purist-associated). Corruption/the Outside is not an element. Enemy
weaknesses/resistances span all eight; Mira's three skills carry Radiance,
Ember, and Void, and the six major abilities carry the rest into play
(§22.5), so every weakness is eventually answerable.

## 22.5 Exact skills, ultimate, major abilities

Normal skills + ultimate: see the table in §4.3 (**Dawnbrand Arc** /
Radiance greatblade, Ch.1; **Cinder Halo** / Ember shard-ring, Ch.2;
**Umbral Lance** / Void spear-bow, Ch.4; ultimate **Eclipse Requiem** /
Radiance+Void eclipse transformation, Ch.9 major memory). Combo routes are
authored sequences of these (e.g. Dawnbrand → Umbral Lance = marked-target
finisher; Cinder Halo → Dawnbrand = burning arc), shown in the skill tree.
Optional-boss unique abilities slot in as combo finishers / major-ability
variants, never a fourth button.

Six major abilities: **Corruption Severance** (Ch.3), **Stormstep** (Storm,
Ch.5), **Stoneheart Guard** (Stone, Ch.6), **Frostveil** (Frost, Ch.7),
**Tidebound Recall** (Tide, Ch.8), **Aegis Bloom** (Verdance, Ch.11) —
detail in §4.6. Ultimate self-damage follows the balanced/not-punishing
rule in §3.4.

## 22.6 Chapter beats outline (15 chapters, 3 arcs)

Region-unlock order: **West (Ch.1–3) → South (Ch.4–5) → East (Ch.6) →
North (Ch.7, North/East shore Ch.8) → return West (Ch.9) → church lands
(Ch.10) → North/East revisited (Ch.11–12) → Center (Ch.13–15)** — i.e.
macro order **West → South → East → North → Center**, with Ch.9–10 a
return leg through already-unlocked lands, not new region unlocks.
Beats preserve all confirmed canon; chapter titles are proposals.

Reconciled 2026-12-26: the Arc II content pack
(`content/arc2/`) was originally authored on a superseded
**South → East** assignment (Ch.6–7 South, Ch.8–9 East), conflicting
with Arc I ending in the South and Arc III's North/East → Center. The
pack now follows the order above (East Ch.6 → North Ch.7 → North/East
shore Ch.8 → return West Ch.9 → church lands Ch.10); that South → East
route is superseded and should not be authored from.

### Arc 1 — Awakening (Chapters 1–5)

1. **Ashes of the West** (West) — Mira wakes on the ancient battlefield;
   Nia and Maren find her; Nia names her Mira. First sanctuary; crystal
   system damaged/locked; **Dawnbrand Arc** unlocks. Boss: corrupted
   battlefield remnant. The demo/small build is a slice of this chapter's
   Western area.
2. **The Marble Ruin** (West) — ruined capital and villages, scavengers/
   explorers, dangerous pockets. **Cinder Halo** unlocks protecting Nia.
   Ending: Nia sacrifices herself to save Mira; crystals destabilise;
   Maren helps carry her body. Grave established.
3. **What the Dead Leave** (West) — grief she cannot name; first optional
   dungeon; Maren reveals the forbidden texts call her an ultimate divine
   weapon. **Corruption Severance** major memory; first corrupted sanctuary
   cleansed. Church scouts appear.
4. **Kingdom of Dust** (South) — badlands and warm forest; beastfolk
   communities; early-stage corruption slowed/stabilised, not reversed.
   **Umbral Lance** unlocks from a divine relic. Maren leaves to investigate
   divine ruins.
5. **The Ember Remnant** (South) — abandoned southern kingdom; boss:
   divine remnant of Ashkar. **Stormstep** major ability. Word arrives
   Maren has joined the religious organisation. Arc revelation: she was
   made to kill a god.

### Arc 2 — Revelation (Chapters 6–10)

6. **Fortresses of Stone** (East) — mountain fortresses, dwarven engineers,
   first dragon sighting. **Stoneheart Guard**. Church investigation begins;
   members split over Mira (holy weapon / abomination / subject / key).
7. **The Frozen Archive** (North) — snowy forests, elven scholars,
   Morvain's preservation gone wrong. **Frostveil**. Maren has disappeared
   inside the church; forbidden-library records point to corruption's true
   cause.
8. **The Inland Sea** (North/East shore) — Tide shrine of Lirien; memories
   of the Divine War, Protectors vs Purists. **Tidebound Recall**. The
   church successor makes secret contact and supports her.
9. **Eclipse Memory** (return West) — grave visit; major memory unlocks
   **Eclipse Requiem** and her original name, **Aurelith**; original
   purpose confirmed: kill the Supreme God. Creator still unknown —
   records were deliberately erased.
10. **The Hollow Choir** (church stronghold) — previous leader's
    multi-phase boss fight, enhancements progressively revealed; leader
    killed; church fractures; successor takes power and remains her ally.

### Arc 3 — Truth (Chapters 11–15)

11. **When the Sky Tore** (North/East revisited) — catastrophe: rifts open,
    sanctuaries threatened. Maren returns partially corrupted but healthy,
    lies, then confesses what the records showed. **Aegis Bloom**.
12. **The Dragon's Terms** (East) — dragon alliance negotiated, not
    commanded; truth about the gods' war and Aevon's sacrifice; approach
    to the Center opens.
13. **Capital of Ruin** (Center) — ruined divine capital, dead forests,
    reality distortions. Gods' truth and her hidden capability revealed;
    the outside entity begins to notice her.
14. **The Corpse of God** (Center) — entity manifests through Aevon's
    corpse; last sanctuaries; she chooses her purpose freely before the
    final confrontation.
15. **Ruinlight** (Center → epilogue) — final boss: entity-controlled
    corpse of Aevon; Aevon briefly regains consciousness, apologises,
    thanks her; she kills Aevon to protect the world, absorbs/destroys the
    corruption with the remaining crystal power, loses her powers, and
    walks into a quiet epilogue keeping the name Mira. No post-credits
    scene.

---

# END OF HANDOFF

**Current stopping point:** The world has five established geographical regions, six major species, a central ruined divine capital, and a broad history. The detailed map, kingdoms, gods, settlement names, and individual chapter locations still require development.

**Coverage:** Q1–Q200 (Q200 decided yes, 2026-12-25) and World Q1–Q50 (World Q49 assistant-proposed, not explicitly user-selected), plus Neonyne's 2026-12-25 decisions and the §22 working-canon proposals.
