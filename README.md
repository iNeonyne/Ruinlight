# Eclipsia — Agent Start Here

Dark-fantasy story action RPG. Isometric pixel-action, Unity + C#, Android, 120 FPS render / 60 Hz combat sim. Hero: Elyra, android girl with floating white crystal shards (current production v3: short white bob, half-lidded red eyes, pale porcelain skin, muted antique-gold accents, black segmented armour dress with gunmetal/silver trim, purple lining only; gdd §26). The A3 porcelain-mourner/twin-tail concept is superseded history. 12-chapter working outline (not a hard limit), 5 regions, sanctuaries, crystal forms (Dual Blades/Sword/Scythe, each 3 skills + form ultimate, gdd §27), no conventional gear, no voice acting. Chapter 1 dialogue is authorised and integrated as a draft; later-chapter dialogue still requires owner approval.

**New agent: read in this order**
1. `AGENTS.md` — working conventions (parallel subagents, skill-check, Sculta-first, agents-only dev; owner directs/playtests/publishes)
2. `skills/eclipsia_game_dev/SKILL.md` + canon guardrails
3. `docs/gdd-canon.md` — source of truth on story/design conflict (§25 story, §26 Elyra redesign, §27 crystal forms, §28 story polish latest)
4. `docs/00_MASTER_GDD.md` … `docs/07_DECISIONS_NEEDED.md`
5. `docs/06_ROADMAP_AND_ACCEPTANCE.md` — canonical roadmap (mirror: `docs/roadmap-mirror.md`)
6. `docs/framework-v2-proposal.md` — start-from-0 framework (approved direction; Framework V2 building authorised under coordinator tickets, publish/APK/spend/delete still owner go)
7. `story/` — chapter outlines, voice cards, side quests/environment, Ch.1 draft (DRAFT, flagged rewrites)
8. `tools/APPS.md` — free apps needed + install/run recipes (no binaries in repo)

**Skills** (`skills/`): `eclipsia_game_dev`, `level_design`, `game_making_workflow`, `unity_android_game_builds`. Read relevant skill before work; references load on demand.

**Apps needed**: Unity 6000.3.31f1, Sculta (props first), Blender fallback, LibreSprite, Tiled, Inkscape, LMMS, Audacity, ffmpeg, Git/GitHub/LFS. Versions/recipes in `tools/APPS.md`. Free only; DOTween/Asset Store files never committed.

**State at upload (2026-12-26; snapshot, see docs/PROGRESS.md for current repair status)**: story outline complete; Chapter 1 dialogue drafted in Ink and integrated as placeholder, old assets/project archived/deleted (recoverable trash locally, not in repo). Framework V2 fresh Unity project in `game/`: Gate 1A greybox + touch HUD + enemy pack + labelled placeholder Elyra/cast/enemies/environment; **attack, save, sanctuary and streaming integrator-proven headless — [compile 6/6, self-tests 954/954, EditMode 16/16, mutations 5/5, streaming seam stall 0]**, then combat/enemy/boss/HUD wired (dash 3.6 u/0.32 s, buffer 200 ms, self-tests 9/9 suites, validators 65/65; Unity licence dead, no Play proof), no POCO/APK proof, Gate 1A not passed. Difficulty presets still open pending owner (docs/07). `story/arc1-3` are superseded §22/15-chapter packs — history only. Roadmap: `docs/06_ROADMAP_AND_ACCEPTANCE.md` STATE digest (mirror `docs/roadmap-mirror.md`, identical). Publishing/APK needs owner explicit go each time — none published/sent.
