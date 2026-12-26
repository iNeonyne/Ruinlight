# Gap-skills selective merge (2026-12-26)

Own wording, gaps only. Sources/licences in THIRD_PARTY.md.
No install/router, no game building from this merge alone.
**No lock-on, parry, stamina, branching story, paid adviser or
live-editor control without Neonyne's explicit approval.**
Existing Eclipsia rules win every conflict.

## Boss encounter (selector + tests)

Most boss rules already existed (tick timeline, telegraph truth,
tokens, phases never shorten learned telegraphs). Added:

- **Move table is authority.** One row per boss move in data,
  timings in 60 Hz ticks, never only in animation clips:
  windup/active/recovery ticks, min/max range band, arc,
  repeat ban + per-move cooldown ticks, phase availability,
  next-legal moves (authored combo = one chain ID or explicit
  repeat-ban exemption), tells per channel with start offsets,
  tracking cutoff / position-snapshot tick. No row, no move.
- **Selector contract.** Eligibility in order: repeat ban →
  range band + arc contains Elyra at commit tick (sim ground
  plane, never screen distance — dimetric Y-compression lies)
  → phase/cooldown/token. Weighted pick among survivors.
  Nothing eligible = reposition or brief idle; never whiff-swing
  for pressure, never start outside arc/range (authored
  arena-wide moves excepted, still telegraphed).
- **Cast-log gate.** Seeded fixture, minutes/N casts across
  range bands: zero triple-repeats, zero starts outside
  range/arc, hurt volume off outside ACTIVE on sim timeline,
  max idle-gap cap outside phase transitions. Log id, start
  tick, active window, rejection reasons.
- **Telegraph-only dodge gate.** Every boss move avoidable
  using only its telegraph, with realistic reaction + touch
  latency delay (not frame-perfect), from worst legal spots:
  arc edge, near wall, mid-recovery of Elyra's combo. Hit
  landing during boss recovery = bug. Punish must be real:
  Elyra lands a hit inside recovery from dodge end position.
- **Debug overlay behind flag** (QA builds only): active hurt
  volumes lit only in ACTIVE, telegraph vs true radius on
  ground plane, selector rejection reasons, cast log.
- **Three-pose gate per boss move:** windup/active/recovery
  key poses approved at POCO size in used facings before
  in-betweens; fix a broken cel/part in place, never
  regenerate the set (identity consistency).
- Same-tick feel: hitstop, sparks, impact sound, poise-crack
  share one sim tick; boss flinches only on poise-break/phase,
  not every hit. Power moves = pooled pixel particles with
  count/motion/colour budgets, never scaled fading cards.

## Combat design (generosity, latency, channels)

- **Asymmetric generosity, bounded:** Elyra's shard arc may
  extend slightly past the smear; her hurtbox is a foot
  ellipse smaller than her sprite. Enemy attack volumes stay
  exactly equal to telegraph — generosity never applies to
  enemy hits. Point-blank always hits (existing).
- **Latency budget, measured on POCO:** touch sample → buffer
  wait (avg half tick) → sim tick → interpolated render →
  display. Target <100 ms press-to-visible excluding
  intentional startup; record the stack, do not guess.
  I-frame start offset (30–50 ms) is tuned from this measure.
- **Visual must not lag data:** attack visual startup within
  ~2 ticks of frame data; no crossfade/blend delaying the
  read past the active tick. Pose-to-pose pixel rules stand.
- **Telegraph channel stagger:** stance earliest, then shape,
  then sound/edge pulse, offsets in ticks in attack data;
  same silhouette = same timing always. Fake-out/delayed
  variant needs a visibly distinct tell, never variable delay
  on an identical read.
- **Punish math per attack:** recovery ≥ Elyra fastest punish
  startup + step-in travel, checked in ticks per move.
  Per-attack-ID hit attribution in playtests: high first-time
  hit rate = telegraph too subtle, fix read before numbers.
  Dash dodge-success rate is a tuning metric, not a promise.
- **State-exit audit:** interrupt/death/pool-reuse guarantees
  hit volume off, i-frames ended, tokens returned.
- Rejected: lock-on, parry, stamina, Souls poise/posture
  (cracks rule stands), coyote/jump (no jump), style/juggle,
  block frame advantage, variable i-frames, buffers >180 ms,
  sub-fairness telegraph tiers, long hitstop ranges, regex
  validation gates, source authority clauses.

## App playtesting (Android/POCO method)

Method only; source is a development candidate, not proven
autonomous QA. **Adviser hard-excluded:** never install its
SDK, set a key, or run it; no telemetry, no vendored scripts.

- **App profile before input:** exact APK version/hash,
  package, landscape viewport, safe-area/punch-hole, UI scale,
  mirror setting, starting checkpoint, reset method, allowed
  actions, stop boundaries. Calibration is bound to that
  build/viewport/settings set; HUD/mirror change invalidates it.
- **One uncertainty at a time:** question + expected visible
  result stated before acting, one input dimension changed,
  expected vs actual recorded, known state restored.
- **ADB discipline:** one explicitly targeted device (serial
  private), finite batches with completion markers, stderr
  kept. Missing marker = unknown partial effect: inspect,
  never replay the whole sequence. Never leave touch held
  while reasoning; uncertain release = stop and recover.
  No root/injectors/security relaxation/device switching.
  Unexpected consent/permission/purchase/update prompt = stop.
- **Capture truth:** binary-safe PNG separate from control
  shell, dimensions verified, full original kept. Crops record
  rectangle+scale; crop never proves no off-crop modal —
  return to full frame after transitions/surprises.
  Recording finite segments, gaps disclosed, kept separate
  from FPS/thermal runs (capture perturbs frame times).
- **Player-path bot (later approved ticket):** drives real
  input layer only — buttons, stick, dialogue choices. Never
  sets variables/grants/skips. Cannot pass = classify game
  finding vs bot-rule gap. Every modal needs exit rule +
  named stall reason. Led route labelled led, not discovered;
  route success ≠ player would find the way.
- **Checkpoints:** named saves outside project (fresh, before
  Dawnbrand, before remnant, after sanctuary), labelled by
  flags, never deleted; restore moves live save aside; only
  checkpoint after clean run. Coverage list: interactables
  used / never used / unreachable and why; known-error list
  so old errors neither fail every run nor hide new ones.
- **Stall taxonomy:** menu no rule = bot gap; objective names
  disabled/nonexistent thing = likely game/text finding;
  no route = blocked-by-design vs navigation gap; circling =
  nothing new; error after bot use = could a player do that?
- **Feedback separation:** reproducible bugs, usability
  observations, disengagement hypotheses, creative ideas —
  never blended. Agent play is not engagement evidence and
  never replaces Neonyne/real-player judgement. Multitouch
  (stick hold + dash/skill), latency feel, haptics, audio,
  fun remain human POCO gates; ADB cannot prove them.
- Session evidence private, never in public repo.

## Unity play harness (probe / situations / journeys)

Structure as ideas, Eclipsia implementation own code/wording.
**Rejected:** live-Editor eval/control surface, install
routes, probe shipping in release player, courier/2D-physics
templates, soak before deterministic input exists.

- **Probe:** read-only schema-versioned JSON snapshot from
  live state — sim tick, render frame, timeScale, hitstop,
  game state, room/wave/alive, hero foot pos/velocity/HP/
  combo, cooldown ticks, shards/repair/ult, sanctuary,
  dialogue, boss state, ready{}/allReady. Probe never writes.
  QA/debug activation only, absent/disabled in release with
  automated release check; no eval/command surface.
- **Sample per sim tick**, not render frame: one timeline
  line per FixedUpdate, paused/hitstop ticks counted, assert
  sample count + tick contiguity first. Render/unscaled time
  in line only to diagnose freezes.
- **Situations registry:** named moments (title, hub-
  sanctuary, awakening-dialogue, dawnbrand-relic, wave1,
  remnant-telegraph, remnant-arena, boss-room, presentation)
  entered through real transitions under QA isolation, each
  declaring readiness predicates polled per tick; timeout
  names missing members. Empty readiness = not ready.
  Replaces fixed sleeps incrementally, one journey at a time.
- **Journeys:** tick-scripted InputFrame sequences through
  the real input funnel, asserting transitions/bounds, not
  exact values: no enemies before Dawnbrand, hero never in
  blocker/outside bounds, HP in range, cooldowns ≥0 and
  decreasing, alive matches spawned, timeScale restored
  within N ticks after hitstop/dialogue, camera in bounds.
  timeline.jsonl + violations summary in fresh run dir;
  exit code from violations; required-but-skipped = fail.
- **Split gates:** logic journeys truly headless (no
  end-of-frame/capture waits); screenshot pass windowed,
  files verified existent/non-trivial before PASS is logged.
  Hardcoded PASS lines prove nothing.
- Priority when building resumes: probe + readiness helper
  on one journey → situation registry → timeline/invariants
  → screenshot/logic split → seeded soak last.

## Narrative design (dialogue craft, fixed story)

Craft only. **Rejected:** persona, branching choices/
consequences, emergent/systemic narrative, reputation/
relationship values, Yarn/Twine, onboarding, branch metrics.
Fixed authored story + Ink + placeholder-demo exception stand.

- **Voice sheet per speaking character** (template fields):
  vocabulary/register, sentence rhythm, direct-vs-evasive
  default, topics avoided, restrained habits, 3 approved
  reference lines, 3 never-say lines with reasons. Tiered:
  full for Elyra/Nia/Maren/Selene/Corvin/gods, short for
  regional cast, none for bark-only. **Versioned by arc
  phase** — Elyra cold→expressive, Maren pre/post cost;
  frozen voice would fight the arc. Nia's sheet is what makes
  entity mimicry writable as wrong; Maren's guilt lives in
  topics-avoided + evasive default.
- **Relationship voice matrix:** register per pairing
  (Elyra→Nia vs →Maren vs Selene vs Corvin; each god's own
  stance in speech, never inferred from philosophy label).
- **Dramatic function per scene/node:** reveal / relationship
  / pressure / consequence / teach-diegetically / plant-hint /
  ordinary-life attachment / grief / world-state ack. No
  function = cut or merge. Review: function → voice → brevity.
- **Reveal-level field** on every reveal: hint / suspect /
  confirm + earliest permitted beat, across dialogue, barks,
  item/bestiary text, props, Ink tags/IDs. Deep-tier lore
  never holds sole early confirmation; findable early =
  hint-only or story-gated. Hard bans in never-say fields:
  no respawn reference, Maren never certain early, Seraphine
  never open, entity limits, mimicry never true return.
- **Anti-exposition tests:** would a person say this? No
  explaining known facts for the player. Tutorials motivated
  by character need, not UI voice. Maren suspects, never
  lectures suspicion into certainty.
- **Lore tiers named:** surface (critical path) / engaged
  (NPCs, notes, optional) / deep (hidden, inference) —
  placement rule, optional never gates/branches (existing).
- **Environmental brief per place:** what happened / player
  infers / **must stay mysterious** / props-light-sound /
  tier. Cross-ref level_design for layout, do not duplicate.
- **Beat alignment check:** major beat → mechanical/world
  consequence → player feeling. Quiet meal/grief beats are
  deliberately consequence-free and exempt.
- **Probes:** blind voice test (speaker from unattributed
  lines), critical-path comprehension without optional lore,
  environmental-inference check, dialogue read audio-off.
  No borrowed percentage targets without real sample.
- Reference lines must be approved final text or marked
  draft; Chapter 1 draft lines never silently become voice
  exemplars. TEMP demo lines still compile, keep IDs, stay
  labelled/out of localisation, pass mystery/respawn scan.
