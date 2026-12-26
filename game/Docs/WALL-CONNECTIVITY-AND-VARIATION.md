# Eclipsia — 2D Wall Connectivity and Modular Architecture Contract

**Status:** required production contract for wall/architecture work.  
**Authority:** `docs/PIXEL_ART_PRODUCTION_BIBLE.md`, `docs/04_ART_ASSET_BIBLE.md`, existing Unity scene/map data, and this contract.  
**Purpose:** prevent disconnected wall pieces, visible joins, impossible corners, inconsistent wall heights, and repetitive copy-pasted architecture before assets are approved.

> **A wall is a connected architectural system, not a collection of attractive isolated sprites.** No wall kit is accepted until its topology, art variants, Unity placement, sorting, and collision all pass together.

## 1. No more disconnected-wall surprises

The old failure mode—placing wall sprites that look correct individually but do not physically/visually connect—is a system and validation failure, not a small polish task. It must be caught in greybox and by automated checks, before detailed art is produced.

For every wall family, the owning agent must define and validate:
- the logical wall path/network on the isometric grid;
- the occupied footprint and connection ports of each segment;
- the visible top/front/side surfaces and end caps;
- all legal joins, corners, junctions, terminations, height changes, and openings;
- the depth/sort anchor, occlusion behaviour, and foreground rules;
- collision footprint and traversal clearance;
- the exact neighbour-resolution rules that choose each sprite/module.

Do not hand-place a set of unrelated wall sprites and assume they will line up.

## 2. Logical topology comes before art

Represent walls as a graph/grid of connected segments, separate from their visual sprites.

Each wall cell/segment must declare:
- stable wall-family ID and segment ID;
- grid coordinate and isometric orientation;
- occupied footprint and height/elevation class;
- connection ports (N/E/S/W in the project's logical grid; diagonals are not connection ports unless the family explicitly needs diagonal joins);
- material/style variant;
- opening/gate/door state where relevant;
- collision and traversal metadata;
- sort anchor and front/back/occluder role.

A connection exists only when compatible ports meet on the same logical boundary and compatible elevation/height classes. A visual overlap is not proof of a logical connection. A sprite edge touching another sprite is not proof either.

The wall graph is the source of truth. Sprite choice is resolved from graph adjacency; collision and rendering consume the same resolved topology so they cannot drift apart.

## 3. Required module coverage

Every reusable wall family must provide the modules it actually needs, not merely a straight segment.

| Module | Required behaviour |
|---|---|
| Straight run | Connects both opposite ports with continuous top cap and front/side face |
| End cap | Closes a terminated run cleanly; no exposed cut edge unless intentionally broken |
| Outer/convex corner | Turns the wall without a gap, doubled thickness, or pinched top |
| Inner/concave corner | Joins two runs around an inside turn with continuous cap and correct front-face overlap |
| T-junction | Three compatible ports join with no visible seam or ambiguous overlap |
| Cross-junction | Four-way connection where the layout requires it |
| Gate/door/opening | Explicit gap in wall topology, with jambs, lintel/cap, and state-specific collision |
| Height step | Joins declared wall heights with a deliberate stepped cap/side transition |
| Broken/damaged end | Deliberate authored break, not an accidental missing connection |
| Pillar/post | Connects wall runs or marks a structural node with matching footprint and cap |
| Wall-to-floor / wall-to-cliff join | Terminates against terrain without floating pixels, cracks, or collision mismatch |

Only include module types a family needs, but every omitted type must be documented as unsupported. Missing required modules are a hard fail, not permission to improvise with arbitrary rotation or stretching.

## 4. Adjacency resolution and deterministic placement

- Resolve wall modules from neighbouring logical ports, not manual visual guesswork.
- Use a deterministic adjacency mask and a documented lookup table. If symmetry reduces the art count, use only pixel-safe flips that preserve lighting, asymmetry, signage, damage, and material direction. Never rotate 2:1 dimetric art by 90 degrees.
- Separate topology from decorative variation. First choose the correct connector shape; only then choose an approved art variant for that shape.
- Variants must preserve identical connection geometry, cap height, pivot, footprint, and collision. A variant may change chips, banners, moss, cracks, stone arrangement, or wear, but not the connector contract.
- If no valid module exists for a resolved topology, show an obvious editor/runtime error and fail validation. Do not silently substitute a straight wall, stretch a sprite, hide a gap with foliage, or allow the agent to invent a patch.
- Resolve across streamed-cell boundaries using world coordinates and the same deterministic neighbour query on both sides. A wall at a cell edge must connect identically regardless of load order.

## 5. Wall art construction rules

Every module in a family shares:
- the same declared wall thickness, cap profile, height/elevation, lighting direction, material ramp, and outline treatment;
- explicit connection-port coordinates and edge profiles;
- a consistent ground footprint and sort anchor;
- a deliberate top plane, front plane, side plane, and contact/ground join;
- a matching collision profile.

For joins, provide an overlay/assembly sheet showing every legal pair in context. The top cap must remain continuous through straight runs, corners, T/cross junctions, pillars, gates, and height transitions. Front faces must overlap in the correct depth order without a one-pixel crack or doubled seam. Broken walls are separately authored variants with an intentional termination.

Never stretch or non-uniformly scale a wall sprite to fill a gap. Never patch a connection by placing random rubble, foliage, or a shadow over the seam. Never use a decorative overlay to conceal a topology error.

## 6. Variation without visual repetition

Eclipsia should not look like the same wall, pillar, tree, rock, or ruin copied around the map.

Use three levels of variation:
1. **Structural variation:** different footprints and silhouettes—straight run, corner, broken section, low wall, collapsed arch, stepped ruin, gate, buttress, pillar group, retaining wall.
2. **Authored variants:** distinct 2D pixel-art designs for the same functional connector, all sharing exact connection geometry. Variants change masonry layout, wear, cracks, moss, attached objects, and damage pattern.
3. **Contextual dressing:** unique, hand-placed story props and landmarks that explain the place, not random clutter.

Rules:
- No visible copy-paste repetition of a distinctive prop or landmark within one camera view.
- Do not repeat the same large wall silhouette, pillar cluster, tree silhouette, rubble pile, or damage pattern in adjacent screen regions.
- Repetition of a structural connector is allowed when architecture requires it, but vary approved surface modules and break up long runs with designed posts, buttresses, recesses, damage, or height changes—without changing connectivity.
- Every major landmark and hero prop needs a unique silhouette or composition role. Do not recolour one landmark and count it as a different landmark.
- For small ground details, use controlled density and clustering rather than scattering the same stamp uniformly. Keep a quiet area around combat.
- Random variation is not a substitute for authored variation. Do not use noise to select obviously repeated hero props.
- Reuse a functional asset when needed for consistency, but make repetition visually unobtrusive through composition, spacing, orientation-safe variants, and local storytelling—not through arbitrary colour swaps.

## 7. Mandatory wall-family deliverables

Before a wall family is approved, supply:

1. Logical topology diagram with port directions and elevation classes.
2. Module coverage matrix marking supported/unsupported shapes.
3. Native-size sprite sheet with every module and every approved variant.
4. Connection-port/edge-profile metadata and pivots.
5. Assembly/contact sheet showing all module combinations: straight, end, outer/inner corners, T, cross, pillar, gate, height step, and terrain joins where applicable.
6. Automated topology/coverage validator output, including missing-module count = 0 for supported layouts.
7. In-Unity scene showing long runs, tight turns, T/cross joins, gate/opening, height changes, terrain contacts, and streamed-cell boundary joins.
8. Screenshot at target camera size with Elyra/enemies for scale and visual repetition review.
9. Collision/traversal walk-test and sorting/occlusion proof.
10. Independent reviewer sign-off. The asset maker cannot approve their own wall kit.

## 8. Required automated checks

The implementation should provide an editor/build validator that:
- enumerates all logical wall connections in authored maps;
- checks reciprocal port compatibility and elevation/height compatibility;
- verifies every resolved adjacency mask has a registered module;
- reports isolated ends, unintended gaps, dangling ports, overlapping incompatible footprints, and unsupported junctions;
- checks wall visual footprint and collision footprint are registered;
- checks neighbouring streamed cells resolve the same boundary modules;
- produces a debug overlay showing logical ports, missing connections, chosen module IDs, collision outlines, and sort anchors;
- fails the validation gate when an unintended connection is missing.

Do not make agents manually inspect hundreds of joins one by one when topology can be validated deterministically. Keep a small hand-reviewed visual matrix for pixel seams and material quality, while automation handles coverage and connectivity.

## 9. Acceptance tests

The independent reviewer must see all of these pass:

- Straight wall of at least 8 connected logical segments: continuous cap and front face, no seams.
- Both handed outer corners and both handed inner corners.
- T-junction and cross-junction where supported.
- Wall termination with correct cap; intentional broken end distinguished from accidental dangling port.
- Gate/opening with correct visual gap and collision state.
- At least one height transition and wall-to-ground/cliff join.
- A wall crossing a streamed-cell boundary with identical topology before/after streaming.
- Collision walk-test confirms no invisible wall, gap, snag, or blocked route.
- Sort test with Elyra moving in front of and behind the wall where allowed.
- Full camera screenshot demonstrates authored variation and no obvious repeated hero assets.
- Automated validator reports zero unintended disconnected joins and zero unresolved supported masks.

A single missing connector, visual gap, collision mismatch, or unexplained repeated hero asset fails the kit. Do not defer it as polish.

## 10. Scope boundary

This contract does not silently rewrite the existing ground TerrainTransition system. Ground material transitions and architectural wall connectivity are separate systems, even if they share adjacency/validation techniques. The existing `ISO-TILE-SYSTEM.md` governs ground diamonds; this document governs walls and architecture. Integrate with current project code only after inspecting its actual data model and tests. Do not invent a parallel runtime framework or replace existing systems without a measured design review.
