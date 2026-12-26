# Feature spec — <name>

- ID: `feature_<slug>` · Status: PROPOSED / APPROVED · Owner:
- Source authority / canon status: · Player problem/value:
- Scope: current slice / full game; explicitly out of scope:

## Player experience
What the player sees, chooses, and learns (touch-first on POCO X6 Pro
5G; semantic actions only, ~120 ms buffer, 60 Hz sim decides outcomes).

## Rules and states
Inputs, states, transitions, outcomes, failure behaviour. Canon checks:
fixed skill elements, separate cooldown/repair/ultimate, no gear, no
exclusive species territory, reveal discipline.

## Data and persistence
Authoring source, runtime owner, stable IDs, persisted slice, validation,
migration. Mutable runtime state never in shared ScriptableObjects.

## Presentation & dependencies
Animation/VFX/audio/UI/accessibility; scenes, systems, assets, approved
free packages only (no new tool/package adoption without approval).

## Edge cases
Focus loss, pause, device switching, death/respawn, scene transition,
corrupt/old save, duplicate triggers:

## Acceptance criteria
1. (evidence: test / capture / POCO measurement — skipped ≠ pass)

## Open decisions
-
