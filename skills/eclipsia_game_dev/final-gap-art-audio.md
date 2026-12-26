# Final gap merge — art/audio (2026-12-26, domain B audit)

Own wording, gaps only. Existing Eclipsia rules win every conflict
(48 PPU, authored frames, no VO, −18 LUFS ±2 / −1 dBTP, pooled
one-shots, UI transitions 120–250 ms interruptible, captions in
cutscenes, reduced flash/motion variants, building held).
No install, no scripts, no router, no paid/AI audio services.

Sources checked 2026-12-26 (parent: record in THIRD_PARTY.md):
- lx-wnk `ui-motion` (SkillMD, MIT stated on listing, commit
  34e14fad90): easing/stagger/exit/reduced-motion heuristics —
  adapted, its numbers treated as starting points, not standards.
- dominicbytes `game-accessibility` (SkillMD, MIT stated on
  listing, commit e8dfa84aeb; scripts flagged CAUTION — none run
  or copied): signal-routed options, ship hooks with the feature.
- majiayu000 `sound-effects-design-patterns` and michaelschecht
  `audio-design-2` (SkillMD; licence unnamed on listing —
  **unverified, generic ideas only**, no text): SFX layering,
  categories, priority/ambience structure.
- Game Accessibility Guidelines, intermediate page (facts only):
  mono/stereo toggle, audio information replicated in
  text/visuals, captions for significant background sounds.

## SFX registry (the missing deep layer)

Sound synthesis today is three bullets; soundtrack rules cover
music. Every shipped SFX gets a registry row, like VFX effects —
a sound not in the registry does not ship:

- Fields: id, category (player / enemy-creature / world-object /
  weather-ambience / UI-system), trigger event + animation tick,
  duration, take count, priority tier (below), spatial or flat,
  attenuation range, pitch/volume variance bounds, layer recipe,
  caption/indicator pairing (below), licence/source, status.
- Layer recipe per important sound: contact transient (timing,
  first ~10–50 ms), body (material identity), tail (space/decay),
  optional sweetener (element/crystal signature). Small sounds
  (UI tick, footstep) may be transient+body only — layer count
  follows importance, not habit.
- Material before element: a shard striking marble, armour,
  flesh, water and corruption pool are different body/tail
  recipes under one crystal transient, so the ear learns
  *what was hit*, not only *who attacked*. Corruption sounds
  stay in their own family, never Elyra's white-crystal identity
  signature (visual rule, audio twin).
- Onset discipline: main transient lands on the contact tick
  (existing same-tick feel rule); trim leading silence so
  perceived onset is within ~1 tick of the visual contact.
  Whoosh/anticipation sounds start on the anticipation pose,
  never early enough to fake a telegraph.
- Frequency ownership extends the soundtrack rule: telegraph,
  player-hurt and cooldown-ready own distinct bands/shapes;
  check the worst-case stack (boss + weather + ult + UI) for
  masking, not sounds solo. Sub/low weight is headphone
  decoration; identity must survive POCO speaker + mono.

## Priority, voices, attenuation

- Priority tiers: 1 never culled (player hurt, telegraph,
  death, denied-action), 2 combat contacts, 3 creature/world
  events, 4 ambience events, 5 decorative detail (culled first).
  Ducking follows tiers: tier-1 ducks music/ambience briefly;
  dialogue ducks music more, ambience events pause (existing
  cutscene ducking generalises to gameplay dialogue).
- Voice budget is a number in the registry, set from POCO
  profiling, not a platform table: cap simultaneous voices per
  category, steal lowest-priority/oldest first, cap identical
  retriggers per tick (multi-hit collapses to one contact +
  intensity, matching damage-number stagger).
- Attenuation authored per category in world units against the
  isometric view: full volume inside the visible fight, falloff
  to silence shortly past screen edge for combat; ambience
  emitters (water, shrine, forge) fade over a longer, gentler
  range. Pan follows screen position, clamped so nothing
  critical lives only in one ear (mono rule below).
- Distance also darkens: far sounds lose high frequencies
  before they lose all volume, so off-screen events read as
  *far*, not merely quiet. Occlusion is a cheap authored state
  (behind wall/door = muffled + quieter), never raycast audio.

## Ambience and footsteps

- Ambience is layered, not one loop: base bed (wind/room tone,
  very low), sparse random events (drip, creak, distant bell —
  long randomised intervals, no immediate repeat), proximity
  emitters, and a reactive variant per weather/day-night state
  (existing atmosphere states drive crossfades). Layers use
  different loop lengths so the combination does not audibly
  repeat; seam/tail rules from soundtrack apply to beds.
- Silence stays a valid ambience state (Center rule); a region
  whose bed is near-silent is a design choice recorded in the
  registry, not missing content.
- Footsteps keyed to surface from tile data (stone, marble,
  grass, ash, shallow water, corruption edge), take pools with
  no immediate repeat (existing variation rule), volume below
  combat contacts, Elyra's steps distinct from enemy steps by
  material (armour-cloth vs creature), never by loudness alone.
- Creature sounds follow the state machine: idle / alert /
  attack-telegraph / hurt / death per enemy family, telegraph
  sound unique per attack (existing VFX shape+sound pair),
  alert sound fires once per aggro, not per repath tick.

## UI sound family

- One related family (existing rule) with a pitch/contour
  grammar: confirm rises, cancel/back falls, error is a dull
  blocked knock (never a harsh buzz), reward is the crystal
  signature, navigate is the quietest tick. Same synth recipe,
  varied contour — recognisable as one instrument.
- UI sounds are flat (non-spatial), shortest in the game,
  exempt from combat ducking but capped so rapid navigation
  cannot machine-gun; hold-to-repeat navigation throttles.
- Every UI sound has a visual twin already (focus move, press
  bevel, toast); no menu state is announced by sound alone.

## Audio accessibility in gameplay (not only cutscenes)

Cutscene captions exist; gameplay is the gap. Signal-routed:
each registry row declares its non-audio twin at authoring time,
shipped with the feature, not retrofitted.

- Critical sounds (telegraph, player hurt, off-screen threat,
  cooldown ready, puzzle/door state) each pair with a visual
  indicator carrying the same information and warning time:
  telegraph shape, directional edge indicator, icon pop.
  If hearing players get the warning earlier, the visual twin
  is late — that is a defect.
- Optional sound captions in gameplay for significant
  non-speech sounds not already shown ([stone grinding],
  [distant bell]) with direction for off-screen sources;
  separate toggles for critical vs ambient captions so the
  screen is not flooded. Same size/plate options as cutscene
  captions; captions never cover Elyra or telegraphs.
- Mono/stereo toggle: mono downmix checked for phase
  cancellation; no critical cue encoded only left or right.
  Independent sliders at minimum: master, music, SFX,
  ambience, UI (perceptual mapping already held); each slider
  previews with a representative sound.
- Reduced dynamic range ("night") option: compresses the gap
  between quiet cues and loud impacts without removing
  information; sudden-peak softening for startle-sensitive
  players. Default mix unchanged; option is reversible live.
- Haptics mirror tier-1 events only (hurt, telegraph of
  unblockable, death), semantic patterns, intensity option
  (existing rule) — never a substitute that carries direction
  the visual twin does not.
- Muted-play test joins the audit passes: a full fight and a
  dialogue scene playable muted with captions/indicators on;
  anything unknowable muted is listed as a defect or an
  accepted, recorded exception.

## UI motion specifics (pixel-adapted)

Transitions 120–250 ms interruptible already held; these are
the missing mechanics. Pixel UI moves in whole pixels — no
fractional scale tweens (0.97 press scale rejected: shimmer);
press feedback stays the 1px shift + bevel invert.

- Easing grammar: entrances ease-out (fast start, settle),
  exits ease-in and ~20% shorter than their entrance,
  on-screen moves (focus, tab indicator) ease-in-out.
  No bounce/overshoot on everyday UI; overshoot reserved for
  reward/ult-ready ceremonies, fast-forwardable (existing).
- Origin continuity: panels/popovers grow from their trigger
  side (skill button → skill sheet, portrait → character
  sheet) and exit back to it; Back reverses the entrance path,
  so spatial memory matches the screen stack.
- Stagger with a ceiling: list rows cascade ~20–30 ms apart,
  details settle after their container, but total cascade is
  capped (~200 ms) — long lists fade as one block rather than
  making the player wait for row twelve. Stagger never delays
  input; rows are tappable mid-cascade.
- No empty frame: old and new states overlap (crossfade or
  slide-over); icon swaps crossfade in place; value changes
  (HP, crystals, cooldown) animate the delta — ghost drain
  already held for bars, number ticks count toward the new
  value at a readable rate and snap if interrupted.
- Focus motion: gamepad focus ring glides between neighbours
  (short, ease-out) instead of teleporting, but lands exactly
  on the target rect; touch selection does not animate focus.
- Reduced-motion variant for UI itself: movement/stagger/
  parallax removed, opacity fades or instant swaps kept,
  information never carried by motion alone (existing
  reduced-motion settings extend from world/VFX to menus).
- Drag/scroll follows the pointer directly with no tween while
  held; release settles with easing; overscroll resists then
  returns. Menu animation runs on unscaled time (existing).

## Rejected

- FMOD/Wwise adoption, AI-audio generation services, paid SFX
  packs, unknown-licence recordings (CC0/original synth only,
  recorded per registry row), voice acting, surround/5.1
  mixes, raycast occlusion, web UI libraries/springs/CSS
  values as authority, fractional-scale pixel UI, screen-flash
  as an audio twin (flash rules win), menu narration claimed
  before POCO proof (existing honest gap stands).
