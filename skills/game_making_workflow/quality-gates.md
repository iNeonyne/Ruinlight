# Discipline-specific quality gates

Use this matrix when writing ticket acceptance criteria. A discipline's gate is a minimum evidence contract, not a substitute for project-specific acceptance. Scale depth to risk; never claim a gate passed when its evidence was not produced.

## Shared rules

- Every ticket names the applicable gates before implementation.
- Evidence is attached to the exact reviewed revision and identifies build/scene/device/tool versions where relevant.
- Separate **not run**, **blocked**, **failed**, and **passed**. A skipped check is never a pass.
- The maker does not approve their own work. An independent reviewer checks the frozen revision.
- A visual or playtest verdict cannot replace deterministic tests; deterministic tests cannot prove feel, readability, or fun.
- If the required environment is unavailable, mark the result UNVERIFIABLE and state the cheapest next proof.

## Gate matrix

| Discipline | Minimum acceptance evidence | Common blocking failures |
|---|---|---|
| Code / architecture | Compile or explicitly scoped static check; unit/EditMode tests for changed logic; API and dependency impact; reviewer checks error paths | Compile errors, hidden side effects, untested state transitions, unbounded allocations in hot paths |
| Gameplay / combat | Reproducible encounter setup; input/telegraph/damage/cooldown tests; recorded playtest observations; tuning rationale | Unreadable telegraphs, unavoidable damage without intended counterplay, broken state transitions |
| Level design | Reachability/softlock checks; route and landmark screenshots; collision/height/sorting validation; playtest route notes | Inaccessible required path, misleading navigation, camera/sorting defects, branch without promised payoff |
| 2D art / animation | Approved brief and style reference; native-size and gameplay-scale captures; silhouette/value/material checks; frame/pivot/import validation | Identity drift, unreadable silhouette, inconsistent pixel grid, wrong pivot, visual repetition that harms composition |
| UI / UX / accessibility | Target-resolution captures; navigation/input test; text scaling and contrast checks; keyboard/controller/touch coverage as applicable | Clipped or unreadable content, inaccessible primary action, focus/input trap |
| Audio | Source/licence/provenance record; loop/transition and mix checks; in-game playback evidence; human listening review | Missing attribution, clicks/gaps, masking critical cues, unreviewed loudness or transitions |
| Performance / platform | Profiled representative scene; device/build/configuration recorded; CPU/GPU/memory/frame-time/thermal evidence as applicable | Budget regression, unbounded memory, thermal instability, device-specific failure |
| Narrative / localization | Canon/source trace; continuity and terminology review; in-context layout capture; language review where applicable | Contradicts approved canon, unsupported lore presented as fact, truncation or context mismatch |
| Build / release | Reproducible build log; artifact checksum; signing/channel verification; security/licence scan; target-device smoke test | Wrong signing identity, secret exposure, unapproved publication, corrupt or unverified artifact |

## Ticket gate declaration

Copy only the rows that apply:

- **Static/compile:** command, environment, result.
- **Automated tests:** exact suite, count, result.
- **Visual evidence:** capture IDs, camera/resolution, expected comparison.
- **Playtest:** scenario, controls, observer, findings.
- **Device/performance:** device, OS, build, scene, duration, metrics.
- **Independent review:** reviewer, exact commit, verdict.
- **Not run / blocked:** check, reason, remaining risk, next proof.

A ticket may be DONE only when its required gates have evidence, the reviewer has ruled on the exact revision, and all blocking findings are resolved. Project-specific user gates (canon, direction, spend, publish, delete) remain in force.
