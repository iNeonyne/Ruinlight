# Game Design Document — Consolidated Agent Handoff

**Document status:** Working design foundation — **full-game GDD** (see scope note below)  
**Coverage:** Original game design through Q200 (**Q200 decided 2026-12-25**), plus world-building through World Q50, plus Neonyne's decisions of 2026-12-25 and the user-authorised working-canon proposals in §22
**Genre:** Dark fantasy action RPG  
**Story structure:** fixed authored story, no branching. **Chapter count is not a hard limit (Neonyne, 2026-12-26): Muse is free to change the chapter count/structure as the story needs; the 12-chapter/3-arc plan (Arcs I 1–4 / II 5–8 / III 9–12, delegated fix-all 2026-12-26) is the working outline, not locked canon.**

> Source of truth. Treat confirmed decisions as canon. Do not silently change them, fill unanswered questions with assumptions, treat assistant-proposed ideas as canon, or contradict established lore. This consolidated handoff supersedes the earlier Current Canon document where it expands or clarifies it.
>
> **Scope (Neonyne, 2026-12-25): this GDD describes the full game** — five regions, all systems, and the current working chapter outline. **Chapter count is not a hard limit (Neonyne, 2026-12-26): Muse is free to change the chapter count/structure as the story needs; the 12-chapter/3-arc plan (Arcs I 1–4 / II 5–8 / III 9–12, delegated fix-all 2026-12-26) is the working outline, not locked canon.** The demo / small build remains a **small Western slice** of it (awakening area, one sanctuary, bounded exploration/combat, one boss); demo scope does not shrink the GDD, and GDD scope does not inflate the demo.
>
> **Working-canon proposals (user-authorised 2026-12-25):** Neonyne authorised Muse to create the previously undecided content listed in §22 (title, names, gods/domains/philosophies, elemental roster, exact 3 normal skills + ultimate, major abilities, chapter beats) as **working canon proposals**. They are marked as such wherever they appear: usable for design/build decisions, revisable by Neonyne, and **not** original Q/World-Q answers. Assistant-proposed ideas that were *not* authorised remain non-canon in §20.

> **Exodus + scattered gods rework (Neonyne, 2026-12-26) — read this first on world history:** the races originally lived together in **Threnos, in the Center**; they did not begin in exclusive species homelands or separate regional capitals. The **eight lesser gods once worked under Supreme God Aevon** in one divine order centred on Threnos/Center, each with a domain/responsibility. After Aevon's sacrifice and death, mortals fled outward and built the post-exodus capitals **Aldenmere (West), Kharum (South), Karadun (East), and Lirathen (North)**, then fought wars over land, resources, blame, and the gods. With no successor holding them together, the eight gods likewise **went their separate ways as individuals**. Protector/Purist are therefore post-Aevon philosophies/labels, never unified blocs, chains of command, or ownership of a species/region. Species concentrations are the exodus's result and are never exclusive; minorities and mixed communities remain everywhere. This rework preserves Story Q1–Q34, the cast, and the ending; Elyra's creator is still confirmed only in the finale, and death-to-sanctuary respawn is still gameplay only. Where older wording below says factions, ancestral homelands, creator-god ownership, or pre-existing regional capitals, this paragraph and the reconciled sections govern.
>
> **Visual production scale decision (Neonyne, 2026-12-26):** all newly authored world-space 2D pixel art uses 256 PPU; the 2×1 world-unit ground diamond is 512×256 px. UI uses independent screen-space scaling. Existing 48/128 PPU files are legacy until controlled re-authoring and verification. This supersedes older 48 PPU game-wide statements below; those statements remain only as historical descriptions of the integrated legacy Elyra/tile assets. See `docs/PIXEL_ART_PRODUCTION_BIBLE.md`.

**Confirmed names (Neonyne, 2026-12-26):** the girl is **Nia**, the travelling healer is **Maren Holt**, and the Supreme God is **Aevon**. These supersede their former §22 working-name/proposal status.
>
> **Game name decision (Neonyne, 2026-12-26):** the game is now
> **Eclipsia** (formerly Ruinlight). This supersedes the §22.1 working-title
> proposal to keep _Ruinlight_; folder paths remain unchanged for now.
> Repo renamed to `iNeonyne/Eclipsia` on 2026-12-26 (old
> `iNeonyne/Ruinlight` URL redirects; public, release v0.1.0 carried
> over). Story canon is unchanged.
>
> **Engine decision reversal (Neonyne, 2026-12-26; implementation
> decision, not story canon):** after Reddit Unity-vs-Godot research and
> stopping the Godot migration, Neonyne said **“Lets stay with unity.”**
> Eclipsia production therefore stays on **Unity + C#** in
> `~/workspace/ruinlight-demo`. The earlier same-day move to official
> Godot 4.8 stable + GDScript is **superseded history**: Godot/fork
> research (`~/workspace/ruinlight-design/research/godot-fork-choice.md`)
> and `~/workspace/ruinlight-godot` are stopped/reference/reusable-assets
> only, not production instructions. Gate 1A is the **Unity** Western
> Awakening Battlefield first-area slice, using the production assets in
> `~/workspace/ruinlight-godot/assets_final/{elyra,environment,supporting}`
> (not placeholder art). Development is **agents-only**; publishing still
> requires Neonyne's explicit go. Canon story, Elyra (original
> Aurelith), isometric dimetric camera for now with side camera parked,
> locked first-area style, per-character consistency, and **120 FPS
> render + 60 Hz combat simulation** remain unchanged.
>
> **First-area integration (decided 2026-12-26; brief:
> `~/workspace/user/files/Ruinlight_First_Area_Art_Asset_Brief_0_6nnk.md`):**
> The protagonist's kept name is now **Elyra**, replacing the earlier
> working name Mira; her original name remains **Aurelith** unless changed
> later. The first playable area is the **Western Awakening Battlefield**,
> the opening slice of Chapter 1, **Ashes of the West**: Elyra awakens among
> the remains of thousands of soldiers near the abandoned Western kingdom,
> meets **Nia** and travelling healer **Maren Holt**, establishes the first
> sanctuary, finds her crystal system damaged and partly locked, unlocks
> **Dawnbrand Arc** (via sanctuary/relic/remnant resonance — Neonyne,
> 2026-12-26; not by protecting Nia, which is Cinder Halo's Ch.2 beat),
> and faces a **corrupted battlefield remnant** boss.
> **Phase 1A's first-area slice is the current gate** — the priority playable
> slice before content scale. Camera for now: **isometric dimetric only** (below). Side camera is
> parked as a later authored option, outside demo/first-area scope. Pixel scale is superseded by the production decision dated 2026-12-26: **256 PPU for all new world-space pixel art**, with the standard 2×1 world-unit ground diamond authored at **512×256 px**. UI layout uses independent screen-space scaling. Existing 48/128 PPU assets and the integrated Elyra sheet are legacy migration inputs, not the new authoring standard. Preserve their approved world dimensions, foot pivots, silhouette and animation identity during re-authoring; never blindly upscale. See `docs/PIXEL_ART_PRODUCTION_BIBLE.md`. Performance target: **120 FPS render + 60 Hz combat
> simulation** with interpolation/input buffering. Corruption is **not an
> element**; it is an outside influence and must stay visually distinct from
> Elyra's white crystal core/shards and crystal effects (§26). Per-character art consistency
> is a hard rule (§2.2). This integration closes only name/camera/scale;
> every other open decision stays open (§19), including exact battlefield
> layout/dimensions, sanctuary appearance, boss design/attack set,
> Dawnbrand Arc unlock presentation, and weather/time-of-day/final palette. Approved first-area style reference (locked 2026-12-26): `~/workspace/ruinlight-design/first-area-style-reference.webp` (copy of `~/workspace/imagine_media/media-generation-edit-the-first-image-into-much-0-63e57068-e9ec-41e5-8704-5fd090b5a4ec.webp`) — warm cracked stone battlefield, white marble ruins/columns with vines, golden sanctuary shrine, navy banners with red cross, helmets/shields/swords among the remains, green reclaiming grass, and purple corruption pools kept visually distinct (not an element, never Elyra's white crystals, §26); Elyra as current production v3 — short white bob, half-lidded red eyes, pale porcelain skin, muted antique-gold halo/ear/belt accents, black segmented armour dress with gunmetal/silver trim, purple lining only, red gems/eyes only, and separate white floating shards (§26). The porcelain-mourner/twin-tail design is superseded history. Per-character consistency still governs.

> **Camera now / side parked (updated 2026-12-26, Neonyne: "keep
> isometric for now"):** **Isometric dimetric is the only current camera**
> for the demo, first area, exploration, traversal, combat, dungeons,
> sanctuaries, bosses, story scenes, and dialogue. **Side camera is
> parked as a future option only** (it might one day suit authored story
> moments); do not design or implement side segments in the first
> area/demo, and create no current tickets, scenes, transitions, or
> side-profile art for it. Revisit only later on Neonyne's explicit go,
> as a fresh design decision then. Current isometric gameplay holds
> **120 FPS render + 60 Hz combat simulation** with
> interpolation/input buffering.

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

**Chapter count is not a hard limit (Neonyne, 2026-12-26): Muse is free to change the chapter count/structure as the story needs; the 12-chapter/3-arc plan (Arcs I 1–4 / II 5–8 / III 9–12, delegated fix-all 2026-12-26) is the working outline, not locked canon.**

Current working outline: 12 major chapters divided into three arcs:

1. Awakening — Chapters 1–4.
2. Revelation — Chapters 5–8.
3. Truth — Chapters 9–12.

Chapter numbers/ranges elsewhere in this GDD are references to that working outline and may shift if chapters are added, merged, split, or reordered for the story.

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
- Does not know who created her at the story's start.
- Her original purpose was to kill the Supreme God.
- Designed to kill beings that normally cannot die.

**Creator decision (Neonyne, 2026-12-26): Elyra was created by the Supreme God.** This supersedes the earlier canon that her creator was unknown and the restriction "Do not state that the Supreme God created her" (kept here as history, no longer in force). **Motive decision (Neonyne, 2026-12-26): the Supreme God created Elyra to protect the world from the outside entity** — a contingency weapon able to kill gods, free the trapped Supreme God, and absorb corruption. **Reveal decision (Neonyne, 2026-12-26): Elyra learns the Supreme God created her only in the finale (Ch.12), told by the Supreme God themselves; earlier hints are allowed, but no confirmation before then (Neonyne, 2026-12-26).** Unresolved: how creation relates to the Supreme God concealing her.

**Body / ordinary life decision (Neonyne, 2026-12-26):** Elyra can eat, drink, and rest, and she learns to enjoy food and rest as part of becoming a person — not merely as optional functions or bodily needs (Neonyne, 2026-12-26). Meals and rest are part of her humanisation arc, not just systems.

## 2.2 Appearance

> **SUPERSEDED 2026-12-26 (Neonyne):** the locked design below (short bob / gold halo / purple / red-core, `main-character-locked.png`) is no longer current. Current Elyra design is §26 — production v3 colder/less-gold, white crystals; the Option A porcelain-mourner/twin-tail concept is superseded history. The text below is retained as history only; do not use it for new art.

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

**Per-character consistency (hard rule):** Elyra — and every major character
— is one construction, not a new drawing per pose. Same face, hair, outfit,
colours, and proportions across directions, expressions, animations, concept,
sprite, and UI portrait; identity sheet with exact anchors and cardinal
turnaround lock before any batch (research `pixel-character.md`). Production
scale: hero body 48×72 px in a 96×128 px cell, one PPU game-wide (48 PPU),
foot-centre pivot in metadata, integer scaling/nearest-neighbour.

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

**Naming update (decided 2026-12-26, superseding the §22.2 working name
Mira):** the girl names her **Elyra** — soft, human, a name for a person, not
a weapon. Her original name, recovered through memories, remains
**Aurelith** unless changed later. She keeps **Elyra** as a tribute.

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

White crystal shards assemble into weapon forms (§27): Dual Blades
(Radiance, Ch.1), Sword (Ember, Ch.2), Scythe (Void, Ch.4). The player
switches forms with the Form button; each form has 3 fixed-element
skills + 1 form-enhancing ultimate (Ch.8). No other manual weapon or
element switching.

## 3.3 Damage and repair

- The crystal system begins damaged and partially locked.
- Crystals can be repaired and regenerated using a dedicated energy resource.
- **Repair-energy healing converter (Framework V2 mechanics decision,
  2026-12-26, from `mechanics-plan/PROPOSAL.md` §4/§11.1):** between
  sanctuaries Elyra heals by converting repair energy — hold repair
  0.9 s, spend 25 repair energy → +18% HP and +40 crystal integrity
  (tuning data). Repair energy is earned from kills, elites, clean
  dodges, combo routes and Aegis Bloom. Sanctuary rest still fully
  heals/repairs. HP, crystal integrity, repair energy, ultimate gauge
  and skill cooldowns are separate pools; none substitutes for another.
  Sanctuary-only healing is rejected (it would force shorter legs and
  weaker enemies).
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
Tide, Stone (associated with gods later labelled Protector-leaning) and
Ember, Storm, Frost, Void (associated with gods later labelled
Purist-leaning). Those labels are post-Aevon philosophies, not blocs the
elements or gods belonged to while they worked under Aevon. Corruption/the Outside is **not** an element and must
never be presented as one; Void (divine absence/ending) is distinct from it.
Corruption effects must also stay visually distinct from Elyra's white
crystal core/shards and crystal effects (§26) — white crystal reads as
*her*, never as corruption; dark red is dress lining only.
The three crystal forms carry Radiance, Ember, and Void (§27), spanning
individual gods' domains from early on. The other
five elements reach the player through the major abilities (§4.6, §22.5) as
combo finishers, dash/guard echoes, and status effects, so enemy
weaknesses/resistances can span all eight without adding skill buttons.

The elements are built into the protagonist by her creator, the Supreme God (decided 2026-12-26; originally written as "unknown creator") and draw on powers associated with divine domains.

She can eventually use elements associated with individual gods across
both later Protector-leaning and Purist-leaning philosophies. No god or
philosophy owns her, an element, a species, or a region.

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

> **Superseded in part by §27 CRYSTAL FORMS (Neonyne, 2026-12-26):**
> the kit below is no longer the whole loadout. Elyra now has three
> crystal forms (Dual Blades/Radiance Ch.1, Sword/Ember Ch.2,
> Scythe/Void Ch.4), each with its own basic chain, 3 skills and a
> form-enhancing ultimate (Ch.8), switched with a Form button.
> Dawnbrand/Cinder/Umbral below become Skill 1 of their form (names,
> elements, cooldowns, numbers kept); their old weapon forms
> (greatblade / ring / spear-bow) and "no manual weapon switching"
> are retired. Read §27 first; this section is history + the retained
> rules (individual cooldowns, no shared pool, element-neutral basics).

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
| Ultimate (Ch.8 memory) | **Eclipse Requiem** | Radiance + Void (eclipse) | All forms enhanced; shard wings | Transformation (§3.4); every skill gains its eclipse variant for the duration |

Optional-boss unique crystal abilities integrate as **combo-route
finishers / major-ability variants**, never as a fourth skill button or an
equip/swap system (working-canon proposal, same authorisation).

**Basic shards are element-neutral (Framework V2 mechanics decision,
2026-12-26, proposal §11.2):** the basic 3-hit chain carries no element
(not Radiance), so weakness/resistance play belongs to the three
fixed-element skills and major abilities, and no enemy is ever immune
(weak ×1.35 / neutral ×1.0 / resist ×0.65, tuning data). Analysis
thresholds: 3 hits suspected / 8 confirmed / 15 exact; bestiary stays
outside combat (§5.5).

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

Skill-tree resets are only available at sanctuaries, and are **free**
there (Framework V2 mechanics decision, 2026-12-26, proposal §11.6);
crystal ranks/upgrades are permanent and never reset or refunded.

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
2. **Stormstep** (Ch.6, Storm) — lightning dash-strike; extra dash charge;
   dashing through a marked enemy triggers a Storm echo.
3. **Stoneheart Guard** (Ch.6, Stone) — crystal shield no-parry modifier; absorbs one hit,
   staggers and opens a combo window.
4. **Frostveil** (Ch.7, Frost) — dash Frost echo slows/freezes attackers (no perfect-dodge verb)
   briefly; Frost echo on the next skill.
5. **Tidebound Recall** (Ch.8, Tide) — recall shards through enemies,
   partially refunding the last skill's cooldown on a clean combo.
6. **Aegis Bloom** (Ch.5, Verdance) — protective bloom that shields Elyra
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
- Clean dodges.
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

## 5.7 Enemy roles, telegraphs and attack tokens (Framework V2, 2026-12-26)

Applied from `mechanics-plan/PROPOSAL.md` §5/§11 as working mechanics
canon (tuning data, playtest-revisable; no story canon changed):

- **Roles are distinct answers**, composed by threat budget, not count:
  swarm, front-line, rusher, kiter, caster, shield, bruiser, support,
  summoner, sniper, plus elite as a modifier. Standard pack 8–12 threat
  points, peak 14–18; at most 6 normal live enemies, at most 2
  same-answer roles, at most 1 support or summoner per pack.
- **Every damaging attack is telegraphed** in pose, shape, colour and
  sound (shape/motion carry meaning, never colour alone). Telegraph
  floor 27 ticks (0.45 s at 60 Hz); big hits 39–60 ticks; at most 3
  simultaneous telegraphs. A committed telegraph is never shortened;
  phase changes queue at decision boundaries and a punish window always
  survives a phase change.
- **Attack tokens** cap simultaneous attackers: 1 in Chapter 1, 2
  standard, 3 late-game. Enemies without a token reposition/circle;
  they never queue an untelegraphed hit.
- **AI states:** Idle → Alert → Combat → Search → Return. Leash 16 u;
  sanctuaries are no-aggro; leash/reset restores a regular enemy (never
  a boss or a collected reward) and closes chip-damage exploits.
  Interrupt points, not a poise bar, break enemy channels (proposal
  §11.8); clean dodge grants gauge only — no perfect-dodge slow-mo,
  parry or lock-on verb is added.
- **Difficulty presets — STILL OPEN, pending Neonyne (2026-12-26):**
  Story / Standard / Relentless slider bundles (proposal §5/§11.4) are
  a working proposal only, **not applied and not canon**; the earlier
  "adopted as working direction" wording here overstated it and is
  corrected by this note. Do not build presets as decided. Proposed
  principles if Neonyne approves: assists never lock story or rewards,
  and there is no hidden rubber-banding. Recorded in doc 07 /
  `DECISIONS_NEEDED.md`; approval, deferral, or rejection reopens/
  closes this line.
- Boss order/answers per proposal §5 (Ch.1 Remnant … Ch.12 Aevon corpse;
  finale order refuse → free → absorb → lose powers, §24.11–12).
  Eclipse Requiem unlocks Ch.8 (fixing the old Ch.9 table entry).

---

# 6. CHARACTER PROGRESSION

## 6.1 Levels and attributes

Traditional character levels. **Level cap 50 (Framework V2 mechanics
decision, 2026-12-26, proposal §6/§11.3; cap 60 rejected):** story pace
reaches ~39 by the finale (completionist 42–46); expected level at
chapter end 6, 9, 12, 15, 18, 21, 24, 27, 30, 33, 36, 39. Story grants
~40% of XP so farming is never required. Materials only (Crystal Shards
common, Resonant Cores uncommon, Divine Filaments rare and never
required); tracks Integrity I–V, Form 1–3 per skill (verb change, never
element), Ultimate 1–3; trees 20 nodes each, ~44 points at L39,
capstone per tree, cooldown-reduction cap 35%. **Death penalty is time
and position only** (proposal §11.5): no XP/material loss, ultimate
gauge resets to 0, dungeon run state lost but collected rewards and
analysis kept, boss resets (§5.7, doc 03 Death).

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

**Original mixed capital and the exodus (Neonyne, 2026-12-26):** the races
originally lived together in the Center, in and around **Threnos**, the
original mixed capital. They did not begin as separate peoples each confined
to its own regional homeland or capital. After **Aevon's sacrifice and
death**, the peoples fled outward from the Center into the West, South,
East, and North and built their regional capitals there. Flight and
resettlement led to wars over **land, resources, blame, and the gods**.
The present species concentrations are therefore a historical result of the
exodus and resettlement, not primordial or exclusive homelands: minorities
remained, travelled, and settled in every region, and mixed survivors remain
in the Center. **Threnos is the original mixed capital; Aldenmere (West),
Kharum (South), Karadun (East), and Lirathen (North) are post-exodus regional
capitals.** The macro map is a **ring map**: Threnos and the Center in the
middle, with the four regions and their post-exodus capitals around it
(North Lirathen, East Karadun, South Kharum, West Aldenmere). Exact sites,
routes, borders, and distances remain open. This does not by itself change
the confirmed dragon Eastern-mountain concentration or artificial beings
being scattered.

### 7.2.1 Exodus small details (delegated, 2026-12-26)

**Delegated small-detail canon (2026-12-26):** the details below flesh out
the exodus Neonyne settled above. They do not change settled canon:
concentrations stay real but never exclusive, the church stays a pantheon
church, Threnos stays a memorial/garden in the ending rather than a restored
empire, and nothing here confirms Elyra's creation before the finale
(Ch.12) — the blame myths below are deliberately incomplete or wrong.

**Shared life in Threnos and the Center.** Before the Divine War, Threnos
was a working mixed capital, not a symbol: human, elf, beastfolk, dwarf,
dragon, and artificial-being households lived in the same districts,
traded in the same markets, and sent children to the same street schools
and apprenticeships. Mixed families were ordinary. Guilds were mixed by
trade rather than sorted by species — a forge crew, a caravan, or a bridge
gang was judged by its work. Pantheon shrines stood side by side, and
festival days meant shared food in the plazas: every household brought a
dish, which is why communal pots and shared ration gardens still read as
"home" to Center survivors. It was not a utopia: districts argued over
water, tolls, god-favour, and whose dead got the best ground, and
neighbours already disagreed about what the gods owed mortals — but
while Aevon held the divine order together those disagreements had not
hardened into Protector/Purist camps. The labels belong to the
fragmentation after Aevon's sacrifice and death. Artificial beings lived there as people with homes and
families of their own, not as temple property. What people lost in the
exodus was therefore not only a city but an ordinary mixed daily life —
the thing every later capital is, in its own way, trying and failing to
replace.

**The exodus routes.** The flight was not one march on one day. After
Aevon's sacrifice and death and the destruction of Threnos, households
left in waves over seasons — first those nearest the ruin and the rifts,
then whole districts as corruption, hunger, and fear of another divine
battle spread. They followed the four old shared roads out of the Center,
because those were the roads that existed: west across the plains toward
the coast, south along the rivers into warm forest and badlands, east up
the mountain passes, and north through the forest toward the lakes and
inland sea. Waystations, shrine kitchens, and bridge camps along those
roads became villages; some later became sanctuaries. Families split at
crossroads — one sibling west, one north — which is why the same family
names, recipes, and mourning songs turn up in every region, changed a
little each time. Exact routes, distances, and sites remain open (§19).

**Why each people mostly chose its region.** Choice, work, and geography —
not destiny, and never unanimous:

- **Humans, mostly West:** open plains and coastline meant farmland,
  fishing, and room for villages; human farming and trading households
  already knew the western road best. Others went everywhere, which is
  why humans remain widespread.
- **Beastfolk, mostly South:** warm forest, rivers, and hunting grounds
  suited clan life and seasonal movement; clans could spread out instead
  of crowding into one walled city.
- **Dwarves, mostly East:** mountains meant ore, stone, defensible
  terraces, and work their engineers already knew. **Dragons** likewise
  kept to the high Eastern mountains — roosts, thermals, and distance
  from mortal crowds — and negotiated with the dwarves below rather than
  ruling or serving them. This remains the confirmed Eastern
  concentration exception, still not absolute.
- **Elves, mostly North:** forest, lakes, and long winters suited
  archive-keeping, healing, and watching over the dead; distance from
  the ruin also meant distance from the war's worst corruption.
- **Artificial beings, scattered:** they chose as households and
  individuals — some stayed in the Center, some travelled with the
  families and guilds they belonged to, some settled where their skills
  were wanted. No region is theirs, and none is closed to them.
- **Mixed families, everywhere and in the Center:** many refused to
  choose one people's road. Some settled in the new capitals as
  minorities, some founded mixed villages along the roads, and some
  stayed at Threnos's edges — the ancestors of today's mixed Center
  survivors. Their letters, visits, and marriages kept the regions
  connected long after the capitals stopped speaking.

**Founding the post-exodus capitals.** None was founded in a day; each
began as a refuge and hardened into a capital over generations.
**Aldenmere** began as a western camp of Threnos households who rebuilt in
white marble on purpose, copying the lost capital's plazas — grief built
into architecture — before it grew into a majority-human post-exodus kingdom's capital (minorities always present) and,
centuries later, fell to corruption. **Kharum** was never walled: clans
chose a southern gathering ground with water and shade and agreed it would
be a capital only while people met there, so no clan could own it.
**Karadun** grew terrace by terrace around eastern forges and mines, its
guild law written to settle exactly the disputes the exodus had caused,
with dragon terms negotiated at its high gate. **Lirathen** was founded
around the records and dead the elves carried north — an archive first, a
city second — on a frozen lake where preservation felt like duty. Every
capital kept a Threnos custom it claimed was the real one: a shared meal,
a story fire, a guild oath, a kept name. Each is partly right.

**Why the resettlement wars happened.** With no Threnos and no arbiter
everyone accepted, ordinary disputes turned into wars: who owned the
farmland and wells along the roads, who could mine the eastern passes or
fish the western coast, who charged tolls at the old bridges, who kept
the relics and records carried out of the Center, and whose god had
protected or betrayed whom in the Divine War. A toll dispute became a
border war; a stolen relic became a holy cause. The wars were fought by
mixed armies more often than the songs admit — minorities served, traded,
and spied on every side — and they ended in exhausted truces, not
justice, which is why the grievances are still alive.

**Blame myths.** Every region teaches a story in which someone else broke
the world, and the player should hear them contradict each other. In the
West, elves sealed the North and hoarded knowledge that could have saved
Threnos. In the North, humans provoked the gods and then blamed everyone
else. Southern songs say dwarves closed the mountain gates on fleeing
families; eastern guild histories say beastfolk burned the shared stores
and dragons abandoned the passes. Artificial beings were scapegoated in
several regions as things that should not have survived when so many
others did not. Church histories blame the gods' pride in general, which
offends no living neighbour and settles nothing. None of these myths is
the truth, none explains corruption, and none may confirm what Aevon
actually did, what remains in Threnos, or who Elyra is — those stay
finale-gated. The myths matter because ordinary people believe them, and
Elyra is judged through them before she is known as a person.

**The church's role.** The pantheon church's roots in the exodus are
practical: temple and shrine keepers of all the gods carried out the
registers of births, marriages, and deaths, buried the dead along the
roads, ran waystation kitchens where any traveller ate, and mediated the
first truces because a shrine was the one roof every side still entered.
That is why the church worships all gods as a pantheon and why its
villages and waystations sit along the old roads. It also failed in
ordinary ways: registers were lost or censored, some keepers charged for
what should have been given, and later generations turned mediation into
authority. The present three-way split over Elyra (protect / hunt / use,
§14.1) grows out of that history; the church is never monolithic, and its
exodus role does not make it Supreme-God-only or the owner of the truth.

**Old shared roads and bridges.** The ancient roads (§8.1) were built
before the exodus by mixed crews — dwarf engineering, elf surveying,
beastfolk and human labour, dragon-negotiated passes, artificial-being
maintenance — and their bridges still carry mixed stonework, repairs in
four regional styles, and toll marks from wars nobody won. A broken
bridge is therefore never just terrain: it is the shared world, broken,
and who repairs it, taxes it, or guards it is a local political question.
Repaired stretches, shrine kitchens, and market camps along the roads are
where minorities, mixed families, and travellers actually meet.

**The ending return.** After the finale, people do not flood back to
rebuild an empire, and the capitals do not empty. What returns is smaller
and harder: pilgrims and mixed families visit Threnos openly, one old
road and bridge are repaired by a mixed crew for the first time in
generations, gardens spread through the ruins as a memorial (§7.3.1,
§15.5), and the blame myths lose their power slowly, household by
household, rather than by decree. Elyra, powerless and keeping her name,
helps with ordinary work along those roads — carrying, mending, sharing
meals — which is the exodus story answered in kind: not the old capital
restored, but shared life made possible again.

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

### 7.3.1 Region identities

**Delegated small-detail canon (Neonyne, 2026-12-26):** the identities
below fill in look, daily life, corruption expression, gameplay character,
theme, and visible change for each region. They do not change the cast or
settled canon above. Species concentrations are real but **never
exclusive**: every region below names minority presences, populations stay
mixed, and no region is any species' sole territory (dragons' Eastern
mountain concentration remains the confirmed exception, still not a licence
to make other species region-exclusive). Per Neonyne (2026-12-26), these
concentrations resulted from the flight outward from Threnos/Center after
Aevon's sacrifice and death; minorities remain in every region. Regions
visibly change after
corruption cleansing and god deaths; they are not static. A god named
under a region below is present, remembered, or active there after the
gods scattered; that is an association, not ownership of the region or
its peoples, and it does not confine that god (or any species) there.

#### West — grief and ordinary life

- **Capital/hub — Aldenmere (ruined, post-exodus):** the fallen post-exodus majority-human capital, built after the flight west from Threnos/Center — white marble, navy banners and broken plazas; no king rules there now. Scavengers, church villages and relic traders use its safer outer districts, while remnant soldiers and corruption pools hold the inner streets. It is a destination and warning, not a functioning capital hub in Chapter 1.
- **Settlements:** **Briarford** — Sister Alba's village, first meal, bread/herb soup, ordinary kindness; **Millow** — farming village feeding Briarford, Tomas Reed trades relic maps for food here; **Veywatch Post** — small church scout waystation linked to Captain Vey's later hunt, not evil, orders and doubt.

- **Look:** warm cracked stone and white marble ruins, navy banners, and
  green nature reclaiming plains, coastlines, and ancient settlements.
- **People and food:** human villages and scavengers living among the
  ruins; simple bread and herb soup, including Elyra's first meal with
  Sister Alba — ordinary life and being fed/cared for before loss.
- **Corruption:** purple corruption pools (visually distinct from Elyra's
  white crystals, §26) and remnant soldiers endlessly replaying the war.
- **God and cast:** Seraphine's secret protection leaves clues the player
  can notice before Elyra does (form/motive/reveal timing still open);
  Sister Alba is her warm, non-political village priestess.
- **Gameplay:** readable open plains with ruin pockets; Dawnbrand
  resonance points teach exploration and unlock beats.
- **Theme:** grief held alongside ordinary life — meals, villages, and
  small kindnesses continuing among remains.
- **After cleansing:** grass and flowers return through cracked stone and
  around the ruins; reclaim becomes renewal, not just overgrowth.
- **Minorities:** beastfolk traders passing through the villages and
  artificial-being repairers mending tools, carts, and scavenged finds.

#### South — grief is not weakness

- **Capital/hub — Kharum Gathering (post-exodus):** the post-exodus majority-beastfolk gathering capital, founded after the flight south from Threnos/Center; no permanent beastfolk capital city; clans gather seasonally at Kharum around communal pots, story fires and hunt-law. When clans leave, Kharum is tents, bones, banners and memory — a capital only while people choose to meet.
- **Settlements:** **Thornpaw Camp** — Runa's wolf clan hunting camp, tracking/hunts, grief is not weakness; **Slowriver Hollow** — Old Fen's tortoise storyteller hollow by a shrinking river, oral history; **Dustmarket** — caravan market where Pip the fox kid thief steals, trades and hears rumours.

- **Look:** dry badlands and warm forests; amber earth and light with
  muted river-teal accents in water and shade. This is a region palette
  only — no blue/teal is added to Elyra herself.
- **People and food:** beastfolk clans; smoked fish, spiced roots, and
  communal pots shared around clan fires.
- **Corruption:** drought-cracks splitting dry ground and thorn beasts
  grown from corrupted wild life.
- **God and cast:** Sylune is neutral-life — she helps only if Elyra
  protects the living. Runa, the wolf beastfolk huntress, teaches Elyra
  that grief is not weakness.
- **Gameplay:** tracking, hunts, and heat/shade routes — reading trails
  and moving between shade and water rather than crossing open heat
  blindly.
- **Theme:** grief is not weakness; mourning and strength coexist in clan
  life.
- **After cleansing:** springs return to cracked ground and dry channels
  run again.
- **Minorities:** human farmers working river edges and elf herbalists
  travelling with or settled near the clans.

#### East — endurance and pride

- **Capital/hub — Karadun Forge-City (post-exodus):** post-exodus majority-dwarf terraced forge-city, built after the flight east from Threnos/Center — lifts, guild halls and fortress law; dragons are negotiated with at its high gate, never commanded. Branka and Master Odo's rivalry lives here. After Ashkar's death its forges run colder and fear spreads.
- **Settlements:** **Emberstep** — Branka's smithing terrace, forge bread, repairs and crystal work; **Liftgate** — Master Odo's engineer settlement of lifts/bridges, proud and argumentative; **Goldspine Roost** — Kaizhar's dragon roost above Karadun, split allegiance, terms must be kept.

- **Look:** vast mountains, deep valleys, and ancient fortresses; slate
  stone, ember orange, and dragon gold.
- **People and food:** dwarves and dragons (the dragons' hidden Eastern
  mountain concentration is the confirmed exception to the
  never-exclusive rule); forge bread and mushroom stew eaten between
  shifts.
- **Corruption:** crystal veins growing through stone and corrupted
  dragon-like beings in the high places.
- **Gods:** Bramok tests Elyra's worth and respects endurance; Ashkar's
  Ember presence hangs over the region — judgement, purification, and the
  hunt for Elyra as an abomination.
- **Gameplay:** vertical terraces, forge lifts, and dragon terms —
  height, machinery, and negotiated passage rather than open-ground
  roaming.
- **Theme:** endurance and pride — holding, making, and refusing to bend.
- **After Ashkar's death:** this is a god-death change, not a cleansing
  reward: Ember warmth and protection are lost, forges run colder, and
  people fear Elyra for killing a normal god.
- **Minorities:** beastfolk porters on the terrace routes and human smiths
  working alongside dwarf forges.

#### North — memory and letting go

- **Capital/hub — Lirathen Archive-City (post-exodus):** post-exodus majority-elf archive-city, built after the flight north from Threnos/Center, on a frozen lake, memory-keepers and healers of the dead; beautiful, careful and too unwilling to let go. Black ice preserves what should rest.
- **Settlements:** **Palewood** — Letha's scholar/healer village among pine and snow; **Exile's Rest** — Soren's archer exile settlement, distrusted by Lirathen; **Tidewatch Shore** — Mother Yara's human tide-guide shore village, minority presence, inland-sea routes.

- **Look:** dense ancient forest, snow valleys, and frozen lakes; pale
  mint, white, and deep pine.
- **People and food:** elves; preserved berries and fish broth — stored,
  careful food for long winters.
- **Corruption:** frozen black ice and memory echoes — the past preserved
  wrongly, replaying instead of resting.
- **Gods and cast:** Lirien is a sympathetic grief/memory ally; Morvain is
  the seal threat, wanting cold containment — to freeze/seal Elyra.
- **Gameplay:** ice paths and memory fragments — careful footing and
  piecing together what the echoes preserve.
- **Theme:** memory and letting go; preservation is not the same as love.
- **After cleansing:** meltwater runs and blooms open where black ice
  held.
- **Minorities:** Mother Yara, the human tide-guide, and dwarf ice-miners
  working the frozen lakes and valleys.

#### Center — personhood and choice

- **Capital/hub — Threnos, the Ruined Divine Capital (original mixed capital):** the races originally lived together here in the Center before the exodus; destroyed in the Divine War, ash-white marble, craters, dead forest and rifts; Aevon's corpse anchors the entity somewhere in its depths (exact place/reveal finale-gated). Mixed survivors live in its edges; ending makes it a memorial/garden, not a restored empire.
- **Settlements:** **Garden Rows** — Jun and Sol's artificial-being family farming rows, ordinary life proof; **Asha's Sanctuary** — Warden Asha's sanctuary-keeper refuge, defence and shared meals; **Crater Market** — mixed scavenger/pilgrim market in a crater, dangerous pockets nearby.

- **Look:** the ruined divine capital, dead forest, enormous craters, and
  dimensional rifts; ash white, gold, and purple.
- **People and food:** mixed survivors, including artificial beings Jun,
  Sol, and Warden Asha as free people with families and a sanctuary to
  keep; shared ration gardens where everyone eats from what all tend.
- **Corruption:** reality distortion at its worst, including the entity
  mimicking Nia's voice/shape **wrongly** — a predator mimicking prey,
  never a true resurrection or return.
- **Gods:** Aevon's corpse is the entity's anchor (Aevon dead,
  consciousness trapped inside); Vexara wants to use Elyra against the
  entity, then discard her.
- **Gameplay:** rift routes and sanctuary defence — unstable paths
  through distortion and holding the one safe place.
- **Theme:** personhood and choice — who counts as a person, and what
  Elyra chooses to be rather than what she was made for.
- **After the ending:** gardens spread through the ruins and quiet help
  replaces war — survivors rebuilding ordinary life.
- **Minorities:** all species are present here; the Center is mixed by
  definition — it was the original shared home before the exodus and mixed
  survivors remain — the clearest proof concentrations are never exclusive.

## 7.4 Human survival

**World Q7 — Confirmed:** Humanity survives in scattered kingdoms and villages, with fortified regions separated by dangerous corrupted territories. Those kingdoms and villages are post-exodus foundations (or later refoundings), not humanity's original separate homeland: humans originally lived with the other races in Threnos/Center.

## 7.5 Protagonist's awakening location — Western Awakening Battlefield (first area)

**World Q15 — Confirmed:** The protagonist awakens in the Western Region, on an ancient battlefield near an abandoned kingdom, surrounded by the remains of thousands of soldiers.

**World Q16 — Confirmed:** The battlefield's true history is unknown at first and revealed gradually through exploration, memories, and discoveries.

**First playable area (Chapter 1, Ashes of the West; Phase 1A current
gate):** a small, reusable slice of this battlefield — Elyra's awakening
spot, the first sanctuary, a route marker toward the ruined kingdom, the
Dawnbrand Arc unlock beat (sanctuary/relic/remnant resonance; Neonyne,
2026-12-26 — Cinder Halo Ch.2 is the first protection choice for Nia),
Nia and Maren's introduction, and the corrupted
battlefield remnant boss arena. War remains, soldier-remain clusters
(reusable set, non-graphic), nature reclaiming the field, and distant ruined
kingdom silhouettes (background layers; do not build the whole capital yet)
carry the environmental storytelling; keep readable paths and combat space.
Exact map layout/dimensions, sanctuary appearance, boss design, and unlock
presentation remain open (§19). Presentation for now is isometric
dimetric only (header note), including demo/first-area story moments;
side camera is parked as a later authored option outside current scope.
Use the decided pixel scale and 120 FPS render + 60 Hz combat simulation.

## 7.6 The abandoned Western kingdom

This is the post-exodus western kingdom centred on **Aldenmere** (§7.3.1):
founded by people who fled west from Threnos/Center after Aevon's
sacrifice and death, it rose and fell long after the exodus. It is not a
pre-Divine-War human homeland or a capital that predates Threnos.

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

The ancient roads and bridges are old shared works from before the exodus,
built and repaired by mixed crews; their broken, tolled, or contested
stretches carry the exodus's political history (§7.2.1).

## 8.2 World map presentation

**World Q27 — Confirmed:** The map is an illustrated fantasy map that gradually reveals areas as the player explores.

**World Q28 — Confirmed:** The protagonist reconstructs the world map from discovered fragments.

**World Q29 — Confirmed:**

- NPCs and explorers provide map fragments.
- Exploration and discovering landmarks reveal additional areas.

**World Q30 — Confirmed:** Unexplored territory shows rough geographical outlines, but landmarks and details require exploration.

## 8.3 Map design rules

- The world map is an illustrated medieval fantasy map with a **ring-map**
  macro layout (Neonyne, 2026-12-26): Threnos/Center in the middle and the
  West, South, East, and North — with post-exodus capitals Aldenmere, Kharum,
  Karadun, and Lirathen respectively — around it. Exact positions, borders,
  routes, and distances remain open.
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

**World Q31 — Confirmed:** The world has humans and several distinct fantasy species. Nonhuman civilizations have their own cultures, histories, territories, and kingdoms. Read territories/kingdoms as post-exodus and later history: the races originally lived together in Threnos/Center, so no present territory is a species' primordial, exclusive homeland.

**World Q32 — Confirmed:** There are 5–6 major intelligent species, alongside smaller groups.

**World Q33 — Confirmed:**

- Some species cooperate.
- Others have deep historical conflicts.
- Relationships vary by region, culture, and history.

**World Q34 — Confirmed, reconciled with the scattered-gods rework (2026-12-26):** the major intelligent species were created/shaped by different gods, each associated with a particular domain, **while those gods worked under Aevon in one divine order**. Creation under Aevon did not make a species that god's property, subjects-for-life, or regional population: the races then lived together in Threnos/Center. (Artificial beings remain the exception — built later by ancient humans with divine technology, Story Q27.)

**World Q35 — Confirmed:** Gods intended specific purposes for their creations, but those species developed beyond their creators' expectations — one reason no creator god owns a species now.

**World Q36 — Confirmed, reconciled:** During the Divine War, some people and communities fought alongside individual gods, while others rebelled against divine control. Species did not march as single blocs for a Protector or Purist faction; choices split by household, guild, district, and conscience, which is why blame myths (§7.2.1) contradict each other.

**World Q37 — Confirmed:** After the Divine War and Aevon's sacrifice/death — the exodus from Threnos/Center, the founding of Aldenmere/Kharum/Karadun/Lirathen, and the resettlement wars — different communities experienced different fates:

- Some civilizations collapsed.
- Some became scattered.
- Some rebuilt.
- Some nearly went extinct.

**World Q38 — Confirmed:** Some species retain ancestral homelands, while others are spread across multiple regions.

**Reconciled (Neonyne, 2026-12-26):** "ancestral homelands" here means the
post-exodus regional homelands formed after the races fled outward from
their original shared home in Threnos/Center following Aevon's sacrifice
and death — not separate primordial homelands. Minorities remain spread
across regions.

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

**World Q44 — Confirmed:** The species have divine origins in the broader history, but which god shaped them under Aevon, their post-exodus regional homelands, and their survival histories differ. Read "ancestral homelands" as post-exodus regional homelands (Neonyne, 2026-12-26); the races originally lived together in Threnos/Center, and no shaping god owns a species or its later region.

Important distinction: Artificial beings were later built by ancient humans using divine technology (Neonyne Story Q27, 2026-12-26). They were not directly created by gods.

## 9.4 Artificial beings

**World Q45 — Confirmed; Story Q27 (Neonyne, 2026-12-26):** Artificial beings were built by ancient humans using divine technology.

**Decision (Neonyne, 2026-12-26): artificial beings are free people Elyra meets during her journey.** They show her that androids/artificial people can live ordinary lives — work, homes, friendships, families/communities, choices of their own. They are **not** her siblings, predecessors, prototypes, or earlier attempts, and they are distinct from Elyra's own creation by the Supreme God. They are now free people with families/communities of their own. Their culture and whether they have their own civilization remain to be developed.

## 9.5 Dragons

**World Q46 — Confirmed, reconciled:** Dragons were ancient intelligent beings who formed alliances with different individual gods — first within Aevon's order, then, after the scattering, on separately negotiated terms. They were never a faction's owned species or army; Kaizhar's split allegiance is the present-day form of that independence.

**World Q50 — Confirmed:** Dragons primarily inhabit hidden mountain territories in the East.

Their exact government, houses, leaders, and political structure are not yet user-confirmed.

## 9.6 Elves, dwarves, and beastfolk

**World Q47 — Confirmed:**

- Elves: magical scholars.
- Dwarves: master engineers.
- Beastfolk: tribal warriors.

These are broad cultural identities, strengthened in the post-exodus capitals and concentrations, not a requirement that every individual or community behaves identically and not evidence of separate primordial homelands: elf, dwarf, and beastfolk minorities live and work in every region, as do humans and artificial beings.

## 9.7 Current population distribution

**World Q48 — Confirmed:**

- Humans and beastfolk are widespread.
- Elves and dwarves are comparatively concentrated and guarded (North and East respectively after the exodus), not sealed off: minorities, travellers, exiles, and mixed families of both live elsewhere, and other peoples live among them.
- Dragons are rare.
- Artificial beings are scattered across the continent.

**World Q49 — Settled by delegated decision (2026-12-26; Neonyne: “You decide for me”): species concentrations are real, but never exclusive.**

|Region|Population concentration|
|---|---|
|North|Elves|
|South|Beastfolk|
|East|Dwarves|
|West|Humans|
|Center|Mixed survivors and ruins|

These concentrations are the result of the exodus from Threnos/Center after Aevon's sacrifice and death and of the post-exodus capitals and wars over land, resources, blame, and the gods that followed (Neonyne, 2026-12-26). They are not exclusive territories: minorities remain, and dissenting communities exist in every region, populations remain mixed, and a species' first encounter does not imply its homeland. Dragons are the confirmed Eastern-mountain concentration exception (World Q50; primarily there, not a licence to make other species region-exclusive), and artificial beings are scattered.

---

# 10. DIVINE CIVILIZATION

## 10.1 Structure

The divine civilization was originally **one order centred on
Threnos/Center**:

- **Aevon, the Supreme God, at its head.**
- **Eight lesser gods working under Aevon**, each with a domain and
  responsibilities (Radiance, Verdance, Tide, Stone, Ember, Storm,
  Frost, Void — §22.3).
- Real disagreements about mortal life, but no rival Protector/Purist
  blocs or chains of command while Aevon held the order together.

After Aevon's sacrifice and death there was no successor. The eight gods
**went their separate ways as individuals** — into different regions,
peoples, duties, and philosophies — in parallel with the mortal exodus.
Only then do **Protector** and **Purist** become useful labels, and even
then they name philosophies and tendencies, not unified factions: each
god's stance toward Elyra, mortals, and each other is individual
(Story Q29/Q31/Q32). Exact duties under Aevon, the order/timing of each
god's departure, and whether any tried to succeed Aevon remain open.

## 10.2 Divine War

The Divine War was not a tidy civil war between two unified divine
factions, and it must not be written that way. Corruption already
existed and the gods unknowingly awakened the outside entity (§11.1);
as the crisis deepened, gods who had worked under Aevon disagreed —
individually, and shiftingly — over humanity and mortal civilization,
while mortal communities likewise split household by household. Threnos
was destroyed, and Aevon ended the crisis the only way left: offering
their body as a trap/anchor, which the entity killed, leaving Aevon's
consciousness trapped in the corpse (Q28). Aevon's sacrifice/death
broke the one divine order and triggered both scatterings: mortals fled
Threnos/Center outward to build Aldenmere, Kharum, Karadun, and
Lirathen and then fought resettlement wars over land, resources, blame,
and the gods; the eight gods, with no successor over them, went their
separate ways.

Later history sorts the gods' philosophies into two loose labels:

**Protector-leaning** — mortals deserve survival, should develop
independently, and should have self-determination.

**Purist-leaning** — humanity is flawed and dangerous, mortal
civilization may be unworthy of continuation, and harsh purification
can be justified.

Neither philosophy is purely good or evil, neither was ever a bloc with
a chain of command, and neither predicts an individual god's stance
toward Elyra. Church and regional histories that describe two neat
armies are blame-myth simplifications, not the truth Elyra uncovers.

**Confirmed Story Q29 (Neonyne, 2026-12-26):** gods split individually regarding Elyra, not as Protector/Purist blocs; Protector/Purist labels may remain as post-Aevon philosophies, but each god has their own stance toward her. Do not write Protector-leaning gods as uniformly helping Elyra or Purist-leaning gods as uniformly hunting her. **Confirmed Story Q31 (Neonyne, 2026-12-26): Seraphine protects Elyra secretly — not openly.** Exact form, motive, and reveal timing remain open.

## 10.3 Supreme God

- **Dead, with consciousness trapped in their corpse (Neonyne, 2026-12-26).** The outside entity controls the corpse; the trapped consciousness is its anchor there. Elyra's final kill therefore frees the Supreme God and removes the entity's anchor — it is not killing a living, repentant god.
- Cannot normally intervene (dead/trapped; brief consciousness only near the end).
- Sacrificed power to preserve the world from collapse.
- Regrets the destruction caused by the gods.
- Believes humanity should eventually surpass the gods.

Do not claim the Supreme God's sacrifice caused the original corruption. Corruption existed before the Divine War. **Confirmed Q28 (Neonyne A+B, 2026-12-26):** Aevon offered/sacrificed their body as a trap/anchor; the entity killed the body taking the bait, and Aevon's consciousness remained trapped in the corpse anchoring it. **Unresolved:** timing of Elyra's creation/concealment relative to their death. **After Aevon's sacrifice and death (Neonyne, 2026-12-26), the races who had originally lived together in Threnos/Center fled outward, built the post-exodus regional capitals Aldenmere, Kharum, Karadun, and Lirathen, and fought wars over land, resources, blame, and the gods; minorities remained in every region, including mixed survivors in the Center.**

## 10.4 Species and the gods

The major intelligent species have divine origins, shaped by different
gods **under Aevon's one order** and then living together in
Threnos/Center; shaping is not ownership, and later association is not
confinement.

**Working-canon proposal (user-authorised 2026-12-25, §22.3), reconciled
2026-12-26:** Supreme God **Aevon** headed eight lesser gods, each bound
to one element/domain, who scattered as individuals after Aevon's
sacrifice/death. Later labelled Protector-leaning: **Seraphine**
(Radiance/dawn/mercy; historically associated with humans, secretly
protects Elyra), **Sylune** (Verdance/growth/wild life; associated with
beastfolk), **Lirien** (Tide/memory/passage; no single species, guide of
the dead and healers), **Bramok** (Stone/craft/endurance; associated
with dwarves, reluctant and testing). Later labelled Purist-leaning:
**Ashkar** (Ember/judgement/purification; associated with dragons,
whose allegiance split, and the one normal god Elyra kills, Q33/Q34),
**Thalor** (Storm/freedom/wrath; no single species, values freedom from
mortal claims, not cruelty), **Morvain** (Frost/stasis/preservation;
associated with elves), **Vexara** (Void/absence/endings; no species —
artificial beings were **not** created by Vexara or any god). Neither
philosophy is purely good or evil; every god believed their course was
justified. Full table in §22.3. These names/domains are proposals, not
original Q answers; the under-Aevon-then-scattered structure and
individual stances are the 2026-12-26 rework.

---

# 11. THE OUTSIDE ENTITY AND CORRUPTION

## 11.1 Origin

- Corruption existed before the Divine War.
- It originated outside the world.
- The gods unknowingly awakened it.
- **Goal (Neonyne, 2026-12-26): it wants to consume/overwrite the world and make it part of itself** — transforming it into something resembling its own dimension.
- **Nature (Neonyne, 2026-12-26): the outside entity is an intelligent
  predator, not a mindless force.** It hunts, learns, and can notice Elyra.
  **First notice (Neonyne Q24, 2026-12-26): it first notices Elyra when
  Nia dies at the end of Chapter 3 and Elyra's crystals destabilise.**
  **Why it hunts Elyra (Neonyne Q25 A+C, 2026-12-26): she can kill gods and free Aevon, AND she is a person, not prey — her personhood offends the predator. Absorbing corruption was not chosen as the primary offence.**

## 11.2 Manifestation

Corruption manifests through:

- Invisible corruption gradually changing beings and landscapes.
- Dimensional rifts.
- Distorted geography.

Corruption is not an element and must not look like a normal elemental
effect. Its visual language (darkened/distorted ground, unnatural growth,
environmental distortion, stronger effect reserved for boss encounters) must
stay distinct from Elyra's white crystal core/shards and crystal effects (§26).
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

- An individual god might try to control or weaponize her (the gods were never a single bloc that could be trusted or blamed together).
- The outside entity might discover her existence.

That concealment breaks at the end of Chapter 3: when Nia dies and Elyra's crystals destabilise, the entity first notices her (Neonyne Q24, 2026-12-26).

## 11.5 Final manifestation

The entity merges with the Supreme God's corpse, consumes and transforms it, and takes control.

The Supreme God's consciousness remains trapped in the corpse and anchors the entity there (decided 2026-12-26).

The entity briefly manifests near the end before the final confrontation.

Its appearance is constantly changing:

- Masses of eyes.
- Limbs.
- Unnatural shapes.
- Constantly transforming anatomy.

---

# 12. STORY STRUCTURE

## Arc 1 — Awakening (Chapters 1–4)

Main subjects:

- Chapter 1, **Ashes of the West**: Elyra awakens on the Western Awakening
  Battlefield; first sanctuary; crystal system damaged/partly locked;
  **Dawnbrand Arc** unlocks via sanctuary/relic/remnant resonance
  (Neonyne, 2026-12-26; not protecting Nia — that is Cinder Halo, Ch.2);
  boss is a corrupted battlefield remnant.
- Meets the young girl **Nia** and travelling healer **Maren Holt**.
- Discovers the world and its dangers.
- Begins restoring locked abilities.
- Learns basic survival and combat.
- Starts investigating her identity.

## Arc 2 — Revelation (Chapters 5–8)

Main subjects:

- Divine War history: one order under Aevon, its breaking, and the gods scattering as individuals.
- The religious organization.
- The protagonist's connection to divine civilization.
- The previous religious leader.
- Recovery of major memories.
- Discovery of her original purpose.

## Arc 3 — Truth (Chapters 9–12)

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
chapter-by-chapter beat outline for the current working 12 chapters / 3 arcs (not a hard limit — Neonyne, 2026-12-26; Muse may change count/structure as the story needs), including
region-unlock order (West → South → East → North → Center) and where skills,
major abilities, and the ultimate unlock. It is a proposal to author from,
not original Q answers, and it preserves every confirmed beat above.

---

# 13. THE YOUNG GIRL AND HEALER

## 13.1 The girl

**Working-canon proposal (user-authorised 2026-12-25, §22.2):** the girl is
**Nia**; the travelling healer is **Maren Holt**.

A brave, stubborn young girl finds the protagonist alongside a travelling healer.

She gives the protagonist the name **Elyra** (replacing the earlier working
name Mira) and travels with her early in the story.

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

**Maren is a man (he/him) (Neonyne correction, 2026-12-26).** Existing Maren sprite/portrait assets may need a visual redo to read male — flagged, not regenerated (building stopped).

The healer recognizes the crystal system's divine connection.

**Maren only suspects Elyra's identity (Neonyne, 2026-12-26):** forbidden religious texts describing an ultimate divine weapon make him suspect she is that weapon, but he is not certain and does not lie about knowing. In Ch.3 Captain Vey's scouts *accuse* her as a divine weapon/abomination under orders — a claim Elyra can doubt, never confirmation to her; Maren privately confirms only his own suspicion and says nothing (§23.1).

These texts are preserved:

- Under ancient temples.
- By secret religious orders.
- In scattered forbidden libraries.
- Through the healer's family for generations.

The healer has a mission connected to divine ruins and studies ancient texts to restore the world.

He discovers that corruption is worse than expected.

Maren leaves in Ch.4 to chase the records, hoping for proof that could
protect Elyra from the hunt (or a way to heal corruption); the trail runs
Ch.6 unsent letter → Ch.7 missing archive page → a sealed Corvin reliquary
he opens with his healing hand. He returns in Ch.9 partially corrupted,
with the permanent cost below — never physically healthy, never cured.

**Maren lives (Neonyne, 2026-12-26):** his partial corruption leaves a permanent visible cost — **a corrupted arm/hand and the loss of his healing magic; he starts learning healing via plants/herbal medicine** — and he is present in the epilogue. The cost stays visible/permanent so partial corruption never reads as a cure or loophole in full-corruption irreversibility. A future post-corruption Maren sprite/portrait variant (corrupted arm/hand) will be needed; flagged only, no art/build now (building stopped).

Initially, the healer lies about what happened, then confesses.

He discovered no true cause: the records trace only the reliquary trap. His confession (Ch.9) owns his Ch.3 silence, his choice, and his guilt — Corvin owns the trap. Bounded knowledge holds (§23.2).

**Cast expansion (delegated decision, 2026-12-26; scope superseded by §24.10):** named cast ≈30 (29 named incl. Aevon + the unnamed entity); speaking production cast is core five + Alba, Vey, Runa, Pip, Branka, Kaizhar, Letha, Jun/Sol (+ gods as shrine/voice beats, Aevon finale). Tomas Reed, Old Fen, Master Odo, Soren, Mother Yara and Warden Asha are one-scene local figures — no recurring arc, no separate art batch; a demoted figure may give their single side quest in that one scene, with no repeat-bark arc. **West cast added:** **Tomas Reed**, a funny cowardly scavenger and one-scene Millow trader who sells relic maps (no battlefield-secrets role); **Sister Alba**, a warm village priestess of Seraphine (not church-political) who gives Elyra her first meal; and **Captain Vey**, a church scout hunting Elyra in Chapter 3 who is not evil, follows orders, and later doubts. No art/build for these characters yet (building stopped).

**Remaining cast (delegated surprise, Neonyne 2026-12-26: "You make all the character spice me"):** Muse creates the rest. **South:** **Runa**, wolf beastfolk huntress, blunt, teaches Elyra grief is not weakness; **Old Fen**, tortoise beastfolk storyteller who remembers Divine War songs; **Pip**, fox beastfolk kid thief who steals Elyra's food, stays South, and refuses to be kept as Nia-debt (no naming/shield/death parallel, §23.8). **East:** **Branka**, dwarf smith who repairs Elyra's crystals/tools (craft care, not gear); **Kaizhar**, young dragon of split allegiance; **Master Odo**, dwarf engineer and Branka's rival. **North:** **Letha**, elf scholar and healer/guide of the dead; **Soren**, elf exile archer; **Mother Yara**, human tide-guide — a minority presence proving North is not elves-only. **Center:** **Jun**, artificial-being farmer and family head; **Sol**, artificial child (free people, not Elyra's siblings); **Warden Asha**, mixed survivor and sanctuary keeper. **Church names settled by delegation:** successor **Selene**, previous leader **Father Corvin**. The outside entity has **no name**. Species concentrations remain real but never exclusive. Total named cast ≈30 (core + 8 gods + 15 regional + church pair). No art/build yet (building stopped).


---

# 14. THE RELIGIOUS ORGANIZATION

## 14.1 Structure and beliefs

A centralized church led by a supreme religious leader — **now**. Its
origin is older and shared: pantheon shrine- and temple-keepers of all
eight gods in Threnos/Center, who during the exodus carried the
registers, buried the dead along the old roads, ran waystation kitchens,
and mediated truces (§7.2.1). Centralisation came later, as that exodus
sanctuary network hardened into an institution; the church was not
founded by one god, one species, or one region, and it does not own the
gods it worships. It preserves the memory of the old shared order
precisely because the gods themselves no longer act as one.

**Doctrine (Neonyne, 2026-12-26): the church worships all gods as a
pantheon.** It is not a Supreme-God-only church, and humanity replacing
the gods is not its official doctrine. The previous leader's desire to
harness divine power under human control is a secret personal agenda, not
church doctrine. Its exodus roots are practical pantheon work — registers,
burials, waystation kitchens, and truce mediation along the old roads —
with ordinary failures and later censorship (§7.2.1). **Story Q30 (delegated, Muse decision, 2026-12-26): the church is split three ways over Elyra — **protect** her (Selene's circle), **hunt** her (the scouts, including Captain Vey, following orders), and **use** her (Father Corvin's loyalists, pursuing his secret divine-power/human-control agenda). Official doctrine remains pantheon worship of all eight gods as individuals — Protector-leaning and Purist-leaning alike are within the pantheon; the split is over Elyra, and Corvin's agenda is secret/personal, not doctrine. The church is never monolithic.**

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

They are killed in a major multi-phase mid-game boss fight during Chapters 5–8.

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
- Warm older-sister ally (Neonyne, 2026-12-26): genuinely protective
  of Elyra as a person, not merely political or because Elyra is useful
  to the church/world. Differentiate from Maren: Maren is intimate,
  fallible, and guilty; the successor is warm, steady, and protective
  without using her.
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

The Supreme God's consciousness remains trapped inside the corpse, anchoring the entity there (Neonyne, 2026-12-26).

## 15.2 Defeat

Defeating the entity's control removes corruption from the body.

The Supreme God briefly regains consciousness and speaks to the protagonist.

The Supreme God reveals — here, in the finale, and not confirmed
anywhere earlier:

- The protagonist was created by Aevon to protect the world from the
  outside entity: able to kill gods, free the trapped Aevon, and absorb
  corruption. Killing Aevon's corpse is the freeing of a dead, trapped
  god, not the whole of her purpose.
- Aevon's consciousness has been trapped in the corpse since the
  sacrifice, anchoring the entity; brief speech now is the exception,
  not a living god who simply waited.
- They wanted her to reach the truth as a person who could choose, not
  as an obedient weapon.

(Creator/motive/reveal decided 2026-12-26: the Supreme God created Elyra to protect the world from the outside entity; Elyra learns the Supreme God created her only in the finale (Ch.12), told by the Supreme God themselves; earlier hints are allowed, but no confirmation before then (Neonyne, 2026-12-26).)

The Supreme God:

- Feels guilt and regret.
- Regrets humanity inheriting the gods' mistakes.
- Believes humanity should surpass the gods.
- Is sorrowful that the protagonist must kill them.

## 15.3 Final decision

The Supreme God apologizes for the protagonist's suffering, reassures her that she is free to choose her purpose, warns that the entity may return, and thanks her for saving the world.

The protagonist hesitates but ultimately kills the Supreme God to protect the world, not out of obedience. Because the Supreme God is already dead with consciousness trapped in the entity-controlled corpse (Neonyne, 2026-12-26), this kill frees their consciousness and removes the entity's anchor.

## 15.4 Corruption resolution, then loss of powers

Ending order (fixed 2026-12-26; earlier §15.4/§15.5 order contradicted itself):

1. Elyra kills/frees the Supreme God, removing the entity's anchor.
2. She then uses her **remaining** crystal power to absorb and destroy the world's corruption. This consumes the divine energy sustaining her abilities, and the entity is pushed back beyond reality, not necessarily destroyed.
3. Only after that absorption does she lose all powers: crystal abilities disappear completely, the crystals disappear, and she becomes an ordinary android.

She instinctively tries to summon the crystals, but nothing happens.

She feels relief at being free from weaponhood.

## 15.5 Epilogue

**After the ending (Neonyne, 2026-12-26): Elyra lives a quiet life
helping people.** Her powers/crystals are gone, and she keeps the name
**Elyra**.

The protagonist travels beyond the post-exodus kingdoms and capitals,
helping ordinary people; she does not refound Threnos, reunite the gods
into a bloc, or restore an empire. The gods who remain remain
individuals, the capitals remain, and what heals is shared life —
pilgrims, mixed families, a repaired road and bridge, and gardens in
the ruins (§7.2.1).

She:

- Keeps the girl's name, **Elyra**.
- Lives a quiet life.
- Helps ordinary people.
- Forms friendships.
- Begins a new journey with her own purpose.

Maren is present in the epilogue, living with the permanent visible cost of his partial corruption (Neonyne, 2026-12-26: a corrupted arm/hand and the loss of his healing magic; he starts learning healing via plants/herbal medicine).

The return to Threnos is a memorial/garden and a repaired shared road and
bridge, visited by pilgrims and mixed families — not a restored empire or
a mass resettlement (§7.2.1).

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

**Presentation (Neonyne, 2026-12-26): death→sanctuary respawn is
gameplay only, with no in-story explanation.** Story, dialogue, cutscenes,
and character knowledge must not reference respawning or death-return;
characters do not know Elyra returns from death. Sanctuary story functions
(healing, repair, saving, rest, skill management/resets, fast travel,
cleansing) remain in-world. Draft lines implying death-return (e.g. Nia's
"You always come back") are non-canon and must be cut/rewritten before use.

---

# 17. BOSSES

## 17.1 Main bosses

- Chapter 1 boss: a **corrupted battlefield remnant** on the Western
  Awakening Battlefield. Its exact appearance, mechanics, and attack set are
  not locked (§19); corruption effects belong to the Outside, not an element,
  and must not read as Elyra's white crystals (§26).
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
**Closed by the 2026-12-26 first-area integration (not open):** protagonist
kept name (Elyra, original Aurelith), camera for now (isometric only;
side parked as a later authored option), and pixel
scale (hero 48×72 px in 96×128 px cell, one PPU = 48, foot-centre pivot).
Everything below — and the first-area items at the end of this section —
remains open.

## Geography

- Continent name.
- Exact continent shape and scale (ring-map macro layout settled 2026-12-26: Threnos/Center in the middle, four regions/post-exodus capitals around it).
- Exact coastline.
- Names of the five regions.
- Names and positions of inland seas and lakes.
- Mountain range positions.
- River systems.
- Roads, bridges, and natural passages.
- Exact site of the divine capital within the Center (Threnos as the original mixed capital at the center of the ring map is settled 2026-12-26).
- Exact location and boundaries of the corrupted zone.

## Kingdoms and cities

- Names of further human kingdoms and settlements beyond the settled
  post-exodus capitals/settlements in §7.3.1 (Aldenmere, Kharum,
  Karadun, Lirathen, Threnos, and their named settlements are settled;
  none of the regional capitals predates the exodus).
- Names of further elven, dwarven, beastfolk, and dragon settlements
  beyond §7.3.1 — concentrations and minorities, never exclusive
  species territories.
- Political relationships and conflicts in detail (settled 2026-12-26: after Aevon's sacrifice/death the races fled Threnos/Center outward, built post-exodus regional capitals, and fought wars over land, resources, blame, and the gods; exact wars, dates, and outcomes remain open).
- Exact number of kingdoms.

## Species

- Physical appearance of each species.
- Lifespans.
- Languages.
- Religion and cultural practices.
- Internal political divisions.
- Which god shaped which species under Aevon, in detail (shaping is not ownership; artificial beings were built by ancient humans, Story Q27).
- Current population sizes.
- Smaller intelligent species.
- Whether artificial beings have their own civilization.

## Divine civilization

- The eight gods' exact duties under Aevon, the order/timing of each
  god's departure after Aevon's sacrifice/death, and whether any tried
  to succeed Aevon (settled: one order under Aevon, then separate ways
  as individuals; Protector/Purist are post-Aevon philosophies, not
  blocs).
- Relationships between individual gods beyond §22.3.
- Exact chronology of the Divine War, Aevon's sacrifice, the exodus,
  and the resettlement wars.
- Specific battles and locations.
- Exact roles of species during the war.
( God names/domains are a working-canon proposal, §22.3; under-Aevon-then-scattered structure is settled 2026-12-26. )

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
- Creator reveal settled 2026-12-26: Elyra learns the Supreme God created her only in the finale (Ch.12), told by the Supreme God themselves; earlier hints are allowed, but no confirmation before then (Neonyne, 2026-12-26). Motive settled: protect the world from the outside entity — a contingency weapon able to kill gods, free the trapped Supreme God, and absorb corruption.
- Timing of Elyra's creation/concealment relative to Aevon's death. (Story Q28 (Neonyne A+B, 2026-12-26): Aevon offered/sacrificed their body as a trap/anchor for the outside entity; the entity killed Aevon's body taking the bait, and Aevon's consciousness remained trapped in the corpse, anchoring the entity there.) (State decided 2026-12-26: dead, consciousness trapped in the entity-controlled corpse; Elyra's kill frees them/removes the entity's anchor.)
( Title, other names, gods/domains, elemental roster, exact skills/ultimate,
major abilities, and chapter beats are working-canon proposals in §22;
Elyra/Aurelith, isometric camera for now (side parked for later), and pixel scale are decided
2026-12-26, header note,
user-authorised 2026-12-25 — revisable by Neonyne, not original Q answers.
Dungeon room/depth/reward rules are data-driven profiles, §18.2. )
- Exact origin/identity of outside entity. (Nature settled 2026-12-26:
  intelligent predator that hunts/learns/notices Elyra, not mindless,
  wanting to consume/overwrite the world and make it part of itself
  (Neonyne, 2026-12-26); **Why it hunts Elyra (Neonyne Q25 A+C, 2026-12-26): she can kill gods and free Aevon, AND she is a person, not prey — her personhood offends the predator. Absorbing corruption was not chosen as the primary offence.**
  Notice timing settled Q24: it first notices Elyra when Nia dies at the
  end of Ch.3 and her crystals destabilise.)
- Whether outside entity can return after ending.

## First area (Western Awakening Battlefield) — still open

- Exact battlefield map layout and dimensions.
- Exact first-sanctuary appearance and placement.
- Exact corrupted battlefield remnant boss design and attack set.
- Exact Dawnbrand Arc unlock presentation/staging/tutorial (trigger
  settled 2026-12-26: sanctuary/relic/remnant resonance, not protecting
  Nia; exact resonance source still open).
- Weather, time of day, and final colour palette.
- Exact landmark placement (awakening spot, route marker, boss arena).

---

# 20. ASSISTANT-PROPOSED IDEAS — NOT CONFIRMED CANON

The following were proposed as reasonable extensions during world-building. They must not be treated as user-approved facts without confirmation.
Items 9–12 (species creator-god domains) and 14 (chapter route) have since
been **superseded by the user-authorised working-canon proposals in §22**
(2026-12-25) and are kept here only as history. Items 1–5 were **settled
2026-12-26 by delegated decision** (Neonyne: “You decide for me”):
concentrations are real but never exclusive, with minorities/dissenting
communities everywhere and first encounter ≠ homeland; dragons' Eastern
mountain concentration is the confirmed exception. **All other items remain
non-canon** — the 2026-12-25 authorisation did not cover them.

1. ~~Elves are concentrated in the North.~~ **Settled 2026-12-26 (delegated): real concentration, never exclusive.**
2. ~~Beastfolk are concentrated in the South.~~ **Settled 2026-12-26 (delegated): real concentration, never exclusive.**
3. ~~Dwarves are concentrated in the East.~~ **Settled 2026-12-26 (delegated): real concentration, never exclusive.**
4. ~~Humans are concentrated in the West.~~ **Settled 2026-12-26 (delegated): real concentration, never exclusive.**
5. ~~The Central Region has mixed survivors and ruins.~~ **Settled 2026-12-26 (delegated): Center is mixed, as are all regions to a lesser degree. Origin settled by Neonyne 2026-12-26: the races originally lived together in Threnos/Center; after Aevon's sacrifice/death they fled outward and built post-exodus capitals Aldenmere/Kharum/Karadun/Lirathen, then fought wars over land/resources/blame/gods; concentrations are the exodus's result and minorities remain; ring map with Threnos/Center in the middle.**
6. Dragons are organized into several independent houses, each led by an elder.
7. There is no single dragon king.
8. ~~The proposed dragon houses have different historical relationships with the Protectors and Purists.~~ **Superseded 2026-12-26:** dragons dealt with individual gods, first under Aevon and then on separately negotiated terms; there were no Protector/Purist blocs to have a relationship with.
9. ~~Elves originated from a god associated with knowledge and nature.~~ **Superseded as written 2026-12-26:** any shaping god acted under Aevon's one order, the races then lived together in Threnos/Center, and no god owns a species or a region (see §9.1/§10.4/§22.3).
10. ~~Dwarves originated from a god associated with craftsmanship.~~ **Superseded as written 2026-12-26:** any shaping god acted under Aevon's one order, the races then lived together in Threnos/Center, and no god owns a species or a region (see §9.1/§10.4/§22.3).
11. ~~Beastfolk originated from a god associated with life and instinct.~~ **Superseded as written 2026-12-26:** any shaping god acted under Aevon's one order, the races then lived together in Threnos/Center, and no god owns a species or a region (see §9.1/§10.4/§22.3).
12. ~~Humans originated from a god associated with creation and civilization.~~ **Superseded as written 2026-12-26:** any shaping god acted under Aevon's one order, the races then lived together in Threnos/Center, and no god owns a species or a region (see §9.1/§10.4/§22.3).
13. The Church is the most influential organized religious institution, but does not control every kingdom. (Origin reconciled 2026-12-26: pantheon keepers of Threnos/Center whose exodus sanctuary network later centralised — §14.1; it owns neither gods nor regions.)
14. The proposed chapter-by-chapter regional route in Section 9 of the previous planning proposal is only a suggested route.
15. Proposed political arrangements for each region are not final.
16. ~~The exact relationship between artificial beings and the protagonist remains open.~~ **Settled 2026-12-26 (Neonyne): artificial beings are free people Elyra meets, living ordinary lives; not her siblings/predecessors, and distinct from her Supreme-God creation.** (Kept as history; §20 remains non-canon otherwise.)

World Q49 population distribution was assistant-proposed originally and is now settled by the 2026-12-26 delegated decision above.

---

# 21. DEVELOPMENT AGENT INSTRUCTIONS

## Canon preservation

Treat every item explicitly marked confirmed in this document as established design.

Do not:

- Contradict the 2026-12-26 decision that the Supreme God created Elyra (earlier restriction superseded), or confirm it before the finale reveal point (Ch.12, told by the Supreme God; earlier hints allowed, no confirmation — Neonyne, 2026-12-26).
- Change the protagonist's canonical appearance.
- Turn the main story into a branching narrative.
- Make the divine philosophies purely good and evil, or write the eight
  gods as Protector/Purist blocs, chains of command, or owners of a
  species/region. They worked under Aevon, then went their separate
  ways as individuals.
- Give any race a primordial exclusive homeland or a regional capital
  that predates the exodus: Threnos/Center was the original shared home;
  Aldenmere, Kharum, Karadun, and Lirathen are post-exodus foundations.
- Make corruption reversible after complete transformation.
- Merge crystal repair energy, skill cooldowns, and ultimate gauge into one resource.
- Add manual weapon/element switching beyond the §27 Form button.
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

**Current gate: Phase 1A first-area slice** — the playable Western
Awakening Battlefield slice of Chapter 1 (Ashes of the West) comes before
content scale, other regions, or final art batches.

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
- Philosophies (Protector/Purist labels, post-Aevon; never blocs).
- Gods (individuals who once worked under Aevon).
- Sanctuaries.
- Dungeons.
- Bosses.
- Enemy types.
- Enemy variants.
- Map fragments.
- Story chapters.

Do not hardcode the five regions as exclusive species territories or as any god's owned domain.

Use geographical and cultural relationships instead.

## Narrative implementation

Keep story content separate from world data and gameplay systems.

The protagonist's memories should reveal information progressively.

Do not reveal major mysteries too early:

- That the Supreme God created her — Elyra learns the Supreme God created her only in the finale (Ch.12), told by the Supreme God themselves; earlier hints are allowed, but no confirmation before then (Neonyne, 2026-12-26).
- Her original purpose.
- The battlefield's true history.
- The full history of the Divine War.
- The Supreme God's knowledge.
- The outside entity's true nature beyond the settled fact (2026-12-26)
  that it is an intelligent predator, not mindless, wanting to
  consume/overwrite the world and make it part of itself (Neonyne,
  2026-12-26) — including why Elyra offends it (settled Q25 A+C: god-killing/freeing Aevon + person not prey). (First-notice timing is
  settled Q24 — end of Ch.3, when Nia dies and Elyra's crystals
  destabilise — but must not be revealed to Elyra early.)

The story must preserve the protagonist's eventual freedom to choose her own purpose.

---

# 22. WORKING-CANON PROPOSALS (user-authorised 2026-12-25)

> Everything in this section was created by Muse under Neonyne's explicit
> authorisation of 2026-12-25 to fill previously undecided content. These are
> **working canon proposals**: build and write from them, mark them as
> proposals in player-facing/internal material where the distinction
> matters, and expect Neonyne may revise any of them. They are **not**
> original Q/World-Q answers. Confirmed canon elsewhere in this document
> still wins on any conflict. (Historical note: this section originally
> stated the Supreme God did not create Elyra and her creator was unknown;
> superseded 2026-12-26 — Neonyne decided the Supreme God created her.)

## 22.1 Title

**_Ruinlight_** — keep the working title as the proposed final title. One
mysterious word; ruin + light = a destroyed world and the hope/rebirth she
carries through it, and freedom from weaponhood at the end. Keeping it also
avoids renaming repo/folders/builds.

## 22.2 Names

| Who | Proposed name | Note |
|---|---|---|
| Protagonist (kept name) | **Elyra** | **Decided 2026-12-26, replacing the earlier working name Mira.** Given by the girl; soft and human, a person's name, not a weapon's. She keeps it after learning her original name. |
| Protagonist (original name) | **Aurelith** | Recovered through major memories (Ch.9); the name her makers used. |
| Young girl | **Nia** (confirmed name, Neonyne, 2026-12-26) | Brave, stubborn; names Elyra; dies at the **end of Ch.3 shielding Elyra from a strong corrupted dragon-like monster** (not necessarily a true dragon; exact species/name/staging open — Neonyne Q23, 2026-12-26), because Elyra has not regained all her power yet (Neonyne, 2026-12-26; timing see §22.6 note). |
| Travelling healer | **Maren Holt** (confirmed name, Neonyne, 2026-12-26) | **A man (he/him) (Neonyne, 2026-12-26).** Only suspects Elyra's identity from forbidden texts (Neonyne, 2026-12-26), not certain, no lie; family kept them for generations. In Ch.3 Captain Vey's scouts *accuse* her as a divine weapon/abomination under orders — a claim Elyra can doubt, never confirmation to her; Maren privately confirms only his own suspicion and says nothing (§23.1). |
| Supreme God | **Aevon** (confirmed name, Neonyne, 2026-12-26) | Head of the one divine order the eight gods worked under; sacrificed their body as trap/anchor to preserve the world; regrets the gods' destruction. Elyra's creator (decided 2026-12-26). Dead, consciousness trapped in entity-controlled corpse (decided 2026-12-26). |

Church previous leader **Father Corvin** and successor **Selene** (delegated surprise cast, 2026-12-26).

## 22.3 Gods, domains, and the scattering

Eight lesser gods, one element/domain each, who **once worked under
Aevon in one divine order centred on Threnos/Center** and, after
Aevon's sacrifice and death left no successor, **went their separate
ways as individuals**. Protector/Purist below are the post-Aevon
philosophies later history labels them with — four lean each way, but
neither is a bloc, a chain of command, or purely good or evil, and the
species column is historical association/shaping under Aevon, never
ownership or confinement (the races lived together in Threnos; present
concentrations are the mortal exodus's result). **Story Q29 (Neonyne,
2026-12-26):** gods split individually regarding Elyra, not as
Protector/Purist blocs; each god has their own stance toward her
(Q31/Q32). **Story Q31 (Neonyne, 2026-12-26): Seraphine protects Elyra
secretly — not openly;** exact form, motive, and reveal timing remain open.

| God | Element / domain | Post-Aevon philosophy | Shaped under Aevon / historically associated (not owned) |
|---|---|---|---|
| **Seraphine** | Radiance — dawn, mercy, beginnings | Protector-leaning | Humans |

> Rename (Neonyne, 2026-12-26): Radiance goddess **Seraphine**, former working name Ilyra, renamed to avoid collision with Elyra.
| **Sylune** | Verdance — growth, wild life, instinct | Protector-leaning | Beastfolk |
| **Lirien** | Tide — memory, passage, the dead | Protector-leaning | None single; healers and guides of the dead |
| **Bramok** | Stone — craft, endurance, making | Protector-leaning (reluctant) | Dwarves |
| **Ashkar** | Ember — judgement, purification by fire | Purist-leaning | Dragons (allegiance later split) |
| **Thalor** | Storm — freedom, wrath, the open sky | Purist-leaning | None single; later labelled Purist-leaning for valuing freedom from mortal claims, not cruelty |
| **Morvain** | Frost — stasis, preservation, perfect memory | Purist-leaning | Elves |
| **Vexara** | Void — absence, endings, silence | Purist-leaning | None. Artificial beings (the species) were built later by ancient humans with divine technology (Story Q27, 2026-12-26) — not by Vexara or any god. Elyra is a distinct case: created by the Supreme God (2026-12-26); artificial beings are free people she meets living ordinary lives, not her siblings/predecessors (Neonyne, 2026-12-26). |

**Aevon**, the Supreme God, headed the order the eight worked under:
continuance itself —
the first light and the last silence. Aevon knew of Elyra's hidden capability
and concealed her from the other gods and the outside entity. Aevon is
Elyra's creator (Neonyne, 2026-12-26, superseding earlier unknown-creator
canon), to protect the world from the outside entity — a contingency
weapon able to kill gods, free the trapped Aevon, and absorb corruption
(Neonyne, 2026-12-26); concealment is private canon (gdd §23.4/§24). Aevon is dead, consciousness trapped in the corpse the entity
controls; Elyra's kill frees Aevon and removes the entity's anchor
(Neonyne, 2026-12-26). Timing of Elyra's creation/concealment relative to Aevon's death; Q28 settled: Aevon offered body as trap/anchor, entity killed body taking bait, consciousness remained trapped anchoring it. Its relation to the
sacrifice, and concealment timing remain unresolved.

## 22.4 Elemental roster (8)

Radiance, Verdance, Tide, Stone (gods later labelled Protector-leaning);
Ember, Storm, Frost, Void (gods later labelled Purist-leaning). The
elements belonged to individual gods' domains under Aevon before any
such labels existed. Corruption/the Outside is not an element. Enemy
weaknesses/resistances span all eight; Elyra's three skills carry Radiance,
Ember, and Void, and the six major abilities carry the rest into play
(§22.5), so every weakness is eventually answerable.

## 22.5 Exact skills, ultimate, major abilities

Crystal forms (§27 supersedes this kit): Dual Blades/Radiance Ch.1
(Skill 1 **Dawnbrand Arc**), Sword/Ember Ch.2 (Skill 1 **Cinder Halo**),
Scythe/Void Ch.4 (Skill 1 **Umbral Lance**); each form 3 skills + a
form-enhancing **Eclipse Requiem** ultimate, Ch.8. Skill 2/3 names and
numbers: §27.3. Combo routes are
authored sequences of these (e.g. Dawnbrand → Umbral Lance = marked-target
finisher; Cinder Halo → Dawnbrand = burning arc), shown in the skill tree.
Optional-boss unique abilities slot in as combo finishers / major-ability
variants, never a fourth button.

Six major abilities: **Corruption Severance** (Ch.3), **Stormstep** (Storm,
Ch.6), **Stoneheart Guard** (Stone, Ch.6), **Frostveil** (Frost, Ch.7),
**Tidebound Recall** (Tide, Ch.8), **Aegis Bloom** (Verdance, Ch.5) —
detail in §4.6. Ultimate self-damage follows the balanced/not-punishing
rule in §3.4.

## 22.6 Chapter beats outline (working outline: 12 chapters, 3 arcs)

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
2. **The Marble Ruin** (West) — Aldenmere/villages; Cinder Halo unlocks
   protecting Nia and **succeeds** (brief, local, anticipated shield);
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
4. **Kingdom of Dust** (South) — grief carried south; Umbral Lance;
   Pip refuses to be kept as Nia-debt; Maren leaves to chase the records
   (seed of his corruption, §24.7); Elyra tries Alba's soup with South
   ingredients and fails kindly.
5. **The Ember Remnant** (South) — Ashkar remnant/hunt-sign only;
   Aegis Bloom (Sylune); revelation capped at "made to kill a god";
   Seraphine clue (sanctuary light) the player can notice.
6. **Fortresses of Stone** (East) — Stoneheart Guard; Stormstep
   (Thalor's trial — the opening corruption later uses); Selene
   dead-drop contact; Maren's unsent letter arrives.
7. **The Frozen Archive** (North) — kill **corrupted Morvain** (mercy;
   thaw follows); Frostveil; **world reaction**: church hunt orders
   harden, elves split gratitude/fear, gods notice her unlocks;
   Maren's missing page found.
8. **The Inland Sea / Eclipse Memory** (North shore) — Tidebound
   Recall; **Eclipse Requiem alone as climax**; Aurelith name fragment;
   purpose partial, creator withheld. Ending beat: entity tries Nia's
   **voice**, wrongly, and is refused.
9. **The Hollow Choir** (West grave → church lands) — quiet grave
   prologue: Elyra chooses the name Elyra again herself. Maren returns
   partially corrupted and confesses (cause §24.7); Corvin boss; Selene
   takes power; Seraphine's secret protection recognised by Elyra alone.
10. **The Dragon's Terms** (East return) — Kaizhar's terms reopen the
    pass; **Ashkar challenges Elyra openly**, refuses stand-down, people
    endangered by fight heat/corruption drawn; she kills the one normal
    god defending them; forges colder, fear. Nia **shape** mimicry refused.
11. **Capital of Ruin** (Center) — kill **corrupted Thalor** at the
    storm-rift gate; Vexara's use-then-discard refused; Elyra's free
    choice, earned by the home/table want she has pursued since Ch.2.
12. **Corpse of God / Eclipsia** (Center → epilogue) — Aevon-mimic
    refused in gameplay; real Aevon reveals creator/motive; player-verb
    kill/free → absorb (cost §24.11) → lose powers; quiet meal/garden
    epilogue echoing Alba's first meal. No travelling-alone ending, no
    post-credits.

# END OF HANDOFF

**Current stopping point:** The world has five established geographical regions in a ring map around Threnos/Center, six major species, a central ruined original mixed capital, post-exodus regional capitals (Aldenmere/Kharum/Karadun/Lirathen), and a broad history: the races originally lived together in Threnos/Center, fled outward after Aevon's sacrifice/death, and fought wars over land, resources, blame, and the gods, leaving concentrations with minorities everywhere. The detailed map, kingdoms, gods, settlement names, and individual chapter locations still require development.

**Coverage:** Q1–Q200 (Q200 decided yes, 2026-12-25) and World Q1–Q50 (World Q49 concentrations settled 2026-12-26 by delegated decision: real, never exclusive), plus Neonyne's 2026-12-25 decisions and the §22 working-canon proposals.

**God names (delegated Q26, Muse decision, 2026-12-26): Sylune, Lirien, Bramok, Ashkar, Thalor, Morvain, and Vexara are confirmed canon** — kept because they are distinct, pronounceable, and element-readable. Seraphine was already confirmed.

**Story Q31 (Neonyne, 2026-12-26): Seraphine protects Elyra secretly — not openly.** Exact form, motive, and reveal timing remain open.

**God stances toward Elyra (Story Q31 Neonyne + delegated Q32 Muse decision, 2026-12-26):** Seraphine secretly protects her (not openly; form/motive/reveal timing open); Sylune is neutral-life — helps only if Elyra protects the living; Lirien is sympathetic, a grief/memory ally; Bramok tests her worth and respects endurance; Ashkar hunts her as an abomination; Thalor is opportunistic, wanting her as a weapon against the entity; Morvain wants cold containment — freeze/seal her; Vexara wants to use Elyra against the entity, then discard her. Individual stances, never Protector/Purist blocs.
**Story Q33 (Neonyne, 2026-12-26): Elyra kills corrupted gods and one normal (uncorrupted) god in the story, plus Aevon's corpse in the finale (freeing Aevon/removing entity anchor). Delegated Q34 (Muse decision, 2026-12-26): the normal god is Ashkar (Ember) — he hunts her as an abomination, refuses to stop, and she kills him in defence of people; the world reacts with fear. Corrupted gods (plural) are separate from Ashkar.**

**Story improvements approved (Neonyne, 2026-12-26 — small-detail canon, Muse handles details):** (1) Nia ordinary life before death: meals, jokes, naming, Elyra's first food (Sister Alba first meal) come before end-of-Ch.3 death so attachment/grief land. (2) Elyra chooses name Elyra again herself after Nia dies, not only receives it. (3) Maren guilt arc: suspects, says nothing, corrupted arm/hand + lost healing magic is price. (4) Ashkar kill cost: Ember region loses warmth/protection, people fear Elyra. (5) Seraphine secret help leaves clues player notices before Elyra; form/motive/reveal timing still open. (6) Entity learns: mimics Nia voice/shape wrongly, predator mimicking prey; never true resurrection/return. (7) Regions visibly change after god deaths and corruption cleansing, not static. (8) Ending quiet life echoes first meal with Sister Alba. No creator early reveal, no respawn story reference.


**Gods under Aevon, then separate ways (Neonyne, 2026-12-26; integrated through §§4.1, 7, 9, 10, 14, 15, 19–22 in this rework):** The eight lesser gods once worked under Supreme God Aevon in one divine order centred on Threnos/Center, each with a domain/responsibility. After Aevon's sacrifice/death (body offered as trap, entity killed it, consciousness trapped anchoring entity), no successor held them together: they went their separate ways into regions, peoples and philosophies. Protector/Purist labels are post-Aevon philosophies, not unified blocs or chains of command; each god's stance toward Elyra is individual (Q29/Q31/Q32). Their separation parallels the mortal exodus from Center, regional capitals and wars: gods, peoples and blame myths diverged together, but associations are never exclusive ownership of a species/region. Church reconciliation: the church worships the whole pantheon because it preserves the old shared order and exodus sanctuary network, not because the gods still act as one; its protect/hunt/use split over Elyra (Q30) mirrors the gods' own fragmentation. Exact duties under Aevon, order/timing of each god's departure, and whether any tried to succeed Aevon remain open; do not early-confirm Aevon's trapped consciousness or Elyra's creator.

# 23. LORE REVIEW fix-all (delegated by Neonyne, 2026-12-26 — "You fix these all")

Delegated canon/working outline. Supersedes conflicting earlier wording
below/above on these points; Neonyne's explicit Q1–Q34 decisions stand.
No building authorised by this section.

1. **Ch.3 naming is accusation, not confirmation.** Captain Vey/scouts
   accuse Elyra as "divine weapon/abomination" under orders; Elyra hears
   a claim from people hunting her and can doubt it. Maren privately
   confirms his suspicion for himself only and says nothing — deepening
   guilt. (Clarified: he confirms his suspicion only — not Elyra's
   creator, motive, or the accusation's truth; the accusation itself
   confirms nothing to Elyra or the reader.) Creator/motive confirmed
   only in the Ch.12 finale, told by Aevon.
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
6. **Side quests** in `content/side-quests-and-environment.md`: 3 per
   region (15), theme mirrors, reason+task+visible change, stable IDs,
   rewards crystal/knowledge/access/world only, no gear/branch endings.
   *[Superseded by §24.10: 2 per region (10) production scope; 5 retired
   IDs gate nothing — see §24 addendum registry.]*
7. **Environmental briefs** same file: first area detailed layers/props
   who-why/subtraction/item descriptions/barks/codex authors + per-region
   briefs. Props without evidence brief are random — brief before greybox art.
8. **Entity beats + unstacking.** Arc I unnoticed (Ch.3 killer not sent
   by entity; first notice destabilisation Q24) → Arc II testing (presses
   allies/sanctuaries, counters spammed skills, sound-only mimicry,
   reaches Morvain/Thalor) → Arc III hunting person (Nia voice→shape
   wrongly refused Ch.9–10 *[superseded by §24.3: voice Ch.8 ending
   beat, shape Ch.10]*, Thalor adapted weapon Ch.11, Aevon-mimic
   before real Aevon apology/freedom Ch.12). Moves: Selene contact Ch.6
   dead-drop; Aegis Bloom Ch.5 Sylune; Stormstep Ch.6 Thalor trial;
   records split Ch.7 fragment/Ch.9 confession; Maren return Ch.9 church
   chapter (presence Ch.1–4, letters/marginalia/missing page/unsent
   letter, herbal healer Ch.10–12+epilogue); grave/Aurelith/Eclipse/
   purpose Ch.8 climax after Tidebound *[superseded by §24.3: Ch.8 =
   Tidebound+Eclipse alone (+Aurelith fragment); grave + choosing the
   name Elyra again = Ch.9 quiet prologue]*; catastrophe spread Ch.10–11.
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
grave, Aurelith+Eclipse, purpose, creator withheld) *[grave superseded
by §24.3: Ch.9 prologue]*; 9 Hollow Choir
(Maren return/confession, Corvin boss, Selene power, Nia voice mimicry)
*[voice mimicry superseded by §24.3: Ch.8 ending beat; shape Ch.10]*;
10 Dragon's Terms (kill Ashkar defending people, Nia shape refused);
11 Capital of Ruin (kill corrupted Thalor, Vexara refused, free choice);
12 Corpse of God (Aevon-mimic refused, creator revealed by Aevon,
kill/free → absorb → lose powers, quiet epilogue). Older Ch.13–15 /
finale Ch.12 references map to this outline; renumber in one pass
when editing those sections, do not author from old numbering.

# 24. STORY REVIEW fix-all 12 (delegated by Neonyne, 2026-12-26 — "Fix all 12")

Delegated canon/working outline. Supersedes conflicting earlier wording;
Neonyne's explicit Q1–Q34 decisions stand. No building authorised.

1. **Renumber/sync done:** 12-chapter outline (Arcs I 1–4 / II 5–8 /
   III 9–12) is now the body text of gdd §22.6, doc 02 outline, doc 06
   roadmap; finale = Ch.12 everywhere; Selene/Corvin bounded knowledge
   (§23.2), concealment private canon (§23.4), Stormstep Ch.6, Aegis
   Ch.5. Do not author from any surviving 15-chapter reference; flag it.
2. **Severance limit (why Nia cannot be saved):** Corruption Severance
   severs slow, anchored corruption in places/objects/remnants, channelled
   over time at crystal cost. It cannot purge fast corruption inside a
   living body, and attempting it on a lethal wound would sever living
   tissue with it. Shown in play Ch.3 on the sanctuary pool before the
   death. "Incomplete power" defined: skills are unlocked keys (§23.8)
   but Elyra's output is capped — Cinder Halo Ch.2 succeeds as a brief,
   local, anticipated shield; it cannot be sustained at dragon-like
   scale Ch.3. Elyra tries; crystals crack; Maren stops her hand. The
   limit is the world's, not her failure of love.
3. **Unstacking:** Ch.8 = Tidebound + Eclipse climax alone (+Aurelith
   fragment, Nia-voice mimicry as ending beat). Grave visit + choosing
   the name Elyra again = Ch.9 quiet prologue, before church content.
   Ch.9 = church only (Maren confession, Corvin, Selene, Seraphine
   recognition). Nia-shape mimicry = Ch.10. Purpose: "made to kill a
   god" Ch.5, partial Ch.8, free choice Ch.11, creator Ch.12 only.
4. **Who Nia was:** Briarford girl; Sister Alba is her aunt/guardian
   (her mother, Alba's sister, is dead); Maren was her mother's friend
   and escorts her home from a Millow herb run when they find Elyra.
   Nia runs messages/herbs, has a place at Alba's table and in the
   village, and is grieved by Alba and Briarford, not only Elyra/Maren.
   One ordinary-life scene Ch.1–2 (table, room, village errand) is
   required before Ch.3. Maren–Nia relationship stated explicitly.
5. **Ashkar is not a plain villain:** he challenges Elyra openly at the
   high gate/Emberstep outskirts, refuses stand-down, and will not be
   moved; people are endangered by the fight's heat and the corruption
   it draws, not by a chosen massacre. Elyra tries to move the fight,
   kills him defending people, and the moral cost (colder forges, fear,
   a god who believed he was protecting the world from her) stands.
6. **Morvain consequence + Seraphine payoff:** killing corrupted Morvain
   Ch.7 changes treatment immediately — church hunt orders harden, elves
   split gratitude/fear, other gods notice her unlocks (Bramok respect,
   Vexara approach, Ashkar hunt sharpened). Seraphine's secret
   protection is recognised by Elyra alone in Ch.9 (sanctuary-light
   clues pay off); it never confirms creator/motive.
7. **Maren's corruption cause:** after Nia's death Maren chases proof in
   the records; Ch.6 unsent letter and Ch.7 missing page trace him to a
   sealed Corvin reliquary holding a corrupted crystal fragment, which
   he opens with his healing hand — partial corruption takes that
   arm/hand and his healing magic. Corvin owns the trap, Maren owns the
   choice, guilt owns the silence. Shown in traces before Ch.9 return.
8. **Route geography:** North Ch.7 → Inland Sea Ch.8 → West grave +
   church lands Ch.9 (church lands on the old exodus road between North
   and East) → East return Ch.10 only when Kaizhar's dragon terms
   reopen the high pass, closed to a god-killer after Morvain → Center
   Ch.11–12. Open-world gating must match: closed pass is visible,
   explained, and reopened by story, never an invisible wall.
9. **Elyra's ordinary want:** Alba's soup and a table people return to.
   She keeps the recipe from Ch.1, tries it with each region's
   ingredients (South failure, East forge-bread, North broth, Center
   ration garden), and pursues a home by choice through side quests.
   Ch.11 free choice and the epilogue meal are this want earned.
10. **Scope cut:** speaking production cast is core five + Alba, Vey,
    Runa, Pip, Branka, Kaizhar, Letha, Jun/Sol (+gods as shrine/voice
    beats). Tomas, Old Fen, Master Odo, Soren, Mother Yara, Warden Asha
    are demoted to local one-scene figures (names/lore retained, no
    recurring arc, no separate art batch) — merged functions: Odo→Branka's
    guild, Yara→Lirien shrine, Asha→Jun's sanctuary keeping, Fen→Runa's
    clan memory, Soren→Letha's archive, Tomas→Millow local trade.
    Side quests cut to **2 per region (10)** in
    `content/side-quests-and-environment.md`; 5 retired IDs listed there.
    Compact voice cards for remaining speakers appended to
    `content/voice-cards-core.md`; no dialogue final without a card.
11. **Finale staging (Ch.12, player verbs):** refuse Aevon-mimic in
    gameplay → reach corpse → Aevon speaks, creator/motive revealed →
    player performs the kill/free (sustained input at the core, not
    cutscene only) → absorb corruption as a defended channel → lose
    powers. Absorption cost beyond power loss: crystals crack and go
    dark, core scar, dulled senses, trembling hands, real need for food/
    rest — she becomes fragile/mortal in body, not only disarmed.
    Sanctuary cleansing was never pointless: each cleansed sanctuary is
    a permanent local anchor that lowers the final load; without them
    the absorption would have consumed her.
12. **Epilogue:** travelling-alone ending deleted everywhere. She stays:
    memorial garden, shared table, quiet life helping people; any later
    travel is with people or to help, stated plainly. Ends on the meal
    echoing Alba's first meal. No post-credits, powers never return.

**Addendum to §24 — side-quest flag/state ID registry** (registered
2026-12-26 from the audit matrix + per-quest prerequisites/persistence in
`content/side-quests-and-environment.md`; that file owns quest content,
this list owns the stable IDs. 10 active quests, 2 per region per §24.10;
prerequisite DAG acyclic; completion state is one stable ID per quest,
read on cell unload/reload, sanctuary rest and region re-entry; in-progress
objective index saved by quest ID):

- `sq_west_second_bowl` — prereq `flag_first_meal_done`,
  `flag_region_west_open` → `state_sq_west_second_bowl_complete`.
- `sq_west_names_tomas_sold` — prereq `flag_west_aldenmere_outer_open`,
  `sq_west_second_bowl` → `state_sq_west_names_tomas_sold_complete`.
- `sq_south_hunt_that_feeds` — prereq `flag_region_south_open`,
  `flag_thornpaw_camp_met` → `state_sq_south_hunt_that_feeds_complete`.
- `sq_south_pip_owes_everyone` — prereq `flag_region_south_open`,
  `flag_dustmarket_met`, `flag_nia_death` →
  `state_sq_south_pip_owes_everyone_complete`.
- `sq_east_terms_high_gate` — prereq `flag_region_east_open`,
  `flag_karadun_met`, `flag_branka_met` →
  `state_sq_east_terms_high_gate_complete`.
- `sq_east_cold_forge` — prereq `flag_ashkar_dead`,
  `flag_region_east_open`, `flag_emberstep_met` →
  `state_sq_east_cold_forge_complete`.
- `sq_north_what_ice_kept` — prereq `flag_region_north_open`,
  `flag_palewood_met` → `state_sq_north_what_ice_kept_complete`.
- `sq_north_shore_that_moves` — prereq `flag_region_north_open`,
  `flag_tidewatch_met` → `state_sq_north_shore_that_moves_complete`.
- `sq_center_sols_row` — prereq `flag_region_center_open`,
  `flag_garden_rows_met` → `state_sq_center_sols_row_complete`.
- `sq_center_names_on_wall` — prereq `flag_region_center_open`,
  `flag_ashas_sanctuary_met`, `sq_center_sols_row` →
  `state_sq_center_names_on_wall_complete`.

Retired IDs (do not build; gate no prerequisite, prop, bark or route; lore
may be reused as barks): `sq_west_veywatch_register`,
`sq_south_missing_verse`, `sq_east_lift_odo_wont_ask`,
`sq_north_arrows_for_exiles`, `sq_center_market_of_broken_roads`.

# 25. STORY COMPLETION (delegated by Neonyne, 2026-12-26 — story freedom, dark fantasy locked, no dialogue drafts for now)

Delegated canon. Supersedes conflicting earlier wording on these points
(including doc 02's older "Corvin killed" line); Neonyne's explicit
Q1–Q34 decisions stand. No building, no dialogue drafting authorised.
With §25 the 12-chapter story is **complete as an authored outline**:
every chapter has a boss/trial, every named fate is settled, and the
only things left open are deliberate mysteries (entity origin/return,
Seraphine's form/motive) and production detail (exact map positions,
sanctuary counts, save slots) — not story holes.

1. **Ch.2 boss — the Gate-Widow of Aldenmere.** A corrupted marble
   gate-warden statue of the post-Exodus capital, its face worn smooth
   by mourners' hands, animated by corruption pooled in the gate
   shrine. It tolls a cracked gate bell and brings masonry down on the
   road; the anticipated, visible threat is falling stone over Nia's
   position, and Cinder Halo's first success is shielding her from it
   mid-fight — brief, local, anticipated, limit taught in the same
   fight (§24.2). Distinct answer: protect a place/person, not chase
   damage. Not a god, dragon, or remnant copy. Aftermath: the statue
   is laid down and left as a grave marker, not looted; scavengers
   stop selling gate relics.
2. **Ch.4 boss — the Thornmother.** An ancient South thorn-beast
   matriarch, corruption-rooted into a waterhole migration path,
   strangling the water the clans and herds share. Umbral Lance
   resonates to sever her corruption tethers at range — the distinct
   answer is cutting anchors, not killing the beast. She lives,
   scarred and freed, and leaves the waterhole; Runa's hunt-law
   (take only what feeds, mercy is not weakness) is enacted, and the
   clans keep the waterhole rules carved beside the road markers.
   Full corruption stays irreversible: what is severed is the anchor,
   the scars and thorn-blight in her hide remain.
3. **Ch.6 boss — the Drowned Counterweight.** A guild lift-engine in
   a flooded East fortress mine, its counterweight mass corruption-
   rooted and swinging like a pendulum through the lift shaft.
   Stoneheart Guard is earned holding the lift platform for trapped
   lift-keepers against its slam (endurance for others, Bramok's
   test); Stormstep is earned later in the same chapter crossing the
   rift-wind gallery above the shaft (Thalor's opportunistic help,
   hook included). Two unlocks spaced by play, one boss, distinct
   answers: hold ground, then move. Not a god, not a dragon kill;
   Branka's guild reclaims the mine and the dead lift-keepers are
   named on the tally board.
4. **Ch.8 — no boss; the Echo trial.** Ch.8 deliberately has no boss
   so Eclipse Requiem stands alone as climax (§24.3). The memory dive
   contains the Echo of Aurelith: a design-echo of Elyra's weapon
   form inside the memory, not a person, sibling, predecessor, or
   ghost. It cannot be out-damaged; the trial is endured/refused
   until Eclipse Requiem unlocks and breaks the echo. Then the
   Nia-voice mimicry ending beat, refused. Roadmap "TBD slot" for
   Ch.8 is resolved as *no boss by design*.
5. **Corvin lives.** Elyra defeats Father Corvin in Ch.9 and does not
   kill him: killing him would make her the weapon his records claim
   she is, in front of the church she needs to free. His divine
   enhancements burn out in the fight's last phase; Selene strips his
   office, opens his sealed records to the circles, and confines him
   to a road waystation under guard — feeding travellers, tending
   graves, no authority, no pulpit. He lives to watch the church
   survive by serving people instead of using her. His loyalists
   scatter; some become the hunt's last believers and must be answered
   by practice, not purge. Epilogue: he is not at the table; a
   waystation bowl is left for him by others, which he must accept.
6. **Vey lives and changes sides by action.** In the Ch.9 stronghold,
   Captain Vey refuses Corvin's final hunt order and opens the gate
   for Selene's circle — the doubt from Ch.3 becoming a deed, at the
   cost of his commission. Selene does not reward him with rank; he
   resigns the scout captaincy and takes road-warden service on the
   exodus road: escorting travellers, keeping waystation registers
   honestly, answering for the Ch.3 accusation to Briarford in person
   (Alba does not forgive him quickly, and that is allowed to stand).
   He survives to the epilogue measure as a road-warden, not a
   redeemed mascot; his arc is accountability as work.
7. **Naming staging (Ch.1, staging only — no dialogue drafted).** At
   the first sanctuary, after Dawnbrand resonance and before the
   Briarford meal: Nia asks what to call her; Elyra has no name to
   give. Nia offers "Elyra" plainly, as a person's name, not a title
   or prophecy — its sound is hers to give, with no conscious link to
   Aurelith (the echo is for the player in hindsight, never explained
   in-world). The player verb is acceptance: Elyra repeats/answers to
   the name and Alba later enters it in the sanctuary register beside
   ordinary names. Maren hears a divine resonance in it and says
   nothing (suspicion only). "El" is established later, Nia's alone.
8. **Nia's killer (Ch.3) — Ashwing, a corrupted grave-wyvern.** Not a
   true dragon: grave-wyverns are West cliff carrion beasts that nest
   in battlefield ruins; corruption has fused soldier armour and bone
   into this one's chest and wing roots. Villagers name it Ashwing
   after the attack; bestiary entry is written from survivor accounts.
   Staging: dusk at Briarford's edge after the sanctuary pool is
   severed (the severing's crystal flare draws a hungry, corrupted
   predator — consequence, not entity direction; the entity did not
   send it, §23.8). Elyra's Cinder Halo caps and cracks at wyvern
   scale; Nia shields her and dies; Severance cannot purge the wound
   and Maren stops Elyra's hand. Elyra chooses Nia over pursuit;
   Maren and villagers drive Ashwing off with sanctuary bell and
   fire. It survives scarred and becomes an **optional** West boss on
   the Ch.9 return (never gating the grave/church beats), so the
   player may close that account by choice, not by plot compulsion.
9. **Ch.11 free-choice verb — serve, then open.** No menu, no branch.
   After Vexara is refused, Elyra cooks Alba's soup with Center
   ingredients and the player serves it at the Garden Rows communal
   table (Jun, Sol, Maren, neighbours) — sustained interact verbs:
   carry, serve, sit, eat. Then, unprompted by any god or record,
   the player walks Elyra to the Threnos heart gate and opens it
   herself (sustained input, shards lowered). The choice is enacted
   as feeding people first and walking in second: she goes to protect
   a home she has just fed, before knowing creator/motive/Aevon's
   state, so it cannot be obedience. Acceptance: a cold reader traces
   the verb to Ch.1's first meal and the recipe kept since.
10. **Remaining staging slots closed.** Ch.5 "made to kill a god"
    source: the Ashkar remnant's hunt-brand memory fragment — a
    fallible, partial imprint of a hunt that marked her kind, capped
    generic, no creator/target/motive. Ashkar remnant nature: a
    corrupted hunt-standard remnant (banner, brand, and ash hounds'
    shapes), never Ashkar. Selene's Ch.6 dead-drop travels the
    sanctuary waystation network as a meal-token exchange; Maren's
    unsent letter arrives with a Dustmarket caravan tally, route
    legible in hindsight. Seraphine clue forms: Ch.1 sanctuary light
    stays lit after Elyra leaves; Ch.5 a second sanctuary lights
    before she reaches it; Ch.9 a hunt-order register page is missing
    exactly where her name would be entered — pattern recognised by
    Elyra alone, form/motive still deliberate mystery. Nia-shape
    mimicry (Ch.10) stages at the high gate before Ashkar's
    challenge, refused by habit/address, never explaining him.
    Aevon-mimic wrongness (Ch.12): it calls her Aurelith and offers
    purpose/obedience; the real Aevon calls her Elyra and offers
    freedom. Epilogue presence measure: Maren, Alba, Selene, Jun/Sol
    at the table; Vey on the road, Corvin at his waystation, regional
    faces by letter/visit in barks — no cast parade. Travel
    companions per leg are regional hosts/guides (Runa South,
    Branka/Kaizhar East, Letha North, Maren Ch.10–12); Elyra is never
    staged as a chosen lone wanderer.
11. **Voice-card blind test (2026-12-26, independent agent).** 34-line
    expanded set: **26/34 (76.5%)** name-stripped without cast
    functions; gods 16/16, mortals 10/18. Pair-grouping was 14/17
    speakers — Runa/Kaizhar lines clustered correctly but names
    swapped (a fresh reader cannot know huntress vs dragon from names
    alone; with cast functions the same read plausibly scores ~88%).
    Genuine watch cluster: Pip/Sol/Jun (young + supper overlap).
    Verdict: no voice merge; discriminators exist in the cards
    (Pip prices everything, Sol asks one literal small-living-thing
    question, Jun short "we"-household speech). Retest with speaker
    functions before any rewrite; dialogue remains **not drafted**
    per Neonyne, so this gates future dialogue, not the story.


---

# 26. ELYRA REDESIGN — PORCELAIN MOURNER (Neonyne decision, 2026-12-26)

**Decision (Neonyne, 2026-12-26): Elyra is redesigned from scratch —
Option A, porcelain mourner, with white crystals (not red).** This
supersedes the previous locked design everywhere it appears in this
document and the handoff docs/skill (short white/silver bob, gold
halo/crescent ornament, black/purple/gold robot armour-cloth, purple
lining/crystals, red eyes, red/coral core, `main-character-locked.png`
as canonical reference). That design is history only; do not use it for
new concept, sprite, portrait, VFX or UI work. Story, identity, name,
creator/motive/reveal, personality and gameplay are unchanged — this is
a visual redesign only, no story rewrite.

**A3 refinement (Neonyne, 2026-12-26): Elyra's production design is
A3 Cloak Wanderer** — huge hooded tattered black cloak with dark-red
inner lining, long silver twin strands falling in front, cracked
porcelain face/red eyes, white crystal cluster behind her back, white
bandaged arms/legs, black strapped shoes. Production sprite v1
(8 dirs, idle/walk, 96x128 cell, 48 PPU) integrated in Unity;
cast-wide consistency + Neonyne verdict gate Final Assets entry.
This refines (not replaces) the porcelain-mourner identity below;
torn dress is now mostly under the cloak.

**Production design v2 (Neonyne, 2026-12-26, "I like this design more"
+ "Yes like this"):** Elyra's current production design is the improved
version of Neonyne's uploaded design — short white bob, red eyes, gold
halo circlet with red forehead gem, round gold ear units, black/gold
segmented armour dress, purple lining, red chest gem, mechanical
gloves/legs, and **white** floating crystal shards (separate layer).
Purple is dress lining only; red is eyes/gems only; crystals/core
effects stay white (§26 white-crystal rule unchanged), so corruption
remains distinct. This supersedes A3 Cloak Wanderer and the
porcelain-mourner base identity above (both history/replaced sets).
Production sprite v2 integrated in Unity
(`Assets/Presentation/Production/Elyra/elyra_production_sheet.png`,
8 dirs idle/walk, 96x128, 48 PPU, foot pivot 0.5/0.125; runtime copy
hash-identical). Story, identity, name and gameplay unchanged.

**Production design v3 — colder, less gold (Neonyne, 2026-12-26,
"Make her look colder" / "Too gold" / "Sure now make the needed
sprites"):** same v2 identity, colder read — half-lidded sharp red
eyes, flat closed mouth, paler porcelain skin, icy hair shading;
gold reduced to small muted antique-gold accents only (thin halo
circlet, ear units, belt clasp), all other trim matte
gunmetal/silver-grey, no gold trails. Purple lining only, red
eyes/gems only, white crystals unchanged. Production sprite v3
(48 frames, 8 dirs idle/walk, 96x128, 48 PPU) integrated in Unity,
runtime copy hash-identical; v2 sheet retained as replaced set.

Current Elyra visual anchors (latest approved production design v3):

- **Short white bob, half-lidded sharp red eyes, flat closed mouth, and pale porcelain skin.** Preserve the same face and hair silhouette in every direction.
- **Thin muted antique-gold halo circlet with red forehead gem; round antique-gold ear units; gold limited to halo, ear units, and belt clasp.** All other trim is matte gunmetal/silver-grey.
- **Black segmented armour dress** with **purple lining only**; red is reserved for eyes and gems, never the crystal/core colour.
- **Mechanical gloves and legs**, with consistent proportions and readable joints at the 96×128 cell scale.
- **White crystal core and white floating crystal shards.** Shards remain a separate rig/VFX element, never baked into body frames and never covering the face or core.
- Corruption is an outside influence, not an element; its black-violet/purple effects must remain visually distinct from Elyra's white crystal core/shards. Purple on Elyra is dress lining only.
- **Current integrated base sheet:** 48 frames (8 directions × [idle 2 + walk 4]), 96×128 cell, 48×72 body, 48 PPU, foot pivot (0.5, 0.125), point filtering. This is a base movement set, not the complete character animation deliverable.
- **Deferred completion target:** 16-direction authored idle/turnaround and the remaining run, dash, combat, hit, low-health/damage, death, interaction and other action frames. The 109-frame Art Bible target is a planned completion scope, not a delivered/integrated asset count.
- Concept/identity is locked to production v3. A3 Cloak Wanderer / porcelain mourner and v2 are replaced history; do not use their twin-tails, cracked-face, torn-cloak, purple-crystal, or red-core designs for new art. Existing assets that do not match v3 remain replaced sets, not final assets.

---

# 27. CRYSTAL FORMS (Neonyne decision, 2026-12-26)

**Decision (Neonyne, 2026-12-26):** "For the combat I want different
forms (weapon types) each with 3 skills and the ultimate that enhance
them. Visual they look like the crystal shards made them. For start make
a Dual blade, sword, scythe." Follow-up: "Placeholder art only for
forms." Full design: `~/workspace/ruinlight-design/crystal-forms/DESIGN.md`.

**Supersession:** this section supersedes the old loadout canon wherever
it appears — "exactly 3 normal skills + 1 ultimate" as the whole kit
(§4.3, §22.5), "never manual weapon switching", and the old skill forms
(Dawnbrand = greatblade, Cinder Halo = orbiting ring as the weapon,
Umbral Lance = spear/bow). Everything not named here stays: fixed
element per skill, individual cooldowns, crystal-repair energy and
ultimate gauge as separate resources, ultimate self-damage never below
1 HP, no conventional gear, no guard/parry/lock-on/stamina, corruption
is not an element, white crystals (§26), 200 ms input buffer, 60 Hz
combat sim, soft auto-aim, dash. Major abilities (Aegis Bloom,
Stoneheart, Stormstep, Frostveil, Tidebound, Severance) stay as-is:
combo-route/passive additions, not form skills.

## 27.1 Core rule

- Elyra's floating white crystal shards **assemble into a weapon form**.
  Three forms to start; a 4th form needs a new Neonyne decision.
- **Form = playstyle + element identity.** Each form has its own basic
  chain, **3 skills** (all of the form's element) and **1 ultimate that
  enhances that form**.
- HUD count unchanged: basic, dash, **3 skill buttons, 1 ultimate
  button**, plus one **Form button**. Skill/ult buttons show the current
  form's kit. No fourth skill button. Until Ch.2 there is one form and
  the Form button is hidden.
- **Switching:** tap Form cycles unlocked forms (hold = radial later if
  needed). Morph **0.35 s (21 ticks)**: shards break apart, orbit Elyra,
  reassemble. Switching cancels basic-attack recovery only; never cancels
  skill startup, never grants i-frames; **1.0 s switch cooldown** — a
  commitment, not a dodge.
- **Cooldowns are per skill and persist across forms** — switching never
  resets or pauses another form's cooldowns (they keep ticking; no
  rotation exploit). Ult gauge is shared across forms.
- **Ultimate locks the form** for its 12 s duration; switching is denied
  (HUD shows why) until it ends.
- Basic chains stay **element-neutral**; weakness play is choosing the
  form whose skills hit the weakness. Chain shape/speed/reach differ per
  form (so the old universal "basic 3-hit chain" now describes Sword;
  Dual Blades is 4 hits, Scythe 3 slower wide hits).
- Skill-tree nodes may modify a form/skill but never change an element,
  add a button, or gate story progress.

## 27.2 Unlock order (story beats unchanged)

| Form | Element | Unlock | Beat |
|---|---|---|---|
| **Dual Blades** | Radiance | Ch.1 | Dawnbrand resonance at first sanctuary |
| **Sword** | Ember | Ch.2 | Cinder Halo first protection choice for Nia |
| **Scythe** | Void | Ch.4 | Umbral Lance beat, Kingdom of Dust |
| Ultimates (all 3) | Eclipse | Ch.8 | Eclipse Requiem memory climax |

A form unlock grants its basic chain + Skill 1 immediately; Skill 2 and
Skill 3 unlock by crystal upgrade / skill-tree milestones in the same
arc (exact nodes = progression ticket). Dawnbrand Arc / Cinder Halo /
Umbral Lance keep their names, elements, cooldowns and numbers — they
become Skill 1 of their form.

## 27.3 The three forms (numbers = tuning data, AP = attack power)

- **Dual Blades — Radiance — fast, mobile, single-target.** Two short
  white crystal blades of 3–4 separated shard segments at her hands,
  warm white-gold edge light. Basic 4 hits/0.92 s: 60/60/70/120% AP.
  S1 **Dawnbrand Arc** 2×110% CD 5 s. S2 **Twinfall Cross** 3×80% CD 7 s
  (dash-through strike, fixed 3.2u, no i-frames — not a dodge). S3
  **Radiant Waltz** 5×55% CD 10 s (spinning blade orbit, 1.6u, slight
  pull-in). Ult **Eclipse Requiem: Twin Seraphim** — 400% burst, 12 s
  +35% / 2× cooldown speed, phantom 3rd/4th blades mirror basics at 40%
  AP, dash cooldown halved, step-in +50%, shard wings.
- **Sword — Ember — balanced, wide arcs, protection.** One long white
  crystal sword, segmented blade, shard crossguard, floating telekinetic
  grip (never a physical hilt); Ember-orange edge glow on skills/ult
  only, idle blade white. Basic 3 hits/1.16 s: 90/100/140% AP. S1
  **Cinder Halo** 160% CD 8 s (shards briefly leave the sword to form
  the halo ring, then reassemble). S2 **Emberfall Cleave** 220% CD 9 s
  (cone 2.4u, burning line 3 s). S3 **Forgeheart Aegis** 120% CD 12 s
  (shard shield dome 2.2u, 14% max-HP shield 5 s, bursts on break/expiry;
  no parry timing). Ult **Eclipse Requiem: Cinder Sovereign** — 400%
  burst, 12 s +35% / 2× cooldown speed, arcs leave burning ground,
  shields +50%, knockback immunity (not damage immunity), shard wings.
- **Scythe — Void — slow, huge arcs, mark and harvest.** Crescent blade
  of overlapping white shard segments on a segmented shard shaft; Void
  indigo-black edge with white rim — never corruption purple. Basic
  3 hits/1.45 s: 110/120/170% AP, 200° arcs, finisher pulls light
  enemies in. S1 **Umbral Lance** 300% CD 12 s (pierce + mark). S2
  **Reaper's Toll** 180% CD 9 s (360° sweep 2.6u; marked +50%, mark
  consumed). S3 **Grave Orbit** 4×45% CD 11 s (blade orbits twice at
  2.4u while she walks; no basics during it). Ult **Eclipse Requiem:
  Pale Harvest** — 400% burst marking all hit, 12 s +35% / 2× cooldown
  speed, arcs +40% radius, marked deaths explode 150% AP Void and spread
  the mark, Reaper's Toll stops consuming marks, shard wings.

Startup/recovery ticks, cancel rules (dash/ult cancel recovery only,
nothing cancels startup) and per-skill detail: DESIGN.md.

## 27.4 Balance guardrails and art status

- Form DPS parity ±10% on a training dummy over 60 s including skills;
  identity from shape/range/utility, not raw output.
- No form mandatory: every boss beatable in any unlocked form; weakness
  ×1.35 rewards switching, resistance ×0.65 never walls, nothing immune.
- Telegraph fairness unchanged: ≤6 enemies, ≤3 telegraphs, player
  skills never obscure enemy telegraphs (VFX budget per form).
- **Placeholder art only for forms (Neonyne, 2026-12-26)** — labelled
  placeholder, not production, not Final Assets. Production form art
  follows the identity-sheet/turnaround gate like Elyra herself.
- Gate 1A-Greybox scope unchanged: Dual Blades + Dawnbrand only (Ch.1).


# 28. STORY POLISH PASS (delegated story freedom, 2026-12-26 — no dialogue)

Delegated outline polish. No dialogue drafted, no locked invariant
changed, no new speaking character, no 13th chapter. Full beat text:
`content/chapter-outlines-detail.md` (this section is the decision
record; the outline is where beats are authored from).

1. **Crystal forms enter the story (§27 integration).** Form unlocks
   are body changes, not menu unlocks: Ch.1 shards assemble into Dual
   Blades at Dawnbrand resonance; Ch.2 Sword assembles mid-Gate-Widow
   fight (shards leave the blade for the halo, then reassemble) and
   form-switching is learned in the aftermath as Elyra choosing how
   to hold herself; Ch.4 Scythe assembly at the Thornmother severing
   frightens the clans and Elyra — she uses a harvest shape to cut
   anchors, not kill, and that refusal is the chapter's argument.
   Ch.8 Echo cycles/answers her forms; Eclipse unlocks as all three
   forms gaining their enhanced state, player chooses which form
   breaks the Echo (verb choice, no branch); ultimate form-lock is
   commitment, prefiguring Ch.11–12. Ch.10: her Ember Sword still
   burns after Ashkar's death, and Ch.11 she keeps the Void Scythe
   while refusing Vexara — elements are built in, never god-granted,
   shown twice. Ch.12 loss: forms fail to assemble (shards crack/
   darken mid-morph) before the instinctive summon attempt — loss of
   body, not loadout. Skill 2/3 milestones are player-paced crystal/
   tree unlocks with resonance flavour only; never scripted into the
   Ch.3 ending or the Ch.8 climax.
2. **Elyra drives the route; false belief named.** Outline guard:
   her false belief is *if she becomes strong/useful enough, she
   earns her place and no one dies for her*. Each chapter header
   carries her driving question and the ending choice that causes
   the next leg (Ch.4 pursue strength/records; Ch.5 stay and
   stabilise over chasing the remnant; Ch.6 seek records/protector
   deliberately; Ch.7 test the capped truth at the archive; Ch.8
   choose the memory dive; Ch.9 return west by choice). Ch.7 kill
   solves, Ch.10 kill costs, Ch.11 home chosen, Ch.12 power lost
   and place kept — audited against the false belief.
3. **Wrong hypothesis, not obtuseness.** After Ch.5's capped reveal
   Elyra pursues an ancient-human artificial origin for herself;
   Ch.6–7 record-seeking is her investigation, disproven in pieces
   (artificial beings' makers are documented and are not hers; an
   archive gap where her record should be). The Ch.12 truth
   overturns a belief she held. The hunt-brand fragment is a
   hunter's fallible marking record, never design documentation.
   Each record source answers only the current conflict's question;
   the Ch.7 missing page's content class is bounded in the outline.
4. **Nia's agency.** Nia has a want that is not Elyra: to be trusted
   with the Millow herb run alone / earn a healer's place Alba is
   resisting — shown Ch.1, advanced Ch.2 by a small risk taken for
   someone else against Maren's caution, so Ch.3 shielding is the
   same trait at fatal scale. Ch.3 staging cause is explicit: Elyra
   is capped/immobilised by the cracked Cinder/Severance flare,
   Maren/Alba honestly cannot intervene, and Nia's move is a
   decision the player sees her make. Alba's grief carries the
   cut-off want as well as the empty chair.
5. **Silent knowers pay on-page.** Maren believed the reliquary held
   proof that could protect Elyra (or heal corruption) — a good
   reason wrongly pursued; the healing hand is a healer's instinct.
   Corvin gets pre-Ch.9 practice traces with cost (hunt-order
   paperwork changing waystation treatment; the reliquary trap
   attributed in traces), never a meeting or knowledge leak.
   Selene's silence-naming in Ch.9 is unconditional and costs
   visibly (a circle's support; church help thinner in Ch.10);
   Alba = home/food/grief, Selene = institutional risk taken
   publicly. Corvin is confronted with the opened records; his
   enhancements are mortal relic/fragment craft that burns out —
   never corruption, never a god's gift, not repeatable by loyalists.
6. **Entity learning chain + distinct refusals.** Observation is
   planted in deniable traces: Ashwing survives scarred (a host
   present at the death), Briarford sanctuary-pool corruption,
   Ch.5 hunt-sign hosts; one escalating trace per chapter (wrong
   birdsong Ch.4, listening pause Ch.5, near-familiar sound with a
   specific wrong detail Ch.6, Morvain counters a named habit
   Ch.7). Refusal verbs differ: Ch.8 recognition, Ch.10
   non-reaching (she does not go to the shape), Ch.12 name/freedom.
   Shape mimicry moves to the Ch.10 road leg / night before the
   challenge so Ashkar's challenge stands alone.
7. **Load redistribution, no event moves.** Ch.9 ends on Corvin
   confined and Selene's cost; Selene-takes-power consequences and
   Vey's accountability play in Ch.10's opening leg. Ch.6 keeps
   dragon terms as carved environment only (Kaizhar's weight is
   Ch.10). Ch.11: Jun/Sol + ration table open as a full sequel;
   Vexara's offer comes *before* Thalor, while Elyra still needs
   help, and tempts with what she wants — answers about her maker
   and safety for the table — so refusal costs. Ch.5 win condition
   is the stabilisation choice (protect water/people vs chase the
   standard; cost either way in world state, no branch).
8. **Gods pay costs, not notices.** Sylune's help follows a
   protection choice that costs Elyra something (Ch.5); Bramok's
   respect lands as a guild/dragon-terms consequence at the Ch.10
   pass; Lirien keeps a memory Elyra asks her not to keep, or the
   reverse (Ch.8, staging slot); Seraphine's protection is finite
   in Ch.10–11 (a light that fails / a page that cannot be removed
   twice) with form/motive still [U]; Thalor wrongness traces in
   Ch.8–10 weather/rifts; Morvain's philosophy is encountered in a
   sealed preserved place on the Ch.6–7 road before his chapter.
   One ordinary artificial person with a household detail appears
   in Ch.4 or Ch.6 within existing cast scope (one-scene), so
   Jun/Sol rhyme with a seen life. Ashkar timing is caused
   (Morvain's death + pass reopening + Ember resonance in reach),
   endangerment is geography/people refusing to leave homes, terms
   carry a stated price/constraint binding into Ch.11–12, and an
   earlier hunt-sign trace shows Ashkar driving corruption off a
   village — his protective belief evidenced, not described.
9. **Finale logistics closed.** Absorption channel threat is
   corruption itself surging toward the anchorless core (entity
   already pushed back; no direction needed). Sanctuary-anchor
   ledger: main-path cleansed sanctuary guaranteed each arc;
   optional cleansing lowers mechanical load only, never story
   outcome. Epilogue home is stated: Garden Rows memorial garden
   is the chosen home; Briarford grave stays tended by Alba and is
   visited, not duplicated; elapsed time and who travelled (Alba,
   Selene) are staged, no cast parade. Aevon exposition splits
   across the corpse approach (fragments confirming nothing early)
   and the spoken reveal, with Ch.11's already-made choice recalled.
10. **Formula breaks + quest contradiction fixed.** Pattern breaks
    at least twice: a table Elyra is not welcome at after Morvain
    (Ch.7–8 road), a meal cooked for someone who does not come,
    one blame myth kind to her and harder to refuse. Alba traces
    Ch.4–8 (recipe note / meal-token / unanswered letter); one body
    beat per arc (rest chosen, damage named, cold felt) so Ch.12
    cost is measured against a lived body; Ashwing optional window
    opens after the Ch.9 church climax, outcome acknowledged both
    ways, no revenge-is-good framing. `sq_east_cold_forge` opens
    Ch.10 only (registry `flag_ashkar_dead` wins over the outline's
    Ch.6 window); `sq_east_terms_high_gate` is the terms' witness/
    errand layer and never duplicates or gates Kaizhar's main terms.
    No new quest starts in Ch.8 after Tidebound or Ch.11 after
    Vexara's offer.
