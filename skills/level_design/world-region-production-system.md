# World-region and settlement production system

**Purpose:** a repeatable, agent-ready workflow for turning Eclipsia's canon and world map into natural open-world regions, believable settlements, city layouts and tested playable spaces.
**Authority:** Eclipsia canon/specs win. This system owns the production order and deliverables; detailed rules remain in the linked domain documents.

## 1. When to activate

Use this system when:
- planning a new region or expanding the West map;
- placing, redesigning or scaling a city, town, village, camp, archive, forge-city or ruined capital;
- a world feels like disconnected POIs, uniform terrain, random decoration or empty space;
- a region needs to reflect a god, culture, catastrophe, corruption or recovery;
- converting a lore brief into a playable world-map and settlement network.

Pair with:
- [Eclipsia canon guardrails](../eclipsia_game_dev/canon-guardrails.md) and [story/world reference](../eclipsia_game_dev/story-world-reference.md);
- [Settlement and natural-world design](settlement-and-natural-world-design.md);
- [Level Design skill](SKILL.md);
- [POI placement](poi-placement-merge.md);
- [Open-world streaming](open-world-streaming.md);
- [Greybox brief](templates/greybox-brief.md);
- [Region design brief](templates/region-design-brief.md);
- [Settlement brief](templates/settlement-brief.md);
- [Game-making quality gates](../game_making_workflow/quality-gates.md) and [visual regression](../game_making_workflow/visual-regression.md).

## 2. The production sequence

Do not skip forward to scatter, city art or streaming because a map looks empty. Stop at the first failing gate and repair the source plan.

### Gate 0 — Canon, scope and evidence boundary

**Main agent**
1. Read the canon guardrails, story/world reference and scope budget for the requested region.
2. Extract only confirmed facts: region identity, cultures and mixed-population rule, settlement names/functions, story order, divine/corruption changes and fixed landmarks.
3. List unresolved facts and mark them OPEN / PROPOSED. Do not invent dialogue, new factions, gods, settlement names or historical events.
4. State whether the task is a local playable slice, a settlement, a subregion or a whole region. A chapter slice is not automatically the full open-world region.

**Gate passes when:** canon sources, scope cap, scale target, confirmed facts and open questions are visible in the brief.

### Gate 1 — Regional landform and ecology

Create the region brief before any POI placement:
- macro landform: coast, basin, valley, ridges, slopes, plateaus, passes and natural edges;
- drainage/catchments and approved water crossings;
- height bands and major line-of-sight/occlusion masses;
- biome and ecotone zones, shelter/exposure and habitat logic;
- divine-war/corruption scars and current recovery state, separated from natural terrain;
- regional landmarks and likely travel corridors.

Use authored landform and ecological masks. Procedural/noise systems may vary approved surface detail, vegetation clusters or minor scatter; they may not choose story anchors, capitals, main terrain features or route logic.

**Deliverables:** region-design brief, labelled macro map, height/edge/water/ecology overlays, list of assumptions.

**Gate passes when:** terrain has readable large-scale structure; water, boundaries and transitions make sense; each proposed scar is supported by canon or explicitly marked for approval.

### Gate 2 — Anchor and settlement siting

Place story anchors and settlements before minor POIs.

For every settlement, complete a settlement brief:
- why it was founded at this site;
- what function it serves now;
- what resources, routes, terrain or protection explain its location;
- who lives there (concentrations may be named, exclusivity may not);
- what its founding core and expansion pattern are;
- how it changed after the events established in canon.

Score candidate sites against the settlement's role, record rejected sites and the reason for selecting the winner. The algorithm may rank candidate sites, but the main agent owns the final authored anchor decision. A capital, city or named story site is never procedurally scattered.

**Deliverables:** settlement cards, anchor map, siting rationale, canonical/open decision list.

**Gate passes when:** every settlement has a credible site/function explanation and fits its region's identity. No duplicate city silhouettes or generic settlement stamps.

### Gate 3 — Regional route and open-world network

Build the network from the approved landform and anchors:
1. Connect required anchors with a sparse backbone following terrain cost.
2. Add loops and alternate approaches where they create meaningful choices or useful shortcuts.
3. Add local roads, trade/caravan routes and desire lines with clear hierarchy.
4. Connect settlements to resource/work areas and other places they plausibly use.
5. Mark blocked, dangerous, abandoned or rerouted connections only where the world's history supports them.

Measure spacing using walkable route travel time, not Euclidean distance. Preserve the existing POI tiers, visibility graph, coverage heatmaps and approximately 30-second meaningful-POI target inside each declared density band. Do not fill every valley, forest or battlefield with minor content just to satisfy a global quota.

**Deliverables:** route graph, route hierarchy map, travel-time table, landmark visibility map, loop/shortcut list.

**Gate passes when:** all required nodes are reachable, loops and dead ends have clear purpose, crossings are plausible, and every important junction gives the player a readable next pull.

### Gate 4 — City, district and settlement layout

Only now turn a settlement anchor into a playable place.

1. Establish its skyline and arrival view.
2. Draw the primary route, exits and main public/functional node.
3. Block out the district shapes and street hierarchy.
4. Place public spaces, work areas, housing, service routes and defensive features where the place requires them.
5. Define each district's material, building-footprint family, roofline and local activity.
6. Connect the city graph to the regional roads and nearby landmarks.
7. Make a city-scale greybox with player, camera and collision metrics.

Use the [settlement and natural-world standard](settlement-and-natural-world-design.md) and [settlement brief template](templates/settlement-brief.md).

**Deliverables:** city footprint plan, district map, street graph, arrival/exit views, representative block greybox, building family brief.

**Gate passes when:** the city is legible, distinct from other settlements, navigable without HUD dependence and functional as a place. A city is not accepted on art alone.

### Gate 5 — Ecology, stories and local POIs

Place minor encounters, secrets, micro-discoveries and dressing only after anchors and routes are stable.

- Give each encounter pocket a habitat, reason to guard/occupy the site and fair entry/exit geometry.
- Give every ruin a former function, visible cause of change and present-day consequence.
- Give each environmental story beat a small evidence chain (object, spatial consequence, changed route or local adaptation).
- Use authored clusters and masks for flora, debris and minor details.
- Keep quiet spaces quiet where the region needs rest, grief, scale or dread.

**Deliverables:** POI master list, ecology/habitat cards, environmental-story evidence map, scatter masks with stable IDs.

**Gate passes when:** content is varied in function and silhouette, every lure pays off, no authored anchor is overwritten, and the world does not look uniformly populated.

### Gate 6 — Greybox and gameplay proof

The entire region is one continuous authored world in the player's experience. Streaming cells are added after layout; they are not rooms or artificial level boundaries.

Prove:
- walkable graph and flag/ability reachability;
- all settlement entries/exits, district connections and one-way returns;
- measured walking/running/dash times and player-fit through alleys, gates, bridges and stairs;
- camera framing, foot-Y sorting, footprint collision, height-band transitions and occlusion;
- safe/rest spaces and combat spaces;
- landmark visibility from actual decision points;
- uncoached discovery, recoverability after wrong turns and route-choice quality.

Use real player metrics. Do not scale cities or roads from guessed formulas. Run the existing validator suite, then an uncoached playtest and record hesitation, wrong turn, skipped branch, dead-time and combat readability.

**Gate passes when:** there is no soft-lock, collision or camera failure, and testers understand where they are and can find useful routes without being told.

### Gate 7 — Lore-state and world-change pass

Eclipsia's regions visibly change after relevant god deaths and corruption cleansing. Design state changes on stable location IDs:
- safe and dangerous routes change only where canon supports it;
- water, vegetation, sanctuary light, weather/temperature or local activity change according to the region's confirmed aftermath;
- repairs, resettlement and renewed work coexist with graves, memorials and permanent scars;
- the same place remains recognisable across states.

Do not add a generic “cleansed” overlay to every region. Define before/after differences per site and preserve continuity. The Center's ending state is a shared memorial/garden, not an imperial restoration.

**Deliverables:** before/after state matrix, affected stable IDs, visual capture list, save/persistence checks.

**Gate passes when:** changes are canon-aligned, readable and persistent after cell unload/reload or travel.

### Gate 8 — 2D art production and platform proof

Only after all applicable greybox gates pass:
- produce approved pure-2D 256 PPU sprite families;
- preserve the project's isometric geometry, pivots, foot-box collision, wall topology and sorting contracts;
- build one representative settlement block before scaling asset production;
- perform fixed-camera native-scale, grayscale, silhouette and repetition reviews;
- profile actual scene memory, frame-time, draw/batch counts, texture memory and overdraw on the target Android device.

Do not treat a documentation gate, static validator or desktop capture as proof of in-engine visual quality or POCO performance.

**Gate passes when:** assets are independently reviewed, integrated and validated in a real Unity scene, and platform evidence is recorded.

## 3. Eclipsia application: recommended next map pass

### West

The current West map document explicitly describes a 128×128 placeholder/greybox planning footprint and leaves final map scale open. Its current density reads as a compact chapter region. The recommendation is:

- preserve the current Gate 1A playable slice and its stable IDs while it is being tested;
- do not stretch the existing coordinates to simulate a large world;
- make a separate West macro-region map first, then decide whether the existing footprint is a compact chapter subregion within a larger continuous West landscape;
- use coast, open plains, cultivated areas, ancient routes, battlefield scars and the approach to Aldenmere to create a natural regional structure;
- make Briarford, Millow and Veywatch distinct in function and morphology, not just different house sprites;
- treat Aldenmere as a layered ruin: outer districts reused by scavenger/church communities, with dangerous remnants and corruption inside; it is not a working royal capital in Chapter 1;
- resolve empty boundary cells through natural landform, deliberate quiet or authored discoveries, not signposts and random props.

This is a planning recommendation, not a canon change or a claim that the expanded West region has been implemented. The current West-map and level-QC documents also disagree on the placeholder prop total; regenerate counts from the authored data rather than copying either prose number into a new budget.

### South, East, North and Center

Apply the regional morphology from [Settlement and natural-world design](settlement-and-natural-world-design.md):
- South: make Kharum's seasonal gathering logic visible in the layout; do not invent a permanent urban capital.
- East: make Karadun's terraced levels, lifts, bridges and high gate follow mountain contours.
- North: make Lirathen legible as a frozen-lake archive-city, with shoreline and seasonal access shaping its routes.
- Center: let Threnos's damaged capital fragments and mixed survivor uses lead to the ending's memorial/garden, not a restored empire.

Do not lock coordinates, new districts, water features or historical incidents without a canon review.

## 4. Agent operating model

### Main agent / integrator
- Own the brief, canon traceability, map files, IDs and final integration.
- Keep the world map, settlement master list, route graph and directory synchronised.
- Choose one source of truth for counts and generate derived tables/heatmaps from authored data where possible.
- Delegate bounded terrain, city-block, ecology or validation tasks only after the parent map and interfaces are stable.
- Keep all generated content regenerable and separate from authored anchors.

### Independent reviewer
- Read-only; does not implement the work it reviews.
- Challenges site rationale, scale, city legibility, natural transitions, route logic, lore consistency and evidence.
- Tests the map from multiple approaches and from the player's actual camera.
- Rejects decorative complexity that does not make the world more believable or more playable.
- Reviews the exact commit/revision presented; approval does not carry over after a change.

### Review packet required for every region/city PR
1. Canon sources and a list of OPEN / PROPOSED decisions.
2. Region and settlement briefs.
3. Macro map, landform, ecology and route overlays at a fixed scale.
4. City district/street map and key arrival/exit views where applicable.
5. Route-travel and POI-coverage evidence.
6. Greybox screenshots and player/camera/collision/soft-lock results.
7. Before/after environmental state matrix if lore state changes.
8. Test results, known limits and explicit statements of any proof not run.

## 5. Release checklist for a region

- [ ] Canon, scope, region scale and unresolved decisions are explicit.
- [ ] Natural landform and hydrology precede settlements and scatter.
- [ ] Each settlement site and function is explained.
- [ ] Cities have distinct morphology, useful districts, public nodes and readable street networks.
- [ ] The landscape has natural boundaries, terrain-led routes and ecologically coherent transitions.
- [ ] Region density is intentionally varied; no global filler quota is used.
- [ ] Environmental history is visible without inventing lore.
- [ ] Route graph, reachability, travel time, visibility and branch payoff pass.
- [ ] Greybox, player metrics, camera, collision, sorting and uncoached playtest pass.
- [ ] Lore-state changes persist and preserve meaningful scars.
- [ ] Pure 2D 256 PPU art and Android performance are verified in-engine before sign-off.
- [ ] Independent reviewer approves the exact revision with evidence.
