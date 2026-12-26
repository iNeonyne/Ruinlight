# Lifecycle, immutable review and change control

> Moved verbatim from `game_making_workflow/SKILL.md` in the 2026-12-26 skills refactor (selective loading). Content preserved; this file is the canonical detail, SKILL.md keeps the stub.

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

