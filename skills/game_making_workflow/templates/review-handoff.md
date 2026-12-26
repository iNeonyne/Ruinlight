# Review handoff: <ticket title>

- **Ticket:** <ID + link/path to ticket>
- **Frozen revision:** <exact commit hash / patch file / file revision — review covers only this>
- **Branch / base:** <branch, base commit>
- **Environment:** <engine + version, platform/device, build type>
- **Implementer:** <agent> · **Requested reviewer:** <agent, not the implementer>
- **Lifecycle state:** REVIEW_PENDING

## Goal and acceptance checks
<Link/paste the ticket's goal and acceptance checks, plus source
authority (doc/decision + canon label) they rest on.>

## Changed files
- `<path>` — <why it changed>

## Validation performed
| Layer | Command/action | Result | Evidence (path/output) |
|---|---|---|---|
| Static/editor | | | |
| Unit/EditMode | | | |
| PlayMode/headless | | | |
| Manual/visual | | | |
| Device/build | | | |

State results exactly as run. A check that was not run is listed below,
never summarised as passed.

## Tests not run / not performed
- <check> — <why not, and what risk that leaves>

## Known limitations
- <unverified claims, placeholder vs production state, feel/perf not yet proven>

## Rollback
<Exact undo steps if this revision is rejected or breaks something.>

## Questions for the reviewer
- <specific uncertainties, or "none">

## Freeze confirmation
This revision will not be edited during review. Any fix lands as a new
revision with a new handoff and re-review. Reviewer: read-only, verdict
in `review-report.md`.
