# Blind playtest selective merge (2026-12-26, gaps only)

Black-box tester method. App-playtesting discipline, playtest
probes, playtester role and Gate 1A checklist already held
elsewhere are not repeated. While building is stopped, none of
this runs — no builds, installs, device or emulator blind tests;
first usable on an approved build after the user resumes. An
emulator run is never a POCO verdict.

- Black-box fresh tester: a fresh agent — never coordinator,
  implementer, reviewer, or a fork of a context that knows the
  design. Brief carries only scope, time cap, device/output
  location and these rules: no area names, solutions, dialogue
  or known-bug list. Tester must not read repo code, docs,
  canon, memory, saves, logs or probe/internal state, use
  bots/journeys/debug flags, or ask how to get past anything;
  its own screenshots + touch input + output folder are its
  whole world. It fixes nothing. Caveat: a fresh subagent still
  receives injected standing context, so label runs
  "screen-blind, canon-aware" unless that can be suppressed —
  never claim a truly naive player.
- Diary during play: one line per decision, not per touch —
  clock time, screen number, what is seen, what the tester
  thinks it should do, what it did, what happened. Tag moments
  lost / did-not-understand / misled (looked like one thing, was
  another) / frustrated / liked / possible-bug; time each
  objective from understood to finished, with attempt count.
- Stuck/quit protocol: behave like a player first — explore,
  test controls, backtrack, re-read the screen. After ~10 min
  on one objective record "would quit here" with last screen,
  try ~5 more minutes, only then end that stretch; never end a
  run early from boredom or first confusion. Coordinator may
  scale numbers to the slice but sets them before the run.
- Real-time handling under screenshot latency: think only while
  safe — player-available pause, sanctuary/safe pocket, or
  before entering danger; never debug-freeze/timeScale tricks,
  never reason with a touch held. Decide, act in one planned
  burst (stick-drag + dash + skill), capture and actually look
  before the next burst; pre-plan reflex sequences for repeated
  fights. Deaths caused purely by capture/input round-trip are
  tagged tester-latency and excluded from friction and balance
  evidence; ambiguous "hits did nothing" claims are settled by
  a deterministic journey/probe before any tuning.
- Arsenal + lessons logs: running list of every control/skill/
  item/heal the screen revealed and what each did when tried,
  plus one entry per death/failure — what killed it, whether/
  how it fought back, one concrete change for next attempt;
  re-read before retrying, never repeat a plan that failed
  twice. Dying without fighting back is tester failure, unless
  the screen offered no readable way to fight — itself a
  did-not-understand finding.
- Tester lifecycle: same tester within one gate/area round (it
  remembers only what it saw); after a round of UX fixes a
  brand-new tester starts from the first screen, because a
  tester who knows the old build misses new confusion. Method/
  tooling change mid-run splits the report before/after —
  earlier data is biased.
- Friction prioritisation + report shape: high (would make a
  player quit), medium (stuck >2 min), low (annoyance), each
  with reference screen and the tester's own diary wording.
  Report: how far it got, total time, deaths split game
  blockers vs tester latency, objectives table as the player
  understood them, what worked (protect liked moments), per
  attempt whether the game taught the solution or it was trial
  and error. Coordinator cross-checks against design/code only
  after delivery and routes items to owning tickets.
- Preflight validity (coordinator, before tester starts):
  fresh-install first boot checked first (black screen, raw
  localisation keys — agreed placeholder dialogue excepted and
  pre-declared), dedicated test save/device profile, never the
  user's save. If host/device load makes captures crawl or ANRs
  appear, deaths in that state don't measure the game — stop,
  keep diary/arsenal/lessons, resume from checkpoint save. Scope
  and time/token budget set up front; screenshot-loop runs are
  expensive.
- Reject: game-factory suite/router, all gf-* dependencies,
  Godot/GUT/bot/capture-script specifics, emulator flags,
  model/quota specifics, copying the upstream playtest kit.
