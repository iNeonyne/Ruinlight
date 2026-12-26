# Eclipsia Core — Combat rules (Framework V2, ticket C)

Pure C# combat rules: **no `UnityEngine`, no presentation, no save format,
no story text.** Gameplay owns movement/collision/aim/AI/spawning and calls
these rules on the fixed 60 Hz sim tick; presentation interpolates and
draws what the sim decided. Namespace: `Eclipsia.Core.Combat`.

Numbers are the **applied mechanics tune** (gdd-canon, 2026-12-26),
to be confirmed by playtest — tuning data, not locked canon. Rules context: `eclipsia_game_dev` skill,
`encounters-balance-merge.md` + `design-specs.md` combat table.

## Files

| File | Owns |
|---|---|
| `CombatTypes.cs` | `Element` (corruption is **not** an element), `SkillId`, `Affinity`, tiers, `CombatClock` (60 Hz, tick-derived seconds) |
| `ElyraStats.cs` | Level scaling, affinity damage, `HealthState` (HP+shield), repair-energy and ultimate-gauge pools |
| `SkillDefinitions.cs` | Fixed kit catalog, independent `SkillCooldowns`, `EclipseState`, `ShieldTimer` |
| `DashRules.cs` | Dash timing/i-frames/cooldown state machine, perfect-dodge window |
| `TelegraphRules.cs` | Windups, `TelegraphSpec`/`TelegraphInstance` (never shorten), strike-once `Strike`, `EncounterBudget` caps |
| `TtkBalance.cs` | TTK bands, nominal/realised/rotation DPS, enemy-HP derivation, survival margin, dominance severity |
| `CombatValidator.cs` | Headless table contract — a failure blocks the tuning change |
| `CombatSelfTests.cs` | Framework-free `RunAll()`; empty list = pass. Wire into EditMode tests |

## The numbers

**Elyra:** L1 HP 1000, AP 100; HP ×1.05 and AP ×1.045 per level, cap 50
(L10 ≈ 1551 HP / 148.6 AP, L25 ≈ 3225 / 287.6, L50 ≈ 10921 / 864.4).
Everything scales: enemy HP/damage scale with area level alongside AP, so
TTK bands below are level-relative, not absolute HP values.

| Verb | Element | Cooldown | Effect |
|---|---|---|---|
| Basic chain | — | swing-paced | 0.42 + 0.48 + 0.72 = **1.62 AP over 1.16 s** (1.397 AP/s) |
| Dawnbrand | Radiance (fixed) | 5 s | **1.60 AP** (0.320 AP/s on cooldown) |
| Cinder Halo | Ember (fixed) | 9 s | **1.10 AP** (0.122 AP/s) + **12% shield** |
| Umbral Lance | Void (fixed) | 13 s | **2.60 AP** (0.200 AP/s) |
| Eclipse Requiem (ult) | — (buff) | gauge-gated | **+35% damage for 12 s**, costs **8% HP, never below 1 HP** |

Affinity: weak **×1.35**, resistant **×0.65**, immune ×0. No node may change
an element or add a fourth skill button; the validator enforces the fixed
elements and refuses a fourth element.

**Dash:** 3.6 u over 0.32 s (11.25 u/s), i-frames 0.04–0.26 s, cooldown
0.55 s, 1 charge. Tick quantisation at 60 Hz: i-frames live on elapsed
ticks 3–15 (0.050–0.250 s), movement ends at tick 20, ready again at
tick 33. Input buffer 120 ms, perfect-dodge window last 90 ms (buffer
storage and slow-mo are gameplay/presentation).

**Repair:** 25 crystal-repair energy = 18% of max HP. Cooldowns, repair
energy and the ultimate gauge are three separate pools, always.

**Telegraphs & caps:** windups light 0.45 / standard 0.60 / heavy 0.85 /
signature 1.05 s (shapes: circle/cone/line/ring; salience rises with tier,
colour never carries the meaning alone). Max **6** live enemies, **3**
simultaneous telegraphs, attack tokens **1** (Ch.1) / **2** (standard) /
**3** (late). Threat budget by pack kind: standard pack **8–12** pts,
peak pack **14–18** pts (applied mechanics, gdd-canon §5.7; reconciled
at Framework V2 integration — `TelegraphRules` is the single source,
Gameplay/Enemies references it). A committed telegraph is **never shortened**
(boss phase changes queue the next attack), no attack resolves during its
own telegraph, and a strike resolves **exactly once** — dashing through it
consumes it, so i-frames ending inside the volume cannot cause a late hit.
Wall-blocked lanes report `WallStopped` so telegraph/VFX shorten to match.

## TTK bands and derived enemy HP

Bands (seconds at intended level): fodder 1.5–2.5, standard 4–6,
bruiser 9–14, elite 18–30, boss 90–150.

Judge by **realised DPS** = nominal × hit rate × offensive uptime × average
targets (`TtkBalance.RealisedDps`), never sheet DPS. At L1, sheet basic DPS
is 139.7 and the all-skills-on-cooldown rotation upper bound is 203.9
(single target, neutral, no cast-lock/uptime loss — real fights land below
it). Enemy HP that lands in band at L1:

| Tier | HP @ basic DPS 139.7 | HP @ rotation upper 203.9 |
|---|---:|---:|
| Fodder | 209–349 | 306–510 |
| Standard | 559–838 | 816–1223 |
| Bruiser | 1257–1955 | 1835–2854 |
| Elite | 2514–4190 | 3670–6116 |
| Boss | 12569–20948 | 18349–30582 |

Author enemy HP from the realised DPS you expect in that encounter (a
movement-forcing enemy needs less nominal HP for the same felt TTK), then
check survival margin = expected time-to-die ÷ expected clear time:
≤1 is set up to die, boss tightest but above 1, ordinary comfortable.
Rare variants replace threat budget, never add on top.

Skill-value note for dominance audits: Dawnbrand is the best sustained
damage line (0.320 AP/s), Umbral is burst/punish (2.60 AP in one hit),
Cinder trades damage for the shield (value = damage prevented, discounted
for expiry). Each must stay the right answer somewhere; >60% damage share
is [P1], >80% is [P0] (`TtkBalance.ClassifyDamageShare`).

## Assumptions (proposal shorthand, decided here — change in one place)

1. **Eclipse "12 s" = buff duration**, not cooldown. The ult is
   gauge-gated (skilled fill ~45–75 s), so a 12 s cooldown would never bind.
2. **Ult self-damage = 8% of max HP** (predictable price), clamped at the
   1 HP floor, bypasses shield. The floor makes ult-at-near-death cheap —
   deliberate and priced; if playtest shows hoarding-until-1-HP, add a
   minimum effective cost rather than making it lethal (never lethal).
3. **Cinder shield = 12% of max HP for 6 s** (proposal gives no basis or
   lifetime). 6 s < 9 s cooldown, so it can never be permanently up.
   Re-casting refreshes the timer; shield HP stacks via `HealthState`.
4. **Dash cooldown from dash start** (ready 0.23 s after the dash ends).
5. **Repair-energy and ult-gauge caps = 100** (proposal gives prices, not
   caps). Overflow is wasted and reported, never silently converted.
   Gauge fill rates are authored by gameplay, not invented here.
6. Survival-margin verdict thresholds (<1.5 tight, >3 trivial) and the
   0.38 s absolute windup floor are starting audit values from the skill
   docs, recalibrate from telemetry.

## Integration contract

Per 60 Hz tick, gameplay: consumes buffered input → `TryStart`/`TryCast`
(refusal = grey-flash/sound, never silent) → advances `DashState`,
`SkillCooldowns`, `EclipseState`, `ShieldTimer`, telegraphs → sweeps
strikes (`Strike.TryConsume` with overlap/i-frame/wall facts from
collision) → applies `ElyraStats.Damage` / `HealthState`. Acquire
`EncounterBudget` slots before spawning or telegraphing; refusal means
stagger, never breach. On death/sanctuary: reset dash, cooldowns, eclipse,
shield, budget. Presentation never writes back into these rules.

Not here, by design: movement/collision/soft-aim, enemy AI, combo routes,
skill trees/crystal nodes, save format, VFX/audio/UI. Those tickets consume
this folder; they do not fork its numbers (one central source for
timing/damage/cooldown values).
