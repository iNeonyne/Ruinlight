# 3D reference only (Eclipsia merge graft E)

> **REFERENCE ONLY for possible future use — NOT Eclipsia direction.** Eclipsia remains: **no 3D models, 2D
> isometric pixel sprites, two PPU tiers (48 characters/tiles/UI/VFX; 128 HD props, declared world heights)**, fixed isometric dimetric camera, hero 48×72 px in a
> 96×128 cell with foot-centre pivot. Nothing in this file authorises a 3D pivot, a side/3D camera, 3D assets in
> the project, or new packages. **No NavMesh or behaviour-tree adoption without a tool-evaluation decision**
> (recorded, with licence, cost, POCO performance and exit plan). **No unapproved tools** — free-only rule and
> per-tool approval still apply. This file is reading material only (check current building state in roadmap/status);
> not a ticket. If this file and canon/`SKILL.md` ever disagree, canon wins.

Credit: distilled in own wording (no upstream text copied) from awesome-gamedev-agent-skills, local review copy
`~/workspace/gamedev-skills-review/repo`, commit `2edd54a` (`2edd54a2af7234030770e862b155057df79988be`), Apache
License 2.0; see `THIRD_PARTY.md` in this folder for the NOTICE. Source skills consulted: Unity physics,
NavMesh, animation; shader programming, camera systems, create-game-assets (3D pipeline), game visuals, level
design; Godot 3D essentials; three.js glTF/materials/scene.

How to read each section: **What it is** (the concept), **When it would matter** (the future trigger), **Why not
now** (the Eclipsia reason it stays parked). A trigger firing means "raise a decision with Neonyne", never
"start building it".

## 1. Unity 3D physics (PhysX)

- **What:** Unity runs two separate engines that never interact: 3D (`Rigidbody`, `Collider`, `Physics`, PhysX
  underneath) and 2D (`Rigidbody2D`, `Collider2D`, `Physics2D`). A 2D body falls through a 3D collider and
  callbacks never cross. Core habits: identify which engine an object uses before touching code; read input in
  `Update`, apply forces/`linearVelocity`/`MovePosition` in `FixedUpdate`; move bodies through the physics API,
  never by writing `transform.position` on a dynamic body (that teleports and skips collision resolution); solid
  colliders block (`OnCollisionEnter`), `isTrigger` colliders pass through and report (`OnTriggerEnter`), and at
  least one side needs a rigidbody. Prune the layer collision matrix so pairs that never meet cost nothing;
  settings live in `ProjectSettings/DynamicsManager.asset` (3D) and `Physics2DSettings.asset` (2D) — edit the
  matrix via `Physics.IgnoreLayerCollision`/Project Settings, not raw hex. Fast movers tunnel: continuous
  collision detection, thicker colliders or swept casts are the usual answers, each with a cost.
- **When it would matter:** a future game (or a decided Eclipsia feature) with real 3D bodies — falling debris,
  physics props, ragdolls, vehicles — or diagnosing why a 3D trigger never fires.
- **Why not now:** Eclipsia combat is a deterministic 60 Hz simulation with authored telegraphs and soft auto-
  aim; PhysX nondeterminism and 3D colliders would fight that, and there are no 3D bodies to simulate. Any 2D
  physics use stays a separate, already-governed decision; this section adds nothing to it.

## 2. NavMesh pathfinding (AI Navigation)

- **What:** A baked walkable-surface mesh agents path over. Modern Unity (AI Navigation package,
  `com.unity.ai.navigation`) is component-based: a `NavMeshSurface` holds bake settings and baked data (the old
  Navigation window Bake tab / "Navigation Static" flag are gone); `NavMeshAgent` steers an actor along a path
  (`SetDestination`, stopping distance, re-path on a timer rather than every frame); `NavMeshObstacle` with
  carving blocks routes at runtime without a rebake; `NavMeshLink` bridges separate islands (ledges, drops,
  jumps) with start/end points, width and direction; `NavMeshModifier` marks areas to include, exclude or cost
  differently. Agent types (radius, height, step, slope) and area costs live in
  `ProjectSettings/NavMeshAreas.asset` and the baked surface must match the agent type. Rebake whenever
  geometry, modifiers or agent settings change; procedural/streamed levels call `surface.BuildNavMesh()` after
  geometry exists. Verify by reading the mesh back (triangle count, a real `CalculatePath` status) and checking
  `agent.isOnNavMesh` / `pathStatus` in Play mode — an agent off-mesh warps or stalls. Check reachability before
  committing an enemy to a chase.
- **When it would matter:** large open 3D (or large flat) areas where enemies/NPCs must route around obstacles
  to reach a target, patrol routes, or crowds — anywhere hand-authored steering fails.
- **Why not now:** Eclipsia rooms are handcrafted, enemy counts are small (≤6 live), and movement is
  authored/steered inside a 60 Hz sim. NavMesh (like behaviour trees) needs a tool-evaluation decision first:
  package approval, bake workflow in an agents-only pipeline, determinism, POCO cost, and how it interacts with
  telegraph fairness. Until then: no package, no surface, no agent.

## 3. Animator: blend trees, Avatar Masks, root motion, humanoid IK

- **What:** Mecanim's state machine for skeletal clips. A **blend tree** mixes clips by one float (idle→walk→run
  by speed) or two (direction × speed); drive the parameter damped, and match blend thresholds to each clip's
  real root speed or feet slide. **Layers + Avatar Masks** play an upper-body action (aim, throw, cast) over
  base locomotion: mask restricts the layer to chosen bones, layer weight fades it in/out, Override replaces
  while Additive adds the clip's offset from a neutral reference pose. **Root motion** lets the clip drive the
  character's translation; the classic bug is root motion on while code also moves the Transform (or neither),
  giving sliding or a character that will not move — pick one owner per character. **Humanoid IK** adjusts
  hands/feet/look-at after the pose is sampled, inside `OnAnimatorIK` only, and needs a Humanoid Avatar plus IK
  Pass on the layer; foot IK raycasts to the ground and plants feet on slopes. IK/layer weights are not auto-
  reset — lerp them back to 0 when disengaging.
- **When it would matter:** any future skeletal 3D cast, or a 2D rig that genuinely needs clip blending/layering
  beyond part swaps.
- **Why not now:** Eclipsia animation is directional pixel part sprites (16 facings, integer-pixel offsets,
  frame budgets per action) precisely so identity, palette and silhouette never drift. Blend trees would smear
  pixels; there is no skeleton, no Avatar, and nothing to retarget. The transferable idea only: layering
  (shards/halo/cloth already layer over the body) and "one owner of movement" (the sim owns position, art
  follows).

## 4. glTF/GLB import and texture budgets

- **What:** glTF (`.gltf` + external files) / GLB (single binary) is the interchange format for 3D models:
  meshes, PBR materials, skins, animation clips, named nodes. A sane pipeline gates on: scale/units and axis
  convention agreed before import; pivot at a meaningful origin (feet for characters); triangle and bone-count
  budgets per asset class; one material/atlas strategy instead of a texture per part; texture size caps by
  screen importance (hero > prop > background), compression format chosen for the target GPU, mipmaps on; named
  parts preserved only where code needs them (flattening/instancing trades editability for draw calls);
  compression (e.g. meshopt/Draco geometry, KTX2/WebP textures on web) weighed against decode cost and tool
  support. Generated 3D needs extra caution: topology, UVs, rig and licence provenance are usually the weak
  points, not the silhouette.
- **When it would matter:** importing any 3D model into Unity (or three.js/Godot), evaluating a free/CC0 3D
  asset, or budgeting a future 3D prototype's download and memory.
- **Why not now:** no 3D models in Eclipsia, full stop; the asset budget that matters is sprite cells, atlases
  and overdraw at 48 PPU. Blender/Sculta-class tools already approved for *reference* work do not become a model
  pipeline without a decision, and no glTF importer package is approved.

## 5. Lighting, GI, lightmaps and URP notes

- **What:** In 3D, light is simulated: direct lights (directional sun, point, spot) plus indirect bounce.
  **Global illumination** approximates that bounce — baked into **lightmaps** (static geometry, cheap at
  runtime, costs bake time, UV2 space and memory; moving objects need light probes) or realtime (flexible,
  expensive on mobile). Shadows come from shadow maps with a fitted frustum; an oversized shadow camera wastes
  resolution and shimmers. **URP** (Universal Render Pipeline) is Unity's scalable pipeline for mobile: one main
  directional light with shadows is the cheap path, additional per-object lights and realtime GI are the
  expensive path, and renderer features/ post-processing each add passes. Image-based lighting (an HDR
  environment) gives PBR materials something to reflect. The discipline is a budget: light count, shadow
  casters, map sizes and bake settings chosen for the weakest target device, verified in a thermal soak, not in
  the editor.
- **When it would matter:** a 3D scene that must look good on the POCO, choosing baked vs realtime, or
  diagnosing flat/washed-out 3D renders and shadow acne/peter-panning.
- **Why not now:** Eclipsia light is painted into sprites under one locked light direction (above/front-left,
  never flipping on mirror) with palette ramps — that *is* the lighting model, and it is what keeps the cast
  consistent. No lightmaps, no GI, no extra render passes against the 120 FPS budget without a decision.

## 6. Shaders: dissolve, outline, fresnel

- **What:** Three reusable effects. **Dissolve:** sample a noise texture, discard/clip fragments below a
  threshold that animates 0→1, and colour a narrow band just above the threshold as a glowing edge — reads as
  burning/ashing away. **Outline:** either sample the alpha neighbourhood in a sprite shader and paint empty-
  but-adjacent pixels, or (3D) extrude along normals in a second pass / use fresnel rim; width must stay stable
  across zoom. **Fresnel rim:** brightness from the angle between view direction and surface normal — grazing
  angles glow, giving rim light, shields, holograms, corruption sheen. Cross-cutting rules: keep effects frame-
  rate independent (scroll UVs by time, not per-frame increments), watch overdraw on transparent full-screen
  passes, and check the effect at actual phone size — a rim that sings on a monitor vanishes at 48 PPU scale.
- **When it would matter:** death/despawn effects, target highlighting, shield/corruption materials — in 3D, or
  adapted to 2D sprites where the same maths applies in miniature.
- **Why not now:** Eclipsia VFX language is authored pixel shapes, colour discipline and telegraph clarity;
  corruption must stay visually distinct from Elyra's white crystals. A shader effect may still be *proposed*
  for a specific 2D moment through the normal ticket/design route — this section is not approval, and no shader
  package/tool is approved by it.

## 7. 3D camera: orbit, collision push-in, framing

- **What:** A third-person orbit rig yaws/pitches a pivot around the character at a set distance, clamps pitch,
  and pulls the camera in when geometry blocks the view (Godot `SpringArm3D`; Unity Cinemachine Orbital Follow +
  Deoccluder, with the Brain blending between cameras). Smoothing must be frame-rate independent
  (exponential/`SmoothDamp` in `LateUpdate`, never a fixed lerp factor). Deadzone + look-ahead, multi-target
  framing and cinematic blends are variations on the same rig. Shake is an additive offset owned by game-feel,
  composed with follow, not baked into it.
- **When it would matter:** any free-camera 3D prototype, a character-viewer/turntable tool, or evaluating
  whether a future game wants player-controlled camera at all.
- **Why not now:** Eclipsia camera is fixed isometric dimetric; the side camera is parked and a 3D orbit is
  further still. Readability, telegraphs and 16-direction art all assume the fixed angle. No orbit rig, no
  Cinemachine 3D setup, no tickets.

## 8. CSG and blockout

- **What:** Constructive solid geometry (add/subtract primitive volumes; Godot CSG nodes, Unity ProBuilder-style
  workflows) lets a level be blocked out as grey boxes first: real movement metrics, sightlines, encounter space
  and pacing proven with untextured geometry before any art exists. Measure the actual jump/reach in the
  prototype rather than trusting formulas, size required gaps below measured reach, model rooms as a gated graph
  and check the critical path is reachable with the keys/abilities held at each point (soft-lock check), and
  author intensity beats so rest/combat rhythm is data, not vibes. Blockout geometry is disposable by design;
  production art replaces it piece by piece without changing the metrics that were proven.
- **When it would matter:** prototyping any 3D space, or — the transferable part — proving an Eclipsia room's
  metrics, exit lanes and telegraph space with grey tiles before final art.
- **Why not now:** no CSG/ProBuilder tool is approved and there is no 3D space to block out. The *method*
  (metrics first, greybox, reachability check) already fits Eclipsia level work in 2D and needs no new tool;
  adopting a CSG tool would need approval.

## 9. three.js / Godot 3D — transferable concepts only

- **What:** three.js: scene graph, perspective camera, renderer loop with delta timing, `OrbitControls`, PBR
  materials under key/fill lights, fitted shadow cameras, HDR image-based lighting, glTF loading with clip
  cross-fades and compressed geometry/textures; WebGPU only when needed. Godot 3D: `Node3D` scenes,
  `CharacterBody3D`/`StaticBody3D`, sun + environment from code, `GridMap` for modular levels, CSG blockout.
  Transferable concepts: scene-graph thinking, PBR material vocabulary (base colour, roughness, metalness,
  normal), delta-time discipline, budget-first lighting, named-node asset contracts. Engine-specific APIs do not
  transfer.
- **When it would matter:** a web demo/viewer, reading 3D references intelligently, or a future engine
  evaluation.
- **Why not now:** production is Unity + C#; Godot is stopped/ reference-only and three.js was never adopted. No
  web build, no Godot production, no new engine without Neonyne's decision.

## Adoption gate (applies to every section above)

1. Neonyne explicitly opens the question (a trigger above is a prompt to ask, not permission).
2. Tool-evaluation decision recorded: options, licence (free-only), POCO performance/thermal cost, determinism,
agents-only workflow fit, and how to remove it if it fails.
3. Canon check: 2D isometric pixel identity, 48 PPU, fixed camera, telegraph fairness and the 120 FPS / 60 Hz
budgets survive — or Neonyne changes them knowingly, in the docs first.
4. Smallest playable proof on device before any content scale. Until all four happen: reference only, building
held.
