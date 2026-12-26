# Playtest probes — <slice / encounter / feature>

Probes are questions written *before* the session, each with the
observation that would answer it. Record what players did, not what
they said they would do; a probe with no observable signal is a survey,
not a probe. Building is stopped until Neonyne resumes it — probes are
prepared now, run only on an approved build.

- Build/revision + device: · Tester profile (new / returning / expert):
- Slice under test + spec/beat-map row: · Session length cap:

## Degenerate-strategy probe
- Cheapest winning approach we fear (one-button spam, kiting forever,
  corner camping, ignoring a system, healing through everything):
- Setup that invites it: · What counts as it working (time, damage
  taken, resources left vs the intended route):
- If it wins: intended counter already in design, or design gap?
  (Fix the incentive, not just the number.)

## Newcomer-hesitation probe
- First moment a new player must act without a prompt:
- Watch for: pause length, wrong first input, camera hunting, reading
  vs tapping through, backtracking to a known-safe spot.
- Hesitation is data about teaching/readability, not player skill:
  note the exact screen state when it happens (capture + timestamp).

## Pre-registered keep / kill criteria
Decide before seeing results; changing them after needs a recorded
reason, not a quiet edit.
| Element | Keep if (observable) | Kill / rework if (observable) | Decided by |
|---|---|---|---|
| | | | Neonyne |

## Session execution (agent/POCO)
- App profile: build/hash, viewport, settings, checkpoint/reset, allowed actions, stop boundaries:
- Adapter rung, led vs discovered, one question + prediction per trial:
- Per-step expected/actual/outcome/evidence; stall class (bot gap vs game finding); known errors; limitations:

## Session record
- Probe-by-probe outcome (confirmed / refuted / inconclusive + why):
- Surprises not covered by any probe (file as new probes, not verdicts):
- Evidence links (capture/log) + exact build; skipped ≠ passed:

<!-- Distilled in own wording from ideas in awesome-gamedev-agent-skills
     (Apache-2.0, commit 2edd54a); see ../THIRD_PARTY.md. -->
