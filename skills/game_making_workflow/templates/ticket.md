# Ticket: <title>

- **ID:** <e.g. ECL-000>
- **Milestone:** <phase / milestone name>
- **Lifecycle state:** PROPOSED | READY | IN_PROGRESS | IMPLEMENTED |
  VALIDATED | REVIEW_PENDING | CHANGES_REQUIRED | REVIEWED |
  OWNER_ACCEPTED | DONE  (small tickets may collapse adjacent states;
  always record the state actually reached)
- **Role owner:** implementer (<agent>) · reviewer: <agent> · integrator: <name>
- **Risk flags:** none | save | updater | network | permissions | licence | secrets
- **Source authority:** <doc/decision authorising this + revision; canon
  label if story/design: Confirmed / Working / Unresolved / Non-canon,
  plus OBSERVED / REJECTED / BLOCKED where they apply>

## Goal (player terms)
<What the player can do/feel after this ticket, in 1–2 sentences.>

## Acceptance checks
- [ ] <observable check, e.g. "dodge works 100 ms after leaving a ledge, once per airtime">
- [ ] Nothing from the parked/scrapped list reintroduced

## Scope
- In: <files/folders this ticket may touch — disjoint from parallel tickets>
- Out: <files/features explicitly not touched>

## Dependencies and approvals
- <tickets/assets/decisions that must land first; user approval needed?
  (major direction/canon, paid/licence dep, publish) or "none — approved roadmap">

## Constraints
<Performance budget, device, art = placeholder or production?, licence
rules, token budget.>

## Validation layers (only those that apply, scaled by risk)
- Static/editor: <command/check>
- Unit/EditMode: <command>
- PlayMode/headless play: <command>
- Manual/visual: <screenshot/video at device size, backgrounds to check>
- Target device/build: <build command, FPS/thermal/control evidence>

## Evidence required
- Exact revision under review: <commit/patch>
- Test/check output: <paths or pasted results>
- Screenshots/video/build artifact: <paths>

## Rollback
<How to undo: revert commit, restore asset/save, disable flag.>

## Report back (end-of-task evidence)
Lifecycle state; what changed and why; files touched; exact revision;
checks run with commands/results; **tests not run and why**; known
broken/untested and limitations; reviewer verdict; user-approval state
where applicable; risks/open decisions; follow-up tickets; next
smallest step. Scope changes beyond a documented minor adjustment need
a new ticket or user-approved scope change — say which happened.
