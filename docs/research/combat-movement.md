# Ruinlight — Combat + Movement Feel Research

Date: 2026-12-26. Scope: melee crystal shards, dash i-frames, soft auto-aim, input buffering, hitstop, combo routes, enemy AI/telegraphs, 120 FPS render + 60 Hz combat tick. Canon constraints: 3 normal skills + ultimate, fixed elements, per-skill crystal forms, separate cooldowns / crystal repair energy / ultimate gauge, hit-to-reveal weaknesses, everything scales, death → last sanctuary.

## Executive tuning defaults

| System | Start | Range to test | Notes |
|---|---:|---:|---|
| Combat tick | 60 Hz | fixed | dt = 16.667 ms; 120 FPS render interpolates between sim states; timestamped input buffered and consumed next tick; clamp frame debt |
| Input buffer attack/dash/skill | 120 ms | 80–180 ms | mobile forgiving; consume first legal tick; buffer during hitstop |
| Movement accel to max | 90 ms | 60–140 ms | no startup delay; stop 60–100 ms |
| Turn/facing snap | 70 ms | 40–110 ms | 16-direction visual, continuous sim facing |
| Basic melee chain | 3 hits | 3–4 hits | startup 70/80/110 ms, active 90/100/140 ms, recovery 150/170/260 ms |
| Melee arc/range | 2.35u, 120° | 2.1–2.7u, 105–150° | finisher 2.75u/155°; point-blank always hits |
| Soft auto-aim cone | 65° half-angle | 45–80° | score angle/distance/threat; no hard lock-on |
| Step-in lunge | 0.55u | 0.3–0.9u | never past reach; cancel if target dies |
| Dash duration | 0.32 s | 0.26–0.42 s | distance 3.2–4.2u; i-frames 0.04–0.26 s |
| Dash cooldown/charges | 0.55 s, 1 charge | 0.4–0.9 s | 2 charges only via mobility tree |
| Perfect dodge window | last 90 ms before hit | 70–130 ms | feeds ultimate gauge; clear cue |
| Hitstop light/heavy/kill | 45/75/110 ms | 30–70 / 60–110 / 90–160 ms | local attacker+victim freeze; input buffer keeps filling |
| Hit flash | 40 ms | 25–60 ms | white/colored, contact point particles |
| Knockback light/heavy | 0.35u/0.9u | 0.2–0.6 / 0.7–1.4u | suspend enemy steering 120–180 ms |
| Enemy windup normal | 0.45–0.70 s | min 0.38 s | big hits 0.65–1.0 s; fast jab only low damage/predictable |
| Enemy recovery punish | 0.45–0.90 s | boss 0.7–1.3 s | difficulty shortens recovery before windup |
| Simultaneous melee attackers | 2 tokens | 1 early, 2 normal, 3 late/boss adds | others circle/reposition/taunt |
| Skill cooldowns | 5/8/12 s placeholder | 4–14 s | individual, no shared pool |
| Ultimate gauge | hits/combos/perfect dodge | 45–75 s skilled fill | no passive fill early |
| Crystal repair | hit gain + sanctuary full | repair 1 shard 18–30 energy | capped ult self-damage non-lethal |

## Melee crystal shards

- Identity is close-range orbit slashes, not projectiles. Shards leave orbit, carve arcs, return; silhouettes must show form before damage.
- Every swing = startup / active / recovery. Hit volume only active; one hit per target per swing; query each 60 Hz tick with swept arc to avoid tunneling.
- Cancel rules: startup never cancels except dash after commitment point? Recommended: attack recovery cancels into dash; skill cancels basic recovery; ultimate cancels skill recovery only. Commitment gives weight, dash buys safety.
- Combo routes are skill sequences, not manual weapon switching. Display connections in skill tree; visual cue when route window opens: shard color pulse + button rim + sound tick.
- Route window: 0.9–1.4 s after skill hit; whiff window shorter 0.45–0.7 s. Route bonus: damage, gauge, repair energy, or form finisher.
- Poise/armour: light enemies stagger, bruisers/bosses need poise break. Show poise cracks on crystal/armour, not only HP bar.

## Movement + dash

- Joystick analog magnitude: walk <45%, run >70%; deadzone 0.12–0.18; smoothing lag total <100 ms.
- Dash direction = joystick if held, else facing/soft-aim target direction. Dash through enemies, not through walls/boss body.
- I-frames start almost immediately (30–50 ms) for mobile latency; end before dash ends so positioning matters.
- Perfect dodge: if enemy active hit would connect during i-frames, trigger slow-mo 0.35× for 120–180 ms max once per 0.8 s, gauge + repair energy, distinct sound.
- Corner correction: dash/attack lunge slides around small props; never snag on sanctuary/enemy separation radius.

## Soft auto-aim

- Score targets in front cone: `angleWeight*angle + distanceWeight*distance - threatWeight - lowHpWeight`. Prefer enemy attacking player, then nearest, then lowest HP for finishers.
- Snap facing only at swing startup; do not rotate mid-active except small tracking 10–20° for finisher.
- Settings: auto-aim strength Off/Low/Normal/High changes cone/lunge, not damage. High accessibility must remain viable.
- Whiff protection: if no target, attack in joystick/facing direction; step-in only toward valid target.

## Input buffering + latency

- Buffer per action with timestamp; priority dash > ultimate > skill > basic when multiple buffered same tick, except combo route skill priority during route window.
- Failed-action feedback: grey flash + tiny shake/sound for cooldown/no repair energy; never silent.
- Touch targets larger than visuals; buttons 64–84 dp, dash/basic largest, skills arc, ultimate separated to avoid fat-finger.
- Left-handed mirror, button size/opacity, drag-to-aim optional for bow-form skill; tap uses soft aim.

## Hitstop / juice

- Hitstop scales presentation/local clocks, not global simulation. Damage, hitboxes, cooldowns, telegraphs do not re-roll or drift.
- Six-channel hit: hitstop, contact particles, hit flash, knockback, damage number/reveal tick, impact SFX. Screen shake trauma², light barely moves camera.
- Weakness reveal on hit: icon tick Suspected/Confirmed/Exact; resisted hit dull sound + grey number; weak hit bright number + element icon.
- Reduce motion setting scales shake/hitstop/slow-mo, not fairness windows.

## Enemy AI + telegraphs

- Archetypes as alphabet: chaser, bruiser, kiter, caster, shield, summoner, sniper, swarm. Rooms compose roles, not random piles.
- Telegraph budget first: pose + ground shape + color + sound. Same color/shape = same outcome always.
- Fairness arithmetic: windup ≥ reaction 250 ms + dodge startup 80–120 ms + mobile latency margin. Normal attacks 0.45 s+; overhead/slam 0.65 s+.
- Attack tokens limit simultaneous melee; ranged enemies stagger volleys; casters no point-blank cast unless cornered; kiters hysteresis to avoid jitter.
- Separation steering, boss/bruiser mass, no stacking; enemies leave exit lanes and sanctuary safe radius.
- Difficulty: more tokens, shorter recovery, extra combo step, higher scaling; keep windups readable. Hard windup multiplier floor 0.85, never below fairness min for big hits.
- Boss phases signaled by silhouette/color/music, not quiet stat swap. Recovery window is payment for reading telegraph.

## 120 FPS render + 60 Hz tick architecture (decision 2026-12-26)

Supersedes the earlier 120 Hz simulation target: presentation renders at
120 FPS (8.33 ms frame) while combat/world simulation ticks fixed at
60 Hz (dt 16.667 ms), normally every other rendered frame. This halves
sim cost and heat; interpolation + input buffering preserve feel.

- Fixed dt 1/60 accumulator; render interpolation alpha between previous
  and current sim states; clamp max frame debt 0.20–0.25 s / max 12–15
  ticks, drop excess to avoid spiral.
- Input sampled/timestamped at touch/poll rate, buffered ~120 ms, quantized
  to and consumed on the next sim tick; buffered actions stored with
  timestamps. Buffering absorbs the ≤16.7 ms tick quantization — dash and
  skill presses during recovery/hitstop must never feel eaten.
- Combat state deterministic per tick: positions, hit volumes (swept per
  tick against tunnelling), cooldowns, gauges, AI tokens, telegraph timers.
- Presentation interpolates transforms, shard orbit, VFX, cooldown sweeps;
  it never decides hits. Hero presentation may use capped extrapolation
  if pure interpolation adds noticeable input latency in playtest; enemies
  interpolate. Hitstop freezes local entity presentation/sim clocks while
  the global tick continues.
- Thermal/dynamic quality ladder protects 120 FPS render: render scale
  steps → cosmetic VFX/particle caps → shadows → post/bloom → VFX
  density/glow → render FPS cap 120 → 90 → 60 as last resort only.
  Never reduce the 60 Hz sim, input polling/buffering, interpolation,
  telegraph clarity, or fairness windows.
- QA: replay input script at 30/60/90/120 render FPS, same damage/events;
  no interpolation judder at 120 FPS; input-to-action latency measured;
  thermal soak POCO, tick cost ≤2.5 ms typical / ≤3.5 ms p95, tick frame
  inside 8.33 ms.

## Checklists

### Feel gate
- [ ] Basic chain hits point-blank, arc edge, moving enemy, enemy behind 70° cone edge.
- [ ] Early press during recovery/hitstop fires next swing/dash.
- [ ] Dash i-frames pass through slam/projectile; late dash still punished.
- [ ] Soft aim chooses attacker over nearer idle enemy.
- [ ] Combo route cue readable muted, grayscale, small screen.
- [ ] Ultimate transformation readable, self-damage capped/non-lethal, repair path clear.

### Fairness gate
- [ ] Every damaging enemy attack has pose/shape/color/sound telegraph.
- [ ] No more than token limit simultaneous melee swings.
- [ ] Big hit windup ≥0.65 s normal; recovery allows one basic chain or skill.
- [ ] Rare variant readable by glow/color, no marker, not confused with telegraph.
- [ ] Death → sanctuary, bestiary/reveal progress kept.

### Performance gate
- [ ] 60 Hz tick p95 budget + 120 FPS frame budget, pooled VFX/damage numbers, no per-hit allocations.
- [ ] 15–20 min POCO soak, FPS/thermal recorded, dynamic resolution fallback.
- [ ] Render interpolation no judder at 60/90/120 Hz display.

## Sources

- Game feel numbers, input buffer/hitstop: https://skills.lc/kyh/vibedgames/kyh-vibedgames-plugins-game-craft-skills-game-feel-skill-md
- Boss feel layers, buffer/hitstop/telegraph windows: https://itch.io/devlog/1827191/i-rebuilt-the-boss-fight-around-four-layers-of-game-feel.amp
- Unity melee combo/cancel/i-frame/soft snap pattern: https://gamecrew.ai/techniques/unity/melee-combos-hitboxes-dodge-stagger
- Telegraph timing budget: https://andradepsa.github.io/dragonfly-game/articles/telegraphing-enemy-attacks-windup-animation-audio-cues-fairness/
- Top-down readable threat/telegraph budget: https://hayao.dev/docs/codex/genre-action-adventure
- Enemy AI fairness/tokens: https://calculator-toolbox.com/apps/learn/game-ai/field-notes-design/
- Fixed timestep accumulator/interpolation: https://gamedev-canon.alekseiprikhodko.com/m01-game-loop.html
- Fixed timestep spiral/interpolation: https://learn.sharebox.app/game-engine-in-c/1-4/
- Mobile joystick/buttons/dash/telegraph example: https://neonluke.com/en/about
- Mobile two-thumb skill cluster/auto-aim: https://poke2darena.com/guides/how-to-play-controls/
