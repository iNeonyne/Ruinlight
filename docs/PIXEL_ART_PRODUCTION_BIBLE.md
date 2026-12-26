# Eclipsia — Pure 2D Isometric Pixel-Art Production Bible

**Status:** production direction for new visual work, effective 2026-12-26.  
**Authority:** Neonyne's explicit direction. This document extends, but does not override, story/canon, Elyra identity, palette semantics, asset status, or the locked tile/camera contracts in the linked project documents.

> **Non-negotiable direction:** Eclipsia is a 100% 2D isometric pixel-art game. Final game assets are authored directly as 2D pixel artwork. No 3D models in the game, no rendered 3D assets, and no 3D-to-sprite production pipeline. Blender may be used as an optional spatial reference or planning aid only; a Blender render must never become, or be converted into, a production game asset. Existing 3D study files are archived reference material, not production inputs.

## 1. The visual promise

Eclipsia should feel like **beautiful ancient places surviving in a damaged world**. The first impression is a composed illustration; the second is a readable action game. A screenshot should have a clear focal point, a strong path through the scene, believable material volume, and one or two memorable magical accents. During combat, the same scene must become quieter and easier to parse rather than visually louder.

The chosen direction is detailed atmospheric pixel art (detail level C): deliberate pixel clusters, rich but controlled material treatment, strong silhouettes, stepped lighting, and carefully placed small details. Detail is concentrated where it communicates form, identity, history, or interaction. It is not a mandate to fill every empty pixel.

### Visual pillars

1. **Readable at play size.** The player, enemy, telegraph, walkable route, interactable, and objective must be understood on a phone display with the HUD present.
2. **Painterly composition, pixel construction.** Use large value masses and intentional clusters to create an illustrated scene, but every final edge and colour transition belongs to the pixel grid.
3. **Hand-painted depth.** Volume comes from top/front/side planes, stepped shading, overlaps, cast/contact shadows, and perspective cues painted into 2D sprites—not 3D models or 3D renders.
4. **Quiet world, expressive focal points.** Environment values and saturation support the cast and gameplay signals. White crystals, corruption, sanctuary light, and enemy telegraphs have controlled visual priority.
5. **One game, one style family.** Characters, enemies, tiles, props, architecture, VFX, and UI share the same camera logic, pixel discipline, light direction, palette semantics, and finishing quality.

### The emotional read

- The world is old, scarred, and still beautiful. Ruins should have history and purpose, not look like random rubble piles.
- Nature is reclaiming places slowly. Grass, roots, moss, vines, and weathering follow surfaces and cracks.
- Magic is rare enough to matter. The brightest pixels are reserved for game-critical light and focal moments.
- Elyra's current production-v3 identity in the Art & Asset Bible remains authoritative. This document does not redesign her.

## 2. Source of truth and project locks

Read these before creating assets:

- Story, species, world, and character canon: `docs/gdd-canon.md` and `docs/00_MASTER_GDD.md`.
- Current art identity and asset-status rules: `docs/04_ART_ASSET_BIBLE.md`.
- Global visual language, 2D production craft, composition, and art gates: this document.
- Character cell/pivot/rig contract: `skills/eclipsia_game_dev/pixel-rig-spec.md`.
- Pixel craft techniques: `skills/eclipsia_game_dev/pixel-design-deep-merge.md`.
- Ground geometry and transition implementation: `game/Docs/ISO-TILE-SYSTEM.md`.
- Camera, import, naming, and density limitations: `game/Docs/PIXEL-PERFECT-AND-ASSET-NAMING.md`.
- Runtime integration: `game/Docs/PIXEL-ART-UNITY-PIPELINE.md`.
- First-area pilot: `docs/first-area/PIXEL-ART-PILOT.md`.

When these disagree, do not invent a third standard. Preserve canon and the current project contracts, report the exact conflict, and request a scoped decision through the normal agent workflow.

## 3. Absolute 2D-only production rule

### Allowed

- Direct pixel drawing in LibreSprite or another approved 2D pixel editor.
- Hand-authored 2D sprite sheets, tile sheets, cutout sprites, layered 2D backgrounds, portraits, icons, UI, and pixel VFX.
- Procedural 2D assistance for deterministic masks, palette checks, sprite packing, tile maps, variants, and validation, provided the final visible pixels are inspected and polished.
- Optional Blender use for spatial measurements, rough composition reference, or camera/footprint planning only. Do not render from it for production art.
- Tiled or another approved 2D map editor for layout, data, and tile placement.

### Not allowed for production assets

- 3D models, 3D meshes, 3D animation rigs, or 3D runtime rendering.
- Rendering 3D scenes, models, primitives, or animated clips into pixel sprites.
- Converting a 3D render into a pixel-art texture and calling the result hand-authored art.
- Voxel/stacked-3D asset production, normal-map lighting, 3D impostors, or a hybrid 2D/3D scene.
- Perspective camera, free-rotating 3D props, or 3D lighting used as the production source of the final image.
- Smooth gradients, blur, anti-aliased sprite edges, bilinear filtering, mipmaps, or compression artefacts that soften the pixel grid.

Existing files under `docs/briarford-house-3d/` remain archived study/reference material only. They are not a production pipeline, not approved runtime assets, and not a source from which new production sprites should be rendered.

## 4. Pixel grid, scale, and asset dimensions

The repo already has a measured camera and asset system. Keep it; do not create an alternate pixel scale.

| Asset family | Current contract | Production rule |
|---|---|---|
| All new world-space sprites: characters, terrain, architecture, props, vegetation, enemies, crystal shards, VFX | 256 PPU | **New universal production pixel grid** |
| UI / HUD / screen-space graphics | Independent screen-space reference resolution and canvas scaling | Not governed by world-space PPU |
| Standard ground diamond | 512×256 px, 2×1 world units | Exact 2:1 dimetric geometry at 256 PPU |
| Elyra body | Preserve existing approved frame/cell proportions in world units; re-author source pixels at 256 PPU | Foot-centre pivot; see character spec; do not blindly upscale old frames |
| Wide hero action poses | Preserve approved world-space frame/cell proportions, re-author at 256 PPU | Preserve foot row and identity |
| Existing 48/128 PPU assets | Legacy assets pending controlled re-authoring/migration | Not a new production tier; preserve world dimensions, pivots, silhouettes and status until replacement passes review |
| Existing HD ground tile family | Existing implementation is documented in `ISO-TILE-SYSTEM.md` | Do not treat this as blanket permission for new 128-PPU tile production until the documented tier conflict is explicitly resolved |

Rules:

- 256 PPU is the sole new production authoring density. Do not introduce 48, 64, 128, or 264 PPU as new asset tiers.
- All newly authored world-space production sprites use 256 PPU, including environment tiles, characters, VFX, props, and architecture. UI/HUD layout and scaling remain screen-space concerns.
- No new 48/128 PPU exceptions. Legacy assets remain usable only as explicitly tracked migration items until replaced or formally grandfathered.
- A texture's pixel dimensions do not determine its world size by themselves. PPU, pivot, and declared world height must be explicit in metadata.
- Do not resize a sprite per scene or by eye. Correct the source dimensions, declared tier, pivot, or world-height metadata.
- Do not use fractional scaling or arbitrary bitmap rotation. Keep integer scaling and nearest-neighbour sampling.
- The 256 PPU standard requires a coordinated camera/screen-density migration. Do not assume the current camera displays one source texel per screen pixel; validate integer scaling, shimmer, readable detail and phone performance at native gameplay size.

## 5. Composition: make every screen intentional

Build a scene as a composition, not a pile of sprites.

### Screen hierarchy

1. Player and immediate combat target.
2. Enemy danger telegraphs, hit feedback, and active ability effects.
3. Interactables, objectives, sanctuary, exits, and key landmarks.
4. Architecture and terrain that explain navigation and location.
5. Decorative life: plants, debris, tiny props, distant silhouettes, ambient particles.

Lower layers must not steal contrast, saturation, animation frequency, or silhouette complexity from higher layers.

### Leading the eye

- Establish one primary focal point per camera view. Secondary points should not compete at the same value and saturation.
- Use roads, cracks, walls, vegetation edges, banners, and light pools to lead the eye toward the next useful location.
- Frame the play space with foreground shapes at the sides or corners, but never cover the player, enemies, telegraphs, or interact prompts.
- Keep the critical route more legible than optional branches. Use composition and landmarks instead of decorative arrows everywhere.
- Preserve negative space around combat. Do not place dense grass, rubble, high-contrast floor cracks, or particle layers under enemy telegraphs.
- Put a recognisable silhouette or colour/value landmark at each important decision point.
- Avoid perfectly even prop spacing, repeated identical clumps, random scatter, and decorative symmetry that makes natural spaces feel procedural.

### Depth without 3D

Create depth with authored 2D layers:

- **Far background:** sky, distant mountain/castle shapes, far tree masses, atmospheric silhouettes.
- **Back environment:** distant walls, rooflines, towers, and architectural masses.
- **Playable ground:** clean tile plane and clear traversal boundaries.
- **Midground structures and props:** walls, columns, shrine, wagons, trees, gates, rubble, and interactables.
- **Actors and foreground occluders:** y-sorted characters plus foreground leaves, walls, arches, or branches that can occlude by explicit rules.
- **Atmosphere:** sparse dust, drifting leaves, embers, fog bands, or corruption motes, each on its own controlled layer.

Use overlap, scale, value compression, colour temperature, and occlusion to imply distance. Distant forms should be simpler, lower contrast, and less saturated than playable foreground objects. Parallax is optional and subtle; it must not distort the isometric world or make a supposedly walkable surface appear to move.

### Scene detail budget

- Large shapes first: ground field, architecture, vegetation masses, focal landmark.
- Medium forms second: columns, broken walls, shrine pieces, wagons, banners, roots, rocks.
- Small accents last: cracks, flowers, loose stones, window marks, grass blades, glints.
- Do not add small accents until the first three levels read at native display size.
- Reserve the busiest pixel clusters for focal assets, not every tile in the scene.
- Every repeated prop has authored variation or controlled placement variation; do not duplicate identical stamps in a visible pattern.

## 6. Materials and painted volume

All material volume is painted directly into 2D pixel art. The shared light direction remains above/front-left. Use the existing material ramps and palette semantics in `docs/04_ART_ASSET_BIBLE.md`; no asset author may create a new gameplay colour role unilaterally.

| Material | Visual treatment |
|---|---|
| Marble and pale stone | Broad plane shapes; top plane lightest, front plane mid, side/underside darker. Chips, cracks, and vines follow the structure and stop at plane boundaries. |
| Weathered stone and battlefield dirt | Large value groups; broken edges and compact crack clusters. Avoid high-frequency noise across the whole ground. |
| Wood | Clear plank direction and a small number of grain clusters. End grain and joinery are distinct; never draw every grain line. |
| Metal and armour | Hard plane changes, tight highlight clusters, darker reflected bands, and readable panel separation. Use the existing cast outline rules. |
| Cloth and banners | Large folds following gravity, with a limited number of broad shadow shapes. Motion is kept to a few purposeful pixel frames. |
| Foliage and roots | Read first as grouped clumps and leaf masses. Individual leaves/blades appear mainly at the silhouette edge. |
| Water and pools | Dark, calm value mass with sparse horizontal pixel highlights. Corruption pools use the corruption palette, not generic blue glow. |
| White crystal | Faceted white planes with a bright plane and a deep plane. Glow is a separate effect layer; the shard itself remains sharply defined. |
| Corruption | Unnatural black-violet mass, fissures, pools, and rifts. It must never read as white crystal or as the Void element. |
| Gold and sanctuary materials | Muted antique-gold fittings with small bright accents. Sanctuary light is a controlled focal cue, not a large yellow wash. |

Dimensionality should come from plane changes and contrast, not from outlining every internal edge. Use selective outlines, not a black cage around every object. Contact shadows are separate 2D sprites or painted contact shapes that align with the pixel grid.

## 7. Palette and value hierarchy

The palette is semantic. The locked colour assignments in Art & Asset Bible §4 win; this document does not add alternative hues or reinterpret character identity.

- White/pale-lavender/grey ramps are the crystal family.
- Purple-black is corruption; Elyra's purple is limited to her matte dress lining.
- Red/coral is reserved for Elyra's eyes/gems, enemy danger language, and the defined heraldic/roof exceptions.
- Gold is limited to Elyra's defined hardware, sanctuary fittings, healing/repair, and Radiance's warm white-gold accents.
- Navy is reserved for the defined banner/signage role.
- Void, Ember, Radiance, and corruption remain distinct; corruption is not an element.
- Never rely on colour alone for gameplay. Pair danger with shape, pulse, pattern, or motion. Critical silhouettes keep the documented ≥3:1 local value contrast.

Before adding detail, test the scene in grayscale and as a tiny thumbnail. Aim for 3–5 main value groups at scene level: background, ground, architecture, actors, and focal/gameplay accents. The brightest and most saturated pixels should be deliberately scarce. If the scene feels muddy, fix value grouping and silhouette before adding highlights.

## 8. Pixel construction rules

Use the deeper craft guide in `skills/eclipsia_game_dev/pixel-design-deep-merge.md`. These project rules are the minimum:

- Think in clusters, not isolated single pixels. A cluster must describe a plane, contour, material change, identity cue, or gameplay signal.
- Use consistent diagonal stair-step rhythm. Curves tighten deliberately; do not mix random 1/3/1/2 runs.
- Avoid banding: do not trace a silhouette with parallel shading bands.
- Avoid doublies: two closely parallel lines of identical tone that look like accidental doubled edges.
- No pillow shading, random speckles, noisy dithering, or unstructured gradients.
- Keep deliberate negative-space gaps between limbs, hair, shards, weapons, and nearby props stable across animation frames.
- Dithering is a named material treatment, not a global texture. It must use approved adjacent ramp colours and pass shimmer/readability checks.
- No anti-aliasing against transparency. No soft halo baked around opaque sprite edges.
- A single one-pixel accent is allowed only where it has a specific job and is registered as an exception (for example a shard tip, eye glint, or VFX spark).

## 9. Characters, enemies, and animation

The Art & Asset Bible §3 and `pixel-rig-spec.md` define Elyra and the character construction. This section adds only presentation rules.

- Identity sheet before any character batch: silhouette dimensions, grid/cell, palette ramps, face modules, signature details, left/right asymmetry, do-not-change list, and allowed variations.
- Approve cardinal views before diagonals. Back view has no face. Elyra and major bosses are authored in all 16 directions and never mirrored. Minor NPCs/enemies may use 8 directions where their design permits.
- Preserve the foot-centre pivot, foot row, head-to-body proportions, and facing-specific details across every frame.
- Build the silhouette and large colour masses before facial detail, trim, or particles.
- Animate with purposeful anticipation, action, impact, and recovery. Strong poses matter more than extra in-between frames.
- Keep contact shadows separate. Shards, core glow, cloth accents, and weapon forms remain separate rig/VFX layers where the rig spec requires.
- Basic attacks are quick and visually restrained. Skill attacks have a readable anticipation and impact. The ultimate owns the strongest frame, silhouette change, and light event.
- Low-health Elyra presentation must respect canon and current identity approvals. Do not turn a concept-only reveal into production art or story canon.

Use the current frame budgets and exact direction order in `pixel-rig-spec.md`. The project is not authorised to silently expand the character animation plan or redesign a character.

## 10. Environment, tiles, and architecture

### Terrain and ground

- Build the ground from the true 2:1 diamond lattice in `ISO-TILE-SYSTEM.md`. The standard art tile is 512×256 px at 256 PPU.
- A ground tile communicates material and traversal before texture. Use restrained texture frequency; reserve strong cracks, corruption patterns, and bright accents for authored landmarks.
- Each material family needs a clean interior tile and a deliberate transition system. Test a complete 3×3 repeat and a larger field at gameplay scale.
- Directional edges, convex/concave corners, junctions, and material borders must use the existing TerrainTransition contract; fringe-ring tiles are not substitutes for directional pieces.
- Do not invent a new tile key, material, PPU tier, or transition convention outside the `ISO-TILE-SYSTEM.md` contract.
- A tile set is not accepted because each tile looks good separately. The repeated field, seams, sorting, movement readability, and boundary walk-test are the asset.

### Architecture

- Design reusable 2D sprite modules for wall runs, corners, caps, archways, pillars, gates, rooftops, broken sections, windows, and interior cutaways.
- Each module needs a clear attachment edge, depth/sort anchor, ground footprint, and collision footprint when applicable.
- Architecture should look structurally plausible: wall thickness, roof overhang, pillar base/cap, broken masonry, foundations, and visible interior depth are painted as pixel planes.
- Vary damage at structural joints and impact points. Do not place cracks randomly across every surface.
- Use a small kit of coherent parts and authored variants to build larger landmarks. Do not use one sprite stretched to fake a different scale.

### Nature and dressing

- Nature grows from cracks, edges, wet areas, and sheltered corners. It must respect walkable space and not conceal telegraphs or interactables.
- Props should tell a short environmental story: a dropped shield near a breach, a broken banner facing the wind, a cart damaged along a route, or roots splitting an old wall.
- Place every prop for a purpose: navigation, composition, history, gameplay, or reward signposting. If none applies, remove it.
- Large props need side-by-side checks against Elyra, the player camera, and common backgrounds before a batch.

## 11. VFX and combat readability

- All VFX are authored as 2D pixel sheets/parts or deterministic 2D pixel effects. Do not use particle systems that draw smooth 3D billboards or blurry procedural glows.
- Use the fixed colour language in Art & Asset Bible §4. No effect may borrow another system's colour identity.
- Separate effect components: crisp source shape, optional pixel glow overlay, particles, ground decal/telegraph, impact flash, and lingering residue.
- Telegraphs are visible before damage, match the true hit radius, and remain clear under the HUD and foreground occlusion. Shape/pattern plus coral/red pulse communicate enemy danger.
- Keep the hero silhouette readable through the player's own VFX. Limit simultaneous particles and avoid covering the enemy wind-up.
- Use stepped frame timing and purposeful holds. The ultimate can briefly dominate the screen; ordinary attacks must not compete with it.
- Sprite glow should be a separate low-resolution, palette-controlled layer with point sampling. If glow loses crisp boundaries at target resolution, remove it rather than blur it.
- Dust, leaves, sparks, embers, and corruption motes should be sparse and move with a clear direction. Avoid constant screen-wide particle noise.

## 12. UI and presentation

- UI is a designed 2D pixel-art system, not a miniature world. The UI craft guide and UI systems spec govern interaction.
- Use 256 PPU source art with point filtering, clear panel edges, consistent icon silhouettes, and a restrained palette. UI layout/scaling remains governed by its independent screen-space rules.
- Never bake functional text into a background panel or icon. Use runtime text with a tested pixel-compatible font and deliberate line spacing.
- Touch controls must not obscure the most important combat telegraphs or critical character silhouette.
- Keep the HUD hierarchy clear: health/state, active form/skills/cooldowns, objective/interact prompt, then secondary information.
- Check every screen at real phone size and at the smallest supported view. Enlarged screenshots are for pixel inspection only, never the final readability verdict.

## 13. Backgrounds, weather, and atmosphere

- Distant silhouettes use fewer clusters and fewer value steps than playable props.
- Atmospheric colour shifts are represented with authored palette variants or point-sampled overlays; never a smooth full-screen gradient that washes away the pixel grid.
- Weather is a separate 2D layer (for example sparse rain pixels or drifting leaves), with a conservative particle budget and no gameplay occlusion.
- Animated environmental accents should be small and purposeful: a banner edge, a few grass tips, a window light, a fire, or one pool ripple. Avoid animating every object.
- Keep the camera stable. Avoid uncontrolled camera zoom, rotation, or parallax that causes the world lattice to shimmer.

## 14. Production workflow

1. Read canon and existing asset inventory. No new placeholder assets are permitted unless explicitly authorised for greybox/form tests.
2. Prove the level layout in greybox. The level-design skill and current West greybox define collision, navigation, camera, scale, and POI locations. Art must fit the proven map.
3. Make a composition sheet: one gameplay camera view, focal landmark, foreground frame, route, actor scale, palette strip, and value thumbnail. Label it concept/reference, not production.
4. Create a small native-grid 2D pilot: one tile family sample, one prop, one architecture module, one actor/character sample or approved candidate, and one VFX sample. Do not batch until the side-by-side review passes.
5. Author directly in 2D. Draw at native dimensions, in the approved pixel grid and palette. Do not render 3D source.
6. Export with exact metadata. Preserve source layers and versions. Use the existing asset naming/manifest policy. Keep export lossless.
7. Integrate into the actual Unity camera and scene. Test sorting, occlusion, collision footprint, ground contact, and readability in context.
8. Run measured QC: technical checks, palette/alpha checks, contact sheets, native-size screenshots, 50%/25% checks, grayscale, busy backgrounds, and animation consistency.
9. Independent review. Maker and final checker must be different people/agents. Candidate and final labels follow `docs/04_ART_ASSET_BIBLE.md`. Do not call a document change, art batch, or render "final" without the actual gate evidence.

### Reusable asset brief

Every new asset ticket should state:

- Stable asset ID and gameplay/story purpose.
- Asset category and filename prefix.
- Source dimensions, frame cell, PPU tier, pivot, declared world height where applicable.
- In-game world footprint and collision footprint.
- Direction count, animation frame count, timing, and mirror policy.
- Approved palette/ramp IDs and colour-role restrictions.
- Silhouette, material planes, lighting, outline, and shadow rules.
- Sorting/occlusion role and foreground/background relationship.
- Existing reference assets to match and references explicitly not to copy.
- Provenance/licence, source project, and export procedure.
- Exact validator, screenshot, and independent-review acceptance conditions.

## 15. Visual quality gates

No single score can waive a hard failure. A batch passes only when every hard gate passes.

| Gate | Required proof | Automatic fail examples |
|---|---|---|
| Canon and identity | Canon + identity-sheet comparison | Changed Elyra identity, species coding, unapproved story/region design |
| 2D-only source | Editable 2D source and export provenance | 3D render source, 3D model/scene used for final asset |
| Pixel craft | Native-grid close-up and cluster review | Blur, resampling, AA fringe, noisy isolated pixels, broken diagonals |
| Palette | Measured palette audit and semantic check | Off-role red/purple/white/gold/navy or unclear element/corruption signal |
| Silhouette | Native-size view plus 50%/25% reduction | Player/enemy/prop merges into background or loses interaction cue |
| Value | Grayscale thumbnail and local critical contrast | No hierarchy, critical shape below required contrast |
| Composition | Full gameplay-camera screenshot | Competing focal points, blocked route, cluttered combat space |
| Tile integrity | 3×3 repeat plus boundary walk-test | Visible seams, wrong transition piece, inconsistent ground material |
| Runtime | Unity screenshot and sorting/collision tests | Wrong y-sort, wrong ground contact, clipping, obscured telegraph |
| Animation | Contact sheet and in-engine playback | Foot jitter, direction drift, identity/lighting flips, unstable negative space |
| Mobile | Target-aspect screenshot; POCO proof where gate requires it | Unreadable at native size, HUD overlap, claimed device result without evidence |
| Performance | Profiler/device trace where applicable | Unmeasured FPS/thermal claim or avoidable renderer/overdraw regression |
| Provenance | Manifest and licence record | Unknown origin, missing licence, untracked source |

The strict-final promotion rule remains the one in `docs/04_ART_ASSET_BIBLE.md`: independent checker, measured rubric, in-engine playtest, and device proof where applicable. Static assets do not require a separate device proof per asset if the documented editor/phone-resolution and sorting walk-test is complete; the wider scene gate remains separate.

## 16. The first visual milestone

Build one polished visual slice in the existing Western Awakening Battlefield greybox before expanding art production. The detailed implementation and ticket list live in `docs/first-area/PIXEL-ART-PILOT.md`.

The slice must prove, together:

- One coherent ground field and correct terrain transitions.
- One readable architectural landmark and one secondary structure.
- One natural/vegetation group and a small environmental-storytelling cluster.
- Elyra at actual gameplay size with the current approved identity.
- One approved enemy or candidate that reads against the same backgrounds.
- One crystal/skill effect and one enemy telegraph with distinct visual language.
- Correct camera, sorting, foreground occlusion, HUD, and touch controls.
- A complete scene screenshot that looks composed in motion and at rest.

Do not scale up art production until this slice reads as one game at target phone size.

## 17. Repetition and architectural connectivity

The game must not look assembled from a small handful of visibly repeated props. Follow `game/Docs/WALL-CONNECTIVITY-AND-VARIATION.md` for the required wall graph, connector coverage, variation rules, automated checks, and acceptance tests. Distinctive props/landmarks must not repeat visibly within one camera view; structural connector repetition is permitted only where function requires it and must use approved variants and composition breaks.

## 18. Final rule

**If it looks impressive only when enlarged, it is not done. If it only works on a transparent checkerboard, it is not done. If it required a 3D render to create, it is not Eclipsia production art.**

The target is a beautiful, readable, fully 2D pixel-art game—not a 3D game wearing a pixel filter.
