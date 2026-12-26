# Ruinlight — Godot fork choice audit

- **Date:** 2026-12-26
- **Question:** Neonyne chose Godot over Unity for Ruinlight and asked for the best fork. Which engine baseline should Ruinlight adopt?
- **Candidates audited:** official Godot 4.8 stable, Redot 26.3, Blazium 0.9 (Godot 4.8 line), plus a screen of other forks/extensions (NVIDIA-RTX/godot, Pandemonium Engine, Goost, W4 Games console ports, and smaller niche forks).
- **Method:** primary sources only where possible — official release pages, official docs, project repos, project release/CI pages — read 2026-12-26. Vendor/project claims are labelled as claims, not verified facts. **Nothing was installed, built, or benchmarked for this report.** Performance conclusions are therefore a test plan, not results.
- **Ruinlight constraints applied:** Android-first on Neonyne's POCO X6 Pro 5G; isometric dimetric 2D pixel-art action RPG (side camera parked); 120 FPS render + 60 Hz combat simulation with interpolation/input buffering; melee floating crystal shards, 3 skills + ultimate with fixed elements, dash, soft auto-aim; per-character consistent pixel art, 16-direction sprite parts; small-download updater (pack/delta first, whole APK only with explicit consent); Git + GitHub + Git LFS.

## Agents-only weighting (added 2026-12-26)

Ruinlight development is **agents-only**: agents handle code, art, builds, tests, docs, and release preparation; Neonyne directs, decides, playtests, and gives publish go/no-go, and must not be asked to do manual editor/dev steps.

This changes the weighting of the fork choice, in this order:

1. **Headless automation first.** The engine must be fully drivable from the command line by agents: headless import, script parse/check, automated tests, screenshots/autotest, export, signing, and packaging — with no step that requires a human in the editor GUI. Any workflow that needs manual editor clicks is a defect, not a preference.
2. **Text-first project format.** Scenes, resources, scripts, and project settings must be plain text that agents can author, diff, review, and merge in Git. Binary or editor-only state is a liability because no human will open the editor to fix it.
3. **Docs agents can trust.** Official, version-matched documentation matters more than feature count: agents act on docs, so stale or marketing-led docs directly cause broken builds and fix cycles. Neonyne has explicitly asked to avoid repeated whack-a-mole fix cycles.
4. **MCP is a bonus, not a requirement.** A built-in MCP server can speed up agent work, but only if it is pinned, localhost-only, least-privilege, and audited. Arbitrary code evaluation over a socket is high privilege. Headless CLI + text files are the baseline; MCP must beat that baseline decisively to justify engine risk.
5. **Exit path stays cheap.** Because agents do all the work, lock-in costs agent time on every future ticket. Fork-only APIs, language extensions, project-file renames, and template mismatches are taxed accordingly.

Under this weighting, Blazium's built-in MCP/Autowork/CLI is its strongest card and is scored seriously below — but it still has to beat official Godot's headless CLI + text workflow + version-matched docs by a decisive margin, because official Godot already satisfies points 1–3 and 5.

## Recommendation

**Adopt official Godot 4.8 stable, standard (non-.NET) build, GDScript, as the Ruinlight production baseline.**

- Renderer: **Compatibility first** for the isometric 2D pixel slice, with a **Mobile renderer benchmark** on the POCO X6 Pro 5G using the identical first-area scene before locking. Do not assume Compatibility is always faster; measure.
- Pin the exact editor + matching export templates, verify checksums from the official release, and archive installers/templates/checksums with the toolchain notes so agents always build with the same bits.
- Android arm64 APK for POCO testing; AAB via Gradle only if Play distribution is ever chosen. Own release keystore; secrets via environment/CI secret store; never commit keystore, passwords, or export credentials.
- Updater: signed manifest + hash-verified patch PCK/ZIP packs first, with rollback; consented full APK only when native code, templates, signing, or version changes require it. Never auto-download the whole APK for routine content updates.
- Avoid fork-only APIs and language features entirely. Keep `project.godot`, standard GDScript, and portable data (JSON/resources) so the project opens in any Godot 4.8-line engine.
- Optional community MCP only if pinned, localhost-bound, least-privilege, and audited (see Agent workflow). Headless CLI + text scenes/scripts are the baseline agent workflow.

**Best actual fork: Blazium 0.9** — it tracks Godot 4.8 and has the strongest agent tooling (built-in MCP, Autowork tests, CLI). **Reject it as the production baseline unless** it decisively beats official Godot in the same POCO benchmark *and* passes a security/privacy/exit audit. Its extra modules (Steam/Discord/Twitch/OBS/Luau/analytics/crash reporting/multi-user editing) mostly do not serve an Android isometric pixel RPG, and each one is audit surface agents must maintain.

**Redot 26.3: reject** for new Ruinlight production. It is credible and maintained, but it is hard-forked from Godot 4.5.2, so it lags official 4.8 (including the Android SDK Manager), and its attractive GDScript extensions (structs, traits, nullable types) are exactly the kind of language lock-in the agents-only weighting taxes. Revisit only if those features plus its MCP prove decisive and the upstream lag is acceptable.

**No other credible general-purpose maintained fork** was found that fits Ruinlight better (screening notes below).

## Criteria matrix

| Criterion | Official Godot 4.8 stable | Redot 26.3 | Blazium 0.9 (4.8 line) |
|---|---|---|---|
| Upstream base | Godot 4.8 stable (10 Dec 2026) | Hard fork of Godot 4.5.2 | Based on Godot 4.8 |
| Android / POCO X6 Pro 5G | Android export supported; 4.8 adds Android SDK Manager auto-setup; AAB via Gradle; APK signing documented | Android export; manual OpenJDK 17 + SDK setup (no 4.8 SDK Manager); env vars renamed `Redot_...` in docs | Android export with own templates; docs still show 0.6-era manual setup, lagging 0.9/4.8 behaviour |
| Isometric 2D pixel RPG | Mature 2D: sprites, AnimatedSprite2D, TileMaps, Camera2D, 2D lighting/particles, physics interpolation | Same 4.5-era 2D core + Parallax2D manual scroll, Mode7Sprite2D (not needed) | Same 4.8 2D core; extra modules mostly non-2D |
| 120 FPS render + 60 Hz combat | Fixed physics ticks (default 60) + physics interpolation; custom 60 Hz sim + interpolation is straightforward in GDScript; profiler + Tracy/Perfetto tracing | Same model at 4.5.2 level; project-claimed perf fixes, unverified for Ruinlight | Same 4.8 model; no Ruinlight-relevant perf evidence either way |
| GDScript vs C# | GDScript recommended/native; C# Android experimental, needs .NET 10 in 4.8, marshalling/GC stutter risk | GDScript + structs/traits/nullable (lock-in); C# Android experimental; .NET 8 in 26.2 docs, .NET 10/C# 14 in 26.4 beta | GDScript standard (traits/structs experimental, no nullable); C# present, docs still say Android experimental despite marketing |
| Stability / maintenance | Largest community (122,820 stars at crawl 2026-12-26), Foundation-backed, version-matched stable docs | ~6,217 stars at crawl; quarterly releases; 26.4 beta 15 Dec 2026; release-policy docs stale at crawl | 444 stars, 38 forks at crawl; frequent releases/nightlies; two engine lines (4.3 and 4.8) can confuse; release write-ups lag downloads |
| Plugins / docs | Asset Store/Library, official demos, stable docs match 4.8 | Smaller plugin/docs ecosystem; docs freshness risk observed | AssetLib bridge to own API; docs version lag observed (0.6-era Android page) |
| Agent workflow / MCP (agents-only weight: high) | Headless CLI import/export/scripts/CI documented; text scenes/scripts; **no official MCP** — community MCP addons exist, audit required | MCP server enhancements in 26.3 (project claim); headless CLI inherited | **Built-in JustAMCP (up to 308 tools claimed), Autowork tests, CLI** — strongest agent tooling; also largest privilege/audit surface |
| Lock-in / exit path | None — it is the upstream | `project.godot` kept, but structs/traits/nullable/Mode7/WorldScape/MCP APIs lock in; 4.6–4.8 upstream fixes missing | Good **only if** `project.godot` + standard GDScript kept; `project.blazium` rename, own templates, and module use lock in |
| Licence | MIT (third-party libs vary; see COPYRIGHT.txt) | MIT | MIT |
| Release provenance / checksums | Official binaries/templates via Godot site/GitHub; `SHA512-SUMS.txt` in 4.8-stable release; verify before install | Official binaries/templates claimed; fetched GitHub release text did not show asset list/checksums/signing — **not verified**, not asserted absent | Download page shows SHA-256 + checksum.txt; Windows editors code-signed by Divine Games, macOS signed/notarized; public CI pipeline; templates intentionally unsigned |
| Export templates / signing / updater | Templates must match editor exactly; own keystore signing; PCK/ZIP + patch packs with delta encoding documented | Own templates; keystore signing documented; pack system inherited from 4.5.2 | Must export with Blazium's own templates (Godot/Redot templates don't match); Android release APKs in CI signed with Blazium keystore — Ruinlight must sign with its own |

## Official Godot 4.8 stable

Sources read 2026-12-26:

- Download archive: https://godotengine.org/download/archive/4.8-stable/ — lists Linux/Windows/macOS/Android editors, standard and .NET/C# builds, export templates, .NET export templates, Android AAR libraries.
- Release date **10 December 2026**: https://godotengine.org/releases/ and forum announcement https://forum.godotengine.org/t/godot-4-8-putting-all-the-pieces-together/148406
- Stable feature list: https://docs.godotengine.org/en/stable/about/list_of_features.html
- Android export (stable docs): https://docs.godotengine.org/en/stable/tutorials/export/exporting_for_android.html
- FAQ (licence, languages, performance): https://docs.godotengine.org/en/stable/about/faq.html
- Repo: https://github.com/godotengine/godot — MIT, 122,820 stars, 28,112 forks, created 2014-01-04, at crawl 2026-12-26. Stars are attention, not quality, but the maintenance/community gap vs forks is real.
- GitHub release: https://github.com/godotengine/godot/releases/tag/4.8-stable (includes `SHA512-SUMS.txt`; verify hashes from the official release itself, not secondary quotes).

Relevant 4.8 points:

- **Android SDK Manager** automates Android/Java SDK download/setup/management in the editor; Gradle build directory is auto-created/recreated when missing/invalid; Android AAR export/library and plugin support; improved Android touch support; screen-reader support on Android/iOS. For agents-only development, automated SDK setup removes a whole class of manual steps — but agents should still pin SDK versions in scripts rather than trusting whatever the manager fetched.
- Manual setup remains documented: OpenJDK 17 (higher supported, 17 recommended), Android SDK via Android CLI (`platform-tools`, `build-tools/36.1.0`, `platforms/android-36`, `cmdline-tools/latest`, `ndk/29.0.14206865`, `cmake/3.22.1` in the docs example).
- **C# Android/iOS is experimental** (since 4.2) with limitations; C# web export unsupported. The .NET build requires **.NET 10.0 or newer** in 4.8 (raised from .NET 8). Standard build = GDScript + GDExtension; .NET build adds C#.
- **Renderers:** Forward+ (desktop), **Mobile** (fewer features, simple scenes render faster, default on mobile, Vulkan/Direct3D12/Metal via RenderingDevice), **Compatibility** (least advanced, low-end desktop/mobile, OpenGL). Renderer overview: https://docs.godotengine.org/en/latest/tutorials/rendering/renderers.html (latest/unstable docs at crawl; prefer stable docs). Switching renderers can require scene/lighting/environment tweaks — another reason to benchmark Compatibility vs Mobile on the real first-area scene early, before content multiplies.
- **2D toolset** fits Ruinlight directly: sprites/polygons/lines, AnimatedSprite2D, parallax, 2D lighting, GPU/CPU particles, TileMaps, Camera2D, physics interpolation, Asset Store plugins. Editor profiler (CPU/GPU), performance monitors, Tracy/Perfetto tracing support.
- **Language guidance (official FAQ):** GDScript is the recommended, native language. Scripting language is usually not the performance bottleneck; C# language code can be faster with few engine calls but slower with many API calls due to marshalling, and GC can stutter; C++ via GDExtension is fastest. GDScript has no tracing GC. Implication: **GDScript default**; profile before reaching for C#/GDExtension. Existing Unity C# logic concepts are reusable, code is not drop-in. C# Android experimental + .NET 10 + marshalling/GC makes it a poor default for a 120 FPS mobile slice.
- **Timing model:** physics ticks default to 60 Hz with fixed `_physics_process`; physics interpolation smooths transforms between ticks but can add input lag (https://docs.godotengine.org/en/latest/tutorials/rendering/jitter_stutter.html, latest docs at crawl). Ruinlight should not blindly use physics bodies for all combat: a custom 60 Hz combat sim + presentation interpolation gives deterministic control of hits/cooldowns/AI/gauges/telegraphs, with input timestamped/buffered (~120 ms) and swept hit queries. Benchmark input latency at 120 FPS render / 60 Hz sim on device.
- **Pixel-art settings to test:** default canvas texture filter Nearest; snap 2D transforms to pixel on; snap vertices only if shimmer remains (both together can make movement rougher); viewport stretch + integer scale where the design resolution allows, otherwise judge fractional scaling/dynamic resolution on the POCO for uneven pixels; lossless import, no mipmaps for pixel sprites unless minification needs otherwise; atlas gutters against bleeding. (Secondary write-ups found 2026-12-26: https://gridwright.dev/blog/godot-pixel-perfect-settings/ and https://www.spritegenai.com/blog/godot-pixel-art-import-settings/ — prefer official ProjectSettings/class docs when implementing.)
- **POCO X6 Pro 5G reference specs:** https://www.mi.com/my/product/poco-x6-pro/specs/ — Dimensity 8300-Ultra, Mali-G615, 2712×1220, up to 120 Hz AdaptiveSync, 480 Hz touch sampling (2160 Hz instant touch sampling with Game Turbo caveat). Actual refresh rate is app/system dependent; verify real refresh/frame pacing on device during the benchmark gate.
- **Signing:** Play requires AAB (Gradle build) signed with a non-debug keystore; APK signing likewise for distribution. Same package with a different signing key must be uninstalled before redeploy. Keystore path/user/password can come from environment variables (`GODOT_ANDROID_KEYSTORE_RELEASE_PATH` etc.), which suits agent/CI builds with secrets kept out of the repo.
- **Updater/packs:** PCK/ZIP resource packs and patch packs (only changed resources, delta encoding) via `ProjectSettings.load_resource_pack()`, loaded early (autoload `_init()`), order matters. Docs: https://docs.godotengine.org/en/4.6/tutorials/export/exporting_pcks.html (use the stable-equivalent page when implementing). Security: loading a PCK can replace scripts/scenes/resources — only load signed, hash-verified packs from a trusted manifest, with version/base-pack checks and rollback; never arbitrary remote packs. C# patch packs need DLL handling — one more reason GDScript keeps the pack-first updater simple.

### Agent workflow on official Godot

- Official command-line docs support headless import/export/scripts/CI: https://docs.godotengine.org/en/latest/tutorials/editor/command_line_tutorial.html (flags include `--headless`, `--export-release`, `--export-debug`, `--export-pack`, `--export-patch`, `--install-android-build-template`). This is the agents-only baseline: every build/test/export step scriptable, no editor GUI, no human steps.
- **No official Godot MCP server was found.** Community options exist and must be treated as untrusted until audited:
  - Godot MCP (Asset Library): https://godotengine.org/asset-library/asset/5470 — search result describes Godot 4.1–4.8+, Python 3.11–3.14, localhost token-authenticated WebSocket, many operations, **arbitrary GDScript evaluation**. Treat arbitrary evaluation as high privilege: pin version, bind localhost, audit before any use.
  - Godot AI (Asset Store): https://store.godotengine.org/asset/dlight/godot-ai/ — search result describes Godot 4.7+, MCP tools, run/input/screenshot/logs/tests, signed updater, and **telemetry** (random install ID, tool usage, errors, timing, platform/version; excludes code/scene/project/file names). Privacy/security review required; telemetry conflicts with a no-telemetry default.
  - Godot MCP Native (Asset Store): https://store.godotengine.org/asset/yurineko73/godot-mcp-native/ — many tools, HTTP/headless modes; audit auth and bind address.
- Verdict: text scenes/resources/scripts + headless CLI are safer and sufficient as the baseline. Add MCP only pinned, localhost-only, least-privilege, and audited — and never as a reason to pick a riskier engine.

## Redot 26.3

Sources read 2026-12-26:

- Release post, **15 October 2026**: https://www.redotengine.org/blog/2026/10/15/redot-26-3-stable-release
- GitHub release: https://github.com/Redot-Engine/redot-engine/releases/tag/redot-26-3-stable
- Release policy: https://docs.redotengine.org/en/About/release_policy
- 26.4 beta 1, **15 December 2026**: https://www.redotengine.org/blog/2026/12/15/redot-26-4-beta-1-is-now-live
- Repo: https://github.com/Redot-Engine/redot-engine — MIT, ~6,217 stars at crawl before 2026-12-26.
- Android docs: https://docs.redotengine.org/en/26.2/Tutorials/export/exporting_for_android
- C# docs: https://docs.redotengine.org/en/26.2/Tutorials/scripting/c_sharp/index

Findings:

- From 2026: year.quarter versioning, quarterly releases. From 26.1, **hard-forked from Godot 4.5.2**, aiming for compatibility with most Godot 4.5.2 projects/extensions. Current version supported until the next quarterly release. 26.4 will be the next LTS (final release each year = LTS, one year of bug fixes after stable); 26.4 beta upgrades RedotSharp to .NET 10/C# 14. **Do not use the beta as a production baseline.**
- The release-policy page was stale at crawl (table called 26.3 master/TBD/unstable; text said latest stable 26.2, despite the 26.3 stable post). Under agents-only weighting, stale docs are a direct cost: agents will act on them.
- 26.3 features: WorldScape3D terrain editor, Mode7Sprite2D, Parallax2D manual scroll; **GDScript structs, traits, nullable static types**; MCP server enhancements/fixes; project-claimed performance work (clustered rendering buffer updates, `sin_cos`, Vector3 slerp, struct performance +19%/memory −33% in the changelog — vendor/project claims, not a Ruinlight benchmark); Physics2D constraint-scheduling optimization; many bug fixes in the new structs/traits/MCP/WorldScape, indicating new-feature churn.
- Android: C# Android experimental, OpenJDK 17, manual SDK setup, AAB/APK keystore, environment variables renamed `Redot_...` in docs. No Godot 4.8 Android SDK Manager, because the base is 4.5.2. C# basics docs said .NET 8 for 26.2.
- Lock-in/exit: `project.godot` is retained, which helps. But using structs/traits/nullable/Mode7/WorldScape/MCP-specific APIs locks the project in; Blazium's migration page notes Redot nullable types do not exist in Blazium and Redot structs/traits may need changes in Blazium's experimental equivalents. Upstream Godot 4.6–4.8 fixes/features/Android improvements are absent from the 26.3 baseline unless cherry-picked.
- Provenance: official binaries/export templates on website/GitHub and documented MCP setup are claimed; the fetched GitHub release text did not show an asset list, checksums, or signing details. That is **not verified**, not proof none exist. Before any use: verify release assets, SHA sums, signing identity, template match, source tag/commit.
- **Verdict:** credible, maintained, larger community than Blazium by stars — but the wrong baseline for a new Ruinlight project in Dec 2026: Godot 4.5.2 lag + language lock-in + docs staleness. MCP/structs/traits are not decisive for an isometric pixel RPG built by agents who can already drive official Godot headlessly.

## Blazium 0.9 (Godot 4.8 line)

Sources read 2026-12-26:

- Site: https://blazium.app
- Migration/comparison: https://blazium.app/migrate
- Download: https://blazium.app/download/editor — showed **Release 0.9.141, 73.9 MB, 25 Dec 2026**, SHA-256 shown, `checksum.txt`, export templates and .NET templates (an earlier crawl showed 0.9.125; releases move fast — pin and date whatever is used).
- Features: https://blazium.app/features/
- Repo: https://github.com/blazium-games/blazium — MIT, 444 stars, 38 forks, 79 releases, 83 tags at crawl; created 2024-10-10.
- CI/CD repo: https://github.com/blazium-games/ci_cd
- Android docs: https://docs.blazium.app/tutorials/export/exporting_for_android.html (docs version shown 0.6.817 at crawl)

Findings:

- Blazium 0.9 is based on **Godot 4.8**; Redot 26.3 on Godot 4.5; official Godot 4.8 is the baseline; all three MIT (per Blazium's comparison page, checked against Godot 4.8-stable tag, Redot 26.3-stable tag, Blazium `blazium_4.8` branch 0.9.83 in December 2026 — vendor comparison; verify independently before relying on it).
- Project file is `project.blazium`; it also opens `project.godot`, and converting renames the file leaving `project.godot.bak`. Godot/Redot won't find a converted project until it is renamed back. Keeping `project.godot` and only shared features lets the same project work in both Godot and Blazium — that discipline is mandatory if Blazium is ever trialled.
- GDScript traits/structs are experimental in Blazium; nullable static types: no. C#: yes. MCP built in (JustAMCP); Steam/Discord/Twitch/Kick/OBS/YouTube Playables built in; Luau experimental; multi-user editing; Autowork test framework; optional crash reporting (Windows/Linux); Hub/CLI; optional Blazium Games backend. Scenes/resources/nodes/signals/GDScript/autoloads/addons/C# packages/GDExtensions/export presets/input/project settings/import cache are claimed to carry over. **Must export with Blazium's own templates** — Godot/Redot templates don't match.
- Two engine lines are not interchangeable: `blazium-dev` (Godot 4.3 line, releases 0.6.x) and `blazium_4.8` (Godot 4.8 line, releases 0.9.x). The default branch shown was `blazium-dev` (4.3 line), which can confuse users and agents; 0.9 is the only line relevant to Ruinlight. The last published release write-up linked 0.6.725 dated 2026-07-01 despite newer 0.9 downloads — release communication/docs lag is a real agents-only cost.
- Broad module surface (44 first-party modules claimed on the 4.3 branch, each with test project/Autowork): JustAMCP, Autowork, multi-user, Steam, Discord, GDK, SQLite, CSV/ENV/INI, Tiled, GOAP, Luau, Twitch/Kick/OBS/RCON/HTTP, analytics/crash/obfuscation, legacy consoles. Breadth = more audit, maintenance, and security surface for agents to carry, for features Ruinlight mostly does not need.
- Blazium Games is a separate publishing platform operated by Divine Games, Inc.; the engine does not require the platform. An AssetLib bridge to `https://api.blazium.online/api/v1/public/asset-library` is mentioned — another network dependency to audit before use.
- Provenance is comparatively transparent: public GitHub Actions pipeline builds/signs/publishes editors/templates to CDN/GitHub/itch/Hub/CLI/Blazium Games; Android release/debug APKs + Gradle source, also .NET; 0.8.x/0.9.x build the `blazium_4.8` line; Windows SSL.com signing as Divine Games; macOS Developer ID/notarized/stapled; Android release APKs signed with the Blazium keystore (Ruinlight must sign with its own); every file SHA-512 in `checksum.txt`; `editors.json`/`template_files.json` SHA-256 checked by blazium-cli; export templates not code-signed on purpose (sign the game on export). Audit notes: organization-level secrets passed with `secrets: inherit`, many signing/store secrets listed by name only — a supply-chain audit should review workflow permissions, third-party action pinning, build reuse, and CDN trust before trusting binaries.
- Agent tooling claims (features page): JustAMCP up to 308 tools, Streamable HTTP, async tasks, pagination, runtime endpoints, deep editor API; CLI for install/manage/remote-control/self-update/template install/Autowork/GDScript-Lua eval/logs/debugger/CI/headless; Autowork unit/integration/simulation/regression tests; skills/subagents for Claude Code/Cursor/Codex/Grok. These are project claims. Under agents-only weighting this is genuinely attractive — and genuinely high-privilege: remote control + code eval + self-update must be pinned, localhost-bound, least-privilege, and audited, or they become the attack surface.
- C# marketing claims first-class/Android; Blazium's own docs still say Android experimental. Trust docs over marketing.
- **Analytics/crash-reporting ambiguity — must resolve before any use:** docs describe opt-in analytics with consent (https://docs.blazium.app/classes/class_analytics.html), project settings with analytics enabled default false / anonymous default true / MCP game control default false / export tools default false but sub-tools default true in search snippets (https://docs.blazium.app/classes/class_projectsettings.html), while Blazium Games crash-reporting docs describe official templates 0.9.99+ including CrashReporter/Analytics on Windows/Linux and Analytics on Web/macOS/Android/iOS (https://docs.blazium.games/docs/crash-reporting), which needs reconciliation with claims that standard templates do not include the crash reporter yet and Analytics needs a template built with `analytics=yes` plus consent. Ruinlight's default is no telemetry; verify exact 0.9.x template modules, defaults, and network behaviour before any trial build ships anywhere.
- Android docs lag: the Android export page showed version 0.6.817, C# Android experimental, OpenJDK 17/manual SDK, `GODOT_...` env vars — behind 0.9/Godot 4.8's Android SDK Manager. Verify 0.9 behaviour directly; do not let agents follow stale pages.
- Community/maintenance: much smaller than Redot/official Godot by stars; frequent releases/nightlies show energy, but bus-factor, governance, and long-term support are less proven than upstream, and company/platform ties add direction risk.
- Lock-in/exit: good **only** with discipline — keep `project.godot`, standard GDScript, no Blazium modules/project file/templates in the production path. Bad if the workflow depends on JustAMCP-only operations, Autowork-specific tests without a portable runner, Steam/Discord/analytics/crash/Luau/traits/structs, Hub/CLI catalogues, or the Blazium Games backend.
- **Verdict:** best actual fork for Ruinlight's agent workflow, but not decisive. Its MCP/Autowork/CLI could speed agents up, yet official Godot's text format + headless CLI + (audited) community MCP covers most of that with far less engine risk, version-matched docs, and zero exit cost. Reject as baseline unless the benchmark + security/privacy/exit audit clearly wins.

## Other forks screened

- **NVIDIA-RTX/godot** — https://github.com/NVIDIA-RTX/godot (read 2026-12-26): created 2026-03-09, MIT, 692 stars, 0 releases, 0 tags, branch `nvidia-pt-dlss`. Ray-tracing/DLSS desktop focus; no release provenance or templates suitable for an Android pixel RPG. **Reject.**
- **Pandemonium Engine** — https://github.com/Relintai/pandemonium_engine (search result 2026-12-26): Godot 3.x fork amalgamating 3.x/4.x/custom code, maintained for the author's projects; latest release reported v5.3.0 on 2026-11-23 by a secondary source (RepoRank). Not a Godot 4.8 baseline; compatibility/plugin/docs risk; single-author priorities. **Reject.**
- **Goost** — https://github.com/goostengine (search result 2026-12-26): an extension, not a fork; updated 2022-09-30; docs target Godot 3.4. **Reject (stale).**
- **W4 Games console ports:** not a fork. Search results reported a Godot Foundation announcement on 4 Dec 2026 donating W4 console-porting tech, rollout 2027, approved developers only. Relevant only for future consoles — and the official Godot path is the one that benefits. Cite the primary announcement if this is ever acted on.
- **Diginaat/godot, Godot Enhanced, MS2Godot, Lolidot, roalyr open-world fork:** niche/new/small/experimental or purpose-specific; no credible general-purpose maintained-fork evidence for Ruinlight. Do not recommend without a separate audit.

## Security, provenance, and updater rules (any engine)

1. Download editors/templates only from the project's official site/GitHub; verify SHA-512/SHA-256 checksums from the official release before first use; pin exact versions and archive the verified bits.
2. Export templates must match the editor version exactly; a fork's templates are not interchangeable with upstream's.
3. Sign Ruinlight with Neonyne's own release keystore, never a fork/vendor keystore. Keystore and passwords live in environment/CI secrets, never in the repo, chat, or docs. Losing/changing the key forces uninstall/reinstall for existing players — back it up under Neonyne's control.
4. Updater stays pack-first: signed manifest, hash-verified patch PCK/ZIP, version/base checks, rollback, exact sizes shown, whole APK only with explicit consent when native/template/signing changes require it. A PCK can replace scripts — treat pack loading as code loading.
5. No telemetry/analytics/crash reporting by default in any template or addon; verify defaults in the exact pinned build, not marketing pages.
6. Any MCP server: pinned version, localhost bind, token auth, least-privilege tool set, no arbitrary-eval exposed beyond the agent host, audited before use. Headless CLI remains the fallback that always works.
7. Keep the project portable: `project.godot`, standard GDScript, no fork-only APIs/language features/modules in the production path, so exit to upstream Godot 4.8 is a rename-and-open operation, tested in the gate below.

## Benchmark / adoption gate (next step, not done in this report)

Build the same first-area slice — Western Awakening Battlefield: Elyra 16-direction sprite parts, first sanctuary, banners/remains/grass/corruption, distant ruined kingdom, basic enemies with telegraphs, Dawnbrand Arc VFX, HUD + touch joystick/buttons — in:

1. Official Godot 4.8 stable, Compatibility renderer.
2. Official Godot 4.8 stable, Mobile renderer (identical scene/content).
3. Optional, only if the parent wants a fork comparison: Blazium 0.9 with `project.godot` + standard GDScript discipline.

Measure on the POCO X6 Pro 5G:

- Actual display refresh rate and frame pacing; frame time p50/p95/p99 against the 8.33 ms budget (aim 6–7 ms cold).
- CPU sim tick time (60 Hz combat, target ≤2.5 ms typical / ≤3.5 ms p95), GPU time, draw calls, overdraw, memory, APK size, install/launch time.
- Touch latency, input-buffer behaviour (~120 ms), interpolation smoothness at 120 FPS render / 60 Hz sim, shader-compile stutter.
- Thermal/battery behaviour over a 15–20 minute soak; dynamic resolution/quality ladder behaviour (render scale steps, VFX caps, shadows, post; render FPS cap 120→90→60 only as last resort; never reduce the 60 Hz sim, input handling, interpolation, or telegraph clarity).
- Export path end-to-end by agents only: headless import → tests → arm64 release APK signed with Ruinlight's keystore → install-over update → save persistence → PCK patch update + rollback → manifest hash/signature failure cases → offline behaviour.
- Agent workflow: headless script parse, automated tests, screenshot/autotest capture, scene/resource diff quality in Git; optional MCP permission audit if MCP is trialled.
- Exit test: open the identical project in official Godot 4.8 after any fork trial; confirm no fork-only APIs crept in; confirm pinned editor/templates/checksums are archived.

**Gate rule:** sustained below-120 FPS in combat on the POCO is a gate failure to fix, not a silent retarget. Blazium replaces official Godot only if it wins this gate decisively *and* passes the security/privacy/exit audit; otherwise official Godot 4.8 stable + GDScript stands.

## Bottom line

- **Use:** official Godot 4.8 stable, standard build, GDScript; Compatibility renderer first, Mobile benchmarked on the POCO X6 Pro 5G.
- **Best fork if a fork is ever needed:** Blazium 0.9 — strongest agent tooling, tracks 4.8 — but only behind the benchmark + audit gate, with strict portability discipline.
- **Not Redot 26.3:** 4.5.2 base lag, language lock-in, stale docs; its strengths don't serve this game.
- **Agents-only fit:** official Godot's text project format, headless CLI, and version-matched stable docs let agents build/test/export with zero manual editor steps and zero exit cost. That, plus upstream maintenance scale, outweighs Blazium's built-in MCP until proven otherwise on device.
