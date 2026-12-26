# Eclipsia — Agent Start Here

Dark-fantasy story action RPG. Isometric pixel-action, Unity + C#, Android, 120 FPS render / 60 Hz combat sim. Hero: Elyra, android girl with floating white crystal shards (current production v3: short white bob, half-lidded red eyes, pale porcelain skin, muted antique-gold accents, black segmented armour dress with gunmetal/silver trim, purple lining only; gdd §26). The A3 porcelain-mourner/twin-tail concept is superseded history. 12-chapter working outline (not a hard limit), 5 regions, sanctuaries, crystal forms (Dual Blades/Sword/Scythe, each 3 skills + form ultimate, gdd §27), no conventional gear, no voice acting. Chapter 1 dialogue is authorised and integrated as a draft; later-chapter dialogue still requires owner approval.

**Visual-art rule:** all production visuals are directly authored 2D isometric pixel art. Read `docs/PIXEL_ART_PRODUCTION_BIBLE.md` before any art batch and `game/Docs/PIXEL-ART-UNITY-PIPELINE.md` before Unity visual integration.

**New agent: read in this order**
1. `AGENTS.md` — working conventions (parallel subagents, skill-check, pure 2D pixel-art-only, agents-only dev; owner directs/playtests/publishes)
2. `skills/eclipsia_game_dev/SKILL.md` + canon guardrails
3. `docs/gdd-canon.md` — source of truth on story/design conflict (§25 story, §26 Elyra redesign, §27 crystal forms, §28 story polish latest)
4. `docs/00_MASTER_GDD.md` … `docs/07_DECISIONS_NEEDED.md`; before art tickets, also read `docs/PIXEL_ART_PRODUCTION_BIBLE.md` and `game/Docs/PIXEL-ART-UNITY-PIPELINE.md`
5. `docs/06_ROADMAP_AND_ACCEPTANCE.md` — canonical roadmap (mirror: `docs/roadmap-mirror.md`)
6. `docs/framework-v2-proposal.md` — start-from-0 framework (approved direction; Framework V2 building authorised under coordinator tickets, publish/APK/spend/delete still owner go)
7. `story/` — chapter outlines, voice cards, side quests/environment, Ch.1 draft (DRAFT, flagged rewrites)
8. `tools/APPS.md` — free apps needed + install/run recipes (no binaries in repo)

**Skills** (`skills/`): `eclipsia_game_dev`, `level_design`, `game_making_workflow`, `unity_android_game_builds`. Read relevant skill before work; references load on demand.

**Apps needed**: Unity 6000.3.31f1, LibreSprite, Tiled, Inkscape, LMMS, Audacity, ffmpeg, Git/GitHub/LFS. Blender is optional reference-only (never render production sprites); Sculta is not part of the art pipeline. Versions/recipes in `tools/APPS.md`. Free only; DOTween/Asset Store files never committed.

**State (2026-12-26, see `docs/PROGRESS.md` for current status)**: story outline complete (12 chapters); Chapter 1 dialogue v1 drafted in Ink and integrated (9 triggers); Framework V2 Unity project in `game/` — West greybox (128×128u, 16 streaming cells), touch HUD, combat + crystal forms data/wiring, boss, sanctuary/save, Addressables proof subset. Art: Elyra production v3 integrated (48-frame 8-direction base; full set pending); 10 HD detailed-pixel props integrated as final-candidates (re-QC pass under amended rubric, `docs/chapter1-assets/QC-HD10-REQC.md`); **strictly-final assets = 0** (owner verdict + device gates owed); characters/enemies/boss still placeholder. Free packages: EditorAttributes + In-game Debug Console imported (dev tooling); 10 free Asset Store assets in account My Assets, download/import pending (`game/THIRD_PARTY.md`, `game/Docs/THIRD_PARTY.md`). Gate 1A not passed; no device FPS/thermal verdict yet. Publishing/APK needs owner explicit go each time — none published/sent.
