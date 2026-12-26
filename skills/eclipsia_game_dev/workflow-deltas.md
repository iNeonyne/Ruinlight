# Eclipsia workflow, evidence and architecture detail

> Moved verbatim from `eclipsia_game_dev/SKILL.md` in the 2026-12-26 skills refactor (selective loading). Content preserved; this file is the canonical detail, SKILL.md keeps the stub.

## Workflow, evidence and architecture invariants
- Parallel subagents, disjoint files, one integrator, reviewer + playtester; coordinator decides
  count/roles/tickets (Neonyne does not control agents); one status digest, no per-agent spam;
  art batches run the seven-role art team (Neonyne, 2026-12-26): Descriptor → Concept
  (Consistency/QC sign-off before batching; Neonyne only for new canon/identity) → Makers → Consistency → QC → Integrator → Playtest,
  makers never checking their own batch (`game_making_workflow` SKILL.md §7);
  review code up front, no whack-a-mole fix cycles. Small approved tickets: goal in player
  terms, acceptance checks, files in/out of scope, canon/performance constraints,
  build/test/screenshot commands, risk flags
  (save/updater/permissions/network/licences/secrets). Process, review freeze and release gate:
  `game_making_workflow`.
- App pipeline (one app per job; versions/paths/licences in `~/workspace/tools/APPS.md`):
  LibreSprite/Aseprite-compatible direct 2D sprite authoring, Tiled maps (LDtk cut), Inkscape
  icons, LMMS music, Audacity clean, ffmpeg capture, PIL validator/packer only, oxipng PNG
  shrink, Git LFS large binaries. Pin tool versions; production artwork is direct 2D pixel art only;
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

