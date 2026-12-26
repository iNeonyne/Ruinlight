# Eclipsia — Release Plumbing Plan (Phase 8)

> Status: plan + templates only. Nothing in this folder publishes, releases,
> tags, uploads, or edits game code / roadmap. Publishing still needs an
> explicit go from Neonyne for that specific release.
>
> Context assumed: public GitHub repo `iNeonyne/Eclipsia` (renamed
> from `iNeonyne/Ruinlight` on 2026-12-26; old URL redirects); demo
> `v0.1.0` release already exists and carried over through the rename; Unity Android build targeting POCO X6 Pro 5G
> (120 Hz combat tick target); Git + GitHub + Git LFS.
> Botobia updater lessons carried over: pack-first, delta patch next,
> full APK only with explicit consent, smallest download always,
> no APK in chat unless Neonyne asks, updater claims are unproven until
> the real in-game update path succeeds end-to-end on the phone.

Files in this folder:

| File | Purpose |
|---|---|
| `release-plumbing-plan.md` | This plan: versioning, decision logic, process, rollback, saves, verification. |
| `update-manifest.template.json` | Template the in-game updater / release tooling fills per release. Copy, fill, validate — never ship the template itself. |
| `release-qa-checklist.md` | Per-release QA gate. Copy per release (e.g. `qa-v0.2.0.md` outside this folder or in release notes) and tick with evidence. |

---

## 1. Principles (non-negotiable)

1. **Publish only on explicit go.** A built, tested, even draft release is
   not a published release. Draft → Neonyne says go for that version → publish.
   Silence, "looks good", or a previous go does not carry to the next version.
2. **Smallest download wins.** Order of preference: (a) no download /
   config-only, (b) content pack(s) only, (c) delta patch against the
   installed build, (d) full APK. Never auto-download the whole APK.
3. **Full APK only with explicit consent.** The updater must show size,
   reason a pack/patch is not possible, and wait for a tap. No silent
   fallback from a failed patch to a full APK download.
4. **No APK in chat unless Neonyne asks.** Releases go through GitHub
   from Muse's computer. Chat gets links, sizes, checksums, and verdicts.
5. **Same signing identity forever.** Android only accepts an upgrade APK
   signed with the same key as the installed one. Losing/changing the
   keystore = every player must uninstall (and risks their saves).
   Keystore + passwords live in Secure Vault / approved secret storage —
   never in git, LFS, release assets, chat, or this folder.
6. **Every claim proven on device.** "Updater fixed" means: old build on
   the POCO → in-game update → new build running, save intact, bytes
   downloaded actually small. Internal checks alone never mark a release ready.
7. **Public repo hygiene.** `iNeonyne/Eclipsia` is public: anything
   committed or attached to a release is world-readable forever (assume
   forks/caches). Secret + licence scan is a release gate, not a cleanup step.

## 2. Versioning

### 2.1 Scheme

- **Player-facing version:** `MAJOR.MINOR.PATCH` (SemVer-shaped, game-tuned):
  - `MAJOR` — 0 during demo/early development; 1.0.0 = first full release.
    After 1.0: breaking save/world changes that need migration or a wipe
    warning bump MAJOR.
  - `MINOR` — new content/features: chapter, area, enemy set, skill change,
    sanctuary, progression change. Demo is `0.1.0`; next content demo `0.2.0`.
  - `PATCH` — fixes/balance/art swaps with no new content: `0.1.1`.
  - Pre-release suffix when needed: `0.2.0-rc.1`, `0.2.0-beta.2`. A suffix
    build never replaces the stable channel pointer (see §2.3).
- **Git tag:** `v` + version exactly (`v0.1.0`, `v0.2.0-rc.1`). One tag per
  published build, pointing at the exact commit that was built. Never move
  or reuse a published tag; a bad build gets a new PATCH version.
- **Unity `bundleVersion`:** the player-facing version without the `v`
  (`0.2.0`). For rc/beta builds keep bundleVersion `0.2.0` and distinguish
  via versionCode + manifest `channel`/`buildId` (Android/Unity handle
  suffixes inconsistently in version comparison — do not rely on them).
- **Android `versionCode`:** strictly increasing integer, never reused,
  never decreased — Android refuses downgrades and same-code "upgrades"
  are unreliable. **Anchored monotonic sequence (actuals, recorded
  2026-12-26): `v0.1.0` = `1`, `v0.1.1` = `2`.** Formula:
  `versionCode = previous published versionCode + 1` for every subsequent
  published build — PATCH, MINOR, MAJOR, rc/beta, or respin each consume
  the next integer (so the next published build after v0.1.1 is `3`,
  whatever its version string). Never derive the code from
  MAJOR/MINOR/PATCH digits, never reuse a code (a pulled/bad build's code
  stays burned; fix-forward takes the next integer), and never improvise
  per release. Record the assigned code in the manifest
  (`versionCode` / `latestCode`) and the version file (§2.2) before
  building, and verify the built APK actually carries it (§8.4). The
  earlier digit-derived formula (`MAJOR*1000000 + …`) is superseded: the
  shipped builds anchored the sequence at 1/2, and monotonicity above the
  real anchor is what Android requires.
- **`buildId`:** `v<version>+<short-git-sha>` e.g. `v0.2.0+a1b2c3d`, shown
  on the title/debug screen and in every bug report. Version says *what*,
  buildId says *exactly which commit*.
- **Save schema version:** independent integer (§7), bumped only when the
  save format changes. Game version ≠ save version.
- **Content pack versions:** each pack carries its own version + hash (§4);
  a pack can update without a game version bump only if the manifest
  `manifestRevision` increases and the pack declares `minGameVersion`.

### 2.2 Where the version lives (single source of truth)

One checked-in version file in the game repo (path decided by implementer,
e.g. `Assets/Ruinlight/Version/version.json`) holding `version`,
`versionCode`, `saveSchemaVersion`, `channel`. Unity build script reads it
and stamps Player Settings; release tooling reads it to name artifacts and
fill the manifest; the game reads it at runtime for the update check.
Hand-editing Player Settings, tag, and manifest separately is how they
drift — generate, don't transcribe. This plan does not create that file;
it is a game-code ticket when authorised.

### 2.3 Channels

| Channel | Who gets it | GitHub form |
|---|---|---|
| `demo` | Neonyne + anyone with the link (current phase) | Normal release (demo v0.1.0 precedent) or pre-release if Neonyne prefers; pick one and stay consistent. |
| `beta` / `rc` | Neonyne's POCO first, opt-in only | GitHub **pre-release**, manifest channel `beta`; stable updater ignores it. |
| `stable` | Everyone, post-1.0 | Normal release; manifest channel `stable`. |

The updater only ever follows its own channel unless Neonyne explicitly
switches channel in settings. A beta build must be able to return to
stable via the next stable release with a higher versionCode — plan
versionCodes so stable-after-beta is always higher.

## 3. Pack / patch / full-APK decision logic

Decide per release, record the decision + reason in the manifest
(`updateStrategy`) and release notes. Evaluate top-down; first match wins.

| # | Condition | Strategy | Player download |
|---|---|---|---|
| 1 | Change is data/config/balance text only, and the installed build already supports remote config/pack override for it | **Config/pack-only** | KBs |
| 2 | Change is content (sprites, audio, scenes-as-packs, enemy/skill data) loadable by the installed code, no new code/shaders/plugins/permissions | **Content pack(s)** — only changed packs | Changed packs only |
| 3 | Code changed, but a binary delta from the *exact* installed APK (matching hash) to the new APK is generated and verified, and delta size ≤ ~40% of full APK | **Delta patch** | Delta only |
| 4 | Player is on an old/unknown/modified build with no delta path, delta too large/corrupt, signing/permission/engine change, or first install | **Full APK, explicit consent** | Whole APK, after tap showing size |

Hard rules:

- **Never** silently escalate 1→2→3→4. Each escalation that increases
  download size beyond what was shown needs fresh consent with the new size.
- Delta applies only against an exact source hash. Hash mismatch →
  stop, explain, offer full APK with consent. Never patch-and-pray.
- If a pack requires newer code, the pack declares `minGameVersion`;
  old builds ignore it and are offered the code update path instead.
- Mandatory vs optional: mark `mandatory: true` only for save-corrupting,
  security, or progression-blocking fixes. Mandatory still respects
  consent for a full APK — it blocks play *after* explaining, it does
  not download behind the player's back. (Demo phase: default optional.)
- Metered/roaming awareness: show size before any download > ~5 MB;
  allow "later" for optional updates; resume interrupted downloads
  (HTTP range) instead of restarting from zero.
- Verify before apply: SHA-256 of every downloaded file checked against
  the manifest before install/activation; mismatch → discard, retry once,
  then report — never activate unverified content.

## 4. Delta-ready steps (build the game so small updates stay possible)

These are requirements for future build tickets; this plan changes no code.

1. **Separate code from content.** Ship volatile content (sprites, audio,
   chapter data, balance tables) as Addressables / asset bundles ("packs")
   with stable group names per area/chapter (e.g. `pack_ch01`, `pack_audio_ui`),
   so a chapter fix re-downloads one pack, not the game. Core code + first
   sanctuary stay in the base APK so first launch works offline.
2. **Deterministic, reproducible builds.** Same commit + same Unity version
   → byte-stable bundles as far as Unity allows: pin Unity version in repo
   (`ProjectVersion.txt` committed), fixed bundle compression (LZ4 for
   patch-friendliness; LZMA shrinks downloads but wrecks delta locality —
   prefer LZ4 + delta), no timestamps/random GUIDs in shipped data,
   strip/keep symbol settings consistent between releases.
3. **Content hashing everywhere.** Every pack and the APK get SHA-256 in
   the manifest; pack identity is `name + version + hash`. Unchanged hash
   = never re-downloaded, even across game versions.
4. **Keep the previous APK.** Delta generation needs the exact previous
   release APK(s). Archive every published APK + manifest + checksums
   (GitHub release assets are the archive; also keep a local copy outside
   git). Support delta from at least the previous stable/demo version;
   older → full APK with consent.
5. **Delta tooling.** Generate binary deltas (e.g. `bsdiff`-family /
   Play-style archive patching) in release tooling, then *prove* each
   delta: apply it to a pristine copy of the source APK, hash the result,
   require equality with the target APK hash. Unproven delta = no delta.
   Note: APKs are zips — delta quality depends on stable entry order and
   compression; keep Unity/Android Gradle settings frozen between releases
   unless the change itself is the release.
6. **In-game updater state machine.** `idle → checking → update-available
   (size shown) → downloading (resumable, progress) → verifying (hash) →
   ready-to-apply → applying → done/failed-with-reason`. Persist state so
   killing the app mid-download resumes cleanly. Log every transition with
   buildId for bug reports. (Botobia lesson: test the *real* path, including
   interruption, not just the happy path.)
7. **Manifest hosting.** The updater fetches one small JSON manifest per
   channel from a stable URL. Options, in order of preference for now:
   (a) a `update-manifest.json` asset on the latest GitHub release of that
   channel, resolved via the GitHub API `releases/latest` (pre-releases
   excluded — matches channel semantics), or (b) a committed file on a
   dedicated branch / GitHub Pages. Decide in the updater ticket; either
   way the manifest is signed or hash-pinned if it ever points off-GitHub,
   cache-busted, and small (<50 KB). GitHub API rate limits and offline
   behaviour must degrade to "no update check", never block launch.
8. **APK size discipline.** Split by ABI if size grows (arm64-v8a primary
   for POCO X6 Pro 5G); do not ship x86/armeabi-v7a in the demo APK unless
   needed. Texture/audio compression settings reviewed per pack. Track APK
   + pack sizes in every release note so growth is visible.
9. **Git LFS discipline.** Large binaries (sprites, audio, models) in LFS
   with `.gitattributes` covering them; release APKs/packs are GitHub
   release assets, **never** committed to git/LFS history (they bloat every
   clone forever). Check `git lfs ls-files` and repo size at release time.

## 5. GitHub release process

Repo: `iNeonyne/Eclipsia` (public; old `iNeonyne/Ruinlight` URL redirects). One release per published build.

1. **Freeze.** Release branch or tag candidate from `main`; only fixes for
   this release after freeze. Record commit SHA.
2. **Bump + stamp.** Update the single version file (§2.2); build script
   stamps Unity Player Settings; commit as `release: vX.Y.Z` (only when a
   build ticket authorises code/repo changes — not from this plan).
3. **Build.** Clean Unity Android build (release config, correct keystore
   from Secure Vault, arm64), export APK + packs. Record Unity version,
   build machine, and build log location.
4. **Scan.** Secret scan + licence scan (§8) over repo diff, APK contents,
   and release assets. Any hit = stop.
5. **Verify on POCO.** Full QA checklist (`release-qa-checklist.md`),
   including upgrade-from-previous-version via the real updater path.
6. **Prepare artifacts.** Naming: `Eclipsia-v<version>-arm64.apk`,
   `pack_<name>-v<packVersion>.bundle` (or `.zip`), delta
   `Eclipsia-v<from>-to-v<to>.patch`, plus `update-manifest.json` and
   `SHA256SUMS.txt` covering every asset. Fill manifest from
   `update-manifest.template.json`; validate JSON (§8).
7. **Draft release.** Create GitHub release as **draft**, tag `vX.Y.Z`
   (pre-release flag per channel §2.3), attach assets, write notes:
   what's new, known issues, download sizes per strategy, save-compat
   statement, rollback note, checksums. Draft = invisible to players and
   to `releases/latest`.
8. **Explicit go.** Send Neonyne: version, sizes, QA verdict, draft link.
   Wait for explicit go for this version. No go = stays draft.
9. **Publish.** Publish the draft (this creates the tag if not pre-created).
   Immediately verify: release page assets downloadable, manifest URL
   resolves, `releases/latest` (stable/demo) points where intended,
   in-game check from the previous build sees the update with correct size.
10. **Post-publish watch.** Keep previous release + manifest reachable for
    rollback (§6). Log publish time, asset hashes, and who approved in the
    release notes or a release log. Announce only where Neonyne directs.

Release notes template (minimum): version + buildId, date, channel,
highlights, fixes, known issues, update sizes (pack/patch/full),
save compatibility (`saveSchemaVersion`, migration or wipe warning),
minimum Android version, SHA-256 list, rollback instructions pointer.

## 6. Rollback

Rollback is planned before publish, not improvised after a bad release.

- **Triggers:** crash-on-launch, save corruption, updater failure,
  progression blocker, wrong assets/signing. Any one → pull first, debug second.
- **Manifest rollback (fastest):** point the channel manifest back to the
  previous known-good version (increase `manifestRevision`, set
  `rollback: true`, target = previous version). New checks stop offering
  the bad build within one manifest fetch. This is why the manifest must
  be editable without a new game build.
- **GitHub rollback:** mark the bad release as pre-release (removes it from
  `releases/latest`) or delete the release (assets gone; tag can stay for
  forensics — deleting a tag does not unpublish downloaded APKs). Prefer
  pre-release + a note "pulled, use vX.Y.(Z-1)" over silent deletion, so
  anyone who downloaded it understands. Never reuse its version number.
- **Player already updated:** Android will not install a lower versionCode
  over a higher one. Recovery = ship a **new PATCH version** (higher
  versionCode) containing the previous good code/content, or instruct
  uninstall + reinstall previous APK (warn: saves may be lost unless
  backed up/exported). The fix-forward PATCH is the default; uninstall is
  last resort. This is the strongest argument for POCO upgrade testing
  before publish.
- **Pack rollback:** packs are hash-addressed; repoint manifest pack entries
  to previous hashes. Keep previous packs attached to their release so the
  URLs stay alive.
- **Save rollback:** if the bad build migrated saves (§7), the fix-forward
  build must read both schema versions. Pre-migration backup (§7) is the
  player's way back.
- **Comms:** one clear note in the release + wherever Neonyne directs:
  what happened, who is affected, what to do, fixed version ETA if known.
  No silent swaps of assets under the same version — hashes would mismatch
  the manifest and trust.

## 7. Save migration

- **Schema versioning:** every save file embeds `saveSchemaVersion`
  (integer, starts 1) + game version + buildId that wrote it.
- **Forward migration only, stepwise:** migrators `v1→v2`, `v2→v3`, …;
  loading an old save runs the chain in order. Never skip, never mutate
  the original until the migrated save validates.
- **Backup before migrate:** copy pre-migration save to
  `save_backup_pre-v<schema>_<timestamp>` (keep at least the latest);
  migrate a copy; on failure, restore backup and report — never leave a
  half-migrated save as the only copy.
- **Downgrade honesty:** a build refuses (politely, with explanation) a
  save with a *newer* schema than it understands, instead of corrupting it.
  This matters during rollback (§6).
- **Atomic writes:** write to temp file, fsync/rename over the save;
  keep one rolling `.bak` of the last good save. Death returns to last
  sanctuary (canon) — autosave points must survive process kill mid-write.
- **Compatibility statement per release:** manifest `saveCompatibility`
  declares `schemaVersion`, `migratesFrom` (list/range), `wipeRequired`
  (bool). `wipeRequired: true` needs explicit Neonyne go and a bold
  warning in release notes + in-game before update. Default: never wipe.
- **Test fixtures:** keep golden save files per schema version (from real
  POCO play) in the repo (small, no personal data) and load each in QA
  for every release that touches saves. Migration code without a fixture
  test does not ship.
- **Cloud/export (future):** if save export/import is added, exported file
  carries schema version + checksum; import validates before replacing.

## 8. Verification (release gates)

All gates pass, with evidence recorded in the QA checklist, before asking
for publish go:

1. **Secret scan:** scan repo diff + full tree + APK/pack contents for
   keystores (`.keystore`, `.jks`), passwords, tokens, API keys, `.env`,
   private keys. Tools: `gitleaks`/`trufflehog`-style scan or equivalent;
   manual grep for known secret names. Public repo = zero tolerance.
   Confirm `.gitignore` covers keystore, `Library/`, build output, local
   config; LFS pointers contain no secrets.
2. **Licence scan:** every third-party asset/library in the build listed
   with licence; free assets only, CC0 only if it fits the theme and is
   reworked (per Neonyne's art rule); Unity/package licences compatible
   with a public repo + free demo; attribution file shipped in-game/repo
   if any licence requires it. Unknown licence = remove or replace.
3. **Manifest validation:** `update-manifest.json` parses as JSON, matches
   the template's required fields, hashes match the actual asset files
   (`sha256sum -c SHA256SUMS.txt`), sizes match, URLs resolve, version /
   versionCode / channel agree with the tag and version file.
4. **Build verification:** APK signed with the expected certificate
   (`apksigner verify --print-certs`), package id unchanged, versionCode
   greater than previous release, min/target SDK as intended, arm64
   present, no debug flags, no development build watermark.
5. **Device verification (POCO X6 Pro 5G):** clean install, upgrade install
   over previous version, in-game updater end-to-end per strategy offered
   (pack / patch / full-with-consent), interrupted download resume,
   offline launch, save load + migration fixtures, core combat loop at
   target tick, sanctuary respawn. Record Android version + buildId tested.
6. **Delta verification (if offered):** patch applied to pristine source
   APK reproduces target hash exactly (§4.5); in-game patch path tested
   on device, not only on desktop.
7. **Rollback readiness:** previous release assets still downloadable,
   previous manifest values recorded, fix-forward PATCH path understood
   (§6). A release without a rollback path does not publish.
8. **Notes + sizes:** release notes complete (§5), download sizes in notes
   = manifest sizes = actual asset sizes.

## 9. Roles / flow summary

`freeze → bump → build → scan → POCO QA → draft release → explicit go →
publish → verify live → watch`. Implementer builds, reviewer checks diff +
scans, playtester/QA runs the checklist on device, Neonyne gives publish go.
No step is skipped because "it's only a demo" — demo v0.1.0 is public, and
the updater habits formed now are the ones that protect 1.0 players.

## 10. Open decisions (for Neonyne / future tickets, not decided here)

- Manifest hosting: GitHub `releases/latest` asset vs branch/Pages (§4.7).
- Demo channel form: normal release vs pre-release (§2.3).
- Delta tool choice and whether demo phase needs delta at all, or
  pack-first + consented full APK suffices until APK size grows.
- Version-file path and build-script ownership (§2.2).
- Whether/when save export/import ships (§7).
- Signing keystore custody + backup location in Secure Vault (confirm
  exists before next release; never record values in repo/docs).
