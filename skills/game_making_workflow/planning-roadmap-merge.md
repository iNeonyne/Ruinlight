# Planning / roadmap selective merge (2026-12-26)

Distilled in own wording, gaps only, from production-planning,
vertical-slice-roadmap-planner and roadmap-planner (sources/licences in
the Eclipsia skill's `THIRD_PARTY.md`), plus the 2026-12-26 gap pass:
milestone-planning STATE digest, vertical-slice validation, and
stable-ID tombstones (sources/licences in this folder's
`THIRD_PARTY.md`). No install, router, sprint machinery, or second
roadmap. Existing workflow rules win conflicts.

## Where a plan lives

- A roadmap organises approved vision; it is not an implementation guide
  and never invents features. Every line traces to a canon/GDD/decision
  source with its label; anything untraced is a proposal for the user,
  not a plan item.
- For Eclipsia the only roadmap is handoff doc 06
  (`06_ROADMAP_AND_ACCEPTANCE.md`); edit it first, then mirror to
  `~/workspace/ruinlight-design/roadmap.md`. Planning work updates doc 06
  in place — it never creates a parallel roadmap file, sprint doc, or
  workflow-state file, and never restarts at Phase 0/prototype. Current
  position is read from doc 06 + live status (Phase 1A gate), not from a
  lifecycle detector.
- Detail lives in tickets/specs, not the roadmap. A roadmap entry is
  high-level: purpose, playable result, dependencies, gate.

## STATE digest (inside the one roadmap, never a second file)

Cold-start cost is the enemy: an agent picking work up after a context
reset should orient in under a minute without re-reading history.

- Keep a short digest block at the top of the existing roadmap/status
  surface (for Eclipsia: top of doc 06, mirrored with it; live detail
  stays in PROGRESS/CHANGELOG). It is not a new `STATE.md`, milestone
  folder tree, or workflow-state file — the no-second-roadmap rule
  above still wins.
- Contents, and nothing else: current position (phase/gate, what is
  in flight), the last three to five decisions that still bind, open
  blockers with owners, deferred/known-gap count with a pointer, and
  a "stopped at / next up" line naming the next unit of work in words,
  not just a path.
- Hard size cap (~100 lines, aim far less). It is a digest, not a log:
  when it grows, prune superseded decisions and move history to the
  changelog/summaries; never let it accrete session narrative.
- Read it first when planning or resuming; update it in the same pass
  that completes a plan/ticket batch or changes a blocker — a stale
  digest is worse than none, because agents trust it.
- If digest and roadmap body disagree, the body/gate evidence wins;
  fix the digest in that pass and note the drift.

## Ordering rules

- **Playable increments, not systems.** Each milestone/sprint-sized chunk
  is phrased as something the player can do and the user can judge by
  playing ("player can cross the battlefield, unlock Dawnbrand, reach the
  sanctuary"), never "implement streaming system".
- **Riskiest question first** inside a phase: the chunk that could kill
  the phase (camera follow, clipping, POCO thermals, packaging) is
  scheduled and proven before content that depends on the answer.
- **Dependencies before priority theatre:** foundation before features
  that use it, content may run parallel to systems only where files are
  disjoint, polish after the loop works. If the source doc already gives
  a phase structure, keep it; do not re-phase for tidiness.
- **Visible proof early, honestly labelled:** greybox/layout/camera proof
  before production art spend where layout is the open question; concept
  picture before a batch where look is undecided. This never means
  placeholder art as the deliverable when production quality was asked
  for, and never hardcode-now-extract-later for save/canon/combat data.

## Scope triage (MoSCoW + cut ledger)

Classify each candidate feature before it enters a milestone:

- **Must** — the gate fails without it.
- **Should** — important, gate survives a slip.
- **Could** — only if Must/Should are proven early.
- **Won't (this milestone)** — parked/scrapped list; agents must not
  reintroduce.

For every Should/Could item that could be cut under pressure, record a
**cut trigger** in advance: the observable condition (gate evidence
missing, thermal budget missed, iteration budget exhausted) and what
drops first. Cuts are decided while calm, not mid-crunch. Cutting a Must
is a scope change needing user approval, recorded as a decision.

## Feature inventory fields

When extracting a phase from a GDD/doc, list each item with: type
(new / refactor / polish / content-assets / integration), priority
(MoSCoW), source reference, dependencies, and whether it needs a
detailed spec before implementation (complex system, open design
decision, or acceptance criteria in the source). Preserve source
priorities; flag, don't silently change, any reprioritisation. Asset
needs (art/audio/data) are extracted alongside features with the phase
that needs them, so production is never surprised by a missing set.

## Vertical slices (phases cut through, never across)

- A phase/milestone is a vertical slice: a player-visible capability
  end to end (input → rules → presentation → save/feedback), not a
  horizontal layer ("all models, then all UI, then all audio").
  Horizontal work is allowed only as a named enabler inside a slice
  whose playable result still lands.
- Red flags when adding a phase: horizontal-layer name, setup-only
  ("scaffold X"), or continuation-of-previous ("more of phase 2").
  Any of these means re-slice around a playable outcome before it
  enters the roadmap. If the roadmap grows past roughly ten phases
  for one milestone, the milestone is too big — split the milestone,
  do not pad the list.
- Each slice states a falsifiable validation question before building:
  player experience ("starting from nothing, reaches/feels X within
  N minutes unaided") and build feasibility ("one such loop in X days
  at representative quality"). Both halves matter; a slice that only
  proves it is fun, or only that it is buildable, has not validated.
- Cut content, not quality, to fit the slice: a low-quality slice
  cannot validate production feasibility or velocity. Scope creep
  ("just one more system") is cut or deferred with a tombstone/parked
  entry, never absorbed silently. Hard time box; overrun means the
  scope was wrong — stop and reassess, including a sunk-cost
  checkpoint part-way: if the full loop is not demonstrable by then,
  surface it instead of iterating quietly.
- Verdicts are explicit: proceed / pivot / kill / **not assessed**.
  An unplayed slice (nobody completed the loop from scratch) is not
  assessed and is never recorded as proceed; known-failing outranks
  unassessed because it is actionable. Record measured velocity
  (actual days/tickets per loop) — that, not the estimate, feeds the
  next roadmap revision.

## Stable IDs and tombstones

- Roadmap milestones, chapters, quests, requirements and tickets that
  other docs/commits/tickets cite get an ID assigned once, in creation
  order. IDs are never renumbered, reused, or reordered by number;
  reprioritising changes line order only. A new ID is highest-ever
  (retired included) plus one.
- Removed or replaced items keep their ID as a tombstone in place:
  struck-through name, dropped/retired date, one-line reason, and a
  pointer to the replacement if any. Never delete silently — a
  dangling citation must resolve to "dropped because…", not to
  nothing or, worse, to a different item that reused the number.
- Splitting an item keeps the parent ID and adds children
  (`X-7` → `X-7.1`, `X-7.2`); merging keeps one survivor ID and
  tombstones the rest pointing at it. Rewrites may change vision and
  wording, but an existing ID keeps its meaning or becomes a
  tombstone — it never quietly becomes a different milestone.
- Cite IDs, not paraphrases, in tickets/commits/reports
  (`Roadmap: <id>`), so progress checks can collect evidence per ID.
  Periodically drift-check: every live ID has evidence or an owner,
  no live work cites a retired/unknown ID, tombstones carry reasons.
  A checked box alone is not evidence; gate status/artefacts are.

## Slice audit

Before calling a vertical slice / gate build complete, audit against:
one complete playable loop end-to-end unaided, the core cast/enemy set
at production quality where required, HUD/menus/save-load present,
audio wired (not just files present), frame budget proven on the target
device after thermal soak, and known issues labelled. A slice that only
proves systems in isolation has not passed; the audit is about the
joined-up player experience. (Eclipsia Gate 1A criteria in doc 06 are
the concrete instance; this audit never weakens them.)

## Estimates and buffers

- No fixed month/week templates imported from other projects. Estimate
  from this project's measured velocity (tickets actually completed,
  build/test cycle times) and state the basis; an estimate with no basis
  is labelled a guess.
- Keep explicit buffer before any externally fixed date (publish,
  device test window) sized by the riskiest unproven item, not a flat
  percentage.
- Track burndown as gates passed / evidence attached, not features
  started. "90% done" without a playable increment is not progress.

## Rejected from sources

Fixed prototype→slice→production month ranges and sprint counts,
console certification buffers, lifecycle-state files and Phase 0 design
pipelines, per-agent directory ownership tables and named agent rosters,
hardcode-first/placeholder-sprites-first ordering, mandatory user review
pausing all agents every sprint (user gates milestones and major
decisions; routine approved-roadmap tickets flow), separate
prototype/slice/production roadmap files, monetisation/KPI planning.
From the gap pass also rejected: `docs/milestones/<milestone>/` folder
trees with separate ROADMAP/STATE/ISSUES/PLAN/SUMMARY files, XML plan
bodies and wave frontmatter as mandatory format, checkpoint/review-queue
machinery, Keystone `/keystone:*` commands, diff-then-yes gate for every
roadmap write (user gates milestones/scope, routine updates flow),
director-gate/session-state files, prototype-directory header stamps,
and any install/router.
