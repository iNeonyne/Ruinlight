# Review report: <ticket title>

- **Ticket:** <ID>
- **Reviewed revision:** <exact commit/patch from the handoff — verdict covers only this>
- **Reviewer:** <agent> · **Date:** <YYYY-MM-DD>
- **Verdict:** APPROVE | APPROVE_WITH_NOTES | CHANGES_REQUIRED | UNVERIFIABLE

Missing or insufficient evidence means UNVERIFIABLE, never approval:
name exactly what is missing below. Do not edit or fix the work.

## Acceptance checks
| Check | PASS / FAIL / UNVERIFIABLE | Evidence / reason |
|---|---|---|
| | | |

## Findings
One block per finding; blockers first.

### <ID> — BLOCKER | MAJOR | MINOR | NOTE
- **Location:** <file + symbol/region, or scene/object>
- **Evidence/repro:** <steps, log, screenshot, test output>
- **Impact:** <what breaks or which check/canon rule it violates>
- **Required correction:** <what must change; suggestions labelled as such>

## Scope and safety
- Unrelated/out-of-scope changes? Canon or parked-list violations?
- New dependencies, licences, secrets, permissions, network calls?
- Serialised-asset / `.meta` / GUID / save-compatibility risk?
- Unreported assumptions or limitations?

## Evidence assessment
- Checks independently re-run: <commands + results>
- Evidence inspected: <test output, screenshots, device numbers>
- Evidence gaps: <what is missing and why it matters>
- Proof annotations: each acceptance claim tagged `[ran: …]`,
  `[seen: …]`, `[device: …]`, or `[unproven: …]`; list any claim the
  handoff left unannotated — it counts as unproven, not as passed.
- Mutation check (test-bearing tickets): what was deliberately broken,
  which test failed as a result, and confirmation it was reverted;
  "not done" is a finding, not a blank.
- Iteration budget: fix round <n> of <budget>; if exhausted, verdict
  must name the rethink choice (re-scope / split / scrap) instead of
  requesting another identical round.

## Risk summary
Regressions · architecture/data ownership · performance/memory ·
content/canon consistency · documentation. One line each, or "none found".

## Final rationale
<Why this verdict, in a few sentences. Fixes require a new revision and
re-review; approval does not transfer to later revisions.>
