# Ruinlight — Upgrades / Skill Trees + Unity Android Optimization Research

Status: ready-to-use implementation guidance, 2026-12-26.
Scope: Offensive / Defensive / Mobility trees, crystal upgrades, sprite atlases,
pooling, sorting, URP, POCO X6 Pro 5G thermal/FPS, build size and updater.

Canon constraints that govern every recommendation:

- Exactly **3 normal skills + 1 ultimate**; every skill has a permanently fixed
  element and an automatic crystal form. No manual weapon switching, no
  equippable/changeable elements, no conventional weapon/armor gear.
- Three separate combat resources: individual skill cooldowns, crystal-repair
  energy, ultimate gauge/transformation. Never merge them.
- Three skill trees: **Offensive, Defensive, Mobility**. Linear progression
  plus optional branching. Resets only at sanctuaries.
- Normal skills unlock at fixed story points; ultimate through a major memory;
  5–7 major abilities from memories; optional bosses may reward unique crystal
  abilities/materials without adding a fourth skill button.
- Death returns to last sanctuary; everything scales; weaknesses are revealed
  by hitting enemies. Consistent art per character is a hard rule.
- Working-canon kit: Dawnbrand Arc (Radiance), Cinder Halo (Ember),
  Umbral Lance (Void), ultimate Eclipse Requiem. Treat names/elements as
  replaceable data until Neonyne approves/revises them at Gate 1A.

---

## 1. Skill-tree design rules

### 1.1 Topology: three trunks, five tiers, light cross-links

Use three readable trunks rather than an open constellation web. A practical
small-team default is three trunks, five tiers deep, with about one cross-link
per tier; this produces pure and hybrid builds without making the mobile UI or
balance surface explode. Avoid strict upgrades and prerequisite taxes: a node
that is better in every situation, or four boring nodes before one interesting
node, is not a real choice. [S1]

Recommended Ruinlight topology per tree:

- **5 tiers**, unlocked by points spent in that tree plus story chapter gates.
- **3 columns per tree**: left = conditional/specialist, centre = reliable core,
  right = risk/reward or combo route.
- **18–24 nodes per tree** at full-game scope; **9–12 nodes per tree** in the
  first playable slice. Total full-game target: 54–72 tree nodes, not hundreds.
- **One capstone per tree**, mutually exclusive in effect because points are
  scarce, even if the UI does not hard-lock other capstones forever.
- **Cross-links:** 3–5 total across all trees, each expressing a real hybrid
  fantasy, e.g. Mobility perfect-dodge feeds Offensive combo gauge.
- **No dead prerequisite nodes.** Every prerequisite must be useful alone.
- **Respec only at sanctuaries**, free or cheap in demo; cost is travel/ritual,
  not punishment. This encourages experimentation on mobile sessions.

### 1.2 Node jobs and ratios

Tag every node with exactly one job:

| Job | Meaning | Target share |
|---|---|---:|
| Stat | Changes a number, preferably conditionally | ~50% |
| Verb | Grants/changes an action: extra dash charge, counter, guard step | ~30% |
| Rule | Changes how a system resolves: perfect dodge refunds cooldown | ~15% |
| Capstone | Build-defining end node | ~5% |

Verb/rule nodes should hold most of the power budget; flat stat nodes should
not. Convert flat stats into conditional stats where possible: damage to
full-health enemies creates an opener build; damage to low-health enemies
creates an executioner build. [S1]

Hard bans for Ruinlight nodes:

- No node changes a skill element, adds a fourth normal skill button, or adds
  manual weapon switching.
- No node makes one skill strictly best against every enemy; elemental
  weakness/analysis must remain meaningful.
- No mandatory node for basic movement, dash, repair, or ultimate access.
  Those are core verbs, not tree taxes.
- No cooldown reduction so large that individual cooldown management disappears.
  Cap total cooldown reduction per skill, suggested **35%** before data tuning.
- No repair-energy node that makes shard damage irrelevant; repair must remain
  a tactical resource.
- No ultimate node outside the separate ultimate upgrade track except small
  gauge-source modifiers in trees.

### 1.3 Write builds before nodes

Define at least three player-described builds and require every node to serve
one build, teach one system, or open one combo route:

1. **Dawn Executioner (Offensive):** opens with Dawnbrand Arc, chains into
   Umbral Lance, deletes analyzed/weakened targets, fragile if surrounded.
2. **Crystal Bastion (Defensive):** shield forms, repair efficiency, counter
   windows, slower but survives boss patterns and corrupted sanctuaries.
3. **Eclipse Dancer (Mobility):** dash/perfect-dodge chains, combo-route speed,
   ultimate gauge from flawless movement, low margin for error.

Hybrid examples: Bastion + Dancer = counter-dodge tank; Executioner + Dancer =
combo-route assassin; Executioner + Bastion = boss duelist.

### 1.4 Tree content sketches

These are implementation-ready node families, not final canon names. Keep IDs
stable and names replaceable.

#### Offensive tree

Fantasy: crystal forms hit harder when the player reads weakness, sequence,
and enemy state correctly.

- Tier 1: conditional damage vs analyzed weakness; combo-route window +;
  skill hit-stop clarity / small damage vs full-health enemies.
- Tier 2: Dawnbrand Arc follow-up shard; Cinder Halo burn tick vs grouped
  enemies; Umbral Lance pierce through analyzed targets.
- Tier 3 verb/rule: finishing a combo route refunds part of the first skill's
  cooldown; hitting a weakness builds ultimate gauge faster; critical shard
  break on enemy guard.
- Tier 4: element-specific mastery nodes for Radiance/Ember/Void that change
  behaviour, not element: wider arc, lingering halo, lance echo.
- Capstone choices: **Executioner** (massive damage below health threshold),
  **Route Master** (combo finishers repeat a weaker echo), or
  **Weakness Hunter** (analyzed weakness hits briefly expose a core).

#### Defensive tree

Fantasy: crystal shield/repair/body integrity; survive without becoming passive.

- Tier 1: max health/integrity, repair-energy gain from counters, reduced
  chip damage while casting.
- Tier 2: shield form duration, shard-break resistance, sanctuary repair
  efficiency, corruption resistance in corrupted zones.
- Tier 3 verb/rule: perfect guard/counter creates a repair pulse; taking a
  heavy hit grants brief crystal armor; low-health desperate aggression from
  canon becomes controlled rather than purely punitive.
- Tier 4: revive-at-sanctuary protection, boss telegraph damage reduction if
  standing in correct safe arc, repair while moving at reduced rate.
- Capstone choices: **Aegis Heart** (periodic shield), **Undying Core**
  (once per sanctuary rest, survive lethal hit), or **Corruption Sink**
  (absorb corruption hazards for repair energy at capped rate).

#### Mobility tree

Fantasy: dash, positioning, perfect dodge, route speed, exploration.

- Tier 1: move speed in combat, dash recovery, turn/soft-aim responsiveness.
- Tier 2: extra dash charge with long recharge, dash through small enemies,
  reduced skill recovery after dash-cancel.
- Tier 3 verb/rule: perfect dodge slows time briefly and builds ultimate;
  dashing through a telegraph marks the enemy analyzed faster; combo routes
  can start with dash without breaking sequence.
- Tier 4: air/step platforms in ruins, rift-step shortcuts, fall/corruption
  hazard recovery, faster sanctuary fast-travel preparation.
- Capstone choices: **Stormstep+** (dash leaves crystal afterimage that
  detonates), **Phantom Route** (perfect dodge resets dash), or
  **Eclipse Dancer** (flawless chain increases skill speed until hit).

### 1.5 Points, costs, pacing

Suggested economy for tuning, not canon numbers:

- Skill points: **1 per level**, plus story/memory grants. By Chapter 5 the
  player should complete roughly one tree's core path or split across two.
- Node costs: Tier 1 = 1, Tier 2 = 1, Tier 3 = 2, Tier 4 = 2, Capstone = 3.
- Materials gate only verb/rule/capstone nodes; ordinary stat nodes cost points
  only. This prevents material farming from blocking basic build expression.
- Rare/unique materials from rare variants and optional bosses unlock optional
  branches/capstone variants, never mandatory story progression.
- First respec free at first sanctuary; later respecs cost a common material or
  require resting. Never use premium currency.
- UI must show: owned, available, locked by tier, locked by story, cost,
  exact effect, combo-route connections, and respec result before confirming.

### 1.6 Combo routes in the tree UI

Combo-route data is shared between combat and tree UI. The tree should display
possible connections, while experimentation, visual cues, tutorials, and combat
challenges teach execution. Implementation rules:

- Route graph nodes are skills/abilities, not tree nodes; tree nodes modify
  windows, refunds, echoes, or finishers.
- Show discovered routes fully; show undiscovered routes as silhouettes with
  element/form icons, not exact inputs, until tutorial/challenge reveals them.
- Every route needs: input sequence, timing window, cancel rules, target
  requirement, VFX cue, audio cue, damage/element rule, tree modifiers.
- Validate at build time: every route references real skills and appears in
  tree display data; every displayed connection resolves to a route or is
  explicitly marked lore-only.

---

## 2. Crystal upgrades (separate from skill trees)

Crystal upgrades improve the body/weapon system, not equipped gear. Keep four
tracks distinct in data, UI, save, and balance:

| Track | Improves | Currency/source | Guardrail |
|---|---|---|---|
| Crystal integrity | Shard count, break resistance, repair speed | Common crystal materials | Never removes repair decisions |
| Crystal forms | Sword/spear/bow/shield behaviour per skill | Boss/relic/memory materials | Never changes fixed element |
| Ultimate | Duration, damage/effectiveness, reduced self-damage | Memory/divine materials | Separate from tree state |
| Major abilities | 5–7 memory abilities | Bosses, ruins, relics, story | Permanent once unlocked |

Rules:

- **No conventional gear stats.** Rewards are crystal upgrades, materials,
  memories, abilities, map fragments, sanctuary restoration.
- **Form upgrades change verbs:** wider Dawnbrand arc, Cinder Halo orbit count,
  Umbral Lance echo, shield counter window. Avoid pure +damage ladders.
- **Repair energy upgrades** increase capacity/efficiency but keep a cost for
  severe damage and ultimate aftermath.
- **Ultimate self-damage** is capped, non-lethal, and reduced by its own track;
  ultimate should feel terrifying/powerful, not like a punishment button.
- **Optional-boss abilities** integrate as combo finishers, passives, movement
  verbs, or form modifiers. They must not become a fourth normal skill button.
- **Rare variant unique materials** are optional accelerants/variants. Q200 is
  decided yes, but unique drops must never gate main-story completion.
- Save format stores stable IDs and ranks, never display names or scene refs.
  Migrations must handle renamed working-canon skills/materials.

### 2.1 Data schema checklist

Each tree node definition should contain:

- `id`, `treeId`, `tier`, `column`, `job` (stat/verb/rule/capstone)
- `prerequisiteIds`, `crossLinkIds`, `exclusiveGroupId` if any
- `pointCost`, `materialCosts[]`, `storyGateFlag`, `chapterGate`
- `effectId`, `effectParams`, `affectedSkillIds`, `affectedElementIds`
- `comboRouteIds`, `uiIconId`, `uiNameKey`, `uiDescriptionKey`
- `balanceTags` for automated checks: damage, cooldown, repair, ultimate,
  mobility, survivability, exploration

Build-time validation must fail if:

- A node changes element, adds a skill button, or references missing IDs.
- A capstone is reachable without tier investment or has no build identity.
- Total cooldown reduction, repair gain, ultimate gain, or damage multiplier
  exceeds configured caps.
- A required story boss needs an element/ability not obtainable by then.
- A material required for mandatory progression only drops from rare variants,
  optional bosses, or deep dungeons.

---

## 3. POCO X6 Pro 5G performance target

Reference device facts: Dimensity 8300-Ultra, Mali-G615 GPU, 6.67-inch
2712×1220 AMOLED, up to 120 Hz, 480 Hz touch sampling. [S2] This is a strong
midrange/flagship-border device, but the panel resolution and refresh rate can
create heat quickly if rendered naively at native resolution and 120 FPS.

### 3.1 Frame-rate policy

- **Simulation tick:** **60 Hz** fixed combat/world tick, decoupled from
  render (decision 2026-12-26; supersedes earlier 120 Hz sim target).
- **Default render target:** **120 FPS** in combat/exploration after
  thermal soak, presentation interpolating between 60 Hz sim states;
  timestamped input buffered (~120 ms) and consumed on the next tick.
- **Fallback:** dynamic quality ladder (below) protects 120 FPS;
  render FPS cap 120 → 90 → 60 only as last-resort thermal protection
  or explicit battery mode. Combat fairness never depends on render FPS.
- **Menus/sanctuary/dialogue:** cap to 30 or 60 FPS depending on animation;
  do not render static UI at 120 FPS.
- **Battery/thermal saver:** 30 FPS render, lower render scale, reduced VFX.
- Frame budgets: 60 FPS = 16.67 ms, 90 FPS = 11.11 ms, 120 FPS = 8.33 ms.
  Leave 20–25% headroom on a cold device; for the 120 FPS target aim
  roughly 6–7 ms cold so thermal clock reductions do not immediately
  miss the 8.33 ms frame. [S3]

Gate rule: judge FPS after **15–20 minutes** of representative combat on the
POCO, not from Editor, emulator, or a two-minute cold run. Record median,
95th percentile, worst frame, tick ms, draw calls/SetPass calls, GC alloc,
memory, battery/thermal state, and render scale.

### 3.2 Starting budgets for the small build

These are engineering budgets to prove by profiling, not promises:

| Area | Small-build budget | Full-game guardrail |
|---|---:|---:|
| Combat tick (60 Hz) | ≤2.5 ms typical, ≤3.5 ms p95 | No per-frame allocations in tick; tick frame still inside 8.33 ms |
| Main thread frame | ≤6–7 ms cold at 120 FPS target | ≤8.33 ms sustained after soak (ladder applied) |
| Draw calls in combat | ≤120 preferred, ≤150 hard | Frame Debugger audited per region |
| SetPass calls | As low as possible; investigate spikes | SRP Batcher compatible materials |
| Active enemies | 12–20 combatants + boss | AI updates staggered by distance |
| Pooled projectiles/VFX | Prewarmed caps per encounter | No Instantiate/Destroy in combat loop |
| Damage numbers | Pooled, capped, merged for DoTs | Accessibility toggle respected |
| Texture memory | Atlas pages loaded per region/encounter | No all-game atlases resident |
| GC alloc in combat | ~0 B/frame steady state | Spikes treated as bugs |
| APK/demo download | Keep small; v0.1.1 was ~17.8 MiB | Content packs/delta for growth |


---

## 4. URP settings for Ruinlight

Use URP Mobile renderer/pipeline assets with quality tiers. Mobile GPUs are
sensitive to overdraw, draw calls, and memory bandwidth; consolidate cameras,
reduce command-buffer overhead, manage resolution/frame rate, and use thermal
management/Adaptive Performance where available. [S4]

Recommended starting tiers:

| Setting | Battery | Balanced (default) | Quality |
|---|---:|---:|---:|
| Render FPS cap | 30 | 60 | 90/120 if sustained |
| URP Render Scale | 0.65–0.75 | 0.75–0.85 | 0.9–1.0 |
| HDR | Off | Off unless bloom proof | Optional, 32-bit precision |
| Depth Texture | Off | Off unless shader needs it | Only for approved effects |
| Opaque Texture | Off | Off unless refraction proof | Only for approved effects |
| MSAA | Off | 2x if edges need it | 2x/4x after profiling |
| Shadows | Blob/fake only | One cascade, short distance | Higher res after soak |
| Post-processing | Minimal | Bloom/vignette only if cheap | Approved effects only |
| VFX particles | Reduced | Standard caps | Higher caps, same gameplay |
| Dynamic resolution | On | On | On with higher floor |

Notes:

- Render Scale scales game rendering, not native UI resolution; keeping UI at
  native resolution preserves text/button clarity while saving fill rate. [S5]
- Depth/Opaque textures create extra camera textures/copies; enable only when a
  named shader/effect requires them. [S5][S6]
- HDR can help bloom/wide lighting but costs bandwidth; disable on lower tiers
  unless the art direction proves it is needed. [S5][S6]
- Prefer one main camera. Avoid camera stacking for HUD/world separation unless
  profiling proves the cost is acceptable.
- Use SRP Batcher-compatible materials. Audit Frame Debugger for SetPass calls,
  not only draw calls.
- Pixel art must stay crisp: point/no filtering where appropriate, consistent
  pixels-per-unit, integer-ish scaling choices, and render-scale tests on device
  to ensure sprites do not shimmer or blur inconsistently per character.

## 5. Sprite atlases, textures, sorting

### 5.1 Atlas strategy

Separate textures per sprite cause separate draw calls; sprite atlases combine
sprites into one texture so Unity can batch them. Create separate atlases for
sprites used at the same time, different compression needs, and frequent vs
infrequent sprites to avoid loading unused memory. [S7]

Recommended atlas groups:

- `atlas_hero_core`: Elyra body parts, expressions, dash/run/skill poses.
- `atlas_hero_ult`: ultimate transformation parts/VFX, loaded before boss/story
  moments or kept resident only if memory budget allows.
- `atlas_enemies_west`, `atlas_enemies_south`, etc.: per-region enemy sets.
- `atlas_boss_<id>`: boss-specific parts/telegraphs, loaded for encounter.
- `atlas_world_west`, etc.: region props/tiles/sanctuary pieces.
- `atlas_ui_core`: HUD, buttons, icons, skill-tree nodes, bestiary icons.
- `atlas_vfx_combat`: shards, slashes, telegraphs, hit sparks, damage numbers.
- `atlas_portraits`: dialogue portraits, loaded outside combat where possible.

Rules:

- One atlas page target: **2048×2048 max** for mobile character/UI sets unless
  profiling/memory proves larger is safe; split by region/encounter before
  growing page size.
- Padding: at least 4 px; more for mipmapped/rotated sprites. Disable rotation
  for UI atlases. Tight packing for character/enemy sprites; test bleeding.
- Read/Write disabled unless runtime texture editing is required; enabling it
  duplicates CPU/GPU memory.
- Compression: ASTC for Android textures where quality allows; pixel-art hero
  atlases may need higher-quality ASTC block size or uncompressed only if size
  and memory budgets still pass. Test per-character consistency after compression.
- Mipmaps: on for world/3D props viewed at varying distance; usually off or
  carefully tested for UI and crisp pixel sprites.
- Variant atlases for lower-resolution quality tiers if texture memory becomes
  the bottleneck; do not ship duplicate full-size atlases in the base APK.

### 5.2 Sorting model

Use broad sorting layers plus deterministic order bands:

1. `Background` — sky, distant ruins, parallax.
2. `Ground` — floors, roads, sanctuary platforms.
3. `GroundDecals` — cracks, corruption, shadows, telegraphs under actors.
4. `WorldPropsLow` — props behind actors by Y/depth.
5. `Actors` — hero, enemies, NPCs, bosses; Y-sort within band.
6. `WorldPropsHigh` — foreground pillars, arches, tree canopies.
7. `VFX` — slashes, shards, hit effects, ultimate aura.
8. `UIWorld` — enemy level, weakness labels, interaction prompts.
9. `UI` — HUD/menus on canvas.

Implementation rules:

- Multi-part characters use a **Sorting Group** per actor so body, cape, halo,
  shards, and weapon forms sort as one unit; internal part order is fixed data.
- Y-sort only actors/props that need interweaving. Static ground/tile chunks
  should batch; individual tile sorting costs performance and should be reserved
  for props/actors that must pass in front/behind each other. [S8]
- Sorting order formula must be stable and debuggable, e.g.
  `order = baseBand + round(-worldY * 100) + actorTieBreaker`.
- Telegraphs render under actors but above ground; weakness/level labels render
  above VFX but below HUD. Debug sorting-band visualiser is mandatory.
- Rare variants use palette/part swaps from the same enemy atlas where possible;
  do not double enemy atlas memory for a 5% variant.
- Consistent art per character: same pixel scale, outline weight, palette,
  proportions, face/hair/outfit across directions, expressions, animations,
  portraits, and UI icons. Atlas compression must not change identity colours.

## 6. Pooling, CPU, GC, AI

Pooling reduces repeated Instantiate/Destroy overhead and GC pressure; Unity
provides `UnityEngine.Pool` APIs, main-thread only. [S9] Pool anything spawned
repeatedly in combat:

- Crystal shards, skill projectiles/forms, hit sparks, slash arcs, telegraphs.
- Damage numbers, weakness labels, loot/material pickups, XP motes.
- Enemy prefabs by archetype, boss adds, dungeon room props.
- Audio one-shots, UI list rows for bestiary/skill tree/inventory-like screens.

Pooling rules:

- Prewarm during loading/sanctuary/room transition, never during a boss cast.
- Reset state in `OnGet`/dedicated reset method, not `Start`.
- Caps are gameplay budgets: if a pool is exhausted, merge/cull cosmetic VFX
  before dropping gameplay-critical telegraphs or hit feedback.
- No string formatting, LINQ, closures, `GetComponent` searches, or allocations
  in the 60 Hz tick steady state. Cache components and reuse buffers.
- AI decision ticks staggered: near enemies every tick/few ticks, far enemies
  at lower rate, off-screen enemies sleep. Pathfinding/steering budgets per frame.
- Physics: prefer deterministic 2D/isometric hit shapes in simulation data;
  use Unity physics only where it proves cheaper and stable. Avoid per-frame
  raycasts for every enemy.
- UI: split static HUD canvas from dynamic panels; update text/bars only when
  values change; pool bestiary/tree rows; disable hidden panels with
  `SetActive(false)`, not alpha zero.

## 7. Thermal/FPS management

Phones throttle CPU/GPU clocks when hot; a cold two-minute test will not reveal
sustained performance. Leave frame-time headroom, cap frame rate by context,
lower render resolution, and use Adaptive Performance/thermal warnings to scale
quality before the OS forces a harsher drop. [S3][S4][S6]

Dynamic quality ladder protecting the 120 FPS render target, in order
(log every step change; recover upward when cool):

1. Reduce render scale by 0.05 steps to a floor (~0.65; UI stays native).
2. Reduce cosmetic VFX/particle caps and damage-number frequency.
3. Reduce shadow resolution/distance or switch to blob shadows.
4. Reduce post-processing/bloom.
5. Reduce VFX density tier / glow count.
6. Cap render FPS 120 → 90 → 60 only as last-resort thermal protection
   or explicit battery mode (30 only in battery saver).
7. Never reduce the 60 Hz simulation tick, input polling/timestamping/
   buffering, interpolation, telegraph clarity/duration, enemy fairness,
   or hit-feedback minimums to save thermals.

Settings to expose: Quality (Battery/Balanced/Quality), FPS cap, render scale
auto/manual, VFX density, damage numbers, screen shake, reduce motion,
high-contrast telegraphs, left-handed controls, UI scale.

## 8. Build size and updater

Current demo APK is small; full game growth will come from atlases, audio,
regions, bosses, and chapter content. Design update structure before content
scale:

- **Base APK:** engine, core code, hero core atlas, UI core, West slice,
  sanctuary/bestiary/tree UI, first chapter essentials.
- **Content packs:** per-region atlases/audio/scenes, later chapters, optional
  dungeons/bosses, high-resolution portrait packs.
- **Addressables:** structure content into cannot-change-post-release static
  content and can-change-post-release dynamic content; remote catalog enables
  content updates without rebuilding the whole app, but content-state files must
  be saved for each published release to keep updates small. [S10][S11]
- **GitHub distribution:** if not using Play Asset Delivery, host packs/catalog
  on GitHub Releases or another approved CDN; manifest contains version,
  versionCode, buildId, pack hashes, sizes, min app version, save compatibility.
- **Updater decision order:** small data/content pack first, delta patch second,
  full APK only with explicit user consent and exact size shown. Never merge
  “Pack update” and “App update” wording.
- **Delta readiness:** deterministic builds where feasible, stable asset IDs,
  avoid timestamp/random data in bundles, keep Addressables groups granular by
  region/chapter, record bundle hashes in release manifest.
- **Save safety:** updater never deletes saves; migration tested from previous
  public version; rollback/fix-forward plan before publishing.
- **Size budgets:** base APK target ≤150 MB for demo/early access unless
  Neonyne approves larger; each region pack target ≤50–100 MB; balance/data
  pack target ≤1 MB; hotfix pack target ≤10 MB. These are planning budgets,
  not canon, and must be revised after art/audio scale is known.

Build checklist:

- IL2CPP ARM64 release build; strip unused engine code; audit included shaders.
- Texture/audio compression per platform; no Read/Write textures by default.
- Remove Resources-folder bulk loading; use Addressables/direct references.
- Audit duplicate assets in bundles; shared hero/UI/VFX atlases in one group.
- Record APK/AAB size, pack sizes, hashes, versionCode, save version, Unity
  version, Git commit, and content catalog version for every release.

## 9. Profiling protocol and gates

For every slice/gate:

1. Build IL2CPP development build for profiling; release build for final FPS.
2. Install on POCO X6 Pro 5G; start from cool device, battery above 50%,
   brightness fixed, Game Turbo state recorded.
3. Run representative route: sanctuary → exploration → multi-enemy combat →
   skill combo/ultimate → boss/mini-boss → bestiary/tree UI → sanctuary.
4. Soak 15–20 minutes; capture Unity Profiler, Frame Debugger screenshots,
   debug HUD values, and device temperature/battery drain if available.
5. Compare median/95th/worst frame time before/after each optimization; change
   one variable at a time. [S3]
6. Fail the gate if: sustained FPS below target, tick over budget, GC spikes in
   combat, draw/SetPass calls unexplained, sorting errors, telegraphs unreadable,
   hero identity drifts between directions/portraits, or update download is
   larger than the approved pack/delta budget.

## 10. Implementation checklist

### Skill trees / crystal upgrades

- [ ] Tree topology: 3 trunks × 5 tiers, 18–24 nodes/tree full game.
- [ ] Node jobs tagged; verb/rule nodes hold most power.
- [ ] No element change, fourth skill, manual switching, or gear stats.
- [ ] Points/materials/story gates separated; rare materials optional only.
- [ ] Combo routes shared between combat and tree UI; validation passes.
- [ ] Crystal integrity/forms/ultimate/major abilities separate tracks.
- [ ] Sanctuary-only respec with preview and save migration tests.
- [ ] Mobile tree UI readable at POCO size, left-handed friendly, UI scale safe.

### Optimization

- [ ] URP tiers: Battery/Balanced/Quality with dynamic render scale; 120 FPS render + 60 Hz sim default, FPS cap last in ladder.
- [ ] HDR/Depth/Opaque textures off unless named effect proves need.
- [ ] Atlases by hero/enemy region/boss/world/UI/VFX/portraits.
- [ ] Sorting layers/groups/Y-sort bands with debug visualiser.
- [ ] Pools prewarmed for shards/VFX/damage numbers/enemies/pickups/UI rows.
- [ ] Zero steady-state GC alloc in combat tick; profiler proof.
- [ ] Thermal ladder reduces render scale/cosmetics before FPS cap; never 60 Hz sim/input buffering/interpolation/fairness.
- [ ] Addressables/content packs/delta updater manifest with hashes/sizes.
- [ ] POCO soak gate recorded for every playable slice.

## Sources

- [S1] Skill Trees That Make Builds, Not Shopping Lists — https://gamedesignerx.com/blog/skill-trees-that-make-builds-not-shopping-lists
- [S2] POCO X6 Pro specs, Xiaomi — https://www.mi.com/my/product/poco-x6-pro/specs/
- [S3] Unity Mobile Optimization guide/checklist — https://www.eshannaithani.com/blogs/unity-mobile-game-optimization-guide and https://www.eshannaithani.com/blogs/unity-mobile-performance-checklist
- [S4] Unity Manual: Optimize rendering on mobile — https://docs.unity.com/en-us/engine/7000.0/manual/analysis/mobile-performance-optimization/mobile-optimize-rendering
- [S5] Unity URP Asset manual — https://docs.unity3d.com/Packages/com.unity.render-pipelines.universal@10.3/manual/universalrp-asset.html
- [S6] Unity Mobile Optimization: Hit 60 FPS — https://devforgeunity.com/unity-mobile-game-optimization/
- [S7] Unity Manual: Sprite atlases — https://docs.unity.cn/7000.0/Documentation/Manual/sprite/atlas/atlas-introduction.html
- [S8] Unity Manual: Tilemap Renderer Modes — https://docs.unity.cn/2022.1/Documentation/Manual/Tilemap-Isometric-RenderModes.html
- [S9] Unity Manual: Pooling and reusing objects — https://docs.unity.cn/6000.6/Documentation/Manual/performance-reusable-code.html
- [S10] Unity Addressables: Content update workflow — https://docs.unity3d.com/Packages/com.unity.addressables@1.19/manual/ContentUpdateWorkflow.html
- [S11] Unity Addressables for Android — https://docs.unity3d.com/Packages/com.unity.addressables.android@1.0/manual/build-for-pad.html
