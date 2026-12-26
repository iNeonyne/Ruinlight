# Eclipsia — Game Mechanics Plan (Proposal)

Status (2026-12-26 next-gate cleanup): §11 decisions marked individually in §11 below — **applied:** repair-energy healing, neutral basic shards, level cap 50, free sanctuary respec, time-only death penalty, ult Ch.8 (to gdd-canon §§3.3/4.3/4.5/5.7/6.1 and handoff doc 03); **still open:** difficulty presets (§11.4, needs Neonyne approval — NOT applied); **deferred/trimmable proposal:** scope counts (§11.7). Enemy roles/telegraph/tokens implemented in ~/workspace/Eclipsia/Assets/Gameplay/Enemies/ with limits (no damage pricing — placeholder 1.0, no boss controller, no LOS model); attack/save/sanctuary/streaming modules implemented 2026-12-26 (see Implementation status below) — [integrator proof 2026-12-26: compile 6/6 (55 sources, 0 errors / 0 warnings), self-tests 954/954, EditMode 16/16 headless, mutations 5/5, streaming seam stall 0; headless only, no POCO/APK/Gate 1A claim]. Numbers are tuning data; where this proposal and code disagree, code wins and the discrepancy is flagged (§2).
Skills used: eclipsia_game_dev (combat/balance/VFX/story), level_design (open world), game_making_workflow (planning/roadmap). Coordinator + 4 parallel planners.

## Implementation status (2026-12-26)

Implemented in `~/workspace/Eclipsia` (repo `game/`), each with
framework-free self-tests; **[integrator proof 2026-12-26: compile 6/6 (55 sources, 0 errors / 0 warnings), self-tests 954/954, EditMode 16/16 headless, mutations 5/5, streaming seam stall 0]**
for all four — headless only, no POCO/APK/Gate 1A claim:

- **Attack** (§§2–3,5): `Assets/Core/Combat/` rules + `AttackChain`/
  `HitResolution`, `Assets/Gameplay/Combat/ElyraAttackVerb.cs`,
  `Assets/Gameplay/Enemies/` roles/tokens/brains.
- **Save** (§7): `Assets/Core/Save/` atomic, versioned, backup fallback.
- **Sanctuary** (§7): `Assets/Gameplay/Sanctuary/` discover/rest/
  fast-travel/death-return on stable IDs.
- **Streaming** (§8): `Assets/Core/Streaming/` residency authority +
  `Assets/Gameplay/Streaming/` adapter with fake loader; Addressables
  scene loader, persistent base scene and POCO residency trace remain.

Not yet: skills/ult verbs in gameplay, progression/trees (§6),
dungeons (§8), boss controllers, production art, Android packaging.
Enemy-module limits: no damage pricing (placeholder 1.0), no boss
controller, no LOS model — "implemented" above means roles/telegraph/
tokens/brains only, within those bounds.

## 0. Locked rules kept
Story-driven, **12-chapter working outline (not a lock — chapter count
is not a hard limit, Neonyne 2026-12-26; structure may change as the
story needs)**, no dialogue for now, isometric pixel, Unity Android 120 FPS render / 60 Hz sim, Elyra crystal shards, 3 skills + ult fixed elements, dash + soft auto-aim, NO parry/lock-on/stamina/gear/4th skill, death -> last sanctuary (gameplay only), everything scales, no dialogue/voice yet (see above).

## 1. Core loop
Moment: read telegraph -> dash/step-in -> 3-hit chain or skill -> reposition (1-3s).
Encounter: identify roles -> prioritise caster/kiter -> analyse weakness -> combo route (pack 20-40s, elite 45-75s, boss 120-180s).
Session: sanctuary -> 4-7 encounters -> next sanctuary, spend/respec/choose route (leg 8-12 min, session 20-40 min).
Chapter: new region/roles -> unlock -> boss -> world change (75-110 min).
Campaign route (simplified summary only — settled route is doc 06 /
gdd §24.8: West Ch.1–3 → South Ch.4–5 → East Ch.6 → North Ch.7 →
Inland Sea Ch.8 → West grave + church lands Ch.9 → East return Ch.10
via Kaizhar's dragon terms reopening the high pass → Center Ch.11–12;
the West→South→East→North→Center shorthand omits the Ch.9–10 returns
and must not be used for gating design), ~20-26h story.

## 2. Movement / dash / input
Run 5.2 u/s, **walk 3.2 u/s** (corrected 2026-12-26 to match code:
`Assets/Core/ElyraMetrics.cs` WalkSpeed 3.2 / RunSpeed 5.2, used by
live `ElyraController`; proposal previously said walk 2.6 — stale),
accel 90% in 90ms, stop 60-80ms, no sprint/stamina.
**Dash — code discrepancy, unresolved tune (code wins, integrator to
align before any feel verdict):** live controller uses ElyraMetrics
dash **2.6u / 0.16s**, cooldown 0.55s; combat timing module
`Assets/Core/Combat/DashRules.cs` still encodes dash **3.6u / 0.32s**,
i-frames 0.00–0.26s (ticks 0–15; proposal previously said ticks 2–15),
cooldown 0.55s, 1 charge (2 after Stormstep Ch6). Cooldown 0.55s and
1 charge agree; distance/duration do not. Until aligned, the playable
greybox dash is 2.6u/0.16s and DashRules numbers are the un-wired
combat-module tune — do not quote either as the settled spec alone.
Dash cancels basic recovery, not skill startup.
Soft auto-aim 65° cone, acquire <=4.5u, step-in <=0.55u. Input buffer:
120ms in live controller/ElyraMetrics, 200ms in DashRules (widened
there after audit; integrator to align) — priority dash>ult>skill>basic. Post-hit grace 0.5s. Clean dodge = passive gauge gain only, no perfect-dodge slow-mo/parry verb.

## 3. Combat numbers
Melee chain 90/100/140% ATK, total 70 ticks/1.17s, range 2.35u/120° finisher 2.75u/155°, hitstop 40/45/70ms local only.
| Skill | Unlock | CD | Damage | Effect |
|---|---|---:|---:|---|
| Dawnbrand Arc (Radiance) | Ch1 resonance | 5s | 2x110% ATK | combo starter, fastest analysis |
| Cinder Halo (Ember) | Ch2 protect Nia | 8s | 160% + Burn | knockback, projectile clear, 8% HP shield allies |
| Umbral Lance (Void) | Ch4 | 12s | 300% pierce | Mark +15% finisher damage |
| Eclipse Requiem (ult) | Ch8 memory | gauge 100 | 400% burst, 12s transform | +35% ATK, skills 2x CD speed, self-cost 8% HP floor 1 HP never lethal |
Combo routes: Dawnbrand->Umbral, Cinder->Dawnbrand, Umbral->Cinder, +gauge/repair.
Gauge fill 55-75s skilled, 90-120s average.
Weakness x1.35 / neutral x1.0 / resist x0.65, never immunity. Analysis thresholds 3 suspected / 8 confirmed / 15 exact, bestiary outside combat.
TTK: normal ~2.5s focused, pack 20-40s, elite 45-75s, story boss 120-180s, optional 150-240s. Normal hit taken 7-12% HP, heavy 16-22%, boss signature 22-30%, nothing one-shots at expected level. Telegraph floor 27 ticks (0.45s), big hits 39-60 ticks, <=6 live enemies, <=3 telegraphs.

## 4. Healing / repair — APPLIED (§11.1, 2026-12-26)
Decided: repair energy converter (was the recommended option). Hold repair 0.9s, spend 25 energy -> +18% HP +40 crystal integrity. Energy from kills/elites/clean dodge/combo/Aegis. Sanctuary full heal/repair. Separate pools: HP, integrity, repair energy, ult gauge, cooldowns. Alternative sanctuary-only HP would force shorter legs/weaker enemies.

## 5. Enemies / bosses
Roles = distinct answers: swarm, front-line, rusher, kiter, caster, shield, bruiser, support, summoner, sniper, elite modifier. Threat budget not count: standard pack 8-12 pts, peak 14-18, max 2 same-answer roles, max 1 support or summoner.
AI: Idle->Alert->Combat->Search->Return, attack tokens 1 Ch1 / 2 standard / 3 late, leash 16u, sanctuary no-aggro, reset restores enemy never boss/reward, chip exploit closed.
Bosses: Ch1 Remnant, Ch2 Gate-Widow (Cinder mid-fight), Ch3 Ashwing scripted Nia death, Ch4 Thornmother tethers lives, Ch5 Ashkar remnant/Aegis, Ch6 Drowned Counterweight Stoneheart+Stormstep spaced, Ch7 Morvain/Frostveil, Ch8 Echo trial no boss/Tidebound+Eclipse, Ch9 Corvin lives + Ashwing optional, Ch10 Ashkar normal god, Ch11 Thalor, Ch12 Aevon corpse finale order refuse->free->absorb->lose powers. Phase change changes answer, punish window survives, phase gates prevent skipping.
Difficulty presets Story/Standard/Relentless as slider bundles, assists never lock story/rewards, no hidden rubber-banding. **STILL OPEN (§11.4): needs Neonyne approval — not applied, not canon, do not build as decided.**

## 6. Progression
Level cap 50 **applied (§11.3)**, finale ~39 story pace (completionist 42-46). XP curve steady time-per-level, story grants ~40% so farming not required. Expected level end chapter: 6,9,12,15,18,21,24,27,30,33,36,39.
Materials only: Crystal Shards common, Resonant Cores uncommon, Divine Filaments rare never required. Tracks Integrity I-V, Form per skill 1-3 (verb change never element), Ultimate 1-3. Story player must choose, optional content completes.
Skill trees Offensive/Defensive/Mobility, 20 nodes each, ~44 points at L39, capstone per tree, free sanctuary respec **applied (§11.6)**, no core verb gated, CDR cap 35%.

## 7. Sanctuary / death / save
21 sanctuaries **deferred/trimmable proposal (§11.7, count not locked)** (West5 South5 East4 North4 Center3), spacing 350-550u, one before boss/region entry.
Attune sets respawn/autosave no respawn; Rest full heal/repair respawns regular enemies; fast travel discovered sanctuaries only, no respawn, cannot bypass story gate; cleanse corrupted permanent.
Death: time/position only **applied (§11.5)**, no XP/material loss, ult gauge 0, dungeon run lost but collected rewards kept, boss reset, analysis kept. Autosave + suspend save mobile.

## 8. Open world / dungeons
5 regions ring, ~650x540u each, POI every 120-180u (~30s), discovered-only map markers, diegetic gates never invisible walls.
Streaming cells 96u, 16u overlap, 3x3 resident + predictive, unload hysteresis, delta persistence stable IDs, POCO residency proof before art.
Dungeons: 12 entrances **deferred/trimmable proposal (§11.7)**, handcrafted rooms randomized arrangement, 7-16 rooms, 8-25 min, rare variants 5% depth>=2 unmarked, sanctuary-lite heal shrine no respawn point, seed locked retry same, rewards shards/cores/filament first clear.
Optional bosses 10 **deferred/trimmable proposal (§11.7)**, scale offset +3..+5, warning environmental, never gate story, filament + combo variant reward.

## 9. Story gating / unlock timeline
Ch1 Dawnbrand, Ch2 Cinder, Ch3 Severance limit then Nia dies, Ch4 Umbral, Ch5 Aegis, Ch6 Stoneheart then Stormstep spaced, Ch7 Frostveil, Ch8 Tidebound then Eclipse climax, Ch9-12 no new combat buttons mastery/personhood, Ch11 serve-then-open, Ch12 lose powers epilogue.
Gates visible diegetic: resonance/protection/severance/terrain/social/knowledge/memory/choice/loss. Fast travel/Stormstep cannot sequence-break. Side quests cap 2/region 10 total, optional never gates story.
Tutorial teach->develop->twist->combine, one verb per beat, 80% uncoached completion target, no tester stuck >3min on invisible boundary.

## 10. Acceptance / validation
Headless fixtures (**acceptance criteria, not results** — none of
these fixture outcomes are claimed proven here; the only run proof is
the integrator headless proof in the header: self-tests 954/954,
EditMode 16/16, mutations 5/5): telegraph floor, TTK/survival low/expected/high, dominance matrix no skill >60% share, AI tokens/leash/reset, strike integrity dash/cover, rare 5% seed sweep, scaling audit, economy income>=spend, zero-rare story completion.
Gate 1A: fresh save sanctuary->Dawnbrand->boss, POCO fluidity/controls/readability/FPS thermal, Neonyne verdict before scale-up.

## 11. Decision status (was: open decisions for Neonyne)
1. Between-sanctuary healing: repair-energy converter — **APPLIED 2026-12-26** (§4).
2. Basic shards neutral vs Radiance: neutral — **APPLIED 2026-12-26**.
3. Level cap 50 finale 39 vs cap 60: cap 50 — **APPLIED 2026-12-26** (§6).
4. Difficulty presets approve/defer: **STILL OPEN** — needs Neonyne approval; not applied (§5).
5. Death penalty time only vs material loss: time only — **APPLIED 2026-12-26** (§7).
6. Free respec, permanent crystal ranks: free sanctuary respec — **APPLIED 2026-12-26** (§6).
7. Sanctuary/dungeon/optional boss counts scope trim: **DEFERRED / trimmable proposal** — counts in §§7–8 are not locked.
8. Ult Ch8 confirmed (fix GDD Ch9 table), clean-dodge no slow-mo, interrupt points not poise: ult Ch.8 — **APPLIED 2026-12-26**; clean-dodge/interrupt rules as in §§2–3 combat rules.
