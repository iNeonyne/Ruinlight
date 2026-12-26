# Continuous improvement — always look for better stuff

Gaps only beyond SKILL.md §0 (skill A/B), §4 Improver/Gardener,
§5 iteration budget, and `workflow-optimize-merge.md`. Own wording.
This is the standing answer to "is there a better way/tool/skill?":
yes, we keep looking — on a cadence, with evidence, without churn.

## Contents
- [1. The standing loop](#1-the-standing-loop)
- [2. When to scan (triggers, not vibes)](#2-when-to-scan-triggers-not-vibes)
- [3. Improvement ledger (remember declined)](#3-improvement-ledger-remember-declined)
- [4. Retrospective, bounded](#4-retrospective-bounded)
- [5. Benchmarking a better method/tool](#5-benchmarking-a-better-methodtool)
- [6. A/B and experiments, scaled to agents](#6-ab-and-experiments-scaled-to-agents)
- [7. Horizon scan: better tools/skills](#7-horizon-scan-better-toolsskills)
- [8. Standardise the win, kill the rest](#8-standardise-the-win-kill-the-rest)
- [9. Anti-patterns](#9-anti-patterns)

## 1. The standing loop

PDCA, small and continuous: **Plan** one measurable improvement →
**Do** it on one ticket/slice → **Check** against the baseline taken
before → **Act**: standardise, iterate once, or revert and record why.
Big wins come from many small proven ones, not periodic overhauls.
Standardise first, then improve: no baseline, no claim of better.

Every improvement candidate is ranked once:
**A** necessary now · **B** useful, not urgent · **C** watch ·
**Z** don't do it. Rank by impact × reach ÷ effort; A-items become
tickets, B/C go to the ledger, Z is recorded so it stops resurfacing.

Waste hunt (agent edition): rework from unclear tickets, waiting on
blocked agents, re-reading the same docs, hand-doing repeatable steps,
over-polishing unproven slices, duplicate assets/skills, fix loops
past budget. Name the waste in the ticket, not just the symptom.

## 2. When to scan (triggers, not vibes)

- Milestone/gate close: bounded retrospective (§4) + ledger review.
- Same failure twice, or iteration budget exhausted: root-cause pass
  (5 Whys to a process cause, not a person/agent blame) before retry.
- A step done by hand twice: automation candidate.
- New tool/skill/engine version, or a task with no skill: horizon
  scan (§7) — auto-merge missing useful skills per standing rule.
- Metrics drift: build time, ticket fix rounds, token/time per ticket,
  device FPS/thermals, playtest friction — worse than baseline twice
  in a row triggers investigation, not silent acceptance.
- Never scan instead of shipping the approved slice; improvement
  work is background/gardener capacity unless it blocks the gate.

## 3. Improvement ledger (remember declined)

One ledger in the project docs (not a new doc tree): date, idea,
source, rank, verdict (adopted / declined / watching), one-line
reason, revisit trigger. Rules:

- Done items are not rediscovered; declined items are not
  re-proposed unless the recorded revisit trigger fires
  (new version, new evidence, scope change).
- Open items are closed, declined, or re-ranked at each milestone —
  the ledger must shrink or stay flat, never just grow.
- User declines are final until they reopen it; agent enthusiasm
  is not new evidence.

## 4. Retrospective, bounded

After each milestone/gate, one pass, at most 3 lessons, never
blocking the next approved work:

1. Evidence first: tickets, fix rounds, screenshots, device numbers,
   playtest diary — concrete friction only, no invented problems.
2. Start / Stop / Continue, each tied to an observed event.
3. Each lesson becomes exactly one of: a ticket, a skill/rule edit
   proposal, a ledger entry, or an explicit no-action with reason.
4. Open the next retrospective by checking last time's actions:
   landed, overdue, or dead — recurring complaints mean the action,
   not the discussion, was wrong.
5. Harvest wins too: what worked becomes the standard others copy.

## 5. Benchmarking a better method/tool

For "X is faster/better" claims (tool, app, engine, pipeline, skill):

- Same slice, same inputs, same acceptance checks both sides;
  baseline measured first (time, tokens/cost, output quality,
  device numbers where relevant), not remembered.
- Report all-in cost: setup, learning, cleanup, licence, lock-in,
  removal path — a 3× faster render that needs hand-fixing loses.
- One sample is a hint, not a verdict; repeat or widen before
  standardising anything expensive to reverse.
- Guardrails must not regress: quality/readability, FPS/thermals,
  licence (free-only where set), canon/style consistency.
- Verdict recorded in ledger + tool-evaluation template:
  adopt / experiment with expiry / reject with revisit trigger.

## 6. A/B and experiments, scaled to agents

Pre-register before running: hypothesis with mechanism ("because X,
changing Y moves Z"), variants, primary metric, guardrails, and the
decision rule ("adopt B if it beats A by ≥M on primary and no
guardrail breaks"). Lock criteria/weights before seeing outputs —
moving goalposts after is how A/B becomes decoration.

- Agent/art A/B: same prompt/spec/inputs, parallel where possible,
  blind judging for subjective quality, user verdict for feel/look,
  assertions for objective checks; count time/tokens against gain.
- Player-facing A/B (only with real players/telemetry): one primary
  metric, minimum effect worth caring about set from the decision,
  sample/duration from that effect — an underpowered test is false
  confidence; prefer qualitative/blind playtest when sample is tiny.
- Watch novelty, contamination between variants, and segment
  reversals; report effect size with uncertainty, not just win/lose.
- Experiments expire: named end date/sample, then ship, revert, or
  re-register — no permanent half-adopted variants.

## 7. Horizon scan: better tools/skills

- Search by task/job, not guessed tool name; vet 3–5 candidates on
  exact fit, requested capabilities (scripts/network/secrets must
  match the job), licence, maintenance date, and exit cost.
- Prefer narrow exact fit over popular general; a weak match is
  rejected and recorded, not merged to fill a gap.
- Auto-merge clearly needed, non-duplicate skills (licence-checked,
  gaps only, own wording, credits in THIRD_PARTY.md) per standing
  user rule; paid/spend/publish/delete still need explicit go.
- New app/tool adoption still goes through tool-evaluation +
  benchmark (§5); installing is not improving until measured.

## 8. Standardise the win, kill the rest

- A proven improvement updates the one place agents actually read
  (skill, template, checklist, script) in the same change — a lesson
  only in chat/memory will be re-learned expensively.
- Remove the old way when the new way wins; two standards = none.
- Improvement metrics, reviewed at gates: fix rounds per ticket,
  rework rate, build/package time, time/tokens per milestone,
  retro actions landed %, ledger age. Improving the game while
  these rot is borrowing from the next milestone.

## 9. Anti-patterns

- Novelty churn: swapping tools/skills because new, not measured better.
- Improvement theatre: retros with no actions, A/B with no decision rule.
- Re-proposing declined ideas each session (ledger exists to stop this).
- Optimising a step that should be deleted; polishing unproven slices.
- Benchmarking on the demo slice, shipping on the real one unmeasured.
- Letting "always look for better" block the approved playable slice.
