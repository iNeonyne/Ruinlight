# AGENTS.md — Eclipsia

## Overview
- Dark-fantasy isometric pixel action RPG, Unity 6000.3.31f1 C#, Android-first, 120 FPS render / 60 Hz sim.
- Story-driven 12-chapter working outline (not a hard limit). Start: `README.md`, then `docs/`, `story/`, `skills/`.

## Authority
- User explicit instruction > skills > defaults. Canon: `docs/gdd-canon.md`; roadmap: `docs/06_ROADMAP_AND_ACCEPTANCE.md`.
- Neonyne gates only: verdict, publish, spend, delete. Coordinator owns agents/tickets/parallelism.
- No publish/APK send/spend/delete without explicit go. Agents-only development.

## Skills
- Always check/read relevant skill first: `skills/eclipsia_game_dev`, `level_design`, `game_making_workflow`, `unity_android_game_builds`.
- Auto-merge missing useful skills: licence-check, gaps only, own wording, no router/install bloat.
- Continuous improvement: look for better tools/methods, A/B same slice, remember declined.

## Apps
- Unity, LibreSprite sprites, Sculta-first props (Blender fallback), Tiled maps, Inkscape icons, LMMS/Audacity audio, ffmpeg, Git LFS, oxipng. See `tools/APPS.md`.

## Workflow
- Greybox before art; verdict pilot before batch; placeholder labelled, never final.
- Keep Docs Space + roadmap updated after changes. One status digest, no per-agent spam.
- Exact commands only in docs; verify before claiming done. File-scoped tests before full builds.

## Verify
- Greybox/validators: `python3 Tools/run_validators.py` and `bash Tools/run_self_tests.sh` (in Unity project `game/`).
- Unity: EditMode tests + compile + screenshot; POCO proof for perf/touch claims.

## Security
- Never commit secrets, credentials, Unity Library/Logs, Asset Store/DOTween, APKs, deleted assets.
- Audit secrets before push; free assets/packages only unless explicit exception.

## Conventions
- Consistent art per character + one cast style family; strong contrast; white+dark+battlefield checks.
- Never mirror Elyra. Current Elyra identity is production v3 (§26): short white bob, half-lidded red eyes, pale porcelain skin, muted antique-gold halo/ear/belt accents, black segmented armour dress with gunmetal/silver trim, purple lining only, red eyes/gems only, white crystal shards. Corruption purple must remain visually distinct from her white crystals; do not use the superseded porcelain-mourner/twin-tail design as current.
- Stable IDs never reused; removed items tombstoned.
