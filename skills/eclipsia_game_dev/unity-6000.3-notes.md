# Eclipsia Unity 6000.3 notes (selective graft)

**Contents**

- Version pin and scope
- C#, .meta files, GUIDs and fake null
- Input System at 120 render / 60 sim
- 2D collision, layer matrix and dash tunnelling
- Sprite Animator wiring (no IK, root motion or blend trees)
- Data assets (ScriptableObjects as config, never runtime state)
- Tilemap isometric addendum
- BuildReport and Addressables explicitness
- Not adopted from the source
- Systems batch residuals (2026-12-26 selective merge)
- Physics tuning discipline (2026-12-26 gaps)
- Out of scope guardrails: multiplayer / leaderboards / seasonal / live ops

> Distilled and rewritten in our own words for Eclipsia from `awesome-gamedev-agent-skills` (Unity C#,
> Input System, Physics, Animation, ScriptableObjects, Tilemap 2D, Build Pipeline and Build Size
> skills), commit `2edd54a2af7234030770e862b155057df79988be`, Apache-2.0, Copyright 2026 Abhishek
> Barali and the awesome-gamedev-agent-skills contributors. Changed from the source: only parts valid
> for Unity 6000.3 and Eclipsia's 2D isometric pixel game were kept, and Eclipsia canon, budgets and
> gates override anything here; these notes alone authorise no
> build, package or tool adoption.

## Version pin and scope

- Read `ProjectSettings/ProjectVersion.txt` first (6000.3.31f1 at graft time), then
  `Packages/manifest.json`/`packages-lock.json` and the `*.asmdef` files, so new code lands in the
  intended assembly.
- Keep the project's Editor version unless Neonyne approves an upgrade. Check any uncertain API
  against the 6000.3 documentation or the installed package's own docs; do not use APIs introduced
  after 6000.3.
- Eclipsia is 2D only: `Rigidbody2D`/`Collider2D`/`Physics2D`, sprite animation, isometric dimetric
  camera, POCO target at 120 FPS render plus 60 Hz combat simulation. No 3D bodies, models or cameras.
- Read settings as text where possible (scene/prefab YAML, `ProjectSettings/*.asset`, `.controller`,
  `.inputactions` JSON) before assuming Inspector state; agents verify by read-back.

## C#, .meta files, GUIDs and fake null

- Lifecycle by purpose: `Awake` caches own components, `OnEnable`/`OnDisable` subscribe/unsubscribe
  in pairs, `Start` wires across objects, the 60 Hz sim tick decides combat, presentation follows.
  Order among `Awake` calls (and among `Start` calls) is undefined unless Script Execution Order is
  set; never rely on it silently.
- Tunables: `[SerializeField] private`, plain data classes marked `[System.Serializable]`. Renaming a
  serialized field loses saved values in scenes, prefabs and assets unless the rename carries
  `[FormerlySerializedAs("oldName")]` (`UnityEngine.Serialization`).
- A `.meta` file holds the asset GUID. Move, rename or delete every asset together with its `.meta`; a
  regenerated `.meta` means a new GUID and "Missing script" / missing references everywhere the old
  GUID was used. Brand-new files need no hand-made `.meta`; Unity writes one on import. Keep each
  `MonoBehaviour`/`ScriptableObject` class in a file of exactly the same name.
- Fake null: Unity overloads `==` so a destroyed object compares equal to null, but `?.`, `??` and `is
  null` bypass that overload and see a live managed reference. For anything derived from
  `UnityEngine.Object` use `if (target)` or `target == null`, never the null-conditional forms. This
  bites pooled enemies, shards and telegraphs most.
- Statics and static event subscribers can survive between Play runs when domain reload is reduced;
  check the project's Play Mode setting and reset statics explicitly (for example a
  `[RuntimeInitializeOnLoadMethod(...SubsystemRegistration)]` reset) rather than assuming a fresh
  domain. A build never carries them.
- Coroutines die when the GameObject is deactivated (`SetActive(false)`), not when only the component
  is disabled; restart in `OnEnable` if a pooled object needs one. Reuse one `WaitForSeconds` instance
  instead of allocating per loop. Async work keeps running after destroy unless
  `destroyCancellationToken` is passed to its waits; await each pooled `Awaitable` only once.
- Cache component references in `Awake`; no repeated `GetComponent`, scene scans
  (`FindAnyObjectByType` and friends), LINQ or string building in the sim tick or per-frame
  presentation. Reuse lists, arrays and query buffers, clearing them between uses.

### Agent checks (no Editor eyeballing)

- Text pass first: duplicate or malformed GUIDs across `.meta` files, assets moved without their
  `.meta`, script class/file name mismatch, and every `m_Script` GUID in scenes/prefabs/assets
  resolving to a real script. A clean text pass never proves compilation.
- Compile pass: batch-mode import/build log checked for `error CS` diagnostics, or the project's
  autotest. EditMode tests for pure logic, PlayMode tests for anything needing frames; read the NUnit
  XML results, not just the exit code (`-runTests` runs without `-quit`; the test runner exits by
  itself).
- Behaviour pass: assert a gameplay effect and frame progression, then phone-size screenshot/video and
  POCO numbers where feel or performance is claimed. Report which checks ran and what is still
  unverified; label simulation-only evidence as such.

## Input System at 120 render / 60 sim

- Confirm `activeInputHandler` in `ProjectSettings/ProjectSettings.asset` (0 old only, 1 Input System
  only, 2 both) and grep for legacy `Input.Get*` calls before choosing 1; leftover legacy calls throw
  under Input System only. Changing the value restarts the Editor.
- Project-wide actions gotcha: actions assigned as project-wide start enabled with **every map
  enabled**, including UI and Player maps together, so gameplay can fire under menus. Disable unwanted
  maps in `Start` and switch maps on context change (gameplay vs menu, dialogue, bestiary) instead of
  guarding every handler.
- `FindAction("Player/Jump")` returns null when the map/action name does not exist in the assigned
  asset; editing a different `.inputactions` file than the assigned one is the usual cause. Editing
  that JSON by hand is fine: fresh GUID `id` per new action and binding, complete composite parts,
  valid JSON re-read after.
- Edge reads are render-frame only: `WasPressedThisFrame()` is true for one rendered frame, so poll it
  in `Update`, never in the sim tick/`FixedUpdate`, where presses are missed or seen twice. Button
  actions read as edges (`performed`/`WasPressedThisFrame`), not as held values via `ReadValue`.
- Eclipsia wiring: each rendered frame (120 Hz) polls semantic actions, timestamps edges and pushes
  them into the 200 ms input buffer; the 60 Hz tick consumes each buffered edge exactly once. Two
  render frames normally fall between ticks, and a catch-up tick must not re-consume an edge.
  Continuous move/aim keeps the latest sampled value; held state is tracked separately from press
  edges. `performed` callbacks enqueue timestamped intent; they never run combat logic directly. Touch
  joystick and buttons feed the same semantic actions as any other device.
- Subscribe in `OnEnable`, unsubscribe in `OnDisable`, or handlers run twice. Verify with
  `InputTestFixture` virtual devices in tests and a real POCO touch pass; a press verified only by
  simulation is labelled as such.

## 2D collision, layer matrix and dash tunnelling

- The 2D and 3D physics engines never interact; mixed 2D/3D components on interacting objects are a
  bug. Callback names must be the 2D forms (`OnCollisionEnter2D`, `OnTriggerEnter2D`); a 3D-named
  method on a 2D object silently never runs.
- Solid colliders block and report collisions; `isTrigger` colliders pass through and report triggers.
  Either way at least one side needs a `Rigidbody2D` (simulated, colliders enabled); two static
  colliders report nothing. Kinematic-vs-static/kinematic pairs need `useFullKinematicContacts` on the
  kinematic body to report.
- Layer matrix: `ProjectSettings/Physics2DSettings.asset` stores it as a hex bitfield; never hand-edit
  the hex. Read pairs back with `Physics2D.GetIgnoreLayerCollision`. A runtime `IgnoreLayerCollision`
  call is not saved, so lasting changes go in project settings and are verified by read-back. Prune
  pairs that never need to touch (world, player body, enemy body, hitboxes, telegraphs, pickups) so
  broadphase and queries stay cheap; the exact layer list is a ticket decision, not assumed here.
- Queries hit triggers by default: pass a `ContactFilter2D` with `useTriggers = false` (and an
  explicit layer mask) for blocking and line-of-sight checks. `queriesStartInColliders` is on by
  default, so a cast starting inside the caster's own collider hits itself; exclude the caster's layer
  or start outside its shape. Use the filter-plus-results-buffer query forms and reuse the buffer; the
  old 2D non-alloc query names are deprecated in Unity 6.
- Move bodies through the physics API (`linearVelocity`, `MovePosition`, forces in the fixed step),
  not by writing `transform.position`, which teleports and skips collision resolution. After any
  deliberate transform write, call `Physics2D.SyncTransforms()` once before a same-frame query.
  Sleeping bodies may not wake when a static floor moves; call `WakeUp()`, and give anything moving
  every frame a kinematic body. One rigidbody per compound collider, on the root. Set `bodyType`, not
  the obsolete kinematic flag.
- Dash tunnelling: distance per sim tick is dash speed / 60; when that approaches the thinnest wall or
  hitbox, discrete detection will pass through. Use `CollisionDetectionMode2D.Continuous` on the
  dashing body and sweep the dash segment in the sim (circle/capsule cast with filter and reused
  buffer), resolving the earliest hit before moving; substep the dash if a cast cannot express the
  shape. World collision stays on during a dash; invulnerability is a gameplay flag, not a layer
  toggle, unless design says otherwise. Test max-speed diagonal dashes into thin walls, corners and
  enemy clusters. Deterministic sim hit shapes remain combat truth; physics handles blocking and
  queries, not hit fairness.

## Sprite Animator wiring (no IK, root motion or blend trees)

- Read the `.controller` YAML before writing code: parameter names and types (`m_Type` 1 Float, 3 Int,
  4 Bool, 9 Trigger) and state names must match script strings exactly. A misspelled parameter fails
  silently, so grep controller parameters against every `StringToHash` argument; cache hashes, never
  set by string per frame.
- A set trigger stays set until a transition consumes it; if none can consume it now it fires later at
  a surprising moment. `ResetTrigger` when the moment passes, and use a Bool for sustained states.
- `Has Exit Time` makes condition transitions (hit, dash, skill) wait for the clip; turn it off for
  reactive transitions. `CrossFade` duration is normalised to state length; `CrossFadeInFixedTime`
  takes seconds. During a transition the current state is the one being left; read the next state when
  timing follow-ups.
- Deactivating a GameObject resets its Animator to the default state and parameters. Pooled actors
  either set `keepAnimatorStateOnDisable` or reset parameters and state on pool get; never inherit a
  previous life's trigger.
- Eclipsia exclusions: no humanoid rigs, Avatar masks, IK, root motion or blend trees. Animation is
  sprite keyframes and part swaps across the 16 facing directions, chosen from sim/presentation state;
  movement comes from the sim, never from clip displacement, and combat timing comes from sim data,
  not animation events.
- Controllers may be built or changed from editor code, then the YAML is re-read to confirm. Verify
  with a PlayMode state assertion plus frame-by-frame capture of the transition at phone size.

## Data assets (ScriptableObjects as config, never runtime state)

- Use ScriptableObjects for designer-editable, shared configuration: skill, enemy, encounter and
  region definitions with stable string IDs, validated so missing references or canon violations fail
  the build. `[CreateAssetMenu]` for creation; class name equals file name.
- Create assets through editor code (`AssetDatabase.CreateAsset`) so Unity writes the `.asset` and its
  `.meta` with a valid `m_Script` GUID; never hand-write a new `.asset`. After editing an existing
  asset from code, `EditorUtility.SetDirty` plus `SaveAssets`, or the change is lost on reload.
  Renames need `FormerlySerializedAs`.
- No shared runtime variables: an asset is one object seen by every consumer, so current HP,
  cooldowns, gauges and per-encounter state live on runtime instances, never in asset fields.
  Play-mode edits to an asset persist in the Editor, which is exactly how balance data gets silently
  corrupted; mutable caches on an asset, if any, are `[NonSerialized]` and reset on load. Prefer C#
  events at module boundaries over asset event channels unless a ticket justifies one.
- An asset ships only if a built scene, another shipped asset or Addressables references it;
  unreferenced assets are stripped and then "missing in build, fine in Editor". ScriptableObjects get
  no per-frame callbacks. Runtime `CreateInstance` objects are Unity objects and must be destroyed
  when done.

## Tilemap isometric addendum

Runtime side only: Tiled is map authoring source of truth, Unity
Tilemap is imported/generated representation (`isometric-merge.md`
Map data); sorting layers are the canonical list there too.

- Gate on packages first: `Grid`/`Tilemap`/`TilemapCollider2D` are built in; Rule/Animated Tiles need
  the approved Tilemap Extras package resolved in `packages-lock.json`, not merely listed.
- One `Grid`, one `Tilemap` per imported layer (mapped onto the
  canonical sorting layers in `isometric-merge.md`), each
  `TilemapRenderer` with explicit Sorting Layer and Order. Choose Isometric vs Isometric Z As Y once, with the sorting
  design, and prove tall props sort correctly in front of and behind Elyra.
- Scale is locked to the pixel spec: two PPU tiers — 48 PPU characters/tiles/UI/VFX, 128 PPU HD detailed props (declared world height per kind, foot pivot 0.5/0.02; Elyra-vs-HD density gap open), foot-centre pivot for actors and props, tile
  anchor/pivot consistent across a set, cell size derived from the approved tile art at 48 PPU and
  recorded in the tile spec rather than defaulted blindly. Import: point (nearest) filtering, no
  compression, mipmaps off for pixel sprites and tiles; check for shimmer under dynamic resolution and
  seams on a slow pan across tile and chunk boundaries.
- Solid layer collision merges through `CompositeCollider2D` with a static `Rigidbody2D` and Composite
  Operation = Merge (the old used-by-composite flag is obsolete); one merged shape is cheaper and has
  no per-tile seams for characters to catch on. Small gaps after merging: raise Extrusion Factor
  within the composite's Vertex Distance, then re-test dash and corner cases.
- Runtime edits are in cell coordinates: `WorldToCell`/`CellToWorld` to convert,
  `SetTile`/`SetTilesBlock` to paint, `RefreshTile` for edited cells and their rule neighbours only;
  refreshing the whole map stalls. `cellBounds` does not shrink after erasing until
  `CompressBounds()`. Verify by reading scene YAML (`m_Tiles`, merge flag) and composite path count (a
  handful for one connected area, not one per tile), plus the pan and front/behind captures above.

## BuildReport and Addressables explicitness

- Only enabled scenes in the built scene list ship; a Build Profile with its own Scene List builds
  that list, not the global one. A scene that loads in the Editor but is missing in the player is
  almost always this.
- `BuildPipeline.BuildPlayer` returning is not success: inspect `BuildReport.summary.result` and
  `totalErrors`, and fail the pipeline on anything but `Succeeded`. Record total size and time.
- Addressables content is explicit, never ambient: build it with the Addressables content build call
  in the build script rather than relying on a per-machine "build on player build" preference, and
  check the profile load path. Stale bundles are a build bug, and Addressables assets do not appear in
  the player Build Report's asset list; use the Addressables report for those.
- Managed stripping can remove reflection/JSON-only code, surfacing as `MissingMethodException` only
  in the player; protect it with a narrow `link.xml` preserve entry, not by disabling stripping.
  Platform defines follow the active build target, so switch target (or launch batch mode with
  `-buildTarget`) before building, and a Development build is never the release build. Build into an
  empty output folder, then launch the result and reach gameplay; when building resumes, the
  packaging-proof and publish-go rules in `SKILL.md` still govern.

## Not adopted from the source

Router/install flows, generic game-loop and genre templates, NavMesh and the AI Navigation package,
behaviour-tree material, 3D physics/animation, store-publish flows, and unapproved editor-automation
tools (Unity CLI pipeline package, Project Auditor) are not part of Eclipsia's workflow. Enemy
movement stays sim steering plus 2D collision until a ticket proves a need and Neonyne approves a
tool.

## Systems batch residuals (2026-12-26 selective merge)

Distilled own wording from awesome-gamedev unity-tilemap-2d,
unity-animation, unity-input-system, unity-physics,
unity-build-pipeline, performance-optimization, save-systems,
dialogue-systems, input-systems, physics-tuning, audio-design
(Apache-2.0, commit 2edd54a). Most of those skills was already
grafted above; only gaps follow. 3D/humanoid/6.7 material rejected.

- Package lines for 6000.3: Tilemap Extras 6.0.x and Input System
  1.20.x are the lines targeting this editor; newer lines (Extras
  9/10.x, Input as editor core package) are 6.7-era and must not be
  pulled in. Recheck the registry for the current patch before
  pinning; sources were verified on 6000.3.29f1, ours is .31f1.
- Generate Tile assets from editor code by iterating the sliced
  sub-sprites of a Sprite (Multiple) sheet instead of hand-making
  palette assets; the output folder's parent must already exist.
  Rule-tile test: paint a small block on a throwaway tilemap and
  assert corner/edge/centre sprite resolution.
- Animator: defer state sampling one frame after firing a trigger;
  same-frame reads see the pre-transition state. Clip length read
  this way is approximate and never becomes combat timing.
- Input: reuse the single assigned project-wide actions asset; a
  second `.inputactions` file is how code queries the wrong asset.
  Parse the `.inputactions` JSON in a check and assert every
  map/action name used in code resolves and every composite has all
  parts. Hardware matrix: press/hold/release/device reconnect; if
  touch/gamepad input is silently absent, check control-scheme
  device inclusion before debugging bindings. Rebinding uses
  interactive rebinding + binding-override JSON stored with settings;
  test rebind → relaunch → trigger. Keyboard bindings follow physical
  key position; prompts show the local layout label.
- Physics step ownership: align `Physics2D`/`FixedUpdate` cadence
  with the 60 Hz combat tick and pick one interpolation owner per
  actor (Rigidbody2D interpolation or hand-rolled previous/current,
  never both). Reconcile Unity's maximum-timestep clamp with the sim
  debt clamp. Reset interpolation history (previous = current) on
  teleport, sanctuary respawn and pool reuse so actors do not smear.
- Tunnelling regression is parametrised and headless: fastest mover
  (dash, enemy projectile) vs thinnest wall/hitbox, start offset not
  a whole number of tick-steps, fail if the mover ends beyond the
  barrier. Contact tests count callback entries per body across fixed
  steps and record resting position/residual velocity, repeated from
  larger displacement (dash/knockback into walls and corners).
- Collision intent audited both ways in code: named layer constants,
  and a check that query `ContactFilter2D` masks and body layer pairs
  agree, with asymmetry only where deliberate. Unity 6 renamed 2D
  damping/velocity accessors alongside the velocity rename; old names
  warn as obsolete, so warning-free is the check. Diagnostic: zero
  time scale freezes simulation while queries still answer, and
  script-driven 2D simulation moves nothing until stepped — check
  these first when hitstop/pause meets physics. Low-level 2D physics
  in 6000.3 is a separate system from `Rigidbody2D`; not adopted
  without ticket + approval, like NavMesh.
- Build: managed stripping ladder — Minimal is the IL2CPP default,
  Medium/High above it, Low is deprecated-bound and skipped; raise
  only on measured size benefit with narrow `link.xml` preserves.
  Build a saved Build Profile through the profile build API so
  platform/scenes/defines come as one unit, and verify the profile
  and first enabled (boot) scene are the intended ones. Headless:
  launch batch mode already on the target platform, capture the log,
  check process exit code and BuildReport together. Fresh-machine
  preflight: confirm Android C++ toolchain/NDK present before
  packaging; its absence fails IL2CPP in ways Mono never would, and
  Mono is not an equivalent fallback.
- Frame timing in-player: record main-thread and GPU frame times from
  the running build (frame-timing stats enabled in player settings
  for release players), not only via attached Profiler. Reused
  non-alloc query buffers: a full buffer silently misses hits and
  returns unordered results — size for worst case, detect overflow,
  sort/filter by the combat rule.
- Save/settings locations: progress in the per-user persistent data
  path, never beside the executable or in folders updates replace;
  settings/bindings stored separately from progress; `PlayerPrefs`
  is not the progress store.
- Ink runtime: after a choice is selected the story must be continued
  again or nothing prints; bracketed choice text splits menu vs
  transcript wording. `.ink` imports as a dedicated asset type and
  code loads story JSON from that asset — verify against the pinned
  Ink package before writing loader code.
- Audio routing audit: no shipped scene/prefab `AudioSource` with an
  empty output group (it would bypass category sliders/snapshots);
  make it a text/read-back check. Music stems start at the same
  scheduled `AudioSettings.dspTime` with identical loop lengths;
  check alignment after several loops. Decide per SFX category
  between Audio Random Container and the pooled one-shot route.

## Physics tuning discipline (2026-12-26 gaps)

Layer matrix, query filters, dash tunnelling and API rules above
stand; deterministic sim shapes remain combat truth.

- **Classify every mover once, in writing:** sim-driven actor
  (kinematic/blocking only), dynamic prop, trigger-only sensor, or
  pure presentation (no collider). A body with no class is a bug;
  most physics bugs are two owners moving one transform.
- **One knob at a time, from recorded settings:** read fixed
  timestep/max timestep and Physics2D settings before tuning;
  change one of tick rate, solver iterations, sleep threshold,
  damping or layer pairs, rerun the same route, keep/revert on
  numbers. Mass is relative weight, never fall speed; gravity is
  per-body scale only where design names it (no platformer gravity
  tuning — isometric ground plane).
- **Tunnelling budget:** fastest mover distance per 60 Hz tick
  stays below the thinnest blocker it must respect, or that body
  gets Continuous detection + swept cast (dash rule above applies
  to projectiles/shards too). CCD on everything is a cost bug.
- **Sleep and solver are perf knobs with fairness limits:** idle
  props sleep and wake on approach; solver iterations rise only
  with a reproduced stacking/jitter fixture, never by feel.
  Joints/effectors/ragdolls: rejected unless a named prop ticket
  proves authored animation cannot do it.
- Fixtures: max-speed diagonal into thin wall/corner, cluster
  push-out, trigger-vs-blocking query, sleeping body woken by
  moving floor, pooled body reset (velocity/sleep/layer restored).

## Out of scope guardrails: multiplayer / leaderboards / seasonal / live ops

Rejected for Eclipsia as scoped (single-player authored story,
offline-complete, no conventional gear, bestiary without defeat
counts): multiplayer/netcode, accounts, leaderboards/ranked
seasons, battle/season passes, limited-time/FOMO events, event
currencies/shops, daily/weekly retention calendars, remote-config
balance changes. Nothing in skills, packages or telemetry may
quietly introduce them (no ads/IAP/analytics SDKs by default).

- Updates are content releases through the updater/publish-go
  route, never live-ops cadence pressure; a finished game stays
  finished and playable offline with no server dependency.
- Any future exception needs Neonyne's explicit scope change plus
  its own tickets for server cost/ownership, privacy/consent,
  anti-cheat/save integrity, moderation and shutdown plan —
  before any design work. Local, offline personal records (e.g.
  chapter clear time on-device) are the ceiling without that go,
  and never ranked against other players.
