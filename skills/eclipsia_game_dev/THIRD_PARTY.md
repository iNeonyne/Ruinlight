# Third-party material in this skill

## awesome-gamedev-agent-skills

- Source: `~/workspace/gamedev-skills-review/repo` (local review copy of
  awesome-gamedev-agent-skills), commit
  `2edd54a2af7234030770e862b155057df79988be` (2edd54a).
- Licence: Apache License, Version 2.0
  (http://www.apache.org/licenses/LICENSE-2.0).
- NOTICE (verbatim from upstream):

  > awesome-gamedev-agent-skills
  > Copyright 2026 Abhishek Barali and the awesome-gamedev-agent-skills contributors
  >
  > This product is licensed under the Apache License, Version 2.0 (see LICENSE).

- What was taken, 2026-12-26 (Eclipsia selective merge graft D):
  - **Vendored code** in `scripts/` (each file carries the licence/
    NOTICE attribution header and a changes note):
    `check_unity_project.py` and `check_test_results.py` (from
    `skills/unity/unity-csharp-scripting/scripts/`) and
    `build_report.py` (from `skills/unity/unity-build-size/scripts/`).
    Changes: attribution header only, no code changes. Audited before
    vendoring: Python standard library only, read-only, no network,
    subprocess, eval/exec, or write paths; fixture-tested on synthetic
    inputs in /tmp (pass/fail/error exit codes as documented).
  - **Distilled ideas, own wording** (no upstream text copied):
    template fields in `templates/` (asset manifest, encounter
    behaviour, quest dialogue, level-beat-map columns,
    `playtest-probes.md`, hold-gated `prototype-brief.md`) and, in the
    sibling `game_making_workflow` skill, proof annotations, mutation
    check, and iteration-budget/rethink rules.
- Not taken: no router/installer, no autonomous game-loop/Ultra/journal
  machinery, nothing that builds or publishes.

## Selective merge 2026-12-26 (camera/assets/feel/UI + screenshot method)

- awesome-gamedev-agent-skills (Apache-2.0, commit 2edd54a, NOTICE
  above): `skills/disciplines/camera-systems`, `create-game-assets`,
  `game-feel`, `game-ui-ux` — distilled ideas, own wording, into
  `design-specs.md` Camera/Asset pipeline/VFX-feel sections, `ui-systems-specs.md` UI section and
  SKILL.md summary. No upstream text/code copied; Godot patterns,
  orbit/FPS camera, 3D asset pipeline, Steam disclosure rejected.
- Serion89/gamedev (https://github.com/Serion89/gamedev, MIT,
  commit 60c0b9d7f56a768cfe27dc048fb2b65bcbc8519d, skill by Sahil
  Bhatt): screenshot iteration method only — fixed cameras, name the
  fault, one change at a time, before/after with frame times, then
  optimise back; reference-picture driven. Own wording in
  level_design + design-specs. Not taken: install, demos, HDRP/3D
  graphics levels, upscalers, scanned-asset/audio sourcing.

## Selective merge 2026-12-26 (systems batch)

- awesome-gamedev-agent-skills (Apache-2.0, commit 2edd54a, NOTICE
  above): `skills/unity/unity-tilemap-2d`, `unity-animation`,
  `unity-input-system`, `unity-physics`, `unity-build-pipeline` and
  `skills/disciplines/performance-optimization`, `save-systems`,
  `dialogue-systems`, `input-systems`, `physics-tuning`,
  `procedural-gen`, `audio-design`, `game-ai` — distilled ideas, own
  wording, gaps only (most was already grafted in earlier merges),
  into `ui-systems-specs.md` Systems batch (split from design-specs), unity-6000.3-notes residuals,
  performance-and-packages residuals and SKILL.md summary. No upstream
  text/code copied. Rejected: router/install, gear/loot/rarity/pity,
  permadeath, branching-story dialogue, Yarn Spinner/second dialogue
  system, FMOD/Wwise, NavMesh/behaviour-tree adoption, 3D/humanoid
  material, Unity 6.7-only material, store-publish flows, Godot/
  Unreal/Roblox specifics.

## Selective merge 2026-12-26 (open-world streaming)

- Nice-Wolf-Studio/unity-claude-skills (MIT, Unity 6.3)
  `unity-level-design`; jammyfu/open-game-skills (MIT)
  `world-streaming`; thedivergentai/Game-Dev-Agentic-Skills
  (LGPL-3.0) `godot-genre-open-world` concepts only, no text/code,
  Godot specifics stripped. Distilled own wording into
  level_design Open world section + SKILL.md summary: seamless
  Addressables additive cells, overlap seams, predictive load,
  hysteresis, POI density, delta persistence. No install/router,
  no game building.

## Selective merge 2026-12-26 (UI/UX)

Distilled ideas, own wording, gaps only, into `ui-systems-specs.md` UI/UX
section (split from design-specs) + SKILL.md summary. No upstream text/code copied, no install/
router/orchestration. Landscape Android action RPG adaptation;
existing Eclipsia UI rules win conflicts.

- byandresfe/game-ui-ux-pro-max (https://github.com/byandresfe/game-ui-ux-pro-max,
  **MIT**, commit e131cc1278ecf951112f65f6b3fe1f97bd1542f7): information
  hierarchy/channels, centre/clutter, feedback/cooldown/boss/notification
  discipline, menu flow, onboarding, accessibility, audit passes.
  Rejected: monetisation/meta UX, retention/FTUE metrics, rarity,
  shop/inventory-compare, TV/console-cert, other engines/genres.
  Frameworks it cites (Hodent, Swink, Game Accessibility Guidelines,
  Xbox Accessibility Guidelines) are credited as its sources, not
  reproduced.
- simota/agent-skills `glance` (https://github.com/simota/agent-skills,
  **MIT**, commit e91d5bcb31bd364b26707fb42db4120fd1601d6f):
  glanceability worst-case, element inventory, wireframe/anchor +
  screen-state map + focus graph deliverables, diegetic taxonomy
  gated on readability, accessibility-first. Rejected: agent roster/
  Nexus orchestration, design-only handoff roles, console-first
  assumptions.
- TheOneKit `t1k:designer:ux:core` (https://t1k.the1studio.org/skills/t1k-designer-ux-core/,
  v1.20.3): **licence unverified** — kit repos are private
  (The1Studio/theonekit-designer), no licence found. Generic UX ideas
  only, own wording: three-tier hierarchy, landscape thumb split,
  feedback hierarchy, container-height scaling, cumulative tap-row
  offsets, onboarding beats. Rejected: auto-battle (explicitly),
  rarity tiers, portrait/font minimums that conflict with Eclipsia
  floors, kit registry/install machinery.
- felixarvid2/claude-skills `mobile-portrait-game-ui`
  (https://skillmd.com/skills/felixarvid2/mobile-portrait-game-ui,
  commit 2601a392da): **licence unverified** — public repo
  felixarvid2/claude-skills has no LICENSE file/licence field.
  Generic ideas only, own wording: screenshot-state audit with
  testable findings, one notification stack, panel/confirm/death-screen
  patterns, touch-cancel lifecycle, stable tabular layout. Its
  companion game-ui-ux material is the already-merged Apache-2.0
  awesome-gamedev skill. Rejected: portrait/DOM/browser patterns,
  loot labels/auto-pick, web fullscreen/manifest.

## Top-shortlist sources (own wording)
Folded 2026-12-26 dedupe (fragment deleted): perf→`performance-and-packages.md`, combat→`encounters-balance-merge.md`, cell/camera/QA→`design-specs.md`, save/quest/uGUI/accessibility→`ui-systems-specs.md`, C#→`coding-skills-merge.md`, anchors→`model-pixel-merge.md`.
Scenario Labs skills MIT; MengTo Skills MIT; tea-x-random unity-game-skills MIT; claude-dev-suite MIT; Nice-Wolf Studio MIT; Firzus agent-skills MIT (pin commit, snapshot moved); ericrisco rsc-harness MIT; JCreatesGH MIT; Donchitos Claude Code Game Studios MIT; bilgehandk Unity-GameDev-Skills MIT @03f38c8. No code/assets/router/paid/IAP/ads taken.

## Selective merge 2026-12-26 (lore/writing, text only)

Distilled ideas, own wording, gaps only, into `lore-writing.md` +
SKILL.md summary. No upstream text/code/examples copied, no install/
router/orchestration, no voice acting. Canon guardrails win conflicts.

- cjdavis62/claude-creative-writing `worldbuilding`
  (https://github.com/cjdavis62/claude-creative-writing, commit
  ea74eab): **licence unverified** — no licence found in search.
  Generic ideas only: consequence chains, history layers/pressure,
  coherence over comprehensiveness. Rejected: novel workflow, wiki/
  lore-wiki second canon, its own world/agents.
- fcsouza/agent-skills `narrative-worldbuilding`
  (https://github.com/fcsouza/agent-skills): **licence conflicting**
  — repo listed MIT, skill listings GPL-3.0. Concepts only, no text:
  internal consistency, factions with wants, geography shapes
  culture, rules before exceptions, tone contract, iceberg depths.
  Rejected: router/plugin, quest-coherence prerequisite machinery,
  templates wholesale, branching story structure.
- cmdkvn/gamestack `dialogue-write`
  (https://skillmd.com/skills/cmdkvn/dialogue-write): **licence
  unverified** for this skill. Generic ideas only: locked beats →
  voice cards → draft → review, subtext, function+flavour, pacing.
  Rejected: gamestack router/state/SDK, Yarn/Dialogic formats,
  voice-card file machinery.
- bybren-llc/story-systems-template `dialogue-craft`
  (https://github.com/bybren-llc/story-systems-template, **MIT**,
  commit 849d1e3): subtext, voice differentiation axes, exposition
  through conflict, silence/interruption, cover-the-names test.
  Rejected: screenplay/Fountain format, harness/orchestration,
  its examples.

## Gap-skills selective merge 2026-12-26
Own wording, gaps only, no install/router/code/text copied. Detail: gap-skills-merge.md.
- AbyssalVoid-bit/World-Sim `gamedev-boss-encounter` (repo HEAD 8fe45af when indexed; licence Other/NOASSERTION, scanner-flagged bundle): ideas only — boss selector/repeat-ban, cast-log, telegraph-only dodge, debug overlay. Rejected lock-on/backward-walk, seconds timings.
- omer-metin/skills-for-antigravity `combat-design` (Apache-2.0, commit e8dcf4e; original Vibeship/vibeforge1111, omer-metin conversion): generosity bounds, latency budget, channel stagger, punish math. Rejected lock-on/parry/stamina/Souls poise/coyote/style/regex gates/authority clause.
- DynamicDevices/game-playtesting-skill `app-playtesting` (MIT Copyright (c) 2026 Dynamic Devices, commit 974854c; development candidate): app profile, ADB/capture/recovery, player-path bot, checkpoints, stall taxonomy. Adviser/API-key/telemetry/scripts hard-excluded.
- tipoLi5890/game-studio `unity-play-harness` (MIT, commit d1870c7): probe/situations/journeys structure reimplemented own design. Rejected editor eval/control, install, release-player probe, templates/soak.
- coreymaypray `narrative-designer` (SkillMD page 349fecf96b; upstream coreymaypray/sloth-skill-tree @33dda93; licence unverified, mirror asserts MIT, no upstream LICENSE found): generic craft ideas only — voice sheets, dramatic function, anti-exposition, lore tiers, environmental brief. Rejected persona/branching/emergent/Yarn/onboarding.

## Coding-skills selective merge 2026-12-26
Own wording, gaps only, no install/router/code/text copied. Detail: coding-skills-merge.md.
- MinhLN1234/Claude-Cowork-Game-Studio `unity-clean-architecture-review` (commit e8d365f; **no licence file found**): generic ideas only — review existing separation, dependency direction, doc/code drift. Rejected studio pipeline/.skill packaging.
- alpershin/claude-skill-unity-code-architecture `unity-code-architecture` (**licence unverified**, none found in listings): generic ideas only — read-the-room conventions, pattern restraint/KISS, smell+technique naming, behaviour-preserving steps. Rejected pattern catalogue as mandate, Service Locator default.
- scenario-labs/skills `scenario-unity-architecture` (**MIT**, already credited top-shortlist): asmdef/noEngineReferences boundary, SO-vs-runtime, domain-reload statics, Awaitable cancellation — mostly already in unity-6000.3-notes; only layer-test framing added. Rejected Scenario MCP/tooling scripts.
- IdoCohen560/claude-unity-game-studio `uw-unity-debugging` (**MIT** per listings; also devdavv/unity-ai-workflow MIT): 4-phase evidence→isolate→hypothesis→fix+verify, topic-tagged conditional logging, regression test. Rejected mandatory GameDebug generation, MCP console requirement, uw-* skill chain.
- Refactoring hazards: DevForgeUnity AI-refactor guide + Bear Brown unity-refactoring listing (article/listing, **no licence for reuse**): generic Unity facts only — serialized-field/GUID/string-caller hazards, map-before-edit, characterization, checkpoint steps. Rejected Walker persona/commands, script requirements.

## Model/pixel selective merge 2026-12-26
Own wording, gaps only, no install/paid/code/text copied. Detail: model-pixel-merge.md.
- cayden970207/nb3-pixel-character-craft (art CC0-1.0, code/docs MIT per repo listings; demo character excluded): pilot concepts only — mannequin anatomy, pilot gate, native-grid extraction. Rejected Nano Banana paid dependency, auto-mirror, chibi/side.
- Jakob Christensen sprite-shop (licence unverified, no licence found): generic ideas only — palette snap, stepped timing, supersample flicker vote, re-runnable pixel step. Rejected install/scripts.
- rehan-remade/universal-modder asset-pipeline (MIT): engine-exact cutout/fit/palette/sheets, 3D 8/16 headings. Rejected fal/paid, modding, um CLI.
- SamuelAsherRivello/ai-skills-blender blender-convert-3d-2d (MIT): fixed camera/pivot/metadata contract, BLOCKED honesty. Rejected Blender Lab MCP, Windows steps.

## Character-design selective merge 2026-12-26
Own wording, gaps only, no install/code/text/art copied. Detail: character-design-merge.md.
- glt258/anime-character-director (MIT, v1.3.0, commit b64385f): identity/pose/presentation separation, explicit constraints, anatomy-integrity QA, human approval gates. Rejected gacha/commercial splash, rarity/banners, Codex/imagegen pipeline, style gates.
- aicodedecode/awesome-muse-skills `character-designer` (MIT for originals in skills/; curated imports keep own licences — treated as original, ideas only): silhouette-first, shape language, cast lineup test, turnaround/expression sheets. Rejected catalog/install machinery, generic media examples.
- ehartye/agent-sprites `sprite-character` (MIT): sprite visual contract, silhouette blocking front/profile, named face/hair clusters, one construction source, golden-frame pinning. Rejected agent-sprites tool/CLI/mannequin sizes (16x32/40x56), Stardew/JRPG references, plugin install.

## Isometric selective merge 2026-12-26
Own wording, gaps only, no install/router/code/text copied. Detail: isometric-merge.md.
- 0xheycat/isometric-game-skills (MIT, © 0xheycat): depth-sorting-occlusion, seamless-isometric-terrain, isometric-grid-math, isometric-building-sprites, isometric-pathfinding, tilemap-data-format — front-most-tile sort key, shape-before-texture seamlessness, round-trip picking, footprint-before-art, no corner-cutting, layered map data. Rejected router, Godot skill, Canvas2D renderer/perf, ComfyUI prompts/models, character/object generation, pan/zoom camera.
- claude-dev-suite/claude-dev-suite `skills/gamedev/2d-art/tile-design` (MIT, commit fd177d06f6bbb35c4474529e197a93fd24f5d16d): autotile scheme costs (4-bit/47-tile/blob), transition inventory, modular+composite, weighted interior variants, atlas bleeding. Rejected hex/square grids, platformer slopes, LDtk/Tilesetter recommendation as adoption (Tiled later became canonical map authoring via apps pipeline — isometric-merge.md Map data; this line is provenance, not current policy).

## Planning/roadmap selective merge 2026-12-26
Own wording, gaps only, no install/router/code/text copied. Detail: game_making_workflow/planning-roadmap-merge.md.
- poorvith-mp/skills-gamedev `production-planning` (MIT reported by registries; upstream repo no longer public when checked 2026-12-26, gh api 404): phased gating, vertical-slice audit, MoSCoW scope triage, cut-contingency ledger, velocity/buffer. Rejected fixed month ranges, console-cert buffer, deliverable template wholesale.
- cautiouskurns `vertical-slice-roadmap-planner` (SkillMD.ai listing, v2.0.0; upstream Blood-and-Gold unavailable, no licence found): extract-don't-invent, dependency-ordered phases, feature type/priority/dependency fields, spec checklist, asset extraction. Rejected separate roadmap file, feature-spec-generator chain.
- cautiouskurns/Game-Template `roadmap-planner` (v1.0.0; upstream unavailable gh api 404, no licence found): generic ideas only — playable "player can X" increments, riskiest first, visible proof early. Rejected Phase 0/sprint machinery, lifecycle-state file, agent directory ownership, hardcode/placeholder-first, mandatory all-agent pause per sprint.

## Voice-card selective merge 2026-12-26
Own wording, gaps only, text dialogue only (no voice acting/TTS), no install/router/code/text/examples copied. Detail: lore-writing.md voice-card/audit sections.
- aigamedev.ai `character-voice` tutorial/skill (https://aigamedev.ai/tutorials/writing-distinct-character-voices/): **licence unverified** — page invites copying the skill but states no licence. Generic ideas only: register/rhythm/tics/address/stress axes, blind attribution test with numeric targets, catchphrase evolution. Rejected: its cast/examples/demo.
- cmdkvn/gamestack `dialogue-review` (https://skillmd.com/skills/cmdkvn/dialogue-review; repo cmdkvn/gamestack **MIT**, verified via GitHub API 2026-12-26): audit against voice cards, strong/drifting/merged scoring, swap test, info-dump scan, exposition pacing budget, missing-card top finding. Rejected: gamestack router/state/SDK, install machinery. (This also supersedes the earlier "licence unverified" note for gamestack dialogue-write.)
- simonediroma/claude-ghost-writer character consistency check (https://github.com/simonediroma/claude-ghost-writer, **MIT**, verified via GitHub API 2026-12-26): voice-drift dimensions, behaviour/belief/blind-spot/want-vs-need/arc checks, cite-both-lines findings, periodic per-chapter audit. Rejected: novel/book graph/KDP/podcast workflows, plugin install.

## Quest/environmental writing selective merge 2026-12-26
Own wording, gaps only, no install/router/code/text/examples copied. Detail: lore-writing.md quest/environmental sections.
- acpdk `quest-design` (SkillMD listing; upstream repo not found via GitHub API 2026-12-26, **licence unverified**): generic ideas only — reason/task/change, one-line hook, verb+target+place objectives, side-quest theme mirror, journal voice. Rejected: decision-card/orchestrator machinery, quest-sheet script, loot/economy rewards.
- npbuilds `environmental-storytelling` (SkillMD listing; upstream not found, **licence unverified**): generic ideas only — layered time, traces of use, absence, architecture as power, archaeology reconstruction. Rejected: prose/perception-filter workflow, its examples.
- xingfanxia/AX-skills `game-script-creation` worldbuilding reference (https://github.com/xingfanxia/AX-skills, **MIT**, verified via GitHub API 2026-12-26): environmental toolkit, item-description function, minimum-viable-worldview discipline. Rejected: gacha-mobile framing, Chinese-writer guidance, Sanderson-law exposition wholesale.
- TheOneKit `t1k:designer:rpg:worldbuilding` (licence unverified, as above): generic ideas only — lore delivery channels, prop rule, item template shape, bark/codex discipline. Rejected: kit machinery, audio logs as default, rarity/stat flavour.

## Encounters/bosses/dungeons/balance selective merge 2026-12-26
Own wording, gaps only, no install/router/code/text/scripts copied. Detail: encounters-balance-merge.md.
- MengTo/Skills `design-game-encounters`, `game-bosses`, `build-isometric-arpg`, `procedural-dungeons` (MIT, verified via GitHub API 2026-12-26, HEAD e822e1e038c94172ed35ecf986c81249795bb7a8; procedural-dungeons last touched 24546c0): encounter-as-decisions/fixtures, boss answer-first/reach/clipped-strike/multi-socket, slice gate order/atomic transactions, dungeon route/carve/clearance/RNG-stream/save-identity. Rejected: Three.js/React/web, classes/equipment, block/parry/posture, skeletal rigging, Rain Hollow specifics, Node scripts wholesale, loot/chest economy, literal two-stair/room-count templates.
- bindaksu/gamedev-skills `gamedev-combat-designer` (MIT, verified 2026-12-26, HEAD 1ec60d3ba6585021c8d16a5c6db77c8c14425d9e): realised DPS/uptime, survival margin, threat budgets, skill value axis, ult self-cost, three-state validation, rare-as-replacement, sustain net damage, dominance telemetry. Rejected: auto-battler/auto-attack/turn-based, gacha/roster/team comp, gear rarity/penetration/star growth, PvP/MMR, subtractive damage formulas.
- bunhine0452/ai-game-designer `balance-economy` (MIT, verified 2026-12-26, HEAD 44eeda00cfd1): feeling/time-first targets, assumption tables, progression-wall diagnostics, income-vs-cost, node pricing outliers, percentile variance simulation, script-checked tables. Rejected: gacha/pity/spark/loot-box, faucets/sinks/multi-currency/F2P archetypes/monetisation, loot rarity gating, rested/daily bonuses, PvP intransitive balance, live-economy patching.

## Pixel skills selective merge 2 2026-12-26
Own wording, gaps only, no install/router/code/text/art copied. Detail: model-pixel-merge.md Pixel skills merge 2.
- lostheart/pixel-world-hybrid-craft (dual licence verified via GitHub API 2026-12-26, HEAD 0f46ec9: code/docs MIT © 2026 lostheart, art/mannequins/samples CC0-1.0): asset routing by method, whitebox previs gate, 1:1 scale lock, palette-swap-first variants, lossless grid extraction. Rejected: Nano Banana/NB3 paid restyle pipeline, frontal-axial interiors, mounts, starter/sample art, Godot/Phaser paths.
- Tolgrim-arch/PixelAI-Tools (MIT, verified 2026-12-26, HEAD 893a360): deterministic JSON recipes/reproducible renders, form-shade/material construction, pixel-diff/palette/tile-seam checks, procedural VFX parameters. Rejected: wholesale toolkit install without tool ticket, voxel-stack runtime, example subjects/palettes.
- nativejie/pixel-stack-skill (MIT, verified 2026-12-26, HEAD 43e034f): layer-stack recipes, slice strip + six-view check sheet, separate ground-shadow sheet, named material textures. Rejected: 16-direction batches for fixed camera, faces/characters, Godot/Canvas runtime.
- kallehiitola/celgrid-mcp (code MIT) and cayden970207/nb3-pixel-character-craft (dual MIT/CC0, already credited): generation rejected — Celgrid credits/account and Nano Banana quota are paid dependencies; no MCP install, no paid calls.

## Story skills selective merge 2 2026-12-26
Own wording, gaps only, no install/router/code/text/examples copied. Detail: lore-writing.md Story skills merge 2. Dark fantasy locked, story freedom recorded there.
- TeeGeeDany/apodicticfork `specialized-audits` grimdark/dark-fantasy audit (HEAD 5fec4df; licence NOASSERTION, verified via GitHub API 2026-12-26): generic ideas only — productive vs inert darkness, violence cost, compromise/investment/institution checks. Rejected: audit machinery/flags/gates wholesale, manuscript workflow.
- ericrisco/rsc-harness `game-storytelling` (MIT, verified 2026-12-26, HEAD 2a1b254) and mtarcure/claude-vibe-squad `narrative-structure` (MIT, HEAD 5392a48): story as player-operated system, premise/pillars, beat/quest graph stable IDs, pacing alignment. Rejected: branching/foldback topology, Yarn/Twee/articy adoption, harness machinery.
- fcsouza/agent-skills `narrative-worldbuilding` / `narrative-story-structure-game` / `narrative-character-design-narrative` (repo MIT per GitHub API 2026-12-26, HEAD 05eb43e; skill listings still show GPL-3.0 — conflicting, concepts only, no text): act proportions as diagnostic, character bible fields. Rejected: branching/multiple endings, dialogue-tree templates, router.
- ShiyangZheng/storyweave (HEAD 7411f68; README claims MIT but no LICENSE file, GitHub API licence none — unverified): generic ideas only — classic templates as diagnostics, character arc types. Rejected: guided Q&A generation, template moulds, install.
- xingfanxia/AX-skills `game-script-creation` character craft (MIT, HEAD 465c1c4, already credited) and magnus919/agent-skills writers-helper character profile (MIT, HEAD 0c4855f): want/need/wound/belief causal order, deepening rule, transformed climax action. Rejected: gacha character-first framing, novel/publishing workflow, Weiland/Truby text wholesale.

## Story skills selective merge 3 2026-12-26
Own wording, gaps only, no install/router/code/text/examples copied. Detail: lore-writing.md Story skills merge 3.
- danjdewhurst/story-skills `plot-structure` (MIT, verified via GitHub API 2026-12-26, HEAD 3a1615f): pacing/foreshadowing tracking, promise/question records, cluster/gap timeline check. Rejected: Snowflake/novel CLI, story.md project machinery, template moulds.
- skyfiredao/dreampowers (GPL-3.0, HEAD 36d2074): concepts only, no text/code — lore-reveal pacing, concept budget, overdue-thread detection. Rejected: Chinese-novel workflow, oh-my-openagent harness, iron-rule enforcement machinery.
- jwynia/agent-skills `belief-systems` + `worldbuilding` (skill frontmatter license: MIT, verified in-file 2026-12-26, HEAD e02ec7e; repo-level licence none): belief from experience, practice-vs-doctrine, reinterpretation/schism, legitimation, transmission/boundary, parameter sweep; monoculture anti-pattern, evolved-not-designed, third-order consequence cascade. Rejected: 112-skill router/suite, conlang requirement, diagnostic state machinery wholesale.
- ADAM-0S/wayland-m3ta-0s `world-building` (AGPL-3.0, HEAD 806132c): concepts only, no text/code — monoculture audit shape, anthropological checklist. Rejected: skills-library machinery, genre/scale generation workflow.

## Story skills selective merge 4 2026-12-26 (cosmic entity / naming)
Own wording, gaps only, no install/router/code/text/examples copied. Detail: lore-writing.md Story skills merge 4.
- arjun988/blender-skills `cosmic-eldritch-horror` (MIT, verified via GitHub API 2026-12-26, HEAD 7b6c2b1): scale mismatch, suggestive detail/never fully explain, wrong-geometry cues. Rejected: Blender art-direction pipeline, abyssal-blue palette, Lovecraftian framing/imitation.
- handsomeboy990 `horror` (SkillMD listing, commit ef9a154; upstream repo not found via GitHub API 2026-12-26, licence unverified): generic ideas only — loss of safety, terror/horror/revulsion balance, wrongness ladder, economy of showing, wrong detail/abnormal silence, rational characters, no complete explanation. Rejected: novel page-count rules, constitution/audit machinery, its examples.
- jwynia/agent-skills `conlang` + `character-naming` (skill frontmatter license: MIT; repo-level licence none, HEAD e02ec7e — unverified at repo level): generic ideas only — naming-level complexity cap, phoneme/syllable consistency, pronounceability/apostrophe discipline, cast collision/distribution audits. Rejected: scripts/install, full grammar/tones, elvish/harsh presets, diagnostic state machinery.
- nafiz530/SkillShelf-Labs `fantasy-name-generator` (MIT, verified via GitHub API 2026-12-26, HEAD fca0630): few sound rules per culture, grounded invented meanings, pronounceability/similarity swap check, spare names. Rejected: generator workflow/output format wholesale, famous-name examples.
- geekkingcloud `eldritch` and Lovecraft-register models: rejected outright — Zalgo/glyph corruption, eldritch narration toggle, Lovecraft imitation/period diction.

## Best-gaps selective merge 2026-12-26 (pixel forge / balance review / unity mobile sustained)
Own wording, gaps only, no install/router/code/text/art copied.
- khalil852/godot-pixel-studio `pixel-art-forge` (MIT verified root LICENSE © 2026 khalil852, HEAD 78a2edb399ea5844487d46a4675ffb4be7bceb84; SkillMD https://skillmd.com/skills/khalil852/pixel-art-forge, its listed commit 5981de621c not in upstream — cite HEAD): measurable pixel tells in model-pixel-merge.md. Rejected: scripts/install (executes scripts), Godot paths, palette palettes, duplicate audit rules.
- cmdkvn/gamestack `balance-review` (MIT © 2026 Kevin Hanaford and contributors, HEAD 41716aeafce63ff890e545b8298f3c0c42de64f3, verified 2026-12-26 — same repo/licence as dialogue-review): dominance/dead-choice audit in encounters-balance-merge.md. Rejected: router/state/review-mode machinery, gear/loot/gacha/PvP framing.
- scenario-labs/skills `scenario-unity-mobile` (MIT, SkillMD snapshot 993fc558d5, upstream HEAD 208936255772598e9e64f83a5f6873ea882c474f, verified 2026-12-26; Scenario already credited above — this names the specific skill): sustained-performance operational detail in performance-and-packages.md. Rejected: MCP/install/scripts, store/IAP machinery, iOS/Xcode, URP-only advice for Built-in RP.
- peterbamuhigire `unity-mobile-game-development` reviewed and rejected as duplicate of existing coverage; nothing taken.

## Auto-merge gaps 2026-12-26 (pixelfx-iso / animate / unity world / localization)
Own wording, gaps only, no install/router/code/text/art copied.
- faustobdls/pixelfx_iso (MIT, verified via GitHub API 2026-12-26, HEAD 6ea0fed): height-as-data bands, volumetric iso VFX, pitched acts in isometric-merge.md. Rejected: CLI/library, 16px tile contract, 8-direction acts, scripts.
- melodic-software/claude-code-plugins pixel-art `animate` (MIT, HEAD f2e8c11): procedural cycle generator, key-poses-first, animated-preview gate in model-pixel-merge.md. Rejected: RPG Maker/Godot/PICO-8 formats, plugin machinery, GIF timing authority.
- scenario-labs/skills `scenario-unity-world-building` (MIT, HEAD 2089362; Scenario already credited): structure→regenerable→proof, three-body fit proof, level gym, measured streaming in level_design SKILL.md. Rejected: Terrain/ProBuilder/Splines/URP, MCP/scripts.
- flxnsee/gamedev-toolkit `game-localization` (MIT, HEAD 954a30b): headless checker gate in localization-merge.md. Rejected: Godot/Unreal paths, loc_check.py wholesale, VO localization.

## Writing skills selective merge 5 2026-12-26 (unsaid sentence / continuity)
Own wording, gaps only, no install/router/code/text/examples copied. Detail: lore-writing.md merge 5.
- ferroxlabs `dialogue-writing` (SkillMD listing, safety PASS; upstream repo not found via GitHub API 2026-12-26, licence unverified): generic ideas only — surface/hidden objective, the unsaid sentence as scene variable, subtext second pass, double-register lines. Rejected: screenplay/fiction formats, its examples.
- sethmblack `dialogue-subtext` (SkillMD listing states MIT; upstream repo not located via GitHub API 2026-12-26 — unverified): generic ideas only — displacement, repetition, mismatch. Rejected: Hemingway persona/imitation framing.
- calliope-editor/writing-skills `continuity-editor` (MIT, verified via GitHub API 2026-12-26, HEAD 2fad031): knowledge-state tracking, cite-both-passages, error-vs-device confidence, before/after reveal modes. Rejected: manuscript/style-sheet machinery wholesale, novel workflow.

## Combat gaps merge 2026-12-26
Own wording, generic ideas only — upstream licences not verified
(SkillMD pages state author's original licence; no repo licence
confirmed via GitHub API), no text/code copied, no install.
- gdfsdjj145 `hit-feel-5-layers` (SkillMD, commit 859f6a91b9):
  distance-bridge/contact-on-damage-tick, front impact core,
  staggered damage numbers. Rejected: mandatory 5-layer timings
  (existing hitstop/flash numbers win), global time-scale freeze.
- rondorkerin `combat-design` (SkillMD, commit 4172845311):
  cue vocabulary + damage->telegraph curve as contracts, headless
  telegraph checker. Rejected: stamina, Souls lethality/checkpoint
  loop, permadeath, loot tiers.
- gabrielmoreira `tune-enemy-ai` (SkillMD, commit bc4e1b97ee):
  decision-surface fixture list, transition assertions,
  perception/intent/motion separation. Rejected: browser-encounter
  requirement (POCO proof instead), utility-layer mandate.

## Balance loops/economy/perceived-difficulty selective merge 2026-12-26
Own wording, gaps only, no install/router/code/text/examples copied. Detail: encounters-balance-merge.md.
- kyh/vibedgames `game-balance` (MIT, verified via GitHub API 2026-12-26, HEAD de5d148f361fa06c70ac2ed04ffb3e67e7b261d6; SkillMD https://skillmd.com/skills/kyh/game-balance, its listed commit 97032bb415 not in upstream — cite HEAD): nested loop timescales + loop sentence, verb closure, burnout scheduling, loop polarity/brakes, resource × sources/sinks/converters/caps table, decisions-at-converters, zero-state recovery, deliberate separate purchase confirm, perceived difficulty, difficulty-vs-power race, reward cadence. Rejected: idle/prestige math, pity timers, variable-ratio loot scheduling, loot/weight tables, public-arena/PvP levelling, install machinery.
- stanestane/game-design-skills-bundle fairness/attribution audits reviewed and rejected: PolyForm Noncommercial 1.0.0 (NOASSERTION on GitHub), not a free licence for this use; nothing taken.

## Writing skills selective merge 6 2026-12-26 (minimum edit / draft-edit / arc diagnostic)
Own wording, gaps only, no install/router/code/text/examples copied. Detail: lore-writing.md merge 6.
- hadan8977 `writing-edit` (SkillMD listing, commit 8710567907; upstream licence not confirmed 2026-12-26, licence unverified): generic ideas only — minimum effective edit, edit-vs-detect modes, preserve facts/certainty/voice, pattern candidates not quotas, stop when no justified change. Rejected: reads-secrets capability flag, local skill-map/editor routing, AI-authorship detection framing.
- amey-thakur `editing-and-revision` (SkillMD listing, commit ea8d42f44c; licence unverified): generic ideas only — separate drafting from editing, passes largest-to-smallest, proofread last, over-editing/voice, must-vs-nice-to-change, fresh-reader specific question. Rejected: general-prose workflow wholesale, its companion-skill references.
- jwynia/agent-skills `character-arc` + `revision` (skill frontmatter license: MIT; repo-level licence none, as merge 3/4 — unverified at repo level): generic ideas only — static/unearned/abrupt/unclear-belief/want-need/missing-struggle diagnostic, informed arc, magic mentor, trauma≠transformation, instant epiphany, revision hierarchy. Rejected: diagnostic state machinery, output-persistence/context files, novel-manuscript workflow, common-lies list wholesale.

## Coding selective merge 2 2026-12-26 (task-size / anti-patterns / Update tax)
Own wording, gaps only, no install/router/code/text/examples copied. Detail: coding-skills-merge.md §4-6.
- yonatangross/orchestkit `scope-appropriate-architecture` (MIT, verified via GitHub API 2026-12-26, HEAD 75ca054ec779aa021a10608ba827ce2002cdf10a; SkillMD https://skillmd.com/skills/yonatangross/scope-appropriate-architecture): detect tier first, complexity ceiling per tier, pattern-overkill rule, add complexity later. Adapted to task tiers (spike/slice/system/platform). Rejected: 6 web-project tiers, DB/auth/test columns, LOC-ratio as a metric, plugin/router machinery.
- tykisgod `best-practice` (SkillMD https://skillmd.com/skills/tykisgod/best-practice; upstream repo not found via GitHub API 2026-12-26, licence unverified): generic ideas only — post-edit anti-pattern scan categories (scene searches, SendMessage, GetComponent in hot loops, tag string compare, coroutine/event cleanup, RequireComponent, Awake order). Rejected: its scripts/commands, 18-rule list wholesale.
- modsetter `system-architecture` (SkillMD listing; upstream not found, licence unverified): generic ideas only — boundary needs a reason, complexity checklist, draw/explain/change/delete tests. Rejected: microservices/web framing, output template wholesale.
- Unity official docs (6000.0, docs.unity.com custom update manager + programming best practices): factual basis for Update tax — native-to-managed callback overhead at scale, subscribe-only-while-active, profile before adopting a manager. No text copied. Rejected from surrounding sources: DOTS/ECS and URP migration, Burst/Jobs mandate, manager-by-default.

## Atmosphere/input/audio selective merge 2026-12-26 (batch 2/5)
Own wording, gaps only, no install/router/code/text/examples copied. Detail: atmosphere-input-audio-merge.md.
- snapss-dev/grotto-skills `grotto-cross-device-controls` (MIT, verified via GitHub API 2026-12-26): semantic actions, per-pointer tracking, cancel cleanup, stick deadzone. Rejected: DOM/Pointer Events implementation, web layout.
- downbelowdotxyz `mobile-game-controls`, ericrisco `gamedev-pathing`, acpdk `cinematics-and-camera`, danicat `procedural-composer` (SkillMD listings; upstream licences unverified 2026-12-26): generic ideas only — input inventory/mock-first, global-vs-local navigation layers, control-loss ladder/shot list/skip end-state, baked procedural audio recipes. Rejected: Godot/Unreal/Roblox specifics, generated-video cutscenes, paid audio services, scripts/installs.
- 0xheycat `isometric-pathfinding` (MIT, already credited): grid-coord A*, corner-cut ban, node budget. gamedev-skills `game-ai` (Apache-2.0, already credited): repath throttling, flow field, admissibility checks.

## Batch 5 selective merge 2026-12-26 (thermal/compression/atlas/rigging/physics; live-service rejected)
Own wording, gaps only, no install/router/code/text copied.
- scenario-labs/skills `scenario-unity-mobile` (MIT, already credited) and gamedev-skills/awesome-gamedev-agent-skills `physics-tuning` (Apache-2.0, already credited): refresh-divisor/frame-pacing, menu render interval, Adaptive Performance as sensor candidate, mover classification, one-knob tuning, tunnelling budget in performance-and-packages.md / unity-6000.3-notes.md. Rejected: URP/iOS/store machinery, Godot/Roblox physics, CCD-everywhere.
- claude-dev-suite/claude-dev-suite `unity-2d-tooling`/`unity-2d-animation`/`unity-2d-physics` (MIT, verified via GitHub API 2026-12-26): atlas packing-setting risks, compress-once-at-atlas, occupancy audit; rigging/IK mostly rejected for cast (guardrail in model-pixel-merge.md). Rejected: Spine paid, PSD rig pipeline, Sprite Library outfit swaps, humanoid IK/root motion/blend trees.
- codepawl `rig-characters` (SkillMD states MIT; upstream repo not found via GitHub API 2026-12-26, unverified), natea `team-live-ops` and bindaksu `gamedev-liveops-designer` (upstream not found, unverified): generic ideas only, used to record rejections — multiplayer, leaderboards, seasonal/battle passes, FOMO events, live-ops calendars are out of scope for Eclipsia; guardrails in unity-6000.3-notes.md. Nothing adopted.

## Batch 3 selective merge 2026-12-26 (type/icons/map/tutorial/difficulty/photo/replay/mod/save-tamper)
Own wording, gaps only, no install/router/code/text/examples copied. Detail: ui-systems-specs.md Batch 3 gaps.
- Dragoon0x/everything-design-taste `typography-craft` + `gaming-interface` (MIT, verified via GitHub API 2026-12-26, HEAD ee524d767c87; SkillMD https://skillmd.com/skills/dragoon0x/typography-craft): two-font rule, hierarchy/squint, scale/leading; HUD corners, map menu shape. Rejected: web/CSS/fluid-clamp, font-name pairings wholesale, inventory/score patterns.
- SkillMedev/design-system-builder `icon-system` (MIT, verified via GitHub API 2026-12-26, HEAD b4cc19b4b69b; SkillMD https://skillmd.com/skills/skillmedev/icon-system): grid/keylines/stroke order, name-by-meaning, audit priority. Rejected: SVG/CSS export pipeline, logo work.
- jammyfu/open-game-skills `tutorial-design` + `gameplay-harness` (MIT, verified via GitHub API 2026-12-26, HEAD cdd133e8fd71; SkillMD https://skillmd.com/skills/jammyfu/tutorial-design): sequence contract, hint escalation/retirement, acceptance by independent performance; semantic tape + versioned oracle. Rejected: separate-yard default, harness tooling/scripts.
- kyh/vibedgames `onboarding` (MIT, verified via GitHub API 2026-12-26, HEAD ba013cd515d7; SkillMD https://skillmd.com/skills/kyh/onboarding): time-to-first-input/core-verb measurement, prompt word budget, granular assists. Rejected: browser-link funnel, hidden mercy, session/score shape, skip-section.
- rondorkerin/gamestack `difficulty-and-balancing` (MIT, verified via GitHub API 2026-12-26, HEAD 0419358df314; SkillMD https://skillmd.com/skills/rondorkerin/difficulty-and-balancing): per-axis settings/assists as testable invariants. Rejected: DDA/hidden directors, permadeath framing, telemetry machinery.
- genex-games/genex-desktop `cover-craft` (MIT, verified via GitHub API 2026-12-26, HEAD 7eb13fa0e974; SkillMD https://skillmd.com/skills/genex-games/cover-craft): real-game frame, HUD hidden, candidates judged at small size — adapted to photo-mode capture honesty. Rejected: gallery/cover API, brightness gates.
- JosiahSiegel/claude-plugin-marketplace `unity-modding` (MIT, verified via GitHub API 2026-12-26, HEAD 5a1b1123b9e5; SkillMD https://skillmd.com/skills/josiahsiegel/unity-modding): mod tiers data→asset→script→code, manifest/load-order/sandbox shape. Rejected: MoonSharp/Harmony/BepInEx/Steam Workshop adoption, AssetBundle-by-default.
- mengto `build-wayfinder-hud`, acpdk `ux-onboarding`, dominicbytes `game-accessibility`, natea `security-audit` (SkillMD listings; upstream licences unverified): generic ideas only — map registration by landmarks, onboarding plan/reinforcement, options reversible/never penalised, save checksum/bounds audit categories. Rejected: their scripts, ACCESSIBILITY.md machinery, anti-cheat/server-authority framing.

## Batch 1 tech selective merge 2026-12-26 (shaders/VFX/telemetry/crash/cloud/achievements/gamepad)
Own wording, gaps only, no install/router/code/text copied. Detail: batch1-tech-merge.md.
- Shaders/VFX: Unity Built-in Sprites/Default shader source (MIT notice in header, Unity Technologies) as contract reference; Unity docs (batching/MaterialPropertyBlock, shader variants, OnRenderImage) facts only. scenario-labs/skills scenario-unity-vfx (MIT) measurement/readability ideas only, URP/VFX-Graph route rejected. kyh/vibedgames animation (MIT) tick-timing ideas. adevra unity-shader-agent-skills (MIT per repo search) fullscreen-pass cost + variant ideas, URP implementation rejected. NVJOB 2D Set (MIT stated) Built-in reference only, not adopted. Rejected: URP/HDRP/Shader Graph/SRP skills (brenordv, poorvith-mp, buiphucminhtam, ericrisco), paid Sprite FX/Ko-fi packs, fullscreen outline/bloom packages, surface-shader route. edemaistre unity-2d + Pixeli rules licence-unverified: generic ideas only.
- Telemetry/crash: SkillMD big-head-club game-telemetry, peterbamuhigire game-data-analytics, michaelschecht game-analytics — all licence-unverified, generic ideas only (F2P KPI material rejected). Aptabase server AGPL-3.0 / SDKs MIT (self-host option noted, not adopted). Sentry Unity SDK MIT (client shape only; server FSL-1.1-Apache-2.0 heavy + hosted paid SaaS rejected). GlitchTip MIT per secondary comparisons (spike required). flightbox Apache-2.0 (experimental Android/IL2CPP, spike only). ACRA Apache-2.0 reference only. Rejected: Firebase/GameAnalytics/Unity Analytics, Tombstack hosted backend, Plausible CE for in-game events.
- Cloud/achievements: Google play-games-plugin-for-unity incl. level-up-achievements skill (Apache-2.0 verified) PGS API/Level Up facts. jammyfu/open-game-skills cloud-save (MIT verified) reconciliation modes. Android/PGS/Auto Backup official docs facts only. SkillMD fluttee mobile-game-cloud-save licence-unverified: generic only. Rejected: Unity Gaming Services/PlayFab/Firebase metered backends (unity-technologies build-live-game-2), achievement grind/dark-pattern frameworks (unverified sources generic only).
- Gamepad: Unity Input System docs facts/API only. ibrohim1234567881717 game-dev-ai-skills unity-input-system (MIT declared), Nice-Wolf-Studio unity-claude-skills input reference (MIT reported), gamedev-skills awesome-gamedev-agent-skills (Apache-2.0 per repo checks; conflicting badge noted — no wording copied). Kenney Input Prompts + Pixel (CC0) glyph source candidate, not yet imported. SkillMD idocohen560/gabrielmoreira unity-input + dark-matter accessibility-design licence-unverified: generic only. Xbox XAG 107 / Game Accessibility Guidelines facts/generic only.

## Cutscene deep selective merge 2026-12-26
Own wording, gaps only beyond atmosphere-input-audio-merge.md, no install/router/code/text/examples copied. Detail: cutscene-merge.md.
- gabrielmoreira/agent-skills-mirror `game-cinematic-cutscene-design` (MIT, verified via GitHub API 2026-12-26; SkillMD https://skillmd.com/skills/gabrielmoreira/game-cinematic-cutscene-design): engine mapping (Timeline orchestration, Cinemachine shots/blends, signals for gameplay events, controlled return), freshness rule for version-sensitive claims. Rejected: Unreal Sequencer/Movie Render Queue, Blender/video-editing/export, prerendered intro/trailer machinery.
- anthonyhanba-boop `cinematic-scene-direction` + `cinematic-performance-editing`, acpdk `storyboard-and-previs` (SkillMD listings; upstream repos not found via GitHub API 2026-12-26, licences unverified): generic ideas only — block before covering, minimum useful coverage, stimulus->interpretation->choice->action, cut/hold by information, animatic retell test. Rejected: film-coverage forcing, fwjelaa pack machinery/attribution terms, temp VO/synthetic dialogue, ffmpeg animatic pipeline adoption, scripts/installs.
- Unity official docs (Cinemachine 3.0 Timeline page) + Xbox Accessibility Guideline 104: facts only — shot clips cut adjacent/blend overlapped, Timeline overrides Brain priority and returns control on finish; speaker identification, captions for non-speech audio, two-line/size/background options. Rejected: sign-language/FMV requirements (no VO/FMV in scope), console font-size tables as-is (adapted to POCO).
- idocohen560/a5c-ai/datnt-cell Cinemachine/Timeline skills reviewed, not taken: upstream unverified and/or Editor-automation/REST-server machinery, 2.x API traps. Timeline package itself not adopted — not in manifest, needs ticket + Neonyne go.

## VFX deep selective merge 2026-12-26
Own wording, gaps only beyond design-specs VFX + batch1, no install/router/code/text/examples copied. Detail: vfx-deep-merge.md.
- scenario-labs/skills `scenario-unity-vfx` (MIT, already credited batch 1): fill/FSE measurement, texture-over-mesh vs particle cloud, importance ladder, frame-stepped verification. Rejected: URP/VFX Graph/Shader Graph route, Scenario MCP/tooling.
- melodic-software/claude-code-plugins pixel-art `vfx` (MIT, repo already credited for animate): pixel effect as engine-playable sprite sheet, show-it preview. Rejected: RPG Maker cell formats, plugin machinery, Effekseer scope.
- acpdk `vfx`, nota-america `create-game-vfx`, ibrohim1234567881717 `vfx-and-particles` (SkillMD listings; upstream licences unverified 2026-12-26): generic ideas only — effect registry/sheet with role/owner/phases/worst-case count, decorative-never-danger colour keys, overdraw-over-count, quality tiers never removing gameplay-critical effects, reduced-motion equivalents. Rejected: Niagara/Godot/Three.js implementation, scripts/installs, HDR bloom defaults.

## 2D pixel design deep selective merge 2026-12-26
Own wording, gaps only, no install/scripts/code/text/art copied. Detail: pixel-design-deep-merge.md.
- trp27/AbsolutelySkilled `pixel-art-sprites` (MIT verified via GitHub API 2026-12-26, HEAD 64c20707ce55ee10267ff2792865ff29954ad378): cluster/intentional-pixel, ramp anatomy, dither pattern jobs, sub-pixel value-shift ideas. Rejected: 8-16 colour cap as law, NES/retro palettes, emoji trigger instruction, install.
- ervareza/agent-skill-pixel-art PixelForge (MIT verified via GitHub API 2026-12-26, HEAD c56b62004923c2b36a50447bdb608a722c0449d3): quality-loop/audit framing, Bayer vs band-edge dither distinction. Rejected: 21-script toolkit install, Godot/RPG Maker exports, paper-doll rigs, procedural creature generation.
- Gamezxz/pixel-art-studio (MIT verified via GitHub API 2026-12-26, HEAD f8c246635c4621a6c2b427833149afdc3dc3c719): see-critique-fix loop, study/extract-palette discipline, selective outline. Rejected: scripts/install, hardware palette presets, photo conversion pipeline.
- kyh/vibedgames `animation` (MIT, already credited, HEAD ba013cd515d7f63e483480458a8b791a69738f1f): timing/spacing, smear, recovery-pose-as-UI ideas. Rejected: Phaser APIs, frame budgets that conflict with Eclipsia tick contract.
- willibrandon/pixel-plugin (MIT verified via GitHub API 2026-12-26, HEAD dee350645b705916655c013f208bf5580ecb9317; via SkillMD tomevault-io/pixel-art-professional): dither/shading taxonomy framing. Rejected: Aseprite MCP dependency, quantization workflow, AA-as-polish default.
- klad-app/klad `klad-pixel` (licence NOASSERTION via GitHub API — unverified): generic ideas only, no text copied — banding/highlight-size/dither-on-moving-sprites cautions. Rejected: klad tool/CLI, pico-8 palette.

## Soundtrack/music deep selective merge 2026-12-26
Own wording, gaps only, into `soundtrack-deep-merge.md`. No install/scripts/code/text copied.
- majiayu000/claude-skill-registry `music-composition-reference` (MIT verified via GitHub API 2026-12-26; SkillMD https://skillmd.com/skills/majiayu000/music-composition-reference): loop/adaptive/memorable principles, extended-duration texture-over-hooks + frequency space, loop/boss/layered structures, leitmotif short/distinctive/flexible + transformations.
- acpdk `adaptive-music` (SkillMD https://skillmd.com/skills/acpdk/adaptive-music; upstream repo not found via GitHub API, licence unverified): generic ideas only — cue sheet rows, vertical vs horizontal vs stinger choice, exit markers.
- gustavolr548 `lmms-gamemusic`/`lmms-electronic` (SkillMD https://skillmd.com/skills/gustavolr548/lmms-gamemusic; upstream not found, licence unverified): generic ideas only — song-plan→LMMS project, loop cut/master/seam verify, 8-bar change rule, licence-safe sounds (FreePats CC0/GeneralUser GS/LMMS synths), measurements + user ears.
- emdashsmoker `synth-ventriloquist` (SkillMD https://skillmd.com/skills/emdashsmoker/synth-ventriloquist; own licence, GPL preset material): generic ideas only — measurement-based judgement, fixed seed/render-twice repeatability. Rejected: synth vocals, toolkit/scripts.
- Rejected: FMOD/Wwise, paid DAW/samples/AI-music, genre packs, sibling installs, streaming loudness.

## Vegetation/foliage selective merge 2026-12-26
Own wording, gaps only, into `vegetation-merge.md`. No install/scripts/code/art copied.
- eetu `procedural-plants` + `posed-pixels` + `wind-and-springs` (SkillMD https://skillmd.com/skills/eetu/procedural-plants; upstream eetu/claude-skills licence null via GitHub API 2026-12-26, unverified): generic ideas only — life/plan/look split, species habit table, scale-first, plant-local texture hashing, part-block posing vs row tearing, shared wind field. Rejected: korpi packages/scripts, side-view northern-wood constants, growth/life-cycle sim.
- gabrielmoreira/agent-skills-mirror `threejs-procedural-vegetation` (MIT, already credited): growth hierarchy over scattered primitives, species table, rooted wind, distance tiers. Rejected: Three.js/WebGPU, GPU grass/leaf cards in game.
- hasbiasyadiq `calm-plants` (SkillMD listing; upstream not found via GitHub API, licence unverified): generic ideas only — bush lit as one blob, four-stop ramp, one shared wind/season. Rejected: 3D leaf-card instancing, GLSL, house-style palette numbers.

## 2D skills sweep selective merge 2026-12-26
Own wording, gaps only, into `2d-skills-merge.md`. No install/scripts/code/text/art copied.
- claude-dev-suite/claude-dev-suite (MIT verified on GitHub): unity-2d-cameras parallax ratios/layers, gamedev-2d-art-environment-design layer counts/saturation bands, gamedev-2d-art-lighting-art normal/emissive layer workflow, unity-2d-lighting mask use cases (URP parts rejected), unity-2d-physics joints/effectors.
- Nice-Wolf-Studio/unity-claude-skills `unity-animation` (MIT): override controllers, Any State interrupts, StateMachineBehaviour cleanup. ibrohim1234567881717 `unity-animation` (MIT): Write Defaults, Animator culling.
- fangdididi/pixel-pass (MIT): sheet three-way audit, pass ledger. tinh2 sprite-sheet export (no licence found): generic facts only — trim offsets, extrusion, halos; 2px padding/paid routes rejected.
- jablonkai/skills Inkscape/FontForge (GPL-3.0): workflow ideas only, rewritten, nothing copied/vendored. TristanUlrich/hashfont (MIT; bundled fonts own licences): text-grid pixel font + BMFont export. melodic-software ui (MIT, repo credited): bitmap-font .fnt. event4u-app/type-design (MIT): control glyphs/derivation. unity-technologies TMP skill (licence unclear): reference-only facts. gvastethecreator/build-game-ui-kits (MIT code; art rights separate; scripts flagged — audit before running): state/density/stretch proof. twglhk ui-craft (MIT): evidence review. jasonkneen/brekem UI (licence unstated): generic ideas only.
- terminalskills/skills `tiled` (Apache-2.0): Tiled layer/property checklist. Tiled docs (facts only): terrain sets/automapping/GID. SuperTiled2Unity (MIT): candidate importer, not adopted. Unity-Technologies skills RuleTile (Unity Companion/NOASSERTION — verify before copying text; API facts only). 0xDarkMatter isometric-ops (MIT frontmatter): spec validator, z tie-break, dimetric rig numbers.
- Licence unverified, generic ideas only: dodai0419 pixel-normals, icemastert unity-2d-tooling (Sprite Mask), MichalBerlinger ParallaxDemo (no licence — ideas only), with-pebbly tileset, openbixel draw-map, asermax isometric-grid, SpriteForge dual-grid, kyh pixel-look, framesprite blend-tree guide, slicewright.
- Rejected: URP 2D lighting wholesale, DOTS, Godot/Phaser/RPG-Maker, paid generation/TexturePacker, skeletal/IK, platformer effectors, MCP/editor control, scripts/installs.
- Final gap audit 2026-12-26 (fragments folded/deleted in dedupe: gameplay→`encounters-balance-merge.md`, art/audio→`ui-systems-specs.md`, tech→`performance-and-packages.md` + save residuals `ui-systems-specs.md` + editor tooling `coding-skills-merge.md`): jammyfu/open-game-skills `status-ailment`/`enemy-ai`/`hitstun-recover` (MIT per GitHub listing, commits 6b7d7f85cb/dc39618cc3); lx-wnk `ui-motion` (MIT stated, 34e14fad90); dominicbytes `game-accessibility` (MIT stated, e8dfa84aeb, scripts not run/copied); bbjson `component-exposure` (Apache-2.0 frontmatter, 491342abe6, no scripts used); Game Accessibility Guidelines intermediate (facts only); Unity 6000.3 docs + Android Developers Vulkan/API-36 posts (facts only). Licence-unverified, generic ideas only, no text/scripts copied: majiayu000 `sound-effects-design-patterns`, michaelschecht `audio-design-2`, claude-dev-suite `unity-editor-tooling` (6e693aed55), glitchless-gg `unity-performance` (2aa4023fd7), Game Mechanics Hoard i-frames, kevintngo field guide, gamedesignerx status-effects, summerengine `combat-basics`, revfactory `quest-design-patterns` (defence/channel derived from Eclipsia canon).

## yuki001 game-dev-skills selective merge 2026-12-26
Own wording, gaps only, folded 2026-12-26 dedupe into `coding-skills-merge.md` (paradigm), `model-pixel-merge.md` (image loop/video frames), `design-specs.md` (smallest experiment); fragment deleted. No install/scripts/code/text/art copied.
- Yuki001/game-dev-skills via SkillMD https://skillmd.com/plugins/yuki001/game-dev-skills (12 skills; upstream licence unverified, no LICENSE detected — treated all-rights-reserved): generic ideas only — paradigm-per-system, generated-image evaluation loop/chroma-key, video-frame extraction, smallest-experiment design review.
- Rejected: GPT/OpenRouter paid image/video backends, ImageMagick/Lucida/Three.js tool adoption (PIL/oxipng, authored alpha, Sculta-first stand), toon-shader presets, scripts/installs.

## Hit feel / combo / boss telegraph / skill design gaps 2026-12-26
Own wording, gaps only, into `encounters-balance-merge.md` (final section). No install/scripts/code/text copied.
- bindaksu/gamedev-skills `gamedev-game-feel-designer` + `gamedev-campaign-designer` (SkillMD https://skillmd.com/skills/bindaksu/gamedev-game-feel-designer and https://skillmd.com/skills/bindaksu/gamedev-campaign-designer, both stated MIT on SkillMD 2026-12-26; repo already credited MIT above for `gamedev-combat-designer`, whose ability-spec input/targeting/charges/no-target/cost-rule fields and archetype-introduction rule also fed this merge): chain escalation ladder, directional shake, haptic rate limit, boss-as-exam/skill ledger. Rejected: match-3/cascade, liveops, PvP, auto-battler, turn-based, gacha/roster material.
- daphne-capital/OpenGames `opengames-feel` (SkillMD https://skillmd.com/skills/daphne-capital/opengames-feel; MIT in skill frontmatter and repo licence badge, checked 2026-12-26): pitch-step-per-combo idea only. Rejected: browser/WebGL engine, HDR bloom, HUD-mount and pacing-recipe machinery.
- Licence unverified, generic ideas only, no text copied: jeangoetten `frame-based-combat-timing` (SkillMD; author licence unstated — cancel-matrix/advantage framing), gabrielmoreira `godot-genre-fighting` (SkillMD listing; upstream origin not re-verified — cancel hierarchy, damage scaling considered and rejected for the chain), jhonatan-oliveiradev `designing-action-combat` (SkillMD; movement-allowance field), nota-america `design-action-combat-2` (SkillMD), omer-metin `combat-design` (already credited Apache-2.0 above; mostly duplicate), gamedev-skills/gabrielmoreira/flxnsee/jayesh-bansal game-feel listings (duplicate of merged feel tiers), buiphucminhtam `level-designer` (duplicate boss-phase framing), hayao.dev combo-string codex and scrollofmana mobile-controls post (web, no licence — whiff-reset and tap/drag-aim/cancel-zone patterns as generic ideas).
- Rejected: style meter/combo counter, block/frame-advantage-on-block, parry, stamina, lock-on, juggle/launcher, motion inputs, charge-attack heavy button, auto-cast/auto-battle, Souls lethality.

## Device evidence / property testing selective merge 2026-12-26
Own wording, gaps only, into `device-evidence-and-property-testing-merge.md`. No install/router/scripts/code/text copied; downloaded source was read as text only, nothing run or vendored.
- android/skills `android-profiler` (Apache-2.0, verified via GitHub API 2026-12-26, HEAD c3391a1fd07434c7d4e4b34838cbca26e5f569d0): workflow choice by symptom (record vs analyse), Perfetto system-trace analysis for jank/frame drops/ANR/startup, CPU call-stack and heap-profile capture categories, battery/wake-lock and LMK/OOM evidence. Rejected: Compose/recomposition, backend/RPC profiling, aggregate telemetry, install machinery, companion scripts/workflows wholesale.
- nWave-ai/nWave `nw-pbt-dotnet` (MIT, verified via GitHub API 2026-12-26, HEAD 1b94bacdc998051679bfb1b26d44f5298be0b7cf): .NET property-testing framework landscape (FsCheck/CsCheck as candidates only), generator/shrinking/stateful-testing concepts. Rejected: adopting any package without a tool-evaluation ticket (Unity NUnit + IL2CPP proof), F#/parallel-linearizability scope, TDD phase machinery, install machinery.
- Reviewed and rejected, nothing taken: openai/plugins `android-performance` (no licence detected via GitHub API 2026-12-26 — not copied), jacob-balslev/skill-graph `property-based-testing` (repo licence NOASSERTION despite MIT frontmatter — not copied), trailofbits/skills `property-based-testing` (CC-BY-SA-4.0 share-alike — not copied; smart-contract scope out).
- New-app routing section is from local `~/workspace/tools/APPS.md` (inklecate MIT, scrcpy Apache-2.0, gitleaks MIT, spright GPL-3.0 tool-only, astcenc Apache-2.0, jsfxr Unlicense, uv MIT/Apache-2.0); no third-party skill text.

## Unity plugin gaps selective merge 2026-12-26
Own wording, gaps only, folded 2026-12-26 dedupe into `performance-and-packages.md` (pooling/profiling) + `ui-systems-specs.md` (uGUI cost); fragment deleted. No install/plugin/scripts/code/text copied.
- tjboudreaux/cc-plugin-unity-gamedev via SkillMD https://skillmd.com/plugins/tjboudreaux-cc-plugin-unity-gamedev/cc-plugin-unity-gamedev (21 skills, MIT per repo/catalogue listings checked 2026-12-26): object pooling, profiling markers/frame timing, uGUI optimisation ideas only.
- Rejected: duplicate topics already merged; unapproved/paid packages (Wwise, Sentry, UniTask, Animancer, FlowCanvas, MemoryPack, PrimeTween, VContainer, Behavior Designer, GAS) — tool-evaluation + Neonyne go required, free-only rule.

## Game narrative pipeline selective merge 2026-12-26
Own wording, gaps only, into `lore-writing.md` (Narrative production packet). No install/harness/scripts/code/text copied.
- revfactory/harness-100 `game-narrative` via SkillMD https://skillmd.com/skills/revfactory/game-narrative (repo Apache-2.0 per GitHub/catalogue listings checked 2026-12-26; commit adcb0270f7 on SkillMD page): staged dependency order, input packet/reuse-existing-inputs, handoff contents, consistency-matrix review, severity fix/re-verify cap, scale modes — ideas only.
- Rejected: 5-agent team/SendMessage/TaskCreate harness and `_workspace/` machinery (Muse subagents + working docs stand), branch-architect/branching/endings/flags (fixed authored story), dialogue-writer stage until Neonyne authorises dialogue, quest reward tables/DRIP, choice psychology, VOICE/bark systems already covered, test-scenario examples.
