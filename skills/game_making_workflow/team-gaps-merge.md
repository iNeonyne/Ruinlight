# Team skill gaps merge 2026-12-26

Selective gaps only, own wording; sources/licences in `THIRD_PARTY.md`.
Canon, scope, free-only, no-VO, explicit-publish-go rules win over
anything here. Open the section for the team on the ticket; domain
detail stays with its owner skill.

## Art team

- **Colour script per region/chapter** before batching: value and
  saturation arc across zones, emotional job per zone, white-crystal
  accent reserved against it. Biome identity sheet = palette +
  silhouette + material wear, with transition rules between biomes.
- **Modular kit before hero props**: corner/edge/fill/trim counts and
  variant counts set so repetition does not read at phone size; hero
  overrides only after a minimum viable kit works. Squint/focal test
  applies to whole vistas, not only sprites.
- **Set dressing density tiers**: hero interactables high-intent/low
  noise, midground in clusters, background silhouette-only — within
  renderer budget. Cluster method: one story beat → 3–7 props →
  1–2 wear cues → stop; never fill every surface.
- **Weathering is a signal table**, not noise: neglect, conflict,
  former inhabitants, event history each read differently; ordinary
  decay must never look like purple corruption.
- **Architecture reads by silhouette**: roof form = building type,
  floor count visible, door/window breakup variants; interior widths
  specified in tile units.
- **Creature/enemy design is locomotion-first**: movement cycle
  readable in 8 directions before detail; habitat/diet/predator-prey
  role visible in form; family variants share a bone-plan and differ
  in one core idea; threat read at phone size tied to telegraph
  tiers; anatomy implies a voice brief handed to the audio team.
  No collectible/cute/merchandise framing.

## Level team

- **Settlement layout variants before greybox**: 2–3 genuinely
  different overhead options (direct route vs winding/alley route)
  for verdict, each described as a walk — entrance landmark, exit,
  clues at turns, way back, confusing forks.
- Routes derive from terrain, water and arrival direction, not a
  plain road line; landmark visible early, reached late. Building
  function adjacency is specified (what belongs near market, shrine,
  gate) before dressing. Sightline check: landmark occlusion sampled
  along the route in the greybox, not assumed from the plan.

## Audio team

- **Spatial audio**: occlusion (wall/building between source and
  Elyra → lowpass + gain drop + reverb-send lift, hysteresis at
  edges), reverb-zone table by space (field/forest/courtyard/
  sanctuary/cave) as mixer snapshot sends budgeted for mobile,
  voice/pooling caps per distance tier under the priority system.
  No FMOD/Wwise.
- **Foley causality**: sounds trigger from the same gameplay event as
  the visual, scaled by energy/size — never a parallel timer.
- **Layered SFX construction**: attack/body/low-weight/tail layers,
  each re-renderable alone; material/size/force parameter rules so
  crystal, corruption, flesh and stone read consistently across
  makers. Creature calls from syllable banks (no voice acting).
  One-page audition sheet for Neonyne's verdict; agents cannot hear.
- **Score review before render**: harsh intervals, parallel
  fifths/octaves, plan-vs-score misses — each finding gets a change
  or a written decision. Instrument range/attack checked so no note
  is silent or octave-off. Humanisation (timing/loudness drift,
  chord non-simultaneity) capped so loops still join. Deliverable is
  editable notes + stems + project, one-note fixes without full
  re-render.

## Code team

- **Unity Test Framework operating procedure**: EditMode and PlayMode
  in separate test assemblies; EditMode default for pure rules,
  PlayMode only where engine loop/physics/lifecycle is under test.
  Plain tests preferred; coroutine tests wait on conditions with
  timeouts, never fixed sleeps. Category lanes (smoke/save/combat/
  device) selectable in batchmode with NUnit XML output; a lane
  running zero tests is a failure. Expected log errors asserted
  explicitly, never suppressed globally. PlayMode fixtures are
  minimal scenes, not production scenes. Test list derives from
  acceptance criteria; spec coverage (acceptance lines with no test)
  is reported alongside code coverage.
- **Analyzer-enforced rules**: top repeat-offender checklist items
  become Roslyn rules in a committed ruleset so batchmode compile is
  the gate, not reviewer memory. Start narrow (banned patterns with
  no legitimate use = error; judgement calls = warning, suppression
  needs a comment). Each rule lands with a violating sample proving
  it fires; analyzer must match the Roslyn version Unity supports
  or it silently does not load. No paid IDE/MCP dependency.

## QA team

- **Perf regression by capture comparison**: Profile Analyzer
  marker-level delta (median/p95) on the same route for any claimed
  perf fix, captures carrying build/device/refresh/thermal headers.
  Small automated performance tests for hot pure systems (pathing,
  combat tick, streaming) with warmup and repeats; thresholds are
  alarms with headroom, editor numbers labelled, never a substitute
  for the device FPS verdict. Memory claims use snapshot pairs at
  the same route point diffed by category; a category growing across
  cell-eviction cycles names its owner.
- **Accessibility audit method** (specs already exist): audit by
  barrier category — vision, hearing, motor, cognitive,
  photosensitivity — against WCAG 2.2 AA applied to non-web
  software as reference bar; each finding names criterion, screen,
  player-impact severity, concrete fix. Findings verified before
  ticketing. Flash sequences reviewed for rapid luminance flashing
  and the flash-reduction toggle proven to change the effect.
  TalkBack matrix (menu order, labels, dialogue advance, settings)
  or the gap stays explicitly unclaimed. Contrast measured on real
  captures, not palette values. Engineering audit, not a legal
  conformance claim.
- **Android lifecycle matrix** on device at named points (mid-combat,
  mid-dialogue, sanctuary rest, during save, during Addressables
  load): background→resume, force-stop→relaunch, low-memory kill,
  call/notification, audio-device disconnect, low-battery dialog.
  Assert auto-pause, no loss past last safe autosave, timers frozen
  while suspended, no stuck touch, audio focus recovered.
  Config changes (font scale, locale, refresh rate, split-screen)
  reflow UI in safe area without sim-rate change or state loss.
  Reports distinguish crash vs ANR vs OS kill. Cold start measured
  after a kill, not only first install.

## Story team

- **Ink mechanics**: reusable beats (sanctuary rest, vendor greeting)
  are tunnels that return to the caller, never copy-pasted knots;
  hub talk merging choices uses threads with an explicit end marker.
  Multi-state story facts are one ordered list value, not booleans
  that can contradict; knowledge advances by superseding, never
  un-setting. Ink functions are pure queries; state changes go via
  declared external calls or tags, obeying fire-once because Ink may
  evaluate speculatively. Chapter includes behind one entry file;
  knot/stitch names are stable IDs under the never-rename rule.
  Save stores Ink state blob + story-format version; old-save load
  tested against renamed/removed knots with a chapter-checkpoint
  fallback. Mechanics reference only — dialogue authorisation scope
  unchanged.

## Release team

- **Public-repo licence map**: explicit per-directory terms (code vs
  art/audio/story text) with standard licence identifiers; `AND`
  for different artefacts, `OR` only for true recipient choice;
  unlicensed folder = all rights reserved, stated plainly. Audit
  reads real licence texts in vendored folders, buckets fine /
  obligations-due / conflict-or-unknown. Release packet aggregates
  notices for everything inside the APK. CI fails when a new
  dependency arrives without a recorded licence. Relicensing is a
  Neonyne/legal decision; agents prepare inventory and options.
- **Artefact trust for GitHub APKs** (behind explicit-go): SHA-256
  checksum beside the exact frozen APK, release notes naming commit
  and versionCode, per-release component inventory (packages, native
  libs, fonts, third-party assets + versions + licences) stored with
  the release, CI build attestation where available, one-paragraph
  player verification in README. No container signing/registry/
  compliance programme.
- **Content-advisory inventory per chapter** at content lock:
  categories, intensity, shown vs implied, recorded beside rating
  answers so they cannot drift. Public wording spoiler-safe —
  categories only, never who/when/how. Descriptive, never a lever to
  soften locked canon; disagreements go to Neonyne. Re-issued with
  each chapter release in the same release as README notes.

## Improver team

- **Eval calibration**: score outcome + trajectory (loops, redundant
  reads, wrong-skill routing) + must-nots + cost, not output alone.
  Repeated runs for stochastic tasks; one run is not a verdict.
  Every real failure becomes a tagged regression case (input,
  expected, must-nots). Code-check before judge; one binary judge
  per failure mode; critique before verdict; randomised A/B order;
  judge calibrated against Neonyne verdict labels with agreement
  reported before it is trusted; judge prompt versioned; rubric
  never shown to the maker. Perturbation cases: paraphrase,
  ambiguous ask, tool failure, untrusted text in tool output.
- **Cross-session post-mortem**: no trace, no finding — every finding
  quotes an error/correction/artifact; zero findings is valid.
  Same-kind sessions compared side by side, normalised by input
  size; a problem in ≥2 sessions is one finding with count.
  Recurring hand-done work → cheapest artefact that takes it over
  (nothing/rule/template/script/skill/automation). Cause names an
  artefact; "be more careful" rejected; mechanism preferred over
  another rule. Displacement check on new gates. Repeated checker
  blocks indict the upstream brief, not prove the guard works.
- **Premortem** before A-ranked/hard-to-reverse adoption: "It is
  [horizon] later and this failed badly — explain why." Modes
  specific to the commitment; likelihood × impact; top modes get a
  mitigation or early-warning signal in the ticket; ends proceed /
  adjust / don't-do. Skip when no concrete plan or already
  irreversible.
- **Adversarial research**: source-diversity mandates per scout,
  separate counter-evidence pass with its own search, confidence
  labels including contested, independence/quality weighted over
  source count, inspectable claims→sources trail for Challenger.
- **Experiment validity**: no peeking-and-stopping; fixed horizon or
  sequential rule declared up front. Multiplicity demotes post-hoc
  segment finds to hypotheses. Invariant metrics that must not move.
  Winner's curse: report intervals, not win/lose. Non-randomised
  before/after names confounds (regression to mean, playtester
  selection, concurrent changes).
- **Anti-sameness ideation**: diverge in rounds with category quotas,
  a banned-mechanism round, constraint flips; no evaluation while
  diverging. One or two methods routed by situation, never all.
  Novelty/usefulness/feasibility scored separately; blanks over
  invented numbers; keep one wild card. Capture Neonyne's own ideas
  before showing agent ideas.
- **Feedback synthesis**: one atomic observation per nugget traceable
  to quote/session; cluster before labelling; exception pass before
  finalising; synthesis stays draft until owning team/Neonyne
  confirms; themes as player needs, not solutions.
- **Review-health diagnostics**: tickets closed without independent
  checker, checker catch rate, defect escape rate, review turnaround
  p50/p90, formal-vs-actual review gap, knowledge concentration per
  subsystem. Every metric paired with its Goodhart counter; metrics
  diagnose systems, never rank agents.
