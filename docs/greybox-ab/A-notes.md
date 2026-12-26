# A — No skills greybox notes

Render: `A-no-skills.png` (1600×900), Python/PIL isometric drawing, grey primitives only. No Unity build/integration.

## Layout choices
- One diagonal route: spawn crater (depressed, dark rings/cracks) → pale path with white direction arrows → raised sanctuary platform (four uneven pillars + altar block) → ringed combat clearing (boundary stones, three dark enemy placeholder blocks).
- Height variation: crater below grade, sanctuary platform raised, side terraces, broken walls/ruin blocks and cone trees as scale/occlusion placeholders.
- Elyra scale marker: same white ~76px figure repeated at spawn, sanctuary edge and clearing entry so prop heights can be judged against her. One-tile scale bar bottom-right.
- 2:1 isometric tiles (64×32px), painter's-order drawing by grid depth.

## Collision / camera approach
- None implemented — this is a static concept render only.
- Implied only: path is the walkable spine, pillars/walls/trees/enemy blocks are blockers, clearing ring implies an arena boundary. No foot-collision, sorting, camera follow, streaming or traversal proof.

## Time taken
- One quick pass: script render itself 0.14s; total making time a few minutes including one composition fix (vertical centring + legend).

## Honest weaknesses
- Route is a straight diagonal with no branches, loops, landmarks beyond the three zones, or pacing beats between them.
- Sanctuary pillars partly occlude the path/altar from this camera; no occlusion or camera-follow check was done.
- A tree sits inside the clearing edge and could block combat readability; enemy blocks have no telegraph/attack space shown.
- Height changes are visual only — no ramps/steps logic, no proof Elyra can traverse crater→platform→clearing, and platform edge heights are not tied to a movement metric.
- Scale is approximate: figure vs tile/doorway proportions were eyeballed, not measured against a character spec.
- Flat checker-grey ground reads plain and the crater/sanctuary/clearing distinction relies mostly on labels and value changes.
