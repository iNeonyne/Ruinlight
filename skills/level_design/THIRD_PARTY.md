# Third-party sources — selective merge, own wording

Created 2026-12-26 at Neonyne's request ("Merge best level-design
skills selectively"). No wholesale install, no router, no upstream
text copied; ideas distilled and rewritten for Eclipsia/2.5D.

- awesome-gamedev-agent-skills `skills/disciplines/level-design`
  (local review clone `~/workspace/gamedev-skills-review/repo`,
  commit 2edd54a2af7234030770e862b155057df79988be). Licence Apache-2.0,
  Copyright 2026 Abhishek Barali and contributors; NOTICE retained in
  sibling `eclipsia_game_dev/THIRD_PARTY.md`. Taken: measured-metrics,
  room-graph gating/soft-lock check, pacing-as-data, dress-last.
  Not taken: Godot code patterns, router, other skills.
- rsc/agent-harness `skills/level-design` (GitHub, MIT per skill
  listings). Taken: blockout→greybox→playtest→art gates, landmark/
  sightline guidance, intensity sawtooth, introduce-develop-twist-
  combine, reserved accent, playtest telemetry reading.
- rondorkerin/gamestack `level-design` (GitHub, MIT). Taken:
  wayfinding/affordance language, structural types, lock-and-key
  gating, antepiece teaching, arena proposition. Not taken: plugin,
  marketplace, generator grammar, other skills.
- awesome-gamedev `camera-systems` + `create-game-assets` (Apache-2.0,
  commit 2edd54a): deadzone-overflow/eased lookahead, clamp-view,
  frame-rate-independent smoothing, seed/manifest asset discipline.
- Serion89/gamedev (MIT, commit 60c0b9d): fixed-camera before/after,
  one change at a time, frame-time evidence. Own wording throughout.
- Open-world batch 2026-12-26: Nice-Wolf-Studio/unity-claude-skills
  `unity-level-design` (MIT, Unity 6.3): level streaming/loading
  seams. jammyfu/open-game-skills `world-streaming` (MIT):
  residency states, predictive prefetch, unload hysteresis,
  dirty-cell/delta persistence, fast-travel commit. thedivergentai
  Game-Dev-Agentic-Skills `godot-genre-open-world` (LGPL-3.0):
  concepts only — POI density, delta persistence, distance
  behaviour; no text/code copied, all Godot APIs/scripts stripped.
  Own wording throughout; no install/router.
- Isometric batch 2026-12-26: 0xheycat/isometric-game-skills
  (MIT, © 0xheycat; skills depth-sorting-occlusion,
  seamless-isometric-terrain, isometric-grid-math,
  isometric-building-sprites, isometric-pathfinding,
  tilemap-data-format) and claude-dev-suite/claude-dev-suite
  `gamedev-2d-art-tile-design` (MIT, commit fd177d0).
  Distilled own wording, gaps only, into
  eclipsia_game_dev/isometric-merge.md + level_design
  Isometric specifics. Rejected: router/meta-skill, Godot
  APIs, Canvas2D renderer, ComfyUI/SDXL pipeline, pan/zoom
  camera, hex/square/platformer material, tool adoption.
- World/level/open-world batch 2026-12-26:
  rondorkerin/gamestack `open-world-design` (MIT per repo
  listings, SkillMD commit 2ddcb792e1): exploration pull/
  attractor loop, curiosity contract, occluder/triangle
  masses, wonder→fear gradient, signal colour, icon-vomit
  test. jarrodmedrano/jarrod-claude-skills `level-design`
  (MIT per repo listings, SkillMD commit 8965d922af;
  framework after Totten ed. 2017 — ideas only, no book
  text): Burgess three-document planning (world map,
  master list, directory), declared non-uniform density,
  hiding linearity techniques and illusion-breakers.
  Distilled own wording, gaps only, into level_design
  SKILL.md. Rejected: install/router, horror/anticipatory
  and play-persona machinery, coerced-progression as a
  default, forced-choice path blocking, Excel/wiki tool
  adoption (table/directory kept as plain project data).
