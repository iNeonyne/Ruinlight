# Eclipsia (formerly Ruinlight) — Game Framework

**Game name (Neonyne, 2026-12-26): Eclipsia** (formerly Ruinlight). Folder paths remain unchanged; skill slug renamed to `eclipsia_game_dev` 2026-12-26; repo renamed to `iNeonyne/Eclipsia` on 2026-12-26 (old `iNeonyne/Ruinlight` URL redirects; public, release v0.1.0 carried over); story canon is unchanged.

Status: Canon framework, rewritten 2026-12-25
Engine: **Unity + C#** (Neonyne reversed the same-day Godot switch on
2026-12-26 after Reddit Unity-vs-Godot research: “Lets stay with unity”),
Android first
Production project: `~/workspace/ruinlight-demo`
Stopped/reference only: Godot 4.8/fork research and
`~/workspace/ruinlight-godot` (reusable production assets under
`assets_final/{elyra,environment,supporting}`; do not follow Godot
production instructions)
Reference device: **POCO X6 Pro 5G**
**Agents-only development (Neonyne, 2026-12-26):** agents do all
development work — code, scenes, art/assets, builds, tests, screenshots,
docs, and release preparation. Neonyne directs, decides, playtests, and
gives publish go/no-go only. Do not ask Neonyne to perform manual editor,
coding, asset, build, or debugging steps; bring decisions, playable
builds/screenshots, evidence, and blockers that truly need their choice,
account approval, device playtest, or publish permission.
Source of truth: consolidated GDD **Q1–Q200** and World **Q1–Q50**
(decided 2026-12-25; [gdd-canon.md](gdd-canon.md) remains the detailed
canon record). **Q200 is decided: yes** — rare variants can drop unique
materials rarely (§5.5). **Scope (2026-12-25): the GDD/framework describe the
full game; the demo/small build remains a small Western slice** (Phase 1A).
Neonyne authorised Muse (2026-12-25) to create the previously undecided
title/names/gods/elements/skills/major abilities/chapter beats as
**working-canon proposals** (gdd-canon.md §22) — marked as proposals
throughout, revisable by Neonyne, not original Q answers.
Sequencing: canonical roadmap is handoff `docs/06_ROADMAP_AND_ACCEPTANCE.md`
(`~/workspace/eclipsia-handoff-review/Eclipsia_Agent_Handoff/docs/06_ROADMAP_AND_ACCEPTANCE.md`)
— its phase numbering and gates (Phase 1A, then Phases 2–9) govern build
order; §13.4 maps onto them. [roadmap.md](roadmap.md) in this folder
mirrors doc 06 only; on conflict doc 06 wins (update doc 06 first, then mirror).

**Honest status (2026-12-26, matching canonical doc 06 / roadmap.md mirror):** demo **v0.1.0
was built locally and published to a GitHub release** (pre-canon:
hub town, branching rooms, 4 skills + ultimate, gear, placeholder
art). Canon alignment since: Phase 1A/2/3 systems and data
integrated locally in Unity, Unity licence restored, **v0.1.1**
built locally (autotest PASS), then easy-stuff pass **v0.1.2** built
locally 2026-12-26 (versionCode 3, 18,718,294 bytes, autotest PASS,
screenshots `your_files/ruinlight-demo/shots-easy/`, **not
published**). **Engine history/reversal (2026-12-26):** Neonyne briefly
chose official Godot 4.8 stable + GDScript, fork research was completed
(`research/godot-fork-choice.md`; Redot/Blazium not chosen), and a Godot
migration was started, then Neonyne stopped that migration and, after
Reddit Unity-vs-Godot research, said **“Lets stay with unity.”**
Production is therefore **Unity + C#** in `~/workspace/ruinlight-demo`.
Godot research and `~/workspace/ruinlight-godot` are
**stopped/reference/reusable-assets only**. Unity v0.1.0–v0.1.2 remain
historical build evidence, but the Unity project is again the production
codebase; Gate 1A must be judged on a new Unity first-area build, not on
v0.1.2 alone. **Approved pixel-art protagonist and first-area production
assets** (Neonyne 2026-12-26; not placeholder art) are to be implemented
in Unity from
`~/workspace/ruinlight-godot/assets_final/{elyra,environment,supporting}`;
major-
character simple concept sheets are mapped (G0), other characters
not yet batch-approved. Research playbooks
(`research/pixel-character.md`, `level-vfx.md`,
`combat-movement.md`, `upgrades-optimization.md`) and the custom
skill **`eclipsia_game_dev`** are ready and govern ticket specs.
Performance decision: **120 FPS render + 60 Hz combat simulation**
with interpolation/input buffering (§4.2/§12). **Free Unity package
layer (Neonyne approved 2026-12-26; §10.5):** official 2D/Input/
Cinemachine/Addressables packages and Ink are in
`Packages/manifest.json` at check time; DOTween 1.3.045 is imported
verbatim from official Demigiant download (Neonyne approved 2026-12-26,
`Assets/Plugins/Demigiant/`, gitignored); Virtual Joystick Pack and
PixelBattleText are verified free but **pending/blocked on Asset
Store account download**, Better Rule Tiles is **paid and skipped**, and
URP Flipbook VFX Lite is **deferred as URP-incompatible** with the current
Built-in RP project. Packages accelerate implementation only; they do not
change canon, combat rules, phase order, or Gate 1A. Next gate is
**Gate 1A POCO playtest** (roadmap.md) before any content scale;
no device verdict exists yet.
**Current gate (2026-12-26): Phase 1A first-area slice** — the playable
Western Awakening Battlefield opening of Chapter 1, **Ashes of the West**
(Elyra awakens; Nia + Maren Holt; first sanctuary; damaged/locked crystal
system; **Dawnbrand Arc** unlock; corrupted battlefield remnant boss), is
the priority playable slice before content scale. **Elyra** replaces the
earlier working name Mira (original name **Aurelith**). Camera for now:
**isometric dimetric only** for demo/first-area exploration, combat, and
story moments. Side camera is parked as a later authored option outside
current scope (§9.1a); no side segments or tickets in first area/demo. Pixel scale decided: hero body **48×72 px in a
96×128 px cell**, **one PPU game-wide (48 PPU)**, **foot-centre pivot**.
Corruption is not an element and stays visually distinct from Elyra's
red/coral core. Other open decisions remain open (§15). Approved first-area style reference (locked 2026-12-26): `~/workspace/ruinlight-design/first-area-style-reference.webp` (copy of `~/workspace/imagine_media/media-generation-edit-the-first-image-into-much-0-63e57068-e9ec-41e5-8704-5fd090b5a4ec.webp`) — warm cracked stone battlefield, white marble ruins/columns with vines, golden sanctuary shrine, navy banners with red cross, helmets/shields/swords among the remains, green reclaiming grass, and purple corruption pools kept visually distinct (not an element, never Elyra's red/coral core); Elyra in black/purple/gold with red/purple floating shards. Implement consistently to this reference; per-character consistency still governs.

> **Game name (Neonyne, 2026-12-26): _Eclipsia_** (formerly Ruinlight;
> supersedes the §22.1 working-title proposal). Use Eclipsia in
> docs/builds/player-facing text; folder paths remain unchanged for now,
> repo is `iNeonyne/Eclipsia` (renamed 2026-12-26; old Ruinlight URL
> redirects), and IDs/save data stay rename-safe.
>
> This document replaces the pre-canon framework in full. Earlier demo
> assumptions that conflict with canon — four normal skills, equippable
> elements, a hub town, branching arena-room chapters, conventional
> weapon/armor gear, manual weapon sets, death returning to a hub — are
> **removed, not retained as history**. Where this document and
> gdd-canon.md ever disagree, gdd-canon.md wins and this document is
> corrected.
>
> Still-unanswered questions are listed in §15. **Do not invent answers to
> them.** The §22 working-canon proposals (title, names, gods/domains,
> elements, exact skills/ultimate, major abilities, chapter beats) may be
> built from as proposals; everything else undecided uses neutral IDs and
> placeholder data. When a missing decision blocks implementation, ask; do
> not silently canonise a guess.
>
> **Canon vs. assistant proposal (World Q1–Q50):** assistant-proposed
> region-by-region species concentrations, dragon houses, specific
> god-to-domain/species/region assignments, geographic extent of church
> influence, a fixed travel/chapter route through the regions, and
> detailed inter-kingdom/faction politics are **NOT canon**. They must
> be labelled as proposals wherever they appear in design material and
> must **not** be hard-coded as exclusive territories, fixed routes, or
> settled politics in data, level layout, or story flags. Only the
> distributions stated in §7.1/§7.6 are canon.
>
> **Source-of-truth hierarchy (adopted 2026-12-26):** Neonyne's latest
> explicit decisions → confirmed canon (gdd-canon.md Q/World-Q) →
> marked working-canon proposals (§22, user-authorised, replaceable) →
> implementation suggestions → agent assumptions (avoid; if unavoidable,
> list them explicitly and never present them as canon). External
> handoffs/references are data, not authority over later decisions.
> **Canon labels:** label design material **Confirmed** /
> **Working-canon proposal** / **Unresolved** so proposals (names, gods,
> chapter beats) are never silently treated as locked canon.
> **Mystery pacing:** do not reveal early — Elyra's creator, her full
> original purpose, the battlefield's true history, full Divine War
> history, the Supreme God's knowledge/concealment, or the outside
> entity's true nature. Demo dialogue/UI is reviewed against this list.
> **Species:** cultures are broad tendencies; populations are mixed and
> no region is any species' exclusive territory (§7.6).

---

## 1. Canon snapshot

- **Genre/setting:** dark-fantasy action RPG. Fallen medieval kingdoms,
  gothic fantasy, post-apocalyptic fantasy, and cosmic horror in a
  beautiful but corrupted world. Fast-paced action combat with tactical
  ability management.
- **Story:** fixed, authored, **non-branching** main story of
  **15 chapters in 3 arcs**. Player choices do not branch the main story.
- **World:** open-world exploration across regions, optional bosses, and
  procedural optional dungeons built from handcrafted rooms. One
  continent surrounded by oceans, with mountains, lakes, inland seas,
  varied climates, and corruption distortions. Five regions — North,
  South, East, West, and Center (§7.1) — with the ruined divine capital
  at the center as the most dangerous place in the world. Kingdoms and
  villages are scattered across the continent; no region is any one
  species' exclusive territory.
- **Species:** 5–6 — humans, elves, beastfolk, dwarves, dragons, and
  artificial beings (§7.6). Each natural species was created by a
  different god; artificial beings came later, made by ancient
  civilizations using divine technology.
- **Enemy knowledge:** attacking an enemy gradually analyzes it
  (Q186); once fully analyzed its weakness is highlighted on the enemy
  and permanently recorded in a bestiary usable only outside combat
  (Q187–Q191, §5.4). Bestiary location = region + named spawn areas +
  spawn conditions, never misleading fixed pinpoint/rare points. Rare,
  stronger variants (readable subtle glow/colour, no marker) appear in
  regions and in deeper dungeon levels, and can drop unique materials
  rarely (Q192–Q200, §5.5).
- **Protagonist:** **Elyra** (original name **Aurelith**; Elyra replaces the
  earlier working name Mira, decided 2026-12-26), an android girl of unknown
  origin who wakes nameless on the Western Awakening Battlefield
  (Chapter 1, **Ashes of the West** — Phase 1A first-area slice, current gate). Her creator is **unknown**; her original
  purpose was to kill the Supreme God, and she was designed to kill
  beings that normally cannot die. **The Supreme God is not confirmed
  to be her creator** — never state or imply otherwise in story, UI,
  code comments, or marketing copy.
- **Appearance (canonical reference, locked image
  `main-character-locked.png`, 2026-12-25):** short white/silver bob, red eyes and red/coral core, black/purple/gold robot gothic armour-cloth with segmented panels and exposed mechanical joints, a gold halo/crescent-like ornament (halo arc merging with the crescent motif), cape/cloth panels where they stay readable at sprite size, and floating crystal shards; elegant but
  intimidating, no blue/teal on the character. Demo art is retargeted to
  this, not the reverse.
- **Weapon:** floating crystal shards that are **part of her body**,
  controlled telekinetically, splitting/recombining and reshaping
  automatically per skill. No manual weapon switching. No conventional
  weapon or armor equipment system.
- **Loadout shape:** **3 normal skills + 1 ultimate.** Every skill has a
  **permanently fixed element** that cannot be equipped, changed, or
  altered through upgrades.
- **Resources are separate systems** and must never be merged:
  individual skill cooldowns (no shared skill pool), a dedicated
  crystal-repair energy, and a separate ultimate gauge.
- **Progression:** character levels, three skill trees
  (Offensive/Defensive/Mobility), and 5–7 major abilities unlocked
  permanently through recovered memories. Rewards are crystal upgrades
  and upgrade materials — not weapons or armor.
- **Sanctuaries** are the safe-location system: heal, repair, save,
  manage skills, reset skill trees, fast travel. Resting respawns
  regular enemies; defeated bosses never respawn.
- **Ending state:** after killing the Supreme God to protect the world
  (not out of obedience), she absorbs/destroys the world's corruption
  with the remaining crystal power, **loses her crystal powers
  completely**, and becomes an ordinary android. The outside entity is
  pushed back beyond reality, not necessarily destroyed. Quiet epilogue,
  no post-credits scene.

### Design pillars

1. **Fluid action, tactical ability management** — movement, dash, and
   skills chain without dead time; timing, combo routes, elemental
   knowledge, enemy observation, dodging, and counters decide fights.
2. **Readable chaos** — isometric dimetric presentation (decided), sorting,
   silhouettes,
   telegraphs, and VFX layering are framework systems, not late polish.
   Elements and effects must have strong contrast and never blend
   together.
3. **Data-driven everything** — skills, crystal forms, elements, combo
   routes, enemies, bosses, regions, sanctuaries, dungeon rooms,
   chapters, memories, and skill-tree nodes are definitions edited as
   data with stable IDs, not hard-coded one-offs.
4. **Canon guardrails in the architecture** — fixed elements, separate
   resources, sanctuary-only resets, and permanent memory unlocks are
   enforced by the data model and state rules, not by convention alone.
5. **Performance is a gate** — **120 FPS render + 60 Hz combat
   simulation** on the reference POCO after thermal soak (Neonyne
   decision 2026-12-26, superseding the earlier 120 Hz simulation
   target). Presentation interpolates between 60 Hz sim states;
   timestamped input is buffered and consumed on the next sim tick.
   Judged on device, never from estimates.

### Explicitly not in this game (canon constraints)

- No manual weapon switching or weapon-set equip screen.
- No conventional weapon/armor gear, gear slots, or gear loot.
- No equippable/changeable skill elements.
- No shared skill-energy pool.
- No branching main story based on player choices.
- No scan button for enemy weaknesses (Q186; see §5.4) unless later
  decided.
- No bestiary access during combat (Q188), and no defeat counts in
  bestiary entries (Q191).
- No marker, icon, label, nameplate, outline, or sound sting identifying
  a rare variant (Q196); it is recognised by its readable subtle
  glow/colour only. No rare variants on shallow dungeon levels (Q198).
- Ultimate post-state self-damage is capped, modest, and **never drops
  Elyra below 1 HP** or kills her; it must not discourage ultimate use.
- No exclusive species territories, and no hard-coded assistant
  proposals (region concentrations, dragon houses, specific god
  domains, church-influence geography, fixed route, detailed politics)
  presented as canon (§7.6, §15).
- No respawning defeated bosses.
- No completely random dungeon geometry (handcrafted rooms only).
- No turning the protagonist into a conventional human character.

Anything not listed here and not in gdd-canon.md is **undecided**, not
implicitly approved. Parked ideas need an explicit decision before they
enter tickets.

---

## 2. Protagonist and crystal system

### 2.1 Identity and presentation state

- Android, not human. Creator unknown. Original purpose: kill the
  Supreme God. The Supreme God knew of her hidden capabilities and
  concealed her existence/purpose from other gods and from the outside
  entity; that concealment does not make the Supreme God her creator.
- She begins nameless; a young girl gives her a temporary name (soft and
  human, contrasting with her identity as a weapon); she later discovers
  her original name through memories and **chooses to keep the girl's
  name** as a tribute. **Names:** kept name **Elyra** (decided 2026-12-26,
  replacing the earlier working name Mira), original name **Aurelith**;
  girl **Nia**, healer **Maren Holt**, Supreme God **Aevon** remain §22.2
  working-canon proposals.
- Personality arc is story content, but it has presentation hooks the
  framework must support: cold/reserved and emotionally distant at the
  start; still quiet but more expressive and self-directed by the end.
  Dialogue, idle behaviour, and reaction animations read story flags
  (§8) rather than hard-coding chapter checks.
- Canonical appearance per §1. The full crystal system starts damaged
  and locked; restoration is driven by story/memory progression, not by
  equipment.

### 2.2 Crystals as part of the body

- The crystal shards are a body system (`CrystalSystem`), not inventory.
  They split, recombine, and reshape into forms such as swords, spears,
  bows, and shields. The exact form roster follows from the eventual
  skill/element decisions (§15) — the framework treats form as data.
- Transformations happen **automatically through skills**: each skill
  determines its own weapon form, and the transformation is integrated
  into the skill's animation and combo sequence. There is no weapon
  wheel, weapon slot, or manual form toggle anywhere in input, UI, or
  save data.
- Crystals provide both offensive and defensive capabilities and carry
  elemental properties (fixed per skill, §3).
- Damage model hooks:
  - Crystals regenerate/repair by consuming the dedicated repair energy
    (§3.4).
  - Severe damage causes visible mechanical/physical damage to the
    protagonist (presentation state driven by health/damage data).
  - At critical health her combat behaviour becomes more aggressive and
    desperate. This is a behaviour/presentation state; any numeric
    effect is balance data, not assumed here.
- Corruption interaction: her crystal system can absorb and destroy
  corruption at terrible cost; it recognises the outside entity as an
  ancient enemy and her body reacts violently to its presence. These
  are story-flag-driven states/effects, implemented through the same
  flag and status systems as other story beats — not a separate
  corruption meter unless a future decision creates one.

### 2.3 Final loss of powers

- The ending permanently removes crystal abilities and the crystals
  themselves. Architecturally this is a terminal story state: the
  crystal system, skills, ultimate, and repair energy are disabled by
  story flag, and epilogue content runs without them.
- Do not design post-ending systems that assume crystal powers remain
  available. Whether/how play continues after the epilogue (and any
  new-game-plus style mode) is **not canon** and must not be assumed.

---

## 3. Elements, skills, combos, ultimate, repair

### 3.1 Elements

- Every crystal weapon form/skill has an element. **Working-canon
  proposal (§22.4): eight elements** — Radiance, Verdance, Tide, Stone
  (Protector-associated) and Ember, Storm, Frost, Void
  (Purist-associated); corruption/the Outside is not an element and its
  effects must stay visually distinct from Elyra's red/coral core/crystals.
  The roster
  is dictated by lore: they were built into her by her unknown
  creator, draw on powers associated with different gods and their
  domains (god/domain assignments are the §22.3 working-canon proposal),
  and eventually span elements associated with both the
  Protector and Purist factions.
- Divine elements are obtained through defeating powerful divine
  remnants, discovering divine relics, and recovering memories
  connected to gods and their domains. Acquisition is therefore a
  story/world unlock event, not a shop or equip action.
- Hard rules, enforced in data validation (§13):
  - Every skill has a **permanently fixed element**.
  - The player cannot equip or change an element independently.
  - Upgrades cannot change a skill's element.
  - Each element has completely different weapon forms and skills, so
    an element is never a recolour/reskin parameter on a shared skill.

### 3.2 Skill loadout

- Exactly **3 normal skills + 1 ultimate** in the loadout shape.
- Normal skills unlock at **fixed points in the main story**. The
  ultimate unlocks through a **major recovered memory**.
  **Working-canon proposal (§22.5):** **Dawnbrand Arc** (Radiance
  greatblade, Ch.1), **Cinder Halo** (Ember orbiting shard ring/shield,
  Ch.2), **Umbral Lance** (Void spear/bow, Ch.4); ultimate **Eclipse
  Requiem** (Radiance+Void eclipse transformation, Ch.9 memory). Build
  these as data behind stable IDs; Neonyne may revise them.
- Optional bosses can reward unique crystal skills or abilities (§6.3),
  integrating as **combo-route finishers / major-ability variants**
  (working-canon proposal) — never a fourth button or equip/swap system.
- Canon does not define a separate basic-attack chain distinct from
  skills. Do not assume one in controls, UI, or balance until decided;
  "consecutive attacks" in canon is satisfied by chained skill use.

### 3.3 Cooldowns

- Each normal skill has an **individual cooldown**. There is no shared
  skill energy pool, and cooldowns are not paid from repair energy or
  the ultimate gauge.
- Cooldown duration, cast phases, cancel windows, and combo links are
  per-skill data (§10.3). Cooldown state is simulation state, ticked at
  60 Hz, and displayed as a sweep on the skill button (sweep itself
  renders/interpolates at display rate).

### 3.4 Crystal-repair energy

- A **dedicated energy resource** consumed to regenerate/repair the
  crystals (and to repair post-ultimate body damage, §3.6). It is
  separate from health, cooldowns, and the ultimate gauge.
- Leveling improves "energy" (§6.1); whether that refers to this pool's
  capacity/efficiency and the exact formulas are undecided (§15) — keep
  capacity, costs, and gains as data placeholders.
- Sanctuaries also repair the protagonist (§7.4); field repair via
  energy and sanctuary repair are distinct paths to the same body
  state, and neither is a consumable-item system unless later decided.

### 3.5 Combo routes

- Skills can be used flexibly, and **certain sequences** of skills
  create special attacks. Not every combination produces a special
  combo — combo routes are an explicit authored graph, not an emergent
  property of chaining.
- The **skill tree displays possible combo connections**, so the route
  graph is shared data between combat and the skill-tree UI: one
  definition, two readers. A route that exists in combat but not in the
  tree display (or vice versa) is a data bug (§13).
- Discovery is supported three ways: experimentation, **visual cues**
  during combat, and **tutorials/combat challenges** that teach the
  system. The framework therefore needs cue hooks on combo-route state
  (e.g. "a route continuation is available") driven by the same route
  data, plus challenge/tutorial content hooks (§8.3) — exact cue
  presentation is a design/art decision, not assumed here.
- Enemy defensive patterns encourage particular combo routes (§5), so
  routes are also referenced by enemy/boss design data.

### 3.6 Ultimate and transformation

- The ultimate has a **separate activation gauge**. It fills through:
  consecutive attacks without taking damage, skill combos/chained
  attacks, and perfect dodges/counters. Fill rates and any decay are
  balance data; the three sources are canon and must be independently
  tunable and independently testable.
- Activation temporarily **enhances all crystal abilities** and
  transforms her: armor transforms, the original divine weapon design
  is revealed, terrifying and unstable — her original purpose made
  visible.
- When the enhanced state ends, **her body suffers visible damage and
  crystal (repair) energy is needed to repair it.** This post-state
  cost is part of the ultimate's definition, not an optional penalty
  toggle.
- The ultimate is **upgraded separately** from normal skills, along
  three canon axes: duration, damage/effectiveness, and reduced
  physical damage to the protagonist. Ultimate upgrade state is stored
  separately from skill-tree state; its upgrade currency/source is not
  specified in canon and must not be invented.
- Proposed ultimate: **Eclipse Requiem** (§22.5). **Self-damage rule
  (2026-12-25): balanced, never punishing** — capped data, can never kill
  her or drop her below 1 HP by itself, no permanent loss, upgrades reduce
  it; using the ultimate must always feel worth it.

### 3.7 Skill trees

- Three separate trees: **Offensive, Defensive, Mobility.**
- Upgrades mix **linear progression** for some improvements and
  **optional branching paths** for different effects/playstyles.
- Normal skill upgrades are managed through the skill tree; the tree
  also displays combo connections (§3.5).
- **Resets are only available at specific locations, such as
  sanctuaries.** There is no field respec, paid or otherwise, unless a
  future decision adds one. Reset rules (cost, partial vs full) are not
  specified in canon — data/decision, not assumption.
- Upgrade materials come from rewards such as optional bosses and
  dungeons (§6.3, §7.5). No gear stats feed the trees.

### 3.8 Major abilities and memories

- Approximately **5–7 major abilities** total. **Major memories unlock
  combat abilities; smaller memories reveal lore, personality, and
  history.**
- Memories are recovered through major boss fights, divine ruins,
  relics, and story events.
- Every recovered major ability **remains permanently unlocked** — no
  expiry, no re-locking by story, no loadout limit assumed. The exact
  list of major abilities is the §22.5 proposal (six abilities).
- Memory unlock state is permanent progression state in the save
  (§11), distinct from skill-tree purchases and from story flags,
  though story events may grant memories.
- **Working-canon proposal (§22.5): six major abilities** — Corruption
  Severance (Ch.3), Stormstep (Storm, Ch.5), Stoneheart Guard (Stone,
  Ch.6), Frostveil (Frost, Ch.7), Tidebound Recall (Tide, Ch.8), Aegis
  Bloom (Verdance, Ch.11). They carry the five non-skill elements into
  combos/dash/guard echoes, so all eight elemental weaknesses are
  answerable without extra skill buttons.

---

## 4. Combat framework

### 4.1 Controls and input

- Left thumb: floating-origin virtual joystick (dead zone, magnitude =
  walk/run blend), punch-hole-safe margins, landscape layout for the
  reference device's aspect ratio.
- Right thumb buttons (large targets, labels under icons):
  **Skill 1–3, Ultimate, Dash, Interact** (contextual, appears only
  when valid). Skill buttons show cooldown sweep plus the skill's fixed
  element identity; the ultimate button shows gauge fill. There is no
  weapon-switch button and no scan button. The bestiary (§5.4) is an
  out-of-combat screen only: its entry point is unavailable/disabled
  while in combat (Q188), and no combat HUD element marks rare
  variants (Q196).
- **Input buffering:** presses during recovery are queued (window is
  tunable data, expressed in ticks) and executed on the first legal
  tick. Dash cancels recovery; skill-into-skill cancels happen only
  where skill/combo-route data allows.
- **Soft auto-aim:** movement direction is facing; skills snap to the
  nearest valid enemy inside a front cone (cone/strength are data
  values). No lock-on system.
- Gamepad/keyboard mapping from day one for desktop testing, through
  the same input abstraction as touch. Remapping and left-handed mirror
  are settings (§11), not save data.
- **Input System package (§10.5)** is the device-abstraction layer for
  touch/keyboard/gamepad. It feeds the existing timestamped input queue;
  it does not replace the ~120 ms buffer, 60 Hz consumption, dash/skill
  cancel rules, or soft auto-aim. Enabling/changing Active Input Handling
  is a deliberate integration step followed by POCO touch retest at
  Gate 1A. **Virtual Joystick Pack is pending** (verified free, Asset
  Store download blocked at check time) and, if imported, is only an
  optional joystick skin/component: it must beat the custom floating-origin
  control on the POCO, while custom buffered input remains authority.

### 4.2 Simulation tick

- Combat simulation runs on a **fixed 60 Hz tick** in typed,
  engine-light C# where practical: positions, cooldowns, hit
  windows, status effects, combo
  route state, gauge/repair accounting, AI state. Render target is
  **120 FPS**; the sim normally steps every other rendered frame.
- Rendering/animation interpolate presentation only between the previous
  and current sim states; they never decide hits. No gameplay logic
  hidden inside animation events — animation reads combat state
  (anticipation/active/recovery). Input is timestamped when sampled,
  buffered (~120 ms), and consumed on the next sim tick, so input
  buffering absorbs tick quantization instead of a faster tick.
  Swept hit queries per tick prevent tunnelling at 60 Hz.
- Deterministic-enough simulation enables headless tests and
  replay-style bug reports (seed + input log), §13.

### 4.3 Skill execution model

Each skill definition carries (data, §10.3): stable ID, fixed element
ID, crystal form ID, cast phases in ticks (anticipation/active/
recovery), individual cooldown, hitbox shape + offset per phase,
damage/knockback/hit-stop values, cancel windows, combo-route links,
VFX/audio cue IDs, and presentation hooks for the automatic crystal
transformation. New skills are new data composed from existing
primitives (projectile, AoE, dash-strike, shield/block, buff, …)
before new code is allowed; the primitive set grows only by ticket.

Feel systems, all tunable in data: hit-stop, knockback with decay,
enemy flash/outline pulse, pooled damage numbers (capped; weak/resist
styling feeds §5.4), camera dead-zone + limited shake with
reduce-motion setting, dash i-frames + afterimages, perfect-dodge/
counter detection windows (which feed the ultimate gauge, §3.6).

### 4.4 What combat must reward

Skill timing, combo-route execution, elemental knowledge, enemy
observation, dodging/counters, and choosing appropriate skill
sequences. If a proposed mechanic rewards none of these, it needs a
design decision before it enters the framework.

---

## 5. Enemies, analysis, bestiary, rare variants, bosses, scaling

### 5.1 Enemy framework

- Shared state machine: idle → notice → approach/strafe → telegraph →
  attack → recover → stagger/dead. Behaviour differences are data
  (speed, ranges, attack set, aggression) plus a small set of AI
  archetypes. Enemy families fit the corrupted world (horrifying
  creatures in beautiful environments, divine remnants, corrupted
  beings, …); family = look + behaviour-variant data over shared
  archetypes. Exact roster is content, decided per region/chapter.
- Every enemy attack has a **visible telegraph** (shape + timing in
  data) before active frames. No un-telegraphed damage.
- Enemies have **elemental weaknesses and resistances** and defensive
  patterns that encourage particular combo routes and different
  approaches per enemy type.
- An **enemy type** is the unit of knowledge: analysis progress,
  bestiary entry, weakness/resistance table, basic stats, and exact
  locations (§5.4) all key to the type's stable ID. Individual spawned
  enemies are instances of a type (or of a rare variant of a type,
  §5.5); instance state (health, AI, level) never overwrites type
  knowledge.

### 5.2 Enemy levels and regional scaling

- **Enemy levels are always displayed above enemies.**
- Enemies **scale with the protagonist's level, within each region's
  minimum and maximum levels.** Region definitions carry the min/max;
  spawn logic clamps scaled level to the region band. Returning to an
  early region and entering a late region early must both behave
  predictably under this rule — both directions are test cases (§13).
- Exact scaling formulas are undecided (§15); the clamp structure is
  canon, the numbers are data placeholders.

### 5.3 Bosses

- **Main bosses** are part of the fixed story, can reveal major
  memories/abilities, and **scale with the protagonist's level**.
  Chapter endings vary: boss fights, major revelations, dramatic world
  changes, significant changes to the protagonist.
- **Optional bosses** exist outside the main story, hidden in the world
  or in optional dungeons, and can be encountered early. **Everything
  scales, including optional bosses (2026-12-25, superseding fixed
  difficulty):** they scale with her level (within/above the regional
  band) plus a data-driven **level offset**, with mechanics and hostile
  environments providing extra danger. **Environmental warnings** indicate
  dangerous encounters — warning placement is level-design data, and an
  optional boss without its warning is a content bug.
- Bosses use the enemy framework with phase lists in data, distinct
  attack patterns, bigger telegraphs; some require particular elemental
  skills, some encourage specific combo strategies. "Require" must be
  checked against the fixed-element loadout the player can actually
  have at that story point (§13 data validation).
- Defeated bosses **never respawn**, including after sanctuary rests.
  Boss-defeated state is permanent save state.
- Known story bosses (canon, details in gdd-canon.md): the religious
  organization's previous leader (multi-phase, Chapters 6–10,
  enhancements progressively revealed) and the final boss, the outside
  entity controlling the Supreme God's corrupted corpse. The full boss
  roster is undecided (§15).

### 5.4 Gradual analysis and the bestiary (Q186–Q191)

- Enemy weaknesses/resistances are **not automatically revealed**, and
  **there is no separate scan button** unless later decided. Do not add
  scan input, scan UI, or any shortcut that bypasses attacking.
- **Q186 — attacking gradually analyzes.** Landing attacks on an enemy
  builds analysis progress for its enemy type over repeated hits; it is
  not an instant reveal on first contact. Damage reactions (weak/
  neutral/resisted, from the skill's fixed element against the type's
  weakness/resistance table) remain legible per hit — damage-number
  styling, enemy hit reaction, and sound cue all read the same
  classification, with shape/colour/pulse redundancy (never colour
  alone, §9.3) — so the player learns by hitting and observing while
  analysis accumulates.
- **Q187 — fully analyzed means highlighted and recorded.** When a
  type's analysis completes: (a) its weakness is **highlighted on the
  enemy** in combat from then on, and (b) the knowledge is
  **permanently recorded in the bestiary**. Permanence is save state:
  it survives rests, deaths, region changes, and save/load, and is
  never re-locked or decayed. Partial analysis progress is also
  persistent per enemy type (otherwise "gradual" could not span
  encounters); its exact increments, threshold, and whether different
  elements/attack kinds advance it differently are tuning data to be
  decided (§15), not invented constants.
- **Q188 — bestiary only outside combat.** The bestiary can be opened
  only when not in combat. Entering combat closes/unavailable-gates
  it; there is no in-combat bestiary peek, pause-screen exception, or
  HUD entry point unless a later decision creates one. What counts as
  "in combat" for this gate must reuse the same combat-state
  definition as other systems, not a second ad-hoc check.
- **Q189 — entry contents.** A fully analyzed type's bestiary entry
  shows its **weaknesses, resistances, and basic stats**. Basic stats
  are read from the enemy-type definition (the same data combat uses),
  so the entry can never disagree with the simulated enemy; which
  stats count as "basic" is a UI/data decision (§15), but the entry
  must not expose hidden internals beyond that agreed set. Types not
  yet fully analyzed do not show undiscovered weaknesses/resistances/
  stats through the bestiary — the bestiary records knowledge, it does
  not grant it.
- **Q190 — exact locations (clarified 2026-12-25).** Entries show
  **region + named spawn areas + spawn conditions** (dungeon depth band,
  corruption state, story phase) where the type can be found — specific
  enough to hunt it, but **never misleading fixed pinpoint points**
  implying a guaranteed spawn, and never fixed "rare points" for rare
  variants (they are random replacements). Location data belongs on the
  enemy-type definition as references to region/settlement/dungeon/area
  IDs plus condition data (§10.3), validated to resolve; spawn placements
  and bestiary locations disagreeing is a data bug (§13.2). "Somewhere in
  the North" does not satisfy Q190; neither does a fake exact dot.
- **Q191 — no defeat counts.** Bestiary entries show **no defeat/kill
  counts**. Do not add a per-type defeat counter to the entry, and do
  not add one to save data for bestiary purposes; analysis progress
  and fully-analyzed state are the only per-type knowledge state.
- Because elements are fixed per skill, analysis is also skill-choice
  information: the player learns which of their three skills an enemy
  fears by using them. Tutorials/challenges (§3.5) should teach this
  loop; exact tutorial content is undecided.
- Bosses: canon Q186–Q191 are stated for enemies. Whether bosses are
  analyzable/bestiary-listed, and whether a weakness highlight applies
  to them, is **not specified** — do not assume either way (§15). The
  data shape must accept a later yes without rework, and a later no
  must not leave a boss entry shell in the UI.
- Rare variants (§5.5) share their base type's analysis/bestiary
  knowledge unless a later decision gives them separate entries; do
  not invent a separate variant entry (which would also risk becoming
  the marker Q196 forbids). Whether attacking a variant advances the
  base type's analysis is a decision to confirm with the variant
  implementation ticket (§15).

### 5.5 Rare variants (Q192–Q200; Q200 decided yes)

- **Q192/Q193 — different and stronger.** A rare variant is a distinct,
  stronger version of a normal enemy type with a different appearance.
  It is a variant definition layered on the base enemy type (§10.3),
  not a new species/enemy type and not a boss.
- **Q194 — random replacement, ~5%.** Where eligible, a rare variant
  **randomly replaces a normal enemy spawn** with roughly a **5%**
  chance. The rate is tunable data centred on ~5%, rolled per eligible
  spawn at spawn/generation time (seeded where the dungeon seed
  governs reproducibility, §7.5), never a guaranteed quota and never
  player-triggered.
- **Q195 — better rewards.** A rare variant gives **more XP and better
  materials** than its normal counterpart. Reward multipliers/tables
  are variant data (§6.3); the XP still counts as combat XP (§6.1).
- **Q196 — readable subtle visual difference, no marker (clarified
  2026-12-25).** Identification is by appearance only: a **readable**
  subtle glow and/or colour shift (glowing eyes, altered palette). There
  is **no marker** — no icon, nameplate change, level-display change,
  outline, sound sting, or bestiary flag that announces "rare". The
  difference must be genuinely perceptible at phone size in combat
  lighting (§9.3), with shape/glow redundancy, not colour alone: subtle
  means unlabelled, not invisible. Enemy level display (§5.2) behaves
  exactly as for a normal enemy.
- **Q197/Q198 — where they appear.** Rare variants randomly replace
  normal enemies **in their regions** (Q193/Q194) and, **in dungeons,
  only on deeper levels** (Q198) — never on shallow dungeon levels. The
  depth threshold that counts as "deeper" is dungeon-profile data;
  spawn logic must make a shallow-dungeon variant impossible, not merely
  unlikely.
- **Q198/Q199 — stronger with depth.** Variant strength scales with
  dungeon depth: the deeper the level, the stronger the variant
  (on top of the dungeon's own depth scaling, §7.5). Scaling inputs
  are data (depth, base type, region band where applicable); exact
  formulas are balance placeholders (§15). A variant must remain
  beatable with the loadout obtainable at that story point — strength
  is a challenge spike, not a wall, and its telegraphs stay readable.
- **Q200 — DECIDED YES (Neonyne, 2026-12-25): unique material drops.**
  Rare variants can drop **unique materials rarely** (low-chance tuning
  data) — materials found nowhere else — on top of more XP and better
  ordinary materials (Q195). No progression step may require grinding
  rare variants for them; the drop is a surprise, not a farm gate.

---

## 6. Progression and rewards

### 6.1 Levels and experience

- Traditional character levels. Leveling improves **health, attack
  power, energy, and mobility**.
- Experience is awarded through **combat, exploration, quests, and
  dungeon completion** — four distinct XP sources, each independently
  tunable and testable. No other XP source is assumed.
- Exact XP curve and stat formulas are undecided (§15): data
  placeholders behind a level-curve definition, never constants buried
  in code.

### 6.2 Progression state separation

These progression systems are independent and stored independently;
none may silently pay for another:

| System | Grows by | Managed where |
|---|---|---|
| Character level | XP (combat/exploration/quests/dungeons) | automatic |
| Skill trees (Offensive/Defensive/Mobility) | upgrade materials (source rules per reward data) | sanctuary for resets; viewing per UI design |
| Ultimate upgrades | separate track (duration/damage/self-damage) | separate from skill trees |
| Major abilities (5–7) | major memories | permanent once unlocked |
| Normal skills / elements | fixed story points, remnants, relics, memories | story/world events |
| Crystal upgrades | dungeon/optional-boss rewards | reward data |

### 6.3 Rewards — no conventional gear

- **There is no conventional weapon/armor equipment system**: no gear
  inventory, slots, equip screen, or gear stat modifiers, in UI, save
  data, or balance assumptions.
- Optional boss rewards: unique crystal skills or abilities (see the
  open integration question in §3.2) and rare materials for skill-tree
  upgrades.
- Dungeon boss rewards: crystal upgrades and upgrade materials (§7.5).
- Rare variants (§5.5) award more XP and better materials than their
  normal counterpart (Q195), and can drop **unique materials rarely
  (Q200, decided yes)**.
- Reward definitions reference crystal-upgrade/material IDs only.
  Data validation rejects reward entries that reference weapon/armor
  item types, so gear cannot creep back in through content.

---

## 7. World, species, sanctuaries, dungeons

### 7.1 One continent, five regions (World Q1–Q50)

- The world is **one continent surrounded by oceans**, explored as an
  open world: beautiful but corrupted — stunning landscapes, twisted
  forests, ruins reclaimed by nature, ancient cities, strange animals,
  areas where reality behaves differently. The continent has
  **mountains, lakes, and inland seas**, **varied climates**, and
  **corruption distortions** (places where corruption warps land,
  weather, or reality itself). These are geography/presentation data
  per region and sub-area, not separate worlds or instanced maps.
- **Five regions** structure the continent. Region names are undecided
  (§15); the directional identities and characters below are canon:

  | Region | Canon character |
  |---|---|
  | **North** | Forest, snow, and ruins |
  | **South** | Badlands, warm forest, and abandoned kingdoms |
  | **East** | Mountains, valleys, and fortresses |
  | **West** | Coast, plains, and settlements — the starting region |
  | **Center** | The ruined divine capital and its surroundings; the most dangerous place in the world |

- **Center:** the **ruined divine capital** stands at the continent's
  center and is the **most dangerous place in the world**. Its danger
  is expressed through region level band (§5.2), corruption state,
  enemy/boss placement, and story gating — not through a hard level
  lock alone. It is a distinct place from the abandoned kingdom's
  ruined capital in the West (below); never conflate the two capitals
  in content, IDs, or map labels.
- **Kingdoms and villages are scattered** across the continent:
  small kingdoms, isolated villages, religious communities, and
  competing organizations survive amid dangerous uninhabited areas,
  abandoned cities, and monster territories. Settlements and kingdoms
  are data (§10.3) placed within regions; a settlement's region does
  not make that region its species' or kingdom's exclusive territory,
  and borders/politics between kingdoms are **not canon** until
  decided (§15).
- Each region definition carries: identity/stable ID, canon character
  (above), climate/corruption-distortion profile, enemy level
  **minimum/maximum** band (§5.2), settlement/kingdom/sanctuary/
  dungeon/boss placements, environmental-warning placements for
  optional bosses, story-unlock gating (§7.1.2), map-fragment coverage
  (§7.1.3), and presentation profile (palette, ambience, corruption
  state). Exact boundaries, sub-area layout, and names are content
  decisions, not assumed here.
- Streaming/chunking is a technical requirement of one-continent
  open-world scope on the reference device (§10, §12): region content
  loads/unloads without simulation hitches, region transitions are
  physical travel (§7.1.2), and sanctuary fast travel (§7.4) is a
  supported transition, not a debug teleport.
- Human knowledge of the gods is distorted; contradictory divine
  history is uncovered through exploration, ruins, artifacts,
  conversations, memories, and story/boss events. Lore delivery hooks
  (ruin/artifact/conversation/memory triggers) are world-content data
  tied to story flags (§8), so lore cannot contradict canon state.

#### 7.1.1 The West: Western Awakening Battlefield — first area (Chapter 1, Ashes of the West)

- Elyra **awakens on the Western Awakening Battlefield**, near an
  **abandoned kingdom that was wiped out by corruption centuries
  ago**, among the remains of thousands of soldiers. This is the Arc I
  opening location (§8.1), the player's first explorable area, and the
  **Phase 1A first-area slice / current gate**: awakening spot, first
  sanctuary, route marker, Nia + Maren Holt introduction, damaged/locked
  crystal system, **Dawnbrand Arc** unlock, and the **corrupted battlefield
  remnant** boss. Keep it small and reusable: battlefield ground/war remains/
  soldier-remain clusters/nature reclaiming the field as tiles + props,
  distant ruined kingdom as background layers (not the whole capital yet),
  readable paths/combat space. Exact layout/dimensions, sanctuary
  appearance, boss design/attacks, unlock presentation, weather/time/final
  palette remain open (§15).
- That kingdom's remains include a **huge ruined capital and ruined
  villages in classical marble** architecture — the West's signature
  ruin style, distinct from the divine capital at the Center.
- The West is **mostly peaceful, with dangerous pockets**: the
  starting region's level band, enemy density, and corruption state
  must read as survivable-with-threats, with the dangerous pockets
  (and any optional-boss warnings, §5.3) placed as deliberate
  excursions, not ambient walls.
- **Scavengers and explorers** work these ruins — the West's living
  presence alongside its settlements. They are NPC/content hooks
  (conversations, lore, map fragments §7.1.3, quests §7.3); their
  factions, names, and politics are not canon until decided.

#### 7.1.2 Travel, region unlocking, fast travel

- **Physical travel** connects the continent: **roads** (safer, legible
  routes between settlements), **natural routes** (passes, valleys,
  coastlines, lake/inland-sea shores), and **dangerous shortcuts**
  (shorter paths through hazardous or corrupted ground). Route type is
  level-design data with an intended risk profile; a shortcut must be
  genuinely more dangerous than the road it bypasses, and a road must
  remain traversable without combat gating beyond its region band.
- **Regions unlock through the story.** A region's availability is
  gated by story flags (§8.2): the fixed chapter structure decides
  when each region opens. Gating must be diegetically presented
  (blocked pass, corruption barrier, guarded crossing, etc. — exact
  presentation is content) and must never soft-lock the player out of
  already-unlocked regions or their sanctuaries. The **order** in
  which regions unlock is story content to be decided with the
  chapters (§15); no assistant-proposed route order is canon.
- **Fast travel is through sanctuaries** (§7.4): between discovered
  sanctuaries only, complementing — never replacing — physical travel.
  Fast travel does not unlock a region: travelling to a sanctuary
  requires that sanctuary to have been discovered by physically
  reaching it in an unlocked region.

#### 7.1.3 Illustrated map and reconstruction

- The world map is an **illustrated map** that **reveals as the player
  explores**: explored areas are drawn in; the map is a record of
  where she has been and what she has learned, not a satellite view
  granted up front.
- **Map fragments** reconstruct the map beyond exploration: fragments
  are obtained from **NPCs, explorers, and landmarks**, and each
  fragment fills in its covered area as reconstructed knowledge.
  Fragment source and coverage are data (§10.3); a fragment from an
  NPC/explorer is a content grant tied to flags (§8.2), and a landmark
  fragment is earned by reaching/observing the landmark.
- **Unexplored areas show only rough outlines** — coastline/region
  shape without detail, settlements, or points of interest. The map
  must distinguish three states per area: rough outline (unknown),
  fragment-reconstructed (known second-hand), and explored (known
  first-hand). Exact visual treatment is art/UI design; the three
  states and their sources are canon.
- Map state is permanent save state (§11): exploration reveal and
  collected fragments never reset on rest or death. The map does not
  mark rare variants (Q196), does not reveal enemy weaknesses
  (§5.4), and shows bestiary exact locations (Q190) only as entry
  text/references unless a later decision links them onto the map.

### 7.2 Divine civilization and corruption (world-state background)

- Divine civilization: Supreme God, lesser gods with individual
  domains, and competing factions — **Protectors** (humanity deserves
  to survive and develop independently) vs **Purists** (humanity is
  flawed/dangerous, unworthy of continuation). Both believe they are
  justified; never present the conflict as simplistic good vs evil.
  **Working-canon proposal (§22.3):** Supreme God **Aevon**; Protectors
  Seraphine (Radiance/humans), Sylune (Verdance/beastfolk), Lirien
  (Tide/memory), Bramok (Stone/dwarves); Purists Ashkar (Ember/dragons),
  Thalor (Storm/freedom), Morvain (Frost/elves), Vexara (Void/no
  species). Build from it labelled as a proposal. Geographic extent of
  church influence and detailed faction/kingdom politics remain
  **not canon** (§15).
- The Supreme God still exists but cannot intervene normally, having
  sacrificed their power to preserve the world from collapse; the
  sacrifice may have answered something worse. They carry guilt and
  believe humanity should eventually surpass the gods.
- Corruption predates the Divine War, came from outside the world, and
  was unknowingly awakened by the gods. The outside entity wants to
  consume/transform the world into something like its own dimension,
  manifesting through invisible corruption and dimensional rifts.
  Corruption state of places/sanctuaries is world state (§7.4), driven
  by story flags and cleansing events.
- These are lore constraints on content and naming, not systems to
  simulate. The entity's exact origin/identity and whether it can
  return after the ending are undecided (§15); do not write content
  that answers them.

### 7.3 Quests

- Quests exist as an XP source (§6.1) and as story/world content.
  Quest state is flag-driven (§8.2): offered/active/completed states
  keyed by stable quest IDs, with prerequisites and rewards as data.
- Canon does not define quest types, counts, or a quest-log design.
  Do not invent a quest taxonomy; build the flag/reward plumbing and
  let content decisions fill it.

### 7.4 Sanctuaries

Sanctuaries are important safe locations with exactly these canon
functions:

- **Healing** the protagonist.
- **Repairing** the protagonist/crystals.
- **Saving** progress.
- **Managing skills.**
- **Resetting skill-tree upgrades** (only here, §3.7).
- **Fast travel** between discovered sanctuaries.

Rules:

- Some sanctuaries are **corrupted and must be cleansed**; cleansing
  permanently restores the sanctuary as a safe zone with all functions.
  Story events can threaten otherwise safe sanctuaries. The cleansing
  mechanic itself is not specified in canon — do not invent it; the
  corrupted/cleansed/threatened states and their function gating are
  the framework contract.
- **Resting at a sanctuary respawns all regular enemies. Defeated
  bosses never respawn.** Respawn scope is regular enemies only;
  sanctuary discovery, cleansing, boss defeats, memories, and story
  flags are permanent and never reset by resting.
- **Respawn radius/timing anti-farm rules (2026-12-25; values are
  data):** enemies never respawn inside a sanctuary's safe radius, in
  sight, or on top of the player; resting re-triggers respawn only after
  a minimum time and/or after leaving the radius and travelling a
  minimum distance, so rest-looping cannot farm the same spawns or
  re-roll rare variants instantly; near-sanctuary spawn points stay
  clear until the player leaves the area.
- Sanctuary count and locations are undecided (§15). Sanctuary
  definitions are data: stable ID, region, initial state
  (clean/corrupted), discovery state, fast-travel links.
- **Death (2026-12-25): always back to the last sanctuary**, everywhere.
  Dungeon progress is lost; story, crystal (unlocks/upgrades/major
  abilities), and bestiary/analysis progress are kept; defeated bosses
  stay defeated. No death-to-hub.

### 7.5 Procedural optional dungeons

- Optional dungeons are procedurally generated from **handcrafted
  rooms in randomized arrangements** — never completely random
  geometry. Rooms are reusable authored modules with declared
  connectors, encounter/reward hooks, and depth suitability.
- **Difficulty increases with depth**: deeper areas hold stronger
  enemies and better rewards. Depth is a first-class generation and
  scaling parameter.
- **Rare variants live here, in the deeper levels only** (§5.5,
  Q194/Q197): eligible normal spawns at or below the dungeon
  profile's "deeper" depth threshold may be replaced by a rare variant
  (~5%), stronger the deeper it appears (Q198/Q199). Dungeon
  generation owns the replacement roll so a seed reproduces the same
  variant placements (§13); shallow levels and the open world never
  roll. Dungeon definitions therefore carry: depth range, deeper-
  threshold, eligible enemy types/variants, and variant reward data —
  with rare unique-material drops (Q200 decided yes).
- A **final boss guards the deepest reward room**. Some dungeons have
  unique bosses; rare bosses may recur across multiple dungeons.
  Optional bosses may also appear in dungeons (§5.3).
- Rewards: **crystal upgrades and upgrade materials only** (§6.3).
- **Death always returns her to the last sanctuary (2026-12-25).**
  Dungeon progress (rooms/depth/run state) is lost; story, crystal, and
  bestiary progress are kept.
- **Dungeon rules are data-driven (2026-12-25):** room categories/pools,
  connectors, depth bands, deeper-level threshold, per-depth enemy/
  variant scaling, and per-depth reward tables are dungeon-profile
  data, validated and seed-reproducible; new dungeon types are new
  profiles, not new code.
- Generation rules, room categories, depth bands, and reward tables are **data-driven dungeon-profile data** (2026-12-25). The
  framework contract is: seeded generation from room modules,
  reproducible from seed for bug reports (§13), with validation that a
  generated dungeon is completable (reachable deepest room/boss, no
  soft-locks) before it is presented to the player.

### 7.6 Species and peoples (World Q1–Q50)

- **5–6 species:** **humans, elves, beastfolk, dwarves, dragons, and
  artificial beings.** (Whether artificial beings count as a sixth
  species or a separate category is the open edge of the count; the
  roster itself is canon. Do not add a seventh people or drop one
  without a decision.)
- **Origins:** each natural species was **created by a different god**
  for a purpose. **Artificial beings are the exception**: they came
  **later**, created by **ancient civilizations using divine
  technology** — not directly by a god. The protagonist is an
  artificial being (§2); her specific creator remains unknown and is
  not settled by this general origin.
- **Purposes exceeded:** the species **outgrew the purposes** their
  creators made them for. During the divine war they took **varying
  allegiances**, and some **rebelled** against their creators. Their
  fates and homelands since then **vary by species and community** —
  species history is story/lore content keyed to flags (§8), and no
  species is written as a single monolithic bloc with one allegiance.
- **Corruption's toll:** some beings have been **consumed by
  corruption and become irreversibly monstrous**. For those already
  consumed there is **no cure and no reversal** — content must not
  offer one. The protagonist can **slow or stabilize early
  corruption** in a being not yet consumed, but she **cannot reverse**
  it. Framework-wise this is a story-state distinction
  (early/stabilizable vs. consumed/irreversible) on NPC/enemy content
  data, driven by flags; it is not a repeatable cleansing mechanic,
  a corruption meter, or a cure quest template unless later decided.
- **Broad identities** (tendencies, not uniforms — individuals and
  communities vary, and identity never hard-codes allegiance):
  - **Elves** — magical scholars.
  - **Dwarves** — engineers.
  - **Beastfolk** — tribal warriors.
  - Humans, dragons, and artificial beings have no single broad
    identity stated in canon; do not invent one as a species trait.
- **Distribution (the only canon geography of peoples):**
  - **Humans and beastfolk are widespread** across the continent.
  - **Elves and dwarves are isolated** — withdrawn/remote communities;
    *where* exactly is not canon.
  - **Dragons are rare and hidden in the East's mountains.**
  - **Artificial beings are scattered** — no homeland, no concentration.
- **NOT canon — assistant proposals:** any more specific arrangement —
  elves concentrated in one named region, dwarves under a named
  mountain range, beastfolk holding a named territory, **dragon
  houses**/lineages/courts, a god assigned to each species by name or
  domain, the church's influence mapped region by region, a fixed
  region-visit route, or detailed kingdom/faction politics — is an
  **assistant proposal, not canon**. Such material must be labelled as
  proposal wherever recorded and must not be hard-coded: species data
  carries distribution *character* (widespread/isolated/rare-hidden/
  scattered) and settlement placements as content references, never an
  exclusive-territory field; no region definition may declare an
  owning species; no dragon content may assume houses exist.
- Species are data (§10.3): stable ID, origin (creating god reference
  left neutral until decided, or ancient-civilization/divine-tech for
  artificial beings), broad identity where canon states one,
  distribution character, and corruption-state hooks. NPC/enemy
  definitions reference a species where applicable; enemy types
  derived from consumed beings (§5.1) record that origin without
  implying they can be restored.

---

## 8. Story architecture

### 8.1 Fixed 15-chapter structure

The main story is fixed and authored: **15 major chapters, 3 arcs, no
player-choice branching.**

- **Arc I — Awakening (Chapters 1–5):** Chapter 1, **Ashes of the West** —
  Elyra awakens on the Western Awakening Battlefield near the abandoned
  marble kingdom (§7.1.1); meets **Nia** and travelling healer **Maren
  Holt**; first sanctuary; crystal system damaged/partly locked;
  **Dawnbrand Arc** unlocks; boss: corrupted battlefield remnant. Then
  discovers the world, learns to survive, restores some abilities, and the
  identity mystery begins. The Phase 1A slice of this chapter is the
  current gate.
- **Arc II — Revelation (Chapters 6–10):** divine civil war and
  forgotten history uncovered; religious organization investigated;
  her connection to divine civilization and original purpose revealed.
  The previous church leader boss fight occurs in this arc.
- **Arc III — Truth (Chapters 11–15):** underlying catastrophe and the
  truth of her creation; consequences of the gods' actions; outside
  entity and Supreme God confronted; corruption resolved; final loss
  of powers and epilogue (§2.3).

**Working-canon proposal (§22.6):** chapter-by-chapter beats for all 15
chapters, region-unlock order West → South → East → North → Center, skill
unlocks Ch.1/2/4, ultimate Ch.9, major abilities Ch.3/5/6/7/8/11. Chapter
definitions are data (stable ID, arc, entry/exit story flags, unlock
grants, region-unlock grants (§7.1.2), boss/memory hooks) so content can
be authored — and the proposal revised — without code changes. Implementers
author from §22.6; they do not invent further chapter content beyond it
without a decision.

Canon story beats the architecture must support (full detail in
gdd-canon.md §11–§13; summarised here only as system hooks):

- Young girl: brave/stubborn, names the protagonist, travels with her
  early, **dies early sacrificing herself**; grief is processed
  gradually (memories, relationships, grave visits, eventual
  acceptance). Requires companion presence/absence states, grave
  location state, and memory/dialogue hooks keyed to story flags.
- Travelling healer: recognises the crystal system and her depiction
  in forbidden texts (ultimate weapon of divine civilization); leaves
  on a divine-ruins mission; joins the religious organization for
  forbidden knowledge; disappears; returns partially corrupted in a
  critical chapter, lies, then confesses. Requires NPC state machine
  across chapters, not one-off cutscene flags scattered in code.
- Religious organization: centralized church, one supreme leader,
  members split over her (holy weapon / abomination / object of study
  or capture / key to restoring the world). Previous leader: secretly
  divinely enhanced human, attempts capture/control, killed by her in
  the Chapters 6–10 multi-phase boss fight. Successor: woman in her
  30s, calm/intelligent/diplomatic/elegant, secretly supported her,
  remains in power through the ending as a recurring political ally
  with a protective older-sister-like relationship; never directly
  tells her her purpose. Church fractures after the leader's death.
  Requires faction/organization state and recurring-NPC relationship
  state driven by flags.
- Final boss/ending: entity-controlled Supreme God's corrupted corpse;
  fragments of the Supreme God's consciousness trapped inside; after
  defeat, corruption leaves the body and the Supreme God briefly
  speaks (regret, guilt, belief humanity should surpass the gods,
  sorrow at her burden; tells her she was created to kill them and
  they had waited — **without establishing the Supreme God as her
  creator**). She hesitates, then kills them to protect the world.
  Then §2.3 applies.
- Species history (§7.6): created purposes exceeded, divine-war
  allegiances and rebellions, varied fates/homelands, and beings
  consumed irreversibly by corruption are revealed through
  exploration/lore, not exposition dumps. Requires species/faction
  lore hooks keyed to flags, early-vs-consumed corruption states for
  the beings she can only slow/stabilize (never reverse), and content
  discipline: no dragon houses or species territories; god assignments only as §22.3 proposals,
  church-influence geography, or kingdom politics presented as canon
  until decided (§15).

### 8.2 Quest/story flags

- A single flag system is the spine of story state: chapter progress,
  skill/element unlock grants, memory grants, region unlocks,
  sanctuary cleanse/threaten events, NPC states, faction state,
  corruption state (including early/stabilized vs. consumed, §7.6),
  boss defeats, map-fragment grants (§7.1.3), and ending state are all
  flags with stable IDs. Analysis/bestiary knowledge (§5.4) and map
  exploration reveal are progression state, not story flags, so
  optional exploration can advance them without touching the fixed
  story.
- Flags are set by authored events (chapter beats, boss defeats,
  relic/memory recovery, cleansing) and read by world content,
  dialogue, presentation, and gating. Content must not branch the main
  story: flags record *where the fixed story is*, not player-chosen
  alternatives. Optional content (dungeons, optional bosses, quests)
  may set its own flags provided they cannot alter main-story outcomes.
- Flag definitions are data with validation: every flag referenced by
  content exists; every gating flag has a reachable setter; no flag
  contradicts a canon constraint (e.g. a flag that re-locks a major
  ability or respawns a boss fails validation, §13).
- **Ink (§10.5)** may author dialogue/story text and presentation flow
  for Phases 4–6, but the main story remains fixed and authored with no
  player-choice branching. Ink variables/choices must not become a second
  story-state authority: chapter/quest/encounter/unlock data stays in the
  JSON content packs and flag spine unless a deliberate migration ticket
  moves a named slice and updates validation/save tests.

### 8.3 Tutorials and combat challenges

- Tutorials and combat challenges teach the combo system (§3.5) and,
  by extension, weakness discovery (§5.4) and gauge/repair management.
  They are content built on the same combat/flag systems, gated by
  story flags so teaching lands when the relevant skill/ability
  unlocks. Exact tutorial/challenge content is undecided.

---

## 9. Presentation: isometric camera for now (side parked), sprite-part rig, sorting

### 9.1 Isometric dimetric presentation — only current camera (updated 2026-12-26)

- Fixed **isometric dimetric** camera angle (2:1 ground-diamond logic;
  side camera is parked as a later authored option, §9.1a, and is not
  demo/first-area scope), smooth follow with dead-zone, slight
  look-ahead toward facing, bounds clamping per region/interior. No
  free rotation in v1 — direction count and sorting depend on it.
  **Cinemachine (§10.5)** may implement follow, bounds, shake/impulse,
  and authored blends inside that fixed isometric presentation; it does
  not revive the parked side camera or authorise free rotation.
- Environment/props may be 3D with pixel-style shading or sprites,
  provided sorting/readability rules (§9.3) and the performance budget
  (§12) hold. Character presentation is the sprite-part rig (§9.2).
- Beautiful-but-corrupted world direction: strong contrast between
  stunning environments and horrifying inhabitants/corruption.
  Elements, telegraphs, and effects must not blend into environments
  or each other. The five regions (§7.1) each carry a distinct climate/
  palette identity (snowy North, badland/warm South, mountain East,
  coastal-plain West with classical-marble ruins, ruined divine
  Center) so region identity reads at a glance, with corruption
  distortions as a deliberate visual break from the local norm.
- The map screen is an **illustrated map** (§7.1.3): hand-drawn style,
  rough outlines for unexplored areas, fragment-reconstructed areas
  visually distinct from explored ones. It is presentation of map
  state, never a second source of truth about the world.


### 9.1a Side camera — parked (future option only, 2026-12-26)

Neonyne updated the decision on 2026-12-26: "keep isometric for now."
**Isometric dimetric is the only current camera** (exploration,
traversal, combat, dungeons, sanctuaries, bosses, story, dialogue).
**Side camera is parked as a future option only.** Do not design or
implement side segments, transitions, lane movement, or profile sprite
sets in the first area/demo or any current phase, do not pre-build art
or staging for it, and create no current tickets for it. If it is ever
revived, that is a fresh design decision on Neonyne's explicit go at
that time — no earlier dual-camera design is carried as current spec.

### 9.2 Directional sprite-part rig

Goal: fluid multi-angle animation without frame-by-frame sprite sheets
for every action.

**Approved direction (2026-12-26): HD pixel art.** Neonyne approved
the pixel-art protagonist sheet
(`imagine_media/media-generation-edit-the-first-image-into-much-0-3a3a24c0-8bd3-4290-b02b-4246c1ccd75e.webp`)
and asked for it to be implemented into the game; implementation is
in progress. The sheet's 12 small directional poses are style/
identity reference — production target remains **16 directions**.
Simple concept sheets exist for the other major characters
(girl+healer, church leader+successor, Supreme God+entity), mapped
in `art-audio-ui/asset-manifest.json`; batch art per character only
after Neonyne approval for that character.

**Consistent art per character is a hard rule** (Neonyne
2026-12-26): each character keeps the same face, hair, outfit,
colours, and proportions across directions, expressions, animations,
concept, sprite, and UI portrait — no drift between poses. Enforced
by the research playbook (`research/pixel-character.md`, distilled
in skill `eclipsia_game_dev`): per-character identity sheet with
five anchors and do-not-change list, cardinal turnaround lock before
diagonals, shared guide rows, palette ramps, one PPU, foot-centre
pivot, selective 1 px outline, one light direction, separate shadow,
integer scaling/nearest-neighbour, mirroring only after asymmetry
audit. **Pixel scale (decided): hero body 48×72 px in a 96×128 px cell
  (128×160 for wide skill/ultimate poses), one PPU game-wide (48 PPU),
  foot-centre pivot stored in metadata** — no per-character PPU/canvas drift.
  Elyra anchors: short white/silver bob, halo/crescent,
black/purple/gold robot gothic armour-cloth, red core/eyes, separate
floating shards, no blue/teal. All assets align to this style guide
(same pixel density, hard edges, palette, silhouette); no mixed art
styles — anything that cannot match is not shipped as first-area art;
production assets, not placeholders, are the Gate 1A standard. Readability QA at POCO size: 50%/25%, silhouette,
grayscale, busy background, glance, colour-vision, sunlight,
16-direction turn, FPS/thermal.
- **Official 2D package layer (§10.5):** 2D Animation, Sprite, PSD
  Importer, and Aseprite Importer support the sprite-part/rig and Phase 7
  art pipeline; Tilemap Editor + Tilemap Extras support isometric
  first-area, region, and dungeon authoring. **2D Pixel Perfect** owns
  integer-scaling/camera snap presentation at the decided **48 PPU**;
  it does not change sprite scale, foot pivots, direction count, or
  sorting. Import/presentation defaults must preserve white/light-screen
  readability: binary/clean alpha, point filtering, no fringe/halo from
  compression or mipmaps, contact shadow/selective outline where needed,
  and QA on white, warm marble/stone, dark, checker, and battlefield
  backgrounds. Bare pure white behind pale sprites/portraits is avoided
  unless the treated presentation still reads at POCO size.

- Character = layered sprite parts: shadow, legs/boots, black/purple/gold
  robot gothic armour-cloth, arms, head/short white-silver bob,
  cape/cloth panels, gold halo/crescent ornament, red core, floating
  crystal shards (locked reference, §1). Each part has directional variants; **16 directions** is the
  retained technical direction (asset cost accepted; scripted
  generation + production-asset integration; placeholder art may only
  support isolated testing and must not define the Gate 1A slice).
- A hidden rig (bone transforms) drives part position/rotation/scale;
  facing quantises to the nearest direction set while the rig
  interpolates pose continuously — this is what sells fluidity.
- Poses are data (idle, run, dash lean, skill casts per crystal form,
  hurt, critical-health aggression, ultimate transformation, death),
  defined as rig keyframes + part swaps, blended by combat/story
  state. Hair/cape get simple spring sway from velocity.
- Crystal shards and transformation forms are rig/VFX-layer objects
  anchored to body sockets, never baked into body sprites; shard orbit
  and form assembly are procedural presentation, hits stay in the
  simulation. Ultimate transformation swaps armor/part sets and shard
  presentation as one state change; post-ultimate body damage is a
  visible part/state overlay until repaired.
- Canonical appearance (§1) governs part design. Simplify tiny
  filigree/detail for phone-size readability; white/silver bob, red
  eyes/core, black/purple/gold armour-cloth, halo-crescent ornament, and
  cape/cloth panels are the dominant readable shapes.
- Validation spike: approved pixel protagonist in game, 16
  directions, run + one skill cast + dash, judged from device
  screenshots/video at Gate 1A (identity consistency + readability
  + 120 FPS thermal). Fallback if sorting/parts look wrong:
  low-poly 3D hero with pixelation shader, same combat framework
  underneath — only with Neonyne approval, since pixel direction is
  now approved. Concept picture before modelling/building where
  practical; licence recorded per asset; free assets only, and only
  where they fit the theme (recoloured/reworked). Level/VFX,
  combat/movement, and upgrade/optimization numbers come from the
  research playbooks / `eclipsia_game_dev` skill, cited in ticket
  acceptance checks.

### 9.3 Sorting and readability

Sorting is a first-class system:

- Fixed **depth bands**: floor decals → ground telegraphs → shadows →
  characters/enemies (Y-sorted within band) → crystal forms/
  projectiles → foreground VFX → damage numbers → UI. Enemy level
  display and weakness-reaction feedback live in the UI/feedback bands
  and must remain legible over combat VFX.
- Within the character band, sort key = world Y (feet position) with
  part offsets inside the rig; effects never render over the caster's
  head unless the skill data marks them foreground.
- Floors/ground stay low-contrast where combat happens; telegraphs and
  weakness reactions use shape + colour + pulse (never colour alone);
  enemy silhouettes distinct at a glance; optional-boss environmental
  warnings readable before engagement.
- **Fully-analyzed weakness highlight (Q187)** is a persistent on-enemy
  presentation state once analysis completes: legible over combat VFX,
  shape+colour redundant, and distinct from telegraphs, level display,
  and hit reactions so the four signals never read as one another.
  Partial analysis may show progress feedback, but must not pre-reveal
  the weakness itself.
- **Rare-variant appearance (Q192/Q196)** is a part/palette variant of
  the base enemy's sprite set (e.g. glowing eyes, altered colours):
  perceptible at phone size, unlabelled by any UI, and achievable
  without a second full directional set per variant where palette/part
  swaps suffice — variant art cost is part of the §12 budget review.
- Debug sorting-band visualiser from day one (§13).
- **Presentation-only helpers (§10.5):** DOTween (imported 1.3.045)
  may tween UI/VFX/presentation transforms only — never
  combat-simulation timing, cooldowns, hit windows, AI, or gauges; tweens
  are pooled/recycled where practical and killed on disable/scene exit.
  PixelBattleText, also pending, may render pooled damage numbers only;
  damage values, weak/resist classification, caps, and accessibility
  settings remain Eclipsia data/systems. Neither package may hide
  telegraphs or weakness feedback.

---

## 10. Technical architecture

### 10.1 Platform and simulation/presentation split

- **Unity + C#, Android first**, production project
  `~/workspace/ruinlight-demo`, reference device POCO X6 Pro 5G.
  Godot 4.8, Redot, and Blazium are not production dependencies; the
  stopped Godot project is reference/reusable-assets only. Choose/profile
  the Unity render pipeline/settings on the POCO; ARM64 Android export
  and texture compression must be proven on device.
- Combat/world simulation on a **fixed 60 Hz tick** in typed,
  engine-light C# where practical (§4.2), rendered at a
  **120 FPS target**. Unity GameObjects/scenes are views/controllers bound
  to simulation entities by stable IDs.
  Presentation interpolates between sim states; simulation decides.
  Timestamped, buffered input is consumed on sim ticks.
- Open-world scope adds region streaming (§7.1) around the same split:
  simulation entities exist independent of loaded presentation, and
  fast travel/rest transitions are explicit state operations with
  defined respawn effects (§7.4), not scene-reload side effects.

### 10.2 Module map

| Module | Owns | Must not own |
|---|---|---|
| `Input` | joystick vector, button edges, buffering, remapping, left-handed mirror | skill logic |
| `Protagonist` | movement, dash, facing, health, body-damage/critical states | sprite selection |
| `CrystalSystem` | shard state, per-skill automatic forms, transformation state, repair-energy accounting | manual weapon switching (does not exist) |
| `Combat` | skill execution, hitboxes, damage + reaction classification, knockback, hit-stop, cancel rules, combo-route state | VFX scenes |
| `Skills` | data definitions: 3 normal skills + ultimate, fixed elements, forms, cooldowns, combo routes | per-skill node scripts |
| `Ultimate` | gauge sources/fill, transformation state, post-state damage/repair cost, separate upgrades | skill-tree state |
| `Progression` | levels/XP sources, skill trees + sanctuary resets, major abilities/memories, crystal upgrades/materials | gear (does not exist), combat execution |
| `Enemies` | AI states, telegraphs, weakness/resistance tables, level display data, rare-variant spawn/reward rules | region layout, bestiary UI |
| `Analysis/Bestiary` | per-type analysis progress, fully-analyzed state, weakness highlight state, bestiary entries (weaknesses/resistances/basic stats/exact locations), out-of-combat gate | scan mechanics (do not exist), defeat counts (Q191), combat execution |
| `Bosses` | phase lists, scaling + optional-boss level offset, defeat permanence, rewards | respawn logic |
| `World` | one-continent regions + level bands, settlements/kingdoms placement, streaming, travel routes/shortcuts, region-unlock gating, sanctuary state/fast travel, environmental warnings | story authoring, species territories (do not exist) |
| `Map` | illustrated-map state: explored reveal, fragment reconstruction, rough outlines | world truth (it records knowledge only), enemy/rare markers |
| `Species/Factions` | species definitions/distribution character, faction state, corruption state (early/stabilized vs consumed) | exclusive territories, invented god assignments/politics |
| `Dungeons` | seeded generation from handcrafted room modules, depth scaling, deeper-level rare-variant rolls, death/progress-loss rule | random geometry, rare unique variant materials (Q200 decided yes) |
| `Story` | chapters/arcs, quest/story flags, region-unlock grants, NPC/faction state, memory grants, tutorials/challenges | player-choice branching; region route per §22.6 proposal |
| `Rig` | directional sprite parts, pose interpolation, hair/cape sway, transformation part swaps | hit detection |
| `Sorting` | depth bands, Y-sort, VFX layer assignment | gameplay order |
| `VFX/Audio` | pooled effects, damage numbers, reaction feedback, sound cues | damage values |
| `Save/Settings` | versioned save envelope, settings separate from save | live combat state |
| `Debug` | FPS/tick HUD, hitbox view, sorting visualiser, test panels | shipping UI |

One integrator owns merges/builds. Parallel agents work on disjoint
modules with ticket-scoped files (game-making workflow skill).

**Unity architecture checklist (adopted 2026-12-26, translated from
handoff principles; engine unchanged):** separate story/world data,
gameplay rules, and presentation; small components, no giant manager
owning combat+story+save; data-driven skills/enemies/elements/regions/
chapters/progression (ScriptableObjects or validated JSON → typed C#);
no hard-coded story text in combat code or chapter logic in generic
systems; semantic Input System actions (gameplay never reads raw
devices); C# events/interfaces at module boundaries (combat, skills,
resources, analysis, bestiary, sanctuary, narrative, saving); versioned
saves resilient to added/missing fields; centralised pixel-art import/
filter/scaling policy (PPU 48, point, no compression); reproducible
tests for cooldown independence, resource separation, analysis,
save/load, and sanctuary behaviour. Packages stay presentation/input/
camera/content-loading only under licence/provenance audit — own code
owns canon, combat simulation, save, and progression.

### 10.3 Data model and data modules

- Authoring: Unity **ScriptableObjects** and/or JSON content packs
  for definitions, converted at load to typed C# data objects
  (plain classes/structs / packed arrays where hot). The tick loop
  allocates nothing per frame (pools
  for projectiles, VFX, damage numbers).
- Every definition has a **stable string ID** (`skill.<name>`,
  `enemy.<name>`, `variant.<enemy>.<name>`, `boss.<name>`,
  `region.<direction>`, `settlement.<name>`, `kingdom.<name>`,
  `species.<name>`, `faction.<name>`, `god.<name>`,
  `sanctuary.<name>`, `dungeon.<name>`, `mapfragment.<name>`,
  `chapter.<number>`, `flag.<name>`). IDs never change once shipped;
  display names can. IDs use neutral working names while canon names
  are undecided (§15) — never encode an invented canon name, god
  assignment, territory, or political claim into an ID.
- Balance numbers live in data only. A ticket that changes feel names
  the data fields it touched, so playtest verdicts map to values.
  Undecided formulas/curves (§15) are placeholder data fields, clearly
  marked as placeholders, never constants in code.

Data modules (definition → key fields → canon rule enforced):

| Definition | Key fields | Canon rule |
|---|---|---|
| `ElementDefinition` | ID, presentation identity, associated god/faction hooks (§22.3 proposal) | 8-element roster (§22.4 proposal); corruption is not an element |
| `CrystalFormDefinition` | ID, form type (sword/spear/bow/shield/…), rig/VFX anchors | forms are automatic per skill, never manually selected |
| `SkillDefinition` | ID, fixed element ID, crystal form ID, phases, individual cooldown, hitboxes, cancel windows, unlock flag | element immutable; unlock at fixed story point |
| `ComboRouteDefinition` | ordered skill sequence, resulting special attack, cue hooks, tree-display link | only authored sequences combo; tree shows connections |
| `UltimateDefinition` | ID, gauge sources/rates, transformation profile, post-state damage + repair cost, upgrade axes | separate gauge; separate upgrades; Eclipse Requiem (§22.5 proposal); self-damage capped/not punishing |
| `RepairEnergyProfile` | capacity, repair costs/gains | separate resource; formulas undecided |
| `SkillTreeDefinition` ×3 | Offensive/Defensive/Mobility nodes, linear + branching links, material costs | resets only at sanctuaries |
| `MajorAbilityDefinition` | ID, granting memory, effect hooks | 5–7 total; permanent once unlocked |
| `MemoryDefinition` | ID, major/minor, source (boss/ruin/relic/story), grants | major = ability, minor = lore |
| `LevelCurveDefinition` | XP curve, per-level health/attack/energy/mobility | curve/formulas undecided; placeholder data |
| `EnemyTypeDefinition` | ID, archetype, species/origin reference where applicable, attacks/telegraphs, weakness/resistance table, basic stats, defensive pattern, combo-route affinities, exact-location references (region/settlement/dungeon/area IDs), analysis profile (increment/threshold placeholders) | weakness hidden until gradual analysis by attacking completes (Q186/Q187); bestiary reads this data, never a copy (Q189/Q190) |
| `RareVariantDefinition` | ID, base enemy type ID, appearance variant (part/palette/glow), strength scaling vs depth, XP/material reward uplift, eligible dungeon profiles/depths | ~5% replacement of eligible normal spawns in regions and deeper dungeon levels (never shallow), readable subtle glow/colour, no marker, stronger with depth (Q192–Q199); rare unique-material drop (Q200 decided yes) |
| `BossDefinition` | ID, main/optional, phases, scaling mode, warnings, rewards, memory grants, region/dungeon placement | all bosses scale; optional bosses add level offset/mechanics/warnings; never respawn; analyzable/bestiary status undecided (§15) |
| `RegionDefinition` | ID, direction (N/S/E/W/Center), canon character, climate/corruption-distortion profile, enemy level min/max, settlement/kingdom/sanctuary/dungeon/boss placements, travel-route links, story-unlock flag, map coverage, presentation profile | five regions, one continent (§7.1); scaling clamped to band; Center most dangerous; no owning species/kingdom field |
| `SettlementDefinition` | ID, region, kind (village/town/ruin/scavenger-explorer site/…), species/community references, services/NPC/quest/map-fragment hooks, corruption state | scattered settlements; presence ≠ exclusive territory; kinds beyond canon are content, not taxonomy |
| `KingdomDefinition` | ID, region(s) of its settlements, capital settlement reference, state (living/abandoned/ruined), story flags | scattered kingdoms; West abandoned marble kingdom ≠ Center divine capital; borders/politics undecided, never hard-coded from proposals |
| `SpeciesDefinition` | ID, origin (creating-god reference per §22.3 proposal; ancient-civilization/divine-tech for artificial beings), broad identity where canon states one, distribution character (widespread/isolated/rare-hidden/scattered), corruption-state hooks | 5–6 species (§7.6); no exclusive-territory field; no dragon houses; identities are tendencies |
| `FactionDefinition` | ID, kind (divine faction/church/organization/…), member species/community references, story state flags | Protectors vs Purists not good vs evil; church-influence geography and detailed politics not canon |
| `GodDefinition` | ID, status (Supreme/lesser), faction reference, story flags; name/domain/created-species fields (§22.3 proposal) | god/domain/species assignments are working-canon proposals, labelled as such |
| `SanctuaryDefinition` | ID, region, settlement/area reference, initial clean/corrupted state, fast-travel links | functions per §7.4; cleanse is permanent; discovery requires physical arrival |
| `DungeonRoomModule` | ID, connectors, encounter/reward hooks, depth suitability, eligible enemy types | handcrafted rooms only |
| `DungeonDefinition/Profile` | ID, region/entrance placement, room pool, depth range + scaling, deeper-level threshold, rare-variant eligibility/rate, boss/reward placement | generation rules undecided; seeded + validated; variants deeper levels only (Q197) |
| `MapFragmentDefinition` | ID, covered area/region references, source kind (NPC/explorer/landmark), granting flag/landmark reference | reconstruction sources per §7.1.3; fragment ≠ exploration; unexplored = rough outline only |
| `ChapterDefinition` | ID, arc, entry/exit flags, skill/memory/boss hooks, region-unlock grants | 15 chapters, 3 arcs, fixed order, no branching; region-unlock order per §22.6 proposal |
| `QuestDefinition` | ID, prerequisite/completion flags, XP/reward grants, settlement/faction references | quest taxonomy undecided |
| `StoryFlagDefinition` | ID, setter events, readers/gates | single flag spine (§8.2) |
| `RewardDefinition` | crystal-upgrade/material grants, XP uplift where applicable | weapon/armor rewards rejected by validation; rare unique variant materials allowed (Q200 decided yes) |
| `Tutorial/ChallengeDefinition` | ID, gating flag, taught system, completion flag | teaches combos/analysis per §3.5/§5.4 |

Runtime state is separate from definitions: protagonist health/body
state, per-skill cooldowns, repair energy, ultimate gauge/transformation
state, combo-route progress, per-enemy-type analysis progress and
fully-analyzed/bestiary state (no defeat counts, Q191), region-unlock
and sanctuary state, map state (explored areas, collected fragments),
settlement/faction/species corruption state, dungeon run state (seed,
depth, progress, variant placements), story/quest flags, progression
state (§6.2). State serialises into the save (§11); definitions never
mutate at runtime. Rare-variant identity is spawn-instance state only —
it is never written as a permanent per-type flag the UI could surface
as a marker (Q196).

### 10.4 Source control and tooling

- Git + GitHub + Git LFS with Unity ignore rules (commit
  `Assets/`, `Packages/`, `ProjectSettings/`, scenes, scripts, and source
  assets; ignore `Library/`, `Temp/`, `Logs/`, `UserSettings/`, builds,
  and local editor state). Sculta for
  props/environment models, Blender for characters/rigging/animation,
  and the useful wrong.systems tools where they help — all subordinate
  to canon appearance/readability and the licence log.
- Work runs as approved tickets under the game-making workflow
  (implementer / reviewer / security / playtester / gardener / designer
  / improver), reviewed up front to avoid repeated fix cycles.
- Asset Store restricted files are excluded from the public GitHub repo
  and private mirror unless their licence explicitly permits redistribution;
  official/MIT UPM packages are referenced by manifest/lock file, not
  vendored. `THIRD_PARTY.md` in the Unity project is the licence/provenance
  record and must be updated in the same ticket as any import/removal.

### 10.5 Free Unity package layer (approved 2026-12-26)

Neonyne approved downloading the useful free Unity packages/tools.
**Free only; no purchases.** This layer is implementation acceleration,
not a design change: no package owns canon, story outcomes, combat rules,
save format, progression authority, or gate criteria. Status below was
checked against `~/workspace/ruinlight-demo/Packages/manifest.json` and
`THIRD_PARTY.md` while the package agent was still importing; pending
items must not be described as imported until files, licence, compile,
and audit evidence exist.

| Package | Status at check | Framework / roadmap role | Guardrail |
|---|---|---|---|
| 2D Animation, 2D Sprite, PSD Importer, Aseprite Importer | In manifest (13.0.6 / 1.0.0 / 12.0.2 / 3.0.2) | §9 presentation/rig; Phase 1A first area, Phase 7 art pipeline | Per-character consistency, 16 directions, 48 PPU/foot pivot unchanged |
| 2D Pixel Perfect | In manifest (5.1.1) | §9/§12/§13 presentation, performance, QA; Phase 1A/7 | Integer scaling/snap only; white/light readability QA |
| 2D Tilemap Editor + Extras | In manifest (1.0.0 / 6.0.3) | §9/§10 level authoring; Phase 1A, Phase 2 regions/dungeons, Phase 7 | Handcrafted-room/dungeon validation still Eclipsia-owned |
| Input System | In manifest (1.20.2); Active Input Handling switch still integration-owned | §4.1 controls; Phase 1A POCO gate | Touch/keyboard/gamepad abstraction feeds ~120 ms buffer + 60 Hz sim |
| Cinemachine | In manifest (3.1.8) | §9 camera; Phase 1A/2/7 | Isometric follow/shake/blends only; side camera remains parked |
| Addressables | In manifest (2.10.3); no groups configured yet | §10/§11 streaming/updater; Phase 2 regions/content, Phase 8 packs/delta | Not required for Gate 1A; configure only when content packs need it |
| Ink Unity Integration | In manifest via official git UPM, MIT | §8 story/dialogue text; Phases 4–6 | Fixed authored story; JSON packs/flags remain authority unless deliberately migrated |
| DOTween | Imported 1.3.045 verbatim, `Assets/Plugins/Demigiant/` gitignored | UI/VFX/presentation tween layer; Phase 1A/7 | Never combat timing; pool/kill on disable; 120 FPS budget |
| Virtual Joystick Pack | **Pending/blocked**: verified $0, Asset Store account download needed | Optional control component; Phase 1A only if it wins POCO test | Custom buffered input remains authority |
| PixelBattleText | **Pending/blocked**: verified $0, Asset Store account download needed | Damage-number presentation; Phase 1A/7 if imported | Pooled, capped, readable/accessible; values/classification stay ours |
| Better Rule Tiles | **Skipped: $30, not free** | None | Use official Tilemap Extras rule tiles |
| Free URP Flipbook VFX Bundle Lite | **Deferred**: free but URP-only; project is Built-in RP | Possible VFX reference/selective use only after a URP decision | Style gate, licence, APK-size and overdraw checks before any use |

Package rules:

- Pin versions in `Packages/manifest.json` + lock file; upgrade one
  package at a time with compile, autotest, screenshot, APK-size, and
  POCO-relevant regression checks. A package update never silently
  changes input handling, render pipeline, import settings, or save data.
- Audit third-party code/assets before use for licence, telemetry, ads,
  IAP, network calls, Android permissions, native plugins, and demo-scene
  bloat. Remove unused demos/samples where safe.
- Measure APK/download-size impact. Addressables/content packs support
  the small-pack/delta goal; they do not justify bloating the base APK or
  skipping the pack-first updater proof.
- Render pipeline remains Built-in RP unless a separate URP migration
  ticket proves sprite presentation, Pixel Perfect behaviour, VFX,
  Android performance/thermals, and APK size on the POCO.

---

## 11. Save, settings, updater

- Save: versioned JSON envelope under Unity `Application.persistentDataPath`, atomic write
  + backup + checksum, migrators per version.
- Save covers: character level/XP, skill unlocks, skill-tree state,
  ultimate upgrades, major abilities/memories, crystal
  upgrades/materials, story/quest flags and chapter progress,
  region-unlock state, sanctuary discovery + cleanse state, boss
  defeats, per-enemy-type analysis progress and permanent
  fully-analyzed/bestiary state (Q187; **no defeat counts**, Q191),
  map state (explored reveal + collected fragments, §7.1.3),
  settlement/faction/corruption state, and current location/last
  sanctuary. Dungeon run state follows the death rule (§7.5) and is
  not a resumable mid-dungeon save unless later decided; analysis
  progress earned inside a dungeon is knowledge, and whether dungeon
  death affects it must follow the §7.5 retained/lost decision rather
  than being silently wiped.
- Settings (controls/remapping, audio, reduce-motion, text size,
  left-handed mirror) stored separately from save.
- No idle/offline systems. Resume restores a defined safe state
  (sanctuary/location + flags), never a half-resolved combat tick.
- Distribution/updater: the small-download delta-patch approach
  (pack → delta patch → full APK only on explicit confirm) is the
  template when builds ship, re-proven on device before any release
  claim. Publishing requires explicit approval; builds are not sent
  as APKs in chat. **Addressables (§10.5)** is the content-pack/streaming
  mechanism for Phase 2 regions and Phase 8 small packs when configured;
  it is not required to pass Gate 1A and must not add remote-content,
  telemetry, or always-online requirements by default.

---

## 12. Performance budget (POCO X6 Pro 5G)

- **120 FPS render + 60 Hz simulation** (decision 2026-12-26):
  8.33 ms frame budget (aim 6–7 ms cold for thermal headroom);
  60 Hz tick ≤ ~2.5 ms typical / ≤3.5 ms p95, and the tick frame
  (tick + render/UI) still fits 8.33 ms. Debug HUD shows FPS, frame
  ms, tick ms, interpolation alpha, and input-buffer age. Judge after
  15–20 min thermal soak on device, never from agent estimates.
- **Thermal/dynamic quality ladder** (in order, log every step):
  1) render scale −0.05 steps to floor (~0.65); 2) cosmetic
  VFX/particle caps and damage-number frequency; 3) shadow
  resolution/distance → blob shadows; 4) post-processing/bloom;
  5) VFX density/glow count; 6) render FPS cap 120 → 90 → 60 only as
  last-resort thermal protection or explicit battery mode, recovering
  upward when cool. **Never** reduce the 60 Hz sim tick, input
  polling/timestamping/buffering, interpolation, telegraph
  clarity/duration, enemy fairness, or hit-feedback minimums to save
  thermals. Menus/sanctuary/dialogue may cap render at 60 FPS.
- Budgets: ≤ ~150 draw calls in combat, pooled everything, sprite
  atlases per character/enemy set, no per-frame allocations in tick,
  Android ARM64 export, and renderer/texture-compression choices
  proven by POCO profiling rather than assumed.
- Open-world streaming and dungeon generation must not hitch the tick:
  generation/loading work is budgeted off the combat path, and a
  generated dungeon is validated before entry (§7.5), not during play.
  One-continent scope (§7.1) is streamed by region/sub-area; the
  illustrated map (§7.1.3) and bestiary (§5.4) are out-of-combat
  screens whose assets load outside the combat budget, and rare-variant
  part/palette swaps (§5.5) must not double enemy atlas memory.
- Debug HUD: FPS, worst frame ms, tick ms, entity/VFX counts,
  sorting-band visualiser toggle.
- Package presentation work counts against the same 8.33 ms budget:
  Pixel Perfect/Cinemachine camera work, Tilemap draw/overdraw,
  Addressables loading hitches, Ink dialogue UI, and any future
  DOTween/PixelBattleText effects are profiled on the POCO. Pool damage
  numbers/VFX/tweens, cap simultaneous effects, kill tweens on disable,
  and keep loading/generation off the combat tick. Package convenience
  never degrades the 60 Hz sim, input buffer, interpolation, telegraph
  clarity, or hit-feedback minimums.

---

## 13. Tests, debug, and QA

### 13.1 Automated tests

- **Simulation unit tests** (headless C#/Unity EditMode/PlayMode tests): skill cooldowns tick
  independently with no shared pool; repair energy and ultimate gauge
  accounting never cross-pay; gauge fills from each canon source
  (no-damage chain, combos, perfect dodge/counter) and only those;
  ultimate post-state applies body damage + repair cost; combo routes
  trigger only for authored sequences; dash/soft-auto-aim cone
  selection; damage reaction classification (weak/neutral/resisted)
  from fixed skill element vs enemy table.
- **Progression tests:** XP from each of the four sources; level-up
  stat application from curve data; skill-tree linear/branching
  prerequisites; reset rejected outside sanctuaries and accepted at
  one; major abilities remain unlocked across save/load and story
  advancement; ultimate upgrades independent of skill-tree state.
- **Analysis/bestiary tests (Q186–Q191):** attacks advance analysis
  gradually (no completion on first hit under placeholder tuning);
  completion sets permanent fully-analyzed state and weakness-highlight
  state, surviving rest/death/save-load; bestiary open is rejected in
  combat and allowed out of combat; a completed entry exposes exactly
  weaknesses/resistances/basic stats/exact locations from the enemy
  type definition; an incomplete entry exposes none of them; no
  defeat-count field exists in entry or save schema.
- **World/scaling tests:** enemy scaled level clamped to region
  min/max in both directions; all bosses scale, optional bosses with level offset; resting respawns regular enemies and never bosses; corrupted
  sanctuary gates functions until cleansed, cleansing is permanent;
  fast travel only between discovered sanctuaries; a locked region
  cannot be entered or fast-travelled into, unlocking it never locks
  previously unlocked regions; map areas transition rough-outline →
  fragment-reconstructed → explored only via their canon sources, and
  never regress on rest/death.
- **Dungeon/rare-variant tests (Q192–Q199):** same seed → same dungeon
  including variant placements; generated dungeon completable (deepest
  room + boss reachable, no soft-locks) across a seed sweep; depth
  increases difficulty/reward parameters; death returns to last
  sanctuary and clears dungeon progress; variant replacement occurs
  only for eligible normal spawns at/below the deeper threshold and
  never on shallow dungeon levels; replacement rate over a
  seed sweep is consistent with the ~5% data value; variant strength
  and XP/material rewards exceed the base type and increase with
  depth; no UI state distinguishes a variant (no marker field reaches
  HUD/nameplate/level display).
- **Story/flag tests:** chapter order fixed, no branching paths in
  flag graph; every gating flag has a reachable setter; skill/element/
  memory/region-unlock grants land at their authored points; ending
  flag disables crystal system permanently; consumed-corruption state
  has no transition back to cured/reversed, and early corruption can
  reach stabilized but never reversed (§7.6).
- **Save tests:** round-trip of every state block in §11, atomic-write
  recovery from corrupted primary via backup, migrator coverage per
  save version, settings independent of save deletion.
- **Package-layer tests (§10.5):** manifest/lock versions pinned;
  licence/provenance recorded; no Asset Store restricted files in repo
  mirror; compile/autotests pass after each import/upgrade; sprite import
  settings produce no white/light fringe or halo at actual size and 3×;
  Input System touch/keyboard/gamepad paths preserve timestamped buffering;
  Cinemachine stays isometric; Addressables groups (when configured) load
  without combat hitches and work offline for shipped content; Ink text
  cannot branch main story or bypass flag validation; pending packages
  have no shipping dependency until imported and audited.

### 13.2 Data validation (build-time, fails the build)

- Every skill has exactly one fixed element and one crystal form; no
  definition or UI path can change a skill's element.
- Loadout shape is 3 normal skills + 1 ultimate; unlock flags exist and
  are reachable in chapter order.
- Every combo route references real skills, and every route appears in
  skill-tree display data (and vice versa).
- Every enemy type has weakness/resistance data, basic stats,
  exact-location references that resolve, an analysis profile, and
  telegraphs on all attacks; every boss declares scaling mode;
  optional bosses have environmental warnings placed. Bestiary exact
  locations and actual spawn placements agree (Q190).
- Every rare variant references a real base enemy type, declares an
  appearance variant, depth-scaled strength, and XP/material uplift;
  its eligible dungeons/depths sit at/below a deeper threshold; no
  variant unique-material drop rate is the rare Q200 tuning value, and
  no variant definition carries a marker/nameplate field.
- Bosses that require particular elemental skills are checked against
  skills obtainable by that story point.
- Rewards reference crystal upgrades/materials only — weapon/armor
  reward types are rejected.
- Exactly five region definitions (N/S/E/W/Center) on one continent;
  region level bands are sane (min ≤ max) with Center the most
  dangerous; region-unlock flags are reachable in chapter order;
  settlement/kingdom/sanctuary/dungeon/map-fragment references
  resolve; travel-route links connect the regions they claim to;
  sanctuary fast-travel links resolve; dungeon room modules declare
  connectors and depth ranges.
- Species roster is the canon 5–6 (§7.6) with canon distribution
  character; no region/settlement/kingdom/species definition declares
  an exclusive territory or owning species; no dragon-house, named
  god-assignment, church-influence, route-order, or politics data is
  present as settled fact (assistant proposals are labelled as such
  outside shipping data).
- No definition encodes an invented answer to a still-open §15 question;
  §22 proposal content is labelled as proposal in data/docs.

### 13.3 Debug tooling

- Debug HUD (§12), hitbox/telegraph viewer, sorting-band visualiser,
  skill/cooldown/gauge/repair inspector, combo-route state viewer,
  per-type analysis/bestiary-state viewer, flag inspector/setter
  (debug builds only), region-unlock/map-state viewer,
  region/sanctuary/dungeon test panel (seed entry, depth jump,
  variant-roll forcing/inspection — debug only, never a shipping
  marker), deterministic replay capture (seed + input log) for bug
  reports.
- Debug tools never ship in release UI and never write canon state
  (flags/unlocks) into a real save without marking the save as debug.

### 13.4 Playtest and device gates

Each phase ends with a playable gate; Neonyne plays and decides
advance / iterate / scrap. Phase numbering, scope, and gate criteria
are canonical doc 06's (mirrored in roadmap.md); the framework systems each phase exercises are:

1. **Phase 1A — canon demo alignment:** Unity Western Awakening
   Battlefield first-area slice using production assets from
   `~/workspace/ruinlight-godot/assets_final/{elyra,environment,supporting}`
   (not placeholder art): combat core (16-direction rig, joystick + 3
   skill buttons + ultimate + dash, soft auto-aim, skills with automatic
   crystal forms and fixed elements, individual cooldowns, repair energy,
   ultimate gauge/transformation, gradual analysis with permanent
   bestiary record and weakness highlight per Q186–Q191 — the bestiary
   screen itself may be minimal in 1A but its out-of-combat gate and
   save state are proven here — sorting bands, debug HUD, 120 FPS
   render + 60 Hz tick with interpolation/input buffering)
   inside one bounded West/Arc I slice (§7.1.1) with one sanctuary
   (heal/repair/save/skill manage; skill-tree reset and fast travel as
   stubs only — full trees are Phase 3, the sanctuary network Phase 2),
   rest-respawn rules, enemy level display, regional scaling, and a
   scaling boss. No gear, 4th skill, weapon sets, hub loop, scan
   button, in-combat bestiary, or defeat counts reachable. Approved
   pixel protagonist implemented (identity-consistent, readable at
   POCO size) replaces any placeholder hero rendering for this gate.
   Gate 1A: POCO playtest of the Unity first-area build with the
   approved pixel protagonist — fluidity/controls, **120 FPS render
   + 60 Hz combat**
   sustained over a 15–20 min thermal soak (frame/tick budgets,
   quality-ladder steps, interpolation smoothness, input-buffer
   latency), sanctuary/bestiary/death loop, per-character art
   consistency verdict. Fail → iterate feel/art/performance before
   content scale.
2. **Phase 2 — open-world continent, sanctuaries, dungeons, optional
   bosses, rare variants, map:** streamed five-region continent
   skeleton with level bands, physical travel (roads/natural routes/
   dangerous shortcuts), story-gated region unlocking, sanctuary
   network with fast travel between discovered sanctuaries, corrupted
   sanctuaries and cleansing, procedural dungeons from handcrafted
   rooms (seeded, depth-scaled, deepest-room boss, dungeon death →
   last sanctuary + progress loss) including deeper-level rare
   variants (Q192–Q200; unique materials drop rarely),
   optional bosses scaling with level offset, mechanics, and environmental warnings, and
   the illustrated map (exploration reveal, NPC/explorer/landmark
   fragments, rough outlines). Regions may ship as gated skeletons
   before their chapter content; their canon character (§7.1) and the
   West start/Center danger ordering are fixed from this phase.
   Gate 2: unaided region loop on device, including a deeper-dungeon
   variant encounter recognised by appearance alone.
3. **Phase 3 — skill trees, memories, major abilities, progression:**
   Offensive/Defensive/Mobility trees (linear + branching,
   combo-connection display, sanctuary-only resets), memory/major-
   ability grants, completed level/XP progression, full bestiary
   presentation (entries, exact locations), tutorials and combat
   challenges. Gate 3: full progression loop on device; new skill/
   element/route/ability/enemy type/variant proven data-only.
4. **Phases 4–6 — Arcs I–III (Chapters 1–15) and ending:** story-flag
   plumbing, chapter/memory/NPC/species/faction/kingdom content
   authored as data (chapter events, region-unlock order, and any
   god/territory/politics specifics decided with Neonyne first, §15 —
   assistant proposals never promoted silently), final boss and
   loss-of-powers ending. Gates 4–6: each arc played end-to-end.
5. **Phase 7 — art, audio, UI pass; Phase 8 — release plumbing;
   Phase 9 — post-launch:** final presentation, then GitHub release
   route and pack-first/delta updater proven from the previous shipped
   version on the POCO (secret/licence scan, changelog, save kept,
   fallback works). Publish only on explicit go; no APK in chat.

Screenshots/video must match approved concept direction (approved
pixel protagonist; per-character consistency) before art batches;
120 FPS render + 60 Hz combat thermal gate re-runs at every slice.
A build is never announced ready on internal checks alone — device
behaviour is the standard.

---

## 14. Risks

- **Scope:** one-continent open world (five regions, scattered
  kingdoms/villages, 5–6 species) + 15 chapters + procedural dungeons
  is large. Mitigation: slices/gates (§13.4), region skeletons before
  chapter content, data-driven content, designer role flags tickets
  that expand scope beyond canon. The West slice must prove the loop
  before North/South/East/Center content is authored at scale.
- **Rare variants unnoticed or unfair:** subtlety (Q196) can tip into
  invisibility, or depth strength (Q198/Q199) into a wall.
  Mitigation: device playtest recognition check at Gate 2, variant
  strength/reward as data, telegraphs unchanged, ~5% rate verified by
  seed sweep (§13.1) rather than feel.
- **Analysis grind:** gradual analysis (Q186) tuned too slow makes the
  bestiary feel withheld; too fast makes it a first-hit reveal.
  Mitigation: increment/threshold as placeholder data judged at
  Gate 1A/3 playtests, per-type persistence so progress is never lost.
- **Sprite-rig look** may not reach the desired fluidity → early spike
  judges it; 3D + pixel-shader fallback keeps combat work.
- **16-direction asset cost** → scripted generation and production-asset
  reuse, concept sign-off before batches; placeholder art is testing-only
  and is not the Gate 1A standard.
- **120 FPS render + 60 Hz tick + open-world streaming on mobile
  thermals** → typed-C# 60 Hz tick, interpolated presentation,
  timestamped/buffered input, pooling, dynamic-resolution/quality
  ladder, frame/tick-ms HUD budgets, soak gate every slice.
- **Sorting/readability bugs** multiply with VFX and open-world density
  → bands + visualiser from day one, contrast rules (§9.3).
- **Canon drift:** invented names/elements/formulas creeping into data
  → §13.2 validation, neutral IDs, §15 list reviewed at ticket time.
- **Assistant proposals hardening into canon:** proposed region
  concentrations, dragon houses, god domains/assignments, church-
  influence geography, region route order, and kingdom politics are
  plausible-sounding and easy to bake into layouts/IDs. Mitigation:
  explicit NOT-canon labelling (§7.6, §15), validation rejecting
  territory/assignment fields as settled data (§13.2), and a decision
  from Neonyne before any proposal enters content.
- **Pre-canon relapse:** gear, hub, equippable elements, or manual
  weapon switching reappearing via old tickets/assets → §1 constraint
  list is the review checklist; old demo material is placeholder only
  where it does not contradict canon.
- **Package dependency / licence / bloat risk:** free packages can still
  break on Unity upgrades, change import/input/render defaults, add APK
  size, or carry redistribution limits → §10.5 pinning, one-at-a-time
  upgrades, `THIRD_PARTY.md`, repo exclusion for Asset Store files,
  third-party audit (telemetry/ads/IAP/permissions/network/native code),
  compile/autotests/screenshots/APK-size checks, and no package owning
  canon/combat/save. Pending Virtual Joystick/PixelBattleText
  remain optional until imported; DOTween files stay unmodified
  (licence bars distributing modified versions) and out of the repo; Better Rule Tiles is paid/skipped and
  URP VFX Lite is deferred while the project is Built-in RP.

---

## 15. Pending decisions (gdd-canon.md §19 — do not invent beyond §22 proposals)

The following are unanswered. Implementation uses neutral IDs and
placeholder data until Neonyne decides; none of these may be filled in
by implementers, content, or code comments presented as canon.

1. ~~Final game title~~ — **Eclipsia** (formerly Ruinlight), decided by
   Neonyne 2026-12-26; supersedes §22.1 proposal.
2. ~~Protagonist name / camera / pixel scale~~ — **decided 2026-12-26:**
   Elyra (replacing Mira; original Aurelith), isometric camera for now
   (side parked as a later authored option),
   hero 48×72 px in 96×128 px cell at one PPU (48) with foot-centre pivot.
   Nia, Maren Holt, Aevon remain §22.2 working-canon proposals; church
   leader/successor names remain undecided. First-area details still open:
   exact battlefield layout/dimensions, sanctuary appearance, corrupted
   battlefield remnant boss design/attack set, Dawnbrand Arc unlock
   presentation, weather/time-of-day/final palette.
3. ~~Gods/domains~~ — working-canon proposal (§22.3).
4. ~~Elemental roster~~ — working-canon proposal: 8 elements (§22.4).
5. ~~Major abilities, exact 3 skills, ultimate~~ — working-canon
   proposals (§22.5).
11. Exact experience and level progression curve.
12. Exact health, attack, energy, and mobility formulas.
13. Exact dungeon generation rules and room categories.
14. Exact optional boss roster.
15. Exact number and locations of sanctuaries.
16. ~~Exact chapter-by-chapter story events~~ — working-canon beat outline (§22.6); detailed scenes/dialogue still to author.
17. Exact identity and history of the protagonist's creator.
18. Exact origin and identity of the outside entity.
19. Whether the outside entity can return after the ending.
20. ~~Q200~~ — **decided yes (2026-12-25):** rare variants can drop unique
    materials rarely (§5.5).
21. Region names, exact boundaries/sub-areas, settlement and kingdom
    names/locations, and the order/timing in which the story unlocks
    the five regions (§7.1).
22. Which god created which species; species homelands beyond the
    canon distribution character; whether artificial beings count as
    a sixth species or a separate category (§7.6).
23. **Assistant proposals that are NOT canon** until Neonyne decides
    otherwise: region-by-region species concentrations, dragon
    houses, specific god-to-domain/species/region assignments,
    geographic extent of church influence, a fixed travel/chapter
    route through the regions, and detailed kingdom/faction politics.
    Label them as proposals; never hard-code exclusive territories,
    fixed routes, or settled politics from them.

Additional implementation details canon does not specify, to be decided
before the relevant feature is built (not silently assumed):

- How optional-boss unique crystal skills/abilities integrate with the
  fixed 3-normal-skill loadout (§3.2).
- Whether a separate basic attack exists distinct from skills (§3.2).
- Analysis tuning and presentation (§5.4): increment per attack,
  completion threshold, whether elements/attack kinds differ, partial-
  progress display, exact weakness-highlight form, which stats count
  as "basic", exact-location granularity. The mechanism is decided
  (Q186–Q191): gradual by attacking, permanent bestiary record,
  out-of-combat only, no defeat counts.
- Whether bosses are analyzable/bestiary-listed and weakness-
  highlighted; whether attacking a rare variant advances its base
  type's analysis (§5.4).
- Rare-variant tuning (§5.5): exact rate around ~5%, the depth
  threshold counting as "deeper", strength/reward scaling formulas.
  The rules are decided (Q192–Q200, incl. rare unique drops).
- Map presentation (§7.1.3): fragment coverage granularity, landmark
  interaction, visual distinction of rough/reconstructed/explored.
  The three states and fragment sources are decided.
- ~~Death handling~~ — decided (2026-12-25): always last sanctuary;
  dungeon progress lost, story/crystal/bestiary kept (§7.4/§7.5).
- Sanctuary cleansing via Corruption Severance (§22.5 proposal); skill-tree reset cost/scope; ultimate
  upgrade currency/source (§3.6, §3.7, §7.4).
- Whether/how play continues after the epilogue (§2.3).

---

## 16. Implementation priorities

Ordered by dependency and risk, inside canonical doc 06's phase gates (mirrored in roadmap.md)
(§13.4). A later item never justifies skipping an earlier gate, and no
item may invent a §15 answer to get built sooner.

1. **Canon combat core first (Phase 1A):** rig/controls/tick/sorting,
   3 skills + ultimate with fixed elements, separate
   resources, and the Q186–Q191 analysis loop (gradual progress →
   permanent bestiary state → weakness highlight, out-of-combat gate,
   no defeat counts) in the West slice. This proves the moment-to-
   moment game and the knowledge system together, on device.
2. **Data definitions and validation before content volume:** the
   §10.3 definitions (regions, settlements, kingdoms, species,
   factions, gods, sanctuaries, dungeons, bosses, enemy types,
   variants, map fragments, chapters) with §13.2 validation — including
   rejection of exclusive territories, settled assistant proposals,
   and unique variant materials (Q200) — so content authored later
   cannot drift from canon.
3. **Continent skeleton (Phase 2):** five-region streaming, level
   bands, physical travel, story-gated unlocking, sanctuary network/
   fast travel, illustrated map states. Skeleton and gating before
   per-region content density; Center's danger ordering and the West
   start are fixed here.
4. **Dungeons with rare variants (Phase 2):** seeded handcrafted-room
   generation, depth scaling, deeper-level variant replacement
   (~5%, appearance-only identification, depth-scaled strength/
   rewards). Variant recognition is playtested on device, not assumed.
5. **Progression completion (Phase 3):** skill trees, memories/major
   abilities, full bestiary presentation, tutorials/challenges.
6. **Chapter content (Phases 4–6):** arcs authored as data only after
   chapter events and region-unlock order are decided; species/
   faction/kingdom content uses canon distribution and history only,
   with proposals promoted solely by explicit decision.
7. **Presentation/release (Phases 7–9):** final art/audio/UI
   (illustrated map and bestiary included), then release plumbing.
   Q200 unique drops land as data (variant drop table).

---

## 17. Canon constraint checklist (review every ticket against this)

1. Protagonist **Elyra** (original Aurelith) is an android, not a human;
   creator unknown; Supreme
   God is **not** confirmed as her creator.
2. Original purpose: kill the Supreme God; she kills them to protect
   the world, then loses her crystal powers completely.
3. Crystal system is part of her body; skills transform it
   automatically; no manual weapon switching; no conventional gear.
4. 3 normal skills + 1 ultimate; every skill's element is fixed and
   cannot be equipped/changed, including via upgrades.
5. Individual skill cooldowns; separate crystal-repair energy; separate
   ultimate gauge (no-damage chains, combos, perfect dodges/counters)
   with transformation, post-state body damage/repair, and separate
   ultimate upgrades.
6. Combo routes are authored sequences, shown in the skill tree,
   discovered via cues/tutorials/challenges.
7. Enemy weakness/resistance hidden until attacking gradually
   analyzes the type (Q186); fully analyzed → weakness highlighted on
   the enemy and permanently recorded in the bestiary (Q187);
   bestiary only outside combat (Q188); entries show weaknesses/
   resistances/basic stats (Q189) and exact locations (Q190), with no
   defeat counts (Q191); no scan button.
8. Enemy levels always displayed; **everything scales** within regional
   min/max, including optional bosses (level offset + mechanics +
   environment + warnings; fixed difficulty superseded 2026-12-25).
9. Sanctuaries: heal/repair/save/manage skills/reset trees/fast
   travel; corrupted ones cleansed permanently; rest respawns regular
   enemies only; bosses never respawn.
10. One continent, oceans around it, mountains/lakes/inland seas,
    varied climates, corruption distortions; five regions (North
    forest/snow/ruins, South badlands/warm forest/abandoned kingdoms,
    East mountains/valleys/fortresses, West coast/plains/settlements,
    Center ruined divine capital — most dangerous); scattered
    kingdoms/villages; awakening on the West battlefield by the
    corruption-wiped marble kingdom (mostly peaceful, dangerous
    pockets, scavengers/explorers); travel by roads, natural routes,
    and dangerous shortcuts; regions unlock through the story; fast
    travel only between discovered sanctuaries; illustrated map
    reveals by exploration, fragments from NPCs/explorers/landmarks,
    rough outlines where unexplored.
11. Species 5–6 (humans, elves, beastfolk, dwarves, dragons,
    artificial beings); natural species each created by a different
    god, artificial beings later by ancient civilizations using divine
    technology; purposes exceeded, varied war allegiances/rebellions,
    varied fates/homelands; consumed-by-corruption is irreversible,
    early corruption can only be slowed/stabilized, never reversed;
    elves magical scholars, dwarves engineers, beastfolk tribal
    warriors (broad identities); humans/beastfolk widespread,
    elves/dwarves isolated, dragons rare and hidden in the East
    mountains, artificial beings scattered; no exclusive territories.
12. Rare variants: stronger, different appearance, randomly replace
    eligible normal spawns at ~5%, more XP and better materials,
    subtle visual differences (glowing eyes/colours), identified by
    appearance with no marker, deeper levels only in dungeons, stronger
    with depth (Q192–Q199). Unique materials drop rarely (Q200, decided
    yes).
13. Procedural optional dungeons from handcrafted rooms, depth-scaled
    difficulty/rewards, deepest-room boss, death → last sanctuary
    with dungeon progress lost.
14. Fixed non-branching 15-chapter/3-arc story; quest/story flags
    record progress, never player-chosen branches.
15. Memories unlock 5–7 major abilities permanently; normal skills
    unlock at fixed story points; ultimate via major memory.
16. Skill trees Offensive/Defensive/Mobility, linear + branching,
    resets only at sanctuaries.
17. Levels improve health/attack/energy/mobility; XP from combat,
    exploration, quests, dungeon completion.
18. Rewards are crystal upgrades/materials, never weapons/armor.
19. Appearance (locked image): short white/silver bob, red eyes and red/coral core, black/purple/gold robot gothic armour-cloth with segmented panels and exposed mechanical joints, a gold halo/crescent-like ornament (halo arc merging with the crescent motif), cape/cloth panels where they stay readable at sprite size, and floating crystal shards.
20. Assistant proposals (region concentrations, dragon houses,
    church-influence geography, detailed politics) are labelled NOT canon
    and never hard-coded; nothing still in §15 is invented. §22
    working-canon proposals (other names, gods, elements,
    skills, abilities, chapter beats) are built from as proposals, not
    original Q answers. Death always → last sanctuary; bestiary location
    = region/spawn areas/conditions; ultimate self-damage never punishing.
21. First area / presentation: Phase 1A Western Awakening Battlefield slice
    (Chapter 1, Ashes of the West — Nia/Maren, first sanctuary, Dawnbrand
    Arc, corrupted battlefield remnant boss) is the current gate before
    content scale; isometric camera for now (side parked later); hero 48×72 px in 96×128 px
    cell, one PPU (48), foot-centre pivot; per-character consistency;
    corruption is not an element and never reads as Elyra's red/coral core;
    **120 FPS render + 60 Hz combat simulation**. Production engine is
    **Unity + C#** (`~/workspace/ruinlight-demo`); Godot work is stopped/
    reference/reusable-assets only, first-area art is production-quality
    (not placeholder), development is agents-only, and publishing requires
    Neonyne's explicit go.
