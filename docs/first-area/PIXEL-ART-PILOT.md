# First-Area 2D Pixel-Art Pilot — Western Awakening Battlefield

**Purpose:** prove the complete Eclipsia look in one representative gameplay slice before expanding environment or cast production.  
**Authority:** `docs/PIXEL_ART_PRODUCTION_BIBLE.md`, `docs/04_ART_ASSET_BIBLE.md`, current GDD canon, and the existing West greybox.  
**Important:** this is a production plan, not a claim that the art or Gate 1A is complete.

## 1. Target result

Create one polished, playable-camera composition that looks like Eclipsia at native phone size: a scarred battlefield being reclaimed by nature, with pale marble ruins, a warm sanctuary focal point, restrained navy/red heraldry, green growth, and visually distinct black-violet corruption.

The pilot must be recognisably part of the current West setting and the approved first-area style reference at `docs/first-area-style-reference.webp`. It must not invent a new region palette, change character canon, or redesign the map.

## 2. Fixed constraints

- Work inside the existing Western Awakening Battlefield greybox and its current camera, collision, and sorting data. Do not move boundaries or change map scale as an art shortcut.
- Art is 100% 2D pixel artwork authored directly on the approved grid. No 3D model, render, bake, or 3D-to-sprite conversion is permitted.
- Author new pilot art at 256 PPU, using 512×256 px standard ground diamonds for 2×1 world units. Existing 48/128 PPU assets may appear only as clearly tracked legacy placeholders during migration, never as evidence that the new standard is implemented.
- Use the current Elyra production-v3 identity and current palette semantics. Do not use superseded Elyra concepts or old research palette sheets.
- No new placeholders. Use approved existing candidates/final assets, or create production candidates through a scoped ticket. Any test stand-in requires explicit greybox/form-test authorisation and must be clearly labelled.
- Keep asset status truthful: concept, candidate, production, final. The pilot itself does not make an asset final.

## 3. One camera view, five layers

Compose one representative camera view with these layers:

1. **Far read:** distant broken skyline / ruined architectural mass in low contrast. It frames the place but does not compete with gameplay.
2. **Terrain read:** a clean ground route with material transitions and enough quiet space for movement and combat.
3. **Landmark:** sanctuary or approved shrine focal point. It must be easy to spot, easy to approach, and visually stronger than decoration.
4. **Story dressing:** a small number of purposeful war remains, broken banners, stone fragments, or abandoned equipment that explain the battlefield without graphic clutter.
5. **Nature and corruption:** one coherent clump of reclaiming vegetation and one controlled corruption feature. They must remain visually distinct and not camouflage the walkable route.

A single camera view should contain one dominant focal point and a clear route to it. Do not fill the screen edge-to-edge with details.

## 4. Required proof assets

Select from the existing inventory first. The list below defines what the pilot must demonstrate, not permission to create placeholders or duplicate assets.

| Proof area | Required example | Review question |
|---|---|---|
| Ground | One 3×3 field with material interior + correct directional transition pieces | Are the lattice, seams, and material boundary correct? |
| Architecture | One wall/column/arch or approved structural module | Does painted plane shading communicate thickness without 3D source? |
| Landmark | Approved shrine/sanctuary asset or scoped 2D production candidate | Is it the unmistakable focal point? |
| Nature | One foliage/tree/roots group | Does it read as grouped plant forms, not texture noise? |
| War remains | One purposeful debris/battle-remains cluster | Does the placement tell a story and preserve the route? |
| Player | Current Elyra v3 at real gameplay scale | Does her silhouette and white crystal identity survive all backgrounds? |
| Enemy | One approved enemy/candidate matching cast style | Is it distinct from corruption and readable against the scene? |
| Player VFX | One white crystal / Radiance effect that matches the current form spec | Does the effect support rather than hide Elyra? |
| Enemy warning | One coral/red telegraph at its true hit radius | Is the danger immediately clear and never confused with player magic? |
| UI | Actual HUD and touch controls in place | Is the composition still readable with controls visible? |

If an asset class has no approved candidate, open the required production ticket rather than substituting a 3D render or an unlabelled placeholder.

## 5. Wall connectivity and asset diversity (mandatory)

The pilot must include a representative wall/architecture network, not just isolated attractive wall sprites. Follow `game/Docs/WALL-CONNECTIVITY-AND-VARIATION.md`.

Required in the pilot: a long straight run, both inside/outside turns, a terminated end, at least one junction where the greybox requires it, a pillar/gate connection if present, a terrain join, and a streamed-cell boundary join where the area crosses one. Show the logical wall graph, selected module IDs, port overlay, collision overlay, and final in-game view. The automated validator must report zero unintended disconnected joins and zero unresolved supported masks. If the current greybox contains no T/cross/gate/height transition, document that and test the module family in a dedicated validation fixture instead of omitting the test.

**Anti-repetition check:** the same distinctive prop, pillar cluster, tree silhouette, rubble pile, damage pattern, or landmark must not appear twice in the same camera view or in immediately adjacent composition zones. Reuse of functional wall connectors is allowed only with identical connection geometry and approved authored surface variants. The reviewer must inspect the full scene and a duplicate/variant contact sheet. Do not solve repetition by arbitrary recolouring or random scattering.

## 6. Composition and lighting checks

- The route and sanctuary remain identifiable within a 0.7-second glance.
- The player and enemy have clear negative space around their silhouettes.
- The brightest/saturated pixels belong only to the intended focal and gameplay signals.
- Marble is pale and warm, but does not wash out Elyra's white hair or white shards.
- Corruption remains black-violet and does not read as Void or white crystal.
- Ground texture is calm enough for telegraphs and movement.
- The shared above/front-left light is consistent across the view.
- Painted shadows reinforce contact, but do not become dark puddles under every prop.
- Foreground dressing never hides player, enemy, route, item prompt, or telegraph.
- The screenshot works both as a still and during a short camera/player movement test.

## 7. Review pack

The producing agent supplies:

1. Full camera screenshot with HUD and touch controls.
2. Same view with actors/UI hidden, to inspect environment composition.
3. Elyra and enemy at native size on warm light, dark, and busy backgrounds.
4. Grayscale thumbnail and 50%/25% reduction.
5. Tile family 3×3 repeat, plus a border walk-test screenshot.
6. Contact sheets and metadata for every animated set.
7. At least one combat capture showing wind-up, telegraph, impact, and recovery.
8. Asset manifest, provenance/licences, validator output, and a list of known gaps.
9. Unity sorting/occlusion evidence. POCO trace only when making device/performance claims or completing the wider scene gate.

All images must be labelled by status and context. A concept render or enlarged pixel preview is not an in-game screenshot.

## 8. Acceptance gates

The independent reviewer is not the asset maker. Each gate is pass/fail; all are mandatory for the pilot.

- **Style:** all asset classes look like one coherent 2D pixel-art game.
- **Composition:** focal hierarchy, route, landmark, and negative space read at native camera scale.
- **Pixel quality:** no blur, resampling, off-grid clusters, palette fringe, random noise, or inconsistent diagonal rhythm.
- **Depth:** materials and structures have painted 2D volume through planes and overlaps; no 3D-derived pixels.
- **Character consistency:** Elyra identity, proportions, foot row, shards, and palette remain stable.
- **Gameplay:** collision, y-sort, occlusion, walkable surface, telegraphs, and interactions remain correct.
- **Mobile:** readable at the actual intended display size with HUD/touch controls.
- **Status/provenance:** every asset has a manifest and correct candidate/production/final classification.
- **Performance:** no unmeasured device claim; profiler/device evidence accompanies any claim affected by the new visuals.

A failed gate returns the pilot to the relevant asset/style pass. Do not start a region-wide batch based on a partial pass.

## 9. Ticket breakdown

1. **Art-direction sheet:** one composition and value/palette sheet derived from the approved first-area reference and locked palette roles.
2. **Ground proof:** 3×3 field, directional transitions, seam test, and ground-boundary walk-test.
3. **Architecture proof:** one approved structure module with front/top/side pixel planes, anchors, pivot, and collision footprint.
4. **Nature/dressing proof:** one foliage group and one small environmental-storytelling cluster.
5. **Cast proof:** integrate current Elyra and one enemy candidate; review same-scale lineup and background contrast.
6. **Combat proof:** one crystal effect, one enemy telegraph, one impact/recovery sequence.
7. **Unity integration:** import metadata, atlas settings, sorting/occlusion, HUD/touch, and a real camera capture.
8. **Independent review:** score the gates above, file exact rework tickets, and record accepted style references.

The coordinator can parallelise work only after the art-direction sheet, pixel scale, palette roles, and asset interfaces are frozen. Merge art through one integration owner to prevent mismatched palettes, pivots, sorting, or metadata.

## 10. Exit condition

The pilot is complete only when the independent reviewer records all gates as PASS and the first-area camera view reads as one polished, coherent Eclipsia scene at native phone size. This is a visual-direction milestone; it does not by itself pass Gate 1A or authorise an APK/release.
