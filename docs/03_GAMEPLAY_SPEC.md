# Eclipsia — Gameplay Specification

**Eclipsia** (formerly **Ruinlight**) is a story action RPG built around fluid melee crystal-shard combat, hit-to-analyze enemy learning, and sanctuary-based exploration.

> **Canon import (2026-12-26):** imported from
> `~/workspace/ruinlight-design/gdd-canon.md` (§§3–6, 16–18, 22–24) plus
> Neonyne's later decisions. Labels: **Confirmed** = canon / Neonyne
> decision; **Working-canon proposal** = §22 user-authorised content,
> revisable, not original Q answers; **Unresolved** = do not invent.
> `gdd-canon.md` wins on any conflict. Full-game scope; the demo is the
> small Western slice at the end of this doc.

## Current production reality

- **Engine/platform:** Unity + C#, targeting POCO Android (POCO X6 Pro 5G) with touch controls and keyboard support. Both input routes feed the same semantic actions; neither is a lesser control scheme.
- **Camera/movement:** isometric dimetric camera with free isometric movement for now, across exploration, traversal, combat, dungeons, sanctuaries, bosses, story, and dialogue. A side camera is parked as a possible later authored option, outside current first-area/demo scope; do not design or implement side-camera segments, transitions, or profile art for current phases.
- **Performance target:** 120 FPS rendering with a fixed 60 Hz combat simulation. Presentation interpolates between simulation states; input is timestamped and buffered, then consumed on the next simulation tick. The simulation alone decides hits, cooldowns, AI, gauges, and telegraph timers.
- **Current gate:** Gate 1A, the Dawnbrand first slice — Chapter 1, *Ashes of the West*, in the Western Awakening Battlefield, introducing Elyra, Nia, and Maren, unlocking Dawnbrand Arc, and ending in the corrupted battlefield remnant boss. Judged as **1A-Greybox** (playable proof, placeholder allowed if labelled) then **1A-Production** (production art/audio, POCO verdict); C1 passes only at 1A-Production (doc 06).
- **Assets/UI/audio:** placeholder art/audio is allowed only in 1A-Greybox, labelled and inventoried; 1A-Production uses production assets/UI/audio and ships no placeholder. Current state: doc 06 STATE digest.
- **Development/release:** development is agents-only, with Neonyne directing, deciding, and playtesting. Publishing requires Neonyne's explicit go. **Building is stopped (Neonyne, 2026-12-26) until Neonyne says to resume** — this spec is planning reference while stopped.

## Core combat loop

Observe enemy behaviour → attack and analyze → identify weaknesses/resistances → use fixed-element skills and skill sequences → dodge/counter → exploit combo windows → earn ultimate gauge → manage crystal repair separately.

Combat is melee-first: Elyra's floating crystal shards are her weapon, skills extend her reach and reshape the shards, and soft auto-aim assists target selection without hard lock-on.

## Player systems

### Movement and aiming

- **Free isometric movement** in the dimetric play space: Elyra moves continuously in the direction of input, in exploration and combat alike. Facing follows movement/aim; there is no grid-locked or tile-step movement.
- **Dash:** a short, committed burst of movement with i-frames, usable to evade telegraphed attacks and reposition. Dash direction follows current input direction, falling back to facing/aim direction when no movement input is held. Dash cancels basic-attack recovery; commitment elsewhere is what gives attacks weight.
- **Soft auto-aim:** attacks prefer a valid enemy inside a forward aim cone (scoring angle, distance, and threat — e.g. an enemy attacking Elyra first), snap facing at attack startup, and may step Elyra in toward the target within reach. There is no hard lock-on; with no valid target, Elyra attacks in her facing/input direction. Aim-assist strength may be a player setting; it changes cone/lunge, never damage.
- **Input:** touch (virtual joystick and buttons) and keyboard both drive the same actions — move, basic attack, dash, three skills, ultimate, Form (switch crystal form, §27; hidden until Ch.2), interact. Input is buffered so presses during recovery/hitstop are honoured on the next 60 Hz tick rather than dropped.

### Crystal weapon

**Confirmed (gdd §27, Neonyne 2026-12-26 — supersedes "never manual weapon switching").** Floating white crystal shards are integrated into Elyra's body — not equipment. They **assemble into a weapon form**: **Dual Blades** (Radiance, Ch.1), **Sword** (Ember, Ch.2), **Scythe** (Void, Ch.4) — visually made of shard segments, telekinetically controlled, melee first. **Form = playstyle + element identity:** each form has its own element-neutral basic chain, **3 skills** (all of the form's element) and **1 ultimate that enhances that form** (all ults Ch.8). Tap **Form** to cycle unlocked forms: morph **0.35 s (21 ticks)**, cancels basic recovery only, never cancels skill startup, no i-frames, **1.0 s switch cooldown**. Cooldowns are per skill and **persist/tick across forms**; ult gauge is shared; **ultimate locks the form** for its 12 s. No manual element swap, no conventional weapon/armor gear, no guard/parry/lock-on/stamina. Full design: `~/workspace/ruinlight-design/crystal-forms/DESIGN.md`. **Placeholder art only for forms** (Neonyne); Gate 1A-Greybox = Dual Blades + Dawnbrand only.

**Crystal damage/repair (Confirmed):** the system begins damaged and partly locked (Chapter 1). Crystals repair/regenerate by consuming the dedicated crystal-repair energy (separate resource, below). Severe damage shows visible mechanical/body damage; at critical health Elyra becomes more aggressive and desperate. Ultimate end-state body damage is repaired the same way.

### Skills

**Confirmed loadout (gdd §27):** HUD shows basic, dash, **3 skill buttons + 1 ultimate button** (current form's kit) plus the **Form button** — no fourth skill button. A form unlock grants its basic chain + Skill 1; Skill 2/3 unlock by crystal upgrade / skill-tree milestones in the same arc. Dawnbrand/Cinder/Umbral keep names, elements, cooldowns and numbers as Skill 1 of their form.

| Form (unlock) | Basic chain (element-neutral) | S1 | S2 | S3 | Ultimate (Ch.8) |
|---|---|---|---|---|---|
| **Dual Blades**, Radiance (Ch.1, Dawnbrand resonance) | 4 hits/0.92 s, 60/60/70/120% AP, step-in | **Dawnbrand Arc** 2×110%, CD 5 s | **Twinfall Cross** 3×80%, CD 7 s, dash-through 3.2u, no i-frames | **Radiant Waltz** 5×55%, CD 10 s, blade orbit 1.6u | **Twin Seraphim**: 400% burst; phantom blades mirror basics 40% AP, dash CD halved |
| **Sword**, Ember (Ch.2, Cinder protection choice) | 3 hits/1.16 s, 90/100/140% AP, wide arcs | **Cinder Halo** 160%, CD 8 s, burn/knockback/shield | **Emberfall Cleave** 220%, CD 9 s, cone + burning line | **Forgeheart Aegis** 120%, CD 12 s, shield dome, bursts | **Cinder Sovereign**: 400% burst; arcs leave burning ground, shields +50% |
| **Scythe**, Void (Ch.4, Umbral beat) | 3 hits/1.45 s, 110/120/170% AP, 200° arcs | **Umbral Lance** 300%, CD 12 s, pierce + mark | **Reaper's Toll** 180%, CD 9 s, 360° sweep, mark payoff | **Grave Orbit** 4×45%, CD 11 s, orbiting blade | **Pale Harvest**: 400% burst marks all; marked deaths explode/spread mark |

Ultimates are **Eclipse Requiem** variants (Eclipse): 400% burst, then 12 s enhanced (+35% damage, 2× cooldown speed, shard wings, form locked), unlocking through the major memory in **Chapter 8** (Tidebound Recall, then Eclipse Requiem climax, Aurelith fragment, purpose partial, creator withheld — gdd §22.6/§24.3). Ultimate upgrades (Confirmed categories): duration, damage/effectiveness, reduced body damage. Self-damage rule below. Balance: form DPS parity ±10%/60 s; no form mandatory; weakness ×1.35 / resistance ×0.65, nothing immune.

Optional-boss or memory rewards may add combo finishers, passives, or form modifiers — never extra skill slots, and never a way to change a skill's element.

### Major abilities

Unlock chapters (gdd §22.6/§23–§24; elements built in by Aevon and
locked — relic/remnant/memory/sanctuary is the key, not the source, never
a god granting power; each unlock resonates and that god notices:
Dawnbrand→Seraphine, Cinder→Ashkar, Umbral→Vexara, Aegis→Sylune,
Stoneheart→Bramok, Stormstep→Thalor, Frostveil/all notice Morvain's
death, Tidebound→Lirien, Eclipse→all+entity):

- **Corruption Severance (Ch.3)** — severs slow, anchored corruption in
  places/objects/remnants only, channelled over time at crystal cost;
  shown in play Ch.3 on the corrupted sanctuary pool before Nia's death.
  **Hard limit (gdd §24.2):** it cannot purge fast corruption inside a
  living body — attempting it on a lethal wound would sever living
  tissue with it — and never reverses full corruption. This limit, plus
  capped output (Cinder Halo Ch.2 succeeds as a brief, local,
  anticipated shield but cannot be sustained at dragon-like scale
  Ch.3), is why Nia cannot be saved; do not implement Severance as a
  heal/cleanse for living bodies.
- **Aegis Bloom (Verdance, Ch.5, Sylune)** — protective bloom/shield for Elyra and allies; perfect play restores repair energy.
- **Stoneheart Guard (Stone, Ch.6)** — no-parry modifier: crystal shield absorbs one hit and staggers attacker, opening combo window (no parry verb/timing).
- **Stormstep (Storm, Ch.6, Thalor's trial)** — dash-strike, extra dash charge, Storm echo; Thalor's opportunistic help aiming Elyra at the entity is the opening corruption later uses (Ch.11).
- **Frostveil (Frost, Ch.7)** — no-parry modifier: dash leaves Frost echo that slows/freezes attackers (no perfect-dodge verb).
- **Tidebound Recall (Tide, Ch.8)** — shard recall through enemies; a clean combo partially refunds the last skill's cooldown.

These are combo-route/major-ability additions, not extra skill slots or form skills (gdd §27).

### Combos, skill trees, memories

- **Combos (Confirmed):** skills are used flexibly; certain sequences trigger special attacks — not every combination connects. The skill tree displays combo connections; players learn via experimentation, visual cues, tutorials, and combat challenges. Working-canon examples: Dawnbrand → Umbral Lance = marked-target finisher; Cinder Halo → Dawnbrand = burning arc.
- **Skill trees (Confirmed):** three categories — **Offensive, Defensive, Mobility** — combining linear upgrades with optional branching paths. **Resets only at sanctuaries.** No node changes a skill's element, adds a slot, or gates core verbs.
- **Memories (Confirmed):** ~5–7 major abilities total. Major memories permanently unlock combat abilities and reveal past/purpose/divine connection/original weapon form; smaller memories reveal lore/personality/history. Sources: major boss fights, divine ruins, relics, story events. Divine elements are obtained by defeating divine remnants, finding relics, and recovering god/domain memories; Elyra eventually uses elements associated with gods of both Protector and Purist philosophies — obtaining an element is not allegiance, and neither label is a unified bloc (Q29; gods scattered, below).

## Three separate resource systems

1. **Skill cooldowns:** an independent timer per normal skill; no shared pool.
2. **Crystal repair energy:** repairs/regenerates the crystal system.
3. **Ultimate gauge:** fills through consecutive attacks without taking damage, combos/chains, clean dodges, and counters.

**Do not merge these systems** in data, UI, save format, or balance. Ultimate self-damage is modest, tunable, and non-punishing, and it must **never kill Elyra or reduce her below 1 HP**.

### Framework V2 mechanics decisions (applied 2026-12-26)

Source: `~/workspace/ruinlight-design/mechanics-plan/PROPOSAL.md` §11
recommended decisions, applied to gdd-canon §§3.3/4.3/4.5/5.7/6.1.
Working mechanics canon; numbers are tuning data for playtest.

1. **Repair-energy healing converter:** hold repair 0.9 s, spend 25
   repair energy → +18% HP +40 crystal integrity. Energy from kills,
   elites, clean dodges, combo routes, Aegis Bloom. Sanctuary rest =
   full heal/repair. HP / integrity / repair energy / ult gauge /
   cooldowns stay separate pools.
2. **Basic shards are element-neutral** (not Radiance); weakness play
   belongs to the fixed-element skills/major abilities. Weak ×1.35 /
   neutral ×1.0 / resist ×0.65, never immunity. Analysis 3 suspected /
   8 confirmed / 15 exact hits.
3. **Level cap 50**, finale ~39 story pace (42–46 completionist);
   expected chapter-end levels 6,9,12,15,18,21,24,27,30,33,36,39;
   story ≈40% of XP, farming never required. Materials only (Shards /
   Resonant Cores / Divine Filaments-never-required); Integrity I–V,
   Form 1–3 per skill, Ultimate 1–3; CDR cap 35%.
4. **Difficulty presets — STILL OPEN (2026-12-26, mechanics §11.4):**
   Story/Standard/Relentless as slider bundles is the working proposal
   only; it needs Neonyne approval, is **not applied and not canon**,
   and must not be built as decided. Proposed principles if approved:
   assists never lock story/rewards; no hidden rubber-banding.
   Decision note: doc 07 / `DECISIONS_NEEDED.md` (difficulty).
5. **Death penalty: time/position only** — no XP/material loss, ult
   gauge 0, dungeon run lost, collected rewards/analysis kept.
6. **Free respec at sanctuaries; crystal ranks permanent.**
7. Scope counts (21 sanctuaries, 12 dungeon entrances, 10 optional
   bosses) remain proposal scope, trimmable at gates — not locked.
8. **Ultimate Ch.8** (old Ch.9 table fixed in gdd); clean dodge =
   gauge only, no slow-mo/parry/lock-on; interrupt points, not poise.

### Enemies: roles, telegraphs, tokens (gdd §5.7)

Roles = distinct answers (swarm, front-line, rusher, kiter, caster,
shield, bruiser, support, summoner, sniper; elite = modifier), composed
by threat budget (standard pack 8–12 pts, peak 14–18; ≤6 live, ≤2
same-answer, ≤1 support-or-summoner). Every damaging attack telegraphed
(pose+shape+colour+sound, never colour alone), floor 27 ticks/0.45 s,
big hits 39–60 ticks, ≤3 simultaneous telegraphs, never shortened.
Attack tokens 1 (Ch.1) / 2 (standard) / 3 (late). AI Idle→Alert→Combat→
Search→Return, leash 16 u, sanctuary no-aggro, reset restores regular
enemies only (never boss/reward), chip exploits closed. Implementation:
`Assets/Gameplay/Enemies/` in `~/workspace/Eclipsia` (Framework V2
ticket C).

## Elements

Radiance, Verdance, Tide, Stone, Ember, Storm, Frost, Void. Each skill's element is fixed and cannot be changed through equipment, upgrades, skill trees, or any manual swap. **Corruption is not an element** — it is an outside influence that predates the Divine War — and **Void is distinct from corruption** in lore, visuals, and mechanics. **Full corruption is irreversible**; partial corruption can only be slowed/stabilised/severed at cost (Maren's permanent corrupted arm/hand + lost healing magic), and Corruption Severance (Ch.3) works only on slow/anchored corruption in places/objects/remnants, channelled at crystal cost — never on fast corruption in a living body/lethal wound, and never restores a fully corrupted being (gdd §23.4/§24.2). Corruption cannot create/resurrect a person (mimicry is always wrong: Nia voice Ch.8 ending beat, shape Ch.10, Aevon-mimic Ch.12, all refused).

## Enemy analysis and bestiary (Q186–Q191, Confirmed)

Enemies have elemental weaknesses, resistances, and defensive patterns that encourage specific elemental choices and combo routes. Weaknesses are **not** revealed automatically.

- **Q186 hit-to-analyze:** attacking an enemy automatically analyzes it and gradually reveals weaknesses/resistances (suspected → confirmed → exact as hits accumulate). No separate scan button.
- **Q187:** fully analyzed enemies have weaknesses highlighted directly on them; weaknesses/resistances are permanently recorded in the bestiary.
- **Q188: bestiary accessible outside combat only** — must not open or be consultable during combat.
- **Q189:** each entry contains elemental weaknesses, resistances, and basic stats.
- **Q190 (clarified 2026-12-25):** locations shown as **region + named spawn areas + spawn conditions** (dungeon depth band, corruption state, story phase) — never misleading fixed pinpoint points implying guaranteed spawns, especially for rares.
- **Q191: no defeat counts** — no kill counters in bestiary, UI, or save data.

## Rare variants (Q192–Q200, Confirmed)

- **Q192/Q193/Q194:** different appearance, stronger stats, randomly replace normal regional enemies at ~**5%** chance.
- **Q195:** more XP and better ordinary upgrade materials.
- **Q196 (clarified):** visual difference **subtle but readable** at phone/combat size — distinct glow and/or colour shift with shape/glow redundancy, never colour alone.
- **Q197:** identified by appearance only. **No icon, marker, nameplate change, outline, or sound sting.**
- **Q198/Q199:** in dungeons only on deeper levels; stronger as depth increases. Dungeon-specific spawn chance **Unresolved** (not separately established).
- **Q200 (decided yes, 2026-12-25):** rare variants can **rarely drop unique materials** found nowhere else. Never a progression farm gate — no step may require grinding rares. Bosses are never rare variants.

## Progression and scaling

- Traditional character levels, **cap 50** (finale ~39; see Framework V2 mechanics decisions above). Attributes: Health, Attack Power, Energy, Mobility.
- XP from combat, exploration, quests, and dungeon completion.
- **Everything scales:** enemies display levels and scale with Elyra within regional min/max bands, and all bosses scale, including optional bosses. Difficulty comes from level offset, mechanics, phases, environmental hazards, and clear warnings — not from out-levelling content into irrelevance or from unscaled walls.
- Three skill-tree categories: Offensive, Defensive, Mobility. Linear upgrades plus optional branches. Reset only at sanctuaries. No tree node may change a skill's element, add a skill slot, or gate mandatory core verbs (move, dash, repair, ultimate access).
- Major memories can unlock abilities; smaller memories primarily reveal lore/personality.
- Rewards are crystal upgrades, materials, memories, abilities, map fragments, and sanctuary restoration — not conventional gear.

## World exploration, sanctuaries, bosses, dungeons, and death

- **Confirmed:** five regions unlock gradually through the authored story; physical travel via connected roads/routes plus sanctuary fast travel; illustrated map reveals via fragments, NPC/explorer information, and landmarks. Species populations are mixed; no region is any species' exclusive territory.
- **Route/gating (12-chapter working outline, finale Ch.12; gdd §22.6/§24.8):** West Ch.1–3 → South Ch.4–5 → East Ch.6 → North Ch.7 → Inland Sea shore Ch.8 → West grave + church lands Ch.9 (church lands lie on the old exodus road between North and East) → East return Ch.10 → Center Ch.11–12. Macro order West → South → East → North → Center; Ch.9–10 are a return leg through unlocked lands. The East high pass is closed to a god-killer after Morvain (Ch.7) until Kaizhar's dragon terms reopen it (Ch.10): gating must be visible, explained, and reopened by story — never an invisible wall. Side quests: **2 per region (10 total)**, rewards crystal/knowledge/access/world only, no gear/branch endings.
- **The Exodus ring (core Confirmed, Neonyne, 2026-12-26; small details delegated — full canon in docs 00/01/02, settled record in doc 07):** the mortal races once lived together in the Center around Threnos; after Aevon's sacrifice they fled outward and built capitals in a ring — West **Aldenmere** (humans, now corruption-ruined, no king), South **Kharum Gathering** (beastfolk seasonal gathering, **no permanent capital**), East **Karadun Forge-City** (dwarves; dragons on hidden peaks above, negotiated with, not ruled), North **Lirathen Archive-City** (elves), Center **Threnos** (ruined, never rebuilt or claimed) — then warred over land, resources, blame, and the gods. Elyra's route around the ring and back to its origin (chapter route/gating above) is travelling that flight in reverse. Four old shared spoke roads from Threnos plus a ring road are settled in outline; broken bridges, corrupted stretches, tolls, and guarded waystations are authored traversal/story gates, while exact map positions and route layouts remain open — do not invent them as canon.
- **Concentrations are settlement patterns, never homelands:** West humans / South beastfolk / East dwarves / North elves / Center mixed are where the largest Exodus groups settled. Minorities and mixed families are rooted in every region, so NPC composition, enemy/bestiary spawn areas, and settlement populations must never encode a region as one species' territory or a species' first encounter as its homeland (dragons' hidden Eastern mountain concentration is the confirmed exception). Artificial beings are the distinct later case — built by ancient humans (Story Q27), free people with families everywhere, not an original Threnos race and not Elyra's siblings/predecessors.
- **Blame myths are believed, never true, and never mechanics:** each people carries a myth that another fled first, served the Purists, abandoned Aevon, or woke the corruption. Myths may drive dialogue, suspicion, and present-day conflict (Corvin's loyalists exploit them), but corruption predates the Divine War and no mortal race caused it — never encode a myth as a species trait, stat, weakness, or bestiary fact, and no character must believe their own people's myth.
- **Gods scattered (Neonyne, 2026-12-26):** the eight lesser gods once worked under Aevon in one divine order centred on Threnos; after Aevon's sacrifice no successor held them together and they went their separate ways into regions, peoples, and philosophies. Protector/Purist are post-Aevon philosophies, not unified blocs or chains of command — there is no faction-wide reputation, hostility, or unlock state; each god's stance toward Elyra is individual (Q29/Q31/Q32), and a god's association with a region/species is never exclusive ownership. Exact duties under Aevon, departure order/timing, and whether any tried to succeed Aevon remain open.
- **Visible regional change:** regions are not static — cleansing and god deaths change them in play (cleansed springs/grass; North thaw + church hunt orders harden + elves split gratitude/fear after Morvain Ch.7; forges/hearths colder and fear after Ashkar Ch.10; region table in docs 00/02/07). Sanctuaries cleansed permanently are local anchors lowering the Ch.12 absorption load (§24.11). The ending return to Threnos is a memorial and garden with mixed families in the ruins and roads/bridges repaired — never a restored empire or a single race claiming the Center.

### Sanctuaries (Confirmed)

Sanctuaries sit on the old Exodus roads: the church grew from the sanctuary- and waystation-keepers who held roads, bridges, and sanctuaries as neutral ground and mediated between the ring capitals, and its pantheon worship of all gods preserves the shared Threnos memory — it does not mean the gods still act as one. The church's present protect/hunt/use split over Elyra (Q30) mirrors the gods' own fragmentation and betrays that neutral-keeper role; sanctuary services below are unaffected by which church faction is locally ascendant unless a story event explicitly threatens the sanctuary.

- Services: healing, crystal repair, saving, skill management, **skill-tree resets (only here)**, fast travel between discovered sanctuaries.
- Some sanctuaries are **corrupted and must be cleansed**; cleansing permanently restores the safe zone and all functions. Story events can threaten sanctuaries.
- Resting respawns regular enemies; **defeated bosses never respawn**.
- **Anti-farm respawn rules (2026-12-25, values are data):** no respawn inside the safe radius, in sight, or on the player; re-resting only re-triggers after minimum time and/or leaving the radius + travelling a minimum distance; nearby spawn points stay clear until the player leaves; rare rolls happen at spawn generation under the same gating, not per rest press — no instant rare re-rolling.

### Bosses (Confirmed)

- **Main bosses:** central to the fixed story, distinct combat patterns, can reveal major memories/abilities. Chapter 1 boss is the corrupted battlefield remnant; exact appearance/mechanics/attacks **Unresolved** (production sprite exists; do not lock mechanics from it).
- **Optional bosses:** hidden in world and dungeons, encounterable early, environmental warnings signal danger, **scale like everything else** (level offset/mechanics/environment = danger). Rewards: unique crystal abilities (combo finishers/variants, never a 4th button) and rare upgrade materials. Some require specific elements, combo strategies, or pattern knowledge.
- **God encounters are individual, never bloc fights (Q29/Q33/Q34; placement gdd §23.3):** exactly three lesser gods die + Aevon's corpse in the Ch.12 finale; no invented gods. **Morvain** (Frost), corrupted #1, North Ch.7 Frozen Archive — seal stance played uncorrupted first, corruption exploits preservation-gone-wrong; kill is mercy, thaw + world reaction follow. **Ashkar** (Ember), the one normal god, East return Ch.10 Dragon's Terms — South Ch.5 keeps only his remnant/hunt-sign; he challenges Elyra openly at the high gate/Emberstep outskirts, refuses stand-down, people are endangered by fight heat/corruption drawn (not a chosen massacre), she kills him defending them; forges/hearths colder, fear, Ember warmth/protection lost. **Thalor** (Storm), corrupted #2, Center Ch.11 storm-rift gate — Ch.6 opportunistic help is the opening corruption uses. Seraphine, Sylune, Lirien, Bramok, Vexara survive (corrupting Vexara would blur Void ≠ corruption); corruption exploits a stance, never creates/excuses it. No god fight may trigger Protector/Purist-wide hostility or alliance, and Seraphine's protection stays secret (sanctuary-light clues; recognised by Elyra alone Ch.9, §24.6; form/motive open, Q31).
- **Finale verbs (Ch.12, gdd §24.11–12):** refuse Aevon-mimic in gameplay → Aevon reveals creator/motive → player performs kill/free (sustained input at the core) → absorb corruption as defended channel (cost: crystals crack/dark, core scar, dulled senses, trembling hands, need for food/rest) → lose powers permanently. Epilogue: she stays (memorial garden/shared table); no travelling-alone/journey-begins ending, no post-credits.

### Optional dungeons (Confirmed)

- Procedurally generated from **handcrafted rooms in randomized arrangements** — never fully random geometry. Room pools, connectors, depth bands, rare threshold, per-depth scaling/rewards are validated dungeon-profile data (completable, deepest boss reachable, no soft-locks, seed-reproducible).
- Difficulty, enemy strength, and rewards increase with depth; final boss guards the deepest reward room. Unique and rare recurring dungeon bosses drop crystal upgrades/rare materials — **no conventional weapons/armor**.
- Rare variants deeper levels only, stronger with depth (Q198/Q199).

### Death (Confirmed, 2026-12-25; presentation decided 2026-12-26)

**Death always returns Elyra to the last sanctuary** — open world and dungeons alike. Dungeon progress (rooms/depth/run state) is lost; **story, crystal (unlocks/upgrades/abilities), and bestiary/analysis progress are kept**; defeated bosses stay defeated. Retry must be fast, no long unskippable sequence. **Gameplay only (Neonyne, 2026-12-26): no in-story explanation; dialogue/cutscenes/characters/UI story text must not reference respawning or death-return.** Sanctuary heal/repair/save/rest presentation remains in-world.

## Accessibility checklist (review target, not a claim of implementation)

Check each item on the POCO at phone size before calling a surface done.
This is a checklist to design and test against; it does not claim every
option already exists. **Which options ship in the demo and what their
defaults are is an open decision** — see `07_DECISIONS_NEEDED.md` item 9
(audio/accessibility defaults). Do not silently pick defaults that change
game feel (e.g. shake, flash, aim assist) without that decision.

- **Remappable inputs:** keyboard bindings remappable; touch button
  layout adjustable (including the left-handed mirror) without shrinking
  targets below usable size or covering telegraphs; both routes keep
  driving the same semantic actions.
- **Hold vs toggle:** where an action is held (interact and any future
  held input), offer hold/toggle choice where it does not break combat
  timing; no required rapid repeated presses for core verbs.
- **Scalable UI and text:** HUD, dialogue, and menu text scale over a
  usable range and stay inside the safe area / clear of the punch-hole at
  every scale; dialogue remains readable at phone size in bright light.
- **Subtitles with speaker IDs:** all voiced/story audio subtitled with
  the speaker identified (name, not colour alone); subtitle timing follows
  the line, and skipping is always available.
- **Reduced shake/flashes:** settings to reduce screen shake, hit flashes,
  and VFX intensity; reduced settings must not remove telegraph
  information, only its intensity.
- **Visual alternatives to audio cues:** every gameplay-relevant sound
  (telegraphs, off-screen threats, unlock/success/failure feedback) has a
  visual counterpart — shape, icon, motion, or text — so nothing is
  audio-only.
- **Text contrast ≥4.5:1** (Adapted in original wording from `gamedev-skills-review/repo` commit `2edd54a` (Apache-2.0): `input-systems`
  accessibility review): dialogue, HUD labels, menus, bestiary, and
  tutorial text meet at least a 4.5:1 contrast ratio against their
  actual background (panel, battlefield, white/light presentation) at
  every UI/text scale — measured on the shipped colours, not eyeballed.
  Large display text (title/logo) is exempt from the ratio but must
  still pass the readability checks below. If a panel colour cannot
  reach 4.5:1 with the locked palette, change the panel/backing, not
  the text size alone.
- **Contrast, never colour alone:** elements, telegraphs, status, and
  rare-variant differences are distinguishable by shape/icon/pattern/
  motion as well as colour (rare variants already require shape/glow
  redundancy, Q196); text/background contrast holds on white/light and
  battlefield backgrounds.
- **Aim and feedback support:** soft auto-aim strength adjustable within
  its design bounds (cone/lunge only, never damage); damage numbers and
  VFX density toggleable if shipped. Difficulty/support options beyond
  this are only added if Neonyne approves them as design, not assumed.

## First playable slice scope (Dawnbrand first slice)

The current gate (Gate 1A) is the Chapter 1 *Ashes of the West* opening in the Western Awakening Battlefield, built in Unity + C#. It is judged in two sub-gates: **1A-Greybox** must demonstrate the following end to end in placeholder form (labelled, inventoried), and **1A-Production** must then demonstrate the same slice with production art/UI/audio, no placeholder shipped, judged on the POCO:

- Elyra's awakening and free isometric movement, dash, soft auto-aim, and melee crystal-shard combat on touch and keyboard.
- One small battlefield exploration space with Nia and Maren introduced.
- One sanctuary, including the death-returns-to-last-sanctuary loop.
- Enemy encounters with hit-to-analyze learning and the outside-combat-only bestiary.
- **Dawnbrand Arc** unlock and use — trigger is sanctuary/relic/remnant resonance (Neonyne, 2026-12-26), not protecting Nia; Cinder Halo (Ch.2) is the first protection choice. Exact staging/tutorial open.
- One corrupted battlefield remnant boss.
- Exodus/gods scope guardrail: the slice stays bounded to the Western battlefield — do not build Aldenmere or the ring, do not dump Exodus history early, and placeholder dialogue must not confirm Elyra's creator or Aevon's trapped consciousness (finale-only reveals) or imply the West is an original, humans-only homeland.
- The three resource systems kept separate, with ultimate self-damage never taking Elyra below 1 HP (verified wherever the ultimate is testable).

Do not implement the whole 12-chapter game (finale Ch.12) in the first slice. Passing 1A-Greybox authorises production art/audio fitted to the proven layout only; do not expand content scale before 1A-Production is judged in play on the POCO target at 120 FPS render / 60 Hz simulation. Publishing any build requires Neonyne's explicit go.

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
