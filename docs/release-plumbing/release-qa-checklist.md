# Eclipsia — Release QA Checklist

> Copy per release, fill with evidence (links, hashes, sizes, device build),
> and attach/link it in the draft release. A tick without evidence is not a
> tick. No publish without Neonyne's explicit go for this version.
> Plan reference: `release-plumbing-plan.md`. Manifest reference:
> `update-manifest.template.json`.

## Release identity

- [ ] Version: `v____`  Channel: `demo / beta / stable`  BuildId: `v____+____`
- [ ] Git commit SHA: `____`  Tag: `v____` (not moved/reused)
- [ ] Unity version: `____`  Android versionCode: `____` (> previous: `____`)
- [ ] Package id unchanged: `____`  Min/target SDK: `____ / ____`  ABI: arm64-v8a
- [ ] Previous published version (upgrade + delta source): `v____`
- [ ] Tester / device: POCO X6 Pro 5G, Android `____`  Date (Asia/Damascus): `____`

## Strategy decision (plan §3)

- [ ] Strategy chosen: `config-only / pack-only / delta patch / full APK`
- [ ] Reason recorded in manifest `updateStrategyReason` + release notes
- [ ] Download size player will see: `____ MB` (pack/patch) / `____ MB` (full APK)
- [ ] If full APK: explicit-consent prompt shows size + reason; no silent fallback
- [ ] Mandatory? `no / yes because ____` (default no; consent still required)

## Scans (plan §8.1–8.2) — public repo `iNeonyne/Eclipsia` (old Ruinlight URL redirects)

- [ ] Secret scan run over repo diff + tree + APK/pack contents; result: `clean / ____`
- [ ] No keystore / `.jks` / passwords / tokens / `.env` / private keys in git, LFS, or assets
- [ ] `.gitignore` covers keystore, `Library/`, build output, local config
- [ ] Licence scan: every third-party asset/library listed with licence; free/CC0-fit rule honoured
- [ ] Attribution file updated if any licence requires it; unknown-licence items: `none / ____`
- [ ] `git lfs ls-files` reviewed; no APK/pack binaries committed to git/LFS history

## Artifacts + manifest (plan §5, §8.3–8.4)

- [ ] Artifact names: `Eclipsia-v____-arm64.apk`, packs `pack_*-v____.bundle`, patch if any
- [ ] `SHA256SUMS.txt` generated; `sha256sum -c` passes on the exact upload files
- [ ] `update-manifest.json` filled from template (no `REPLACE_ME` left), JSON validates
- [ ] Manifest version / versionCode / channel / tag / buildId agree with version file + APK
- [ ] Manifest hashes + sizes match actual assets; all URLs resolve (draft assets checked pre-publish)
- [ ] APK signing cert verified (`apksigner verify --print-certs`) = expected cert, same as previous release
- [ ] Release (not development) build; no debug flags/watermark; APK + pack sizes recorded: `____`

## Device QA — POCO X6 Pro 5G (plan §8.5)

- [ ] Clean install: launches, title shows correct version/buildId, first sanctuary reachable, works offline
- [ ] Core loop smoke: move/dash, melee crystal shards, 3 skills + ultimate, soft auto-aim, enemy fight, death → last sanctuary
- [ ] Performance sanity: combat tick / frame rate acceptable on device; no new hitching vs previous version
- [ ] Upgrade install over previous version (`v____` → this): installs without uninstall, save intact
- [ ] In-game updater end-to-end from previous build via the offered strategy; bytes downloaded: `____` (actually small)
- [ ] Consent flow: size shown before download; "later" works (optional); no auto full-APK download
- [ ] Interrupted download (kill app / toggle network mid-download) resumes or restarts cleanly, no corrupt state
- [ ] Hash verification: tampered/corrupt download is rejected, not activated (test once per updater change)
- [ ] Offline / no-network launch: game starts, update check fails gracefully, no blocking error
- [ ] Delta only (if offered): patch applied to pristine source APK reproduces target SHA-256 exactly; on-device patch path tested
- [ ] Pack only (if offered): unchanged packs not re-downloaded; changed pack activates; old build ignores pack needing newer code

## Save migration (plan §7)

- [ ] Manifest `saveCompatibility` filled: schema `____`, migrates from `____`, wipeRequired `false / true (Neonyne go: ____)`
- [ ] Golden save fixtures for each supported schema load + migrate correctly
- [ ] Pre-migration backup created; simulated migration failure restores backup
- [ ] Newer-schema save refused politely by older build (rollback safety), not corrupted
- [ ] Save survives process kill during autosave (atomic write / `.bak` intact)

## Draft → go → publish (plan §5)

- [ ] GitHub release created as **draft** on `iNeonyne/Eclipsia`; pre-release flag correct for channel
- [ ] Release notes complete: highlights, fixes, known issues, sizes per strategy, save compat, min Android, SHA-256 list, rollback pointer
- [ ] Sent to Neonyne: version, sizes, QA verdict, draft link — date/time: `____`
- [ ] **Explicit go received for this version** — quote/time: `____` (no go = stays draft; no APK in chat unless asked)
- [ ] Published; release page assets download correctly; manifest URL resolves
- [ ] `releases/latest` points at intended release (stable/demo); beta stays pre-release
- [ ] Previous build's in-game check sees the update with correct size/strategy
- [ ] Previous release + packs still downloadable (rollback path alive)

## Rollback readiness (plan §6)

- [ ] Previous known-good version + manifest values recorded: `v____`
- [ ] Manifest rollback steps known (repoint + bump `manifestRevision` + `rollback: true`)
- [ ] Fix-forward PATCH plan understood (higher versionCode; Android blocks downgrade install)
- [ ] Pulled-release comms draft ready if needed (what/who/what-to-do)

## Verdict

- [ ] **READY TO ASK FOR GO** / **NOT READY because:** `____`
- Evidence links (build log, scan output, screenshots/video, checksums): `____`
