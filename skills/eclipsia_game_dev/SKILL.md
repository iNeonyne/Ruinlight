# Eclipsia Game Development

## Pure 2D art rule (2026-12-26)

All production visuals are directly authored 2D isometric pixel art. No 3D runtime assets, 3D renders, baked renders, or 3D-to-sprite workflow. Blender is optional spatial reference only; Sculta is not an art-production dependency. Before creating or changing art, read `../../docs/PIXEL_ART_PRODUCTION_BIBLE.md`; before Unity visual integration, read `../../game/Docs/PIXEL-ART-UNITY-PIPELINE.md`. New world-space production art uses 256 PPU; the standard 2×1 world-unit ground diamond is 512×256 px. UI uses independent screen-space scaling. Existing 48/128 PPU assets are legacy migration inputs only. Never blindly upscale them. Read `../../docs/ART_AND_LEVEL_DESIGN_BENCHMARK.md` when planning environment art, wall kits, area composition or level improvements.

## Contract

- **Purpose:** Eclipsia canon, gameplay, story, art direction, project constraints.
- **Activation:** any Eclipsia/Elyra/crystal/sanctuary/Gate 1A work. Routing: `../SKILL_ROUTING.md`.
- **Required inputs:** ticket + canon docs named in routing table.
- **Procedure:** read invariants, open routed detail file, implement, verify.
- **Constraints:** canon/gdd wins over this skill; final only, no new placeholders; publish/APK needs Neonyne go.
- **Expected outputs:** verified change + honest status (candidate vs final).
- **References (load selectively):** routing table below; `../SKILL_ROUTING.md`.

Eclipsia (named by Neonyne 2026-12-26, formerly Ruinlight) is a
dark-fantasy pixel action RPG in **Unity + C#** for most mobiles (120 FPS target; Neonyne's current phone is only the optimisation/test target).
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

## Status words (never blur these)

- **Placeholder:** test-only, labelled, inventory-tracked; no new placeholders (Neonyne 2026-12-26) except explicitly authorised greybox/form tests.
- **Candidate / production candidate:** integrated, independent-QC-pending (consistency/QC/playtest, device where applicable). **Production:** approved direction, integrated. **Final:** independent QC pass per the promotion rule below; only final assets enter Final Assets. Strictly-final count is recorded in docs/PROGRESS, not assumed here.
- **Final promotion is by independent QC, not Neonyne verdict (Neonyne, 2026-12-26):** an asset/set is final only when a checker who did not make it passes all of (1) Consistency side-by-side, (2) measured QC rubric, (3) in-engine Playtest (sorting/collision/readability in context, real screenshots), and (4) device proof **where applicable** — touch/HUD, audio mix/speaker, VFX/combat perf and telegraphs, animation feel, streaming/thermal claims. Static props/tiles proven by editor playtest at phone resolution + sorting walk-test do not owe per-asset device proof; POCO proof remains the scene/Gate 1A-Production gate. Neonyne is informed and may reject/reopen anything (direction always wins), but no verdict is awaited. Publish/APK, spend, delete, and canon/identity changes remain Neonyne gates.
- **Elyra human-look / low-health robot reveal:** concept candidate only, not integrated, not canon, awaiting a Neonyne canon/identity decision (not an asset-final verdict).

## Fast route (read first, 10 seconds)

Symptom index for all skills: `~/workspace/custom-skills/INDEX.md`. Full routing table at end of this file. Combat/forms/balance → `design-specs.md` + `encounters-balance-merge.md`. Story/canon → `canon-guardrails.md`. Art/sprites → `../../docs/PIXEL_ART_PRODUCTION_BIBLE.md` + `pixel-rig-spec.md` + `pixel-design-deep-merge.md`; Unity integration → `../../game/Docs/PIXEL-ART-UNITY-PIPELINE.md`. Map/depth/POI → `level_design` skill + `isometric-merge.md`. APK/Gradle → `unity_android_game_builds`. Tickets/agents → `game_making_workflow`.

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
`~/workspace/ruinlight-design/content/dialogue/GAME-FORMAT.md`, Ink runtime integrated); later chapters' dialogue
not authorised until Neonyne says so. Text only, no voice acting.

**Free only:** free assets, packages, tools and fonts only, each with
its licence recorded (`THIRD_PARTY.md` for skill merges); CC0 only if it
fits the theme, recoloured/reworked. No paid asset/package/tool without
Neonyne's explicit approval for that item. No package owns canon,
combat timing, save format or gates; unapproved plugins need a
tool-evaluation ticket first. Reject paid generation routes named in
the routed art files.

**Story freedom, bounded:** dark fantasy is locked. The custom agent may change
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
  crystal effects are white — never red, coral or purple. Purple is dress lining only; dark red is eyes/gems/telegraph only. Corruption is not an element and stays visually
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

## Elyra and art invariants (detail: handoff `~/workspace/eclipsia-handoff-review/Eclipsia_Agent_Handoff/docs/04_ART_ASSET_BIBLE.md` — §1 status words, §3 Elyra v3, §4 palette, §5 consistency, §6 two-tier PPU, §9 status snapshot — plus routed art files)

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
  allowed-variation lists. Approve cardinal turnaround (S/E/N/W) before diagonals; shared guide rows every view; back view has no face.
- Pixel/rig detail: `pixel-rig-spec.md` (identity sheets, cell/pivot/light/outline, 16-direction rig, parts/sockets, frame budgets, readability gates — open before any sprite batch). Always-loaded core: **256 PPU for new world-space pixel art**, 512×256 px for the 2×1 world-unit ground diamond; UI uses independent screen-space scaling. Existing 48/128 PPU assets are legacy migration inputs, not new production tiers. Preserve world dimensions, foot pivots, identity and palette semantics during re-authoring; never blindly upscale. Concept first, cast side-by-side before production/final claims; label placeholder vs production/candidate/final on every image.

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

## Scope budget

Caps are hard (chapter-count cap vs 'not a hard limit' is an open Neonyne decision — report, do not silently exceed 12): >90% of a cap = warn, >100% = stop and cut optional/reuse/merge before any budget raise; never cut canon, telegraph fairness, save integrity, accessibility, art consistency or FPS. Full cap table + ledger rules: `scope-budget.md` (open before scoping/roadmap tickets).

## Workflow, evidence and architecture invariants

Detail: `workflow-deltas.md` (open before dispatch/evidence/architecture tickets). Process rules are owned by `game_making_workflow`; this file holds only Eclipsia deltas (Gate 1A acceptance, save rules, app routing).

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
| Lore/writing craft, voice cards, quests, environment, naming, entity, narrative packet | `lore-writing.md` (dialogue craft only — Chapter 1 dialogue authorised; later chapters no drafting until Neonyne says so; no voices) |
| Level, camera, asset pipeline, VFX basics, combat/movement tuning, skill trees, balance, procedural | `design-specs.md` + `level_design` skill for maps |
| Encounters, bosses, dungeons, balance/TTK, slice ladder | `encounters-balance-merge.md` |
| Boss selector, combat generosity/latency, POCO playtest method, probes, narrative craft | `gap-skills-merge.md` |
| Character/concept/cast design, silhouette, lineup, identity sheets | `character-design-merge.md` |
| Historical 3D-to-pixel/model workflow notes — superseded; do not use for production | `model-pixel-merge.md` (read its 2D-only supersession notice) |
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
| Pixel/rig/identity-sheet detail | `pixel-rig-spec.md` |
| Scope caps/ledger | `scope-budget.md` |
| Workflow/evidence deltas | `workflow-deltas.md` |

Beyond this: use the agent's available repository search and skill-discovery tools; if nothing
fits, set up a maintained API/MCP via the custom-connector skill.
