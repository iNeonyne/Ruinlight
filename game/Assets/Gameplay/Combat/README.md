# Eclipsia Gameplay — Combat verb (Framework V2, ticket A + CF-2 forms)

Elyra's attack verb: basic shard chain, hit resolution, damage pricing,
weakness, enemy HP/death. Pure C# rules in `Assets/Core/Combat`
(`AttackChain.cs`, `HitResolution.cs`, new in ticket A; stats/catalog/
cooldowns/telegraphs/TTK from ticket C are consumed, never forked) plus
the gameplay surface here (`ElyraAttackVerb.cs`). **No `UnityEngine`** in
either layer — the MonoBehaviour integrator feeds sim-tick facts and
reads results for presentation.

## Crystal forms (CF-2)

Dual Blades (Radiance, Ch.1) / Sword (Ember, Ch.2) / Scythe (Void,
Ch.4), each basic chain + 3 skills + form-enhancing ultimate (Ch.8);
canon `ruinlight-design/crystal-forms/DESIGN.md`. Skill/ult buttons
cast the current form's kit only. Switch = 0.35 s morph + 1 s switch
cooldown, cancels basic recovery only, no i-frames, denied while
casting/basic startup-active/orbiting/dashing/ult-locked (reason
shown, transient denials buffer 200 ms). Per-skill cooldowns persist
across forms and keep ticking; ult gauge shared; ultimate locks the
form 12 s. Gate 1A greybox = Dual Blades + Dawnbrand only (Form
button hidden). Verb owns `Forms`/`Unlocks`/`Cooldowns`;
`CombatLoop` owns geometry + lingering effects (burning ground,
Forgeheart aegis burst, Grave Orbit passes, Pale Harvest explosion,
step-in/Twinfall displacement via `CombatTickResult.Displacement`).

## The verb (basic chains per form)

| Form | Hits (AP ratios) | Ticks | Arc |
|---|---|---|---|
| Dual Blades | 60/60/70/120 | 55 (0.92 s) | 2.00 u, 110°, finisher 2.30/140, step-in |
| Sword | 90/100/140 | 70 (1.16 s) | 2.35 u, 120°, finisher 2.75/155 |
| Scythe | 110/120/170 | 87 (1.45 s) | 3.00 u, 200°, finisher pulls light enemies |

Tick splits/geometry are ASSUMPTION tuning summing to the priced
durations (`AttackChain.cs` header). A press
mid-swing is buffered 200 ms (12 ticks; held through all of recovery)
and chains **at recovery end** — mashing cannot beat the priced DPS;
dash/skill cancels out of recovery are the only shortening, the
ultimate never cancels a basic swing. Point-blank always hits. One
hit per target per swing, however often the swept arc is resolved.

## Casts (skills + ultimate, not instant)

| Cast | Startup/Recovery ticks | Strike |
|---|---|---|
| Dawnbrand Arc (Dual S1, CD 5 s) | 12 / 18 | 2 × 110% Radiance |
| Twinfall Cross (Dual S2, CD 7 s) | 10 / 20 | 3 × 80% + 3.2 u dash-through, no i-frames |
| Radiant Waltz (Dual S3, CD 10 s) | 14 / 24 | 5 × 55% radius 1.6 u + pull |
| Cinder Halo (Sword S1, CD 8 s) | 15 / 24 | 160% Ember + burn/knockback/projectile-clear + 8% ally shield |
| Emberfall Cleave (Sword S2, CD 9 s) | 20 / 28 | 220% cone + burning ground 40%/s 3 s |
| Forgeheart Aegis (Sword S3, CD 12 s) | 12 / 22 | 14% shield 5 s, bursts 120% + knockback |
| Umbral Lance (Scythe S1, CD 12 s) | 18 / 30 | 300% Void, pierce + mark (+15%/6 s) |
| Reaper's Toll (Scythe S2, CD 9 s) | 22 / 30 | 180% 360°, marked +50% and mark consumed |
| Grave Orbit (Scythe S3, CD 11 s) | 16 / 26 | orbiting blade 4 × 45%, walk-speed, no basic |
| Eclipse variants (gauge, Ch.8) | 10 / 24 | 400% burst, then 12 s +35%, 2× CD speed, form lock + variant effect |

`TryBeginCast`/`TryBeginUltimate` → Startup → `HitReady` tick →
`ResolveCast(...)` that same tick (else it fizzles) → Recovery.
Refusals spend nothing and set `LastRefusal` (locked / cooldown /
already casting / basic swinging / gauge). Only basic starts unlocked;
story code calls `Unlocks.Unlock(...)`. Dedup is per target per cast
(Dawnbrand still lands both hits; duplicate/late resolves deal
nothing). Cancels: skill → basic recovery; dash/ultimate → cast
recovery; nothing cancels startup; ultimate never cancels basic.
`LastHitstopTicks` after a resolve tells presentation how long to
freeze chain/cast (`TickCooldownsOnly`); numbers in `HitstopRules`.
Burn/mark tick via `EnemyVitals.TickStatus()` in the enemy loop.

## Pricing and weakness

One formula (`ElyraStats.Damage`); `DamagePricing` names its inputs in a
`DamageQuote` (verb, fixed element, affinity, raw, multiplier, final).
Weak ×1.35, resistant ×0.65, immune ×0. Weakness is elemental only —
the basic chain is always Neutral, so weakness is the reason to spend a
skill, not a mash bonus. Corruption is not an element and cannot appear
in an `AffinityProfile`. Eclipse +35% stacks multiplicatively and is
named in the quote. Enemy HP is authored from `TtkBalance` at realised
DPS/area level; `EnemyVitals` adds no hidden scaling, dies at 0 exactly
once, reports overkill, and healing never revives.

## Integration contract (per 60 Hz tick)

1. Buffer priority dash > ultimate > form > skill > basic (caller). Attack
   press → `PressAttack()`.
2. `Tick()` once (hitstop: `TickCooldownsOnly()` — swing freezes,
   cooldowns/Eclipse keep time, buffer expiry freezes with the swing).
3. While `Chain.IsHitWindowOpen`: `ResolveBasicSwing(origin, facing, AP,
   targets, results)` with current positions (swept arc, soft auto-aim
   facing snapped at startup by caller). Landed hits → fill repair/
   gauge at authored rates, presentation hitstop/flash/numbers.
4. Skill: `TryBeginCast(skill)` (auto-cancels basic recovery), tick
   to `HitReady`, then `ResolveCast(AP, allyMaxHp, targets, results,
   out hits, out shield, out effects)` into caller-selected targets
   (skill volume is gameplay geometry; size `results` for
   targets × HitCount). Grant `shield` to allies and clear enemy
   projectiles when `effects` flags say so — even on a whiff.
   Refusal = grey-flash via `LastRefusal`, never silent, no damage.
5. Ultimate: `TryBeginUltimate(gauge, health)` — full gauge, 8% max
   HP price at cast begin, 1 HP floor; burst + buff land on
   `ResolveCast`; refusal spends nothing.
6. `IAttackTarget.OnHit` is where the integrator calls
   `EnemyBrain.OnHit()` (interrupt points/aggro) and, on `Outcome.Died`,
   frees the encounter slot/attack token. Death/sanctuary →
   `ResetForSanctuary()`.

Assumptions (tuning, change in one place): point-blank radius 0.25 u +
target radius; cast startup/recovery ticks, burn/mark/knockback and
hitstop values are labelled ASSUMPTION in Core (plan prices damage,
cooldowns and effects, not cast locks).

## Tests

`AttackSelfTests.RunAll()` (Core) + `AttackVerbSelfTests.RunAll()`
(here), framework-free, empty list = pass. Headless, no Unity:

```sh
Assets/Gameplay/Combat/run-headless-tests.sh   # dotnet, or mcs+mono
```

Exit 2 means no C# compiler on the machine (tests not run — say so,
never imply a pass). Also wire both `RunAll()`s into EditMode tests.
