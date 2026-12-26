# Workflow optimisation merge — dependency layers, feedback-loop debugging, review priority

Selective adaptation in original wording, gaps only. Existing rules
not duplicated: disjoint files / one integrator (§3), ticket
pipeline + iteration budget + immutable review (§5), skill check
(§0). No router, install, Workflow-tool machinery, or scripts.
Building/publishing gates unchanged.

## 1. Dependency layers: pipeline by default, barrier only when earned

- Before dispatching parallel work, draw the dependency graph in
  the brief: each unit's inputs, outputs, files/state it writes,
  and what it must wait for. Units with no dependency edge and no
  shared writable state form a layer and run concurrently;
  dependencies are the only ordering — everything else starts now.
  Verify the no-shared-state claim, don't assume it: same file,
  same save/DB, same global config, or one unit reading another's
  half-written output means they are not independent — isolate
  (disjoint files / worktree) or serialise. Isolation costs setup,
  so read-only fan-out (search, review, research) needs none.
- **Pipeline is the default shape for multi-stage work.** Each
  item flows to its next stage as soon as it is ready; item A can
  be in review while item B is still implementing. Wall-clock is
  the slowest single item's whole chain, not the sum of the
  slowest stage at each step.
- **A barrier (wait for all of stage N before any of stage N+1)
  must be earned.** It is correct only when the next stage
  genuinely needs the entire previous result set at once:
  dedup across all findings, a cross-item comparison/ranking,
  a count-based early exit (zero results → stop), or one
  integrator merging a frozen set. Otherwise the barrier just
  makes fast items idle behind the slowest. Smell test: if the
  step after collecting is a plain map/filter/transform, it did
  not need the barrier.
- Fan-in is an integrator job, not a sync point for its own
  sake: at a real barrier, one named agent merges, dedups,
  re-checks the graph (new dependencies discovered?), and
  re-plans the next layer before dispatching it.
- State caps in the result: top-N, sampling, no retries, or a
  bounded probe count makes coverage partial — say so, or
  partial reads as complete.
- Competitive generation (several attempts at one wide-open
  decision, judged) and adversarial verification (independent
  skeptics refuting a load-bearing claim, distinct lens each)
  are quality buys, not speed buys; use them only when the
  decision/finding is worth the extra agents, and vary the
  angle per attempt or the judging has nothing to choose between.

## 2. Feedback-loop debugging (before any fix)

- No root-cause claim, and no fix, without a feedback loop you
  trust: one command/check, already run at least once, that goes
  red on the exact reported symptom and green when fixed.
  "Doesn't crash" is not the symptom. If no credible loop can be
  built, investigation is incomplete — say what is missing
  (logs, repro steps, data, access, permission for temporary
  instrumentation) instead of guessing.
- Build the loop at the closest real seam, in roughly this
  order: failing test at the seam that reaches the defect;
  narrow CLI/script invocation with fixed input diffed against
  known-good output; replay of a captured payload/log/trace;
  throwaway harness booting the smallest slice that reaches the
  path; property/fuzz loop for intermittent wrong output;
  bisection harness when it broke between two known states;
  differential loop (old vs new, two configs). Human-in-the-loop
  only as a last resort, scripted so its result is captured.
- Tighten the loop before theorising: faster (cache setup,
  narrow scope), sharper (assert the exact symptom), more
  deterministic (pin time, seed randomness, isolate I/O). For
  flaky defects the first goal is a higher reproduction rate —
  repeat, stress, narrow timing windows; a frequent flake is
  debuggable, a rare one usually is not.
- Then: minimise the repro (cut inputs/callers/config one at a
  time, re-running the loop; keep only what is load-bearing —
  the minimal repro often becomes the regression test), trace
  the value/data to where it first goes wrong across component
  boundaries, and form ranked falsifiable hypotheses (each with
  the observation that would kill it) before testing any.
  One variable per probe; a failed probe means a new hypothesis,
  not another fix stacked on top.
- Fix once, at the source, with the loop as the regression
  check; re-run the loop plus the surrounding suite. Tag
  temporary debug output with a unique prefix so cleanup is one
  search, and redact secrets from any command/output shown.
- Three failed fixes on the same symptom stops the loop: the
  premise/architecture is wrong, not the patch. Escalate with
  what each attempt taught (same trigger as the §5 iteration
  budget — this is its debugging form).

## 3. Review priority: precision, severity × confidence

- Review for real, actionable defects, not exhaustive comment
  volume. Report only findings with a plausible failure path
  tied to the change: anchor (file + symbol/region), concrete
  impact (what fails/leaks/corrupts), and the causal path from
  the change. Style, naming, feature ideas, and pre-existing
  problems in unchanged code are not findings (unchanged code
  is cited only to explain a failure the change introduces).
- Spend attention in risk order, most expensive mistake first:
  design/fit (does this belong here, does it integrate, should
  it split) → correctness incl. edge/error/concurrency paths →
  security/data integrity → failure modes and reliability →
  complexity/maintainability → tests (do they pin the new
  behaviour and could they actually fail) → naming/comments →
  style last. A design flaw invalidates line-level comments
  under it; don't polish lines that should not exist.
- Triage before deep reading: smallest sufficient context
  (diff + affected paths), risk signals first (auth/secrets,
  input parsing/serialization, async/shared state/retries,
  schema/migration/contract changes, money/quotas, save/
  updater/signing in game work). Investigate deeply only where
  a plausible defect hypothesis exists, highest-risk first;
  cap parallel review probes and give each a distinct lens.
- Severity and confidence are separate axes; never inflate
  either. Map onto the existing §5 severities: blocker ≈
  security hole, data corruption/loss, crash in a reachable
  path, core flow broken; major ≈ user-visible correctness bug
  in a common path, concurrency/state bug with realistic
  reachability, incomplete migration/contract change; minor ≈
  edge-case bug with clear impact, measurable performance
  regression, maintainability risk introduced by the change;
  note ≈ latent narrow-reachability risk with clear evidence.
  Confidence: high = direct evidence + clear failure path;
  medium = strong evidence, one reasonable assumption; low =
  plausible but unvalidated — report under "needs verification"
  with what would validate it, never as a blocker.
- Findings ordered by priority, duplicates merged to the one
  underlying issue, verdict per §5 (`APPROVE` /
  `APPROVE_WITH_NOTES` / `CHANGES_REQUIRED` / `UNVERIFIABLE`).
  "No actionable findings" is a valid, complete result — do
  not manufacture findings to look thorough, and do not run
  lint/tests by default as a substitute for semantic review;
  targeted verification only to settle a suspected blocker/
  major that inspection cannot.
