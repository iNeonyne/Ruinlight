# Unity Android Game Builds

## Contents

- [Lock the scope before building](#lock-the-scope-before-building)
- [Run parallel agents without collisions](#run-parallel-agents-without-collisions)
- [Prove Android packaging early, then freeze the build](#prove-android-packaging-early-then-freeze-the-build)
- [Review before the build, not after the user tests](#review-before-the-build-not-after-the-user-tests)
- [Prove the updater with a real two-version test](#prove-the-updater-with-a-real-two-version-test)
- [Keep progress reporting truthful](#keep-progress-reporting-truthful)
- [Present the finished build](#present-the-finished-build)
- [Available connectors](#available-connectors)
- [Alternatives for better results](#alternatives-for-better-results)
- [Reference](#reference)

## Lock the scope before building

- Write a short build checklist from the user's latest direction before any agent starts, covering what is in, what was removed, and what is parked for later.

- Check removed screens, modes and features are absent from the build, not merely hidden behind a menu or left reachable.

- Treat brainstorming as design work only, and start or resume building only on a clear go-ahead for that scope.

- Show a concept picture before modelling a new area or asset set when the look is still being decided, and check the result for strong contrast between neighbouring elements rather than one dominant colour washing everything together.

- Label every image and build you show with what it actually is, such as concept, mock scene, contact sheet or in-game screenshot, placeholder or production art, and local or published build with its version. Never let a mock or placeholder read as the game itself.

- Check a cast or asset set as one style family before calling it done or integrating it, with all characters side by side at the same scale. Compare proportions, pixel density, outline, face language, palette and light direction, and view the sheet on white, light, dark and in-scene backgrounds so pale art does not vanish on light screens.

## Run parallel agents without collisions

- Give each parallel agent disjoint files or folders to own, and name one integrator who merges, compiles and resolves conflicts.

- Fix shared contracts before fanning out, including scene and screen list, UI layer order, save format, asset naming and the update manifest shape.

- Brief every agent with the same scope checklist, the parts that are parked, and the checks its piece must pass before it reports done.

- Read each agent's report against the actual files and logs before relaying it, since a finished report proves a step ran, not that the game matches the scope.

## Prove Android packaging early, then freeze the build

- Package a throwaway Android build at the start of a milestone and again after any engine, package, Gradle, signing or import-setting change. Do not wait until integration, art and autotests are finished to discover that packaging cannot resolve its plugins or dependencies.

- Run that smoke build as the same user and environment, with the same init scripts, caches and network route, as the final build. A packaging path that works under one account or with a warm cache proves nothing about the route the release build will take, so prefer resolving from the local cache or vendored dependencies when the network is unreliable.

- Treat a clean compile, a passing autotest and a desktop or Linux build as evidence about game code only. None of them proves an Android package can be produced, so never describe a demo as close or ready while Android packaging is still unproven or blocked, and surface a packaging blocker as soon as it appears rather than after the rest of the work.

- Freeze the project while packaging, screenshotting and autotesting a build, so no agent edits the same project underneath it. Record the commit or dirty-state the package was built from, and if anything changed during the build, label that package stale and rebuild instead of presenting it as current.

- After a stopped or interrupted fix pass, audit its partial edits before resuming. Untested half-applied changes are the starting state to verify, not a clean tree to build on blindly.

## Review before the build, not after the user tests

- Compile first and fix every error and new warning before the final packaging run, then run a separate review pass over the changed code looking for null paths, wrong layer order and controls that move opposite to their input.

- Render or screenshot every screen at the target phone aspect and orientation, and check menus fully cover what sits behind them, text stays inside its panel, and nothing important sits under another element.

- Walk the main loop once in the built game or the closest runnable form, covering start screen, first interaction, saving, and returning to the main screen.

## Prove the updater with a real two-version test

- Test updates from the previous shipped version to the new one through the same in-game path the user will tap, never only by checking that a manifest file loads.

- Measure and report the actual bytes the update downloads, and treat a full package download as a failure whenever a smaller pack update was promised for that change.

- Keep code changes and content changes separate in the release plan, so a content-only update can ship as a small pack while a code change is honestly labelled as needing a new package.

- Verify the downloaded pack against its published hash before applying it, and make an interrupted download retry or resume cleanly instead of leaving a half-applied update.

- Publish through the route the user chose for releases, upload from this machine rather than the user's phone, and fetch the exact manifest and pack addresses the game will use before announcing the version.

## Keep progress reporting truthful

- Feed any live progress page or widget from one status source, and check the build name, version, stage and detail agree with each other before pointing the user at it.

- Stamp every status update with its time and surface a stale warning when updates stop, instead of leaving an old percentage looking live.

- Mark a build done only when the finished package exists and its size and version have been read back from the file itself.

- Answer time and cost questions with the scope they actually asked about, separating agent working time, machine build time and plan usage, and label every estimate as an estimate.

## Present the finished build

- Lead with the version, what changed against the latest scope checklist, and where the user gets it.

- State the update download size the two-version test measured, which checks ran on a real device, which ran headless, and anything still untested or known broken, instead of calling a build verified on compile success alone.

- Name what was deliberately left out because it is parked, so an absent feature reads as a decision rather than an oversight.

## Installed app gates (Eclipsia, 2026-12-26)

Versions/paths/licences: `~/workspace/tools/APPS.md`. `gitleaks` secret
audit before every GitHub push (auto-upload authorised; publish/APK still
explicit go; findings never printed with values). `scrcpy` (+bundled adb)
mirrors/records the POCO for playtest evidence — recording runs stay
separate from FPS/thermal verdict runs because capture perturbs both.
`astcenc` encodes/QAs ASTC for non-pixel textures only; pixel sprites stay
uncompressed at 48 PPU unless a ticket proves otherwise on device.
`spright` is QA/web atlas packing only; Unity SpriteAtlas is in-engine.
`inklecate` compile-gates Ink before import; `jsfxr` makes deterministic
SFX (seed recorded); `uv`/`uvx` runs agent Python build/QA scripts.

## Available connectors

- Use `muse.connector_search` to find other connectors and `muse.skill_search` to find related skills.

- If nothing here fits, look on the web for a maintained API or MCP server and set it up with [Custom Connectors and MCPs](/opt/muse/skills/custom-connector-setup/SKILL.md), or build a custom connector.

## Alternatives for better results

- Ship a smaller prototype that proves controls and performance before building the full feature set, when the open question is feel rather than content.

- Reuse free under-the-hood systems such as joysticks and inventory while the design is moving, and replace them only when they limit the game.

- Check any free or CC0 asset against the agreed art direction and licence before importing it, and recolour or rework it so it belongs in the game instead of looking pasted in.

- Preview models with low-sample renders first and spend full render time only on the version the user has approved.

## Reference

- This skill has no detail files. Related skills are `game_making_workflow` for tickets, roles and milestone gates, and any project-specific skill for that game's canon, specs and budgets. Open a related skill with `muse.read` when a ticket needs its method.
