# Skills index — symptom → skill → file (read this first)

One line per job. Open the named SKILL.md, then the detail file. Do not
read whole skill folders. Pair skills when two rows match (process +
domain). Canonical owners: full rule lives with its owner; others point.

| If the task mentions… | Skill | Open first |
|---|---|---|
| Eclipsia, Elyra, Nia, Maren, Seraphine, Aevon, gods, corruption, sanctuary, crystal shards/forms, dual blades, sword, scythe, Dawnbrand, Cinder, Umbral, Eclipse, ultimate, Gate 1A, West map, Briarford, Aldenmere, placeholder/production art for this game | `eclipsia_game_dev` | SKILL.md fast route → routed detail file |
| Combat feel, balance, TTK, boss, telegraph, weakness, skill numbers (Eclipsia) | `eclipsia_game_dev` | `design-specs.md`, `encounters-balance-merge.md` |
| Story, lore, canon, character truth, who knows what | `eclipsia_game_dev` | `canon-guardrails.md` (wins), `story-world-reference.md` |
| Writing craft, voice cards, quests, naming, narrative packet | `eclipsia_game_dev` | `lore-writing.md` (Chapter 1 dialogue authorised; later chapters no drafting until Neonyne says) |
| Sprite, pixel art, cast consistency, silhouette, identity sheet | `eclipsia_game_dev` | `docs/PIXEL_ART_PRODUCTION_BIBLE.md`, `character-design-merge.md`, `pixel-design-deep-merge.md`, `pixel-rig-spec.md` |
| Eclipsia environment art, visual benchmark, wall/terrain kit, area composition | `eclipsia_game_dev` + `level_design` | `docs/ART_AND_LEVEL_DESIGN_BENCHMARK.md`, `game/Docs/WALL-CONNECTIVITY-AND-VARIATION.md` |
| VFX, telegraph look, element identity, weather look | `eclipsia_game_dev` | `vfx-deep-merge.md` |
| HUD, UI, menus, tutorial, accessibility, save/input systems | `eclipsia_game_dev` | `ui-systems-specs.md` |
| Music, SFX, soundtrack, adaptive audio | `eclipsia_game_dev` (+ `game_making_workflow` audio team) | `soundtrack-deep-merge.md`, `atmosphere-input-audio-merge.md`, `teams.md` audio section |
| FPS, thermal, packages, Addressables, updater budget (Eclipsia) | `eclipsia_game_dev` | `performance-and-packages.md` |
| POCO evidence, profiling, fuzz/property tests, app routing (gitleaks, inklecate, scrcpy, spright, astcenc, jsfxr, uv) | `eclipsia_game_dev` | `device-evidence-and-property-testing-merge.md` §3, `~/workspace/tools/APPS.md` |
| Map, level, zone, arena, dungeon, greybox, blockout, bigger map | `level_design` (+ project skill) | SKILL.md pipeline; Eclipsia also `isometric-merge.md` |
| City, town, village, capital, settlement layout, urban districts, streets, gates, city scale | `level_design` + `eclipsia_game_dev` | `settlement-and-natural-world-design.md`, `world-region-production-system.md`, settlement template; canon guardrails first |
| Natural world, region scale, terrain, watersheds, biomes, ecology, organic roads, regional morphology | `level_design` + `eclipsia_game_dev` | `world-region-production-system.md`, `settlement-and-natural-world-design.md`, region template; POI/streaming detail after macro layout |
| Flat, depth, height, stairs, terrace, parallax, shadows, clipping, sorting, camera not following, player lost | `level_design` | Depth/camera/collision section |
| POI, point of interest, open world, streaming cells, chunk seam, dead time, route graph, settlement placement | `level_design` | `poi-placement-merge.md`, `open-world-gaps.md`, `open-world-streaming.md`; region/city morphology first for new areas |
| Tickets, roadmap, milestones, gates, scope budget, cut list, split between agents, parallel, coordinator, keep working, review, playtest method, release gate, find/merge/dedupe/optimize skills, continuous improvement | `game_making_workflow` | SKILL.md §0–§5; dispatch `agent-orchestration.md`; roadmap `planning-roadmap-merge.md`; decisions `agent-decision-protocol.md` |
| APK, Gradle, signing, keystore, Unity licence, IL2CPP, ARM64, install on POCO, updater/delta, packaging failed, demo ready | `unity_android_game_builds` | SKILL.md; Eclipsia budgets in `performance-and-packages.md` |
| Skill architecture/routing/validation, refactor skills | `game_making_workflow` | `SKILLS_ARCHITECTURE.md`, `SKILL_ROUTING.md`, `skill-meta.md`, `validate_skills.py`, `validate_workflow_assets.py` |
| Teams (art/code/level/story/audio/QA/release/improver), team roles, review lifecycle | `game_making_workflow` | `teams.md`, `art-team.md`, `review-lifecycle.md`, `templates/roles.md` |
| Acceptance criteria and discipline-specific quality evidence | `game_making_workflow` + domain skill | `quality-gates.md`; domain skill owns exact technical thresholds |
| Visual regression, golden screenshots, capture fixtures | `game_making_workflow` + domain skill | `visual-regression.md`, `release-qa-merge.md` |
| Asset IDs, provenance, promotion to final, retirement, manifest | `game_making_workflow` + domain skill | `asset-lifecycle.md`, `templates/asset-manifest-entry.yaml`; domain skill owns asset-specific technical fields |
| Agent research, choosing tools/approaches, evidence language, independent challenge | `game_making_workflow` | `agent-decision-protocol.md`, `agent-orchestration.md` |
| Ideas/improvements for the other teams, retrospective, better way/tool, improvement ledger | `game_making_workflow` (improver team) | `teams.md` improver section, `continuous-improvement-merge.md` |
| Colour script, set dressing, creature design, settlement layout, spatial audio, layered SFX, score review, Unity Test Framework, analyzer rules, perf regression, accessibility audit, Android lifecycle, Ink tunnels/threads/lists, licence map, APK checksum/SBOM, content advisory, eval calibration, premortem, post-mortem | `game_making_workflow` (owning team) + domain skill | `team-gaps-merge.md` owning-team section |
| Pixel/rig spec, scope budget (Eclipsia) | `eclipsia_game_dev` | `pixel-rig-spec.md`, `scope-budget.md` |
| Open-world streaming/gaps detail | `level_design` | `open-world-streaming.md`, `open-world-gaps.md` |
| Genshin / Silver Palace news | none of these | web search; label leaks unconfirmed |
| Other game, no Eclipsia content | `game_making_workflow` / `level_design` / `unity_android_game_builds` as fits | never `eclipsia_game_dev` |

## Discovery rules for agents

1. Match by symptom/trigger words above, not by guessing a tool name.
2. Read SKILL.md fast route first; open only the routed detail file(s).
3. Process skill (`game_making_workflow`) before domain skill when both fit.
4. If nothing matches: use the current agent environment's available repository and skill discovery tools; do not assume a vendor-specific command or path. Vet licence/fit, merge only useful gaps in your own words, and update this index + skill.yaml trigger words in the same ticket.
5. New detail file = add one routing row here and in its SKILL.md, or it
   is invisible. Deleted/renamed file = fix rows in the same commit.
