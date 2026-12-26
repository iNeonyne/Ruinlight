# Eclipsia Game Development

Eclipsia (named by Neonyne 2026-12-26, formerly Ruinlight) is a
dark-fantasy pixel action RPG in **Unity + C#** for the POCO X6 Pro 5G.
Use this skill for every Eclipsia ticket: design, art, code, content,
balance, build and release. Companion skills: `game_making_workflow`
for tickets, roles and gates, and `unity_android_game_builds` for
Android packaging, updater and build presentation. Folder paths keep the old Ruinlight name; skill renamed to `eclipsia_game_dev` 2026-12-26. Production project (Framework V2, restarted from zero 2026-12-26):
`~/workspace/Eclipsia`. Repo: public `iNeonyne/Eclipsia` (old
Ruinlight URL redirects). Godot research and `~/workspace/ruinlight-godot`
are stopped, reference and reusable-assets only; never build production
in Godot. Publishing, releasing or sending an APK needs Neonyne's
explicit go for that build.

**Agents-only development (Neonyne, 2026-12-26):** agents do all code,
scenes, art, builds, tests, screenshots, docs and release preparation.
Neonyne directs, decides, playtests and gives publish go or no-go. Do
not ask Neonyne for manual editor, coding, asset, build or debugging
steps. Bring decisions, playable builds, screenshots, evidence and
blockers that truly need their choice, account approval, device
playtest or publish permission. Brainstorming is not a build go-ahead,
and "stop / don't build" stops work at once.

**Source of truth, in order:** Neonyne's latest explicit decisions,
then `~/workspace/ruinlight-design/gdd-canon.md`, then the working docs
in `~/workspace/eclipsia-handoff-review/Eclipsia_Agent_Handoff/` (README
and AGENT, docs 00 Master GDD, 01 Lore, 02 Story, 03 Gameplay, 04 Art,
05 Unity Technical, 06 Roadmap and Acceptance, 07 Decisions), then
marked working-canon proposals, then implementation suggestions. Agent
assumptions are listed explicitly and never presented as canon. Label
design material Confirmed, Working-canon proposal or Unresolved.
Handoff doc 06 is the canonical roadmap; `~/workspace/ruinlight-design/roadmap.md`
mirrors it, so update doc 06 first. Read the relevant doc section
before acting and keep the docs updated as decisions and work finish.
Do not reconstruct canon from memory or from this skill.

**Current gate: Gate 1A, split 2026-12-26.** 1A-Greybox: playable
Western Awakening Battlefield opening of Chapter 1, Ashes of the West,
placeholder art allowed with a placeholder inventory, no production/POCO
claims. 1A-Production: production art/audio, placeholder inventory zero,
POCO thermal/touch/playtest verdict — Gate 1A/C1 passes only there. All
pre-restart asset collections were deleted by Neonyne (recoverable trash);
never restore, reuse or present them, or the old Final Assets catalog, as
current. No dialogue drafting until Neonyne says so.

## Scope budget (fix audit item 2, 2026-12-26)

Production caps, not new canon; they bound what agents may start and never
override Neonyne/canon (chapter count stays changeable by decision, never
by silent accretion in a ticket). Every chapter/content ticket carries a
one-line ledger (planned/used/remaining) at brief, greybox and art-batch
start: forecast >90% of a cap warns, >100% stops new starts in that
category until a cut plan brings it back under.

| Category | Whole-game cap | Per-chapter cap |
|---|---|---|
| Chapters | 12 (3 arcs × 4) | 1 main-region focus + ≤1 revisit/transition |
| Regions / settlements | 5 regions, no 6th; ≤4 named settlements/region | ≤1 region debut, ≤1 new settlement |
| Sanctuaries | 15 (3/region) | ≤2 new (1 story + 1 optional/corrupted); Ch.1/finale 1 |
| Enemy families | 24 base; ≤1 rare + 1 corrupted variant each | ≤2 new base families (finale 0) |
| Bosses | ≤11 main (Ch.8 Echo trial boss-free) + 5 optional (1/region, incl. Ashwing) | ≤1 main boss/trial, ≤1 optional unlock |
| Side quests | 10 (2/region, §24.10) | ≤1 newly unlocked (finale 0); environmental micro-beats get no quest UI/rewards |
| Speaking cast | existing production cast (§24.10) | ≤2 newly speaking characters |
| New production assets | sum of chapter caps, no separate pool | ≤80 new manifest entries (100 region-debut/finale, 40 pure revisit); sub-caps 12 env prop/tile families, 4 VFX sets, 1 music track, 12 SFX |

Asset counting: 1 manifest entry = 1 authored production deliverable
(character/enemy/boss set, prop, tile family, VFX set, UI element, track,
SFX); frames/directions inside a set don't multiply it, a palette/material
variant is 1 entry not a new family, and placeholders scheduled to become
production that chapter count against the cap.

**Cut rules if over, in order:** (1) freeze new starts in that category
and count the overrun in units; (2) cut optional first — side quest →
environmental beat, optional boss → variant/rematch, extra sanctuary/
settlement merged into an existing route/settlement (no new fast-travel
node); (3) reuse before authoring — variant/reskin, shared tiles, existing
telegraph vocabulary/music stems; (4) merge beats/subzones into an
existing chapter, demote speaking NPCs to one-scene locals (§24.10
precedent), fold quest-givers into existing characters; (5) defer to
post-launch only if story/save/progression don't depend on it, with no
placeholder hooks shipped; (6) budget raise last — explicit
Neonyne/coordinator decision naming equal units cut elsewhere or the
accepted schedule/performance/test cost; borrowing from a future chapter
names its repayment chapter; splitting items to evade a cap is prohibited
and cross-category offsets (a boss paid for with props) need that same
explicit swap. Never cut locked canon beats, telegraph clarity, sanctuary
save/death loop, accessibility, art consistency or 120 FPS/60 Hz to meet
budget — cut breadth before depth/quality; a genuine cap-vs-canon conflict
goes to the coordinator, neither is broken quietly.

## Canon guardrails, in brief

Full guardrails live in `canon-guardrails.md`; open it before story,
character or content work. The lines that must never break silently:

- Fixed authored story, no branching choices. **Chapter count is not a hard limit (Neonyne, 2026-12-26): Muse is free to change the chapter count/structure as the story needs; the 12-chapter/3-arc plan (Arcs I 1–4 / II 5–8 / III 9–12, delegated fix-all 2026-12-26) is the working outline, not locked canon.**
  Elyra, an android created by the Supreme God Aevon to protect the
  world from the outside entity, learns who created her only in the
  finale, Chapter 12, told by the Supreme God (gdd §23–§24). Hints are
  allowed, confirmation is not. Never early-reveal her purpose, the
  entity's nature beyond an intelligent predator that wants to consume
  and overwrite the world, or the Divine War truth. The entity first
  notices Elyra when Nia dies at the end of Chapter 3 and Elyra's
  crystals destabilise (Neonyne Q24, 2026-12-26); do not reveal this
  to Elyra early.
  Q25 A+C: it hunts her because she can kill gods/free Aevon AND she is a person, not prey.
- Nia dies at the end of Chapter 3 shielding Elyra from a strong corrupted dragon-like monster (Ashwing, corrupted grave-wyvern, not a true dragon — Q23 + §25.8), because Elyra's power is incomplete. Cast expansion target is 25–35 named characters (delegated, 2026-12-26); West cast: Tomas Reed (scavenger merchant), Sister Alba (Seraphine priestess, first meal), Captain Vey (church scout, later doubts). Delegated surprise cast (2026-12-26): South Runa/Old Fen/Pip, East Branka/Kaizhar/Master Odo, North Letha/Soren/Mother Yara, Center Jun/Sol/Warden Asha; successor Selene, previous leader Father Corvin, entity unnamed; total named ≈30. **Speaking production cast (§24.10): core five + Alba, Vey, Runa, Pip, Branka, Kaizhar, Letha, Jun/Sol (+gods as shrine/voice beats); Tomas, Old Fen, Master Odo, Soren, Mother Yara, Warden Asha are demoted to local one-scene figures (names/lore retained, no recurring arc, no separate art batch; merged functions Odo→Branka's guild, Yara→Lirien shrine, Asha→Jun's sanctuary keeping, Fen→Runa's clan memory, Soren→Letha's archive, Tomas→Millow local trade).** Maren Holt is a man
  who only suspects Elyra's identity; in Ch.3 Captain Vey/scouts accuse her as "divine weapon/abomination" under orders — an accusation Elyra can doubt, not confirmation — and Maren privately confirms his suspicion for himself only and says nothing, deepening his guilt (Q22 as narrowed by gdd §23.1; he confirms his suspicion only, not creator/motive). He lives with a permanent visible
  corruption cost, and is present in the epilogue. The church worships
  all gods as a pantheon; church split three ways over Elyra — protect (Selene), hunt (scouts/Captain Vey under orders), use her (Corvin loyalists, secret divine-power agenda), Corvin's agenda secret/not doctrine (delegated Story Q30, Muse decision, 2026-12-26). **Bounded knowledge (§23.2): Selene believes from fragmentary prophecy/records Elyra is humanity's hope and must confront the Supreme God — she does not know Aevon created her, the motive, the trapped consciousness, or the entity's nature; her vow withholds interpretation/framing, never safety facts. Corvin knows only partial records (a god-killing divine weapon exists and can be controlled/used), not creator/motive/trapped consciousness.** Gods split individually regarding Elyra (Story Q29, Neonyne, 2026-12-26); Protector/Purist are philosophies only, each god has their own stance; Seraphine protects Elyra secretly, not openly (Story Q31, Neonyne, 2026-12-26; recognised by Elyra alone in Ch.9, §24.6; form/motive open, never confirms creator/motive). Artificial beings were built by ancient humans (Story Q27, 2026-12-26), now free people/families Elyra meets, not her siblings or predecessors, distinct from her Aevon creation.
- **Crystal forms (gdd §27, Neonyne 2026-12-26):** Dual Blades (Radiance, Ch.1), Sword (Ember, Ch.2), Scythe (Void, Ch.4); each = own basic chain + 3 fixed-element skills + 1 form-enhancing ultimate (Ch.8). Form button cycles forms (0.35 s morph, 1.0 s switch CD, no i-frames); cooldowns persist across forms, ult gauge shared, ult locks form; no 4th skill button/gear. Placeholder art only for forms; Gate 1A = Dual Blades + Dawnbrand only. Corruption ≠ element, distinct from white crystals (§26); cooldowns/repair/ult gauge separate; ult never below 1 HP.
- Everything scales. Death returns Elyra to the last sanctuary as a
  gameplay rule only, with no in-story explanation and no character
  referencing respawning.
- Isometric dimetric camera only for now. The side camera is parked as
  a later authored option outside demo and first-area scope; create no
  side segments, transitions, profile art or tickets for it until
  Neonyne says go.
- **Exodus (mortals scattered):** peoples once lived mixed in Threnos
  (Center); after Aevon's sacrifice they fled outward along four routes.
  Regional concentrations are settlement outcomes, never exclusive;
  minorities and mixed families exist everywhere (dragons in the Eastern
  mountains are the confirmed exception). Detail: `story-world-reference.md`.
- **Gods scattered:** the eight lesser gods served under Aevon in one
  order at Threnos; after his death no successor held them together and
  each went a separate way. A god's region/people ties are never
  exclusive. Detail: `story-world-reference.md`.
- Dawnbrand Arc unlocks in Chapter 1 by sanctuary, relic or remnant
  resonance, not by protecting Nia. Cinder Halo in Chapter 2 is the
  first protection choice for Nia. The first-area boss is the corrupted
  battlefield remnant. The approved style reference is
  `~/workspace/ruinlight-design/first-area-style-reference.webp`: warm
  cracked stone, white marble ruins with vines, a golden shrine, navy
  banners with a red cross, green reclaiming grass and purple
  corruption pools.

## Art consistency (hard rule)

Consistent art **per character** is very important: same face, hair, outfit,
colours, proportions across directions, expressions, animations, concept,
sprite, UI portrait. No drift between poses. A character is one construction,
not a new drawing every pose; reuse parts/cels, never generate poses
independently and hope identity survives.

Cast-wide consistency is a separate gate. Before any
cast set is called production, integrated, or added to the final-assets
viewer, one agent compares the whole cast side by side at the same scale:
proportions and head size, pixel density or chunk size, outline weight and
colour, face and eye language, palette discipline and light direction.
View that sheet on white, light marble, dark and battlefield backgrounds
at actual size and enlarged, so pale hair, skin and cloth do not vanish
on light screens. Label every image shown to Neonyne as concept, mock,
contact sheet or in-game screenshot, and placeholder or production, with
local or published version for builds. Placeholder sets stay testing-only
and out of the final-assets viewer.

Elyra anchors (Neonyne redesign 2026-12-26, Option A porcelain mourner,
from scratch, white crystals not red; supersedes old bob/gold-halo/purple/
red-core locked design — history only, gdd-canon §26): silver twin-tails, cracked porcelain face, black torn dress with dark red lining, white crystal core and white floating crystal shards (white crystals, not red).
Dark red is dress lining only, never crystal/core colour. Floating white
shards separate rig/VFX (never baked into body frames, never cover face/core).

Before any batch: identity sheet per major character (compact sheet per enemy
family) with five exact anchors — silhouette dimensions, grid/cell/foot row,
palette hex ramps, face module coordinates, 1–3 signature details + side/
mirror policy — plus do-not-change vs allowed-variation lists. Approve
cardinal turnaround (S/E/N/W: height, shoulders, head, feet row, palette,
handedness) before diagonals. Shared guide rows every view; back view has no
face. Concept picture first, Neonyne approves, then production.

### Pixel specs (decided 2026-12-26; change only by re-approving turnaround)

- Camera: fixed isometric dimetric angle, 2:1 ground-diamond logic.
- Hero body **48×72 px in 96×128 px cell** (128×160 wide skill/ult poses);
  NPCs 44–56×68–80; small enemies 32–48 tall; bosses scale by silhouette.
- **One PPU game-wide: 48 PPU** (72 px = 1.5 u). Pivot = **foot centre**, stored in
  metadata, never eyeballed. Author/export 1× PNG, integer scale only,
  nearest-neighbour, no bilinear, no arbitrary bitmap rotation, no JPEG.
- One locked light (above/front-left); painted light must not flip on mirror.
  Selective 1 px dark-plum outline on outer silhouette/major overlaps; inner
  seams use material shadow, not pure black. No pillow shading, no gradients/
  blur/AA inside sprites. Ramps: shadow→base→highlight, 3–4 values/material,
  hue-shifted. Backgrounds narrower value/saturation than characters.
  Elyra starting ramp (porcelain mourner, lock exact hexes on identity
  sheet): silver hair, porcelain face, black torn dress, dark red lining,
  white crystal core/shards (white, not red/purple), dark outline.
  no new colour for one pose/skill/enemy without palette approval.
- Colour never carries critical info alone: pair shape/icon/motion/label.
  Gameplay-critical shapes ≥3:1 local value contrast.

### 16-direction sprite-part rig

- Facing quantized 16 directions @22.5°, hysteresis against boundary flicker;
  fixed order `E,ESE,SE,SSE,S,SSW,SW,WSW,W,WNW,NW,NNW,N,NNE,NE,ENE`.
  Art facing separate from continuous movement/aim vector; test diagonals.
- Elyra/major bosses: draw all 16 (asymmetry: twin-tails, face cracks, core, dress,
  shard orbit make mirroring risky). Mirror 9→16 only after asymmetry audit;
  minor enemies/NPCs may use 8, data format still supports 16.
- Parts: cape/cloth back, leg/boot far+near, torso, skirt panels, belt,
  arm/glove far+near, head, hair back/front, face, ear units, halo, hanging
  crystal, core glow (overlay), shards[], per-skill weapon form, damage
  overlay; shadow separate. Each part: canvas, pivot, layer order by facing,
  palette ramp, allowed transforms. Sockets: foot_center, core, halo_center,
  hand_near/far, shard_orbit_center, head_top, face_center, hit_center.
- Hybrid rig: directional part sprites swapped by facing, transforms move
  parts with integer-pixel offsets; avoid mesh deformation stretching pixels.
  Shards/halo/cloth/core pulse procedural, pixel-snapped, follow-through
  lag 1–2 frames settling 3→2→1→0 px. Expressions = face-module swaps only.
- Frame budgets/direction: idle 4–6, walk 6 (100–140 ms/f), run 6–8,
  dash 3–5, basic melee 4–6/hit, skill 6–10, ult transform 10–16,
  hit react 2–4, death 6–10, interact 4–8. Pose-to-pose; 4 strong poses
  beat 12 mushy. Preserve pixel mass in squash; silhouette test every key
  pose; held pose ≥80 ms, impact hold 120–170 ms; player anticipation tiny,
  enemy anticipation long/clear. Naming `char_elyra_walk_se_03_cape_back.png`
  + metadata JSON (cell, PPU, pivot, palette version, direction order,
  mirror policy, parts, layer order, sockets, timings, identity version).
- Readability gates before approving a batch: actual POCO size + HUD,
  50%/25% shrink, silhouette, grayscale, busy background, 0.7 s glance,
  colour-vision sim, low/bright light, 16-direction turn (no bob/face-on-
  back/side-swap/light flip), thermal/FPS with full VFX.

## Level, VFX, combat and skill trees

Detail lives in `design-specs.md`; open it before those tickets. In
brief: handcrafted rooms composed by enemy role, at most 6 normal live
enemies and 3 simultaneous telegraphs, every damaging attack telegraphed
in pose, shape, colour and sound, melee crystal shards with soft
auto-aim and a dash, 200 ms input buffering into a 60 Hz combat
simulation, and Offensive, Defensive and Mobility trees with crystal
upgrades instead of gear. No node may change an element, add a fourth
skill button, or gate story progress on rare or optional drops.

## Performance target

Detail lives in `performance-and-packages.md`; open it before
optimization, build, updater or package tickets. In brief: **120 FPS
render plus 60 Hz combat simulation** on the POCO, judged after a 15
to 20 minute thermal soak in representative combat, with dynamic
resolution and quality protecting the render target. The simulation,
input buffering, interpolation and telegraph clarity never degrade.
Free assets and packages only, each with its licence recorded, and no
package owns canon, combat timing, save format or gates.

## Workflow and gates

- Parallel subagents, disjoint files, one integrator, reviewer + playtester;
  review code up front, no whack-a-mole fix cycles. Small approved tickets:
  goal in player terms, acceptance checks, files in/out of scope, canon/
  performance constraints, build/test/screenshot commands, risk flags
  (save/updater/permissions/network/licences/secrets).
- Asset tools: Sculta props/environment, Blender/BoneDry rig/animation, Hullyeah
  decimate/UV, RootCause decimated background flora; pin tool versions,
  Sculta standalone GPL tool only, never vendor its code.
- App pipeline (one app per job; versions/paths/licences in
  `~/workspace/tools/APPS.md`): LibreSprite sprites, Sculta-first props
  (Blender fallback), Tiled maps (LDtk cut), Inkscape icons, LMMS music,
  Audacity clean, ffmpeg capture, PIL validator/packer, oxipng PNG shrink,
  Git LFS large binaries. New-app routing (inklecate/gitleaks/scrcpy/
  spright/astcenc/jsfxr/uv) is canonical in
  `device-evidence-and-property-testing-merge.md` §3; ticket evidence
  names the app gate run or why it was skipped.
- Roadmap order after the current Phase 1A gate and its POCO verdict:
  Phase 2 open-world foundation, Phase 3 progression, Phases 4 to 6
  Arcs I to III, Phase 7 art, audio and UI, Phase 8 release plumbing,
  Phase 9 post-launch. Keep the roadmap doc and Space updated when work
  finishes, and label published and local versions honestly.
- Evidence before "done": compile clean, QA/autotest pass, in-game screenshot/
  video at phone size, POCO FPS/thermal numbers for feel/perf claims.
  Prove Android packaging early with a throwaway APK at milestone start
  and after engine, package, Gradle or import changes, run as the same
  user and environment with the same init scripts and caches as the final
  build. Compile, autotest and Linux builds never prove APK packaging,
  and a demo is not close while packaging is unproven or blocked. Freeze
  the project during packaging, screenshots and autotests, record the
  state built from, and label any package built while fix agents were
  editing as stale. After a stopped fix pass, audit its partial untested
  edits before resuming.
- Data-driven everything: regions, settlements, species, factions, gods,
  sanctuaries, dungeons, bosses, enemies/variants, map fragments, chapters,
  skills, routes, tree nodes — stable string IDs, validation fails build on
  missing refs/canon violations. Story content separate from world/system data.
- **Unity architecture checklist:** separate story/world data, gameplay
  rules, presentation; small components, no giant manager; data-driven
  definitions (ScriptableObjects/validated JSON → typed C#); no story text
  in combat code or chapter logic in generic systems; semantic Input
  System actions only; C# events/interfaces at module boundaries;
  versioned saves resilient to added/missing fields; centralised pixel
  import policy (PPU 48, point, no compression); reproducible tests for
  cooldown independence, resource separation, analysis, save/load,
  sanctuary behaviour.
- **Gate 1A acceptance:** fresh-save playthrough start→boss→sanctuary, no
  soft-locks; skill elements immutable at runtime; cooldowns independent,
  repair/ultimate separate; ultimate never below 1 HP; bestiary closed in
  combat; rare variants unmarked (no sting); known issues documented.

## Ticket checklist

- [ ] Scope-budget check: ticket ledger vs the Scope budget caps above
      (chapters/regions/sanctuaries/enemies/bosses/side quests/assets);
      over cap = cut plan per the cut rules before new starts.
- [ ] Canon check: Elyra/Aurelith, Nia/Maren, first-area/Ch.1 beats,
      Dawnbrand Arc, corrupted battlefield remnant boss, corruption ≠ element
      and ≠ Elyra's white crystals; loadout/resources/gear/story/scaling/death/bestiary.
- [ ] Camera/scale check: isometric only for now (side parked later;
      no side scenes or art in demo or first-area tickets); hero 48×72 in 96×128 cell,
      one PPU (48), foot-centre pivot; Gate 1A (greybox, then production) is the gate.
- [ ] Identity check: sheet anchors, palette, pivot, direction/mirror policy.
- [ ] Feel check: buffer/dash/aim/hitstop/telegraph numbers from `design-specs.md` or justified.
- [ ] Level/VFX check: metrics, exit lanes, telegraph budget, colour language.
- [ ] Tree/upgrade check: node jobs, caps, schema, validation, respec rule.
- [ ] Perf check: 120 FPS render (8.33 ms) + 60 Hz sim, interpolation/input-buffer latency, draw calls, pools, atlases, overdraw,
      dynamic-resolution ladder, POCO thermal soak plan; Unity + C# project path (`~/workspace/Eclipsia`) and no Godot production dependency.
- [ ] Evidence: compile, QA and autotest, Android packaging proof, phone-size screenshot or video, FPS numbers where feel or performance is claimed.
- [ ] Roadmap/docs updated; published vs local labelled; no publish without go.

## Available connectors

- Use `muse.connector_search` to find other connectors and `muse.skill_search` to find related skills.

- If nothing here fits, look on the web for a maintained API or MCP server and set it up with [Custom Connectors and MCPs](/opt/muse/skills/custom-connector-setup/SKILL.md), or build a custom connector.

## Alternatives for better results

- Prove a smaller playable slice on the device before scaling content, when the open question is feel, readability or performance.
- Show a concept picture and get Neonyne's verdict before producing a batch, when the look is still being decided.

## Reference

- `canon-guardrails.md` in this folder: full canon, character, mystery-pacing, species and camera guardrails. Open it with `muse.read` before story, lore, character, dialogue or content tickets.
- `design-specs.md` in this folder: level design, camera, asset pipeline, VFX, combat and movement tuning numbers, skill-tree/crystal-upgrade, balance and procedural rules — open before level, VFX, combat, balance or progression tickets. `vfx-deep-merge.md`: effect registry, pixel flipbook production, eight-element shape/motion identity, corruption-vs-Void separation, hit-spark variants, trails, dissolve, telegraph shape vocabulary, weather particles, boss VFX, Built-in RP fill/FSE budgets — open with design-specs before any VFX ticket. `ui-systems-specs.md`: UI/UX/HUD, systems batch (save/dialogue/input/audio/AI) and batch-3 gaps (typography/icons/map/tutorial/difficulty/photo/replay/mod/save-tamper) — open before UI, HUD, save, dialogue, input, audio or enemy-AI tickets. `story-world-reference.md`: god/church/region/Exodus detail — open before story, lore or content tickets.
- `performance-and-packages.md` in this folder: 120 FPS budgets, thermal gate, updater rules, approved free Unity package layer, sustained-vs-cold budget, bound-matched ladder, effective-format import audit (pixel whitelist), ANR/backgrounding, startup budget, reproducible release/keystore, 6000.3.31f1 version checks, Built-in RP quality trap (URP advice excluded), batch-5 battery/refresh, compress-once-at-atlas and packing-risk gaps. Open it with `muse.read` before optimization, profiling, build, updater or package tickets.
- `atmosphere-input-audio-merge.md` in this folder: touch gestures, advanced pathfinding, weather, day/night, water, lighting/post, cutscene staging, camera cinematics, music composition, sound synthesis — open before input, AI-navigation, atmosphere, cutscene or audio tickets. `soundtrack-deep-merge.md`: cue sheet, leitmotif registry/transformations, region/god/boss themes, adaptive structure choice, fatigue/frequency space, mobile mix/master, LMMS plan→render→measure workflow, stem delivery + QA — open before soundtrack/music tickets. `cutscene-merge.md`: deeper cutscene gaps (Timeline/Cinemachine decision gate — Timeline not installed, needs ticket+go; blocking marks, dialogue blocking without drafting, sprite acting, hold-to-skip/seek-end, letterbox, iso shot cameras, audio-sync clock, captions, QA fixtures) — open with it before any cutscene ticket.
- `unity-6000.3-notes.md` in this folder: Unity 6000.3 C#/.meta/GUID, Input System at 120 render/60 sim, 2D collision/layers/dash, sprite Animator, data assets, isometric Tilemap, BuildReport/Addressables, physics-tuning discipline and multiplayer/leaderboard/seasonal/live-ops out-of-scope guardrails. Open it with `muse.read` before Unity code, input, physics, animation, data, tilemap or build tickets.
- `batch1-tech-merge.md` in this folder: shaders/VFX timing/telemetry/crash/cloud-save/achievements/gamepad — open before those tickets.


## Spec templates (2026-12-26 selective kit merge)

For substantial content only, use `templates/` beside this skill (index: `templates/README.md`): character, encounter, skill, quest, asset and feature specs, `level-beat-map.md`, `playtest-probes.md`, `prototype-brief.md`. Process/review discipline lives in `game_making_workflow` (review freeze, UNVERIFIABLE, lifecycle, decision/tool templates). Framework V2 building is authorised (Neonyne, 2026-12-26) until Neonyne stops it; publishing/sending an APK still needs explicit go each time.

## 3D reference only (2026-12-26 merge graft E)

- `3d-reference-only.md` in this folder: REFERENCE ONLY notes on Unity 3D physics/PhysX, NavMesh, Animator blend trees/Avatar Masks/root motion/humanoid IK, glTF/GLB budgets, lighting/GI/lightmaps/URP, dissolve/outline/fresnel shaders, 3D orbit camera, CSG/blockout, and transferable three.js/Godot-3D concepts. NOT Eclipsia direction — no 3D models, 2D isometric pixel sprites at 48 PPU remain; no NavMesh/behaviour-tree adoption or unapproved tools without a tool-evaluation decision. Open it only when Neonyne raises a future-3D question.

## Story and world reference (moved detail)

God names, Story Q28-Q33, god-stance pointer, approved story
improvements, region improvements, capitals/settlements, and the
Exodus and Gods scattered guardrails live verbatim in
`story-world-reference.md` in this folder. Open it with `muse.read`
before story, lore, god/church, region/settlement or content tickets;
`canon-guardrails.md` holds the fuller guardrails and wins on conflict.

## Level design / greybox (2026-12-26 selective merge)

Companion skill `level_design` (`~/workspace/custom-skills/level_design/`)
is mandatory for any Eclipsia map/zone/arena ticket. Neonyne verdict
2026-12-26: first area flat, clipping, random design, camera not
following — root cause was art/scatter before proven layout. Rules:
greybox first (metrics from real Elyra controller: foot box, walk/run,
dash, shard/skill ranges, telegraph radii, camera view), authored
critical path + one West landmark, terraces/walls/stairs + background/
foreground layers + contact shadows, value hierarchy ground<props<cast,
foot-box collision contract + foot-Y sorting walk-tested, camera
deadzone/lookahead/clamp tested all directions, room-graph gating/
soft-lock check (Dawnbrand resonance), intensity sawtooth with
sanctuary breathers, teach-develop-twist-combine, uncoached playtest
probes. Assets are made to fit the proven greybox, never before it.
No random prop scatter. Sources/licences: level_design/THIRD_PARTY.md.

## Camera / feel / assets / UI (2026-12-26 selective merge)

Distilled own wording from awesome camera-systems, create-game-assets,
game-feel, game-ui-ux (Apache-2.0, commit 2edd54a) + Serion89/gamedev
screenshot method (MIT, commit 60c0b9d); detail in `design-specs.md`
Camera/Asset/VFX sections and `ui-systems-specs.md` UI section and level_design visual-iteration method.
No router/wholesale. Non-negotiables: Cinemachine first, frame-rate-
independent follow in LateUpdate on interpolated transform, deadzone
overflow + eased lookahead, clamp view not centre, hard-cut respawn,
shake offset last; asset manifest + approved seed + families from
seed, reject fake transparency/pseudo-pixel, contact+in-game proof;
feel tiers from real events, visual-only squash/shake, reduce-shake/
flash/motion options; one CanvasScaler policy, safe-area anchors,
size-sweep screenshots. Visual fixes: fixed-camera before/after,
name the fault, one change at a time, frame-time counts shown.

## Systems batch (2026-12-26 selective merge)

Distilled own wording from awesome unity-tilemap-2d/animation/input/
physics/build-pipeline + disciplines performance/save/dialogue/
input-systems/physics-tuning/procedural/audio/game-ai (Apache-2.0,
commit 2edd54a); detail in `ui-systems-specs.md` Systems batch,
unity-6000.3-notes residuals, performance residuals. Most source
material was already grafted; only gaps added. No router, gear/loot,
permadeath, branching story, Yarn/second dialogue system, FMOD/Wwise,
NavMesh/BT adoption, 3D/humanoid or Unity 6.7 material. Non-
negotiables: atomic save writes + backup fallback, schema version
with refuse-newer/migrate-older, plain-data stable-ID saves validated
before applying, autosave separate file at safe boundaries; Ink
compile gate + dead-end walk, stable line IDs now, sticky hub choices,
dialogue effects fire once; rebinding with conflicts/reset, pause
always reachable, last-device prompts, curve ≠ sensitivity; physics
step aligned to 60 Hz tick, one interpolation owner, history reset on
teleport/respawn/pool reuse, parametrised tunnelling regression;
procedural data-first generation, graph-quality sweep, retained seed
corpus; perceptual volume sliders, −18 LUFS/−1 dBTP mobile target,
stem/bar/stinger adaptive music with hysteresis; AI FSM-first
promotion gate, A* vs Dijkstra oracle, one velocity owner per tick;
package lines pinned to 6000.3 (Extras 6.0.x, Input 1.20.x — verify
registry), stripping ladder skipping Low, Build Profile API + boot
scene check, NDK preflight.

## Open world streaming (2026-12-26 selective merge)

Neonyne: Eclipsia is open world; demo small chunks are not the
target feel. Seamless continuous regions, chunks invisible:
persistent base scene + Addressables additive spatial cells,
overlap seams ≥ camera half-view + lookahead, predictive load
(~2 s at run/dash velocity) + unload hysteresis, bounded
activation queue, one streaming authority with refcounted shared
deps and stale-request invalidation, collision-ready before
active, fast-travel/death destination prepared before commit.
POI/landmark density over map size (~30 s travel), delta
persistence by stable ID (collected/cleansed/discovered never
respawn on cell reload), distance-scaled AI/physics ticking
outside active combat. Detail: level_design Open world section.
Sources own wording: Nice-Wolf unity-level-design (MIT),
jammyfu world-streaming (MIT), Godot open-world concepts only
(LGPL-3.0, no text/code, Godot specifics stripped). No game
building from this merge alone; greybox streaming proof first.

## Top-shortlist merge
Read `top-shortlist-merge.md` for Scenario/MengTo/tea-x/claude-dev/save-quest-story/QA-accessibility/bilgehandk selective rules. Mandatory combat ticks, quest graph, visual QA matrix, uGUI cost.

## UI/UX selective merge (2026-12-26)

Detail in `ui-systems-specs.md` UI/UX section; sources/licences in
THIRD_PARTY.md. Landscape Android action RPG only. Non-negotiables:
frame/inventory/rank before layout (survival > action > goal >
ambient, default not shown), wireframe/anchor table + screen-state
map + focus graph per screen, centre stays gameplay, contextual HUD
never hides survival/cooldown-ready/boss in combat, left-thumb move /
right-thumb action arc with centre dead zone and no shared tap rows,
visual-first feedback <100 ms with denied reasons, cooldown-ready
pop, off-screen threat direction, segmented boss bar, one notification
queue max 2–3, tabular stable layout tested at longest values,
container heights scale with font, silhouette-readable icons,
Continue/Resume default focus, Back one level preserving state,
settings live preview, truthful loading, interruptible transitions,
confirm/armed second tap for irreversible choices, death screen
deliberate tap, teach-by-doing one mechanic per beat skippable and
replayable, accessibility surfaced at first boot (subtitles default
with speaker/direction, per-element colour encoding, granular assist
sliders, pause anywhere), backgrounding auto-pauses, audit by
landscape screenshot matrix + squint/grayscale/chaos/gamepad/new-player
passes with testable findings. **Never** auto-battle, monetisation,
dark patterns, retention tricks, rarity/gear-compare, portrait/DOM
patterns. No game building from this merge alone.

## Lore / writing selective merge (2026-12-26)

Detail in `lore-writing.md`; sources/licences in THIRD_PARTY.md.
**Text dialogue only, no voice acting (Neonyne).** Non-negotiables:
consequence chains (cause/consequences/tensions) for every new lore
element, history as pressure with layered locations, geography-first
settlements, rules before exceptions, factions with public/private
wants and internal doubt, tone contract (grief + ordinary warmth),
iceberg delivery with contradictory blame myths, coherence pass
before locking; dialogue from locked beats + voice cards, each line
two jobs, subtext over statement, exposition through conflict/need,
silence/action beats, phone-readable boxes, blind name-stripped
attribution test ≥80%, separate review pass for drift/leaks. Canon
guardrails win; craft never creates canon. No branching, screenplay
format, router, second canon tree, or game building from this merge.
Voice-card merge (2026-12-26, same file): inventory-first cards with
observable markers, accepted+rejected sample lines, fixed address
per relationship, evolving verbal habits, state-pass vs voice-pass
separate, core cards (Nia first) before Ch.1 dialogue final;
dialogue-review audit strong/drifting/merged with swap test and
exposition budget; per-chapter consistency check (behaviour, belief,
blind spot, want-vs-need) citing both lines. Sources/licences in
THIRD_PARTY.md.
Quest/environmental merge (2026-12-26, same file): quest =
reason+task+visible change, one-line hook, journal in Elyra's
voice, side quests mirror themes, coherence/DAG/stable-ID check,
no branching endings or gear rewards; environment as evidence
(layered time, traces of use, absence, subtraction test), item
descriptions 2–3 sentences naming person/place/event, barks from
voice cards keyed to world state, codex optional/biased/never
required. Sources/licences in THIRD_PARTY.md.
Story merge 2 (2026-12-26, same file): **dark fantasy locked,
story freedom — Muse may change story as it sees fit, records
changes in canon/docs, tells Neonyne when done, no batch-asking.**
Productive-darkness audit (violence payer, compromise chain,
investment anchor, defiance thread, institution anatomy; no
grimdark decoration/nihilism), narrative as player-operated
system (pillars, beat ledger with stable IDs, scene/sequel,
templates as diagnostics never moulds), character arc design
(wound→belief→want/need, arc type on purpose, deepening rule,
transformed climax action), power/scarcity/religion-as-practice
checks. Sources/licences in THIRD_PARTY.md.
Story merge 3 (2026-12-26, same file): pacing/foreshadowing
(concept budget ~2/chapter, promise/question records with overdue
review, cluster/gap + sagging-middle checks, fair-play traces),
belief systems (truth vs belief layers, experiential root,
practice before doctrine, reinterpretation after god deaths,
legitimation beneficiary+doubter, transmission/boundary,
parameter sweep), monoculture audit (internal diversity on ≥3
axes, on-screen counterexample, biology informs never dictates,
anthropological sweep, evolved-not-designed sediment, third-order
cascade). Sources/licences in THIRD_PARTY.md.
Story merge 4 (2026-12-26, same file): cosmic entity (scale
mismatch shown sideways, never fully described/explained,
wrongness ladder normality→anomaly→apparent rules→adaptation→
price, terror>horror>revulsion, author-known/player-partial
rules, legible want/alien logic, mimicry fails on personhood,
rational people, purple corruption not borrowed iconography) and
naming/language (naming level only, no conlang; sound palettes
derived from locked canon, shared Threnos root with regional
drift, pronounceable, collision + cast-distribution audits,
grounded invented meanings). Reject Lovecraft imitation, Zalgo.
Sources/licences in THIRD_PARTY.md.
Narrative production packet (2026-12-26, same file): frozen input
packet, dependency order (world→quest→environment/barks→review;
dialogue only when Neonyne authorises), ID/knowledge handoffs,
consistency matrix, blocker fix/re-verify cap of two rounds,
scale modes. No agent-team harness, no branching.

## Gap-skills merge
Read `gap-skills-merge.md` for boss selector/cast-log/dodge gates, combat generosity/latency/channel stagger, POCO app-playtest method, probe/situations/journeys, narrative voice/function craft. No lock-on/parry/branching/adviser/editor-control without Neonyne.

## Coding-skills merge
Read `coding-skills-merge.md` before code/review/refactor/debug tickets: layer test (pure rules / presentation / data), pattern restraint, 4-phase debugging with regression test, Unity refactor hazards (string-wired callers, Inspector snapshot, characterization first). Coding merge 2: task-size architecture tiers with complexity ceiling (spike/slice/system/platform), grep-able Unity anti-pattern checklist after every edit, Update-tax budget (delete empty/polling Updates, manager tick only with POCO profile evidence). No DI container/router/DOTS/URP migration without tool-evaluation ticket.

## Model/pixel merge
Read `model-pixel-merge.md` before sprite/model tickets: anatomy/mannequin pilot, 3D-render-to-pixel palette snap/flicker vote, engine-exact sheets+metadata, fixed-camera contract. 3D behind scenes only, never mirror Elyra, PPU48. **Props 3D-pixel style (Neonyne, 2026-12-26): 3D-like volume inside isometric pixel sprites, no real 3D in game, Sculta first always; pilot 3 (column/wagon/tree) for review before batching all props; deleted pre-restart samples are not to be restored or reused.** Pixel merge 2: route asset to cheapest exact method, whitebox previs + scale lock before detail, palette-swap variants first, deterministic recipe+seed+palette as source with pixel-diff/palette/seam checks, layer-stack volume proof for chunky props (check views only, one final view). Reject paid NB3/Celgrid generation. Pixel Forge gaps: feature-scale lock (large assets only), isolated-pixel/notch counts, touching-tone delta, light-bias measurement, brief+falsification sweep, loop-pop metric, UI-as-UI audit, one-pass repair ceiling. Animate gaps: procedural parameterised cycle generator, key poses before inbetweens timed to combat ticks, animated preview before sheet packing. Rigging/IK rejected for cast (authored frames/part swaps only); articulated-prop exception needs own ticket + Neonyne go. Pixel-design deep gaps in `pixel-design-deep-merge.md`: cluster craft (jaggies/banding/doublies), selective AA/selout limits, shared-ramp palette architecture + saturation budget, material shading recipes, dither taxonomy (no error-diffusion in production), tileset repetition/value-noise audit, mobile read-order, pixel UI states/bars/font, animation principles pixel-adapted (arcs, smear, value-shift sub-pixel). 2D sweep gaps in `2d-skills-merge.md`: iso parallax, Built-in fake lighting/normal maps/long shadows, Sprite Masks, Animator variants/culling/Write Defaults, sheet audit/trim, joints/effectors/trigger occupancy, Inkscape/pixel-font/TMP, UI-kit proof, Tiled/RuleTile/dual-grid Wang, mockup extraction/seam scoring, elevation sort/picking — open before any 2D ticket. Vegetation gaps in `vegetation-merge.md`: species-as-numbers/scale-first, tree/bush/grass construction, cluster-volume lighting, rooted shared-wind sway, season/region state swaps, corruption wrong-growth variants, habitat placement/footprint sorting, overdraw tiers + QA sheet — open before vegetation tickets. yuki001 gaps in `yuki001-game-dev-merge.md`: paradigm-per-system choice, generated-image rubric loop + chroma-key rules, video-frame reference extraction, design-review smallest experiment.

## Character-design merge
Read `character-design-merge.md` before character/concept/cast tickets: brief + constraint list, black-fill silhouette, shape language, cast lineup gate (accent+silhouette ownership), identity/expression/turnaround sheets, anatomy pass, sprite visual contract, golden frames. Elyra locked, no gacha/rarity/imitation.

## Isometric merge
Read `isometric-merge.md` before map/tile/prop/pathfinding tickets: one derived transform + round-trip picking gate, front-most-tile sort key for multi-tile, footprint-before-art, seamless shape-before-texture, 47-tile transition inventory, deterministic interior variants, no corner-cutting pathfinding, layered map data. No router/Godot/Canvas/ComfyUI. Pixelfx gaps: height bands as data, volumetric iso VFX (telegraph footprint stays exact), pitched acts with ground-point shadow. Read `localization-merge.md` before string/translation tickets: headless checker gate (placeholders/tags/keys/width/plurals), whole messages never concatenated, fix translation not source.

## Encounters/bosses/dungeons/balance merge
Read `encounters-balance-merge.md` before encounter, boss, dungeon or balance tickets: encounter card + role=distinct answer + spawn fairness + fixtures + idempotent rewards; boss answer-sentence, reach-sized arena, phase-at-decision-boundary, strike-once swept/clipped, multi-socket, replay matrix; Phase 1A slice ladder + atomic transactions; dungeon role-graph/carve-order/clearance-erosion/separate RNG streams/cutaway/save identity; realised DPS, survival margin, threat budget, skill value axis, ult self-damage pricing, three-state validation; time-first curves, wall diagnostics, income-vs-cost, percentile variance, script-checked tables. Balance-review gaps: analytic dominance matrix + transitive chains, dead-node causes, severity thresholds, Monte Carlo sample/seed/sensitivity, paired capped edits, cross-system-second multiplicative audit, hoarding check, deliberate-asymmetry guard. Combat gaps: distance-bridge contact-on-damage-tick, combat tables as contracts + headless telegraph checker, enemy-AI decision-surface fixtures with transition assertions. Balance-loop gaps: loop sentence + nested timescales, verb closure, burnout schedule, polarity brakes, resource sources/sinks/converters/caps table, decisions at converters, zero-state recovery, perceived difficulty audited separately from TTK. Hit-feel/combo/telegraph/skill gaps: chain escalation ladder, directional shake, haptic rate limit, outcome-dependent cancel matrix + chain-advance/advantage/interruptibility, boss debut-in-isolation + exam skill ledger + tracking turn cap + recognition probe, skill aim class + cooldown commit/no-target rule + cast movement. No auto-battle/gacha/gear/rarity/parry/stamina/lock-on/idle/prestige/pity/style-meter.

## Planning/roadmap merge
Read `game_making_workflow/planning-roadmap-merge.md` before planning/roadmap/milestone work: doc 06 is the only roadmap (edit first, then mirror), no parallel roadmap and no Phase 0 restart (current gate Phase 1A), playable-increment phrasing, riskiest question first, MoSCoW + cut triggers, slice audit, velocity-based estimates. Planning never invents features or canon.

## Story fix-all / completion / batch-1 pointers
Moved verbatim to `story-world-reference.md` (final section) to keep SKILL.md under 500 lines — read it before story/boss/finale or shader/VFX/telemetry/crash/cloud/achievements/gamepad tickets.

## Final gap audit pointers (2026-12-26)
`final-gap-gameplay.md`: status/control/resistance, hit intake/grace, alert/leash/reset, projectiles/areas, defence/escort/channel objectives. `final-gap-art-audio.md`: SFX deep, audio accessibility, UI motion mechanics. `final-gap-tech.md`: Vulkan/GLES3, target API 36, low-memory, Addressables updates, editor tooling, manifest/IPC, save durability. Open relevant file before those tickets.

## Device evidence / property testing / new apps (2026-12-26)
`device-evidence-and-property-testing-merge.md`: Android evidence ladder beyond Unity Profiler (gfxinfo census, Perfetto trace, Simpleperf, meminfo pairs, LMK/ANR/OOM separation, capture-perturbs-thermals), property/fuzz testing for save round-trip/migration, parsers and state machines (mostly-valid generators, shrink + seeded regression corpus, no new test package without tool-evaluation), and routing for inklecate/gitleaks/scrcpy/spright/astcenc/jsfxr/uv. Open before POCO performance/ANR/memory or save/parser/state-machine test tickets.
`unity-plugin-gaps-merge.md`: object pooling reset contract, ProfilerMarker/FrameTimingManager device evidence, uGUI canvas-split + list virtualisation. Open before combat-spawn, POCO performance, or bestiary/inventory UI tickets. Plugin packages (UniTask/VContainer/Wwise/etc.) not approved — tool-evaluation ticket first.
