# Eclipsia — Game Plan

**Game name (Neonyne, 2026-12-26): Eclipsia** (formerly Ruinlight). Folder paths remain unchanged; skill slug renamed to `eclipsia_game_dev` 2026-12-26; repo renamed to `iNeonyne/Eclipsia` on 2026-12-26 (old `iNeonyne/Ruinlight` URL redirects; public, release v0.1.0 carried over); story canon is unchanged.

Status: **demo build authorised 2026-12-25. Goal: playable small Western demo slice of the full-game GDD, local build only; no publish/APK in chat.**
Date: 2026-12-25
Engine: **Unity + C#** (Neonyne reversed the same-day Godot switch on
2026-12-26 after Reddit Unity-vs-Godot research: “Lets stay with unity”),
Android first, POCO X6 Pro 5G target, landscape. Production project:
`~/workspace/ruinlight-demo`. Godot 4.8/fork research
(`research/godot-fork-choice.md`) and `~/workspace/ruinlight-godot` are
stopped/reference/reusable-assets only; Gate 1A uses production assets
from `~/workspace/ruinlight-godot/assets_final/{elyra,environment,supporting}`,
not placeholder art. Publishing requires Neonyne's explicit go.
**Agents-only development (Neonyne, 2026-12-26):** agents do all
development work — code, scenes, art/assets, builds, tests, screenshots,
docs, and release preparation. Neonyne directs, decides, playtests, and
gives publish go/no-go only. Do not ask Neonyne to perform manual editor,
coding, asset, build, or debugging steps; bring decisions, playable
builds/screenshots, evidence, and blockers that truly need their choice,
account approval, device playtest, or publish permission.
**First-area update (2026-12-26, supersedes conflicting text below):
Phase 1A first-area slice is the current gate** — playable Western Awakening
Battlefield opening of Chapter 1, **Ashes of the West** (Elyra awakens;
**Nia** + **Maren Holt**; first sanctuary; damaged/locked crystal system;
**Dawnbrand Arc** unlock; **corrupted battlefield remnant** boss) before
content scale. **Elyra** replaces the earlier working name Mira (original
**Aurelith**). Camera decided: **isometric dimetric for now** (side
camera parked as a future option only — do not design/implement side
segments in the first area/demo, no current tickets; framework.md
§9.1a). Pixel scale decided:
hero **48×72 px in a 96×128 px cell**, **one PPU game-wide (48 PPU)**,
**foot-centre pivot**. Per-character consistency is a hard rule. Corruption
is not an element and stays visually distinct from Elyra's red/coral core.
Performance: **120 FPS render + 60 Hz combat simulation**. Exact layout,
sanctuary appearance, boss design, unlock presentation, and
weather/time/final palette remain open; all other open decisions are
preserved in gdd-canon.md §19 / roadmap.md. Approved first-area style reference (locked 2026-12-26): `~/workspace/ruinlight-design/first-area-style-reference.webp` (copy of `~/workspace/imagine_media/media-generation-edit-the-first-image-into-much-0-63e57068-e9ec-41e5-8704-5fd090b5a4ec.webp`) — warm cracked stone battlefield, white marble ruins/columns with vines, golden sanctuary shrine, navy banners with red cross, helmets/shields/swords among the remains, green reclaiming grass, and purple corruption pools kept visually distinct (not an element, never Elyra's red/coral core); Elyra in black/purple/gold with red/purple floating shards. Implement consistently to this reference; per-character consistency still governs.
Previous project Botobia is scrapped; only proven infrastructure
lessons carry over where they still apply (GitHub delta-patch
updater thinking, screenshot QA, Sculta-first modelling). Historical
Unity builds are evidence of prior work only; Gate 1A still needs a new
Unity first-area build and POCO verdict.

> **CANON UPDATE 2026-12-25 (consolidated + decisions):** [gdd-canon.md](gdd-canon.md) — *Game Design Document — Consolidated Agent Handoff*, covering **GDD Q1–Q200 (Q200 decided yes: rare variants can drop unique materials rarely) + World Q1–Q50 (World Q49 assistant-proposed, not user-selected)** — is the source of truth and **describes the full game; the demo/small build remains a small Western slice**. It supersedes this plan wherever they conflict; older text below is pre-canon demo history, not current direction. **Working-canon proposals (user-authorised 2026-12-25, gdd-canon §22):** title **Eclipsia** (formerly Ruinlight); Elyra (decided 2026-12-26, replacing Mira; original name Aurelith), girl Nia, healer Maren Holt, Supreme God Aevon (not her confirmed creator); 8 gods/domains/factions; 8 elements; skills Dawnbrand Arc (Radiance) / Cinder Halo (Ember) / Umbral Lance (Void) + ultimate Eclipse Requiem; six major abilities; 15-chapter beat outline. Proposals, not original Q answers; Neonyne may revise. Do not invent answers to still-undecided items (gdd-canon §19), and do not treat assistant-proposed ideas (§20) as canon.
>
> Canon in brief: dark-fantasy action RPG, beautiful corrupted world, fixed authored 15-chapter story (3 arcs), open-world exploration + optional bosses + procedural optional dungeons (handcrafted rooms, randomized arrangement). Android protagonist of unknown origin/creator, originally made to kill the Supreme God (Supreme God is NOT confirmed as creator), wakes nameless on ancient battlefield, named by a young girl who dies early sacrificing herself; keeps that name. Appearance from locked image: short white/silver bob, red eyes and red/coral core, black/purple/gold robot gothic armour-cloth with segmented panels and exposed mechanical joints, a gold halo/crescent-like ornament (halo arc merging with the crescent motif), cape/cloth panels where they stay readable at sprite size, and floating crystal shards. Floating crystal shards are part of her body, split/recombine and auto-transform by skill (swords/spears/bows/shields etc.); no manual weapon switching, no conventional weapon/armor gear. **3 normal skills + 1 ultimate**, each skill fixed element (cannot equip/change element), individual cooldowns, separate crystal-repair energy, separate ultimate gauge (no-damage chains, combos, perfect dodges/counters) and ultimate transformation with post-use body damage/repair. Skill unlocks at fixed story points, ultimate via major memory, 5–7 major abilities via memories; skill trees Offensive/Defensive/Mobility, resets only at sanctuaries. Levels improve health/attack/energy/mobility; enemy levels shown; **everything scales** within regional min/max, including optional bosses (level offset/mechanics/environment/warnings; fixed difficulty superseded). Sanctuaries: heal/repair/save/skills/reset/fast travel; corrupted ones cleansed; resting respawns regular enemies under radius/timing anti-farm rules, bosses never respawn. **Death always → last sanctuary**; dungeon progress lost, story/crystal/bestiary kept. Ultimate self-damage balanced, never punishing/lethal. Dungeon room/depth/reward rules are data-driven profiles. Divine civilization, Protectors vs Purists, Supreme God sacrificed power/guilt, cosmic corruption/outside entity, church + previous leader boss (Ch.6–10) + successor ally, final boss = entity-controlled Supreme God's corpse, protagonist kills Supreme God to protect world (not obedience), loses crystal powers, entity pushed back not necessarily destroyed, quiet epilogue, no post-credits. Enemy weaknesses are hidden until discovered by hitting enemies and observing damage reactions (Q186 decided 2026-12-25); no separate scan button unless later decided.
>
> **Conflicts vs current demo / older docs (to align, not silently keep):**
> 1. Title: **Eclipsia** (formerly Ruinlight), decided 2026-12-26; repo renamed to `iNeonyne/Eclipsia` (old Ruinlight URL redirects), folder paths unchanged for now.
> 2. Appearance: **resolved** — locked image (main-character-locked.png) is canonical, merging white/silver bob + halo/crescent ornament + robot gothic armour-cloth + cape/cloth panels; demo art retargets to it.
> 3. Skills: canon 3 normal + ultimate, fixed elements, story unlocks vs demo 4 skills + ultimate, all-element pool/equippable.
> 4. World/structure: canon open world, 15 chapters, sanctuaries/fast travel vs demo hub town + branching arena rooms, 15–30 min chapters, death→hub.
> 5. Gear: canon no conventional weapons/armor, dungeon rewards = crystal upgrades/materials vs demo gear inventory/equip/loot system.
> 6. Story: canon fixed, non-branching, authored lore above vs demo story-beat lite / branching-room choices / GPT draft names (ARIA, Aetherion etc. are NOT canon).
> 7. Weapon: canon crystals auto-transform per skill into forms vs demo melee orbit-slash shards + separate weapon-set candidates (fans/scythe/ribbon/dual blades) — no manual weapon sets in canon.
> 8. Resources: canon separate skill cooldowns / crystal-repair energy / ultimate gauge vs demo combined charge/hits model.
> 9. Scaling/respawn: canon enemy level display + regional scaling, **everything scales incl. optional bosses** (offset/mechanics/warnings), sanctuary radius/timing anti-farm respawn vs demo difficulty-setting scaling / room waves.
> 10. Dungeons/death: canon procedural optional dungeons (data-driven room/depth/reward profiles), **death always → last sanctuary**, dungeon progress lost, story/crystal/bestiary kept vs demo authored branching rooms, death→hub.
> 11. World/bestiary (consolidated): canon five-region continent, West awakening/abandoned kingdom, illustrated fragment map, six species, hit-to-analyse bestiary (Q186–191; location = region/spawn areas/conditions) and ~5% rare variants (Q192–Q200, readable subtle glow/colour, no marker, rare unique-material drops) vs demo hub/branching rooms with none of those — align the small Western demo slice to canon, do not silently keep demo assumptions.
>
> ### Consolidated additions (Q186–Q200 + World Q1–Q50)
>
> **Enemy analysis & bestiary (Q186–Q191, confirmed):** Weaknesses/resistances are not shown up front. Attacking an enemy automatically analyses it and gradually reveals weaknesses/resistances (Q186; no separate scan button unless later decided). Fully analysed enemies have weaknesses highlighted directly on them, and weaknesses/resistances are permanently recorded in a bestiary (Q187). The bestiary is accessible **only outside combat** (Q188). Each entry contains elemental weaknesses, elemental resistances, and basic enemy stats (Q189), and displays **exact enemy locations = region + named spawn areas + spawn conditions** (Q190 clarified; no misleading fixed pinpoint/rare points). It does **not** track enemy defeat counts (Q191). Detailed bestiary UI/presentation remains undecided.
>
> **Rare enemy variants (Q192–Q200 confirmed; Q200 decided yes):** Different appearances and stronger stats (Q192); randomly replace normal enemies in their regions (Q193) at ~5% spawn chance (Q194); reward more XP and better upgrade materials (Q195). Visual differences are **readable but subtle** — glow/colour shift perceptible at phone size (Q196 clarified) — identified by appearance; **no marker** (Q197). In dungeons **only on deeper levels** (Q198), stronger with depth (Q199). **Q200 decided (2026-12-25): rare variants can drop unique materials rarely** (low-chance data; never a progression farm gate).
>
> **World geography (World Q1–Q14):** One enormous continent surrounded by oceans (Q1), mostly connected land divided naturally by major mountain ranges, enormous lakes and inland seas (Q2), varied climates with corruption-driven environmental distortions (Q3). Humanity survives in scattered kingdoms/villages, fortified regions separated by dangerous corrupted territory (Q7). Geographical centre: ruins of the ancient divine capital, physically destroyed in the Divine War (Q4–Q5), surrounded by corrupted wilderness, ruined settlements and ancient battlefields (Q6). **Five major regions — North, South, East, West, Central** (Q8–Q9), separated by natural barriers (mountains, inland seas, forests): North = dense ancient forests, snowy valleys, forgotten ruins (Q10); South = dry badlands, warm forests, abandoned kingdoms (Q11); East = vast mountain ranges, deep valleys, ancient fortresses (Q12); West = coastlines, open plains, ancient settlements (Q13); Central = most dangerous region — destroyed divine capital plus dead forests, corrupted wilderness, ruined divine cities, ancient battlefields, enormous craters, reality distortions, dimensional rifts (Q14). Region/continent names, exact shape/scale/coastline, seas/lakes, rivers, roads and capital/corrupted-zone boundaries are undecided.
>
> **Awakening & abandoned Western kingdom (World Q15–Q23):** Protagonist awakens in the **Western Region**, on an ancient battlefield near an abandoned kingdom, among remains of thousands of soldiers (Q15); the battlefield's true history is unknown at first, revealed gradually via exploration/memories/discoveries (Q16). That kingdom was wiped out by corruption (Q17), fell several centuries ago, nature has reclaimed much of it (Q18); remains = one enormous ruined capital surrounded by abandoned villages (Q19), classical-fantasy architecture — elegant castles, marble buildings, grand plazas (Q20). Ruined capital is mostly peaceful with dangerous pockets hidden throughout (Q21); small scavenger/explorer groups inhabit parts (Q22), searching for divine relics/artifacts, valuable materials/resources, and forgotten knowledge/historical documents (Q23).
>
> **Travel & map (World Q24–Q30):** Regions connect via ancient roads, natural routes and dangerous shortcuts (Q24); regions unlock gradually through the main story (Q25); players physically travel connected routes, with sanctuary fast travel also available (between discovered sanctuaries) (Q26). Map is an illustrated (medieval) fantasy map gradually revealing areas as explored (Q27); protagonist reconstructs it from discovered fragments (Q28); NPCs/explorers provide fragments, exploration/landmark discovery reveals more (Q29); unexplored territory shows rough geographical outlines only, landmarks/details require exploration (Q30). Exact map scale/coastline/rivers/roads/settlement positions undecided; physical travel remains important.
>
> **Species & civilisations (World Q31–Q48, Q50):** Humans plus several distinct fantasy species with own cultures/histories/territories/kingdoms (Q31); 5–6 major intelligent species plus smaller groups (Q32), cooperating or in deep historical conflict by region/culture/history (Q33). Major species were created by different gods of particular domains (Q34), intended for specific purposes but developed beyond creators' expectations (Q35); in the Divine War some fought for gods, others rebelled (Q36); afterwards some collapsed/scattered/rebuilt/nearly went extinct (Q37); some retain ancestral homelands, others spread across regions (Q38). Some species were completely consumed by corruption and disappeared (Q39); fully corrupted become monstrous, lose original intelligence (Q40); **full corruption is irreversible** (Q41); protagonist can slow/stabilise early-stage corruption but cannot reverse it (Q42). Six major species (Q43): **humans, elves, beastfolk, dwarves, dragons, artificial beings** — all with divine origins in broader history but differing creator gods/homelands/survival histories (Q44); artificial beings were later created by ancient civilisations using divine technology, **not directly by gods** (Q44–Q45; exact origins/culture/relation to protagonist TBD). Dragons: ancient intelligent beings allied with different gods/factions (Q46), primarily inhabiting hidden mountain territories in the East (Q50; government/houses/leaders/politics not user-confirmed). Broad cultural identities, not uniform behaviour (Q47): elves = magical scholars, dwarves = master engineers, beastfolk = tribal warriors. Current distribution (Q48): humans/beastfolk widespread, elves/dwarves isolated, dragons rare, artificial beings scattered. Species appearance/lifespans/languages/religion/politics/creator gods/populations, smaller species, and whether artificial beings have own civilisation: undecided. Do not hardcode regions as exclusive species territories.
>
> **Assistant-proposed ideas — explicitly NOT canon (gdd-canon.md §20 + World Q49):** Do not treat as user-approved without confirmation: (1) regional population concentrations — elves/North, beastfolk/South, dwarves/East, humans/West, Central mixed survivors/ruins (World Q49, not explicitly user-selected); (2) dragons organised into independent houses led by elders, no single dragon king, houses differing in Protector/Purist relations; (3) species creator-god domains and (5) chapter route as originally proposed — superseded by §22.3/§22.6 working-canon proposals; (4) Church as most influential religious institution but not controlling every kingdom; (6) proposed regional political arrangements; (7) exact artificial-beings↔protagonist relationship (remains open).

## 1. Locked decisions (2026-12-25)

| Area | Decision |
|---|---|
| Name | **Eclipsia** |
| Hero | ARIA, android mage, ruined sky kingdom |
| Genre | Story ARPG, fluid pixel action (r/aigamedev reference = inspiration only, all assets original) |
| Camera | **Isometric dimetric for now** (decided 2026-12-26; fixed angle, 2:1 ground diamond; side camera parked, future option only, no first-area/demo side segments or tickets) |
| Weapon | **Melee floating crystal shards + spells** (main/starter weapon; basic attacks are close-range shard arcs, skills extend range) |
| Elements | **All of them** — fire, lightning, ice, void, light, dark, wind, stars; ARPG-style skill pool, not one fixed element |
| Skills | **4 equipped skills + 1 ultimate**, cooldowns, hotbar buttons |
| Movement | **Dash** (no teleport) |
| Enemies | **Mixed** — robots/monsters/demons/etc. chosen by story + current place |
| Progression | **Levels + skill tree AND gear loot** |
| Map | **Branching rooms** (arena room graph, not open world) |
| Character art | Pixel sprite parts on hidden procedural rig, **16 directions**; hero body **48×72 px in 96×128 px cell**, **one PPU (48)**, **foot-centre pivot**, per-character consistency |
| Main character design | **Locked 2026-12-25** — reference: [main-character-locked.png](main-character-locked.png). Black-dominant segmented armour-cloth, purple lining/crystals, gold trim/halo, red/coral core and eyes, short white bob, no elf ears, halo visor, exposed robot joints, floating crystal shards as main weapon. **No blue/teal on the character.** |
| Difficulty | **Changeable** setting; balance numbers worried about later |
| Session | **15–30 minute chapters**: enter area → branching rooms, fights/loot → mini-boss/boss → rewards → hub |
| Between chapters | **Hub town + story** (story is back in scope) |
| Aim | **Soft auto-aim** — attacks snap to nearest enemy in front cone, no lock-on |
| Death | **Back to hub** |
| Simulation | **60 Hz fixed combat tick + 120 FPS render target** (interpolation/input buffering; dynamic quality ladder protects render) |
| Controls | Left virtual joystick + right-side buttons, landscape 20:9, punch-hole-safe |
| Distribution | Free, no ads/IAP, GitHub only, small delta updates (template from Botobia, re-proven) |

Superseded during planning: no-story (story back), 8 directions
(16 locked), linear rooms (branching locked), 2 spells (4 skills + ultimate),
generic melee, and dual blades as starter weapon (superseded by floating
crystal shards). Later superseded by canon/first-area decisions: Mira →
**Elyra**, camera → **isometric dimetric for now (side parked)**,
pixel scale → **48×72 in
96×128, one PPU (48), foot pivot**, simulation → **60 Hz combat + 120 FPS
render**, and the Phase 1A Western Awakening Battlefield slice is the
current gate. Sections below are pre-canon history where they conflict.

## 2. Core loop

Hub town (story, NPCs, gear/skill management) → pick chapter →
branching arena rooms (fights, loot, shortcuts, optional branches) →
mini-boss/boss → rewards (gear, levels, story beat) → hub.
Death sends ARIA back to the hub.

## 3. Hero kit (planning shape, numbers later)

- Main/starter weapon is **floating crystal shards**, chosen
  2026-12-25. Dual blades are superseded as the starter weapon;
  scythe, dual fans and ribbon blades remain later weapon-set
  candidates.
- Crystal-shard chain is **melee**: shards orbit ARIA's halo/core and
  slash in close-range arcs/orbits for fast multi-hit combos (basic
  attacks are not projectiles; skills extend the range), element-
  tinted by equipped skills/gear; weaving skills into recovery and
  dash-cancelling keeps combo. Hands can stay empty; control reads as
  core/magnetic.
- 4 skill slots: player equips from an all-element pool as skills
  unlock (levels/skill tree/gear/story). Skills are ARPG data:
  cooldown, cost, shape (projectile/AoE/dash-strike/buff/etc.),
  element, cancel rules.
- Ultimate: charge-built, big screen-clearing elemental finisher;
  exact charge rules are a balance-later item.
- Dash: i-frames, cancels recovery, afterimages; charges/cooldown
  tunable in data.
- Soft auto-aim cone for melee and targeted skills; strength is a
  data value, re-tuned from playtests.

## 4. Enemies & places

- Enemy families follow story + place: e.g. rusted automatons in
  ruins, storm creatures on bridges, void/demon things in corrupted
  zones (examples only — final roster follows story chapters).
- Shared AI archetypes (chaser, ranged kiter, heavy bruiser,
  caster/turret, boss phases); family look/behaviour variants are data.
- Every enemy attack telegraphed (shape + colour + pulse, never
  colour alone). No un-telegraphed damage.

## 5. Progression

- Levels + skill tree: unlock/upgrade skills across all elements,
  passives, dash/ultimate improvements.
- Gear loot: crystal shards/frames, cores, charms etc. from rooms/bosses;
  gear can carry element/skill modifiers. Rarity/stat rules are
  balance-later; framework only needs stable item IDs + slots.
- Difficulty is a changeable setting scaling enemy stats/aggression
  (exact multipliers later). No balance lock-in during framework phase.

## 6. Chapters, hub, story

- Chapter = 15–30 min branching-room area ending in mini-boss/boss,
  with optional branches (loot, shortcuts, lore) and a clear
  main path. Doors lock during combat, open on clear; no soft-locks.
- Hub town between chapters: story scenes, NPCs, shops/crafting
  hooks, skill/gear screens, chapter select.
- Story: android mage ARIA in a ruined sky kingdom (GPT-6 guest-chat
  draft "The Last Spell of Aetherion" exists as raw material —
  ARIA-09, Pip the fox, Star Heart, Princess Elowen, Hollow King,
  free-will theme). Treat as draft inspiration to rewrite/own, not
  locked canon; final story written/approved by Neonyne.
- Death = back to hub. Open detail: what chapter progress/loot is
  kept vs lost on death (recommendation: keep levels/gear, lose
  unbanked chapter loot, restart chapter from hub).

## 7. Art direction

- Detailed pixel sprite parts (head/hair, torso, arms, legs, floating
  crystal shards, cloth/ribbon, core glow) on a hidden rig, **16 directions**,
  pose interpolation for fluidity — the reference video's look,
  original assets only.
- **Main character design is locked** (2026-12-25) from
  [main-character-locked.png](main-character-locked.png): black-dominant
  segmented armour-cloth with purple lining and floating purple
  crystals, gold trim and halo visor, red/coral chest core and eyes,
  short white bob hair, no elf ears, small round android ear units,
  and exposed mechanical robot joints/gloves/legs. **No blue/teal on
  the character**; earlier teal-accent palette directions are
  superseded. Cream/pale skin and white hair provide contrast against
  the black outfit.
- For phone-size sprite readability, simplify the reference sheet's
  tiny gold filigree. Preserve the large readable shapes — white bob,
  gold halo arc, red diamond core, black coat, purple lining, and
  purple crystal shards — rather than reproducing every small trim
  detail in the 16-direction parts.
- Sorting depth bands are a first-class system (reference thread's
  main criticism was spell sorting over the character).
- Pipeline: concept picture → part/render sheet sign-off → scripted
  generation (Sculta first for models/props, Blender for rig/polish,
  Hullyeah decimate/UV if needed) → licence recorded per asset.
  Production assets for the first area; placeholder art is testing-only
  and must not define the Gate 1A presentation.
- Fallback if sprite-rig spike fails: low-poly 3D + pixelation shader,
  same combat framework underneath.

## 8. Roadmap & gates

Tickets under the game-making workflow (implementer / reviewer /
security / playtester / gardener / designer / improver), one
integrator, playable gate per phase, Neonyne decides
advance / iterate / scrap. **Nothing builds until planning approved.**

1. **Planning/framework approval** — this doc + framework.md reviewed,
   open decisions (§9) settled or explicitly deferred.
2. **Combat core slice** — one arena room, ARIA placeholder 16-dir rig,
   joystick+buttons, dash, floating-crystal chain, 4 skill slots (starter
   skills), ultimate placeholder, soft auto-aim, one enemy family,
   sorting bands, damage numbers, debug HUD, 60 Hz combat tick + 120 FPS render.
   Gate: device video, fluid-or-not verdict, FPS/thermal soak.
3. **Rooms & chapter slice** — branching room graph, doors/locking,
   waves, 2–3 enemy archetypes, mini-boss, loot drops, save/resume,
   death→hub.
   Gate: one short chapter start→boss→hub unaided, no soft-locks.
4. **Progression & hub** — levels, skill tree (all elements), gear
   inventory/equip, hub town greybox, chapter select, difficulty
   setting.
   Gate: full loop hub→chapter→rewards→hub; new skills are data-only.
5. **Story & content** — chapter 1 story beats/dialogue, NPCs, enemy
   families per place, boss.
   Gate: 15–30 min chapter plays as a story chapter, not a test arena.
6. **Art pass** — final sprite parts/VFX/audio/UI/icon, concept-first.
   Gate: matches approved concept; FPS gate re-run.
7. **Release plumbing** — GitHub route, delta updater proven from
   previous shipped version on POCO, secret/licence scan.
   Publish only on explicit go.

## 9. Open decisions (max 3 at a time)

1. Death penalty detail: keep levels/gear, lose unbanked chapter
   loot? (recommendation in §6)
2. Ultimate charge rule: hits dealt / damage taken / time / combo?
3. Skill unlock source mix: skill tree only, or also gear/story grants?

Balance (damage, cooldowns, difficulty multipliers, drop rates) is
explicitly deferred — data-driven so it can change without code.

## 10. Risks

- 16-direction part variants double asset work vs 8 → scripted
  generation + production-asset integration; spike judges look early.
- Sorting/VFX readability → bands + visualiser from day one.
- All-elements scope creep → skill pool grows by data tickets,
  starter kit small; designer role flags scope crossings.
- 60 Hz combat tick cost on POCO → typed-C# tick, pooled, no per-frame
  allocation; tick-ms in debug HUD; 120 FPS render rate separate from tick,
  presentation interpolates between sim states.
- Story scope → chapter-sized beats, hub hooks, no open world.
