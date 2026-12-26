# Cutscene deep merge (2026-12-26)

Own wording, gaps only beyond `atmosphere-input-audio-merge.md` (control-loss
ladder, shot list, 180-degree line, skip end-state, spline camera already
there — not repeated). Existing rules win: isometric pixel sprites, no 3D
models in game, Built-in RP, 120 FPS render / 60 Hz sim, text-only dialogue,
**no voice acting; Chapter 1 dialogue authorised, later chapters no dialogue drafting until Neonyne resumes it**. Scenes are staged from the 12-chapter outline beats, not new lines.

## Engine route: Timeline/Cinemachine decision gate
- Cinemachine 3.1.8 is already in the project; Timeline
  (`com.unity.timeline`) is **not** in `Packages/manifest.json`. Adding it is
  a free official package but still needs its own ticket + Neonyne go, like
  every package. Until then, do not write Timeline-dependent plans as fact.
- Choose per scene complexity, not by fashion:
  - **Code sequencer** (coroutine/state list in C#): short boss reveals,
    unlock stingers, sanctuary beats — few actors, code-owned state.
  - **Timeline + Cinemachine** (if approved): long multi-actor scenes where
    scrubbing/retiming in editor beats code edits; shot clips cut when
    adjacent, blend when overlapped; Timeline overrides Brain priority and
    hands control back to highest-priority gameplay camera on finish.
  - Never both driving the same actor/camera in one scene.
- Timeline authoring rules if adopted: Play On Awake off for triggered
  scenes, Wrap Mode None (stopped event fires), one PlayableDirector per
  scene instance with bindings checked at load (missing binding = fail loud
  in QA, never silent frozen actor), track offsets = scene offsets so actors
  start where gameplay left them, Activation track post-playback state set
  explicitly per track (Active/Inactive/Revert), no scene-object references
  baked into the shared Timeline asset (bindings live on the instance).
- Signals are the bridge to gameplay (flags, spawns, quest steps): named
  Signal assets, one receiver, handlers idempotent. State-changing signals
  get Retroactive on (fire even if skipped past) + Emit Once; cosmetic
  signals (dust, sting) Retroactive off so skip does not replay noise.
- Verify package/API claims against installed versions (Unity 6000.3,
  Cinemachine 3.x namespace `Unity.Cinemachine`, `CinemachineCamera` not
  VirtualCamera) before writing code; 2.x examples are traps.

## In-engine staging / blocking
- Block before covering: mark floor positions (entrances, exits, playable
  destination, interaction axis, prop/contact targets) in the greybox with
  named blocking marks; actors path/walk to marks on the real collision
  layer, never teleport except behind a cut/fade.
- Each beat = change of intention or information, not an obligatory cut.
  Minimum useful coverage first: one relationship-readable shared isometric
  view; add reverse/detail/reaction only when it carries information the
  shared view cannot. Every shot answers "look here, because…".
- Isometric staging specifics: stage along the two ground axes so depth
  reads; keep faces/acting hands/props clear of foreground occluders and
  letterbox/caption zones; check foot-Y sorting at every mark (actor behind
  column vs in front is a staging choice, not an accident); contact shadows
  stay on so actors never float during moves.
- Continuity check across cuts: screen direction, facing (16-dir idle /
  8-dir move sets), prop/contact state, landmark position, who knows what.
  Elyra is never mirrored for a reverse angle — re-stage instead.
- Previs cheap first: thumbnail panels or greybox animatic (existing
  greybox + scale figures) timed to the beat list; a fresh viewer/agent
  retells what changed before any final art/animation is spent. Compare
  disputed coverage as two animatics, one variable changed.

## Dialogue blocking (no drafting)
- Scenes are blocked against outline beats + placeholder line slots with
  stable line IDs (existing Ink rule); timing uses slot duration estimates
  (chars/sec reading speed), so real lines later drop in without re-staging.
- Speaker/listener blocking: who is framed, who reacts, where the unsaid
  sentence sits (existing lore rule) — reaction shot/hold on the listener
  often carries more than cutting to the speaker. Cut/hold by information:
  what the incoming view adds vs what the outgoing view would lose.
- Advance model: player-advance text by default (no auto-scroll forcing
  reading speed); typewriter effect skippable to full line on tap, second
  tap advances; auto-advance only as an accessibility option with speed
  setting. Combat tap must not bleed into first advance (short input lock
  on scene start, existing death-screen pattern).
- Off-screen speaker: name tag + direction indicator, never colour alone.

## Sprite acting
- Acting channels are body-only: facing, distance, weight shift, head/torso
  direction, prop task, shard behaviour (Elyra's crystals as emotion tell),
  portrait/expression swap. Do not promise facial/finger performance the
  48x72 sprite cannot show; close emotion goes to portrait, staging carries
  the rest.
- Per character: stimulus -> interpretation -> choice -> visible action,
  including what is deliberately concealed; listener reaction is authored,
  not idle-loop filler. Idle/breathing loops desync per actor so a group
  never pulses in unison.
- Reuse gameplay animation sets first (idle/walk/dash/hurt); scene-only
  poses are new assets needing the cast-consistency + white/dark/battlefield
  gates. Hold poses readable at phone size; test at native size, not zoomed.

## Skip, pause, interruption (deep)
- Hold-to-skip with progress ring (tap = advance text only); skip available
  from first frame, including first viewing. Skip = seek to end + evaluate
  final state, never raw Stop mid-pose: actors at exit marks, doors/props
  final, retroactive state signals fired once, camera/HUD/input/grade/audio
  restored via the one restore path (existing rule).
- Pause anywhere including cutscenes (existing): freezes sim, Timeline/
  sequencer clock, audio ducking state; resume continues, never restarts.
  Backgrounding/call auto-pauses; on return, scene state intact, no
  double-fired signals.
- Death/fail cannot interrupt a scene unless designed; if it can, restore
  path runs and scene re-entry point is defined (replay whole scene or
  resume at beat), never half-state.
- Seen-scene handling: replayable from pause/journal where story allows;
  repeat viewing may offer faster skip, never forced rewatch after death.

## Letterbox and framing
- Letterbox is a signal, not decoration: bars only when control is fully
  taken, animate in/out with the control change, HUD fades with them.
  Decide per game once (bars vs full-screen), not per scene whim.
- Bars never cover captions/dialogue box, safe-area/punch-hole respected,
  acting extrema (halo, shards, weapon arcs) composed inside the safe
  frame; check at POCO aspect + taller/shorter aspects, pixel sampling
  stays point-filtered (no bar-edge blur).
- Reduced-motion option: bars snap instead of slide, camera moves shorten/
  cut, shake off (existing shake setting applies in scenes too).

## Camera (isometric cutscene specifics)
- Shot cameras are CinemachineCameras at fixed isometric angle: vary
  distance/position/target, never orbit/roll/FOV tricks that break the
  dimetric read or pixel scale. Zoom = orthographic size change in steps
  that keep PPU readability; test sprite shimmer at each size.
- Priority bands: gameplay follow lowest, scene shots above; Timeline shot
  clips or sequencer priority swaps, one owner only. Blend times authored
  per cut (hard cut for shock/reveal, eased blend for travel), return blend
  to gameplay tested from every entry position (existing rule).
- Look-at targets are marks/actors with offset, not raw transforms that
  drift; framing keeps speaker + listener relationship readable before
  detail. Foreground occluders fade when they hide an actor >0.5s
  (existing rule) — check at shot extremes, not just centre.

## Audio sync
- One clock owns the scene: sequencer/Timeline time drives text slots,
  stingers, ducking; music crossfades on bar lines into scene stem, back
  on exit (existing adaptive rules). No independent timers that drift.
- Sync points authored as markers (impact, reveal, unlock) with audio
  placed to the marker, not eyeballed; footstep/prop sounds on animation
  events at marks. Silence is a valid beat (Center rule).
- Skip/pause: audio seeks/stops with the scene, ducking restored, no
  orphaned stinger tail over gameplay. Loudness/limiter rules unchanged.

## Captions / accessibility
- Text is the dialogue (no VO), so captions cover non-speech audio:
  important sounds not already shown visually get bracketed captions
  ([distant bell], [stone grinding]) with direction when off-screen.
  Speaker identified by name tag each change; colour never alone.
- Caption/dialogue options: size up to 200%, solid background plate
  option, mixed case, sans-serif option, max two lines, on by default,
  changeable before first scene and mid-scene from pause. Contrast measured
  against the plate, not the scene.
- Flash/shake/reduced-motion settings apply in scenes; no story information
  carried only by audio, only by colour, or only by a timed prompt.
  Sign-language/FMV caption machinery rejected: no VO/FMV in scope.

## QA fixtures
- Per scene: play full / skip at 0s, mid, last beat / pause-resume /
  background-resume / replay — assert identical end state (flags, positions,
  items, camera, HUD, audio) every path; signal fire-count exactly once
  for state signals.
- Missing-binding, actor blocked from mark, occluder covering actor,
  caption overflow at 200% + longest localisation string, letterbox at
  aspect extremes: named failing fixtures before polish.
- Fresh-viewer retell test from animatic and from finished scene: viewer
  states what changed and who wants what; confusion = re-block, not
  more dialogue.
