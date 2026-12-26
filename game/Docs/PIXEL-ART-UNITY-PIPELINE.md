# Eclipsia — Unity 2D Pixel-Art Runtime Pipeline

**Scope:** Unity 6000.3.31f1, Built-in Render Pipeline, Android-first.  
**Authority:** `docs/PIXEL_ART_PRODUCTION_BIBLE.md` + `docs/04_ART_ASSET_BIBLE.md`.  
**Policy:** all visible production art is 2D pixel artwork. This document does not authorise a renderer migration, a new package, a new PPU tier, or an asset-production batch.

## 1. Runtime contract

- Render the world as 2D sprites and 2D tile/quad data. A merged mesh is permitted only as an optimization for flat 2D sprite/ground quads; do not use 3D meshes, 3D materials, 3D lighting, or model renderers as visible game content.
- Preserve the current Built-in Render Pipeline and custom camera implementation. Do not migrate to URP or replace the camera with Unity's Pixel Perfect Camera component as part of an art ticket.
- Preserve the current 60 Hz simulation / 120 FPS render target and existing performance budgets.
- The camera is orthographic and dimetric. Do not add perspective, camera roll, free rotation, or arbitrary zoom transitions.
- New artwork is source-authored at its declared pixel dimensions, not generated from a 3D scene.
- Keep scene art, gameplay state, collision, and sorting separate. Visual assets must not silently change collision or map data.

## 2. Camera and pixel stability

Use the current implementation in `GreyboxCamera` and `PixelPerfectCameraMath` as the runtime source of truth.

- Camera output and snapping must be migrated and validated for the 256 PPU production tier; do not change camera math by assumption. Do not independently snap actor transforms if that causes visible movement judder.
- The camera's current safe view-height band, clamp behaviour, resolution re-solve, and dynamic-resolution limitations remain in force. See `PIXEL-PERFECT-AND-ASSET-NAMING.md`.
- Test at actual target aspect ratios. The POCO-class landscape view at 2712×1220 is a reference test resolution, not a claim that all devices render identically.
- At 256 PPU, source texels may map to sub-screen-pixel sizes at the current camera scale. Do not hide this with smoothing. Measure the actual mapping and validate pixel stability, detail readability and memory on target Android hardware.
- No camera or PPU changes may be smuggled into an art-quality fix. A density change requires a separate proposal with measured screenshots and a documented design decision.

## 3. Texture import contract

For new standard pixel sprites:

- Texture Type: Sprite (2D and UI).
- Sprite Mode: Single or Multiple as declared by its sheet metadata.
- Pixels Per Unit: 256 for all newly authored production sprites. Legacy assets retain their existing import setting until individually migrated.
- Mesh Type: Full Rect where stable cell geometry or sorting requires it.
- Filter Mode: Point (no filter).
- Compression: None on default and Android platform override.
- Generate Mip Maps: off.
- Wrap Mode: Clamp unless a documented tiled texture needs Repeat.
- sRGB: on for colour artwork.
- Alpha: hard/binary for standard sprites; only named VFX/telegraph assets may use authored transparency within their effect budget.
- Extrude/padding: enough atlas padding to prevent adjacent-cell bleed; current art bible uses 4–8 px minimum.
- Do not allow NPOT scaling, automatic resize, bilinear filtering, JPEG conversion, or texture settings inherited from Unity defaults.

There is no new HD prop exception: all new production art is authored at 256 PPU. Existing 48/128 PPU assets are legacy and require explicit migration tracking, not blind resampling.

## 4. Sprite organization and sorting

Use existing registered names, GUIDs, and import metadata. Keep source art and runtime exports distinct.

- New runtime images go under existing canonical art folders and use registered prefixes: CHAR, ENV, TIL, PROP, VFX, CRY, UI. Do not mass-rename legacy assets or change GUIDs.
- Every character sprite has a foot-centre pivot and stable foot row. Every prop declares its intended sort anchor and ground footprint.
- Sort actors by foot position using the existing y-sort implementation. Multi-part characters use their existing grouping/SortingGroup contract so limbs, weapons, and shards do not sort independently through each other.
- Static architecture and large props need explicit depth anchors. Do not derive a tall wall's order from its sprite centre.
- Foreground occluders are separate 2D sprites/layers. Any fade rule must be deterministic and must not hide a telegraph or interactable.
- Contact shadows remain separate 2D sprites/marks below the actor/prop. They must match the ground plane and be pixel-snapped; do not use realtime 3D shadow maps.
- Never change sorting IDs or layer enums without migration tests and a clear compatibility reason.

## 5. Ground, tilemaps, and merged geometry

The visual source is always a 2D sprite sheet. Unity may draw it through Tilemap/SpriteRenderer or through the existing merged ground-quad implementation.

- Preserve the true 2:1 dimetric tile transform and the geometry in `ISO-TILE-SYSTEM.md`.
- Keep walkable ground, cliffs, wall faces, height transitions, and decorative overlays in the existing logical/material layers.
- Use `TerrainTransition` output for directional edges and corners. A fringe transition tile is not a substitute for an edge/corner piece.
- Run the existing 3×3 seam test and world-boundary walk-test for each changed tile family.
- Keep merged-ground chunking and renderer budgets. Do not regress to thousands of individual ground SpriteRenderers per cell.
- Merged geometry must remain flat and use source sprite UVs exactly. No extruded side walls, normal maps, or dynamic 3D lighting.
- Props remain distinct 2D sprites with their own sorting anchors and collision footprint. Do not bake props or shadows into the ground texture.

## 6. Lighting, atmosphere, and post-processing

The art carries most of its lighting. Runtime effects should support, not replace, the pixel construction.

- Use the locked above/front-left light in the sprite artwork. Never flip a painted light direction when a character changes facing.
- Use stepped ramps and plane shapes to show material form. Separate cast/contact shadows from sprite bodies when the art bible requires it.
- Runtime tints must be palette-controlled, limited, and snapped to the 2D pixel grid where they affect artwork.
- No full-resolution blur, bloom, depth-of-field, motion blur, chromatic aberration, temporal anti-aliasing, FXAA, bilinear upscale, or smooth gradient wash over the pixel-art scene.
- If a subtle glow is required, use a separate low-resolution pixel sprite or point-sampled mask with discrete value steps. Inspect against light and dark backgrounds. Remove the glow if it softens the crystal/character contour.
- Atmospheric depth is built from authored 2D layers and discrete tints, not a 3D fog volume.
- Any screen effect must preserve clear text, hit telegraphs, player outline, and interactable highlights.

## 7. VFX rendering

- Use SpriteRenderer, frame strips, or deterministic 2D pixel geometry/sprite overlays. Do not use smooth 3D billboards or generic particle materials.
- The canonical VFX colour registry remains in `docs/04_ART_ASSET_BIBLE.md` §4.
- Keep the source shape crisp and readable. Draw optional glow, particles, telegraph, impact flash, and lingering residue as separate elements.
- The enemy telegraph must match the actual hit radius and remain visible under all allowed foreground and HUD overlap.
- Ensure player VFX do not hide Elyra, her white crystal shards, enemy wind-up, or the enemy danger indicator.
- Limit particle count and overdraw. Use authored frame loops or simple deterministic 2D particles with point-sampled sprites and a documented budget.
- Test at normal combat speed, frame-by-frame, and paused. A still contact sheet is not enough to prove the effect reads in motion.

## 8. Animation and atlases

- Use the current identity-sheet, direction, pivot, frame-budget, and mirroring rules in `pixel-rig-spec.md`.
- Elyra and major bosses are never mirrored. Any minor-character mirroring requires an explicit asymmetry audit.
- Use SpriteAtlas only when it preserves point sampling, correct padding, and intended compression settings.
- Do not pack assets with incompatible PPU/import settings into an atlas configuration that silently changes them.
- Use the existing atlas and asset-naming workflow; keep source sheets, metadata, and export manifests together.
- Animated backgrounds and props must be few and purposeful. Idle motion cannot make the whole screen shimmer.

## 9. Performance and mobile proof

Visual quality is not an excuse to abandon mobile performance.

- Preserve existing active-renderer, draw-call, streaming, and memory budgets in `PERFORMANCE-BUDGETS.md`.
- Keep large ground fields merged by existing chunk logic. Pool transient VFX where appropriate and avoid per-frame allocations.
- Limit transparent overdraw from fog, glow, foliage, and particle layers.
- Do not increase texture memory by creating unnecessary duplicate atlases or multiple resolution copies.
- Capture Unity Profiler evidence for changes that affect sorting, batching, VFX count, or runtime sprite generation.
- POCO claims require a real device capture/trace and thermal soak. Editor screenshots prove composition and import, not device performance.
- Do not report a device FPS, thermal, or touch result that was not measured.

## 10. Architectural wall connectivity

Walls are not independent decorative sprites. The logical wall graph, connection ports, sprite resolution, collision, sorting, and streaming-boundary behaviour must remain consistent. Follow `WALL-CONNECTIVITY-AND-VARIATION.md` for the required module matrix, automated topology validator, editor debug overlay, and acceptance tests.

- Do not accept a wall family from isolated sprite previews. Require a Unity assembly fixture containing long runs, corners, ends, junctions, gates/openings, height steps, and terrain joins as applicable.
- The wall topology validator must fail on unintended dangling ports, missing supported modules, non-reciprocal joins, or boundary disagreement between streamed cells.
- The same resolved topology must drive both rendering and collision. No hand-painted cover-up for a missing connector.
- Require an in-game screenshot and a walk-test. An art sheet alone cannot prove that walls connect.

## 11. Verification checklist

For every changed asset family or rendering path, attach:

- The source 2D project and final PNG sheet(s).
- Import metadata and asset manifest entries.
- Palette, alpha, PPU, dimension, pivot, and naming validator output.
- Native-size Unity screenshots with the actual game camera and HUD.
- White/light, dark, and busy-background comparison.
- 3×3 tile repeat and border walk-test for ground changes.
- Sorting/occlusion capture for props and moving characters.
- Combat capture for VFX and telegraphs.
- Unity tests/build evidence for code changes; POCO evidence only for device claims.

A documentation-only change does not constitute a visual asset pass, a Unity build, a device test, or a Gate 1A pass.
