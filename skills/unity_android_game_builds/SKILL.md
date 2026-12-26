# Unity Android Game Builds

## Contract

- **Purpose:** Unity Android packaging, performance proof, device testing, release engineering.
- **Activation:** APK/Gradle/signing/licence/IL2CPP/updater/demo ready. Routing: `../SKILL_ROUTING.md`.
- **Required inputs:** frozen scope, build profile.
- **Procedure:** packaging proof early, freeze, device test, truthful report.
- **Constraints:** no publish/APK send without explicit go; secrets never in repo/logs.
- **Expected outputs:** verified build state, FPS/thermal evidence.
- **References (load selectively):** `../eclipsia_game_dev/performance-and-packages.md`, `../eclipsia_game_dev/unity-6000.3-notes.md`.

## Contents

## Fast route

Index: `~/workspace/custom-skills/INDEX.md`. Gradle/licence/signing/APK → this file. Tickets/gates → `game_making_workflow`. Eclipsia budgets/packages → `eclipsia_game_dev` `../eclipsia_game_dev/performance-and-packages.md`. Map/camera → `level_design`.

- [Lock the scope before building](#lock-the-scope-before-building)
- [Run parallel agents without collisions](#run-parallel-agents-without-collisions)
- [Prove Android packaging early, then freeze the build](#prove-android-packaging-early-then-freeze-the-build)
- [Review before the build, not after the user tests](#review-before-the-build-not-after-the-user-tests)
- [Prove the updater with a real two-version test](#prove-the-updater-with-a-real-two-version-test)
- [Keep progress reporting truthful](#keep-progress-reporting-truthful)
- [Present the finished build](#present-the-finished-build)
- [Alternatives for better results](#alternatives-for-better-results)
- [Reference](#reference)

## Lock the scope before building

- Write a short build checklist from the user's latest direction before any agent starts, covering what is in, what was removed, and what is parked for later.

- Check removed screens, modes and features are absent from the build, not merely hidden behind a menu or left reachable.

- Treat brainstorming as design work only, and start or resume building only on a clear go-ahead for that scope.

- Label every image and build you show with what it actually is, such as concept, mock scene, contact sheet or in-game screenshot, placeholder or production art, and local or published build with its version. Never let a mock or placeholder read as the game itself.

## Run parallel agents without collisions

Tickets/roles/integrator method owned by `game_making_workflow` SKILL.md (§3–§5). Build delta only: fix shared contracts before fan-out (scene/screen list, UI layer order, save format, asset naming, update manifest shape), brief every agent with the same scope checklist + parked list, and check reports against actual files/logs before relaying.

## Prove Android packaging early, then freeze the build

- Package a throwaway Android build at the start of a milestone and again after any engine, package, Gradle, signing or import-setting change. Do not wait until integration, art and autotests are finished to discover that packaging cannot resolve its plugins or dependencies.

- Run that smoke build as the same user and environment, with the same init scripts, caches and network route, as the final build. A packaging path that works under one account or with a warm cache proves nothing about the route the release build will take, so prefer resolving from the local cache or vendored dependencies when the network is unreliable.

- Treat a clean compile, a passing autotest and a desktop or Linux build as evidence about game code only. None of them proves an Android package can be produced, so never describe a demo as close or ready while Android packaging is still unproven or blocked, and surface a packaging blocker as soon as it appears rather than after the rest of the work.

- Freeze the project while packaging, screenshotting and autotesting a build, so no agent edits the same project underneath it. Record the commit or dirty-state the package was built from, and if anything changed during the build, label that package stale and rebuild instead of presenting it as current.

- After a stopped or interrupted fix pass, audit its partial edits before resuming. Untested half-applied changes are the starting state to verify, not a clean tree to build on blindly.

## Review before the build, not after the user tests

Review/QA method owned by `game_making_workflow` SKILL.md (§5, QA routing). Build delta only: compile clean (errors + new warnings) before final packaging, screenshot every screen at target aspect/orientation, walk main loop once in built game (start → interact → save → return).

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

Release gate owned by `game_making_workflow` SKILL.md (§8). Build delta only: lead version + scope-checklist changes + where user gets it; state measured update bytes, device vs headless checks, untested/known-broken, and parked omissions — never "verified" on compile alone.

## Installed app gates (Eclipsia, 2026-12-26)

Canonical routing: eclipsia_game_dev
`../eclipsia_game_dev/device-evidence-and-property-testing-merge.md` §3; versions/paths/
licences in `~/workspace/tools/APPS.md`. Build-relevant here:
`gitleaks` before every GitHub push (auto-upload authorised;
publish/APK still explicit go; findings never printed with values),
`scrcpy` POCO recording separate from FPS/thermal verdict runs,
`astcenc` non-pixel ASTC only, `spright` QA/web atlases only.

## Procedure routing (detail lives with owners)

- Gradle/JDK/NDK/licence/signing/keystore/thermal budgets: `../eclipsia_game_dev/performance-and-packages.md` + `../eclipsia_game_dev/unity-6000.3-notes.md` (open before build tickets; this skill owns packaging proof, freeze, updater test, presentation).
- Device evidence/app gates: `../eclipsia_game_dev/device-evidence-and-property-testing-merge.md`.
- Release gate/tickets/review: `../game_making_workflow/SKILL.md` §5/§8.

## Alternatives for better results

- Ship a smaller prototype that proves controls and performance before building the full feature set, when the open question is feel rather than content.

- Reuse free under-the-hood systems such as joysticks and inventory while the design is moving, and replace them only when they limit the game.

- Check any free or CC0 asset against the agreed art direction and licence before importing it, and recolour or rework it so it belongs in the game instead of looking pasted in.

- Preview models with low-sample renders first and spend full render time only on the version the user has approved.

## Reference

- This skill has no detail files yet (gap: no THIRD_PARTY.md/templates; procedure detail routes to eclipsia_game_dev references above). Connector/skill discovery boilerplate: see `../game_making_workflow/SKILL.md`. Related skills are `game_making_workflow` for tickets, roles and milestone gates, and any project-specific skill for that game's canon, specs and budgets. Open a related skill with `muse.read` when a ticket needs its method.
