# Quest spec — <title>

- ID: `quest_<slug>` · Canon status/source: · Chapter/arc (flexible
  working outline; IDs must not assume a hard chapter total):
- Start conditions / prerequisites (flags, region unlock, grants):

## State graph
| State ID | Entry condition | Player action/event | Next state | Persisted? |
|---|---|---|---|---|
| | | | | |

## Dialogue and story
- Exact source lines or source doc + passage: (Chapter 1 draft v2 is a
  **draft**, not locked canon/final dialogue — cite it as draft and do
  not integrate its dialogue into the demo; placeholder dialogue stays)
- Reveal discipline: function tag per scene (reveal/relationship/pressure/consequence/teach/hint/ordinary-life/grief/world-ack) + reveal level hint/suspect/confirm + earliest permitted beat; what must not early-reveal:
- Consequences / world changes / rewards (crystals, materials, memories
  — never conventional gear):
- Dialogue fields, one row per line/choice in the dialogue source:
  stable line ID (never renumbered), speaker, condition (flags/quest
  state), choice text vs spoken line if they differ, consequence flag
  set on selection, next-line/branch target:
- Presentation per line: skippable? replayable after completion?
  interruptible by combat/death, and resume point if interrupted:
- Barks/ambient lines: trigger, priority vs story dialogue, cooldown
  and repeat cap, suppression during combat/cutscene:
- Length/localisation: max characters per line for the POCO text box,
  placeholder-vs-final status per line (demo placeholder dialogue is
  labelled, never silently promoted), translation notes for names/
  terms that must stay consistent (Elyra, sanctuary, crystal names):

## Re-entry and failure
- Death (→ last sanctuary), scene reload, skipped dialogue, missing
  prerequisites, duplicate triggers, out-of-order interaction:

## Tests
- Fresh start, each transition, save/load mid-quest, completion repeat,
  flag reachability in story order:
