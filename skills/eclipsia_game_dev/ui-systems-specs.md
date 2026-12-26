# Eclipsia UI and systems specs (detail)

Split verbatim from `design-specs.md` (2026-12-26 optimization); no
rule changed. Open with `muse.read` before UI, HUD, save, dialogue,
input, audio or enemy-AI tickets. Level, camera, asset, VFX, combat,
skill-tree, balance and procedural-arrangement specs stay in
`design-specs.md`; canon anchors there and in `canon-guardrails.md`
win on any conflict.

**Contents**

- UI/UX and HUD
- Systems batch (2026-12-26 selective merge: save/dialogue/input/audio/AI/procedural)
- Batch 3 gaps (type/icons/map/tutorial/difficulty/photo/replay/mod/save-tamper)

## UI/UX and HUD

- Screens form a stack, not booleans: push overlays (pause, settings over
  pause, confirm over settings), pop for Back. Only the top screen takes
  input — screens below stay inert, including shortcuts/custom handlers —
  and Back is handled and consumed by the top alone. Pause freezes
  gameplay clocks, never the menu: menu animation uses unscaled time.
- Initial focus is explicit: every screen names its default control and
  selects it on open, or a gamepad player is stranded. Focus style differs
  from hover and is never colour alone; neighbours are authored where
  automatic navigation guesses wrong; list ends wrap or stop by decision.
  Touch/mouse may move selection but never leave nothing selected.
- Modals trap and restore focus: opening records the previously focused
  control and disables focus/pointer beneath, so navigation cannot escape
  behind the dialog; closing restores that control, or the screen default
  if it was destroyed/hidden/disabled meanwhile. Headless check: open each
  screen, fail on null selection; walk menus pointer-free (initial focus,
  all directions, Back, reopen) and record lost focus.
- Unity gotcha: with Active Input Handling on the Input System package, a
  leftover legacy `StandaloneInputModule` makes UGUI ignore gamepad or
  throw on start — the EventSystem needs `InputSystemUIInputModule`.
  Audit every UI scene/prefab, not just the first that breaks.
- HUD is event-driven with an initial push: gameplay emits Health/Energy/
  shard/cooldown/gauge changes, HUD subscribes and immediately receives
  current values once (events do not replay), never polls per frame, and
  unsubscribes on teardown so rebuilt HUDs cannot double-update.
- One scaling policy, anchors/containers, no hard-coded positions.
  Critical HUD sits inside the safe area (decor may bleed); recompute the
  safe-area inset on every size/orientation change (cache last rect,
  keep last good layout if OS reports empty mid-rotation), never only at
  startup. Verify POCO 20:9 punch-hole plus a size sweep; pixel UI scales
  in whole steps or shimmers.
- Localisation-ready: strings externalised, containers size to content,
  layouts tolerate ~+30% text length without clipping, RTL mirroring
  reserved (direction, icon/text and progress order per element), locale
  number formats, icons separate from text.
- Readability floor: gameplay text ≥4.5:1 contrast (3:1 only large text/
  key visuals), state never colour-alone (add icon/shape/label), text
  scales up without losing content, touch targets stay 64–84 dp.
- Scaling policy (2026-12-26 game-ui-ux merge): one CanvasScaler policy
  game-wide (Scale With Screen Size, reference 1920×1080, match 0.5;
  1.0 if vertical must never clip), anchors/containers only, pivot =
  anchor corner. Safe area via Screen.safeArea corners → anchorMin/
  anchorMax on a full-screen parent, refreshed on change. Size sweep
  screenshots (720p, ultrawide, POCO 20:9 punch-hole) checked for
  clip/overlap before sign-off; synthetic navigation ≠ gamepad check.
  Inspect existing scaler/theme/fonts/screen code before adding UI.

### UI/UX selective merge (2026-12-26: TheOneKit / mobile-portrait /
game-ui-ux-pro-max / glance)

Own wording, gaps only — rules above win on conflict (touch targets
stay 64–84 dp, one CanvasScaler, screen stack, focus, safe area,
event-driven HUD, contrast floor). Eclipsia is **landscape Android
action RPG**: portrait, DOM/web, TV-distance, console-cert and
shop/inventory-compare patterns do not transfer. **Never**: auto-battle,
monetisation/IAP/ads, dark patterns, retention/open-loop tricks,
rarity language, gear compare. Sources/licences in THIRD_PARTY.md.

- Frame before layout: genre/camera (isometric), landscape thumbs,
  session shape, fiction materials. Inventory every element against a
  player need + game state, rank survival > action > goal > ambient,
  assign persistent / contextual / on-demand menu / feedback event;
  default is not shown, decorative data is cut. Deliverable per screen:
  wireframe or anchor table (never prose only) + element inventory +
  screen-state map (opens/closes/Back) + focus graph + a11y checklist
  (in-scope or deferred with reason).
- Glanceability under worst case, not calm screenshot: centre stays
  gameplay (Elyra, telegraphs, threats); nothing persistent in the
  middle third. Contextual HUD fades when irrelevant, but survival,
  cooldown-ready and boss state never hide during combat. Clutter
  budget checked on the busiest chaos frame. Diegetic/spatial/meta
  presentation only while it stays readable; otherwise plain HUD —
  immersion never outranks legibility.
- Landscape thumbs: left thumb movement, right thumb action arc,
  thumbs never cross, centre is a no-controls dead zone, adjacent
  targets keep a clear gap and cumulative offsets so stacked panels/
  trays/buttons never share a tap row. Gesture regions are separate
  (stick vs skills vs panels) so scroll/dodge/tap cannot conflict.
  Offer a mirrored left-handed layout as an option, not a second HUD.
  Touch lifecycle: cancel/blur/backgrounding releases every touch
  cleanly — no stuck stick or held button — and touch emits the same
  intents as gamepad/keyboard.
- Feedback hierarchy: visual first, audio/haptic only supplement.
  Every input acknowledged same-frame (<100 ms); denied actions show
  the reason, never silence. Cooldown ready pops (flash + sound), not
  just a quiet fill. Low health is multi-channel (HUD pulse +
  vignette + audio), never colour alone. Off-screen threat direction
  is shown. Boss bar top-centre, segmented by phase, distinct from
  enemy bars; enemy/resource bars show a draining ghost of recent
  loss. Notifications: one queue/region, max 2–3 visible, duplicates
  merged, never over Elyra, telegraphs or the objective. UI sound
  family is consistent (navigate/confirm/cancel/error/reward distinct
  but related); haptics semantic, throttled, intensity option.
- Stable layout: tabular numbers, fixed-width slots; test longest
  values (max level, longest skill names, +30–40% localisation).
  Spacing/font tokens so text-size settings scale everything, and
  container heights grow with font size (no clipped bars/labels).
  Text over gameplay gets scrim/outline/plate and is checked over the
  brightest and darkest scenes. Icons readable by silhouette alone
  (grayscale test), one icon family, no emoji as game icons; font
  distinguishes 0/O and 1/l/I at smallest HUD size. HUD scale option
  alongside text scaling.
- Menu flow: Continue is first/default-focused; pause opens instantly
  with Resume default; Back walks up exactly one level and preserves
  tab/scroll/selection on return. Settings grouped
  (Gameplay/Controls/Video/Audio/Accessibility/UI), each item described
  with current vs default, applied live/previewed (subtitle sample
  line), display changes get confirm-or-revert. Save state is
  communicated (autosave indicator; slot time/place/playtime).
  Loading progress is truthful, never fake-frozen; splash/intro
  skippable after first view. UI transitions ~120–250 ms, all
  animations interruptible by input, repeated ceremonies
  fast-forwardable — polish never locks input.
- Panels/confirmations: one main panel at a time, shared header with
  one close affordance, tap-outside/Back closes. No hover tooltips on
  touch: tap opens a detail sheet, long-press (with progress ring) is
  secondary info. Destructive/irreversible choices (respec lock,
  delete save, fast travel) get a confirm sheet or armed second tap.
  Death screen blocks combat buttons and needs a deliberate tap after
  a short delay, so a combat tap cannot skip it.
- Onboarding: teach by doing in the world, one mechanic per beat,
  just-in-time at first encounter, reinforced before layering the
  next; never teach/notify during high-load combat, never stack
  prompts, failure while learning is cheap and restarts at the lesson.
  Skippable, replayable from pause, full control reference always in
  pause, advanced systems disclosed progressively. Returning after an
  absence offers an objective/controls recap. No forced tutorial room,
  menu access throughout.
- Accessibility from first boot: surface options before gameplay or
  reading is required. Subtitles on by default with speaker, direction
  for off-screen speakers, background plate and size options.
  Colour-vision support is per-element encoding (shape/icon/text)
  first, filters/pickers second. Difficulty/assist as granular
  sliders (damage taken/dealt, timing windows, soft-auto-aim strength)
  without shaming; pause anywhere including cutscenes; no story gate
  on reflex-only input. Menu narration/TalkBack is an honest gap until
  proven on POCO, not claimed.
- Interruptibility: call/notification/backgrounding auto-pauses and
  never loses progress; suspend/resume restores focus, timers and
  touch state with no dead ends.
- UI fiction: panels/frames/icons from Eclipsia's material world
  (marble, gold, navy banners, crystal), map as an in-fiction
  illustrated artifact; no generic dashboard cards/pills unless art
  direction asks. Minimap and compass are not both prominent — pick
  per area need, objective markers clamp to edges with distance and
  fade when close, marker-free option exists.
- Audit method: screenshot every state at landscape sizes (POCO 20:9
  punch-hole, 16:9, ultrawide; forced notch inset) — hub, combat
  horde, boss phase, low health, dialogue, toasts stacking, every
  panel. Each finding is a testable item: ID, area, problem +
  screenshot, concrete change, files, effort, priority — no vague
  "improve UX". Passes: squint (hierarchy), grayscale (state without
  colour), chaos frame (busiest combat), gamepad-only, silent
  new-player watch. Usability audit per screen: is every state
  perceivable, clear under motion, honest in form, consistent, low
  workload, cheap to recover from mistakes, and who is excluded by
  the defaults? Real thumb reach, haptics and notch behaviour are
  POCO-only verdicts, never headless claims.

## Systems batch (2026-12-26 selective merge: save/dialogue/input/audio/AI/procedural)

Distilled own wording from awesome-gamedev save-systems,
dialogue-systems, input-systems, audio-design, game-ai,
procedural-gen (Apache-2.0, commit 2edd54a). No router, gear/loot,
permadeath, branching-story or second dialogue system adopted.

### Save integrity

- Atomic writes: write a temp file in the save folder, keep the last
  good save as backup, rename into place; never overwrite the only
  copy in place. Load tries primary, then backup, and tells the player
  if it fell back.
- Integer schema version from the first shipped build. A save from a
  newer build is refused with a message, never half-loaded; older
  saves migrate one version at a time through ordered steps kept
  forever.
- Persist plain data only: stable IDs, numbers, flags, seeds. Rebuild
  objects on load; never serialize live objects, scene references or
  node paths (renames break them).
- Validate after parse/migration, before touching live state: required
  fields present, chapter/sanctuary/level/crystal ranks in sane
  ranges. Corrupt or tampered files must not half-apply a world.
- Autosave writes its own file so it can never clobber a manual save,
  only at safe boundaries (sanctuary arrival/cleansing, chapter or
  region transition), throttled, never mid-combat or mid-telegraph.
  Slot model itself is still Neonyne's decision; this is only the
  separation principle. Death-to-sanctuary stays gameplay-only.
- Tests: round-trip; truncated primary proving backup fallback;
  newer-version save proving refusal; one kept fixture per shipped
  schema version re-run through the migration chain after every schema
  change; full quit/relaunch check.

### Dialogue (Ink, fixed story)

- One narrative variable store outside the UI: flags/seen-state live
  in a single store that dialogue, cutscenes, quests and saves all
  read/write; dialogue UI only displays lines and reports advance.
- Compile gate: every `.ink` file compiles in the build/test pass or
  the pass fails; script-walk each knot/path once. Placeholder demo
  dialogue compiles too, so placeholder text cannot hide broken flow.
  Every knot reaches an end or a deliberate loop — a dead end stalls
  the player inside dialogue UI.
- Stable line IDs from day one (Ink has none built in): tag lines now,
  while text is placeholder; retrofitting after real writing is a
  rewrite.
- Repeatable NPC talk uses sticky choices; one-shot choices vanish
  after use and would empty a looping hub conversation. First vs
  repeat lines key off seen-knot/read-count. Main story stays fixed
  and authored — this is hub-talk mechanics, not branching canon.
- Dialogue-triggered effects (flags, unlocks, rewards) fire once, on
  the specific advance/choice step or behind a seen-flag, never on a
  revisitable node; re-talking must not re-grant or re-charge.

### Input rebinding and accessibility

- Rebinding: capture-next-input with conflict detection (reject or
  offer swap), replace only that device kind's binding, persist
  overrides with settings (not progress), reset-to-defaults offered.
  Pause/back always stays reachable; it can never be unbound into a
  trap.
- Prompts follow the last device that sent input (touch/gamepad/
  keyboard) and swap immediately on change, no restart; never show
  keyboard prompts to a touch player.
- Stick response curve (fine control near centre) and sensitivity
  (overall gain) are separate settings; validate deadzone/curve
  values so a bad setting cannot silently kill movement.
- Accessibility floor: toggle-vs-hold alternatives, no required
  chords, adjustable buffer/hold windows, full remap — on top of the
  existing left-handed/size/opacity options. The 200 ms buffer keeps
  filling through hit-stop (existing rule wins over source advice).
- Binding audit compares exactly (axis direction and modifiers count)
  and allow-lists pairs never live together (menu vs gameplay)
  instead of dropping the check.

### Audio mix and adaptive music

- Volume sliders map perceptually: square the 0–1 value before
  converting to decibels, true mute at zero, respect the mixer
  floor. A linear slider wastes most of its travel.
- Mobile loudness target around −18 LUFS integrated (±2), true peak
  no higher than −1 dBTP; master limiter is a safety net, not the
  mix. Streaming-music targets are not the game target.
- Adaptive music mechanism (intensity already reads the pacing
  table): layered stems for intensity, segment changes on bar
  boundaries for state changes, one-shot stingers for events,
  hysteresis on intensity so layers do not flap at a threshold.
- Repeated SFX vary systematically: small take pools with no
  immediate repeat plus small pitch/volume offsets for footsteps,
  shard hits, UI ticks; pooled one-shots, never a player per play.

### Enemy AI promotion gate and velocity ownership

- Start with the hierarchical FSM implied by the AI contract. Utility
  scoring only for genuinely graded choices (target choice,
  heal-vs-attack); behaviour tree only when transitions stop being
  readable; GOAP only if a tree cannot express it. No BT tooling by
  default.
- Hand-rolled grid A* gets a correctness oracle: path cost checked
  against Dijkstra on many random grids; heuristic stays consistent
  with real step costs (diagonal cost, any sub-1 terrain weight).
- One velocity owner per actor per tick: AI steering, knockback,
  scripted lunges/dashes and physics separation never write velocity
  simultaneously; one owner wins, others suspend or offset.

### Procedural additions

- Generate into plain serialisable data first (room graph, occupants,
  rewards, decoration); Unity objects are built from it afterwards,
  so validation/digests/headless sweeps need no scene.
- Seed sweep also records graph quality: critical-path length,
  entry-to-sanctuary and entry-to-boss distance, branch/dead-end
  count, elite/reward spacing — valid-but-dull layouts show up
  numerically.
- Retained seed corpus: named tuning seeds, at least one holdout seed
  never used while tuning, every broken/repetitive seed from play
  kept as a regression case.
- Weighted occupant/reward choice is deterministic: relative weights,
  zero-weight never selected, exact-total float edge handled, draws
  from the child stream, composition caps validated after selection.
  Encounter variety only — no gear, rarity or pity.

## Batch 3 gaps (2026-12-26: type/icons/map/tutorial/difficulty/photo/replay/mod/save-tamper)

Own wording, gaps only — UI/UX, onboarding, accessibility, save
integrity and signal-colour rules above win on conflict. Fit check:
single-player landscape Android action RPG, fixed story, no
multiplayer/leaderboard economy; photo/replay/mod are parked
capabilities with design contracts, not scope added to the demo.

### Typography

- At most two families: one display face for title/chapter/boss
  names, one body face for dialogue/HUD/menus; a third only if a
  distinct numeric/code role earns it. Pair by contrast with shared
  proportions (x-height/stroke), not by novelty; the display face
  never carries dialogue or small HUD text.
- Five to six named sizes maximum (display/heading/body/label/
  caption + damage numbers), one ratio scale in tokens; hierarchy
  must survive the squint test (three clear weight levels unread).
  Line height tightens as size grows; dialogue measure stays short
  enough to scan on POCO, never full-width prose walls.
- Font licence is an asset gate like any other: free/OFL only,
  recorded in THIRD_PARTY, glyph coverage checked for every shipped
  locale/script before adoption (missing-glyph boxes are a build
  failure, not a fallback surprise). Pixel-styled faces must pass
  the same smallest-size legibility and 0/O, 1/l/I tests; TMP SDF
  atlas padding/point sampling checked so glyphs do not shimmer.
- Test the real longest strings (boss names, +30–40% localisation,
  max damage numbers) at minimum text-size setting and brightest/
  darkest scenes before sign-off.

### Icon system

- One construction spec for the whole set: base canvas, live area/
  padding, keyline shapes (square/circle/wide/tall), one stroke
  weight and corner/terminal language per size tier. Never thin a
  stroke to fit a busy icon — simplify the metaphor instead.
- Metaphor dictionary before drawing: each icon has a stable ID
  named by meaning (not appearance), one job, and a usage context;
  aliases recorded, no two icons for one meaning, no one icon for
  two meanings. Element/skill icons differ by silhouette first,
  colour second (grayscale + colour-vision test at actual size).
- Optical correction over geometric centring (triangles/circles
  overshoot, visual centre beats bounding-box centre); audit order
  is grid violations first, naming last. Export at integer multiples,
  atlas-packed, alpha checked on white/black/battlefield.

### Map UI

- The map is the in-fiction illustrated artifact already specified;
  register illustration to world with at least three widely spaced
  landmarks and verify marker positions against them after any map
  art change — a pretty map that misplaces sanctuaries is a bug.
- Discovered-only by default: undiscovered areas stay blank/
  silhouetted, markers appear on discovery, layers (sanctuaries,
  objectives, side quests, secrets-found) toggle independently,
  legend uses the same icon IDs as HUD/world. No icon-vomit: if a
  layer needs clustering at region zoom, cluster or hide by zoom.
- Touch pan/pinch-zoom with inertia limits, double-tap to centre on
  Elyra, heading indicator tied to world north (isometric view does
  not rotate the map), height/terrace changes shown by shading or
  level tabs where routes stack. Fast travel only from sanctuaries
  (existing rule); map selection never teleports from anywhere.
- Objective marker behaviour (edge clamp, distance, fade when close,
  marker-free option) already specified above; map and minimap/
  compass share one marker data source so they cannot disagree.

### Tutorial and onboarding sequence

- Sequence contract per taught mechanic, recorded in the ticket:
  prerequisite knowledge, first exposure, safe practice, first real
  test, hint escalation steps, failure recovery, skip/replay
  behaviour, and the point where assistance retires. A displayed
  text panel alone is not proof of teaching.
- Show → do → reinforce: demonstrate in-world (environment/NPC/
  scripted beat), player performs it immediately at low cost, then
  uses it again soon after unprompted. Success check is independent
  performance, recorded in blind playtest (understood / performed /
  failed / skipped / needed escalation).
- Prompt budget: verb-first, bound-input glyph for the current
  device, dismissed by doing the action; if a prompt needs a
  paragraph, redesign the situation instead. First-session pacing
  (time to first input, time to first core verb) is measured in
  playtest, but accessibility options at first boot and story
  opening are not cut to chase a stopwatch.
- Hint escalation is earned by evidence (repeated failure, long
  hesitation, wrong-verb attempts), one step at a time, and retires
  after independent success; never stack prompts or teach during
  high-load combat (existing rule).

### Difficulty options

- Presets are named bundles of the existing granular sliders
  (damage taken/dealt, timing windows, soft-auto-aim strength),
  described in plain language by effect, never by shaming labels;
  changing one slider switches the preset label to Custom.
- Changeable at any time from pause, applied from the next encounter
  boundary (never mid-telegraph), with current-vs-default shown and
  one-tap reset. Assists never lock story, endings, rewards or
  achievements; everything-scales balance is tuned at default and
  assists move the player side, not the world's rules.
- No hidden dynamic difficulty/rubber-banding: mercy after repeated
  failure, if ever used, is an explicit opt-in assist with a visible
  state, not silent stat changes the player cannot learn from.
- Difficulty and accessibility stay distinct menus that can both be
  used; a player needing larger text is not routed into easier
  combat, and vice versa.

### Photo mode (parked contract)

- Freeze simulation and timers, hide HUD by default, camera moves
  only inside authored bounds for the current area (no clipping
  through walls to reveal unstreamed/unfinished space, no seeing
  behind occluders the level design relies on).
- Elyra presentation rules still apply: never mirrored, locked
  colours, no pose that breaks the character. Filters/frames are
  optional overlays; the unfiltered capture is always available,
  watermark off by default.
- Export through the Android share sheet at device resolution;
  storage permission asked only at export, denial loses nothing.
  Photo mode is never required for progression or secrets.

### Replay and ghost (parked contract)

- Two separate things, never conflated: (a) QA replay — versioned
  semantic input tape at the 60 Hz simulation tick plus seed, build
  ID and save snapshot, compared against a declared stable-state
  oracle (first divergent tick reported); presentation (particles,
  shake, audio) is not gameplay truth. (b) Player ghost — sampled
  transform/animation-state track, interpolated, semi-transparent,
  non-colliding, for optional boss/time challenges only if such a
  mode is ever approved; no racing/leaderboard scope by default.
- Tapes carry format version and refuse incompatible builds with a
  message; recording caps (duration/events/size) are declared and
  truncation is flagged, never silent. Replay at two render
  cadences must give the same simulation outcome (120 FPS render /
  60 Hz sim separation proof).
- Recordings stay on-device unless the player explicitly shares;
  no account, telemetry or upload is implied by the feature.

### Mod support (parked contract)

- Tier order, cheapest first: data mods (JSON/config values within
  validated ranges) → asset replacement (textures/audio/icons by
  stable ID) → scripted logic → code patching. Eclipsia's ceiling
  if mods are ever approved is data + asset tiers; script/code tiers
  need their own security ticket and Neonyne's go.
- Every mod ships a manifest: stable ID, version, game-version
  range, dependencies, load order, files touched. Conflicts resolve
  by explicit load order shown to the player, never silent
  last-writer-wins; invalid/out-of-range data is rejected with the
  mod named, base game untouched.
- Sandbox: mods get no network, no arbitrary file access outside
  their folder (Android scoped storage), no code execution in data
  tiers. Saves record the active mod list + versions; loading a
  save without its mods warns and offers a copy, never corrupts
  the original. Disabling all mods must always return a clean,
  supported game — mods are never required for progression.

### Save tamper handling

- Single-player honesty: a checksum/HMAC with a client-side key
  detects corruption and casual edits; it is not anti-cheat and
  must not be sold as one. Purpose is integrity (existing atomic
  write/backup/migration rules) and support diagnosis.
- On integrity failure: quarantine the suspect file (never delete),
  offer backup restore, and say plainly what happened. No
  punishment, no progression wipe, no account flags — there is no
  competitive or monetised surface to protect.
- Bounds validation already specified is the real defence: chapter,
  level, crystal ranks, currencies and flags outside sane ranges
  are refused or clamped by rule with the field named in the log,
  so even a perfectly checksummed impossible save cannot half-apply.
- Modded/edited saves are labelled as such in slot metadata (from
  the mod list above) rather than blocked; support reports include
  build ID, schema version and mod list so tamper vs bug is
  distinguishable.


## SFX registry, audio accessibility, UI motion, uGUI cost (final-gap/top-shortlist/plugin fold 2026-12-26)

Existing rules win (256 PPU for new world-space art; UI uses screen-space scaling, authored frames, no VO, −18 LUFS ±2 /
−1 dBTP, pooled one-shots, UI transitions 120–250 ms interruptible,
cutscene captions, reduced flash/motion). Audio cue classes with
priority/duck/voice cap and a visual equivalent for every cue.

### SFX registry
Every shipped SFX has a registry row (like VFX); unregistered does
not ship. Fields: id, category (player / enemy-creature /
world-object / weather-ambience / UI-system), trigger event +
animation tick, duration, take count, priority tier, spatial/flat,
attenuation range, pitch/volume variance bounds, layer recipe,
caption/indicator pairing, licence/source, status.
- Layers per important sound: contact transient (first ~10–50 ms),
  body (material identity), tail (space/decay), optional sweetener
  (element/crystal signature); small sounds transient+body only.
- Material before element: shard on marble/armour/flesh/water/
  corruption = different body/tail under one crystal transient.
  Corruption sounds own family, never Elyra's white-crystal signature.
- Onset: transient on contact tick, leading silence trimmed so
  perceived onset within ~1 tick of visual; whoosh starts on
  anticipation pose, never early enough to fake a telegraph.
- Frequency ownership: telegraph, player-hurt, cooldown-ready own
  distinct bands/shapes; check worst-case stack (boss+weather+ult+UI)
  for masking; identity survives POCO speaker + mono (sub is
  headphone decoration).

### Priority, voices, attenuation
- Tiers: 1 never culled (player hurt, telegraph, death, denied),
  2 combat contacts, 3 creature/world, 4 ambience events,
  5 decorative (culled first). Tier-1 ducks music/ambience briefly;
  dialogue ducks music more, ambience events pause.
- Voice budget is a registry number from POCO profiling: per-category
  simultaneous cap, steal lowest-priority/oldest, cap identical
  retriggers per tick (multi-hit = one contact + intensity).
- Attenuation per category in world units vs isometric view: full in
  visible fight, silence shortly past screen edge (combat); ambience
  emitters longer/gentler. Pan follows screen position, clamped —
  nothing critical in one ear only. Distance darkens (HF loss before
  volume); occlusion cheap authored state (behind wall/door =
  muffled+quieter), never raycast audio.

### Ambience, footsteps, creature, UI sounds
- Ambience layered: base bed very low, sparse random events (long
  randomised intervals, no immediate repeat), proximity emitters,
  reactive weather/day-night variant; differing loop lengths, seam/
  tail rules from soundtrack. Near-silent bed (Center) is a recorded
  design choice, not missing content.
- Footsteps keyed to surface from tile data (stone/marble/grass/ash/
  shallow water/corruption edge), take pools no immediate repeat,
  below combat contacts; Elyra vs enemy distinct by material, never
  loudness alone.
- Creature sounds follow state machine (idle/alert/telegraph/hurt/
  death per family); telegraph sound unique per attack; alert once
  per aggro, not per repath tick.
- UI family pitch/contour grammar: confirm rises, cancel/back falls,
  error dull blocked knock (never harsh buzz), reward crystal
  signature, navigate quietest tick; same synth recipe. Flat,
  shortest, exempt from combat ducking but capped vs machine-gun
  navigation; hold-repeat throttles. Every UI sound has visual twin;
  no menu state by sound alone.

### Audio accessibility in gameplay
Each registry row declares its non-audio twin at authoring, shipped
with the feature, not retrofitted.
- Critical sounds (telegraph, hurt, off-screen threat, cooldown
  ready, puzzle/door) pair with visual indicator of same information
  and warning time; visual twin later than audio = defect.
- Optional gameplay sound captions for significant non-speech
  ([stone grinding], [distant bell]) with direction off-screen;
  separate critical vs ambient toggles; cutscene caption size/plate
  options; never cover Elyra/telegraphs.
- Mono/stereo toggle, mono downmix phase-checked; sliders minimum
  master/music/SFX/ambience/UI, each previews representative sound.
  Reduced dynamic range ("night") option + sudden-peak softening;
  default mix unchanged, reversible live.
- Haptics mirror tier-1 only (hurt, unblockable telegraph, death),
  semantic patterns + intensity option; never carries direction the
  visual twin lacks. Muted-play test in audit passes: full fight +
  dialogue muted with captions/indicators; unknowable muted = defect
  or recorded exception.

### UI motion specifics (pixel-adapted)
Whole-pixel movement only — no fractional scale tweens (0.97 press
scale rejected: shimmer); press = 1px shift + bevel invert.
- Easing: entrances ease-out, exits ease-in ~20% shorter, on-screen
  moves ease-in-out. No bounce/overshoot everyday; overshoot only
  reward/ult-ready ceremonies, fast-forwardable.
- Origin continuity: panels grow from trigger side, exit back to it;
  Back reverses entrance path (spatial memory = screen stack).
- Stagger ceiling: rows cascade ~20–30 ms apart, total capped
  ~200 ms; long lists fade as one block. Stagger never delays input;
  rows tappable mid-cascade.
- No empty frame: old/new overlap; icon swaps crossfade in place;
  value deltas animate (ghost drain; numbers count at readable rate,
  snap if interrupted). Gamepad focus ring glides, lands exactly;
  touch selection doesn't animate focus.
- Reduced-motion UI variant: movement/stagger/parallax removed,
  fades/instant kept, information never by motion alone. Drag/scroll
  follows pointer untweened while held, settles on release,
  overscroll resists then returns. Menu animation unscaled time.

### uGUI cost: canvas split + list virtualisation
- Split canvases by change frequency: static frames/background,
  semi-dynamic buttons/icons, per-frame HUD (HP/cooldowns); one dirty
  element rebuilds its whole canvas — never per-frame text on static
  canvas. Child-canvas by frequency, `canvas.enabled` over
  SetActive churn, RectMask2D over Mask, LayoutGroup cost counted,
  TMP cost counted, hit padding, Back behaviour per screen stack.
- raycastTarget off every non-interactive graphic; audit in UI proof.
- Long lists (bestiary/inventory/quest log) virtualise (also >30
  rows rule): row-view pool = visible + 2 buffer, recycle on scroll,
  bind by index, content height from data count; rows are pooled
  objects under the pooling reset contract (performance file).
- Text updates only on value change (cache last); cooldown/HP at
  display precision, not every sim tick.
- Mockup→uGUI: element table/anchors/9-slice/±2px diff/aspect
  matrix. Safe-area hierarchy/cutout decor; ≥48dp targets, text sp
  100/200% in capture matrix (design-specs QA), no forced chords,
  haptics+visual, flash/motion reduction, auto-pause. TalkBack gap
  stated honestly, never claimed.
- Rejected: FMOD/Wwise, AI-audio services, paid/unknown-licence SFX
  (CC0/original synth, per-row licence), VO, surround, raycast
  occlusion, web UI springs/CSS as authority, screen-flash audio twin.

### Quest/save/story systems residuals (top-shortlist fold)
- Quest immutable definitions vs runtime stable IDs; typed events/
  dirty queue not polling; closed vocabularies; graph validation
  (cycles/orphans/unreachable); debug inspector; shared-NPC
  arbitration. Story audit lens only: verb/reward, flag read-back,
  environmental delivery; never canon rewrite/branch endings. Reject
  cloud/router/radiant/second dialogue system.
- Save residuals: flush/close temp before rename, sync where
  platform allows, ≥2 generations so fallback is never the file being
  replaced; storage-full/IO failure keeps previous good save, plain
  "couldn't save — storage full?" at next safe moment, retry next
  sanctuary, never crash combat/block quit; slot newest by monotonic
  revision/playtime, not file timestamps (clock untrusted).
