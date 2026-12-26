# 2D skills sweep — gaps only (2026-12-26)

> **Two PPU tiers (2026-12-26, supersedes any single-tier PPU48 statement below):** 48 characters/tiles/UI/VFX; 128 HD detailed props with declared height. See `pixel-rig-spec.md`.

All useful 2D areas re-checked against existing merges (pixel deep,
character, isometric, vegetation, VFX deep, UI batch-3, atmosphere,
batch-1 shaders, model/pixel, level design). Only non-duplicate gaps
below. Own wording; licences/credits in THIRD_PARTY.md. No install,
router, scripts, URP migration, or canon change. Built-in RP,
isometric dimetric, PPU48, authored frames stand.

## Contents
- Parallax (isometric adaptation)
- 2D lighting without URP / normal maps / long shadows
- Sprite Masks
- Animation state machines (authored frames)
- Sprite-sheet audit / trim contract
- 2D physics joints, effectors, trigger occupancy
- Vector/Inkscape + pixel fonts + TMP discipline
- UI-kit state/density/stretch proof
- Tiled pipeline / RuleTile advanced / dual-grid Wang
- Mockup-first tileset extraction / semantic catalog / seam scoring
- Isometric spec validation / elevation data
- Rejected / already covered

## Parallax (isometric adaptation)
- Backdrop + sparse foreground framing only; never move the iso
  ground plane. Drive from camera screen-space movement, not raw
  world axes, or diagonal travel drifts wrong.
- One camera, sprite layers (extra cameras cost culling/fill on
  Android). Layer count: 3 minimal, 4–5 standard. Starting ratios
  sky ~0.05, far ~0.15, mid ~0.40, near ~0.75, gameplay 1.00;
  foreground iso start 1.05–1.15 (side-view 1.25 too aggressive).
- Quantize layer offset to whole rendered pixels (PPU grid) —
  sub-pixel parallax shimmers pixel art. Background light/glow is
  rigid to its layer; screen-space glow slides against parallax.
- Saturation-by-distance bands as starting check (far quieter);
  haze per plane, far planes 2–4 tones; one mover per plane.
- Proof: coverage at camera clamp bounds + zoom steps + 4 diagonal
  directions; measure ratios/haze on a capture, not by eye alone.

## 2D lighting without URP / normal maps / long shadows
- No Light2D/ShadowCaster2D/Renderer2DData (URP-only). Built-in
  route: baked shading default; fake lights only where they earn it.
- Fake point lights as shader uniforms (capped count per scene,
  recorded in ticket), distance falloff, quantized 3–5 lighting
  bands so pixel art never turns smooth/plastic.
- Normal maps only hero/boss/large props, never every tile/frame.
  Smooth normals, flat areas uniform (#8080FF), no noisy normals;
  data texture, sRGB off; same size/alpha as diffuse. Small-sprite
  real-time self-shadow is noise — bake it or use rim/top-light.
- Emissive/glow mask layer for core/crystals/sanctuary/corruption
  instead of lighting everything. Layer set per lit asset:
  diffuse + optional normal + optional emissive + optional occlusion.
- Long shadows beyond contact shadow: skewed dark silhouette sprite,
  alpha falloff, clipped to ground plane, light direction recorded;
  shadow never moves collision/sorting truth. Budget: no full-screen
  additive overdraw; static environment stays baked.

## Sprite Masks
- SpriteMask = binary stencil from opaque pixels (Alpha Cutoff),
  target opts in via maskInteraction VisibleInside/OutsideMask;
  Custom Range limits to sorting layer/order window — design the
  range per use so UI/VFX/unrelated bands never clip.
- Eclipsia uses: foreground cutaway around Elyra (complement to
  occluder fade), corruption pool/light-cone clipping, water edge,
  doorway reveal, transition wipe.
- No soft feather from mask alone — feather is authored in the
  clipped art or a second fade. SpriteMask ≠ _MaskTex secondary
  mask map; never confuse in tickets.
- Verify batching/stencil + ranges in Android build, not editor only.

## Animation state machines (authored frames)
- Blend trees/skeletal/IK/root-motion exclusions stand. If blend
  tree ever revisited: sprite blend plays highest-weight clip (no
  frame interpolation), quantize params to sector vectors, centre
  idle loses last-facing, transition duration 0.
- AnimatorOverrideController for enemy/NPC variants sharing one
  topology; exit times in normalized time or differing clip lengths
  silently break transitions.
- Any State = true interrupts only (hit-stun/death/knockdown) with
  Interruption Source + Transition Offset deliberate; routine flow
  through Any State makes priority unreadable. Sub-state machines
  group 16-dir locomotion vs skill states.
- Write Defaults: one project-wide setting, uniform per layer;
  mixed = stale part-sprite/visibility across states (pose
  corruption). Test with part swaps before locking choice.
- StateMachineBehaviour: presentation enter/exit cleanup only
  (audio/VFX/overlay), never combat timing; verify field sharing
  with two actors before storing per-actor state on it.
- Animator culling for off-screen ambience (CullCompletely /
  CullUpdateTransforms), never Elyra/combat actors; needs a Renderer
  under the Animator or it silently does nothing; proof = update
  cost ∝ visible actors. Delete zero-weight layers.
- Update Mode (Normal/Animate Physics/Unscaled Time) chosen per
  actor class against hitstop/pause policy, not timescale accident.

## Sprite-sheet audit / trim contract
- Three-way audit with exit code: declared frames vs metadata
  frames vs drawn cells; grid-misfit, empty frame in clip,
  pre-upscaled k×k block art, near-twin colours, duplicate frame
  → merge into longer duration. Audit real export PNG, never preview.
- Pass ledger per asset: verdict + accepted warnings with reasons +
  in-game proof done or not; never edit the card to fix a finding;
  re-run on changed PNGs.
- Trim only if importer restores source-size offsets, else feet
  jitter — default keep fixed cell (hero 96×128). Extrusion = paste
  1px border strips exactly; metadata states whether rects include
  extruded pixels. frameTags range+direction, per-frame ms duration.
  Premultiplied-alpha mismatch = dark halos; packer matches engine.
  Atlas padding ≥4px stands (reject 2px defaults).

## 2D physics joints, effectors, trigger occupancy
- Joints = articulated-prop exception only (banner, lift chain,
  tendril), never cast: Hinge (pivot/limits/motor), Distance
  max-only (chain/rope), Spring (frequency/damping), Slider
  (lift/piston), Fixed (glue until break), Target (drag),
  Friction/Relative (damping/offset). Breakable = finite Break
  Force/Torque; Infinity default never breaks. Anchor vs connected
  anchor local space; Enable Collision deliberate; null connected
  body = fixed to world.
- Effectors ambient only: Area (wind/current), Point (attract/
  repel), Used By Effector flag on collider; never combat truth.
  Platform/Surface/Buoyancy rejected (platformer/water, no use).
- Trigger occupancy: disabling/destroying/deactivating either
  collider inside a trigger fires NO exit event — enter/exit pairs
  stick on. Record overlaps, reconcile per physics tick, clear on
  disable, count per actor not per collider (foot-box+hitbox =
  multiple enters). Hits sanctuary/telegraph/pickup zones, pooled
  enemies. Verify behaviour in Unity 6000.3 before relying on it.

## Vector/Inkscape + pixel fonts + TMP discipline
- Headless Inkscape: CLI actions for text-to-path, booleans,
  simplify, trace, layer/object export, batch PNG/SVG, render
  verify. Pin Inkscape version; action names vary by version.
  Icons authored vector → exported at exact integer densities.
- Pixel font source is text-reviewable (glyphs as #/. grid or
  one-glyph-per-cell sheet in declared order); export BMFont .fnt
  from sheet rectangles; glyphs never touch cell edges; 1×
  readability proof mandatory. Font licence recorded per font —
  bundled fonts keep own terms.
- Constructed display face: spec before drawing, control glyphs
  (n o H O) approved first, derivation chains, spacing before
  kerning, coverage gate, proof sheet, rights recorded.
- TMP: static primary + bounded dynamic fallbacks, clear dynamic
  data on build, padding-to-sampling ratio consistent, material
  presets over duplicated font assets, no AutoSize on live counters.
  Pixel roles choose bitmap/raster explicitly — SDF advice never
  applied blindly to pixel fonts.

## UI-kit state/density/stretch proof
- Validator-enforced state×density matrix: every state exists at
  every integer density; provenance hash per asset; content-safe
  region inside nine-slice centre declared.
- Separate proof boards: state board + stretch board (nine-slice
  smear/seam/repeat-edge/alpha-hole/spill check, stretched previews,
  normal vs pressed geometry compare).
- Interaction states derived from normal with explicit freeze-list;
  overlay-compare geometry; no text baked into buttons/panels/icons
  (localisation); wordmarks read back letter by letter.
- Evidence review gate per screen: ordered passes usability →
  readability → hierarchy → feedback timing → completeness →
  consistency → fit; state matrix capture or explicit N/A; contrast
  measured from captured glyph/background; colour-blind simulation;
  verdicts cite evidence. Sizes/safe areas = POCO, not 1080p desk.

## Tiled pipeline / RuleTile advanced / dual-grid Wang
- Canonical: **Tiled authoring is the map source of truth, Unity
  Tilemap is the imported runtime representation**
  (`isometric-merge.md` Map data). Rework pipeline stands: Tiled maps. Layers: tile/object/group/
  image; logic in custom properties on tiles/objects, never magic
  tile IDs; dedicated invisible collision layer; external tilesets.
- Terrain sets: Corner (16) vs Edge (16) vs Mixed (up to 256;
  47-blob = reduced Mixed). Iso terrain brush needs tileset
  Orientation + Grid Width/Height set. Tile transformations
  (flip/rotate, prefer-untransformed) cut painted variants — but
  never flip asymmetric authored art (Elyra rule generalises).
- Automapping input→output rules; beware legacy regions trap.
  GID flip bits, tileoffset, objectalignment, tilerendersize,
  animated/collision tile editors, object templates/custom types
  recorded in map spec before use.
- SuperTiled2Unity (MIT) is a candidate importer only: ScriptedImporter
  .tmx→prefab, atlas grouping+padding vs iso seams, custom
  properties → import logic. Adoption needs PPU48/dimetric proof
  ticket + Neonyne go; until then no silent source-of-truth switch.
- Unity IsometricRuleTile specifics only as generated/imported
  runtime data under the Tiled source of truth (never a parallel
  hand-authored map):
  m_RuleTransform mirror/rotate instead of variant painting;
  don't-care = neighbour omitted, NOT NotThis (red-X trap); rule
  order + default sprite; verify by readback (rule count, exactly
  one sprite per rule); palette Grid cellLayout/cellSize readback.
- Dual-grid corner-Wang for overlays (paths/shore/corruption edge
  over 47-tile base): data grid vs half-cell-offset display grid,
  16 corner tiles, only 4 display cells update per corner change,
  diagonal masks 5/10 need recorded join/separate decision,
  multi-terrain by skipping all-lower tiles. Edge-Wang for linear
  features (roads/fences/rivers), corner-Wang for areas. Offset is
  grid-space, not screen; needs dimetric sorting proof.

## Mockup-first tileset extraction / semantic catalog / seam scoring
- Paint whole-tile-multiple mockup → deduplicate into tileset +
  exact reconstruction map; mockup hidden not deleted (diffing).
  cellCount vs tileCount reuse ratio = grid-discipline gate;
  near-identical merge tolerance off by default, affected-cell
  count reported when on; wangset export refuses incomplete set.
- Semantic tile catalog before agent stamps tiles: contact sheet,
  ID badges, searchable labels. Map edits via stamp-skip-empty /
  replace-in-box / clear-box, never blind overwrite. Tall-tile
  extrusion → tileoffset computed, not eyeballed.
- Automated Wang seam verification: annotated seam image + JSON
  report + fail threshold, beyond visual pan proof.

## Isometric spec validation / elevation data
- Every tile-spec line maps to a validator check (dimensions, alpha
  halo, edge bleed, anchor offset, palette overflow) with failing
  exit code. Unit elevation (px per z-step) pinned in spec.
- Sort: z is tie-break AFTER (x+y), never added into it — x+y+z
  puts tall near objects behind short far ones.
- Terminology: 26.565° dimetric ≠ 30° true iso; reference rigs
  dimetric RotX 60°/RotZ 45° (true-iso 54.736°) for Sculta/Blender.
- Height as gameplay data: height map + per-level screen offset,
  height-aware picking searched highest-first (tall tile occludes
  cell behind), elevated side faces, traversal by height diff
  (diff>1 impassable, =1 cost) adapted to continuous movement/dash
  + stairs-only terrace transitions already locked.

## Rejected / already covered
URP 2D lighting wholesale, DOTS, Godot/Phaser/RPG-Maker formats,
paid generation (fal/RetroDiffusion/Layer/SpriteCook), TexturePacker
paid route, skeletal/IK/Sprite Library, platformer effectors,
multi-camera parallax default, MCP/editor-control machinery,
scripts/installs from any source. Already covered and not repeated:
camera follow, sorting/foot-box, palette/cluster/dither, vegetation,
VFX registry, icon grid/metaphor, typography tokens, atlas padding,
physics tuning, autotile basics, environment storytelling.
