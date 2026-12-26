# Eclipsia Chapter 1 — Release Readiness Checklist

Prepared 2026-12-26 by RELEASE team (prep only). **No publish / APK
send without Neonyne's explicit go per channel+version.** GitHub
source auto-upload to `iNeonyne/Eclipsia` is authorised backup sync
(gitleaks first), not a release.

## Verified state (2026-12-26 ~13:40 Asia/Damascus)

| Item | State |
|---|---|
| Unity | 6000.3.31f1, Personal licence assigned, CLI signed in |
| Package id | `com.eclipsia.game` (override on) — needs Neonyne confirm before any store/public release; changing later breaks updates |
| Version | bundleVersion 0.1.0, AndroidBundleVersionCode 1 |
| SDK | minSdk 26, targetSdk 36 |
| Arch / backend | ARM64 only (`AndroidTargetArchitectures: 2`); proof APK contains `libil2cpp.so` arm64 — IL2CPP effective, though `scriptingBackend: {}` (implicit default; pin explicitly before release) |
| Signing | **No custom keystore** (`androidUseCustomKeystore: 0`, keystore/alias empty, no `.keystore`/`.jks` in project). Builds use Unity debug key — fine for local/POCO test, **not shippable/updatable as a release**. Release keystore creation + backup is a Neonyne-gated decision (password via Secure Vault, never chat/repo) |
| Scenes in build | Only `Assets/Scenes/GreyboxGate1A.unity` enabled |
| Icons | Android icon slots present but textures empty — default icon would ship |
| Custom AndroidManifest | None; no `.aar` in Assets. DebugConsole AAR comes via UPM package (dev-only, see below) |
| Last APK | `Builds/ticketc-proof/Eclipsia-0.1.0-ticketc-proof.apk` 26 MB, 2026-12-26 07:39 — **stale**, predates today's integration; packaging proof only, not a release candidate |
| Secret audit | gitleaks 8.30.1, all clean (no leaks): `eclipsia-upload` 24.7 MB; project `Assets` 30.7 MB (files >2 MB skipped via `--max-target-megabytes 2` — full scan times out on binaries), `ProjectSettings`, `Packages`, `Docs`. `.gitignore` covers `*.apk/*.aab/*.keystore/*.unitypackage`, `AssetStorePackages/`, `Assets/ThirdParty/AssetStore/`, Library/Builds/Logs/UserSettings |
| GitHub sync | `~/workspace/eclipsia-upload` = staging clone of `iNeonyne/Eclipsia`, clean tree, HEAD `661a253` (2026-12-26 10:33 UTC) = origin/main at last check. Live project `~/workspace/Eclipsia` has **no .git** — sync is snapshot-copy into eclipsia-upload; ~414 files in `Assets`/`Docs` changed after 10:33 UTC (parallel teams), so GitHub is behind the live project until the next hourly/milestone snapshot (gitleaks first) |
| Third-party | EditorAttributes + In-game Debug Console imported via pinned GitHub UPM (see `../THIRD_PARTY.md`). Debug Console is dev-only: remove/disable package + never in shipped scene for release (verified: no DebugConsole reference in scenes/prefabs) |

## Asset Store downloads — BLOCKED (8 of 10)

In My Assets, not downloaded: Simple Outline Shader 2D, Timbeaux's
2D Fantasy SFX, Music For Your RPG, Free Epic Fantasy Music Pack,
Pixel Art Top Down – Basic (Cainos), Pixel UI Kit – Free, Dev Notes,
Sprite FX Free. No `.unitypackage` exists anywhere on disk;
`AssetStorePackages/` is empty, so `Tools/import-asset-store-packages.sh`
exits with its "download first" message.

Headless route attempted 2026-12-26: Unity CLI `assets` only
inspect/export/imports local files — no My Assets download. The
`assetlibrary` CLI plugin (Asset Store search/download via Unity
sign-in) exists but install **fails pending acceptance of the Asset
Store Terms/EULA (2024-12-04)** via `--accept-eula`. Accepting legal
terms is Neonyne's call — not done. Once accepted (or packages are
downloaded via Package Manager > My Assets in a GUI Editor), run the
import script; Cainos stays skipped (project-settings risk,
empty-project import first) and Simple Outline needs Built-in RP
compatibility check on 6000.3.31f1 before use.

## Gate checklist before any Chapter 1 release candidate

- [ ] Neonyne explicit go (publish/APK, per channel+version)
- [ ] Gate 1A passed + Chapter 1 scope frozen (parked/removed absent, not hidden)
- [ ] Package id `com.eclipsia.game` confirmed final
- [ ] Release keystore created, backed up, passwords in Secure Vault; `androidUseCustomKeystore` on; signing verified on the actual APK/AAB
- [ ] Version bump policy: bundleVersion + versionCode incremented from 0.1.0/1
- [ ] Scripting backend pinned IL2CPP explicitly; ARM64 (add ARMv7 only if device reach requires)
- [ ] App icon + splash set (currently empty)
- [ ] Debug Console package removed/disabled for release; EditorAttributes editor-only confirmed
- [ ] Asset Store imports (if any used) licence-checked, raw files gitignored, credits recorded in THIRD_PARTY
- [ ] Fresh packaging proof on frozen tree (throwaway build after any package/Gradle/signing change); record commit/dirty-state built from
- [ ] POCO X6 Pro device verdict: install, FPS/thermal, touch — emulator/headless is not a verdict
- [ ] gitleaks clean on exact tree being pushed/released; no store-bought raw files in public repo
- [ ] Changelog/release notes + Docs Space updated; GitHub snapshot synced
- [ ] Updater two-version test with measured download bytes (only if updater is in scope for the release)
