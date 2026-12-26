# Settlement and natural-world design standard

**Status:** Production design guidance. Eclipsia canon remains the authority; this document does not add lore, name locations, or lock map coordinates.
**Scope:** regional geography, natural terrain, settlement siting, city morphology, environmental history and their translation into playable 2D isometric spaces.

## 1. Design rule

Build the world in this order:

**Canon and history → landform and ecology → settlement reasons → route network → district and street plans → playable greybox → environmental storytelling → production art.**

Do not start with a blank map and sprinkle towns, forests, ruins and POIs onto it. A believable world is a chain of causes. Terrain constrains travel; travel and resources explain settlement sites; settlement function explains its streets and districts; history explains damage, repair and abandonment; the present explains what people are doing there now.

“Natural” does not mean random. It means that a place has visible reasons for being where it is and for having the shape it has.

Read the Eclipsia canon references before applying this standard:
- [Canon guardrails](../eclipsia_game_dev/canon-guardrails.md)
- [Story and world reference](../eclipsia_game_dev/story-world-reference.md)
- [Scope budget](../eclipsia_game_dev/scope-budget.md)

When information is undecided, label it **OPEN / PROPOSED**. Do not quietly convert a plausible design idea into canon.

## 2. Benchmark lessons to adapt

These are design principles, not visual templates.

| Reference | What works | Eclipsia application | Do not copy |
|---|---|---|---|
| **Eastward** | Towns feel inhabited and materially distinct; decay and renewal coexist; small environmental details support the larger world. | Give each settlement a clear daily purpose, public life, local materials, recognisable skyline and visible repairs/adaptations. | Background density that competes with combat or mobile readability. |
| **Children of Morta** | A functional home hub expresses character relationships; its spaces support both story and progression. The team also moved beyond rigid tile-grid wall placement when it made environments feel flat. | Make a sanctuary or settlement useful as a place, not merely a menu location; make architecture connect through authored geometry rather than a repetitive tile stamp. | Its roguelite room repetition and production scale. |
| **Hyper Light Drifter** | A ruined world communicates history through silhouettes, palette, architecture, wildlife and carefully placed remnants rather than explanatory text. | Let battlefield traces, abandoned infrastructure, regrowth and strange ecology reveal the divine war and its aftermath. | Its exact palette, iconography or deliberately opaque storytelling. |
| **Breath of the Wild** | Spatial legibility comes from paths, edges, districts, nodes and landmarks; natural boundaries help a player build a mental map. | Give every region a navigable identity: ridges, coastlines, river corridors, passes, settlement nodes and distinctive landmarks. | Its scale, traversal verbs or systemic scope. |
| **Elden Ring** | A large world can remain authored, dense with discoveries, vertically layered and shaped by regional history. | Let lore determine each region's physical character; use layered routes, sightlines and meaningful handcrafted pockets rather than empty acreage. | Its scale or combat assumptions. |
| **Unsighted** | Multiple entrances and alternate ways through obstacles reward learning the space. | Add alternate approaches, loops and shortcuts where the geography and story support them. | Metroidvania complexity before Eclipsia's traversal verbs are ready. |

## 3. Eclipsia's regional identity must shape the map

The canon establishes five regions with different geography, cultures, palettes, corruption signatures and post-event changes. Preserve their identity while allowing mixed populations: species concentrations are real but never exclusive. A region's first-meet species must not be used as a rule that excludes others.

| Region | Canon identity | Spatial and settlement implications |
|---|---|---|
| **West** | Coast, open plains, ancient settlements, Awakening Battlefield and the marble ruined kingdom. Farming, scavenging, church villages and relic trade. Aldenmere is a ruined capital with no king; scavenger/church villages occupy outer districts while remnants and corruption remain inside. | Use broad exposed approaches, cultivated pockets, older roads and battlefield scar fields. Living villages should feel maintained and practical; Aldenmere should read as a former city being reused at its edges, not as a functioning capital. Keep the battlefield's directional history legible. |
| **South** | Dry badlands and warm forests; beastfolk concentration; communal hunts, oral history and dust caravans. Kharum Gathering is seasonal, not a permanent capital, and forms around communal pots, story fires and hunt-law. | Do not turn Kharum into a conventional walled city. Design a gathering ground with temporary, repeatable spatial structure, routes that support seasonal movement, sheltered stops and places for communal activity. Trails and caravan paths should respond to terrain and waterholes already supported by canon. |
| **East** | Vast mountains, deep valleys, ancient fortresses and hidden dragon territories. Karadun is a terraced forge-city with guilds, lifts and fortress law; dragons are negotiated with, not commanded. | Let contours determine the city: stacked terraces, switchbacks, bridges, lift connections and gates that control meaningful passes. Make district levels understandable in the isometric view. The High Gate should feel like a negotiated threshold, not a generic dungeon door. |
| **North** | Dense ancient forests, snowy valleys, forgotten ruins and an inland-sea shore. Lirathen is an archive-city on a frozen lake, shaped by memory-keepers, healers and guides of the dead. | Use shorelines, forest clearings, sheltered approaches and ice-season routes as the city's organising geography. Freeze/thaw and the release of preserved memories should change access and atmosphere without erasing the region's history. |
| **Center** | Destroyed divine capital, dead forests, craters, corrupted wilderness and reality distortions/rifts. Threnos is mixed by definition, with survivors, wardens and pilgrims. The ending leaves a memorial/garden, not a restored empire. | Avoid a clean imperial city plan presented as intact. Make the old capital legible through fragments, ruined civic structure and damaged routes; let present-day survivor uses occupy only what can be lived in. The post-ending memorial should read as a new shared place, not an imperial restoration. |

This table is a translation guide, not a map. Exact locations, district names, borders and routes remain subject to the canon source and approved map.

## 4. Natural-world construction

### 4.1 Draw the landform before placing content

For each region, author a readable macro map with:
- coastline or inland-water boundaries where canon calls for them;
- ridge systems, valleys, passes, basins, shelves, cliffs and broad slopes;
- high/low areas and the major height-band transitions;
- watersheds, drainage directions and plausible crossing sites;
- exposure, shelter and broad soil/ground-material zones;
- natural edges that explain why neighbouring subregions feel different.

Do not generate terrain as undifferentiated noise. Noise may add controlled surface variation after the landform is authored; it must not decide where the main ridge, river, pass, city or story landmark belongs.

For water, draw the catchment first. Streams and drainage should move from higher ground toward lower basins, coast or inland sea. Rivers need a source, a route and a destination. Roads should cross water only at chosen fords, bridges or engineered passages. If a body of water or crossing is not in canon, treat it as a proposal requiring approval.

### 4.2 Build biome transitions from environmental conditions

A biome boundary should usually have a reason and a transition:
- elevation and slope;
- moisture and drainage;
- exposure and shelter;
- substrate or rock type;
- temperature and seasonal conditions;
- corruption, divine influence or recovery where established by canon.

Use ecotones—transition belts—rather than abruptly swapping a whole screen from one biome to another. Vegetation should form habitat-shaped clusters: growth follows soil and water, trees form groves and edges, grasses change with exposure, and dead or corrupted plants follow their actual cause. Use gaps, clearings and sightlines deliberately; not every available cell needs decoration.

Wildlife and enemy pockets also need habitat logic. Record what attracts, sustains or protects them, what they avoid, and how their routes intersect player paths. Enemy placement must remain fair and must not turn a settlement threshold or critical road into an accidental ambush.

### 4.3 Route networks follow terrain and use

Build roads after landforms and anchor sites are agreed.

- **Regional roads:** connect major settlements, sanctuaries and other approved anchors; follow viable grades and known passes.
- **Trade/caravan roads:** connect places that exchange goods or people; widen, harden or shelter where repeated use makes sense.
- **Local streets and farm tracks:** connect working areas, fields, outlying homes and services.
- **Desire lines:** faint, optional paths created by repeated shortcuts, resource access or discovery.

Roads should bend around steep slopes, use passes, follow valley floors when appropriate, and meet bridges at plausible approaches. Shared routes should converge into recognisable junctions instead of producing parallel spaghetti. Abandoned roads, blocked bridges and diverted paths can show changes in power, danger or commerce.

Every road segment must connect somewhere useful or have an authored reason to end. Preserve the current POI travel-time, route-graph and visibility checks in [POI placement](poi-placement-merge.md); do not replace them with a straight-line-distance rule.

### 4.4 Place settlements where several needs intersect

Every settlement requires a founding/site rationale. Evaluate candidate sites against the settlement's actual role:
- access to reliable water or another canon-supported resource;
- food production, grazing, fishing or foraging where regionally appropriate;
- defensible terrain and safe approaches;
- route access, trade crossings or a useful pass;
- shelter from exposure, floods, storms, heat, cold or corruption;
- access to the work or sacred function that explains the settlement.

A site does not need to score highly in every category. It needs a reasoned combination that fits its role. Record hard rejects and the reason a chosen candidate wins. Never let a scatter algorithm select a story anchor, capital or settlement.

For ruins, record three things separately: **what it was built to do, what changed or destroyed it, and how the present uses or avoids it.** A ruined site without these answers is only a pretty prop field.

## 5. City and settlement morphology

A city is not a cluster of houses around a landmark. It is a working spatial system with distinct districts, routes, public spaces, service access, a skyline and a history of growth.

### 5.1 Give each place a recognisable structure

Use five spatial cues:
1. **Paths:** the streets, stairs, bridges and alleys people actually use.
2. **Edges:** walls, water, cliffs, terraces, shorelines, corruption boundaries and district transitions.
3. **Districts:** areas with a recognisable function and material/architectural character.
4. **Nodes:** markets, plazas, gates, shrines, workshops, archive courts or gathering grounds where routes and activity meet.
5. **Landmarks:** a skyline silhouette that helps players orient from outside and inside the place.

These cues must agree. A district should have its own activity and physical form, while its paths connect to the wider settlement. Avoid a square grid of identical buildings with a landmark dropped in the middle.

### 5.2 Make urban irregularity causal

An organic city is not a random maze. Its shape should expose how it grew:
- the oldest or most important founding core;
- later expansion along roads, terraces, shorelines or useful ground;
- working areas placed near the routes/resources they serve;
- defensive layers and gates responding to real approaches;
- repairs, infill and repurposed structures from later generations;
- damaged or abandoned districts where the history explains their condition.

Not every city needs all these layers. Choose the ones supported by its history and function. Streets can be crooked, offset or pinched, but every bend should frame a view, follow a site constraint, connect two useful places or reveal a meaningful pocket.

### 5.3 Design a street hierarchy

For each settlement, draw:
- one clear primary route from the principal arrival/gate to its main civic or functional node;
- secondary streets connecting districts and exits;
- service alleys, yards and quieter paths that support believable work and housing;
- public squares or widened nodes at important junctions;
- alternate approaches and useful loops where geography permits;
- emergency/defensive routes only where the settlement's role justifies them.

Keep the primary route readable without making every street a corridor. Let secondary paths reward exploration with small useful spaces, views, stories or shortcuts. Avoid dead-end lanes that have no purpose and avoid placing every important building directly on the main road.

### 5.4 Make districts functionally and visually different

Choose only the districts the settlement needs. Examples include:
- market/trade and storage;
- housing and shared courtyards;
- craft, forge or repair yards;
- archives, study or healing spaces;
- food preparation, growing and gathering spaces;
- gates, watch and defensive works;
- sacred or memorial spaces where canon supports them.

For each district, define its purpose, relationship to neighbouring districts, dominant building footprint, street width, ground treatment, roofline, materials, lighting and everyday evidence. A city should not use the same house asset, footprint and prop cluster everywhere.

### 5.5 Give buildings a family and the skyline a rhythm

Create small/medium/large footprint families, but vary their massing, roof silhouette, orientation-safe facade details, height, condition and relationship to the street. Mix dense blocks with courtyards, yards, gaps and public space. Use workshops, storage, kitchens, gardens, stalls, repairs and visible tools to communicate occupation.

From outside the city, the skyline should have a primary landmark and a few secondary profiles—not a uniform sawtooth of identical roofs. From inside, the player should be able to recognise district changes through street shape, ground material, building proportions and local activity.

### 5.6 A settlement must be playable, not only scenic

Plan the settlement as a navigable graph:
- clear arrival and exit routes;
- at least one strong central node;
- readable connections between useful services;
- loops or alternate entrances where appropriate;
- quiet spaces for conversation, rest or story;
- combat-capable spaces only where the story requires combat;
- tested player/camera clearance at gates, alleys, stairs and bridges.

A believable alley that traps the player, hides an enemy telegraph or breaks camera framing is not finished. Make only the buildings that support play enterable; use deliberate facades and readable doorways for the rest. Do not promise interiors that are not built.

## 6. Let Eclipsia's history alter the physical world

Treat history as layered evidence, not one uniform damage overlay.

For each area, identify:
- **Before:** the function and material order of the place.
- **Disruption:** the canon-supported battle, divine event, corruption or abandonment.
- **Adaptation:** how current inhabitants survive, trade, defend, repair or avoid it.
- **Recovery/change:** what changes after relevant god deaths and cleansing, and what scars remain.

The West's battlefield should not look like the South's ash fields, the East's fouled mines and valleys, the North's preservation/stasis or the Center's destroyed divine capital. Reuse an environmental storytelling grammar, not a single damage texture.

A recovered area should show consequences: renewed growth, clearer water where canon specifies it, relit human-made forges where appropriate, reopened routes, stronger sanctuary light, repaired banners or returned activity. Graves and meaningful scars remain. Do not reset a region to a pristine pre-war state.

For the Center, preserve the canon distinction between the finale's ruined imperial/divine history and the ending's memorial garden/shared survivor space. Do not design an imperial restoration.

## 7. Density, quiet and discovery

The existing POI system remains authoritative: authored anchors first, major/minor/micro tiers, travel-time measurement, visibility pulls, route loops, coverage heatmaps and deterministic scatter only inside approved masks.

Do not force equal density across all terrain. A town, farm belt, forest, exposed plain, battlefield and corruption zone should not have the same frequency of buildings, props or encounters. Keep the roughly 30-second meaningful-POI target as a playtest starting point inside declared density zones, not a command to fill every empty landscape. Quiet areas need an authored purpose: breath, scale, danger, grief, approach or recovery. A quiet area must still have coherent terrain and a visible route promise.

Every settlement exit, major junction and POI arrival should reveal a sensible next pull, or be an intentional terminus with a satisfying payoff and clear return. A beautiful vista with no route, story or reward is not automatically content.

## 8. Pure 2D isometric production constraints

- Keep the world pure, directly authored 2D pixel art. Do not introduce 3D terrain, 3D building renders or a hybrid asset pipeline.
- New world-space pixel art follows the 256 PPU standard. UI remains screen-space.
- Plan building footprints, wall ports, collision, sorting anchors, doorways, stairs and roof/foreground occlusion together. The visible facade is not the collision footprint.
- Use authored modular architecture with supported corner, end, gate, terrace and wall-to-ground connections. Do not stretch one wall sprite around a whole city block or conceal topology gaps with vegetation.
- Compose roofs, facades, courtyards, yards, streets and foreground layers as readable 2D views. Any roof/occlusion reveal behavior must be validated in the actual game; do not assume an unimplemented transparency system.
- Keep the walkable route and actor layer readable at native phone size. A more detailed city still needs calm ground, clear intersections and quiet combat space.
- Build and approve one representative block/district first, then expand the architecture family from the approved seed. Do not produce dozens of houses before the district plan is accepted.

## 9. Acceptance checklist

A region or settlement is not ready for production art until all applicable items pass:

- [ ] Canon sources are recorded; OPEN/PROPOSED facts are not presented as canon.
- [ ] Landform, high/low areas, natural edges and height transitions are authored before POI scatter.
- [ ] Water and drainage are physically plausible and connected to their catchment.
- [ ] Biome transitions have environmental causes and are not abrupt texture swaps.
- [ ] Every settlement has a founding/site rationale and a present-day function or explicit ruin status.
- [ ] Mixed populations are allowed; regional concentrations are not treated as exclusive.
- [ ] City plan has legible paths, edges, districts, nodes and landmarks.
- [ ] Street hierarchy, public space, service routes and alternate paths are purposeful.
- [ ] Building footprints, silhouettes, rooflines and materials vary by district without arbitrary recolour.
- [ ] Historical damage, repairs, current use and recovery are visible and canon-aligned.
- [ ] POI cadence/visibility and route graph pass without uniform-density filler.
- [ ] Player footprint, camera, sorting, collision and combat readability pass in greybox.
- [ ] Production art preserves the 256 PPU / pure-2D direction and passes native-scale review.

## 10. Research references

- Nintendo, [How the developers began making (then remaking) Eastward](https://www.nintendo.com/en-ca/whatsnew/how-the-developers-began-making-then-remaking-eastward/).
- Heart Machine, [Creating the World of Hyper Light Drifter](https://blog.playstation.com/2014/03/14/creating-the-world-of-hyper-light-drifter-on-ps4-and-ps-vita/).
- Game Developer, [The Design Challenges of Children of Morta](https://www.gamedeveloper.com/design/the-design-challenges-of-quot-children-of-morta-quot-).
- Game Developer, [Exploring meaningful consequences in Unsighted](https://www.gamedeveloper.com/design/exploring-meaningful-consequences-unsighted).
- Game Developer, [Realism and Legibility in Open-World Level Design](https://www.gamedeveloper.com/design/realism-and-legibility-in-open-world-level-design) (Breath of the Wild spatial-legibility analysis).
- UnGeek, [FromSoftware's Yasuhiro Kitao interview on Elden Ring](https://www.ungeek.ph/2021/08/full-interview-fromsoftwares-yasuhiro-kitao-shares-big-elden-ring-details/).

These sources support the design principles above; they do not establish that Eclipsia's runtime or content already implements them.
