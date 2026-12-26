# Final tech gap audit (2026-12-26) — domain C residuals only

Own wording, gaps only. Already covered and **not** repeated: 120 FPS /
60 Hz budgets, thermal ladder/gate, pooling, atlases/ASTC/pixel
whitelist, Built-in sprite shaders/VFX timing, telemetry/crash/cloud
save/achievements/gamepad (`batch1-tech-merge.md`), architecture/debug/
refactor/Update tax (`coding-skills-merge.md`), Unity 6000.3 C#/input/
physics/Tilemap/BuildReport (`unity-6000.3-notes.md`), streaming cells
(`level_design`), CI/Git/LFS/backup/security-audit scope
(`game_making_workflow/ops-legal-merge.md`), memory snapshot pairs
(`release-qa-merge.md`), save atomicity/migration/tamper
(`ui-systems-specs.md`), packaging/updater proof
(`unity_android_game_builds`). Building stays stopped; nothing here
authorises a build, package, SDK or migration.

Sources/licences for this file (parent to fold into `THIRD_PARTY.md`;
this audit was told not to edit it): SkillMD bbjson
`component-exposure` (frontmatter declares Apache-2.0, commit
491342abe6, safety PASS; executes-scripts flag — no scripts used);
SkillMD claude-dev-suite `unity-editor-tooling` (commit 6e693aed55)
and glitchless-gg `unity-performance` (commit 2aa4023fd7) — skill
licences unverified, generic ideas only, no text/code copied, their
install/MCP/URP/product routes rejected. Unity 6000.3 docs and Android
Developers blog (Dec 2026 Vulkan post) facts only. No upstream
installers, routers or scripts.

## 1. Graphics API: an explicit Vulkan/GLES decision (was unrecorded)

No existing file names the Android graphics API order — at 8.33 ms
that is a load-bearing omission, not a default to inherit silently.

- Decide and record in the build checklist: Vulkan first with
  OpenGL ES 3 fallback is the current Android/Unity guidance
  (lower driver overhead, steadier pacing); Auto Graphics API off so
  the order is ours, not a template's. Verify what the pinned
  6000.3.31f1 project actually ships today before claiming either.
- Both APIs compiled = larger build + shader variants for each;
  budget it in build-size discipline, and warm variants/PSOs per API
  (existing cold-start rule) — a GLES-warmed build proves nothing
  about first-cast hitch on Vulkan, and vice versa.
- Driver quality varies by GPU/vendor: Unity already applies
  Vulkan allow/deny rules; Google's vkQuality plugin (checks device/
  GPU/driver before Unity starts, forces GLES on Android ≤9 or no
  Vulkan 1.1) is a **candidate ticket only** — native plugin, launch
  path change and licence/maintenance check need Neonyne's go.
  Never adopt it as a drive-by "optimisation".
- Acceptance: POCO soak route run on the API the POCO actually
  selects (log `SystemInfo.graphicsDeviceType` in diagnostics),
  plus one forced-GLES run; frame p95, missed-refresh count and
  first-ultimate hitch compared. A device that silently fell back
  is reported as GLES evidence, not Vulkan evidence.
- Built-in RP horizon: Unity now documents Built-in RP as deprecated
  but supported (bug fixes/maintenance) through the Unity 6.7 LTS
  lifecycle. That changes nothing today — Eclipsia stays Built-in,
  no URP migration without Neonyne — but record the consequence:
  the editor pin (6000.3) and the pipeline share an end-of-life
  window, so any future editor upgrade past 6.7 LTS is automatically
  a pipeline-migration ticket, priced as such, never a patch bump.
  Until then, prefer new tech that is pipeline-neutral (data,
  sim, Addressables, input) over new Built-in-only dependencies.

## 2. Target API 36 behaviour changes (only the date was recorded)

`performance-and-packages.md` records "target API 36 from
2026-08-31 if Play is chosen". The behaviour changes that arrive
with it were not recorded; each can break a working game silently:

- **Edge-to-edge is mandatory** (opt-out removed at API 36):
  content draws behind status/navigation bars. Safe-area anchors
  already exist in UI specs; the gap is proof — every screen
  checked in landscape with cutout + gesture bar, including
  dialogue, pause and save-slot screens, not just HUD.
- **Predictive back on by default**: `onBackPressed` is not called
  and `KEYCODE_BACK` is not dispatched to apps targeting API 36 on
  Android 16. Eclipsia's "Android Back always escapes menus" rule
  (batch1 gamepad section) must be re-proven through the Input
  System path on an Android 16 device/emulator; if Back stops
  arriving, that is this change, not a binding bug. The manifest
  opt-out (`enableOnBackInvokedCallback=false`) is a temporary
  bridge with an expiry, not a fix.
- **Large screens**: orientation/resizability locks are ignored at
  smallest-width ≥600 dp, but games are exempt via
  `android:appCategory` — verify the merged manifest actually
  declares the game category, and still screenshot one tablet/
  foldable aspect; exemption is not the same as looking right.
- Re-date-check all three at release; Play dates move yearly.

## 3. Low-memory and runtime-object ownership (snapshot pairs existed; response did not)

- Subscribe once to `Application.lowMemory` (Android
  `onLowMemory` / `onTrimMemory` critical, foreground only) with a
  pre-written shed order: distant-cell decoration → cached
  portraits/bestiary art → pooled cosmetic VFX → non-resident
  atlases. Never shed telegraphs, hero/enemy atlases or save data.
  Checkpoint progress first if a safe boundary is near; the event
  is a warning before termination, not a guarantee of time.
- `Resources.UnloadUnusedAssets()` is itself a hitch: call it only
  at sanctuary/loading boundaries, never in combat or directly in
  the low-memory callback mid-frame; queue it for the next safe
  boundary and log that it ran.
- Runtime-created Unity objects are manual memory: every
  `new Mesh/Material/Texture2D/RenderTexture` (and
  `renderer.material` copies — already banned for flash) has a
  named owner and a `Destroy` on pool/scene teardown. Managed GC
  will not free the native side; "memory climbs per area cycle"
  in a snapshot diff points here first, then at unreleased
  Addressables handles (keep a handle ledger in QA builds:
  load site, address, release site; non-zero after cell eviction
  is a leak finding, not a shrug).
- Incremental GC is a measured decision, not a default: it spreads
  collection cost but adds write-barrier overhead. With the
  ~0 B/frame steady-state rule it should be unnecessary; enable
  only if POCO traces show collection pauses despite zero-alloc
  combat, and record before/after p95.

## 4. Addressables content updates + distribution authority

Streaming residency is covered; the **update** half was not.

- Archive `addressables_content_state.bin` with every player build
  that reaches anyone, tagged with version/versionCode. Without
  it, a content-only update against that build cannot be computed
  correctly; losing it converts every later fix into a full
  package update. It joins symbols/mapping in the per-release
  archive (batch1 crash section).
- Group by change frequency, not only by region: static groups
  (cannot-change-post-release, few large bundles, ships in the
  package) vs dynamic groups (can-change, small bundles, remote).
  One monolithic pack-together group means a 50 KB fix re-downloads
  the whole bundle — pack mode is an update-size decision and
  belongs in the two-version updater test.
- Remote catalog load path is effectively immutable once shipped
  (old builds look there forever); version the catalog path per
  client version, keep the previous catalog+bundles hosted for
  rollback-by-pointer, and give bundles hashed names so CDN cache
  cannot serve stale content. Rollback is rehearsed, not assumed.
- Run Addressables Analyze for duplicated dependencies before
  release (a shared material/atlas pulled into five bundles is
  five downloads and five residents); remote content may only use
  code/shaders already in the shipped player — test updates
  against the actual release build, never an Editor session.
- **One distribution authority.** Play Asset Delivery
  (install-time/fast-follow/on-demand packs inside an AAB, base
  module limit ~200 MB — re-verify at release) only exists on the
  Play route; the GitHub/APK route cannot use it, and the existing
  custom updater (data pack → delta → full APK) is a third model.
  Pick per release channel before group layout hardens; running
  PAD packs *and* a custom pack updater for the same content is
  two sources of truth for what is on the device.

## 5. Editor tooling discipline (was absent)

Agents-only development makes editor tools load-bearing; no file
governed how they are written.

- Editor code lives in an Editor-only asmdef referencing runtime;
  runtime never references editor. `#if UNITY_EDITOR` in runtime
  code is for one-offs, not a structure.
- Inspectors/drawers edit through `SerializedProperty` +
  `ApplyModifiedProperties`, never direct field writes: that is
  what makes Undo, prefab overrides and multi-object editing work.
  Any tool that modifies scene/asset state records Undo first and
  marks dirty deliberately; a tool without Undo is a bug.
- `OnValidate` is a convenience, not a gate (it does not run on
  every path, and never in a player). Real validation (stable IDs
  unique, references resolved, canon/budget rules) runs in one
  shared validator callable three ways: menu item, headless
  batchmode for CI, and a build preprocess hook that **fails the
  build** on errors. One implementation, three entry points —
  three copies will drift.
- AssetPostprocessors (import policy) must be idempotent and
  versioned: changing a rule bumps a version constant and forces
  reimport of affected assets, otherwise old assets keep old
  settings and the audit passes on intent, not effect (same trap
  as the effective-format audit in performance file).
- Project-shared tool state goes in committed assets/ProjectSettings,
  never `EditorPrefs` (per-machine, invisible to other agents/CI).
  Tools get `Tools/Eclipsia/…` menu entries and a headless path;
  a tool only usable by clicking is unusable in this workflow.

## 6. Manifest / IPC surface (security audit named it; specifics were missing)

Ops-legal §7 scopes the audit; these are the Android-specific
checks for the merged manifest (libraries/plugins add components —
audit the merged result in the built artefact, not source XML):

- Allow-list exported components: explicit `android:exported` on
  everything, `false` unless intended (launcher activity is the
  usual only `true`). Any new exported activity/service/receiver/
  provider from a plugin is a finding until justified in writing.
- Deep links / share intents, if ever added: parameters are
  untrusted — validate scheme/host/path, parse IDs as typed values,
  never build a file path or reflection target from a URI segment,
  never forward a received Intent onward (redirection launches
  non-exported components). Malformed link lands on a safe screen.
- Save export/import (batch1 tier 0) shares via the narrowest
  route: system file picker (SAF) preferred; if `FileProvider` is
  used, path limited to an export subdirectory, read grant only,
  revoked after transfer. Never share the save directory itself.
- No WebView by default; adding one is a security ticket (JS
  bridge, file access and navigation allow-list all off/minimal).
  `PendingIntent`s immutable unless mutation is proven necessary.
  Cleartext traffic off; any network endpoint HTTPS with the
  privacy inventory updated in the same change.
- Backup rules are explicit, not inherited: Auto Backup /
  data-extraction rules include saves+settings, exclude caches,
  device IDs and any token material — verified in the artefact,
  matching the tier-0 cloud-save test.

## 7. Save durability residuals

Atomic write/backup/migration/tamper rules stand. Missing edges:

- Rename-into-place is not durability until flushed: write temp,
  flush/close, then rename; where the platform allows, sync the
  file before rename so a power loss cannot leave a renamed but
  empty save. Keep at least two generations so the fallback is
  never the file being replaced.
- Storage-full and I/O failure are normal cases, not exceptions
  to swallow: failed autosave keeps the previous good save,
  surfaces a plain "couldn't save — storage full?" state at the
  next safe moment, and retries at the next sanctuary. A save
  error must never crash combat or block quitting.
- Clock is untrusted for ordering (already in cloud envelope);
  apply the same rule locally — slot "newest" is decided by
  monotonic revision/playtime, not file timestamps, so a changed
  device clock cannot resurrect an older slot as current.

## Rejected in this audit

URP/HDRP/SRP-Batcher/Shader-Graph routes and "URP is 20–30%
faster" claims (pipeline decision is Neonyne's, not a perf fix);
Glitchless telemetry package and any player-data SDK (batch1
zero-collection stance stands); vkQuality/PAD adoption without
tickets; SkillMD installers/MCP/editor-control; pentest tooling
(Frida/jadx/Il2CppDumper) as workflow — defensive manifest audit
only; Play Integrity/anti-cheat/obfuscation theatre for an offline
single-player game; iOS/Xcode material; generic "30 FPS mobile"
defaults.
