# Game Making Workflow (portable agent workflow)

## Contract

- **Purpose:** planning, orchestration, tickets, review, QA, handoffs.
- **Activation:** roadmap/tickets/parallel agents/review/release gate/skill work. Routing: `../SKILL_ROUTING.md`.
- **Required inputs:** approved scope/roadmap, ticket.
- **Procedure:** main agent plans+dispatches, independent reviewer checks, main addresses findings.
- **Constraints:** coordinator decides agents; ask user only publish/spend/delete and canon/identity gates. Asset final status is decided by independent QC (consistency+QC+playtest, device where applicable), not user verdict.
- **Expected outputs:** digest, evidence, review verdict.
- **References (load selectively):** `agent-orchestration.md`, `../SKILL_ROUTING.md`.

Adapted in original wording from the workflow ideas in
Magistairs/The-Game-Making-Agent (Apache-2.0 with Commons Clause).
This is a process adaptation, not a dependency on that project or any specific agent runtime. Available subagents or delegated workers, repository tools, and build/test/screenshot commands provide the required capabilities.
Do not vendor TGMA code. Games, code and assets made with this workflow are ours.

Core idea: **the user designs and decides; agents deliver small, tested,
playable changes in the background.** Never one giant prompt-to-game build.

## Contents

## Fast route

Index: `skills/INDEX.md`. Dispatch/agents → `agent-orchestration.md`. Roadmap/scope → `planning-roadmap-merge.md`. QA/release → `release-qa-merge.md`. Skills find/merge/dedupe → §0 + `continuous-improvement-merge.md`. Game canon/specs → project skill (Eclipsia: `eclipsia_game_dev`). Map layout → `level_design`. APK → `unity_android_game_builds`.

- [0. Skill check before action (process first, user highest)](#0-skill-check-before-action-process-first-user-highest)
- [1. Onboard once per game (designer + user)](#1-onboard-once-per-game-designer-user)
- [2. Phases and milestones (designer proposes, user gates)](#2-phases-and-milestones-designer-proposes-user-gates)
- [3. Tickets: the unit of work](#3-tickets-the-unit-of-work)
- [4. The seven roles (available subagents or delegated workers)](#4-the-seven-roles-available-subagents-or-delegated-workers)
- [5. Ticket pipeline (local CI/CD, portable workflow)](#5-ticket-pipeline-local-cicd-portable-workflow)
- [6. Present: the user's review point](#6-present-the-users-review-point)
- [7. Specialist teams](#7-specialist-teams)
- [8. Release gate](#8-release-gate)
- [Anti-patterns (learned the expensive way)](#anti-patterns-learned-the-expensive-way)
- [Available connectors](#available-connectors)
- [Alternatives for better results](#alternatives-for-better-results)
- [Reference](#reference)


## 0. Skill check before action (process first, user highest)

Adapted in original wording from obra/superpowers `using-superpowers`
(MIT, Jesse Vincent; see `THIRD_PARTY.md`). No router, plugin, or
install — the active agent environment's skill discovery and file-reading capabilities are the mechanism, and no
skill overrides system/developer instructions or safety rules.

- Before responding, asking a clarifying question, exploring files, or
  acting: check whether a skill plausibly applies to the task. If one
  might, search for and read the current version first; if it turns out
  not to fit, drop it and proceed. Name the skill being used and why
  when that is material to the user or to a subagent brief.
- Process skills first, implementation skills second: brainstorming /
  planning / systematic debugging / review decide *how* to approach the
  work; domain skills (art, combat, Unity, level design) then guide
  execution. "Build X" → plan/brainstorm check before building;
  "fix this bug" → debugging discipline before editing.
- If the skill has a checklist, turn it into ticket/todo items and work
  them in order rather than holding it in memory.
- Rationalisations that mean "check anyway": "just a simple question",
  "need context first", "explore the codebase first", "I remember this
  skill", "this doesn't count as a task", "the skill is overkill",
  "I'll just do this one thing first". Questions and exploration are
  tasks; skills often say how to explore.
- Priority order: system/developer instructions and safety, then the
  user's explicit instructions (highest workspace authority — a user
  "stop / don't build / don't use TDD" beats any skill), then skills,
  then default habits. User instructions say *what*; skills say *how* —
  a short user request is not permission to skip the workflow, and a
  skill is never permission to exceed the user's scope, publish, spend,
  or install anything.

### Finding/creating/improving skills

Detail: `skill-meta.md` (open only for skill work). Core: search by task, vet licence/fit/capabilities, selective merge of gaps only in own wording, no wholesale installs/routers; auto-merge missing useful skills without asking (standing rule) — but changing existing approved rules/canon still needs the user's approval.

### Canonical owners (dedupe audit, 2026-12-26)

Same rule in two skills drifts. Full rule lives with its owner; other
skills keep a one-line pointer plus only their domain delta (numbers,
names, thresholds). Current building state lives in roadmap/status,
never embedded in a skill.

| Topic | Owner | Others keep |
|---|---|---|
| Tickets/roles/review/gates/skill-merge | game_making_workflow | domain acceptance checks |
| Canon/specs/balance/art identity/perf budgets | eclipsia_game_dev (+ gdd-canon/docs win) | generic principles |
| Level/greybox/camera/streaming/POI method | level_design | Eclipsia layout specifics |
| Android packaging/updater/build presentation | unity_android_game_builds | publish go, Gate criteria |
| Installed-app routing | eclipsia_game_dev device-evidence §3 + tools/APPS.md | evidence-names-gate rule |
| QA method (blind/exploratory/triage) | game_making_workflow | POCO profile, spatial diagnosis |
| Release channel/secret-licence policy | game_making_workflow | updater mechanics (UNI), manifest (ECL) |
| Discipline-specific quality evidence | quality-gates.md | domain-specific thresholds and fixtures |
| Visual regression capture/compare method | visual-regression.md | domain-specific capture fixtures and expected results |
| Asset lifecycle/status/provenance | asset-lifecycle.md | asset-type technical fields and production rules |
| Research/decision/evidence language | agent-decision-protocol.md | domain expertise and project authority |

Which QA method when: deterministic rules/fixtures → scripted autotest/tick fixtures; save/parser/state invariants → property/fuzz (eclipsia device-evidence merge); unaided comprehension/first-run → blind playtest (`blind-playtest-merge.md`); new/risky surface hunting → exploratory charter (`final-gap-story-workflow.md`); UI layout/accessibility → visual capture matrix (eclipsia design-specs/ui-systems-specs); visual regression → golden screenshots (`release-qa-merge.md`); perf/thermal verdict → POCO device evidence/soak, never emulator/headless; acceptance vs ticket → independent reviewer. Pick by question asked, not habit; a pass in one method proves nothing about another.


## 1. Onboard once per game (designer + user)

Record in one short project doc (keep it short — doc piles waste tokens):

- Pitch in one sentence, core loop (what the player does every 5–10 seconds)
- Pillars (3–5), audience, platform/device, engine, art direction or "placeholders"
- Hard out-of-scope / parked / scrapped list — agents must not reintroduce these
- First playable milestone with testable goals
- Build, test, headless-play and screenshot commands that actually work here
- Release route and merge policy (what needs user approval vs auto-merge)
- Locked decisions with who decided and when; open decisions (max 3 at a time)

Brainstorming is not a build go-ahead. "Stop / don't build" stops work at once.

## 2. Phases and milestones (designer proposes; user gates publish/spend/delete/canon, QC gates asset final)

Phases: definition → prototype → production → expansion (optional) →
release → live updates.

- Each milestone = a playable result, not a pile of features.
  Example: "move + dodge + one spell + one enemy feels fluid on the phone."
- Milestone has testable goals and a measurable gate
  (device screenshot, FPS after thermal soak, loop completable unaided, …).
- Designer proposes the next milestone's tickets from the roadmap;
  the user approves, cuts, or reorders before agents start.
- User may play the milestone build and decide advance/iterate/scrap, and any user rejection reopens work — but asset final promotion does not await a user verdict: independent QC (consistency+QC+playtest, device where applicable; maker never checks own work) decides final, and the user is informed with evidence.
- Keep the roadmap doc (and any roadmap Space/page) updated whenever
  something finishes or is added. Published version ≠ local version; label both.
- Planning detail: `planning-roadmap-merge.md` in this folder — roadmap
  traces to approved sources and invents nothing, playable-increment
  phrasing, riskiest question first, MoSCoW + pre-agreed cut triggers,
  feature inventory fields, STATE digest inside the one roadmap,
  vertical-slice validation, stable IDs/tombstones, slice audit,
  velocity-based estimates. For
  Eclipsia, doc 06 is the only roadmap (edit first, then mirror); never
  a parallel roadmap/sprint doc and never a Phase 0 restart.

## 3. Tickets: the unit of work

Every change is a ticket, small enough for one agent in one pass.
Split large requests before starting; never compare/estimate them whole.

Ticket template: `templates/ticket.md`. Minimum fields:

- Goal in player terms + acceptance checks (how we know it works)
- Source authority: which doc/decision/canon label authorises this, at
  what revision — proposals are not canon until approved
- Files/folders in scope; files explicitly out of scope
- Dependencies and approvals needed before READY (other tickets, user
  decisions, paid/licence deps, device access)
- Constraints from the project doc (parked/scrapped list, performance budget)
- Validation layers that apply, scaled by risk: static/editor checks,
  unit/EditMode, PlayMode/headless play, manual/visual screenshot,
  target-device build + thermal/FPS — name commands for each layer used
- Rollback: how this change is undone (revert commit, restore asset,
  save migration back) if it fails review or playtest
- Evidence required to call it done, plus tests not run / limitations
  to be declared in the report — unrun checks are stated, never implied
- Risk flags: save format, updater, permissions, network, licences, secrets

Rules:

- Only approved tickets run. Queueing a ticket ≠ approving a release.
- One ticket = one isolated slice: disjoint files per parallel agent,
  one named integrator who merges, compiles and resolves conflicts.
  Use a git worktree/branch per ticket when tickets touch overlapping code.
- Scripted/zero-token steps where possible: dependency checks, test runs,
  merge-rule checks, status-file refreshes, patch/manifest generation.
  Coordination by script/file, not by an agent re-reading the whole chat.
- Small starting context per agent: ticket + relevant files only,
  not the full design archive. Reviewers get read/search tools, not write.

## 4. The seven roles (available subagents or delegated workers)

Spawn roles as subagents; one agent may hold a role per ticket.
Keep roles separate where independence matters (implementer ≠ reviewer).

| Role | Job | Output |
|---|---|---|
| **Implementer** | Build the ticket, write/update its tests | Diff + test results + screenshots |
| **Reviewer** | Independently check diff vs ticket acceptance | Pass / send-back with exact failures |
| **Security** | Sensitive tickets + periodic repo scan: secrets, tokens, licences, asset provenance, updater/signing, permissions, unsafe downloads | Block or clear, with evidence |
| **Playtester** | Play headlessly / scripted input, capture screenshots/logs, file bugs with evidence | Bug tickets, not opinions |
| **Gardener** | Tech debt, dead code, slow tests, stale docs, duplicated assets | Small cleanup tickets, ranked |
| **Designer** | Propose milestone features, keep design docs/roadmap in sync, guard scope | Ticket proposals + doc updates |
| **Improver** | Turn feedback, rejected changes and repeated failures into proposed rule/skill updates | Rule proposals for user approval |

Role briefs: `templates/roles.md`.

## 5. Ticket pipeline (local CI/CD, portable workflow)

```
approved ticket
  → isolated branch/worktree + disjoint file ownership
  → implementer builds + writes tests
  → build + tests + headless play + screenshots (scripted where possible)
  → reviewer checks acceptance independently
  → security check if flagged (or periodic scan)
  → integrator merges per merge policy
  → playable build + short report to user
  → user plays → accept / send back with feel feedback as a new ticket
```

- Packaging gate: throwaway device package early + frozen build state — method owned by `unity_android_game_builds` SKILL.md; here only the gate: no milestone/demo claim while packaging unproven.
- Engine switches get a decision gate before any migration: research,
  a same-slice device benchmark and a proven package build in the new
  engine first, with source assets kept engine-agnostic so the choice
  stays reversible until the gate passes. Do not migrate production,
  then research whether the switch was right.
- Failed checks send the ticket back for fixes; do not merge on compile alone.
- Proof annotations: every acceptance claim in a handoff carries its
  proof kind inline — `[ran: <command> → <result>]`, `[seen: capture]`,
  `[device: <model, numbers>]`, or `[unproven: <why>]`. A claim with no
  annotation is treated as unproven by the reviewer, however confident
  the prose around it; "should work" is an annotation of absence.
- Mutation check for test-bearing tickets: before calling tests done,
  break the thing on purpose once (invert the condition, drop the
  guard) and confirm a test actually fails, then revert. A suite that
  stays green under the mutation proves nothing about the change.
- Iteration budget: a ticket gets a stated number of fix rounds
  (default 3) against the same acceptance checks. Exhausting it is a
  rethink trigger, not a fourth identical round: stop, re-read the
  ticket/assumptions, and send the user/designer the choice — re-scope,
  split, or scrap — with what each round taught. Silent loop-until-green
  burns budget and hides a wrong premise. (Distilled from
  awesome-gamedev-agent-skills, Apache-2.0, commit 2edd54a; see the
  eclipsia_game_dev skill's `THIRD_PARTY.md`.)
- Screenshots/logs/device results are truth; agent claims and estimates are not.
  Measure FPS thermally soaked on the real device; never trust agent perf claims.
- Test budget scales with change size: tiny ticket, tiny test set;
  save/updater/engine changes get the full gate.
- Publishing, uploads, payments and store actions always need explicit
  user go, even when ticket work is pre-approved. (Eclipsia exception,
  Neonyne 2026-12-26: GitHub auto-upload of game/docs/skills/story/tools
  to `iNeonyne/Eclipsia` hourly + after milestones without asking, after
  a `gitleaks` secret audit; publish/APK release still needs explicit go.)
- Installed free apps are part of the pipeline, not optional extras
  (Eclipsia, Neonyne 2026-12-26). Canonical routing: eclipsia_game_dev
  `../eclipsia_game_dev/device-evidence-and-property-testing-merge.md` §3; versions/paths/
  licences in `~/workspace/tools/APPS.md`. Ticket evidence names the
  app gate run or why it was skipped.
- Respect plan/token budget: parallelise independent tickets, batch renders,
  low-sample previews first, no polling loops, no progress spam —
  milestone updates and blockers only, plus any live status page the user asked for.
- Workflow optimisation detail: `workflow-optimize-merge.md` in this
  folder — dependency layers with pipeline-by-default / barrier-only-
  when-earned, feedback-loop-first debugging (one red-capable check
  before any fix), and review priority (risk order, severity ×
  confidence, precision over volume). Open it before dispatching
  parallel agents, debugging a defect, or reviewing a change.



### Quality and evidence routes

- Discipline-specific acceptance: `quality-gates.md` — open when writing ticket acceptance or deciding what evidence a discipline needs.
- Visual regression: `visual-regression.md` — open for sprite, animation, UI, camera, environment, rendering or composition changes.
- Asset lifecycle and provenance: `asset-lifecycle.md` — open when creating, integrating, reviewing, promoting or retiring production assets.
- Agent decision discipline: `agent-decision-protocol.md` — open before research-heavy, ambiguous, cross-discipline or improvement work.
- These documents define shared process. Domain skills own project-specific thresholds and technical rules; do not duplicate them here.

### Lifecycle, immutable review, change control

Detail: `review-lifecycle.md` (open before review/change-control tickets). Core: review a frozen revision, reviewer independent of implementer, main agent addresses findings before DONE.

## 6. Present: the user's review point

After each milestone (or on request), present in one short message:

- What is playable now, version, where to get it (never APK in chat if user said so)
- Tickets done / sent back / blocked, with evidence links (screenshots, tests)
- Decisions needed (max 3), each with checked options prepared in advance
- Known broken / untested, honestly labelled
- Next proposed milestone tickets, ready to approve or cut

## 7. Specialist teams

Eight teams (Neonyne, 2026-12-26), coordinator-assigned per ticket;
maker never checks their own work. Detail + tables: `teams.md`
(code, level, story, audio, QA, release, improver) and `art-team.md` (art);
paste-ready briefs: `templates/roles.md`.

| Team | Pipeline |
|---|---|
| **Art** | Descriptor → Concept → Makers → Consistency → QC → Integrator → Playtest |
| **Code** | Spec → Implementers → Reviewer → Integrator → Playtest |
| **Level** | Descriptor → Greybox → Playtest → Dressing (art team) → QC |
| **Story** | Canon check → Writer → Continuity → Integrator → Playtest |
| **Audio** | Descriptor → Concept → Composer + SFX → Consistency → QC → Integrator → Playtest |
| **QA** | Planner → Runner → Triager → Reviewer (gate verdict; never fixes own findings) |
| **Release** | Builder → Security → Device → Publisher (prepared, explicit go to send) |
| **Improver** | Scout → Ideator → Challenger → Prototyper → Handoff → Verifier (cross-cutting: ranked ideas/improvements for the other teams, background, never blocks or implements in their domain) |

## 8. Release gate

- Version in app name/filename if the user wants it; changelog from tickets.
- Updater: two-version proof + measured download bytes — method owned by `unity_android_game_builds` SKILL.md; release gate requires its evidence attached.
- Secret/licence scan of anything published; never publish build logs,
  licence files, tokens, or store-bought asset files.
- Roadmap/status pages updated to the actually-published version only.
- Storefront/trailer/press preparation: read
  `publishing-store-merge.md` in this folder before any public
  page, screenshot set, trailer, key art or press kit — GitHub
  is the storefront until the user chooses a channel, separate
  explicit go per channel/version, real-gameplay truthfulness,
  10-second test, Play items parked until chosen.
- Privacy/age-rating/ASO/outreach/beta/triage/UI-test/
  screenshot-regression/memory-profiling detail:
  `release-qa-merge.md` in this folder — data inventory
  before forms, honest rating answers, versioned listing
  metadata, prepared-never-sent outreach, beta as a question
  with exit criteria, severity×frequency triage, flake
  quarantine, golden-screenshot review, device snapshot pairs.
- IP/trademark, contracts, budgeting, CI/CD, Git/LFS, backup/
  disaster recovery, security audit: `ops-legal-merge.md` in
  this folder — IP register + clearance before naming,
  written agreement before collaborator work, range budgets
  with assumptions, CI lanes (branch/nightly/release) with
  pinned versions and secret-store signing, LFS patterns
  before binaries, 3-2-1-1-0 with restore drills, scanner-
  first audits that never print secrets. Not legal advice;
  binding decisions go to a qualified professional.
- Blind playtest: read `blind-playtest-merge.md` in this folder
  before any black-box tester run — fresh screen-blind agent,
  diary/tags, stuck/quit protocol, screenshot-latency handling,
  arsenal/lessons, friction ranking, preflight validity. Never
  if building is currently stopped (check roadmap/status); emulator
  is never a device verdict.

## Anti-patterns (learned the expensive way)

- Scope creep one prompt at a time; feature freeze until device playtest.
- 30-doc design piles and bloated rules files — short, version-locked docs win.
- One integrator missing → parallel agents colliding on the same files.
- Trusting agent FPS/quality claims without screenshots or device numbers.
- Reintroducing scrapped features (parked list is binding).
- Building a prototype the user did not approve, or publishing without a go.
- Discovering at the end that device packaging fails, or packaging while
  fix agents are still editing the same project.
- Presenting placeholder, mock or mismatched-cast art as finished
  production work, or leaving the user to spot the mismatch.

## Available connectors

- Use `the available connector-discovery mechanism` to find other connectors and `the available skill-discovery mechanism` to find related skills.

- If nothing here fits, look on the web for a maintained API or MCP server and set it up with [Custom Connectors and MCPs](/opt/muse/skills/custom-connector-setup/SKILL.md), or build a custom connector.

## Alternatives for better results

- Prove feel and performance with a smaller playable slice before building the full feature set, when that is the open question.
- Script the repeatable checks, such as builds, tests, screenshots and status refreshes, so agent time goes on judgement rather than polling.

## Reference

- `templates/ticket.md` in this folder: the ticket form with goal, acceptance checks, scope and risk flags. Open it with the available file-reading tool when writing a ticket.
- `templates/milestone.md` in this folder: the milestone form with playable result, gate, tickets and presentation. Open it with the available file-reading tool when proposing or presenting a milestone.
- `templates/roles.md` in this folder: briefs for the generic roles plus art/code/level/story/audio/QA/release/improver team roles. Open it with the available file-reading tool when spawning role subagents.
- `teams.md` / `art-team.md`: specialist team pipelines (§7). Open before dispatching a team ticket.
- `team-gaps-merge.md`: per-team gap detail (colour script/set dressing/creature, settlement layout, spatial audio/layered SFX/score review, UTF/analyzers, perf-regression/accessibility-audit/lifecycle QA, Ink mechanics, licence map/APK trust/content advisory, improver eval/premortem/post-mortem). Open the owning team's section on team tickets.
- `templates/review-handoff.md`: frozen-revision handoff to the reviewer. Open it when requesting review.
- `templates/review-report.md`: reviewer verdict/findings form. Open it when reviewing.
- `templates/decision-record.md`: lasting design/architecture decisions with options and approval. Open it when recording a decision.
- `templates/tool-evaluation.md`: package/tool adoption check (maintenance date, security, alternatives, removal, fork delta). Open it before adding a dependency.
- `planning-roadmap-merge.md`: planning detail; open when planning a phase/milestone (§2).
- `publishing-store-merge.md`: storefront/trailer/press preparation. Open it before any public page or release material (also pointed to in §8).
- `blind-playtest-merge.md`: black-box tester method. Open it before any blind playtest run (also pointed to in §8).
- `release-qa-merge.md`: release/QA detail; open before store forms, outreach, beta, QA gate (§8).
- `workflow-optimize-merge.md`: dispatch/debug/review detail; open before those (§5).
- `ops-legal-merge.md`: IP/legal/CI/backup/security detail; open before those (§8).
- `batch1-community-merge.md`: community/trailer detail; open before trailer/community/devlog work (§8).
- `THIRD_PARTY.md`: sources/licences for the adaptations above. Open it when crediting or re-checking a source.
- `final-gap-story-workflow.md`: localization process, exploratory QA charters, post-launch support. Open before localization, QA charter, or support planning.
- `continuous-improvement-merge.md`: improvement loop; open at milestone close/failure/tool adoption.
- `agent-orchestration.md`: dispatch/status rules; open before dispatching or reporting status.
- `game-creator-merge.md`: agent-readable state snapshot beside screenshots, scripted input replay for QA/promo, one-highest-impact improve pass. Open before headless QA/promo capture or an improve pass.
- `agents-md-merge.md`: minimal high-signal AGENTS.md creation/audit, exact tested commands, reference-don't-embed. Open when creating/updating AGENTS.md.
