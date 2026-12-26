# Open-world POI placement — quantitative method (2026-12-26)

Gap merge, own wording. Sources/licences: THIRD_PARTY.md
(open-world POI batch). Existing skill holds the canonical POI
cadence (~30 s route travel, p90 ≤45 s), attractor loop, Burgess master list,
declared non-uniform density and streaming; this file adds
the missing *placement maths and validation*. Eclipsia
canon/scope caps win; numbers below are greybox starting
defaults to tune by playtest, never canon.

## POI tiers (budget before placing)

| Tier | Examples | Placed by | Cadence default |
|---|---|---|---|
| Anchor | sanctuary, settlement, boss arena, story site | authored, story-first | 1 per subregion focus |
| Major | dungeon mouth, optional boss, shrine, vista+secret | authored from scored candidates | every ~2–4 min route travel |
| Minor | camp, ruin room, encounter pocket, resource grove | scored candidates, agent-picked | canonical cadence carrier: ~30 s route travel target, p90 ≤45 s |
| Micro | grave, banner, glint, lore trace, shortcut mouth | masked scatter, seeded | a pull every ~10–15 s (signpost only; does not reset the ~30 s POI clock) |

Scope caps still bind (sanctuaries/settlements/bosses/side
quests per eclipsia_game_dev Scope budget). A POI with no
payoff (content, resource, knowledge, or a view revealing
the next pull) is not a POI; delete it or give it a job.
Vary payoff type along a route — five chests in a row is
checklist filler, not exploration.

## Placement order (never scatter the important things)

1. **Anchors first**, from story/Exodus logic: why is it
   *here* (water, food, defence, trade crossing, sacred
   site, battlefield)? A settlement/ruin with no founding
   reason reads random. Ruins also need: former function +
   what killed it, visible in the remains.
2. **Route skeleton** between anchors (below).
3. **Majors** at decision points, passes, route forks and
   occluder reveals — where a choice happens.
4. **Minors** filling coverage gaps on/near routes.
5. **Micro/scatter last**, decoration serving the proven
   layout. Regenerating scatter must never move authored
   anchors/majors (stable IDs, authored flag in master list).

## Suitability scoring (candidates, not vibes)

Generate many candidate points, hard-reject, score, pick
from the top — and record *why* the winner won in the
master-list row. Hard rejects: unwalkable/water/cliff
footprint, inside another POI's arena/leash, on a
sanctuary threshold, blocking a route/streaming seam
owner conflict, story-forbidden zone.

Score per POI type (weights declared per region, sum
auditable): distance-to-route band (near enough to find,
far enough to feel discovered — a band, not "closest"),
water/resource proximity (settlements/camps), height band
+ slope (vista/defence vs sheltered), biome/ecotope fit,
danger-gradient fit (wonder→fear: safe near sanctuary,
stranger with depth), landmark visibility from approach,
separation from same-type POIs, novelty vs neighbours
(different payoff/silhouette). One global weight set for
every type produces uniform mush; a shrine and a camp
want opposite sites.

## Spacing: travel time, not straight-line distance

- Separation is measured in **path travel time** over the
  walkable graph (cliffs/water/gates make near points far),
  at measured walk/run speed — re-measure when movement
  changes. Euclidean spacing alone clusters POIs across a
  river and starves the far bank.
- Minimum separation by tier pair (anchor–anchor largest,
  micro–micro smallest); same-type separation larger than
  mixed-type, so two shrines never compete in one view.
- Minor/micro candidates: **Poisson-disc (blue-noise)
  sampling** with variable radius from the declared density
  map and a mask (not on routes, water, arenas, spawn
  thresholds, signal-colour ground). Big footprints first,
  then smaller classes into the gaps. Jittered grid is the
  cheap alternative where evenness matters more than
  organic feel. Deterministic: seed/hash from cell + stable
  ID, identical on reload, never re-rolled per visit.

## Coverage audit (dead-time heatmap)

Sample the walkable area on a coarse grid; for each sample
compute travel time to (a) nearest POI of any tier and
(b) nearest *visible pull*. Report p50/p90/max and plot a
heat map. Cold zones (no pull within the subregion's
declared cadence) get a minor/micro, a sightline fix, or
an explicit "intentional emptiness" note (grief plain,
approach dread) with a reason — silence is not a decision.
Also simulate the main routes end-to-end: time between
decisions/payoffs along the road, not just area coverage;
a covered map can still have a boring road.

## Route network (roads are designed, then worn)

- Candidate edges = Delaunay neighbours of anchors/majors
  (nearby pairs only, keeps the graph sparse and local).
- Keep a minimum-spanning backbone so everything connects,
  then **add loop edges** where the backbone detour ratio
  is painful or a shortcut is the intended secret reward.
  Pure tree = forced backtracking; full mesh = no route
  identity.
- Route each kept edge with A* over terrain cost: slope,
  water/cliff crossing only at bridge/pass/ford sites,
  turn penalty for readable lines, **reuse discount** on
  already-chosen segments so paths merge into shared
  trunks with junctions instead of parallel spaghetti.
- Hierarchy: Exodus spoke/ring roads (wide, bannered,
  landmark-chained) → local paths → desire lines (faint,
  reward-led). Width/signal strength must match tier;
  a faint trail must never be the mandatory route.
- Every junction is a decision point: onward pull visible
  or signposted in-world from the junction itself.

## Visibility graph (attractor loop, checked)

Build the graph: nodes = POIs + junctions + sanctuary
exits; edge A→B if B's silhouette/signal is visible from
A's arrival point (iso: account for height bands and tall
occluders; partial occlusion = teaser, counts as a pull,
full occlusion = no edge). Gates: no orphan arrivals
(out-degree ≥1 pull, or a deliberate terminus with payoff
+ obvious return), no lure without payoff, anchor landmark
visible from its subregion's main approaches, decision
census per route (choices per minute; long zero-choice
stretches are dead time even if pretty).

## Encounters and ecology sit on the same map

Enemy pockets are minor POIs with habitat logic (what do
they eat/guard/haunt), home/leash that never overlaps a
sanctuary threshold or route chokepoint unfairly, arena
space for telegraphs + two escape lanes, patrol routes
that cross player desire lines at readable moments.
Respawn/reset rules keyed to sanctuary rest, per canon.
Rare variants unmarked, deeper/off-route, never gating.

## Staged validation gates (stop at first failure)

Plan as data first (master list + graph + heatmaps),
materialise greybox second, art last. Each gate pass/fail
against declared numbers; a failing gate blocks later
stages — fix the plan, not the dressing:

1. Graph: reachability, soft-lock, one-way returns,
   ability-gate order.
2. Spacing/coverage: tier separation, dead-time p90/max,
   route decision/payoff cadence.
3. Visibility: attractor out-degree, lure payoff,
   landmark approaches, icon-vomit test.
4. Plausibility: founding reason per anchor, danger
   gradient, biome/ecotope fit, signal-colour registry.
5. Streaming: POI ownership per cell (one owner, stable
   ID), seam walk both ways, delta persistence reload.
6. Greybox playtest uncoached: hesitations, wrong turns,
   skipped branches, "where do I go?" — fix space first.

Deliverables per region pass: master-list rows updated,
scatter/coverage/danger/visibility heatmaps (fixed colour
key, same scale every pass so passes compare), route
travel-time table, gate results. Heatmaps are evidence,
not decoration: same camera/scale/legend before vs after.

## Anti-patterns

Uniform scatter over the whole map; anchors placed by
algorithm; POI = chest with a marker; markers compensating
for invisible lures; roads to nowhere / every POI on the
road (no discovery) or none near it (no findability);
Euclidean spacing across barriers; density quota applied
globally instead of per declared subregion; regenerating
scatter over authored sites; dressing a cold zone instead
of fixing coverage/sightline.
