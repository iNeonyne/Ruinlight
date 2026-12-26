# Encounters / bosses / dungeons / balance (2026-12-26 selective merge)

**Contents**

- Encounters as decisions
- Bosses: design from the player's answer
- Slice structure (Phase 1A ladder)
- Procedural dungeons (handcrafted rooms)
- TTK and encounter budgets
- Progression curves and costs
- Balance Review selective merge (2026-12-26, gaps only)
- Combat gaps selective merge (2026-12-26, gaps only)
- Balance loops / economy / perceived difficulty (2026-12-26 selective merge)
- Hit feel / combo / boss telegraph / skill design gaps (2026-12-26)

Own wording, gaps only. Sources/licences: THIRD_PARTY.md. Existing
rules win: 60 Hz sim/120 FPS render, ≤6 live enemies, ≤3 telegraphs,
dash + soft auto-aim, 3 skills + ultimate fixed elements, no gear/
rarity/gacha/auto-battle/lock-on/parry, everything scales, greybox
first, handcrafted dungeon rooms, rare variants ~5% deeper-dungeon
only, unique materials never a progression gate.

## Encounters as decisions

- Encounter card before composition: objective, usable space, enemy
  roles, spawn timing, hazards, Elyra's expected resources (HP, dash,
  cooldowns, ult charge), exits, failure recovery, reward. Greybox
  tuning adds one pressure source at a time so a spike has a cause.
- Role = distinct answer: every archetype in the live pool forces a
  different response (reposition, dash through, break line-of-sight,
  interrupt/prioritise, spend a skill) mapped to Elyra's fixed kit.
  Two enemies demanding the same answer are redundancy, not variety.
- Spawn fairness: no damage originating off-camera; spawns enter via
  visible edges or with a spawn tell, staggered so arrival timing
  never breaches the 3-telegraph cap.
- Deterministic fixtures: debug starts for low HP, ult empty/full,
  skills on cooldown, each wave, each boss phase, victory, and
  death→sanctuary retry. Tune from logged decisions (dash direction,
  skill spent, damage source), not clear time alone.
- Idempotent rewards: crystal/XP payout keyed to stable encounter/
  spawn ID, committed atomically with the cleared flag; death-retry,
  cell unload/reload and save-reload never duplicate or lose it.

## Bosses: design from the player's answer

- Before a move list, one sentence: what Elyra sees, how she answers
  (dash lane, break LoS, punish exposed side), what she gains. No
  sentence, not ready to build. It dictates arena size, readability,
  combat clock.
- Size arena from projected reach drawn on greybox floor: body + full
  reach + two escape routes + punish approach. Check every entrance
  and near wall at real iso zoom; limb/socket and safe lane both in
  frame; foreground never occludes telegraphs.
- Phase change queues at a decision boundary: crossing an HP
  threshold mid-attack never cancels/alters the committed attack
  (extends never-shorten-telegraph). Phase 2 changes the answer, not
  the numbers: familiar tell, altered response (delayed second
  strike, lingering hazard at aim-lock point, multi-socket volley);
  punish window survives; escorts count inside 6/3 caps.
- Strike resolves once, swept per 60 Hz tick: strike ID consumed by
  first valid overlap, including dash i-frame pass-through (no
  lingering hitbox after i-frames). Cover clips reach: trace at
  strike height; blocked lane shortens hit volume AND telegraph/VFX
  to the obstruction. Outcomes distinct: clean hit / dash-consumed /
  wall-stopped. Visual generated from sim result, never reverse;
  sprite/VFX follow sim socket. Cast log gains socket + clipped
  reach; debug-draw strike volume vs sprite tip, freeze on mismatch.
- Multi-socket bosses: each socket own release offset from common
  origin (no chained delays), own cover check, identity by boss-local
  side not screen side; one blocked socket never delays others.
- Anti-camp rear answer gated by facing dot + range, without rotating
  boss to face Elyra; flanking stays valuable, exploit closes.
- Death/unload hygiene: defeat ID + payout persist together; hazards
  retire by owner on death/stagger/cell unload; linger visual only
  after attacks/targeting disabled. Revisit-after-reload is a test.
- Replay regression matrix: same recorded input under opposite camera
  approach, render stall, wall closing during release, late entry,
  interrupted recovery; compare lock/contact/withdrawal ticks (ticks
  move = sim, sprite drift = presentation). Readability sound-off +
  reduced motion at POCO size.

## Slice structure (Phase 1A ladder)

Gate order, no second system before previous proof + automated
coverage + stable save/load: movement/camera/collision/soft-aim/
pause-restart → one combat verb (contact, recovery, death) → one
telegraphed enemy → one atomic progression reward → one zone/cell
transition. Authored content vs runtime state separate; timing/
damage/cooldown values in one central source, no duplicate combat
clocks in animation/VFX/UI. Atomic idempotent transactions for
crystal unlock, level-up, sanctuary activation, boss defeat, tested
via fixtures (interrupt mid-unlock, old save, reset mid-boss).
Record authoritative baseline before integrating; report pre-existing
failures separately. Release checks named: fresh start, saved
continuation, loss/retry, one complete objective, mobile baseline.

## Procedural dungeons (handcrafted rooms)

- Compose rooms by role before geometry: entrance, main route, exit/
  next sanctuary, ≥1 loop/escape bypass, one optional branch. Small
  floors still offer a choice (shortcut vs riskier branch). Optional
  branch ends in crystal/lore/optional boss, rare variant deeper
  only. Validate route to AND past an optional boss — never a gate.
- Carve order: hazards/gaps, connectors, crossings/bridges, safe
  interiors last. Retain passage centrelines for clearance/nav/
  camera/minimap. Transform rooms+connectors+tiles as one unit;
  grid→dimetric world conversion exactly once.
- Clearance proof: flood-fill walkable, erode by actor clearance,
  flood-fill again; room centres, doorway approaches, passage
  samples, sanctuary landings, crossing ends must survive. Test full
  footprints (boss turn/recover/telegraph, patrols, props, combat
  recovery space), not centre points. Record first failing seed/cell.
- Separate seeded RNG streams: layout, carving, decoration,
  encounters, rare-variant — a decor tweak never reshuffles layout,
  boss or sanctuary placement.
- Camera cutaway from same accepted data as collision/walls/minimap/
  editor; project tall foreground along dimetric camera direction,
  fade/clip only what obscures active lane. Re-test doors/locks/
  saved edits/readability with final collision + framing.
- Save identity: seed + entrance + depth + theme + generator version
  + settings + scaling tier + player edits; stable room/encounter
  IDs; same identity reproduces IDs/placement/framing in editor,
  play and after reload; generator migrations explicit.

## TTK and encounter budgets

- Realised DPS, not sheet DPS: nominal × hit rate × offensive uptime
  × average targets, per basic/skill/ult. Uptime accounts for
  dodging, repositioning, enemy movement, invulnerable phases,
  animation locks. A movement-forcing enemy has more effective HP
  than nominal TTK says.
- Survival margin per encounter: expected time-to-die ÷ expected
  clear time, incoming damage at realistic dodge success. Ordinary
  comfortable, elite tighter, boss tightest but above failure at
  intended build/execution. Margin ≫1 = merely slow; ≤1 = set up
  to die.
- Threat budget, not enemy count: normalised threat from durability
  + damage + space/uptime denial (rusher, ranged, summoner, support),
  relative to area level/crystal progression (everything scales).
  Check total threat, clear time, expected incoming, single-enemy
  dominance, concurrent attackers (tokens already merged).
- Skills on one value axis: damage-equivalent per second over full
  cycle — damage×targets, control = damage prevented, shield/heal
  discounted for expiry/overheal, buffs by uptime, mobility via
  uptime gained/damage avoided — minus opportunity cost (lock, lost
  basics, exposure, resource). Spot dominant skills by term.
- Price ultimate self-damage: net = value − lost survival − casting
  cost, tested at high/medium/very-low HP. Non-lethal floor can make
  "ult at near-death" optimal; decide if intended, else minimum
  effective cost or reduced low-HP benefit — never lethal.
- Three states validated: low (under-levelled, imperfect execution,
  clearable), expected, high (upgraded, must not erase boss
  mechanics). Spread comes from levels/crystal allocation/execution,
  not gear rarity.
- Rare variant = budget replacement: threat multiplier replaces part
  of budget, reduces concurrent attackers, or is an explicit harder
  optional beat; cap TTK increase (special, not spongy); missing/
  avoiding it never walls progression.
- Sustain/support via net damage: progress = realised DPS − healing/
  summon replacement; fix the term (heal uptime, summon rate, target
  access, interruptibility), not blanket enemy HP.
- Dominance telemetry: damage share by source, casts/hits/wasted,
  uptime, damage taken by attack, deaths, clear time vs band. Every
  balance change states expected effect + falsifying measurement.

## Progression curves and costs

- Feeling/time first: minutes to first level, hours per chapter,
  level at each boss, minutes per crystal tier — numbers judged
  against player time, not abstract totals.
- Model table per system: variables, formula, assumed inputs (kills/
  hour, crystal income/hour by chapter, session length, deaths).
  Wrong outcome → fix the assumption first.
- Wall diagnostics script-checked: time-per-level jump >~1.6×
  adjacent = wall; half-XP level >~80% of cap = late slog; content
  arrival rate vs level rate. Anchor by first-level time + total
  hours-to-cap, solve shape; never hand-tune every row.
- Income grows with costs: crystal income/hour per chapter modelled
  beside upgrade costs; primary-loop play covers most progression,
  optional farming accelerates, never required.
- Node/upgrade pricing: benefit in common unit + baseline cost,
  flag outliers vs fitted curve; marginal gain per material
  diminishing by design; count viable builds (sanctuary respec makes
  this cheap to test); no strictly-best node.
- Variance simulated, percentiles reported (p10/p50/p90 time-to-
  upgrade); p90 for anything required unreasonable → deterministic
  source. Rare materials proven optional by the sim.
- Tables as source of truth (CSV/JSON → generated Unity data),
  validator asserts monotonic costs, no walls, chapter income ≥
  expected spend, respec conserves points, no zero-benefit nodes.
  Tuning diff reported in minutes/sessions, one variable at a time.

## Balance Review selective merge (2026-12-26, gaps only)

Dominance/dead-choice audit discipline; realised DPS, TTK,
threat budget, curves, income-vs-cost and percentile rules above
already cover the rest.

- Analytic dominance matrix before telemetry exists: each pair
  among 3 skills + ultimate (and each skill-tree branch) tested
  across fixed contexts — single target, pack (<=6), boss punish
  window, low HP, other skills on cooldown. A at least as good
  as B in every context = B dominated by construction, no
  playtest needed. Check transitive chains (A>B>C) across
  Offensive/Defensive/Mobility nodes, not just pairs.
- Dead-node test with causes: every node strictly best in at
  least one named context/chapter/build state, else dead. Check
  explicitly: unlock arrives after the content where it
  mattered; crystal cost so low/high it never changes purchase
  order (behaviour-neutral); Defensive/Mobility node made
  redundant by dash i-frames. A surviving node has a one-
  sentence trade-off ("best when..., costs you..."); no sentence
  = functionally redundant, merge or cut.
- Severity tags with numeric thresholds (single-player
  adaptation): [P0] one skill >~80% of damage share or right
  answer in >~80% of contexts, or any repeatable loop with
  net-positive crystal/XP per minute above intended income/hour
  (death-retry, sanctuary loop, respawn farming). [P1]
  dominance >~60%, or a dead node. [P2] asymmetry worth a
  tuning pass. [taste] feel kept separate from math. Starting
  heuristics — recalibrate once real telemetry lands.
- Monte Carlo sample/seed discipline: ~1,000 trials normal
  audit, ~10,000 before claiming anything about p90 or required
  progression; seed recorded with the report; no tail claims
  from small samples. Sensitivity: perturb each input +-10%
  one at a time, name the 1-2 variables whose edit collapses
  the dominance — tune those levers first.
- Edit format: paired alternatives, capped. Each change gives
  current -> proposed, reason, predicted effect on player
  choice, ideally two equivalent routes (raise damage or cut
  cooldown/cost, both landing within ~10% of comparator
  value-per-second). Cap a pass at 3-5 highest-impact edits; a
  30-item tune list means the system, not the numbers, needs
  rework.
- Cross-system pass second: baseline combat, crystal economy,
  progression separately, then audit interactions. For
  everything-scales: list every multiplier touching one output
  (level, crystal %, node %, enemy scaling), compute combined
  growth per chapter — compounding innocent % bonuses, or player
  and enemy scaling cancelling so progression feels flat, are
  the failures single-system checks miss. Same for ult
  self-damage x Defensive nodes.
- Hoarding / save-up dominance: if skipping early nodes to
  afford a later tier is always correct, early nodes are dead
  and the economy teaches hoarding. Early purchases pay back in
  clear time/survival before the next tier is affordable;
  sanctuary respec makes experimenting cheap, not early choices
  pointless.
- Don't flatten deliberate asymmetry: fixed elements and the
  self-damaging ultimate are intentionally uneven; confirm
  asymmetry is accidental before equalising. Target is "each
  skill is the right answer somewhere", not equal damage share.
- Reject: gear/loot/crafting/gacha/PvP win-rate framing,
  gamestack router/state/review-mode machinery, install/report
  conventions.

## Combat gaps selective merge (2026-12-26, gaps only)

Hit stack, hitstop tiers, telegraph shapes, frame table and generic
fixtures already exist (design-specs.md); only these were missing.
No parry/stamina/lock-on/Souls lethality — rejected from sources.

- Distance bridge / no hitting air: damage tick requires visible
  contact — melee step-in/lunge closes gap to the target's foot-box
  edge (soft-aim range cap, never teleport past a blocker; cover
  clip rule above still wins), ranged/skill impact fires on the
  projectile/wave entity's arrival tick, not on cast. Assert in
  fixtures: gap at damage tick ~= 0 (body, shard tip or projectile
  at target), whiff when target leaves range mid-startup. Impact
  core drawn in front of target torso, damage numbers staggered so
  multi-hit popups never merge/overlap; existing flash/hitstop/
  knockback numbers unchanged.
- Combat tables as contracts + telegraph checker: hand-authored
  cue vocabulary (shape/colour/sound per danger class), damage->
  telegraph-duration/salience curve, and feedback table are the
  contract; generation/tuning recombines inside them. Headless
  validator over the combat table before content commits: every
  damaging attack has cue + windup inside its canonical band and
  >= 0.45 s floor (`design-specs.md` tuning table: light 0.45 /
  standard 0.60 / heavy 0.85 / signature 1.05 s nominal),
  salience monotonic in damage, <=3 concurrent
  telegraphs and <=6 live enemies in every encounter row, startup/
  active/recovery sum = total, cancel windows only where authored,
  no attack resolves during its own telegraph. Validator failure
  blocks the table change, not a warning.
- Enemy AI decision-surface fixtures: deterministic cases for
  acquisition, target loss/last-known expiry, obstruction/LoS
  break, path failure/stuck, close-range pressure, multi-enemy
  token contention, retaliation, interrupt/stagger, boss phase
  boundary, cell unload/reset. Assert state transitions + chosen
  intent + tick timing, not only final position; perception,
  intent selection and motion stay separate (decision never
  rewritten mid-action; movement success from collision/nav
  result, not rendered pose). No instant turn-and-hit, perpetual
  chase, through-blocker attacks or recovery spam — each is a
  named failing fixture. Automated pass first, then real encounter
  on device.

## Balance loops / economy / perceived difficulty (2026-12-26 selective merge)

Gaps only; TTK, threat, curves, income-vs-cost, dominance and
hoarding rules above already cover the rest. No gacha, idle,
prestige, pity, loot tables or variable-ratio reward scheduling —
required progression stays deterministic and rare materials optional.

- Loop sentence before numbers, per timescale: "Elyra does A, the
  world answers B, she gains C, which lets her do A differently."
  Audit the nested loops as one chain — moment (~1–3 s: read
  telegraph, dash/shard answer, feedback), encounter (clear a pack
  or boss phase), session/chapter segment (reach sanctuary, spend,
  choose route), campaign (new skill/region/god consequence).
  Each outer loop must change a decision in the loop inside it
  (a new skill changes moment answers; a sanctuary spend changes
  the next encounter), and each inner loop must visibly advance
  the outer one. An outer reward that is only "+x%" with no new
  decision, or inner play with no visible outer progress, is a
  broken link — fix the link, not the amounts. Bands above are
  starting audit values, tuned from play, never canon.
- Close every verb: input, rule, feedback inside ~100 ms,
  perceived reward, and the next decision it opens. A verb whose
  reward the player cannot see (silent gauge gain, unshown
  material, progress with no marker) does not exist for balance
  purposes — surface it or it cannot motivate the loop.
- Burnout schedule: list the decision atoms (new enemy role, new
  skill use, new hazard, new route choice) and the longest stretch
  of play with no new decision. Introduce the next atom before the
  current one is mastered-and-repeated; in a fixed story this is
  scheduled inside chapters (enemy mixes, terrain, skill
  combinations), never by padding length or repeating a cleared
  encounter for income.
- Mark loop polarity with its brake: kills → crystals → power →
  faster kills is positive and needs a named brake (everything
  scales, diminishing marginal nodes, threat budget); death →
  sanctuary → retry is negative and must dampen, never erase —
  the retry keeps knowledge and earned progression, and no hidden
  catch-up/rubber-banding masks a broken cost curve. A loop with
  no named brake, or a brake that is only grind, fails audit.
- Resource table, one row per pool, pools never merged: HP,
  crystal-repair energy, ultimate gauge, XP/level points, crystal
  materials, skill points. Columns: sources (rate + condition),
  pool cap, sinks, converters, zero-state recovery, overflow
  behaviour (wasted, banked or converted — stated, never silent),
  idempotency key. Source with no sink inflates; sink with no
  source soft-locks; both are table-visible before playtesting.
- Decisions live at converters, not sources: materials → node/
  tier, level points → branch, repair energy → restored shards,
  ultimate gauge → ultimate at self-damage cost. Competing
  converters drawing on one pool create the choice; adding income
  does not. Audit converters for dominance (one conversion best in
  every state = the others are dead) and for arbitrage: any
  conversion cycle, death/rest/respawn cycle or sanctuary loop
  with net-positive return is [P0] under the severity rule above.
- Zero-state recovery: from zero repair energy, zero ultimate
  gauge and zero materials, ordinary primary-loop play must
  restore a playable state without rare/optional content, and no
  mandatory spend may strand the player below a required
  threshold. Fix structurally (a primary-loop source), never with
  a warning or a one-off grant. Spending is a deliberate separate
  confirm at sanctuary/respec — never fused into interact,
  restart or death-retry input — showing cost, current effect and
  next effect before committing.
- In-combat hoarding: if holding a full ultimate or full repair
  energy is always correct, spending is dead. Cap/overflow
  behaviour and encounter length must make spend-now vs hold a
  real decision at least once per boss phase.
- Perceived difficulty is its own quantity: demanded (execution +
  knowledge + power) minus held (learned player skill + build
  power + information clarity). TTK/survival numbers can pass
  while perceived difficulty fails on unclear telegraphs, hidden
  scaling or unexplained deaths — audit it separately, per
  chapter, for the low/expected/high execution states. Player
  skill rises across sessions, so early content drifting easier
  is mastery working; everything-scales must not cancel learning
  entirely or progression feels flat. Plot challenge demanded
  against attainable power-plus-skill per chapter: no unwinnable
  wall, no long boredom plateau, trivial only in the opening
  tutorial beats. Surface the math the player is judged by —
  cost/effect/next, progress to next level or tier, and which
  attack killed her — because hidden cancellation of upgrades
  reads as unfair even when the arithmetic is fair.
- Reward cadence across timescales: feedback every few seconds,
  a meaningful choice regularly inside a session, a session
  payoff (sanctuary spend, route opened, story beat). Audit the
  longest dry stretch for each, not the average; a dry stretch is
  fixed by moving a decision or payoff earlier, never by random
  drops.

## Hit feel / combo / boss telegraph / skill design gaps (2026-12-26)

Gaps only: hitstop/shake tiers, spark variants, telegraph shapes,
boss selector, combo routes, skill value axis and dominance audit
already exist above and in design-specs.md / gap-skills-merge.md /
vfx-deep-merge.md. No style meter, combo counter, block, parry,
stamina, lock-on, juggle/launcher or motion inputs.

### Hit feel

- Chain escalation, one dimension: successive connected basic/route
  hits step exactly one channel up a capped ladder — impact pitch
  (about a semitone per step, cap ~6 steps) or spark count, never
  hitstop, shake or flash, which stay tier-fixed so fairness and
  readability never drift mid-chain. Ladder resets on whiff, taking
  a hit, or route end; random pitch variance (existing) rides on
  top, it does not replace the ladder. Identical feedback on hit 1
  and the finisher is the failure this prevents.
- Directional shake for single heavy hits: trauma offset biased
  along the impact vector (screen-space, dimetric-projected) rather
  than omnidirectional, driven by smooth noise, not per-frame
  random jitter; rotation, if any, capped ~1–3° and first to go
  under reduce-motion. Existing trauma-squared magnitude, decay,
  slider and never-HUD rules unchanged; multi-enemy chaos falls
  back to omnidirectional so direction never lies.
- Haptic rate limit (tier-1-only rule already held): transient
  ticks ~10–30 ms, fired on the impact tick within a frame of the
  visual/SFX onset, engine warmed before expected events; above
  ~10–12 events/s they blur into buzz, so cascades haptic the
  first and the biggest step only. Continuous vibration >~300 ms
  is banned outside boss-death ceremony, and it is skippable.

### Combo: outcome-dependent cancels and advantage

- Cancel legality is a matrix, not a list: rows are Elyra's
  actions, columns are outcome — connected, whiffed, connected
  into armour/poise (boss/bruiser, no stagger). Dash-cancel is
  legal from every outcome (safety is never earned). Skill-cancel
  from a basic swing is legal only on connect (hit-confirm);
  a whiff keeps its full recovery, so swinging at air is the
  punishable commitment and mashing cannot shortcut it. The
  headless combat-table validator gains this check: no authored
  cancel may be outcome-blind where the matrix says otherwise.
- Chain advance rule: the 3-hit chain advances on connect,
  including armoured connect; a whiff does not advance it and the
  step resets when the existing route window lapses. If the
  target dies mid-chain, the next swing retargets by the normal
  soft-aim rule without resetting the step inside the window —
  killing an enemy must not punish the chain.
- Player-side advantage check per link: advantage = enemy stagger
  remaining when Elyra's recovery ends. A basic-chain link vs a
  normal enemy must be non-negative (a true chain, not a hope);
  vs poise enemies it is negative by design and the real opening
  is the enemy's recovery (existing punish math), so no link may
  be tuned as if the boss will stagger. Report advantage in ticks
  in the combat table beside startup/active/recovery.
- Interruptibility is authored data per enemy attack: none /
  skill-only / any-hit, with the window ending at the tracking
  lock tick. Reward for interrupting a windup is poise damage
  (and the cancelled attack), not a damage multiplier, so basic
  spam never becomes the universal boss answer; boss moves are
  none unless a weak-point beat authors otherwise. Distinct from
  poise-break, which stays the boss interrupt route.
- No fighting-game damage scaling on the 3-hit chain or routes:
  the finisher bonus (existing) is the authored shape. Scaling
  belongs inside multi-hit skills only (below).

### Boss telegraph: debut, exam, tracking cap

- Debut in isolation: a new boss move (and a new archetype) is
  first shown alone — no adds, no second concurrent telegraph,
  full punish recovery — then paired with one known pressure,
  then combined. A phase may change the answer to a familiar
  tell (existing rule) but the final phase introduces no
  brand-new required answer; it recombines. First-exposure
  generosity comes from isolation and recovery, never from a
  longer windup that later silently shrinks (learned timing is
  never invalidated).
- Boss as exam, with a skill ledger: each boss spec lists the
  answers it requires (dash lane, break line-of-sight, interrupt,
  spend a named element, punish exposed side) and where the
  chapter taught each one. A required answer taught nowhere
  earlier is cut or taught before the boss — never introduced
  inside the fight that examines it.
- Tracking is capped, not just cut off: a tracking boss move
  declares max turn rate (degrees per sim tick) in its move row;
  the telegraph shape rotates with the boss until the lock tick,
  then freezes with the existing lock beat. Validator/playtest
  gate: Elyra dashing perpendicular at the move's authored range
  band exits the arc after lock — if the cap lets the boss follow
  her through the dash, it is homing, not tracking, and fails.
- Recognition probe joins first-time hit rate: freeze a windup
  frame in playtest and ask which move it is; if players cannot
  name it from pose/shape/sound before the shape fills, the
  identity cue is weak — fix the cue, not the damage. Two moves
  sharing an opening silhouette must diverge before the earliest
  decision tick, or they are one move with a fake-out (existing
  distinct-tell rule) and are priced as such.

### Skill design: aim class, commit rule, cast movement

- One declared aim/input class per skill, in its spec: tap-instant
  soft-aim (default), directional (joystick/facing at press),
  ground-target drag-aim, or self-centred. Drag-aim is precision,
  never a requirement: a plain tap always fires at the soft-aim
  target, the held indicator shows the true area (telegraph truth
  applies to Elyra's skills too), release casts, and sliding back
  onto the button cancels with no cooldown. No skill mixes classes
  by tree node; a node may change shape/range, not the input verb.
- Cooldown commit rule: a skill's cooldown starts at its commit
  tick (first active tick / first state change), not at press.
  Cancelled aim, no legal target, or interruption before commit
  costs no cooldown; interruption after commit costs the full
  cooldown. Clauses resolve independently — a missing target drops
  only the clause that needed it, never fizzles the whole skill —
  and every sentence of the player-facing skill text gets an
  outcome test, including the no-target case. Ultimate gauge and
  repair energy keep their separate rules; this governs cooldowns.
- Cast movement is declared per skill: move-speed multiplier
  during startup/active/recovery (rooted / slowed / free), in the
  spec and the combat table. Rooted startup is a cost priced into
  the skill's value axis (existing); dash-cancel legality follows
  the cancel matrix above, so a rooted skill is a commitment the
  player chose, never a trap discovered mid-cast.
- Multi-hit skills declare per-hit coefficients that sum to the
  budgeted total; later hits are never silently full coefficient.
  Charges are a schema field defaulting to 1: no skill ships with
  charges (sequential recharge, HUD pips) without a dominance
  recheck, since charges rewrite its value-per-second.


## Status/control/resistance, hit intake, alert/leash, projectiles, objectives (final-gap fold 2026-12-26)

Existing rules win: 60 Hz sim / 120 FPS render, ≤6 live enemies,
≤3 telegraphs, dash + soft auto-aim, 3 skills + ultimate fixed
elements, no gear/gacha/parry/stamina/lock-on, everything scales,
death to last sanctuary. No status list/shop/crit/stealth/endgame
is created here. Combat durations are integer 60 Hz ticks; per-verb
row: startup/active/recovery/commit/cancels/cost/shape/outcome/
feedback. Sim is contact authority, hit-once stable IDs, visuals
downstream. Forbidden: unpunishable, unavoidable, dominant spam,
hits outside telegraph. Telegraph > latency+reaction+dash i-frames
on POCO; starting points light >=24t, heavy 36-60t, dash i-frames
10-14t (playtest-tuned). Enemy FSM states declare prerequisites/
exit/dwell/cooldown; perception→intent→motion, facing lock on
commit, spacing slots + attack tokens. Boss phases never shorten a
learned telegraph. Seeded tick fixtures + device pass. No guard/
parry/posture/hard lock-on without Neonyne.

### Status, control, elemental resistance
- One data row per status: source, magnitude, duration (sim ticks),
  tick interval, stack policy per status (replace / refresh / add
  duration to cap / add stacks to cap — never independent instances
  by accident), cap, cleanse category, end conditions (expiry,
  cleanse, death, sanctuary, cell unload), icon/shape cue. Re-apply/
  cleanse/expire idempotent by status identity; duplicate callback
  never double-ticks or cleanses another status.
- Timebase is the 60 Hz combat clock per status: pause/dialogue
  freeze it; hitstop freezes only participants' clocks; slow-motion
  scales with sim, never render frames. Fixtures: apply, refresh,
  stack-to-cap, cleanse, expiry on exact tick.
- Control budgeted separately from damage. Hard control on Elyra
  short, always telegraphed, never removes dash unless that removal
  is the authored readable point; repeated control either side
  diminishes (full → reduced → brief immunity, window in data) so
  no chain locks Elyra or a bruiser/boss. Bosses resist by
  shortening, not silent immunity; poise-break stays boss interrupt.
- Fixed elements never fully negated: resistance caps below immunity
  for the 3 skills + ultimate (resisted = worse answer, never dead
  button); weakness bounded bonus shown by shape/icon/damage
  treatment, never colour alone. Enemy weak to one element clearable
  without it at low state; no encounter makes one skill the only
  legal answer. Resistance enters modifier stack once, one named
  layer — no second mitigation formula.
- DoT ticks don't open/refresh post-hit grace; attributed to source
  attack ID for death recap. Status HUD follows events; presentation
  never source of truth.

### Hit intake: grace, interruption, stagger-lock
Hitstop (clocks freeze) and hitstun (victim cannot act after) are
separate tick values in data.
- Post-hit grace ~0.4–0.7 s starting band (POCO-tuned): only landed
  damage opens it; absorbed hits never refresh it; short enough that
  eating a small hit to walk through a boss attack is never best
  line. Same-tick multi-hits: one authored order (largest lands,
  rest absorbed/logged), independent of iteration order.
- Grace visible, ends on its tick: soft photosafe blink/rim on Elyra
  only, distinct from dash i-frames and perfect-dodge slow-mo.
  Hazard ticks state whether grace applies; corruption pools own
  tick interval, never per-frame melt. Ult self-damage never opens it.
- Interruption hierarchy per Elyra action vs light/heavy/boss hits
  (basic chain, skill startup, repair, ult cast). Buffered dash
  survives light hit; knockback cannot chain (second inside grace
  absorbed) and never pushes into wall/hazard/off terrace without
  authored slide/stop.
- Enemy mirror: repeated light stagger builds resistance so basic
  chain cannot lock bruiser/elite forever; normals lockable only as
  authored reward. Fixtures: scripted chain loop per archetype
  proves enemy acts again within stated tick bound; vs Elyra proves
  she can dash out after any single landed hit.

### Alert, leash, reset
- Explicit brain states per archetype — idle/patrol, alert, search,
  combat, return/reset — entry/exit events logged with reason (saw,
  lost, leash, damage, scripted); same trace any render rate, same
  transitions.
- Alert propagation bounded to authored pack/nearby radius, never
  whole cell; ≤6/≤3 caps hold after propagation. Unseen-source
  damage alerts victim toward source direction, not Elyra's exact
  position.
- Leash/reset are data: pursuit radius from home/patrol; reset
  restores position/HP/status/tokens/poise, never a defeated boss,
  cleansed sanctuary or paid reward. Reset closes chip exploit
  (hit-retreat-repeat neither kills a resetting enemy nor farms
  crystals/XP from a non-resetting one). Returning enemies don't
  damage Elyra, block sanctuary lanes, or re-aggro except via
  normal perception.
- Sanctuary boundary hard: enemies don't enter/target through/camp
  exit of active sanctuary; Elyra can't snipe out. Non-combat NPCs
  flee/cower by authored route, never soft-aim targets.

### Projectiles, areas, lingering volumes
Telegraph truth: damage volume = shown volume.
- Projectile row: speed, range/lifetime ticks, radius, pierce count
  (0 = stops at first target), per-pierce falloff, homing turn cap,
  cover behaviour, friendly-fire (default enemy projectiles never
  damage enemies, Elyra's never NPCs; exceptions authored per
  attack). Swept per tick; no tunnelling at max speed.
- Dodgeability measured: telegraph start to arrival at Elyra leaves
  reaction + latency + dash startup at authored range band; homing
  breaks on dash i-frames, cover, or turn budget, whichever first.
- Areas binary inside telegraph unless falloff drawn as visible
  gradient matching damage steps; hidden edge falloff banned.
  Lingering volumes state tick interval, grace interaction, owner
  retirement on death/stagger/unload, live-volume budget beside
  enemy/telegraph caps.
- Spawn safety: never originate inside wall/off-camera without spawn
  tell; volleys stagger so arrivals can't breach telegraph cap or
  land as one same-tick melt (grace order is backstop, not design).

### Defence, escort, channel objectives
- Contract first: protected target, exact HP/failure state (dies /
  interrupted / timer — one primary failure producer, one success),
  heal/repair allowed?, retry point. Failure is retry, never story
  branch.
- Enemy targeting splits by authored share Elyra/objective inside
  token/telegraph caps; objective attackers telegraphed to Elyra;
  no off-camera objective damage without edge warning. Soft-aim:
  enemy actively damaging objective outranks nearest.
- Channel (absorption kin): what interrupts (hit weight, leaving
  zone, objective damage), progress kept, recoverable in-encounter,
  never silent full reset. Escorted NPCs move at Elyra's pace (never
  slower than walk), stop at authored safe points in combat, can't
  be soft-aimed, body-blocked or left behind by streaming.
- Open decision: between-sanctuary HP recovery source unnamed
  (sanctuary-only/node/skill/consumable) — name before balance lock;
  resource table source/sink must show it. No consumable economy
  created here.
- Rejected/deferred: shop/vendor pricing (no shop decided, no gear),
  crit, stealth, morale/flee, destructible-cover combat, NG+/endgame
  (finale loses powers), MMO/PvP control durations, gear DoT
  instances, FPS falloff/recoil, TTRPG budgets, quest reward
  formulas, group role reassignment beyond tokens. Variance ±10% stands.
