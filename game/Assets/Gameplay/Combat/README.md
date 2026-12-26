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
| 1 | 4 / 5 / 9 | 0.42 | 2.35 u, 120° |
| 2 | 5 / 6 / 10 | 0.48 | 2.35 u, 120° |
| 3 finisher | 7 / 8 / 16 | 0.72 | 2.75 u, 155° |

70 ticks total = 1.167 s for 1.62 AP (the priced chain). A press
mid-swing is buffered 120 ms (7 ticks) and chains **at recovery end** —
mashing cannot beat the priced DPS; dash/skill cancels out of recovery
are the only shortening, the ultimate never cancels a basic swing.
Point-blank always hits. One hit per target per swing, however often
the swept arc is resolved during the active window.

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
4. Skill: check `TryCancelBasic(Skill)` if a swing is live, then
   `TryCastSkill(...)` into caller-selected targets (skill volume is
   gameplay geometry). Refusal = grey-flash, never silent, no damage.
   Cinder shield amount is returned for Elyra's `HealthState`.
5. Ultimate: `TryActivateUltimate(gauge, health)` — full gauge, 8% max
   HP price, 1 HP floor, +35%/12 s; refusal spends nothing.
6. `IAttackTarget.OnHit` is where the integrator calls
   `EnemyBrain.OnHit()` (interrupt points/aggro) and, on `Outcome.Died`,
   frees the encounter slot/attack token. Death/sanctuary →
   `ResetForSanctuary()`.

Assumptions (tuning, change in one place): point-blank radius 0.25 u +
target radius; buffer-only chaining (press must land within 120 ms of
recovery end — widen to a recovery-length chain window if playtest
reads it as dropped inputs; priced duration is unaffected either way).

## Tests

`AttackSelfTests.RunAll()` (Core) + `AttackVerbSelfTests.RunAll()`
(here), framework-free, empty list = pass. Headless, no Unity:

```sh
Assets/Gameplay/Combat/run-headless-tests.sh   # dotnet, or mcs+mono
```

Exit 2 means no C# compiler on the machine (tests not run — say so,
never imply a pass). Also wire both `RunAll()`s into EditMode tests.
