# Ops & legal-adjacent gaps (IP, contracts, budget, CI/CD, Git/LFS, backup, security)

Merged 2026-12-26, own wording, gaps only. **Not legal, tax, or
financial advice.** Agents prepare inventories, checklists, and
questions; a qualified lawyer/accountant in the relevant
jurisdiction decides anything binding. No building/publishing is
authorised by anything here.

## Contents

- [1. IP / trademark hygiene](#1-ip--trademark-hygiene)
- [2. Contracts & collaborators](#2-contracts--collaborators)
- [3. Budgeting](#3-budgeting)
- [4. CI/CD for Unity Android](#4-cicd-for-unity-android)
- [5. Git workflow & LFS](#5-git-workflow--lfs)
- [6. Backup & disaster recovery](#6-backup--disaster-recovery)
- [7. Security audit](#7-security-audit)

## 1. IP / trademark hygiene

- Keep one IP register: game title/logo/character names, what each
  is (trademark candidate, copyright work, trade secret), first-use
  date, where used, registration status/number if any, renewal
  dates. A register is evidence organisation, not protection.
- Before locking a public name/logo: clearance search (store
  listings, trademark databases for target markets, domain/social
  handles, same-genre games) and record date + results. Similar
  name in same class/market = flag for lawyer, not agent verdict.
  Renaming early is cheap; after launch it is not.
- Chain of title: every asset/code contribution has a recorded
  source + licence (existing THIRD_PARTY practice). Generated/AI
  assets: record tool, date, prompt/seed where practical, and the
  tool's terms at that date — terms change, and some tools grant
  no exclusivity. Never present AI output as registered/owned
  beyond what terms + law actually give.
- Copyright notices and licence files ship with the game; copyleft
  (GPL etc.) components are standalone tools or trigger their own
  ticket before linking/redistributing. Asset-store files stay out
  of public repos (existing rule).
- Fan content / takedowns / disputes: prepare facts and drafts,
  user + lawyer decide; agents never send legal threats, DMCA
  notices, or settlement replies on their own.

## 2. Contracts & collaborators

- No paid or credited collaborator work starts on a handshake:
  written agreement first covering scope/deliverables, pay +
  schedule, IP assignment or licence (which, exclusive or not,
  territory, duration), credit, confidentiality, revision limits,
  termination, and what happens to unfinished work. Payment alone
  does not reliably transfer copyright — that is the classic trap.
- Agent role: draft a term sheet / checklist of decisions and
  flag missing clauses; final contract text for real money or
  rights needs a lawyer, especially cross-border (governing law,
  tax withholding, moral rights vary).
- Keep signed copies + payment records with the IP register;
  record who may sign for the project (user only, unless stated).
- Open-source contributions inbound: accept only under the repo's
  stated licence/contribution terms; record contributor + date.

## 3. Budgeting

- Estimate ranges with stated assumptions, never fake precision:
  snapshot (concept/platform/milestone), assumptions, main cost
  drivers, missing buckets, rough range, cut options.
- Buckets: people/contractors, art/animation/VFX, audio, UI/UX,
  QA/devices, store/platform fees, legal/accounting, tools/
  subscriptions, marketing, contingency (state the %; 15–25% is a
  planning heuristic, not a promise).
- For agent-run projects the real currencies are plan/token
  allowance, wall-clock, and user review time: estimate before a
  big wave, report actuals after, and stop at the agreed cap.
  Free-only asset rule stays; any paid item is its own approval.
- Track burn against milestone, not calendar: cost per playable
  milestone + forecast to next gate; a budget overrun triggers
  scope cuts from the pre-agreed cut list, not silent overspend.
- Revenue/tax/pricing models are user decisions with professional
  advice; agents may model scenarios with labelled assumptions.

## 4. CI/CD for Unity Android

- Classify the lane before building the pipeline: branch gate
  (fast: compile + EditMode + lint, minutes), nightly/package
  candidate (Android package + PlayMode/headless + screenshots),
  release candidate (signed, approval-heavy, manual go). Android
  packaging on every branch is usually the slow mistake.
- Pin everything: Unity version (ProjectVersion.txt), packages,
  JDK/SDK/NDK, CI image/action versions (pin by tag/SHA, review
  updates as tickets). A build that only works on one laptop is
  unauditable; a build that floats versions is unreproducible.
- GameCI route (MIT actions) is the free default candidate:
  checkout with LFS, Library cache keyed on
  Assets/Packages/ProjectSettings hashes, unity-test-runner,
  unity-builder for Android. Cache is an optimisation, never
  correctness: cache-miss build must pass, and deleting cache is
  a diagnostic step with a named hypothesis, not a ritual.
- Secrets only in CI secret store: Unity licence/serial, Android
  keystore + passwords injected at runtime, never committed,
  never printed, masked in logs. Fork PRs get no secrets.
- Artifacts: name with version + commit + lane; monotonic
  versionCode from run number/commit count; retain release
  candidates + symbols/mapping for crash symbolication; expire
  branch artifacts. CI green ≠ device verdict — POCO gate stays.
- CI never publishes: store upload/release creation is a separate
  manual approval step (existing release gate), even if the
  pipeline could do it.

## 5. Git workflow & LFS

- Short-lived branches per ticket, one integrator, protected main
  when collaborators exist; commit messages cite ticket/stable ID.
  History rewrites (force-push, migrate, filter-repo) need explicit
  user go + backup branch first.
- Unity hygiene: .gitignore Library/Temp/Logs/UserSettings and
  generated projects; commit .meta files with their assets;
  text-serialise scenes/prefabs; one scene/prefab owner at a time
  to avoid unmergeable YAML conflicts.
- LFS for large binaries (source art, audio masters, video):
  track patterns in committed .gitattributes before adding files;
  verify with `git lfs ls-files` + status before commit; pointer
  files in a build mean checkout missed LFS (`lfs: true` in CI).
  Watch LFS storage/bandwidth quotas — they are a budget line.
- Large-file guard: warn >20 MB, block >50 MB non-LFS in review;
  secrets/keystores/store assets never enter history (removing
  them later is a rewrite + rotation, not a delete).
- Tags for releases; release branch only when a shipped version
  needs hotfixes while main moves on.

## 6. Backup & disaster recovery

- 3-2-1-1-0 scaled to a game project: 3 copies, 2 media/systems,
  1 offsite/off-account, 1 immutable or offline, 0 unverified
  restores. Git remote is one copy, not a backup strategy alone.
- Inventory what must survive: repo + LFS objects, design/canon
  docs, source art/audio masters, signing keystore (encrypted,
  separate from its password), store/listing metadata, IP/
  contract register, save-format migration notes. Losing the
  keystore can mean losing update rights — treat accordingly.
- RPO/RTO per class in plain numbers: how much work may be lost,
  how long restore may take. They choose cadence; vibes don't.
- Restore drill on a schedule and before releases: clone fresh,
  fetch LFS, open project, build or at least compile, check
  keystore/backup decrypts. A backup never restored is a hope.
  Record drill date + result; failed drill = blocker ticket.
- Retention ladder (daily/weekly/monthly) so late-discovered
  corruption still has a clean copy; encrypt offsite copies;
  prune with dry-run first. Restores never overwrite the only
  current copy without a fresh snapshot + user confirmation.

## 7. Security audit

- Deterministic scanners first, agent review second, user decides
  fixes. Report file/line/rule only — never print a secret value,
  not even partially, in reports, logs, or chat.
- Scope for a game repo: secrets in tree + history (gitleaks-style
  scan), dependency advisories (UPM packages, Gradle, npm/pip
  tooling), CI workflow permissions (least privilege, pinned
  actions, no secret exposure to forks), signing material,
  updater/download integrity (hash/signature verification),
  save-file parsing bounds, network endpoints + TLS, permissions
  requested by the Android manifest, third-party SDK data flows
  (feeds the privacy inventory in release-qa-merge.md).
- Severity by exploitability in context: live secret or unsigned
  update path = critical; theoretical issue in offline single-
  player code = note. Offline games still ship an attack surface
  via updates, saves, and links — audit those, skip web OWASP
  theatre that doesn't apply.
- Leaked secret response: rotate/revoke first, then purge history
  if needed; deleting the file alone fixes nothing.
- Audit cadence: before first public repo/release, after adding
  network/SDK/updater features, and periodically (gardener role).
  Findings become tickets; "no findings" states scope + tools +
  date, never a blanket "secure".
