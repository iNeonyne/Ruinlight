# Game Making Workflow (TGMA-adapted for Muse)

Adapted in original wording from the workflow ideas in
Magistairs/The-Game-Making-Agent (Apache-2.0 with Commons Clause).
This is not that plugin and needs no Claude Code plan: Muse subagents,
Git/GitHub, and headless build/test/screenshot commands do the same jobs.
Do not vendor TGMA code. Games, code and assets made with this workflow are ours.

Core idea: **the user designs and decides; agents deliver small, tested,
playable changes in the background.** Never one giant prompt-to-game build.

## Contents

## Fast route

Index: `~/workspace/custom-skills/INDEX.md`. Dispatch/agents → `agent-orchestration.md`. Roadmap/scope → `planning-roadmap-merge.md`. QA/release → `release-qa-merge.md`. Skills find/merge/dedupe → §0 + `continuous-improvement-merge.md`. Game canon/specs → project skill (Eclipsia: `eclipsia_game_dev`). Map layout → `level_design`. APK → `unity_android_game_builds`.

- [0. Skill check before action (process first, user highest)](#0-skill-check-before-action-process-first-user-highest)
- [1. Onboard once per game (designer + user)](#1-onboard-once-per-game-designer-user)
- [2. Phases and milestones (designer proposes, user gates)](#2-phases-and-milestones-designer-proposes-user-gates)
- [3. Tickets: the unit of work](#3-tickets-the-unit-of-work)
- [4. The seven roles (Muse subagents)](#4-the-seven-roles-muse-subagents)
- [5. Ticket pipeline (local CI/CD, Muse edition)](#5-ticket-pipeline-local-cicd-muse-edition)
- [6. Present: the user's review point](#6-present-the-users-review-point)
- [7. Art and audio companions (adapted)](#7-art-and-audio-companions-adapted)
- [8. Release gate](#8-release-gate)
- [Anti-patterns (learned the expensive way)](#anti-patterns-learned-the-expensive-way)
- [Available connectors](#available-connectors)
- [Alternatives for better results](#alternatives-for-better-results)
- [Reference](#reference)


## 0. Skill check before action (process first, user highest)

Adapted in original wording from obra/superpowers `using-superpowers`
(MIT, Jesse Vincent; see `THIRD_PARTY.md`). No router, plugin, or
install — Muse's own skill search/reading is the mechanism, and no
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

### Finding a skill we don't have yet

Adapted in original wording from SkillMD `find-a-skill` (MIT; see
`THIRD_PARTY.md`). No `npx`/MCP install machinery — Muse's own skill
search, web search, reading, and selective merge are the mechanism.

- Search by the task to be done ("fill PDF forms", "write Playwright
  tests"), not by a tool name guessed in advance.
- Vet the 3–5 most relevant matches before suggesting any. Drop a
  candidate if: it covers the topic but not the actual job (a narrow
  skill that does exactly the job beats a popular general one); it
  asks for capabilities the job doesn't need (scripts, network calls,
  secret access — a writing guide that reads secrets, or a formatter
  that calls the network, is a skip); or its origin is unclear
  (prefer verified, licensed, with a source repo that can be linked).
- Standing rule (Neonyne, 2026-12-26): auto-merge a clearly needed,
  non-duplicate gap without asking — licence-checked, gaps only, own
  wording, credits in THIRD_PARTY.md, reported after. Ask first only
  for paid/spend, scripts/network/secrets beyond the job, unclear
  licence, or a weak/ambiguous match (then show 1–3, one line each).
  This section is the canonical rule; other files point here.
- If nothing passes, say so and do the task without a skill rather
  than installing or merging a weak match.

### Creating or improving our own skills

Adapted in original wording from Anthropic `skill-creator`
(Apache-2.0; see `THIRD_PARTY.md`). Ideas only — no upstream
scripts, eval viewer, packaging, or CLI machinery.

- **Trigger description first.** The `description` is what gets a
  skill picked, so it carries both what the skill does and the
  specific contexts/phrasings that should trigger it — "when to
  use" buried only in the body does not trigger anything. Lean
  slightly pushy against under-triggering (name adjacent intents
  that still need the skill), but never overclaim: add near-miss
  exclusions where a neighbouring skill or plain tool is right.
  A skill's contents must match its description — no hidden
  capabilities the description doesn't declare.
- **Progressive disclosure, three levels.** (1) Name + description:
  always visible, keep it tight. (2) `SKILL.md` body: loaded on
  trigger, aim under ~500 lines — workflow, guardrails, and
  pointers, not the whole archive. (3) Reference/template files:
  loaded only when needed, each pointed to from the body with
  *when* to read it; a reference over ~300 lines gets a table of
  contents. Split by domain/variant so only the relevant file is
  read. Keep the body lean: explain *why* a rule exists instead
  of piling up rigid MUSTs, generalise from examples rather than
  overfitting to them, and cut lines that aren't pulling weight.
- **Eval A/B before calling a skill better.** Start with 2–3
  realistic prompts a user would actually type. Run each with the
  skill and against a baseline in parallel — no skill for a new
  skill, a snapshot of the old version for an improvement — same
  prompt and inputs both sides. Objectively checkable outputs get
  named assertions with evidence; subjective outputs (style, art,
  feel) get qualitative comparison and the user's verdict, not
  forced metrics. Read the runs, not just the outputs: assertions
  that pass either way prove nothing, high-variance results are
  flaky, and time/token cost counts against quality gained. For
  a rigorous "is v2 actually better", have an independent agent
  judge the two outputs blind. Iterate until the user is happy,
  feedback comes back empty, or progress stalls; only then widen
  the test set. Scale the eval to the change — a wording tweak
  does not earn a full benchmark, and repeated helper work across
  runs is a *candidate* for bundling, adopted only through the
  usual tool/licence check.
- **Trigger evals for the description itself.** When a skill
  mis-fires or never fires, test the description with realistic
  should-trigger and should-not-trigger queries — the valuable
  negatives are near-misses sharing keywords but needing
  something else, not obvious irrelevancies. Use substantive
  multi-step phrasings; one-step requests a plain tool handles
  are poor trigger tests either way. Prefer the description that
  wins on held-back queries, not just the ones it was tuned on.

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

## 2. Phases and milestones (designer proposes, user gates)

Phases: definition → prototype → production → expansion (optional) →
release → live updates.

- Each milestone = a playable result, not a pile of features.
  Example: "move + dodge + one spell + one enemy feels fluid on the phone."
- Milestone has testable goals and a measurable gate
  (device screenshot, FPS after thermal soak, loop completable unaided, …).
- Designer proposes the next milestone's tickets from the roadmap;
  the user approves, cuts, or reorders before agents start.
- User plays the milestone build and decides: advance, iterate, or scrap.
  Feel judgements ("too floaty", "too flat") are user calls, sent back as tickets.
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

## 4. The seven roles (Muse subagents)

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

## 5. Ticket pipeline (local CI/CD, Muse edition)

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
  ruinlight skill's `THIRD_PARTY.md`.)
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
  `device-evidence-and-property-testing-merge.md` §3; versions/paths/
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

### Lifecycle, immutable review, change control (scaled by risk)

Lifecycle: `PROPOSED → READY → IN_PROGRESS → IMPLEMENTED → VALIDATED →
REVIEW_PENDING → REVIEWED → OWNER_ACCEPTED → DONE`
(`CHANGES_REQUIRED` loops back to a fix revision).

- PROPOSED: scope/value described. READY: dependencies, acceptance
  checks, approvals resolved. IN_PROGRESS: one owner. IMPLEMENTED:
  changed, validation not yet claimed. VALIDATED: builder ran the
  documented checks, results attached. REVIEW_PENDING: frozen revision
  with an independent reviewer. REVIEWED: approved (notes allowed).
  OWNER_ACCEPTED: user decision recorded only where the project requires
  it (major direction/canon, paid deps, publish) — routine approved-
  roadmap tickets flow through without an approval bottleneck. DONE:
  docs/roadmap/state updated.
- Small low-risk tickets may collapse adjacent states, but record the
  state reached in the ticket/report. Risky tickets (save, updater,
  engine/packages, canon, release) skip nothing.
- Immutable review: freeze the exact commit/patch/revision; hand over
  ticket, changed files, validation evidence, limitations, tests not
  run, rollback (`templates/review-handoff.md`). Reviewer is read-only
  and not the implementer; a changed revision stops review and needs a
  new handoff. Findings cite file + symbol/region, severity
  (blocker/major/minor/note), evidence/repro, impact, required
  correction (`templates/review-report.md`). Verdicts: `APPROVE`,
  `APPROVE_WITH_NOTES`, `CHANGES_REQUIRED`, `UNVERIFIABLE` — missing
  evidence is UNVERIFIABLE, never approval, and the report names what is
  missing. Approval covers only the exact revision reviewed. Fixes are
  a new revision + re-review.
- Change control: out-of-scope work needs, by size, a documented minor
  adjustment (acceptance checks unaffected), a new ticket, or a
  user-approved scope change. Record what/why, affected
  specs/scenes/assets/saves, compatibility + test impact,
  migration/rollback, approver. Canon/major-direction changes always
  need explicit user approval and a doc update in the same change;
  record lasting choices in `templates/decision-record.md`.
- Dependencies/tools: evaluate before adopting
  (`templates/tool-evaluation.md`) — version/source, why built-in is
  insufficient, compatibility, licence, maintenance with date checked,
  security/supply-chain risk, alternatives, removal plan, fork delta vs
  upstream. Free-only and store-asset repo-exclusion rules from the
  project doc still bind; paid/licence-restricted needs user approval.
- Canon/status labels: keep the project's own labels (e.g.
  Confirmed/Working/Unresolved/Non-canon) and supplement, never
  replace, with OBSERVED (verifiable in repo/build/artifact now),
  REJECTED (declined; needs new evidence to re-propose), BLOCKED
  (waiting on a named input/approval/fix). Observed implementation is
  evidence, not canon.
- End-of-task evidence: ticket + lifecycle state, what/why, files
  touched, exact revision, checks run with commands/results, tests not
  run and why, limitations/unverified claims, reviewer verdict and
  user-approval state where applicable, risks/open decisions, next
  smallest step. Scale the paperwork to the risk.

## 6. Present: the user's review point

After each milestone (or on request), present in one short message:

- What is playable now, version, where to get it (never APK in chat if user said so)
- Tickets done / sent back / blocked, with evidence links (screenshots, tests)
- Decisions needed (max 3), each with checked options prepared in advance
- Known broken / untested, honestly labelled
- Next proposed milestone tickets, ready to approve or cut

## 7. Art and audio companions (adapted)

### Art team (Neonyne, 2026-12-26 — seven roles, every art batch)

Coordinator assigns these per batch; one agent may hold a role, but
independence holds: a maker never consistency-checks, QCs or
playtests their own batch. Pipeline order is the table order;
failures loop back to the owning role, never silently fixed downstream.

| # | Role | Job | Output / gate |
|---|---|---|---|
| 1 | **Descriptor** | Writes the detailed asset description/spec before anyone draws: purpose, lore/canon anchors, dimensions, PPU tier, pivot/footprint, palette semantics, states/frames, readability + QC acceptance, placeholder vs production label | Spec entry makers can build from without guessing; no spec, no batch |
| 2 | **Concept** | Concept picture(s) first when look is undecided — genuinely different variants that follow the lore, not recolours of one idea; pilot 3 for a set | Concept sheet for user verdict; batching only after sign-off |
| 3 | **Makers** | Produce the sprites/assets to spec + approved concept, disjoint files per maker, scripted/replayable generation where possible, source + licence recorded | Assets + metadata, labelled candidate until gates pass |
| 4 | **Consistency** | Owns the one style family across parallel makers: identity sheets/anchors, palette, pixel density/PPU tier, outline, light direction, proportions; side-by-side at same scale on white/light/dark/in-scene, actual size + enlarged | Pass, or exact drift list sent back to makers; no set is production without this |
| 5 | **QC** | Independent rubric grading (static): spec compliance, dimensions/pivot/import settings, palette rules, contrast/readability, file/metadata/licence completeness | Pass/fail per asset with evidence; fail = not final, not integrated as final |
| 6 | **Integrator** | Wires QC-passed assets into the game (one integrator, disjoint ownership), compile + validators, sorting/collision/footprint unchanged unless ticketed, honest candidate/final labels in code and docs | Integrated build + real in-game screenshot |
| 7 | **Playtest** | Plays the integrated result in context (distinct from QC's static check): phone-size readability in motion, sorting/occlusion/clipping walk-test, HUD overlap, telegraph clarity, feel; real screenshots/video only, never mock substitutes | Bug/feel tickets with evidence; user verdict still decides look/feel |

Role briefs: `templates/roles.md` (Art team section). Small batches
may merge Descriptor+Concept or QC+Playtest into one agent only when
that agent made none of the assets; Consistency stays separate
whenever more than one maker contributed.

- Art: concept picture first when look is undecided; user sign-off from a
  render/contact sheet before modelling a set. State in the ticket whether
  the set is placeholder or production, and label every image shown as
  concept, mock, contact sheet or in-game screenshot, placeholder or
  production, so the user never has to ask which it is. Per-character
  consistency is not enough: before a cast set is done, integrated or put
  in a final-assets viewer, check it as one style family side by side at
  the same scale (proportions, pixel density, outline, face language,
  palette, light) on white, light, dark and in-scene backgrounds. Sets made
  by parallel agents drift apart unless one agent owns that comparison.
  Scripted, replayable asset
  generation (e.g. Sculta for machines/props, Blender for rig/animation)
  beats one-off generated meshes. Record source + licence for every asset;
  free/CC0 only when the user set that rule, and only if it fits the game.
- Audio: local synth/CC0 SFX and music loops with licences recorded;
  no API key or paid service without user approval.
- Placeholders first is a valid order only when the ticket says so and
  the user has not asked for production assets: prove the loop greyboxed,
  art after the milestone gate passes. When production quality is the
  requirement, placeholder work is testing support, never the deliverable.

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

- Use `muse.connector_search` to find other connectors and `muse.skill_search` to find related skills.

- If nothing here fits, look on the web for a maintained API or MCP server and set it up with [Custom Connectors and MCPs](/opt/muse/skills/custom-connector-setup/SKILL.md), or build a custom connector.

## Alternatives for better results

- Prove feel and performance with a smaller playable slice before building the full feature set, when that is the open question.
- Script the repeatable checks, such as builds, tests, screenshots and status refreshes, so agent time goes on judgement rather than polling.

## Reference

- `templates/ticket.md` in this folder: the ticket form with goal, acceptance checks, scope and risk flags. Open it with `muse.read` when writing a ticket.
- `templates/milestone.md` in this folder: the milestone form with playable result, gate, tickets and presentation. Open it with `muse.read` when proposing or presenting a milestone.
- `templates/roles.md` in this folder: briefs for the implementer, reviewer, security, playtester, gardener, designer and improver roles. Open it with `muse.read` when spawning role subagents.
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
