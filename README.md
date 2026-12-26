# Eclipsia — Agent Start Here

Dark-fantasy story action RPG. Isometric pixel-action, Unity + C#, Android, 120 FPS render / 60 Hz combat sim. Hero: Elyra, android girl with floating crystal shards. 12 chapters, 5 regions, sanctuaries, 3 skills + ultimate, no conventional gear, no voice acting, no dialogue drafting until owner says so.

**New agent: read in this order**
1. `AGENTS.md` — working conventions (parallel subagents, skill-check, Sculta-first, agents-only dev; owner directs/playtests/publishes)
2. `skills/eclipsia_game_dev/SKILL.md` + canon guardrails
3. `docs/gdd-canon.md` — source of truth on story/design conflict (§25 final story)
4. `docs/00_MASTER_GDD.md` … `docs/07_DECISIONS_NEEDED.md`
5. `docs/06_ROADMAP_AND_ACCEPTANCE.md` — canonical roadmap (mirror: `docs/roadmap-mirror.md`)
6. `docs/framework-v2-proposal.md` — start-from-0 framework (approved direction, build paused pending owner go)
7. `story/` — chapter outlines, voice cards, side quests/environment, Ch.1 draft (DRAFT, flagged rewrites)
8. `tools/APPS.md` — free apps needed + install/run recipes (no binaries in repo)

**Skills** (`skills/`): `eclipsia_game_dev`, `level_design`, `game_making_workflow`, `unity_android_game_builds`. Read relevant skill before work; references load on demand.

**Apps needed**: Unity 6000.3.31f1, Sculta (props first), Blender fallback, LibreSprite, Tiled, Inkscape, LMMS, Audacity, ffmpeg, Git/GitHub/LFS. Versions/recipes in `tools/APPS.md`. Free only; DOTween/Asset Store files never committed.

**State at upload (2026-12-26)**: story outline complete (no dialogue), old assets/project archived/deleted (recoverable trash locally, not in repo). Framework V2 fresh Unity project in `game/`: Gate 1A greybox + touch HUD + enemy pack + Elyra white-crystal placeholder; **attack, save, sanctuary and streaming modules integrator-proven headless — [compile 6/6 (55 sources, 0 errors / 0 warnings), self-tests 954/954, EditMode 16/16 headless, mutations 5/5, streaming seam stall 0]**, no POCO/APK proof, Gate 1A not passed. Roadmap: `docs/06_ROADMAP_AND_ACCEPTANCE.md` STATE digest (mirror `docs/roadmap-mirror.md`, identical). Publishing/APK needs owner explicit go each time — none published/sent.
