# Final gameplay gap merge (2026-12-26)

Own wording, gaps only. Existing rules win: 60 Hz sim / 120 FPS
render, ≤6 live enemies, ≤3 telegraphs, dash + soft auto-aim,
3 skills + ultimate with fixed elements, no gear/gacha/parry/
stamina/lock-on, single-player, everything scales, death returns
to last sanctuary. Nothing here adds a status list, a shop, a
crit system, stealth, or an endgame mode — those remain
undecided/rejected (see end). Sources/licences for parent to
record in THIRD_PARTY.md are listed at the end; no upstream text,
code, scripts, router or install taken.

## Status, control and elemental resistance contract

The skill-spec template already asks for damage/status/control
and weak/neutral/resisted behaviour, but no rule anywhere said
how any of it stacks, ticks or ends. Before any status ships:

- One row per status in data: source skill/enemy, magnitude,
  duration in sim ticks, tick interval if periodic, stack policy
  chosen per status (replace / refresh duration / add duration
  to a cap / add stacks to a cap — never independent instances
  by accident), cap, cleanse category, what ends it (expiry,
  cleanse, death, sanctuary, cell unload), and its icon/shape
  cue. Re-applying, cleansing and expiring are idempotent by
  status identity; a duplicate callback never double-ticks or
  cleanses a different status.
- Timebase is the 60 Hz combat clock, stated per status:
  pause and dialogue freeze it; hitstop freezes only the
  participants' clocks (existing rule), so a status on a frozen
  actor does not tick early; slow-motion scales it with the
  sim, never with render frames. Boundary fixtures: apply,
  refresh, stack-to-cap, cleanse, expiry on the exact tick.
- Control is budgeted separately from damage. Hard control on
  Elyra (stun/root/silence-equivalent) is short, always
  telegraphed, and never removes dash unless that removal is
  the authored, readable point of the attack; repeated control
  on either side diminishes (full → reduced → brief immunity,
  window in data) so no chain locks Elyra or a bruiser/boss.
  Bosses resist control by shortening it, not by silent
  immunity, and poise-break stays the boss interrupt route.
- Fixed elements are never fully negated: resistance caps
  below immunity for Elyra's three skills and ultimate, so a
  resisted skill is a worse answer, never a dead button;
  weakness is a bounded bonus, shown by shape/icon/damage
  treatment, never colour alone. An enemy weak to one element
  must still be clearable without it at the low state, and an
  encounter must not make one skill the only legal answer.
  Resistance enters the existing modifier stack once, in one
  named layer — no second mitigation formula.
- Damage-over-time ticks do not open the post-hit grace window
  below, do not refresh it, and are attributed to their source
  attack ID for the death recap. Status HUD follows status
  events; presentation is never the source of truth.

## Hit intake: grace window, interruption, stagger-lock

Dash i-frames exist; what happens when Elyra is actually hit
did not. Hitstop (both clocks freeze) and hitstun (victim
cannot act after) are separate values in data, in ticks.

- Post-hit grace: taking damage opens a short grace window
  (starting band ~0.4–0.7 s, tuned on POCO) during which
  further hits deal no damage. Only damage that lands opens
  it; hits absorbed by grace never refresh it, so a crowd
  cannot keep Elyra invincible, and grace is short enough that
  deliberately eating a small hit to walk through a boss
  attack is never the best line. Same-tick multi-hits resolve
  by one authored order (largest hit lands, rest absorbed and
  logged), independent of entity iteration order.
- Grace is visible and ends on the tick it ends: soft blink/
  rim on Elyra only, slow enough to be photosafe, distinct
  from dash i-frames and from perfect-dodge slow-mo. Hazard
  ticks state explicitly whether grace applies; corruption
  pools use their own tick interval and never melt HP per
  frame. Ult self-damage never opens grace.
- Interruption hierarchy per Elyra action: which hits (light/
  heavy/boss) interrupt basic chain, skill startup, repair
  and ultimate cast, and which only damage her. Buffered dash
  survives a light hit (buffer rules already merged); knockback
  cannot chain — a second knockback inside grace is absorbed,
  and knockback never pushes Elyra into a wall, hazard or
  off a terrace without the slide/stop being authored.
- Enemy side mirrors it: repeated light stagger builds
  resistance so the basic chain cannot lock a bruiser or elite
  forever; normal enemies may be lockable only where that is
  the authored reward. Fixture: scripted basic-chain loop vs
  each archetype proves the enemy acts again within a stated
  tick bound; same fixture vs Elyra proves she can dash out
  after any single landed hit.

## Alert, leash and reset (open-world enemies)

Perception, last-known and aggro hysteresis exist; the
lifecycle around them did not.

- Explicit brain states per archetype — idle/patrol, alert,
  search, combat, return/reset — with the event that enters
  and leaves each, logged with its reason (saw target, lost
  target, leash exceeded, took damage, scripted). Same event
  trace at any render rate gives the same transitions.
- Alert propagation is bounded: one enemy spotting Elyra
  alerts only its authored pack/nearby radius, never the whole
  cell, and the ≤6 live / ≤3 telegraph caps still hold after
  propagation. Damage from an unseen source alerts the victim
  toward the source direction, not to Elyra's exact position.
- Leash and reset are data, not assumptions: pursuit radius
  from home/patrol, what reset restores (position, HP, status,
  tokens, poise) and what it never restores (a defeated boss,
  a cleansed sanctuary, a paid reward — idempotency rules
  already merged). Reset must close the chip exploit: hit,
  retreat, repeat cannot kill an enemy that fully resets, and
  cannot farm crystals/XP from one that does not. Returning
  enemies do not damage Elyra, do not block sanctuary lanes,
  and re-aggro only through normal perception.
- Sanctuary boundary is a hard safety rule: enemies do not
  enter, target through, or camp the exit of an active
  sanctuary; Elyra cannot snipe out of it either. Non-combat
  NPCs flee/cower by authored route and are never valid
  soft-aim targets.

## Projectiles, areas and lingering volumes

Ranged enemies, casters and skill waves exist; their volume
rules did not. Telegraph truth still governs: damage volume
equals shown volume.

- Every projectile row states: speed, range/lifetime in
  ticks, radius, pierce count (0 = stops at first target),
  per-pierce falloff if any, homing turn cap if any, cover
  behaviour, and friendly-fire rule (default: enemy
  projectiles never damage enemies, Elyra's never damage
  NPCs — any exception is authored per attack). Swept per
  tick like melee strikes; no tunnelling at max speed.
- Dodgeability is measured, not assumed: from telegraph start
  to arrival at Elyra's position must leave reaction + latency
  + dash startup (existing fairness sum) at the attack's
  authored range band; homing breaks on dash i-frames, cover,
  or after its turn budget, whichever first — a projectile
  that cannot be dodged by moving is a telegraph failure.
- Area attacks are binary inside the telegraph unless the
  falloff is drawn as a visible gradient matching the damage
  steps; hidden edge falloff that contradicts the shown shape
  is banned. Lingering volumes (pools, zones) state tick
  interval, grace interaction, owner-retirement on death/
  stagger/unload (existing hazard rule), and a live-volume
  budget per encounter alongside the enemy/telegraph caps.
- Spawn safety: projectiles and areas never originate inside
  a wall or off-camera without a spawn tell (existing spawn
  fairness), and volleys stagger so arrival ticks cannot
  breach the telegraph cap or land as one same-tick melt
  (grace-window order above is the backstop, not the design).

## Defence, escort and channel objectives

Canon already needs these (sanctuary defence, the defended
absorption in the finale, travelling with Nia/Maren); only
generic encounter cards existed.

- Objective contract before composition: protected target,
  its HP/failure state stated exactly (dies, is interrupted,
  timer ends — one primary failure producer, one success
  producer), whether Elyra can heal/repair it, and the retry
  point. Failure is a retry, never a story branch.
- Enemy targeting splits by authored share between Elyra and
  the objective, inside the existing token/telegraph caps;
  attackers on the objective are telegraphed to Elyra too,
  and the objective never takes off-camera damage without an
  edge warning. Soft-aim priority gains one rule: an enemy
  actively damaging the objective outranks nearest.
- Channel objectives (absorption and kin) state what
  interrupts the channel (hit weight, leaving the zone,
  objective damage), what progress is kept on interruption,
  and that interruption is recoverable in-encounter — never a
  silent full reset. Escorted NPCs move at Elyra's pace,
  never slower than walk, stop at authored safe points during
  combat, and cannot be soft-aimed, body-blocked or left
  behind by cell streaming.

## Open decision flagged, not merged as a rule

- Between-sanctuary HP recovery is unnamed anywhere (crystal
  repair restores shards; sanctuary fully repairs). Survival
  margin, encounter budgets and difficulty all depend on it.
  Name the source (sanctuary-only / node / skill / consumable)
  before balance numbers are locked; the resource table's
  source/sink columns must show it. No consumable economy is
  created by this file.

## Rejected / deferred

- Shop/vendor pricing, buyback, currency: settlements and
  markets exist in canon, but no shop system is decided and
  there is no gear to sell; merging pricing rules would invent
  scope. Revisit only if Neonyne approves vendors.
- Crit chance/multiplier, stealth, morale/flee systems,
  destructible-cover combat, NG+/endgame loops: no canon or
  design basis (finale loses powers, no post-credits), or
  scope beyond the slice. Variance stays ±10% as merged.
- MMO/PvP control durations, gear-driven independent DoT
  instances, FPS falloff/recoil, TTRPG encounter budgets,
  quest-archetype reward formulas: wrong game, rejected.
- Group-tactics role reassignment beyond tokens: tokens,
  threat budget and role-as-answer already cover it.

## Sources for parent (THIRD_PARTY.md)

Own wording, gaps only, no install/router/code/text copied.

- jammyfu/open-game-skills `status-ailment` (SkillMD
  https://skillmd.com/skills/jammyfu/status-ailment, commit
  6b7d7f85cb; repo MIT per GitHub listing): status instance
  identity, per-status stack policy, explicit timebase,
  idempotent cleanse/expiry, anti-lock as balance data.
- jammyfu/open-game-skills `enemy-ai` (MIT, same repo):
  brain-state lifecycle, transition reasons, leash/reset as
  project data. Rejected: aggro-table threat scoring for
  multi-target play, dispatcher/router.
- jammyfu/open-game-skills `hitstun-recover` (SkillMD, commit
  dc39618cc3; MIT, same repo): hitstop vs hitstun separation,
  victim first-action tick. Rejected: knockdown/juggle/
  wakeup, blockstun/frame-advantage framing.
- Generic web concepts only, licence unverified, no text
  copied: post-hit grace preventing stunlock (Game Mechanics
  Hoard i-frames page; kevintngo game-dev field guide),
  control diminishing returns and player-side control caps
  (gamedesignerx status-effects article), projectile pierce/
  falloff vocabulary (summerengine `combat-basics` SkillMD
  listing, licence not verified), defence/escort failure-state
  framing (revfactory `quest-design-patterns` SkillMD
  listing, licence not verified). Defence/channel rules above
  are derived from Eclipsia canon needs, not copied.
