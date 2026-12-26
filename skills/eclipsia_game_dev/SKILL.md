# Eclipsia Game Development

Eclipsia (named by Neonyne 2026-12-26, formerly Ruinlight) is a
dark-fantasy pixel action RPG in **Unity + C#** for the POCO X6 Pro 5G.
Use this skill for every Eclipsia ticket: design, lore/story/dialogue,
characters, pixel art/sprites, levels/maps, combat/skills/balance,
Unity C# code, shaders/VFX, UI, audio, cutscenes, weather/atmosphere,
telemetry/crash reporting, cloud save/achievements, controller/gamepad,
builds, testing and release — even when the request only mentions Elyra,
Nia, Maren, a god/region, crystal shards, sanctuaries or the Western
Awakening Battlefield without naming Eclipsia. Companion skills:
`game_making_workflow` for tickets, roles and gates, `level_design`
(mandatory for any map/zone/arena ticket) and `unity_android_game_builds`
for Android packaging, updater and build presentation. Folder paths keep
the old Ruinlight name. Production project (Framework V2, restarted from
zero 2026-12-26): `~/workspace/Eclipsia`. Repo: public
`iNeonyne/Eclipsia` (old Ruinlight URL redirects). Godot research and
`~/workspace/ruinlight-godot` are stopped, reference and reusable-assets
only; never build production in Godot.

This file holds invariants and routing only. Open the routed detail
file before acting; never work from this summary or memory alone.

## Fast route (read first, 10 seconds)

Symptom index for all skills: `~/workspace/custom-skills/INDEX.md`. Full routing table at end of this file. Combat/forms/balance → `design-specs.md` + `encounters-balance-merge.md`. Story/canon → `canon-guardrails.md`. Art/sprites → `character-design-merge.md` + `pixel-design-deep-merge.md`. Map/depth/POI → `level_design` skill + `isometric-merge.md`. APK/Gradle → `unity_android_game_builds`. Tickets/agents → `game_making_workflow`.

## Non-negotiable invariants

**Agents-only development (Neonyne, 2026-12-26):** agents do all code,
scenes, art, builds, tests, screenshots, docs and release preparation.
Neonyne directs, decides, playtests and gives publish go or no-go. Do
not ask Neonyne for manual editor, coding, asset, build or debugging
steps. Bring decisions, playable builds, screenshots, evidence and
blockers that truly need their choice, account approval, device
playtest or publish permission. Brainstorming is not a build go-ahead,
and "stop / don't build" stops work at once. Framework V2 building is
authorised (Neonyne, 2026-12-26) until Neonyne stops it.

**GitHub source vs publish gate:** source auto-uploads to
`iNeonyne/Eclipsia` hourly and after milestones without asking, after a
secret audit. Publishing/releasing/sending an APK needs Neonyne's explicit
go for that build, every time. Label published vs local honestly.

**Source of truth, in order:** Neonyne's latest explicit decisions,
then `~/workspace/ruinlight-design/gdd-canon.md`, then the working docs
in `~/workspace/eclipsia-handoff-review/Eclipsia_Agent_Handoff/` (README
and AGENT, docs 00 Master GDD, 01 Lore, 02 Story, 03 Gameplay, 04 Art,
05 Unity Technical, 06 Roadmap and Acceptance, 07 Decisions), then
marked working-canon proposals, then implementation suggestions. Agent
assumptions are listed explicitly and never presented as canon. Label
design material Confirmed, Working-canon proposal or Unresolved.
Handoff doc 06 is the canonical roadmap; `~/workspace/ruinlight-design/roadmap.md`
mirrors it, so update doc 06 first, then the mirror. Keep docs and the
Docs Space updated as decisions and work finish. Do not reconstruct
canon from memory or from this skill.

**Current gate: Gate 1A, split 2026-12-26.** 1A-Greybox: playable
Western Awakening Battlefield opening of Chapter 1, Ashes of the West,
placeholder art allowed with a placeholder inventory, no production/POCO
claims. 1A-Production: production art/audio, placeholder inventory zero,
POCO thermal/touch/playtest verdict — Gate 1A/C1 passes only there. All
pre-restart asset collections were deleted by Neonyne (recoverable
trash); never restore, reuse or present them, or the old Final Assets
catalog, as current. New final/production assets go in the Eclipsia Final
Assets Space (`ruinlight-final-assets`, dark theme); placeholders/replaced
sets/source files stay out.

**Dialogue scope, no voices:** Chapter 1 dialogue authorised by Neonyne
2026-12-26 (`content/dialogue/chapter1.ink`, game format in
`GAME-FORMAT.md`, Ink runtime integrated); later chapters' dialogue
not authorised until Neonyne says so. Text only, no voice acting.

**Free only:** free assets, packages, tools and fonts only, each with
its licence recorded (`THIRD_PARTY.md` for skill merges); CC0 only if it
fits the theme, recoloured/reworked. No paid asset/package/tool without
Neonyne's explicit approval for that item. No package owns canon,
combat timing, save format or gates; unapproved plugins need a
tool-evaluation ticket first. Reject paid generation routes named in
the routed art files.

**Story freedom, bounded:** dark fantasy is locked. Muse may change
the story as it sees fit, records changes in canon/docs, and tells
Neonyne when done, without batch-asking — but locked invariants and
Neonyne's decisions are never silently broken; craft never creates canon.

## Canon invariants (detail: `canon-guardrails.md`, `story-world-reference.md`)

- Fixed authored story, no branching choices. **Chapter count is not a
  hard limit (Neonyne, 2026-12-26):** the 12-chapter/3-arc plan (Arcs
  I 1–4 / II 5–8 / III 9–12) is the working outline, changeable as the
  story needs, never by silent accretion in a ticket.
- Elyra, an android created by the Supreme God Aevon to protect the
  world from the outside entity, learns who created her only in the
  finale (Chapter 12 in the working outline), told by the Supreme God
  (gdd §23–§24). Hints allowed, confirmation is not. Never early-reveal
  her purpose, the entity beyond an intelligent predator that wants to
  consume and overwrite the world, or the Divine War truth. The entity
  first notices Elyra when Nia dies and her crystals destabilise; it
  hunts her because she can kill gods/free Aevon and because she is a
  person, not prey. Do not reveal this to Elyra early.
- Nia dies at the end of Chapter 3 shielding Elyra from Ashwing, a
  corrupted grave-wyvern (not a true dragon), because Elyra's power is
  incomplete. Cast target 25–35 named characters (≈30 delegated);
  speaking production cast and one-scene demotions are fixed in
  `canon-guardrails.md` (§24.10) — no new speaking character or art
  batch outside it without a scope-budget cut/decision.
- Maren Holt is a man who only suspects Elyra's identity; Ch.3
  accusations ("divine weapon/abomination") are accusations Elyra can
  doubt, not confirmation; Maren confirms his suspicion for himself
  only, says nothing, lives with a permanent visible corruption cost,
  and is present in the epilogue.
- The church worships all gods as a pantheon and splits three ways
  over Elyra (protect / hunt / use); bounded knowledge holds — Selene
  and Corvin know only fragments, never creator/motive/trapped
  consciousness/entity nature; a vow withholds framing, never safety
  facts. Gods split individually regarding Elyra; Protector/Purist are
  philosophies only. Seraphine protects Elyra secretly, not openly,
  and never confirms creator/motive.
- Artificial beings were built by ancient humans, now free
  people/families Elyra meets — not her siblings or predecessors,
  distinct from her Aevon creation.
- Exodus and Gods scattered: peoples once lived mixed in Threnos
  (Center) and fled outward; the eight lesser gods served under Aevon
  in one order and scattered after his death. Regional/god
  concentrations are settlement outcomes, never exclusive; minorities
  and mixed families exist everywhere (dragons in the Eastern
  mountains are the confirmed exception).
- Dawnbrand Arc unlocks in Chapter 1 by sanctuary, relic or remnant
  resonance, not by protecting Nia. Cinder Halo in Chapter 2 is the
  first protection choice for Nia. The first-area boss is the corrupted
  battlefield remnant. Approved style reference:
  `~/workspace/ruinlight-design/first-area-style-reference.webp` (warm
  cracked stone, white marble ruins with vines, golden shrine, navy
  banners with red cross, green reclaiming grass, purple corruption
  pools).
- Everything scales. Death returns Elyra to the last sanctuary as a
  gameplay rule only — no in-story explanation, no respawn references.
- Isometric dimetric camera only for now. The side camera is parked as
  a later authored option outside demo and first-area scope; create no
  side segments, transitions, profile art or tickets for it until
  Neonyne says go. Eclipsia is open world: seamless continuous regions
  with invisible chunks; demo small chunks are not the target feel,
  and greybox streaming proof comes before building on it.

## Crystals and forms (gdd §26–§27, Neonyne 2026-12-26)

- **White crystals (§26):** Elyra's crystal core, floating shards and
  crystal effects are white — never red, coral or purple. Dark red is
  dress lining only. Corruption is not an element and stays visually
  distinct from the white crystals. Floating white shards are a
  separate rig/VFX layer, never baked into body frames, never covering
  face or core.
- **Crystal forms (§27):** Dual Blades (Radiance, Ch.1), Sword (Ember,
  Ch.2), Scythe (Void, Ch.4); each has its own basic chain + 3
  fixed-element skills + 1 form-enhancing ultimate (Ch.8). Form button
  cycles forms (0.35 s morph, 1.0 s switch cooldown, no i-frames);
  cooldowns persist across forms, ultimate gauge is shared, ultimate
  locks form. No 4th skill button, no conventional gear; progression
  is levels + crystal upgrades (Offensive/Defensive/Mobility trees).
  No tree node may change an element, add a fourth skill button, or
  gate story progress on rare/optional drops. Placeholder art only for
  forms; Gate 1A = Dual Blades + Dawnbrand only. Cooldowns, repair and
  ultimate gauge are separate resources; ultimate never drops Elyra
  below 1 HP.

## Elyra and art invariants (detail: routed art files)

- **Elyra = production v3, colder less-gold** (Neonyne approved
  2026-12-26; production sprite integrated: short white bob,
  half-lidded red eyes, flat mouth, paler porcelain skin, thin muted
  antique-gold halo circlet + red forehead gem, round antique-gold ear
  units, black segmented armour dress with matte gunmetal/silver trim
  (gold accents only: halo/ears/belt clasp), purple lining, red chest
  gem, mechanical gloves/legs, white floating crystal shards separate
  layer; supersedes A3 Cloak Wanderer and porcelain-mourner identity,
  gdd-canon §26). Purple = lining only, red = eyes/gems only, crystals
  white. Halo/ear units ARE part of this design.
- Consistent art **per character** is a hard rule: same face, hair,
  outfit, colours and proportions across directions, expressions,
  animations, concept, sprite and UI portrait. A character is one
  construction, not a new drawing per pose; reuse parts/cels, never
  generate poses independently and hope identity survives.
- Cast-wide consistency is a separate gate: before any cast set is
  called production, integrated, or added to the final-assets viewer,
  compare the whole cast side by side at the same scale (proportions,
  head size, pixel density, outline, face/eye language, palette, light
  direction) on white, light marble, dark and battlefield backgrounds
  at actual size and enlarged. Sprites must present well on white/light
  screens, not only the battlefield. Label every image shown to
  Neonyne concept/mock/contact sheet/in-game screenshot, placeholder or
  production, local/published for builds. Concept first, approved, then batch.
- Before any batch: identity sheet per major character (compact sheet
  per enemy family) with five exact anchors — silhouette dimensions,
  grid/cell/foot row, palette hex ramps, face module coordinates, 1–3
  signature details + side/mirror policy — plus do-not-change vs
  allowed-variation lists. Approve cardinal turnaround (S/E/N/W) before
  diagonals; shared guide rows every view; back view has no face.
- Pixel specs (decided 2026-12-26; change only by re-approving the
  turnaround): fixed isometric dimetric angle, 2:1 ground-diamond
  logic; hero body **48×72 px in 96×128 px cell** (128×160 wide
  skill/ult poses), NPCs 44–56×68–80, small enemies 32–48 tall, bosses
  scale by silhouette; **two locked PPU tiers (2026-12-26 HD approval): 48 characters/tiles/UI/VFX** (72 px = 1.5 u) **and 128 HD detailed props** (foot pivot 0.5/0.02, one declared world height per kind, scale = declared ÷ (pxAbovePivot ÷ 128), never per-instance; Elyra-vs-HD density gap open — Elyra ≈192 px proposed, not done/approved);
  pivot = foot centre, stored in metadata, never eyeballed; author/
  export 1× PNG, integer scale only, nearest-neighbour, no bilinear,
  no arbitrary bitmap rotation, no JPEG; one locked light
  (above/front-left) that must not flip on mirror; selective 1 px
  dark-plum outline, no pillow shading/gradients/blur/AA inside
  sprites; 3–4-value hue-shifted ramps per material; backgrounds
  narrower in value/saturation than characters; no new colour for one
  pose/skill/enemy without palette approval; colour never carries
  critical info alone (pair shape/icon/motion/label), gameplay-critical
  shapes ≥3:1 local value contrast; elements keep strong contrast and
  must not blend together.
- 16-direction rig: facing quantized 16 directions @22.5° with
  hysteresis, fixed order `E,ESE,SE,SSE,S,SSW,SW,WSW,W,WNW,NW,NNW,N,NNE,NE,ENE`;
  art facing separate from continuous movement/aim. Elyra/major bosses
  draw all 16 (twin-tails, face cracks, core, dress, shard orbit make
  mirroring risky — never mirror Elyra); mirror 9→16 only after an
  asymmetry audit; minor enemies/NPCs may use 8, data format still
  supports 16. Parts are directional sprites swapped by facing with
  integer-pixel offsets (no mesh deformation stretching pixels);
  shards/cloth/core pulse procedural, pixel-snapped, follow-through lag
  1–2 frames settling 3→2→1→0 px; expressions are face-module swaps only.
  Parts: cloth back, leg/boot far+near, torso, skirt panels, belt,
  arm/glove far+near, head, hair back/front, face, hanging crystal, core
  glow overlay, shards[], per-skill weapon form, damage overlay; shadow
  separate. Sockets: foot_center, core, hand_near/far, shard_orbit_center,
  head_top, face_center, hit_center. Frame budgets/direction: idle 4–6,
  walk 6 (100–140 ms/f), run 6–8, dash 3–5, basic melee 4–6/hit, skill
  6–10, ult transform 10–16, hit react 2–4, death 6–10, interact 4–8;
  held pose ≥80 ms; player anticipation tiny, enemy long/clear. Naming
  `char_elyra_walk_se_03_cape_back.png` + metadata JSON (cell, PPU, pivot,
  palette/direction/mirror/parts/layer order/sockets/timings/identity
  version). Readability gates: actual POCO size + HUD, 50%/25% shrink,
  silhouette, grayscale, busy background, 0.7 s glance, colour-vision sim,
  low/bright light, 16-direction turn, thermal/FPS with full VFX.
- Props/environment have 3D-like volume/depth inside isometric pixel
  sprites (Neonyne: "doesn't feel flat"); 3D behind the scenes to make
  sprites, sprites in game, no real 3D in game unless Neonyne changes
  direction. Sculta first always for props, Blender fallback only if
  Sculta is blocked; pilot 3 props for review before batching.

## Combat, level and performance invariants

- Handcrafted rooms composed by enemy role; at most 6 normal live
  enemies and 3 simultaneous telegraphs; every damaging attack
  telegraphed in pose, shape, colour and sound. Melee crystal shards
  with soft auto-aim and a dash. No auto-battle, lock-on, parry,
  stamina, gacha/rarity, gear/loot, permadeath, branching story or
  monetisation/dark patterns without Neonyne's explicit decision.
- **200 ms input buffering** (timestamped, consumed on simulation
  ticks, buffered during hitstop) into a **60 Hz combat simulation**,
  **120 FPS render** on the POCO, judged after a 15–20 minute thermal
  soak in representative combat. Dynamic resolution/quality protect
  the render target; simulation, input buffering, interpolation and
  telegraph clarity never degrade. Numbers live in `design-specs.md`
  and `performance-and-packages.md` and are binding.
- Greybox first for every map (Neonyne verdict 2026-12-26: first area
  flat/clipping/random, camera not following — art/scatter before
  proven layout): metrics from the real Elyra controller, authored
  critical path + landmark, foot-box collision + foot-Y sorting
  walk-tested, camera deadzone/lookahead/clamp tested all directions,
  room-graph gating/soft-lock check, intensity sawtooth with sanctuary
  breathers, teach-develop-twist-combine, uncoached playtest probes.
  Assets fit the proven greybox, never before it. No random prop
  scatter. Detail: `level_design` skill + `isometric-merge.md`.

## Scope budget (fix audit item 2, 2026-12-26 — kept here; no detail file holds it)

Production caps, not new canon; they bound what agents may start and never override
Neonyne/canon. Every chapter/content ticket carries a one-line ledger (planned/used/remaining)
at brief, greybox and art-batch start: forecast >90% of a cap warns, >100% stops new starts in
that category until a cut plan brings it back under.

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

Asset counting: 1 manifest entry = 1 authored production deliverable (character/enemy/boss set,
prop, tile family, VFX set, UI element, track, SFX); frames/directions inside a set don't
multiply it, a palette/material variant is 1 entry not a new family, and placeholders scheduled
to become production that chapter count against the cap.

Cut rules if over, in order: (1) freeze new starts in that category and count the overrun in
units; (2) cut optional first (side quest → environmental beat, optional boss → variant/rematch,
extra sanctuary/settlement merged, no new fast-travel node); (3) reuse before authoring
(variant/reskin, shared tiles, existing telegraph/music); (4) merge beats/subzones, demote
speaking NPCs to one-scene locals, fold quest-givers into existing characters; (5) defer post-
launch only if story/save/progression don't depend on it, no placeholder hooks shipped; (6)
budget raise last — explicit Neonyne/coordinator decision naming equal units cut elsewhere or
the accepted cost; borrowing names its repayment chapter; splitting to evade a cap is
prohibited; cross-category offsets need that same explicit swap. Never cut locked canon beats,
telegraph clarity, sanctuary save/death loop, accessibility, art consistency or 120 FPS/60 Hz to
meet budget — cut breadth before depth/quality; a genuine cap-vs-canon conflict goes to the
coordinator, neither is broken quietly.

## Workflow, evidence and architecture invariants
- Parallel subagents, disjoint files, one integrator, reviewer + playtester; coordinator decides
  count/roles/tickets (Neonyne does not control agents); one status digest, no per-agent spam;
  art batches run the seven-role art team (Neonyne, 2026-12-26): Descriptor → Concept
  (Neonyne verdict before batching) → Makers → Consistency → QC → Integrator → Playtest,
  makers never checking their own batch (`game_making_workflow` SKILL.md §7);
  review code up front, no whack-a-mole fix cycles. Small approved tickets: goal in player
  terms, acceptance checks, files in/out of scope, canon/performance constraints,
  build/test/screenshot commands, risk flags
  (save/updater/permissions/network/licences/secrets). Process, review freeze and release gate:
  `game_making_workflow`.
- App pipeline (one app per job; versions/paths/licences in `~/workspace/tools/APPS.md`):
  LibreSprite sprites, Sculta-first props (Blender fallback), Tiled maps (LDtk cut), Inkscape
  icons, LMMS music, Audacity clean, ffmpeg capture, PIL validator/packer only, oxipng PNG
  shrink, Git LFS large binaries. Pin tool versions; Sculta is a standalone GPL tool only, never
  vendor its code. Ticket evidence names the app gate run or why it was skipped.
- Roadmap order after Gate 1A and its POCO verdict: Phase 2 open-world foundation, Phase 3
  progression, Phases 4–6 Arcs I–III, Phase 7 art/audio/UI, Phase 8 release plumbing, Phase 9
  post-launch. Planning detail: `game_making_workflow/planning-roadmap-merge.md`; planning never
  invents features or canon, and there is no Phase 0 restart.
- Evidence before "done": compile clean, QA/autotest pass, in-game screenshot/video at phone
  size, POCO FPS/thermal numbers for feel/perf claims. Prove Android packaging early with a
  throwaway APK at milestone start and after engine/package/Gradle/import changes, same
  user/environment/init scripts/caches as the final build. Compile, autotest and Linux builds
  never prove APK packaging. Freeze the project during packaging/screenshots/autotests, record
  the state built from, label packages built while fix agents were editing as stale, and audit
  partial untested edits after a stopped fix pass before resuming. Internal checks alone never
  make a demo "ready". Prove a smaller playable slice on device before scaling content when
  feel/readability/performance is the open question.
- Data-driven everything with stable string IDs; validation fails the build on missing
  refs/canon violations; story content separate from world/system data. Unity architecture:
  separate story/world data, gameplay rules and presentation; small components, no giant
  manager; ScriptableObjects/validated JSON → typed C#; no story text in combat code or chapter
  logic in generic systems; semantic Input System actions only; C# events/interfaces at module
  boundaries; versioned saves resilient to added/missing fields (atomic writes + backup, refuse-
  newer/migrate-older, plain-data stable IDs validated before applying, autosave separate file
  at safe boundaries); centralised pixel import policy (declared PPU tier 48/128, point, no compression);
  reproducible tests for cooldown independence, resource separation, save/load and sanctuary
  behaviour. No DI container/router/DOTS/URP migration, second dialogue system, FMOD/Wwise or
  NavMesh/behaviour-tree adoption without a tool-evaluation decision.
- Gate 1A acceptance: fresh-save playthrough start→boss→sanctuary, no soft-locks; skill elements
  immutable at runtime; cooldowns independent, repair/ultimate separate; ultimate never below 1
  HP; bestiary closed in combat; rare variants unmarked (no sting); known issues documented.

## Ticket checklist

- [ ] Scope-budget ledger vs caps (over cap = cut plan first); canon
      check vs `canon-guardrails.md` (Elyra/Nia/Maren, Dawnbrand, remnant
      boss, corruption ≠ element ≠ white crystals, forms/resources/no
      gear/scaling/death/bestiary).
- [ ] Camera/scale: isometric only, hero 48×72 in 96×128 cell, declared PPU tier (48 / HD props 128),
      foot-centre pivot, Gate 1A greybox-then-production; identity sheet
      anchors/palette/mirror policy; cast side-by-side on light and dark.
- [ ] Feel numbers (200 ms buffer/dash/aim/hitstop/telegraphs) from
      `design-specs.md` or justified; level/VFX metrics; tree node jobs,
      caps, schema, validation, respec rule.
- [ ] Perf: 120 FPS + 60 Hz sim, latency, draw calls, pools, atlases,
      overdraw, resolution ladder, POCO thermal soak; Unity + C# at
      `~/workspace/Eclipsia`, no Godot production dependency.
- [ ] Evidence: compile, QA/autotest, packaging proof, phone-size
      screenshot/video, FPS where claimed; docs/roadmap/Space updated,
      published vs local labelled, source secret-audited, no publish
      or APK send without go.

## Routing table — open before acting (files beside this skill)

| Ticket type | Read first |
|---|---|
| Story, lore, character, content, mystery pacing, species, camera guardrails | `canon-guardrails.md` (wins over other detail files on canon), `story-world-reference.md` (gods/church/regions/Exodus, fix-all pointers) |
| Lore/writing craft, voice cards, quests, environment, naming, entity, narrative packet | `lore-writing.md` (dialogue craft only — no drafting until Neonyne says so; no voices) |
| Level, camera, asset pipeline, VFX basics, combat/movement tuning, skill trees, balance, procedural | `design-specs.md` + `level_design` skill for maps |
| Encounters, bosses, dungeons, balance/TTK, slice ladder | `encounters-balance-merge.md` |
| Boss selector, combat generosity/latency, POCO playtest method, probes, narrative craft | `gap-skills-merge.md` |
| Character/concept/cast design, silhouette, lineup, identity sheets | `character-design-merge.md` |
| Sprite/model production, 3D-to-pixel, sheets/metadata, props 3D-pixel style | `model-pixel-merge.md` |
| Pixel craft: clusters, AA/selout, palettes, materials, dither, tilesets, pixel UI/animation | `pixel-design-deep-merge.md` |
| 2D sweep: parallax, fake lighting, masks, Animator, sheet audit, Tiled/RuleTile, fonts | `2d-skills-merge.md` |
| Vegetation construction/wind/placement; isometric math, sorting, footprints, terrain, pathfinding, streaming | `vegetation-merge.md`, `isometric-merge.md` |
| VFX registry, flipbooks, element identity, corruption vs Void, telegraphs, boss/weather VFX | `vfx-deep-merge.md` (with `design-specs.md`) |
| UI/UX/HUD, save/dialogue/input/audio/AI systems, typography/icons/map/tutorial/accessibility | `ui-systems-specs.md` |
| Touch, pathfinding, weather, day/night, water, lighting/post, cutscene staging, music/SFX synthesis | `atmosphere-input-audio-merge.md` |
| Soundtrack cue sheet, leitmotifs, region/god/boss themes, adaptive music, mix/master | `soundtrack-deep-merge.md` |
| Cutscenes (Timeline gate, blocking, sprite acting, skip/captions, QA); localization checker gate | `cutscene-merge.md`, `localization-merge.md` |
| Unity 6000.3 C#/meta/GUID, Input, collision/dash, Animator, data, Tilemap, build, out-of-scope guardrails | `unity-6000.3-notes.md` |
| Code/review/refactor/debug discipline, architecture tiers, anti-pattern checklist | `coding-skills-merge.md` |
| Shaders, VFX timing, telemetry, crash, cloud save, achievements, gamepad | `batch1-tech-merge.md` |
| 120 FPS budgets, thermal gate, updater, approved free packages, import audit, release/keystore | `performance-and-packages.md` |
| POCO device evidence, property/fuzz testing, new-app routing | `device-evidence-and-property-testing-merge.md` |
| Future-3D questions only (reference, NOT direction; no 3D models/NavMesh adoption) | `3d-reference-only.md` |
| Sources, licences and rejected material for every merge | `THIRD_PARTY.md` |
| Spec templates (substantial content only) | `templates/README.md`, `templates/character-spec.md`, `templates/encounter-spec.md`, `templates/skill-spec.md`, `templates/quest-spec.md`, `templates/asset-spec.md`, `templates/feature-spec.md`, `templates/level-beat-map.md`, `templates/playtest-probes.md`, `templates/prototype-brief.md` |
| Helper scripts (vendored; check licence header before reuse) | `scripts/check_unity_project.py` (broken .meta/missing script refs), `scripts/check_test_results.py` (NUnit XML), `scripts/build_report.py` (Build Report summary) |
| Skill trigger metadata (do not duplicate into this file) | `skill.yaml` |

Beyond this: `muse.connector_search` / `muse.skill_search`; if nothing
fits, set up a maintained API/MCP via the custom-connector skill.
