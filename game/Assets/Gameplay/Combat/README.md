# Eclipsia Gameplay — Combat verb (Framework V2, ticket A)

Elyra's attack verb: basic shard chain, hit resolution, damage pricing,
weakness, enemy HP/death. Pure C# rules in `Assets/Core/Combat`
(`AttackChain.cs`, `HitResolution.cs`, new in ticket A; stats/catalog/
cooldowns/telegraphs/TTK from ticket C are consumed, never forked) plus
the gameplay surface here (`ElyraAttackVerb.cs`). **No `UnityEngine`** in
either layer — the MonoBehaviour integrator feeds sim-tick facts and
reads results for presentation.

## The verb

| Hit | Startup/Active/Recovery (ticks @60 Hz) | AP ratio | Arc |
|---|---|---|---|
| 1 | 4 / 5 / 9 | 0.90 | 2.35 u, 120° |
| 2 | 5 / 6 / 10 | 1.00 | 2.35 u, 120° |
| 3 finisher | 7 / 8 / 16 | 1.40 | 2.75 u, 155° |

70 ticks total = 1.167 s for 3.30 AP (the priced chain). A press
mid-swing is buffered 200 ms (12 ticks; held through all of recovery)
and chains **at recovery end** — mashing cannot beat the priced DPS;
dash/skill cancels out of recovery are the only shortening, the
ultimate never cancels a basic swing. Point-blank always hits. One
hit per target per swing, however often the swept arc is resolved.

## Casts (skills + ultimate, not instant)

| Cast | Startup/Recovery ticks | Strike |
|---|---|---|
| Dawnbrand (CD 5 s) | 12 / 18 | 2 × 110% Radiance |
| Cinder Halo (CD 8 s) | 15 / 24 | 160% Ember + burn/knockback/projectile-clear + 8% ally shield |
| Umbral Lance (CD 12 s) | 18 / 30 | 300% Void, pierce + mark (+15%/6 s) |
| Eclipse Requiem (gauge) | 10 / 24 | 400% burst, then +35% damage & 2× cooldown speed, 12 s |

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

1. Buffer priority dash > ultimate > skill > basic (caller). Attack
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
