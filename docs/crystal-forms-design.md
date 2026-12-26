# Crystal Forms — Dual Blades / Sword / Scythe (Neonyne decision, 2026-12-26)

Neonyne: "For the combat I want different forms (weapon types) each with
3 skills and the ultimate that enhance them. Visual they look like the
crystal shards made them. For start make a Dual blade, sword, scythe."
Follow-up: "Placeholder art only for forms."

This **supersedes** the old loadout canon ("exactly 3 normal skills + 1
ultimate", "never manual weapon switching", Dawnbrand=greatblade /
Cinder=ring / Umbral=spear-bow forms). Everything not named here stays:
fixed element per skill, individual cooldowns, repair energy and ult
gauge separate, ult self-damage never below 1 HP, no conventional gear,
no guard/parry/lock-on/stamina, corruption is not an element, white
crystals (§26), 200 ms buffer, 60 Hz sim, soft auto-aim, dash.

## Core rule

- Elyra's floating white crystal shards **assemble into a weapon form**.
  Three forms to start; more forms are future decisions, not assumed.
- **Form = playstyle + element identity.** Each form has its own basic
  chain, **3 skills** (all of the form's element) and **1 ultimate that
  enhances that form**.
- HUD unchanged in count: basic, dash, **3 skill buttons, 1 ultimate
  button**, plus one **Form button**. Skill/ult buttons show the current
  form's kit. No fourth skill button.
- **Switching:** tap Form button cycles unlocked forms (hold = radial
  later if needed). Morph takes **0.35 s (21 ticks)**: shards break apart,
  orbit Elyra, reassemble. Switching cancels basic-attack recovery only;
  it never cancels skill startup, never grants i-frames, and has a
  **1.0 s switch cooldown** so it is a commitment, not a dodge.
- **Cooldowns are per skill and persist across forms** — switching never
  resets or pauses another form's cooldowns (no rotation exploit; they
  keep ticking). Ult gauge is shared across forms.
- **Ultimate locks the form** for its 12 s duration: the enhanced form
  is the point. Switching is denied (HUD shows why) until it ends.
- Basic chains stay **element-neutral** (existing decision); weakness
  play is choosing the form whose skills hit the weakness. Basic chain
  shape/speed/reach differ per form (below).
- Skill-tree nodes may modify a form/skill but never change an element,
  add a button, or gate story progress. Major abilities (Aegis Bloom,
  Stoneheart, Stormstep, Frostveil, Tidebound, Severance) stay as-is:
  combo-route/passive additions, not form skills.

## Unlock order (story beats unchanged)

| Form | Element | Unlock | Beat |
|---|---|---|---|
| **Dual Blades** | Radiance | Ch.1 | Dawnbrand resonance at first sanctuary (existing beat) |
| **Sword** | Ember | Ch.2 | Cinder Halo first protection choice for Nia (existing beat) |
| **Scythe** | Void | Ch.4 | Umbral Lance beat, Kingdom of Dust (existing beat) |
| Ultimates (all 3) | Eclipse | Ch.8 | Eclipse Requiem memory climax (existing beat) |

A form unlock grants its basic chain + Skill 1 immediately; Skill 2 and
Skill 3 unlock by crystal upgrade / skill-tree milestones in the same
arc (exact nodes = progression ticket), so the player learns one verb at
a time. Until Ch.2 there is one form and the Form button is hidden.
Dawnbrand Arc / Cinder Halo / Umbral Lance keep their names, elements,
cooldowns and numbers — they become Skill 1 of their form.

## The three forms

Numbers are tuning data (AP = attack power), priced against the existing
kit (basic 90/100/140, Dawnbrand 2×110 CD5, Cinder 160 CD8, Umbral 300
CD12, Eclipse 400 burst + 12 s +35% / 2× cooldown speed). Startup/
recovery in 60 Hz ticks. Cancel rule for all skills: dash/ult cancel
recovery only, nothing cancels startup (existing).

### 1. Dual Blades — Radiance — fast, mobile, single-target

Visual: shards split into **two short white crystal blades** floating at
her hands, each visibly made of 3–4 separated shard segments with gaps;
warm white-gold Radiance edge light. Fast alternating slashes, small
arcs, step-in on every hit. Weakness: short reach, poor crowd control.

- Basic chain (4 hits, 0.92 s): 60 / 60 / 70 / 120% AP, finisher crosses
  both blades. Fastest chain, builds ult gauge fastest per hit.
- **S1 Dawnbrand Arc** (existing): 2×110% AP, CD 5 s, startup 12 /
  recovery 18. Two crossing Radiance arcs, combo starter, analysis
  builds fastest on Radiance hits.
- **S2 Twinfall Cross**: 3×80% AP, CD 7 s, startup 10 / recovery 20.
  Elyra dashes through the soft-aim target (fixed 3.2u, no i-frames)
  striking on pass, then both blades return through it. Reposition +
  damage; passing through a telegraph still hurts — it is not a dodge.
- **S3 Radiant Waltz**: 5×55% AP, CD 10 s, startup 14 / recovery 24.
  Spinning orbit of both blades around Elyra, small radius (1.6u),
  pulls light enemies slightly inward. Her only dual-blade crowd tool;
  deliberately weaker per target than Sword AoE.
- **Ultimate — Eclipse Requiem: Twin Seraphim.** 400% burst (both
  blades cross in an X of light), then 12 s enhanced: +35% damage, 2×
  cooldown speed (existing Eclipse rules), **phantom third/fourth
  blades** mirror every basic hit at 40% AP, dash cooldown halved,
  step-in range +50%. Shard wings manifest (existing Eclipse visual).

### 2. Sword — Ember — balanced, wide arcs, protection

Visual: shards stack into **one long white crystal sword** — segmented
blade with visible seams, shard crossguard, floating just off her hand
(telekinetic grip, never a physical hilt). Ember-orange edge glow only
on skills/ult; idle blade stays white. Medium speed, widest safe arcs.

- Basic chain (3 hits, 1.16 s, existing numbers): 90 / 100 / 140% AP.
- **S1 Cinder Halo** (existing): 160% AP, CD 8 s, startup 15 /
  recovery 24, burn 60% over 3 s, knockback, projectile-clear, 8% ally
  shield 6 s. Shards briefly leave the sword to form the halo ring,
  then reassemble — the form visibly lends its shards.
- **S2 Emberfall Cleave**: 220% AP, CD 9 s, startup 20 / recovery 28.
  Overhead cleave, cone in front (2.4u), leaves a burning line on the
  ground 3 s (40% AP/s, refresh never stacks). Slow, committed, her
  best frontal AoE.
- **S3 Forgeheart Aegis**: 120% AP, CD 12 s, startup 12 / recovery 22.
  Sword plants point-down, shard shield dome for Elyra + allies in
  2.2u: 14% max-HP shield 5 s; when the shield breaks or expires it
  bursts for the 120% and knocks back. Protection verb, no parry timing.
- **Ultimate — Eclipse Requiem: Cinder Sovereign.** 400% burst (sword
  becomes a greatblade of stacked shards, ground eruption), then 12 s:
  +35%, 2× cooldown speed, every basic/skill arc leaves burning ground
  (Emberfall rule), shields granted +50% stronger, knockback immunity
  (not damage immunity). Shard wings manifest.

### 3. Scythe — Void — slow, huge arcs, mark and harvest

Visual: shards curve into a **crescent scythe blade** of overlapping
white shard segments on a segmented shard shaft; Void indigo-black edge
with a white rim — never corruption purple. Longest reach, slowest
swings, hits everything in the arc. Weakness: long recovery, poor vs
fast single targets.

- Basic chain (3 hits, 1.45 s): 110 / 120 / 170% AP, wide 200° arcs,
  finisher pulls light enemies toward Elyra.
- **S1 Umbral Lance** (existing): 300% AP, CD 12 s, startup 18 /
  recovery 30, pierce + mark (+15% taken, 6 s). Scythe throws a
  crescent shard-lance down the lane; blade regrows from orbiting shards.
- **S2 Reaper's Toll**: 180% AP, CD 9 s, startup 22 / recovery 30.
  Full 360° harvest sweep (2.6u); marked enemies take +50% from this
  hit and the mark is consumed. The mark payoff verb.
- **S3 Grave Orbit**: 4×45% AP, CD 11 s, startup 16 / recovery 26.
  Scythe blade detaches and orbits Elyra twice (2.4u radius) while she
  can move at walk speed; each pass can hit each enemy once. Area
  denial while repositioning; Elyra cannot basic-attack during it.
- **Ultimate — Eclipse Requiem: Pale Harvest.** 400% burst (giant
  crescent sweep, marks every enemy hit), then 12 s: +35%, 2× cooldown
  speed, arcs +40% radius, marked enemies explode on death for 150% AP
  Void to neighbours and spread the mark, Reaper's Toll no longer
  consumes marks. Shard wings manifest.

## Balance guardrails

- Form DPS parity target ±10% on a training dummy over 60 s including
  skills; identity comes from shape/range/utility, not raw output.
- No form is mandatory: every boss is beatable in any unlocked form;
  weakness (×1.35) rewards switching, resistance (×0.65) never walls.
  Nothing is immune (existing).
- Switching is for weakness/utility, priced by 0.35 s morph + 1 s switch
  cooldown; cooldown persistence kills rotation-for-cooldowns.
- Telegraph fairness unchanged: ≤6 enemies, ≤3 telegraphs, player
  skills never obscure enemy telegraphs (VFX budget per form).
- Scope: 3 forms × (basic + 3 skills + ult) is the cap until Neonyne
  approves a 4th form; placeholder art only for now (Neonyne), production
  form art follows the identity-sheet/turnaround gate like Elyra herself.

## Implementation state

- Code data: `Assets/Core/Combat/CrystalForms.cs` (pure rules) + self-tests.
- Placeholder art: `~/workspace/your_files/crystal-forms-placeholder/`
  (labelled PLACEHOLDER, not production, not Final Assets).
- CombatLoop/HUD wiring done in ticket CF-2 (2026-12-26): Form button
  (hidden until 2nd form), 0.35 s morph + 1 s switch cooldown, per-form
  basic chains/kits, cooldown persistence, shared gauge, 12 s ult form
  lock, locked reasons, placeholder white-crystal visuals only.
  Gate 1A-Greybox remains Dual Blades + Dawnbrand only. Headless proof:
  `Tools/run_self_tests.sh` (CrystalFormWiringSelfTests) + validators;
  POCO touch/feel verdict still owed.
