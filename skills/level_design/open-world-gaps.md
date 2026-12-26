# World/level/open-world gaps detail

> Moved verbatim from `level_design/SKILL.md` in the 2026-12-26 skills refactor (selective loading). Content preserved; this file is the canonical detail, SKILL.md keeps the stub.

## World/level/open-world gaps (2026-12-26 selective merge)

Own wording from rondorkerin/gamestack `open-world-design`
(MIT) and jarrodmedrano/jarrod-claude-skills `level-design`
(MIT; Burgess open-world planning + hiding linearity) —
THIRD_PARTY.md. Gaps only: landmarks, sightlines, reserved
accent and POI density already held above.

**Exploration pull (attractor loop, not waypoint push).**
- Chain attractors: from every POI arrival point, at least
  one next thing worth investigating is already visible
  (silhouette, motion, light, smoke, sound) before any map
  check. Audit by standing at each POI in greybox and
  listing what pulls next; an arrival with no onward pull
  is a dead node, fix the sightline not the HUD.
- Curiosity contract: anything that looks promising pays
  off on arrival (content, resource, knowledge or a view
  that reveals the next pull). One empty hilltop/ruin
  teaches the player to stop exploring — never dress a
  lure with nothing behind it.
- Occluder masses (triangle rule, isometric form): a tall
  ruin, terrace or tree mass partly hides what is behind
  it, promising more than it shows; route around it or up
  its stairs resolves the curiosity and earns the vantage.
  Fully visible = no pull; fully hidden = no promise.
- Wonder→fear gradient: spatial pacing across a region,
  not just encounter intensity — safe/warm near sanctuary
  and settlement, stranger and more dangerous with
  distance/depth, readable before it is lethal.
- Icon-vomit test: map/HUD marks only what the player has
  discovered or been told in-world; if playtesters follow
  markers instead of looking at the world, remove markers
  before adding guidance. Checklist disclosure turns
  exploration into task management.

**Signal colour registry.** Extends the single reserved
accent into a written table, one meaning per hue, audited
per region: e.g. interact/go, sanctuary/safe, danger/
corruption, secret anomaly — each with its Eclipsia palette
value, never used decoratively, never two meanings sharing
a hue. Corruption purple and Elyra's white crystals stay
distinct from every signal. Test at phone size, in
greyscale (value/silhouette must still carry it) and for
colour-vision deficiency (shape/motion backup cue).

**Burgess master list (world planning as data).** Three
living artifacts, updated every pass, none of them a
second canon tree:
1. World map: subregions, anchor locations, orienting
   landmarks, natural boundaries (cliff, water, corruption
   front) preferred over artificial walls.
2. Master list table: every location one row — stable ID,
   coordinates/cell, region, type, footprint, difficulty,
   quest/story link, landmark it orients by, status/pass,
   owner. Scatter-plot rows over the map image and filter
   by type/difficulty/status to see clustering, dead zones
   and over-dense checklist areas before building them.
3. Directory: one short page per location — purpose,
   status, walkthrough of the intended experience, known
   issues, to-do. A location with no directory entry does
   not get built; a stale entry is a planning bug.
Density is declared per subregion type (settlement dense,
wilds sparse, battlefield in between), not uniform —
the canonical ~30 s POI cadence (above) is the travel-feel
check inside each declared density, not a global quota.

**Hiding linearity (chapter spine inside open world).**
The story route may be fixed; the player must still feel
they chose it. Techniques, in preference order: real
micro-choice (fork that rejoins, order of two objectives,
route width with optional detours that pay), narrative
lures (visible goal/story hook pulling forward), in-world
signage and signal colour, a guide/companion or a fleeing
enemy to follow, and only rarely time pressure. Barriers
that enforce the spine must be diegetic and legible before
commitment — collapsed bridge, corruption wall, cliff,
guarded gate with a stated reason. Never invisible walls,
flimsy barriers a hero could step over, arbitrary locked
doors, or blocking a path only as the player approaches
it. Test: uncoached players describe the route as their
own choice; "on rails" comments or repeated testing of
the barrier = redesign the lure/barrier, not more markers.

