# Coding skills selective merge (2026-12-26)

Own wording, gaps only. Existing rules win: `unity-6000.3-notes.md`
(.meta/GUID, FormerlySerializedAs, statics/domain reload, Awaitable
cancellation, ScriptableObject = config not runtime state),
`game_making_workflow` (immutable review freeze, UNVERIFIABLE,
mutation check, iteration budget), SKILL.md architecture checklist.
**No DI container, no router/install, no game building from this merge.**
Explicit constructor/field wiring and events/interfaces already in
SKILL.md are enough; a container needs its own tool-evaluation ticket.

## 1. Architecture review (clean-architecture + code-architecture)

Review the code that exists before judging it: find where this project
actually keeps pure rules, scene glue and data; do not impose a folder
template on a consistent codebase. A second competing style is a defect
even if the new style is "cleaner".

Layer test for every new/changed system — name the layer in the ticket:
- **Rules (pure C#):** combat math, cooldowns, scaling, quest/save
  logic. No `UnityEngine` types it does not need, no `Update`, no
  scene lookups; testable in EditMode without booting a scene, and
  values match design docs (drift between doc number and code number
  is a finding, not a tuning choice).
- **Presentation (MonoBehaviour):** reads rules state, drives sprites/
  UI/audio/camera. It never mutates health, cooldowns or save data
  directly; it sends intents and renders results.
- **Data/infrastructure:** ScriptableObject/JSON definitions, save
  files, Addressables, input actions. Definitions immutable at
  runtime; runtime state in plain C# objects keyed by stable IDs.

Findings checklist (severity + file/symbol, per workflow review form):
dependency direction (rules → presentation is a blocker), one
responsibility per component (input+health+VFX+camera in one method =
split), duplicated utility instead of extending the existing one,
public surface wider than needed (default private/internal/readonly/
sealed), pattern used without a named problem (State/Observer/Pool/
Command are tools, KISS wins; Service Locator and singletons need
justification because they hide dependencies and survive scene loads),
allocations/leaks on hot paths (closures, LINQ, string building,
event subscriptions never removed — see perf file), error handling
that swallows failures silently instead of surfacing them in QA logs.

Pattern restraint: pick the smallest structure that passes acceptance;
write "no pattern needed" explicitly when true. Assembly definitions
only when a boundary must be enforced (rules assembly with no engine
references is the one worth having); asmdef churn that breaks
references for purity is rejected.

## 2. Debugging discipline (uw-debugging, adapted)

Never jump to a fix. Four phases, recorded in the ticket/report:
1. **Evidence:** exact repro steps, build/revision, log excerpt,
   screenshot/video, save state. "Sometimes clips" is not evidence.
2. **Isolate:** smallest scene/route/input that still fails; bisect
   by disabling systems, not by editing five things at once. One
   uncertainty per test.
3. **Hypothesis:** one named cause + the observation that would
   prove it wrong, before changing code. Targeted, topic-tagged,
   conditional debug logging at decision points only (compiled out
   of release); no raw log spam left behind, no logs in per-frame
   hot paths.
4. **Fix + verify:** smallest change, rerun the repro, then the
   neighbouring routes/systems the fix could break. Every confirmed
   bug leaves a regression test or scripted scenario that fails
   before the fix and passes after (mutation-check it per workflow).

Spatial bugs (clipping, sorting, telegraphs, camera) get debug
visualisation — foot box, collision shapes, sort keys, camera bounds
drawn in a QA build — not guesswork from screenshots. A fix without
a repro that now passes is UNVERIFIABLE, never done.

## 3. Refactoring hazards (Unity-specific)

Unity references live outside code: scenes/prefabs/assets point at
scripts by GUID and fields by name, buttons/animation events call
methods by string. Compiling clean proves almost nothing.

Before any refactor: map first, edit second — responsibilities,
serialized fields, string-wired callers (UnityEvents, animation
events, SendMessage), prefab/scene usages, save-format fields.
Characterization first: tests or a scripted route capturing current
behaviour, including behaviour that looks wrong (flag it, do not
silently "fix" it inside a refactor).

Rules:
- Behaviour-preserving steps only; never mix refactor + behaviour
  change in one revision. Each step compiles and passes its checks
  alone; small checkpoint commits so a bad step reverts in one move.
- Renamed serialized field → `[FormerlySerializedAs]` (already in
  unity notes) **and** verify Inspector values survived on real
  prefabs/scenes, not just defaults. Snapshot key Inspector values
  before, compare after.
- Renamed/moved script → move `.meta` with it, class name = file
  name, then grep scenes/prefabs for missing-script GUIDs.
- Renamed method → grep string callers first; a button wired by name
  breaks silently.
- Moving types between assemblies → check every referencing asmdef
  and serialized type names in assets.
- Name the smell and the technique (long method → extract, feature
  envy → move, shotgun surgery → consolidate) in the ticket; vague
  "cleanup" tickets are rejected. Gardener role ranks, implementer
  executes, reviewer verifies behaviour unchanged.

## 4. Task-size architecture (scope-appropriate, adapted)

Size the architecture to the task in front of you, not to the
imagined finished game. Name the tier in the ticket; the tier sets a
complexity ceiling, and exceeding it needs evidence, not taste:

- **Spike/greybox:** throwaway, one file/scene, no layers, no tests
  beyond "did we learn the thing". Deleted or rewritten after.
- **Slice feature** (one chapter beat, one enemy, one screen):
  existing layers only, direct wiring, happy-path + one failure test.
  No new interface unless a second implementation already exists.
- **System** (combat, streaming, save): pure-rules core + presentation
  + data per §1, fixtures, stable IDs. This is Eclipsia's ceiling.
- **Platform** (engine migration, DOTS/URP, DI container, new
  pipeline): never a side-effect of a feature ticket; own
  tool-evaluation ticket + Neonyne go.

Promotion rule: complexity is added when the simpler thing is
measured insufficient (profile, bug class, second real consumer),
and the ticket names that evidence. "We will need it in chapter 9"
buys a cheap seam (an ID, an interface at the boundary), not the
machinery. Smell check: infrastructure lines growing faster than
gameplay lines, a feature touching >3 modules, or a component
nobody can delete without breaking unrelated things — all mean the
tier was overshot; simplify before adding. Every new boundary
states its reason (different change rate, testability, streaming
unit); a boundary with no reason is removed.

## 5. Unity anti-pattern checklist (run after every code edit)

Grep-able pass over changed files; each hit is fixed or carries a
one-line justification comment. Severity: blocker in hot paths,
major elsewhere.

- Scene searches at runtime: `FindObjectOfType`, `GameObject.Find`,
  `FindObjectsByType` outside one-time setup — wire references in
  Inspector/Awake instead.
- String dispatch: `SendMessage`/`BroadcastMessage`, string
  `Invoke`, `gameObject.tag ==` (use `CompareTag`) — direct calls,
  events, interfaces.
- Hot-path lookups: `GetComponent`, `Camera.main`, `transform`
  chains inside `Update`/`FixedUpdate`/`LateUpdate`/collision
  callbacks — cache in Awake/Start or SerializeField.
- Per-frame allocation: `new` collections/strings, LINQ, closures,
  boxing in tick code (perf file owns the full list; this is the
  edit-time grep).
- Lifecycle leaks: event subscription without matching
  unsubscription, coroutine started with no stop path on
  disable/destroy, `async void` outside UI event handlers.
- Order dependence: reading another component's state in `Awake`
  before it initialised; shared mutable data touched in
  Awake/Start without a named owner. Missing `[RequireComponent]`
  where code assumes a sibling component.
- Mutating through a read-only view: caching an interface meant as
  read-only then writing through it — the layer test (§1) in
  miniature.

## 6. The Update tax (per-frame callback budget)

Every enabled MonoBehaviour `Update`/`FixedUpdate`/`LateUpdate` is a
native→managed call Unity makes each frame, even when the body is
empty or early-returns. At Eclipsia scale (≤6 live enemies, ≤3
telegraphs) this is noise; it becomes real with hundreds of props,
pickups, particles-as-objects or streamed scenery scripts. Rules:

- Delete empty/template `Update`/`Start` on sight; an early-return
  poll (`if (!rareCondition) return;`) is an event waiting to
  happen — subscribe only while the condition can be true, or
  disable the component until needed.
- Count active per-frame callbacks in QA scenes; if
  `ScriptRunBehaviourUpdate` shows in a POCO profile, consolidate
  the numerous-and-dumb ones behind one manager tick (plain C#
  `Tick(dt)` list, register/unregister on enable/disable) — only
  with profile evidence, never pre-emptively for a handful.
- Stagger non-critical work: AI perception, distant props and
  ambient checks tick in groups across frames or by distance, not
  all on the same frame; combat sim stays fixed 60 Hz, render
  interpolation never re-runs gameplay in `Update`.
- Off-screen/asleep means `enabled = false` or unregistered, not
  "Update that checks visibility every frame".

## Rejected

DI containers/frameworks, router/install/orchestration, studio/agent
rosters, GameDebug wrapper as mandatory generated code (topic-tagged
conditional logging idea only), MCP/editor-control requirements,
pattern catalogues as mandates, big-bang rewrites, refactor-as-
redesign, other engines. Coding merge 2 also rejects: DOTS/ECS or
URP migration as a performance fix, hexagonal/CQRS/microservice
tiers for a single-player Unity game, mandatory update-manager or
Burst/Jobs adoption without POCO profile evidence, upstream
scripts/installers.

## Paradigm per system, editor tooling, hot-path residuals (yuki001/final-gap/top-shortlist fold 2026-12-26)

- Name paradigm in one line before a new system ticket: data-driven
  tables for balance/content (enemies/skills/quests, validator-
  checked), plain domain objects for rules with invariants (combat
  state, save, economy transactions), prototype/component composition
  for presentation variety (props/VFX/ambience). Seam explicit
  data → domain → presentation; presentation never owns rules. Reject
  cargo-cult: DDD ceremony for a table, tables for stateful
  invariants, inheritance trees for visual variants.
- Editor tooling: Editor-only asmdef referencing runtime, runtime
  never references editor; `#if UNITY_EDITOR` one-offs only.
  Inspectors edit via `SerializedProperty` + `ApplyModifiedProperties`
  (Undo/prefab overrides/multi-edit); any scene/asset-mutating tool
  records Undo first, marks dirty deliberately — no Undo = bug.
- `OnValidate` convenience, not gate. Real validation (stable IDs
  unique, references resolved, canon/budget) one shared validator,
  three entry points: menu, headless batchmode CI, build preprocess
  hook failing build on errors. AssetPostprocessors idempotent +
  versioned (rule change bumps version, forces reimport). Shared tool
  state in committed assets/ProjectSettings, never `EditorPrefs`;
  `Tools/Eclipsia/…` menus + headless path (click-only = unusable).
- Hot-path C#: async void ban, CompareTag/property IDs, TryGet/
  Require/OnValidate, no boxing/closures in tick path.
