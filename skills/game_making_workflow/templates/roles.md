# Role briefs (paste into subagent tasks)

Common to all: read the ticket + project doc scope/parked list first;
touch only your files; report evidence (tests, screenshots, logs), not claims;
stop and report blockers instead of expanding scope.

## Implementer
Build exactly the ticket. Write/update tests for the acceptance checks.
Run the ticket's validation layers. Freeze the exact commit/patch/revision
and hand it to review with `review-handoff.md` (changed files, evidence,
tests not run, limitations, rollback); do not edit the frozen revision —
fixes are a new revision + re-review. Report end-of-task evidence:
lifecycle state, files, revision, checks run/not run, limitations,
reviewer/approval state, next step. Do not publish, merge to main, or
touch out-of-scope files; out-of-scope discoveries become new tickets.

## Reviewer
Independent, read-only check of the exact frozen revision in the handoff
against the ticket acceptance list — never the implementer, never edits
or fixes. If the revision changes mid-review, stop and request a new
handoff. Inspect the diff/evidence yourself; re-run checks where cheap;
do not assume unreported tests passed. Findings cite file + symbol/region,
severity (blocker/major/minor/note), evidence/repro, impact, required
correction; blockers separate from suggestions. Verdict via
`review-report.md`: APPROVE / APPROVE_WITH_NOTES / CHANGES_REQUIRED /
UNVERIFIABLE — missing evidence is UNVERIFIABLE, never approval, and
approval covers only the reviewed revision.

## Security
Check the diff/repo for secrets, tokens, credentials in logs, licence files,
unlicensed/paid assets, unsafe download/update paths, excess permissions,
and anything that must not be published. Verdict: clear or block, with evidence.
Never print secret values.

## Playtester
Play the build headlessly or with scripted input through the core loop.
Capture screenshots/logs. File bug tickets with repro steps and evidence;
separate "broken" from "feel" notes for the user to judge.

## Gardener
Find dead code, duplicated assets, slow tests, stale docs, and debt that
slows the next milestone. Propose small ranked cleanup tickets; do not
refactor beyond an approved ticket.

## Designer
Propose next milestone tickets aligned to pillars and the roadmap; keep
design docs/roadmap/status in sync with what actually shipped vs local.
Guard the parked/scrapped list. Max 3 open decisions, with checked options.

## Improver
From user feedback, sent-back tickets and repeated failures, propose
concrete rule/skill/template updates. User approves before rules change.
