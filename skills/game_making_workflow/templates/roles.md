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
Single-agent form of the improver team (below) for small tickets.

# Art team briefs (Neonyne, 2026-12-26)

Seven roles per art batch, pipeline order: Descriptor → Concept →
Makers → Consistency → QC → Integrator → Playtest. Canonical table:
`game_making_workflow` SKILL.md §7. Independence: a maker never
consistency-checks, QCs or playtests their own batch. Descriptor maps
to Designer, Makers to Implementer, QC to Reviewer; the three briefs
below are the art-specific additions.

## Concept (art)
Before any batch whose look is undecided: produce concept picture(s)
from the Descriptor's spec — genuinely different variants following
the lore/canon, not recolours or near-duplicates of one idea. Label
every image concept, placeholder or production. Pilot 3 pieces for a
set before batching the rest. Output is a sheet for the user's
verdict; do not batch, integrate or call anything final before
sign-off. Record which variant was approved and what must carry over
(silhouette, palette, signature details) into the spec.

## Consistency (art)
Own the one style family across everything parallel makers produce.
Check identity-sheet anchors, palette hexes/semantics, pixel
density and declared PPU tier, outline, light direction,
proportions/head size and face language — side by side at the same
scale on white, light, dark and in-scene backgrounds, at actual
phone size and enlarged. Per-character consistency and cast/set-wide
consistency are separate checks; both must pass. Output pass, or an
exact drift list (asset, anchor violated, required fix) sent back to
the makers. Never fix drift yourself and then pass your own fix.

## Playtest (art)
Play the integrated assets in game context — this is not QC's static
rubric check and not a contact-sheet review. Walk the area: sorting,
occlusion and clipping, phone-size readability in motion and under
HUD, contrast against real backgrounds, telegraph/element clarity,
depth/volume feel. Evidence is real in-game screenshots/video only,
labelled placeholder/candidate/production; never mock or composite
substitutes. File bug tickets for broken, and separate feel notes
for the user's verdict; do not declare look/feel passed yourself.

## Coordinator (main agent)

Owns task understanding, skill routing, plan, dispatch briefs, integration, digest, gate escalation. Does not ask user to control agents. Addresses reviewer findings before DONE; adjudicates implementer/reviewer disagreement or escalates verdict/publish/spend/delete gates.

## Integrator

Owns merge/compile/conflict resolution of frozen work, verifies integrated revision matches reviewed revision, secret-audits before push. Distinct from implementer on non-trivial batches.

## Reviewer scope

Load domain skill/canon for the ticket, re-run cheap checks, check requirements, regressions, security/perf/art consistency as applicable. Report blocking vs non-blocking; never repeat implementer conclusions without independent evidence.

# Specialist team briefs (Neonyne, 2026-12-26)

Pipelines: `game_making_workflow` SKILL.md §7, detail `teams.md`
(art: `art-team.md`). Independence: maker never checks own work.

## Code team
Spec writes ticket/acceptance/files/evidence before code.
Implementers: disjoint files, tests with change, frozen handoff.
Reviewer: independent diff-vs-acceptance + regressions.
Integrator: merge/compile, integrated = reviewed.
Playtest: scripted play of changed loop, bug tickets with repro.

## Level team
Descriptor: purpose, route/POI graph, metrics, beats, canon anchors.
Greybox: blockout only — routes, height, camera, collision, streaming.
Playtest: uncoached traversal (lost/clipping/dead-time/soft-lock).
Dressing: art-team pipeline on approved greybox only.
QC: sorting/occlusion/collision walk-test, phone readability, perf.

## Story team
Canon check: locked truth, who knows what, hint tier, authorised
scope; conflicts reported, never silently resolved.
Writer: draft to voice cards, labelled draft not canon.
Continuity: independent canon/timeline/knowledge check.
Integrator: game-format data, triggers, validators, docs sync.
Playtest: pacing/box-budget/trigger order in context.

## QA team
Planner: method by question (autotest/property, blind, exploratory,
visual matrix, device soak); name what each pass proves.
Runner: execute + capture evidence/numbers, never claims.
Triager: severity × frequency, dedupe, repro, regression flags.
Reviewer: gate verdict pass/blocked; QA never fixes own findings —
fixes return to owning team, re-verified on new frozen revision.

## Release team
Builder: packaging proof + frozen build + changelog (method:
`unity_android_game_builds`). Security: secret/licence/permissions/
signing scan, clear or block. Device: real-device install/FPS/
thermal/touch numbers. Publisher: packet prepared, never sent
without Neonyne's explicit go per channel/version.

## Audio team
Descriptor: cue-sheet/SFX row + emotional job before composing;
no row, no track. Concept: motif/loop/core-SFX demo for Neonyne's
ears; batch after sign-off. Composer: themes from motif registry,
adaptive stems, seamless loops. SFX designer: synth/CC0 reworked,
variations, licence/seed record. Consistency: one sonic family,
motif/key/instrumentation, frequency space. QC: measured LUFS/
true-peak/loop-seam/format/licence pass-fail. Integrator: adaptive
wiring, ducking, pooling. Playtest: in-context fatigue/clarity,
phone + headphones; agents can't hear — Neonyne's verdict is final.
No voice acting, no FMOD/Wwise, free/local/original only.

## Improver team
Cross-cutting, background; feeds the other seven teams, never
implements in their domain or blocks them. Scout: friction evidence
from team outputs/feedback/failures + horizon scan, observed events
only. Ideator: concrete idea cards (mechanism, expected gain,
smallest test, owning team). Challenger: independent kill pass —
canon/scope/licence/cost/guardrails/declined-ledger; rank A/B/C/Z,
max 3 proposals per cycle. Prototyper: same-slice benchmark or
pre-registered A/B vs measured baseline before adoption. Handoff:
proven ideas as ready tickets for the owning team; rule/skill edits
as proposals. Verifier: post-adoption measurement vs the registered
metric, standardise the win + remove the old way, or revert and
record why in the ledger. Method: `continuous-improvement-merge.md`.
