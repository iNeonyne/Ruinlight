# SUPERSEDED FOR PRODUCTION (2026-12-26): this file contains historical model/3D-to-pixel workflow research. Neonyne's current direction is pure 2D pixel art authored directly in 2D. Do not run any Blender/Sculta rendering, 3D-to-sprite, voxel-stack, or hybrid asset workflow described below. Keep this file only as historical research; use `../../docs/PIXEL_ART_PRODUCTION_BIBLE.md` and `../../game/Docs/PIXEL-ART-UNITY-PIPELINE.md` for all production work.

# Model / pixel selective merge (2026-12-26)

> **Two PPU tiers (2026-12-26, supersedes any single-tier PPU48 statement below):** 48 characters/tiles/UI/VFX; 128 HD detailed props with declared height. See `pixel-rig-spec.md`.

Own wording, gaps only. **3D behind scenes only; sprites in game.**
Eclipsia: PPU 48, hero 48x72 in 96x128 cell, foot-centre pivot,
16-dir Elyra/bosses, no blue/teal Elyra, shards separate rig.

## nb3 pilot concepts (no paid model)
- Anatomy first: procedural mannequin/gait guide (contact/down/
  passing/up, heel/toe timing, head stabilisation) before art;
  identity restyle onto guide, not free generation per frame.
- Pilot gate: approve identity + one canonical direction (SE)
  before batch; style starter = identity sheet, not new style.
- Native-grid extraction: slice to fixed cell, measure pixel
  leak/wobble, palette/proportion drift between frames.
- **Never mirror Elyra** (twin-tail/core/cloth/shard asymmetry);
  mirror only symmetric minor NPC/enemy after asymmetry audit.
- Reject Nano Banana dependency, paid calls, chibi/side starters,
  auto-mirror cost saving as default.

## sprite-shop (3D motion -> pixel)
- Render clips in Blender background, snap to one fixed palette
  with stepped light values, 1px outline, stepped (not smooth)
  animation timing.
- Supersample vote per output pixel to calm edge flicker;
  measure colours, inspect sheets, calm flicker before approve.
- Flat base colour, fixed light (above/front-left), no cast
  shadow/glow/transparency baked; contact shadow separate.
- Fit cell to model once; new empty output folder per bake,
  raw passes kept, pixel step re-runnable alone.
- Reject Blender 4.4 requirement as blocker (pin/test local
  4.2.9 first), GLB/FBX character route for Elyra.

## asset-pipeline (engine-exact files)
- Art is not done until engine-exact: cutout, trim,
  nearest-neighbour fit to frame size, palette snap to game
  colours, sheet/strip layout, alpha clean (no halo/fringe).
- 3D->sprites from game camera: 8/16 headings, fixed
  projection/scale, shadows separate, length in px at 1x
  matched to cast (PPU48).
- Seamless tile test, team/element mask only if design needs.
- Reject fal/paid generation, modding/recon, um CLI install.

## blender-convert (fixed camera sheets)
- Contract first: directions, frame ranges, pixel size, pivot,
  transparency; establish 3D source, preserve editable source.
- Fixed projection/camera distance/scale/pivot across views;
  frame metadata JSON beside sheet.
- Visual target comparison before batch; report BLOCKED if
  boundary unsupported, never fake.
- Packing != pixel polish: nearest display + deliberate cleanup,
  palette/outline/readability gates still required.
- Reject Blender Lab MCP requirement, Windows-only steps,
  visual-target subagent mandate.

## Eclipsia gates
Concept approved -> identity sheet -> pilot direction ->
mannequin/3D guide -> palette snap -> sheet+metadata ->
cast side-by-side white/light/dark/battlefield -> in-game
POCO size. Props/buildings/sanctuary/boss arena best 3D-render
candidates; characters stay sprite-part rig.

## All props 3D-pixel (Neonyne, 2026-12-26)
Neonyne liked 3D-pixel banner ("doesn't feel flat"), confirmed keep
isometric pixel art, ordered all props 3D-pixel style. Every prop/
ruin/landmark/nature/corruption sprite: 3D-like volume in-sprite
(top/side faces, thickness, folds, bevels, stepped shading), contact
shadow separate, PPU48/foot pivot/native canvas, identity preserved
(no drift), consistency sheet white/light/dark/battlefield + Elyra
scale before batch. No real 3D in game. Plan/inventory/sample:
`~/workspace/ruinlight-design/props-3d-pixel/PLAN.md` (deleted with pre-restart assets — historical only). Sample is
concept only until gate + Neonyne verdict.
Scope narrowed by Neonyne later same day: not all props yet —
pilot 3 only (column/wagon/tree) for review before any batch.

## Pixel skills merge 2 (2026-12-26)
Own wording, gaps only. Sculta first for 3D props (Neonyne,
always; Blender fallback), isometric pixel sprites in game,
PPU48/foot pivot. Reject paid generation: Nano Banana/NB3
quota and Celgrid credits/account (Celgrid code MIT does not
make generation free) — no paid calls, MCP install, router.

### pixel-world hybrid (route + whitebox gate)
- Route each asset to cheapest exact method, never one tool
  for all: hero building/sanctuary/boss prop = Sculta volume
  guide + pixel cleanup; repeating ground/road tiles =
  procedural tiling + seam test; icons/VFX/signs = procedural
  pixel; crowd/minor variants = palette-swap first, new art
  only when silhouette must change.
- Whitebox previs gate before any detailed pass: place real
  Elyra/NPC sprites at native size on flat volume/footprint
  guide; check doorway/height scale, foot row, occlusion,
  collision footprint, camera crop. Fail = fix guide, not art.
- Scale lock: building/prop dimensions derived from Elyra
  height + doorway reference, recorded in metadata; compose
  scene at 1:1 native pixels before judging style.
- Variant sheets pre-baked once, lossless grid extraction;
  palette swaps keep value ramps/outline, never hue-spin
  corruption into Elyra red or element colours into each other.
- Reject: NB3 restyle pipeline, frontal-axial interiors
  (side/frontal parked), mounts/riders, sample/starter art
  as Eclipsia assets, Godot/Phaser export paths.

### PixelAI (deterministic recipes + checks)
- Recipe is source: JSON/command + seed + palette version
  beside sprite; re-render must diff clean or change is
  explained. Hand cleanup is a recorded step, not lost.
- Form-shade discipline for small props: flat material shapes
  first, one locked light places shadow/highlight/outline;
  typed-pixel detail only at tiny sizes, part/material
  construction at prop sizes. Outline stays dark-plum,
  light stays above/front-left warm — no per-asset choice.
- Checks before approval: pixel-diff vs previous version,
  palette audit (count + off-palette), tile seam check for
  ground, stack/SDF volume proof for chunky props.
- Procedural pixel VFX from parameters (frames, ramp, decay)
  preferred over generated sheets; stepped timing retained.
- Reject: installing toolkit wholesale without tool ticket,
  voxel-stack runtime, car/vehicle examples, new palette
  families (apollo/sweetie/etc.) over Eclipsia ramps.

### pixel-stack (volume proof, props only)
- Layer-stack recipe for chunky props (wagon, shrine, rocks):
  slice strip + six-view check sheet reviewed/fixed before
  final single isometric view; ground-shadow sheet separate.
- Named material textures (wood/stone/cloth/metal) laid by
  recipe, then palette-snapped; texture never breaks pixel
  grid or value hierarchy ground<props<cast.
- OBJ/GLB input only if Sculta export proves clean; recipe
  route preferred. Metadata: layers, pivot, shadow, palette.
- Reject: 16-direction batch for fixed-camera props (one
  authored view + check views only), faces/characters
  (blocky — cast stays sprite-part rig), Godot/Canvas runtime,
  rotatable-object scope creep.

## Pixel Art Forge selective merge (2026-12-26, gaps only)

Measurable tells only; palette audit, locked light, form-shade,
recipe+seed and cast/POCO gates above already cover the rest.
No scripts/install (upstream executes scripts — audit ideas only).

- Feature-scale lock, large assets only: props/UI wider than Elyra
  (column/wagon/tree pilot, buildings, panels) declare a minimum
  feature size in metadata and report dominant + distinct run
  lengths; many run lengths = mush, fix by requantising detail to
  the declared scale. Never apply to Elyra's 48x72 body — 1px
  face/core/trim stays, declared exception zones only.
- Isolated-pixel / silhouette-notch counts: audit opaque pixels
  with fewer than 2 opaque neighbours and 1px silhouette
  spikes/notches; delete or recluster unless whitelisted in
  metadata (eye glint, core spark, shard tip, VFX, declared
  hair/cloth points).
- Touching-tone step check: adjacent ramp steps in contact clear
  a minimum luminance delta recorded in the palette version
  (calibrate on approved Elyra/prop pilot, never borrow upstream
  palettes); ramp luminance monotone or the ends belong to
  different ramps. Dither only as a fixed pattern between
  ramp-adjacent tones in a named region, else remove.
- Per-material light-bias measurement: each material ramp's
  lightest-step centroid biases to the locked above/front-left;
  exclude plum outline, core glow, shards, contact shadow from
  stats. Outline colour is its own palette entry, never a ramp's
  darkest step, or it corrupts the measurement.
- Asset brief + falsification sweep: before production, brief
  names "must read as X at POCO size", feature scale, and what
  the agent cannot verify + who must check it (Neonyne verdict /
  device); a blank field is an undecided decision, not a
  default. When a defect resists tuning, sweep one parameter
  across its range to prove geometry-vs-tuning before changing
  either.
- Loop-pop metric: frame-to-frame change judged against the
  cycle's own median step, last-to-first seam against that
  median; skip seam check for open-ended sets (dash/attack/
  death). Crop to opaque bounds before squash/bob so transparent
  margins can't shift the foot row; foot-centre anchor tolerance
  0, shards measured separately as rig parts.
- UI audited as UI, not sprite: flat panel interior is correct,
  not a defect — gate single UI elements on border thickness +
  interior flatness (never composite HUD), bevels need 3+ tones,
  pressed inverts the bevel, nine-slice tiles whole pixels,
  never stretches.
- Repair ceiling: cleanup/snap/requantise is a one-pass rescue,
  not production — blurred/blended source lost information no
  palette pass restores. A production asset still failing
  blend/AA checks after one repair pass is reconstructed from
  guide/recipe; a cleaned concept is never promoted to final by
  cleanup alone.
- Reject: palette-drift/AA audit and snap/recolor (already
  held), batch scripting, Godot paths, the forge script itself.

## Animate gaps (2026-12-26 selective merge)
Own wording from melodic-software/claude-code-plugins
pixel-art `animate` (MIT, HEAD f2e8c11); gaps only — sheet
metadata/feet-anchor/loop-pop already held.
- **Procedural cycle generator:** past a couple of frames,
  one parameterised draw function (limb angles, step phase,
  bob, swing, squash) emits every frame/direction, so a fix
  lands everywhere at once and no frame drifts off-model.
  Hand-tweaked exceptions are named deltas on top of the
  generator, never silent forks of a frame.
- **Key poses before inbetweens:** per cycle declare key
  poses, frame count, per-frame duration and loop direction
  first; inbetweens interpolate parameters, not pixels.
  Contact/passing poses for walk/run; anticipation/strike/
  recover for attacks, timed to combat ticks (60 Hz sim),
  not to render frames.
- **Show it moving:** a cycle is reviewed as an animated
  preview at native size + POCO size before sheet packing;
  a contact sheet alone never approves timing. Frame naming
  `<cycle>_<direction><index>` with declared sheet order.
- Reject: RPG Maker/Godot/PICO-8 sheet formats, plugin
  machinery/interview flow, GIF-delay rounding as timing
  authority (combat ticks are), scripts/install.

## 2D rigging / IK guardrail (2026-12-26, mostly rejected)

- **Cast: no skeletal rigging, no IK.** Elyra/NPCs/enemies/bosses
  stay authored sprite frames + part swaps (16-dir, never mirror
  Elyra). Bone skinning deforms the pixel grid, drifts identity
  per pose and breaks the cast-consistency gate; Limb Solver /
  humanoid IK / root motion / blend trees stay excluded
  (`unity-6000.3-notes.md`).
- **Only possible exception, own ticket + Neonyne go:** a
  non-character articulated prop (banner cloth, lift chain,
  corruption tendril) where deformation is the point. Pilot one
  prop, bake or capture frames, palette-snap and pass the same
  native-size light/dark/battlefield gates; if baked frames read
  as well, ship frames and drop the rig. Runtime rig cost is
  measured in the soak route like any VFX.
- Sprite Library/Resolver outfit swaps: rejected — no gear, no
  outfit system; variants are palette/part swaps from the atlas.
  Paid Spine and PSD-layer character pipelines rejected; Aseprite
  importer already approved stays a sheet route, not a rig route.

## Generated-image loop + video-frame reference (yuki001 fold 2026-12-26)

- Generated concept/candidate loop (backend-agnostic): brief with
  must/must-not + reference anchors → small batch → vision-evaluate
  vs written rubric (silhouette, palette ownership, style family,
  native-size read, white+dark+battlefield) → refine only failing
  rubric line, one change/round → package with prompt/seed/backend.
  Score before showing Neonyne; silhouette/palette-ownership failure
  not shown as near-final. Generated output never production sprite
  directly — LibreSprite/Sculta route + pixel cleanup + cast lineup.
- Chroma-key transparency: key colour absent from subject palette
  (never purple/red/gold for Elyra/cast), despill edge check native
  size, alpha fringe = fail; prefer authored alpha.
- Video→frames reference only: ffmpeg fixed FPS/exact count, ordered
  names + timing metadata (source FPS, timestamps, loop point),
  contact sheet before use; timing/pose reference for hand-authored
  cycles, never traced production frames; check source licence first.
  Golden anchors + master palette lock + art-contract gate: derive
  from anchors, don't reroll; slash overlay separate layer.
