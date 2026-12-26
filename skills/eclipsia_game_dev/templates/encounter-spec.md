# Encounter spec — <name>

- ID: `encounter_<slug>` · Location/region: · Canon status/source:
- Player lesson/emotion; story beat it serves (cite beat map row):
- Intended level band / scaling (everything scales; enemy levels shown,
  clamped to regional min/max):

## Composition
- Enemies/waves (IDs; rare variant eligibility — unmarked, no UI tell):
- Arena geometry, bounds, entry/exit, escape/approach paths:
- Collision/navigation per object class + required traversal routes
  (corners, narrow, diagonals, doorways, arena boundary, transition):

## Behaviour
- State transitions, telegraphs (coral/red, drawn radius = hit radius),
  attack sequence rules, recovery windows, stagger/analysis behaviour:
- Fail/retry: death → last sanctuary; what resets, what is kept:
- Perception & engagement: aggro radius/line-of-sight, who they notice
  first (Elyra vs companions), leash/reset distance, behaviour when the
  player retreats, flees, or re-enters mid-fight:
- Targeting & spacing: target selection/re-target triggers, preferred
  range, separation from allies (no stacking into one silhouette),
  who may attack simultaneously (token/queue rule, max concurrent):
- Interrupt rules: stagger/poise thresholds per attack phase, what
  cancels a telegraph vs what only shortens recovery, hyper-armour
  windows stated explicitly (never implied by animation):
- Phase/escalation triggers (HP, time, adds, player skill use) and
  what each phase changes — new behaviour, not only bigger numbers:
- Degenerate-strategy check: cheapest winning approach (kiting, corner,
  one-skill spam) and the designed counter; probe in
  `playtest-probes.md` before tuning numbers around it:

## Presentation / tuning
- Camera (2D isometric dimetric), VFX/audio, bestiary cues (outside
  combat only); sorting/occlusion cases to capture:
- Tuning values with status (approved vs placeholder data):

## Boss moves (boss/mini-boss only)
- Move table rows: windup/active/recovery ticks, range band, arc, repeat ban/cooldown, phase, next-legal, channel tell offsets, tracking cutoff:
- Selector eligibility + no-whiff fallback; cast-log, telegraph-only dodge, punish-math gates:

## Validation
- Readability on POCO X6 Pro 5G, exploit routes, collision/pathing
  (player and enemy separately), difficulty, performance (≤6 live
  enemies norm, 120 FPS render + 60 Hz sim), save/progression state:
