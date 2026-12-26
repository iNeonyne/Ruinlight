# Agent decision protocol: research, decide, prove

The coordinator owns execution inside the approved scope. It should make reversible decisions without burdening the user, but it must not convert guesses into facts or cross a user approval gate.

## Decision loop

1. **Restate the outcome:** express the requested result in observable player/user terms.
2. **Read authority first:** identify approved canon/spec, roadmap/ticket, constraints and current implementation. Label sources as approved, proposal, observed, rejected or unknown.
3. **Research the narrow question:** inspect the repository and authoritative documentation first; use external references when they can materially change the decision. Record version/date and source. Do not browse broadly for novelty.
4. **Map options:** include the current approach, the smallest viable change and a stronger alternative when meaningful. Compare player impact, implementation cost, risk, maintenance, compatibility and reversibility.
5. **Choose:** select the smallest change that satisfies acceptance without creating avoidable debt. State why rejected alternatives were not chosen. Prefer built-in project capabilities over new dependencies.
6. **Implement in a bounded ticket:** one owner, explicit files in/out, dependencies, tests, rollback and evidence.
7. **Prove:** run the cheapest checks that can falsify the result, then the required gates. Capture exact commands, versions, output and limitations.
8. **Independent challenge:** reviewer checks the frozen revision, tries to disprove claims, inspects edge cases and verifies evidence. Maker never approves own work.
9. **Close the loop:** update docs/roadmap/manifest and report what changed, what is proven, what is not, and the next smallest action.

## Evidence language

Use precise labels:
- **OBSERVED:** directly verified in the repository, build, test output or artifact.
- **INFERRED:** a reasoned conclusion; state its basis and uncertainty.
- **PROPOSED:** a candidate not yet approved as canon or implemented.
- **BLOCKED:** requires a named missing input, approval, tool or environment.
- **UNVERIFIABLE:** evidence needed for a claim was unavailable.
- **REJECTED:** declined with reason; do not silently reintroduce without new evidence.

Never say "fixed", "works", "passes", "optimized" or "complete" when only code was written. Distinguish source-level review from compilation, automated tests, in-engine proof and target-device proof.

## Escalation boundaries

Proceed autonomously for reversible choices within an approved ticket. Stop for explicit user gates: creative verdicts that require the user's taste, canon/major-direction changes, publication/sending, spending, deletion or scope expansion. When blocked, present the exact decision and a recommended option with consequences; do not ask the user to manage agents or routine implementation details.

## Reviewer challenge checklist

- Does the diff satisfy every acceptance criterion and only the approved scope?
- Is the source authority current and correctly interpreted?
- What is the strongest counterexample or failure path?
- Are edge cases, persistence, migration, platform variance and error paths covered?
- Are tests meaningful, deterministic and actually run?
- Do screenshots/logs correspond to the exact reviewed commit?
- Are dependencies, licences, secrets and generated files handled safely?
- Are performance claims measured on representative hardware?
- Are docs, manifests, status and rollback instructions consistent?
- What remains unproven? If required evidence is missing, verdict is UNVERIFIABLE or CHANGES_REQUIRED, never approval.
