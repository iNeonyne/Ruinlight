# Eclipsia Core — Combat rules (Framework V2, ticket C)

Pure C# combat rules: **no `UnityEngine`, no presentation, no save format,
no story text.** Gameplay owns movement/collision/aim/AI/spawning and calls
these rules on the fixed 60 Hz sim tick; presentation interpolates and
draws what the sim decided. Namespace: `Eclipsia.Core.Combat`.

Numbers are the **mechanics-plan tune** (audit-aligned 2026-12-26),
to be confirmed by playtest — tuning data, not locked canon. Rules context: `eclipsia_game_dev` skill,
`encounters-balance-merge.md` + `design-specs.md` combat table.

## Files

| File | Owns |
|---|---|
| `CombatTypes.cs` | `Element` (corruption is **not** an element), `SkillId`, `Affinity`, tiers, `CombatClock` (60 Hz, tick-derived seconds) |
| `ElyraStats.cs` | Level scaling, affinity damage, `HealthState` (HP+shield), repair-energy and ultimate-gauge pools |
| `SkillDefinitions.cs` | Fixed kit catalog (damage/effects/cast ticks), `SkillUnlocks`, independent `SkillCooldowns`, `EclipseState`, `ShieldTimer` |
| `AttackChain.cs` | Basic chain phases/buffer/cancels, `HitstopRules` |
| `HitResolution.cs` | Damage pricing/quotes, arc test, dedup registry, `EnemyVitals` (burn/mark status) |
| `DashRules.cs` | Dash timing/i-frames/cooldown state machine (no perfect dodge - rejected) |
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
| Basic chain | — | swing-paced | 90% + 100% + 140% = **3.30 AP over 1.16 s** (2.845 AP/s) |
| Dawnbrand | Radiance (fixed) | 5 s | **2 × 110% AP** (0.440 AP/s on cooldown), cast 12/18 ticks |
| Cinder Halo | Ember (fixed) | 8 s | **160% AP** (0.200 AP/s) + burn + knockback + projectile-clear + **8% ally shield**, cast 15/24 |
| Umbral Lance | Void (fixed) | 12 s | **300% AP** (0.250 AP/s), pierce + mark, cast 18/30 |
| Eclipse Requiem (ult) | — (burst+buff) | gauge-gated | **400% burst**, then **+35% damage and 2× cooldown speed for 12 s**, costs **8% HP, never below 1 HP**, cast 10/24 |

Skills/ultimate are **casts, not instant**: startup ticks → one
hit-ready tick (strike resolves, deduped per target per cast) →
recovery ticks. Skill cancels basic recovery; dash/ultimate cancel
cast recovery only; nothing cancels startup; ultimate never cancels a
basic swing. Only the basic chain starts unlocked (`SkillUnlocks`;
story unlocks Dawnbrand → Cinder → Umbral → Eclipse). Cast ticks,
burn (60% AP/3 s), knockback (1.2 u) and mark (+15%/6 s) are labelled
ASSUMPTION tuning in `SkillCatalog` - the plan prices the rest.
**Hitstop** (`HitstopRules`): basic 2 ticks, finisher 4, skill 3,
ultimate burst 6, +1 weakness, +2 kill, cap 8; whiffs never hitstop.

Affinity: weak **×1.35**, resistant **×0.65**, immune ×0. No node may change
an element or add a fourth skill button; the validator enforces the fixed
elements and refuses a fourth element.

**Dash:** 3.6 u over 0.32 s (11.25 u/s), i-frames **0.00–0.26 s**
(start on the dash-start tick - the old 0.04 s start quantised to
tick 3 and ate impact-tick dashes), cooldown 0.55 s, 1 charge. Tick
quantisation at 60 Hz: i-frames live on elapsed ticks 0–15
(0.000–0.250 s), movement ends at tick 20, ready again at tick 33.
Input buffer widened to **200 ms**; chain buffer 12 ticks and held
through recovery. **No perfect-dodge mechanic** (rejected) - dashing
through a strike consumes it. Buffer storage is gameplay's; note
`ElyraMetrics.InputBufferSeconds` still says 0.120 outside combat.

**Repair:** 25 crystal-repair energy = 18% of max HP. Cooldowns, repair
energy and the ultimate gauge are three separate pools, always.

**Telegraphs & caps:** windups light 0.45 / standard 0.60 / heavy 0.85 /
signature 1.05 s (shapes: circle/cone/line/ring; salience rises with tier,
colour never carries the meaning alone). Damage is authored as **% of
Elyra's max HP in a per-tier band** (ASSUMPTION values): light 4–8%,
standard 8–14%, heavy 14–22%, signature 22–35%.
`TelegraphSpec.ProposalPercent(...)` + `ValidateAgainst(maxHp)` is the
content gate; legacy absolute-damage specs still validate (greybox
placeholders) but fail `ValidateAgainst` - migrate authored attacks. Max **6** live enemies, **3**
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
is 284.5 and the all-skills-on-cooldown rotation upper bound is 373.5
(single target, neutral, no cast-lock/uptime loss, burn excluded — real
fights land below it). Enemy HP that lands in band at L1:

| Tier | HP @ basic DPS 284.5 | HP @ rotation upper 373.5 |
|---|---:|---:|
| Fodder | 427–711 | 560–934 |
| Standard | 1138–1707 | 1494–2241 |
| Bruiser | 2560–3983 | 3362–5229 |
| Elite | 5121–8534 | 6723–11205 |
| Boss | 25603–42672 | 33615–56025 |

Author enemy HP from the realised DPS you expect in that encounter (a
movement-forcing enemy needs less nominal HP for the same felt TTK), then
check survival margin = expected time-to-die ÷ expected clear time:
≤1 is set up to die, boss tightest but above 1, ordinary comfortable.
Rare variants replace threat budget, never add on top.

Skill-value note for dominance audits: Dawnbrand is the best sustained
damage line (0.440 AP/s), Umbral is burst/punish (3.00 AP pierce+mark),
Cinder trades damage for burn/knockback/projectile-clear/shield (value =
damage prevented + space, discounted for expiry). Each must stay the right answer somewhere; >60% damage share
is [P1], >80% is [P0] (`TtkBalance.ClassifyDamageShare`).

## Assumptions (proposal shorthand, decided here — change in one place)

1. **Eclipse "12 s" = buff duration**, not cooldown. The ult is
   gauge-gated (skilled fill ~45–75 s), so a 12 s cooldown would never bind.
2. **Ult self-damage = 8% of max HP** (predictable price), clamped at the
   1 HP floor, bypasses shield. The floor makes ult-at-near-death cheap —
   deliberate and priced; if playtest shows hoarding-until-1-HP, add a
   minimum effective cost rather than making it lethal (never lethal).
3. **Cinder shield = 8% of each ally's max HP for 6 s** (plan gives the
   8%, no lifetime). 6 s < 8 s cooldown, so it can never be permanently
   up. Re-casting refreshes the timer; shield HP stacks via `HealthState`.
4. **Dash cooldown from dash start** (ready 0.23 s after the dash ends).
5. **Repair-energy and ult-gauge caps = 100** (proposal gives prices, not
   caps). Overflow is wasted and reported, never silently converted.
   Gauge fill rates are authored by gameplay, not invented here.
6. Survival-margin verdict thresholds (<1.5 tight, >3 trivial) and the
   0.38 s absolute windup floor are starting audit values from the skill
   docs, recalibrate from telemetry.

## Integration contract

Per 60 Hz tick, gameplay: consumes buffered input → dash/verb verbs
(refusal = grey-flash/sound, never silent) → advances `DashState`,
verb (cooldowns at Eclipse speed, cast/chain), `ShieldTimer`,
telegraphs, enemy `TickStatus()` (burn/mark) → sweeps strikes
(`Strike.TryConsume` with overlap/i-frame/wall facts from collision)
→ applies `ElyraStats.Damage` / `HealthState`. Acquire
`EncounterBudget` slots before spawning or telegraphing; refusal means
stagger, never breach. On death/sanctuary: reset dash, cooldowns, eclipse,
shield, budget (unlocks persist). Presentation never writes back.

Not here, by design: movement/collision/soft-aim, enemy AI, combo routes,
skill trees/crystal nodes, save format, VFX/audio/UI. Those tickets consume
this folder; they do not fork its numbers (one central source for
timing/damage/cooldown values).
