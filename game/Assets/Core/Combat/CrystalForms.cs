// Crystal forms: Elyra's floating white crystal shards assemble into a
// weapon form (Neonyne decision, 2026-12-26). Decided design and exact
// numbers: ruinlight-design/crystal-forms/DESIGN.md. Pure rules, no
// UnityEngine; wired into ElyraAttackVerb/CombatLoop/HUD by ticket CF-2
// (form switching, morph, per-form kits, unlock gating). Nothing here
// reads input, moves Elyra, or draws anything.
//
// This supersedes the old fixed loadout ("exactly 3 skills + ultimate",
// "never manual weapon switching"): each form has its own element-neutral
// basic chain, 3 skills of the form's fixed element, and 1 ultimate that
// enhances that form. Dawnbrand Arc / Cinder Halo / Umbral Lance keep
// their names, elements, cooldowns and numbers and become Skill 1 of
// their form - their definitions below are built FROM SkillCatalog, not
// re-typed, so the two tables cannot drift. Eclipse Requiem's burst,
// +35%, 2x cooldown speed and 12 s are likewise reused for all three
// ultimate variants. "Eclipse" is the ultimate's name, not a fourth
// element: ultimates keep Element.None, exactly as SkillCatalog does
// (CombatValidator refuses a fourth element; corruption is not one).
//
// Switching: morph 0.35 s (21 ticks), then a 1.0 s switch cooldown.
// Switching cancels basic-attack recovery only, never skill startup, and
// grants no i-frames (gameplay enforces the cancels; FormState owns the
// timers and the denial reasons the HUD shows). The ultimate locks the
// form for its 12 s. Skill cooldowns are per skill and PERSIST across
// forms: switching never resets or pauses another form's cooldowns, they
// keep ticking (FormSkillCooldowns below is form-blind on purpose). The
// ultimate gauge stays shared across forms (ElyraStats, unchanged).
using System;
using System.Collections.Generic;

namespace Eclipsia.Core.Combat
{
    /// <summary>The three crystal forms. More forms are a future decision, not assumed.</summary>
    public enum FormId
    {
        DualBlades = 0, // Radiance, Ch.1, fast/mobile/single-target
        Sword = 1,      // Ember, Ch.2, balanced/wide arcs/protection
        Scythe = 2,     // Void, Ch.4, slow/huge arcs/mark and harvest
    }

    /// <summary>
    /// The 9 form skills plus the 3 ultimate variants. Order is form-major
    /// (Dual Blades skills, Sword skills, Scythe skills, then ultimates in
    /// form order) and is load-bearing for the catalog table; append only.
    /// Stable string IDs live in CrystalFormCatalog.StableId(FormSkillId).
    /// </summary>
    public enum FormSkillId
    {
        // Dual Blades (Radiance)
        DawnbrandArc = 0,    // S1, legacy SkillId.Dawnbrand
        TwinfallCross = 1,   // S2
        RadiantWaltz = 2,    // S3
        // Sword (Ember)
        CinderHalo = 3,      // S1, legacy SkillId.CinderHalo
        EmberfallCleave = 4, // S2
        ForgeheartAegis = 5, // S3
        // Scythe (Void)
        UmbralLance = 6,     // S1, legacy SkillId.UmbralLance
        ReapersToll = 7,     // S2
        GraveOrbit = 8,      // S3
        // Ultimate variants (Eclipse Requiem, Ch.8, gauge-gated)
        TwinSeraphim = 9,    // Dual Blades ultimate
        CinderSovereign = 10,// Sword ultimate
        PaleHarvest = 11,    // Scythe ultimate
    }

    /// <summary>Why a form switch was refused; HUD shows the reason, never a silent no-op.</summary>
    public enum FormSwitchDenial
    {
        None = 0,
        InvalidForm = 1,     // not a defined FormId
        AlreadyInForm = 2,   // target is the current form
        FormLocked = 3,      // form not unlocked yet (story beat not reached)
        UltimateLocked = 4,  // ultimate active: form is locked until it ends
        Morphing = 5,        // a morph is already in progress
        SwitchCooldown = 6,  // 1.0 s switch cooldown still running
        NoOtherForm = 7,     // cycle requested with only one form unlocked
        Casting = 8,         // a skill/ultimate cast is in progress (never cancels it)
        BasicCommitment = 9, // basic startup/active (only basic recovery cancels)
        OrbitActive = 10,    // Grave Orbit blade is detached
        Dashing = 11,        // dash in progress (morph is not a dodge add-on)
    }

    /// <summary>
    /// Non-damage payload only form skills carry. Flags the legacy kit
    /// already names (Burn, Knockback, Pierce, Mark, Burst, ...) stay in
    /// SkillEffectFlags on the definition; these are the additions.
    /// Gameplay/presentation act on flags; numbers live in the catalog.
    /// </summary>
    [Flags]
    public enum FormSkillEffectFlags
    {
        None = 0,
        DashThroughTarget = 1,          // Twinfall Cross: fixed dash through soft-aim target, NO i-frames
        PullsLightEnemiesInward = 2,    // Radiant Waltz
        BurningGround = 4,              // Emberfall Cleave line; Cinder Sovereign arcs
        ShieldBurstOnEnd = 8,           // Forgeheart Aegis: burst + knockback on break/expire
        MarkedBonusDamage = 16,         // Reaper's Toll: +50% vs marked
        ConsumesMark = 32,              // Reaper's Toll (Pale Harvest suspends this)
        OrbitingBlade = 64,             // Grave Orbit: detached blade orbits Elyra
        MoveAtWalkSpeedWhileActive = 128, // Grave Orbit
        BlocksBasicAttackWhileActive = 256, // Grave Orbit
        PhantomBlades = 512,            // Twin Seraphim: phantom blades mirror basic hits
        DashCooldownHalved = 1024,      // Twin Seraphim
        StepInRangeBonus = 2048,        // Twin Seraphim: step-in range +50%
        ShieldsStronger = 4096,         // Cinder Sovereign: shields +50%
        KnockbackImmunity = 8192,       // Cinder Sovereign (not damage immunity)
        MarksAllHit = 16384,            // Pale Harvest burst
        ArcRadiusBonus = 32768,         // Pale Harvest: arcs +40% radius
        MarkedDeathExplosion = 65536,   // Pale Harvest: marked die exploding
        SpreadsMarkOnExplosion = 131072,// Pale Harvest
        ReapersTollKeepsMarks = 262144, // Pale Harvest: Toll stops consuming marks
    }

    /// <summary>One form skill (or ultimate variant). Tuning data, priced in DESIGN.md.</summary>
    public readonly struct FormSkillDefinition
    {
        public readonly FormSkillId Id;
        /// <summary>Lowercase snake_case stable ID for saves/data; never rename in place.</summary>
        public readonly string StableId;
        public readonly string DisplayName;
        public readonly FormId Form;
        /// <summary>1, 2 or 3 for skills; 0 for the ultimate variant.</summary>
        public readonly int Slot;
        /// <summary>Fixed forever; ultimates are Element.None (Eclipse is a name, not an element).</summary>
        public readonly Element Element;
        /// <summary>
        /// Chapter the skill unlocks in. Skill 1 = its form's chapter,
        /// ultimates = 8. 0 = Skill 2/3, unlocked by crystal-upgrade /
        /// skill-tree milestones in the form's arc (exact nodes are the
        /// progression ticket; do not invent a chapter here).
        /// </summary>
        public readonly int UnlockChapter;
        /// <summary>True for Dawnbrand/Cinder/Umbral and the ultimates (EclipseRequiem).</summary>
        public readonly bool HasLegacySkillId;
        /// <summary>Legacy SkillId this maps to; meaningless unless HasLegacySkillId.</summary>
        public readonly SkillId LegacySkillId;
        /// <summary>0 for ultimates (gauge-gated, shared gauge across forms).</summary>
        public readonly double CooldownSeconds;
        /// <summary>Total damage as a multiple of AP, all hits summed (ultimates: the burst).</summary>
        public readonly double ApRatio;
        public readonly int HitCount;
        /// <summary>Shield as a fraction of max HP (Cinder Halo, Forgeheart Aegis). 0 = none.</summary>
        public readonly double ShieldPercentOfMaxHp;
        /// <summary>
        /// Lifetime of the lingering part: shield (Cinder/Forgeheart),
        /// burning ground (Emberfall), ultimate buff (12 s). 0 = instant.
        /// </summary>
        public readonly double DurationSeconds;
        /// <summary>Cast commitment before the strike lands (60 Hz ticks).</summary>
        public readonly int StartupTicks;
        /// <summary>Cast commitment after the strike (dash/ultimate may cancel recovery only).</summary>
        public readonly int RecoveryTicks;
        /// <summary>AoE radius in units where the design prices one; 0 = not radius-priced.</summary>
        public readonly double RadiusUnits;
        /// <summary>Reach/travel in units where the design prices one; 0 = not range-priced.</summary>
        public readonly double RangeUnits;
        /// <summary>Arc in degrees where the design prices one (Reaper's Toll 360); 0 = unspecified.</summary>
        public readonly double ArcDegrees;
        /// <summary>Legacy-kit effect flags (Burn/Knockback/Pierce/Mark/Burst/...).</summary>
        public readonly SkillEffectFlags Effects;
        /// <summary>Form-only effect flags.</summary>
        public readonly FormSkillEffectFlags FormEffects;

        public FormSkillDefinition(
            FormSkillId id, string stableId, string displayName, FormId form, int slot,
            Element element, int unlockChapter, bool hasLegacySkillId, SkillId legacySkillId,
            double cooldownSeconds, double apRatio, int hitCount,
            double shieldPercentOfMaxHp, double durationSeconds,
            int startupTicks, int recoveryTicks,
            double radiusUnits, double rangeUnits, double arcDegrees,
            SkillEffectFlags effects, FormSkillEffectFlags formEffects)
        {
            Id = id;
            StableId = stableId;
            DisplayName = displayName;
            Form = form;
            Slot = slot;
            Element = element;
            UnlockChapter = unlockChapter;
            HasLegacySkillId = hasLegacySkillId;
            LegacySkillId = legacySkillId;
            CooldownSeconds = cooldownSeconds;
            ApRatio = apRatio;
            HitCount = hitCount < 1 ? 1 : hitCount;
            ShieldPercentOfMaxHp = shieldPercentOfMaxHp;
            DurationSeconds = durationSeconds;
            StartupTicks = startupTicks;
            RecoveryTicks = recoveryTicks;
            RadiusUnits = radiusUnits;
            RangeUnits = rangeUnits;
            ArcDegrees = arcDegrees;
            Effects = effects;
            FormEffects = formEffects;
        }

        public bool IsUltimate { get { return Slot == 0; } }

        /// <summary>One hit's AP ratio (Twinfall Cross 0.80, Radiant Waltz 0.55, ...).</summary>
        public double ApRatioPerHit { get { return ApRatio / HitCount; } }

        public int CooldownTicks
        {
            get { return CombatClock.SecondsToTicksCeil(CooldownSeconds); }
        }

        public int DurationTicks
        {
            get { return CombatClock.SecondsToTicksCeil(DurationSeconds); }
        }
    }

    /// <summary>One crystal form: identity, basic chain, and its kit by ID.</summary>
    public readonly struct CrystalFormDefinition
    {
        public readonly FormId Id;
        /// <summary>Lowercase snake_case stable ID for saves/data; never rename in place.</summary>
        public readonly string StableId;
        public readonly string DisplayName;
        /// <summary>The form's fixed element; all 3 skills carry it. Basic chain stays neutral.</summary>
        public readonly Element Element;
        /// <summary>Chapter the form unlocks in (story beat in DESIGN.md).</summary>
        public readonly int UnlockChapter;
        /// <summary>
        /// Basic-chain AP ratio per hit, element-neutral. Treat as read-only
        /// (same convention as SkillCatalog.BasicChainApRatios).
        /// </summary>
        public readonly double[] BasicChainApRatios;
        /// <summary>Full basic-chain duration in seconds (swing pacing, not a cooldown).</summary>
        public readonly double BasicChainDurationSeconds;
        /// <summary>Basic arc in degrees where priced (Scythe 200); 0 = unspecified.</summary>
        public readonly double BasicArcDegrees;
        /// <summary>Dual Blades: step-in on every basic hit.</summary>
        public readonly bool StepInOnBasicHit;
        /// <summary>Scythe: finisher pulls light enemies toward Elyra.</summary>
        public readonly bool FinisherPullsLightEnemies;
        public readonly FormSkillId Skill1;
        public readonly FormSkillId Skill2;
        public readonly FormSkillId Skill3;
        public readonly FormSkillId Ultimate;

        public CrystalFormDefinition(
            FormId id, string stableId, string displayName, Element element, int unlockChapter,
            double[] basicChainApRatios, double basicChainDurationSeconds, double basicArcDegrees,
            bool stepInOnBasicHit, bool finisherPullsLightEnemies,
            FormSkillId skill1, FormSkillId skill2, FormSkillId skill3, FormSkillId ultimate)
        {
            Id = id;
            StableId = stableId;
            DisplayName = displayName;
            Element = element;
            UnlockChapter = unlockChapter;
            BasicChainApRatios = basicChainApRatios;
            BasicChainDurationSeconds = basicChainDurationSeconds;
            BasicArcDegrees = basicArcDegrees;
            StepInOnBasicHit = stepInOnBasicHit;
            FinisherPullsLightEnemies = finisherPullsLightEnemies;
            Skill1 = skill1;
            Skill2 = skill2;
            Skill3 = skill3;
            Ultimate = ultimate;
        }

        public int BasicHitCount { get { return BasicChainApRatios.Length; } }

        public double BasicChainTotalApRatio
        {
            get
            {
                double sum = 0.0;
                for (int i = 0; i < BasicChainApRatios.Length; i++) sum += BasicChainApRatios[i];
                return sum;
            }
        }

        /// <summary>Skill by slot: 1-3 skills, 0 ultimate. Throws outside 0-3.</summary>
        public FormSkillId SkillInSlot(int slot)
        {
            switch (slot)
            {
                case 0: return Ultimate;
                case 1: return Skill1;
                case 2: return Skill2;
                case 3: return Skill3;
                default: throw new ArgumentOutOfRangeException("slot", slot, "slot must be 0 (ultimate) or 1-3");
            }
        }
    }

    /// <summary>
    /// The form/skill tables and switch-rule constants. Single source for
    /// these numbers; gameplay and HUD read them, never fork them.
    /// </summary>
    public static class CrystalFormCatalog
    {
        public const int FormCount = 3;
        public const int SkillsPerForm = 3;
        /// <summary>All three ultimate variants unlock together (Eclipse Requiem climax).</summary>
        public const int UltimateUnlockChapter = 8;

        // Switch rules (DESIGN.md): morph 0.35 s, switch cooldown 1.0 s.
        // ASSUMPTION where the design is silent, decided here: the switch
        // cooldown starts when the morph STARTS (the commitment point), so
        // 39 ticks of it remain when the morph completes; and the current
        // form stays the old form until the morph completes (PendingForm
        // is the target meanwhile). Change in FormState only.
        public const int MorphTicks = 21;
        public const double MorphSeconds = 0.35;
        public const int SwitchCooldownTicks = 60;
        public const double SwitchCooldownSeconds = 1.0;
        /// <summary>Ultimate form lock = the Eclipse buff duration (12 s = 720 ticks).</summary>
        public const double UltimateLockSeconds = SkillCatalog.EclipseDurationSeconds;

        // Skill-specific numbers the generic definition fields cannot hold.
        public const double TwinfallCrossTravelUnits = 3.2;      // fixed dash-through, no i-frames
        public const double RadiantWaltzRadiusUnits = 1.6;
        public const double EmberfallCleaveConeRangeUnits = 2.4;
        public const double EmberfallBurningGroundDurationSeconds = 3.0;
        public const double EmberfallBurningGroundApRatioPerSecond = 0.40; // refresh, never stacks
        public const double ForgeheartAegisRadiusUnits = 2.2;
        public const double ForgeheartShieldPercentOfMaxHp = 0.14;
        public const double ForgeheartShieldDurationSeconds = 5.0;
        public const double ReapersTollRadiusUnits = 2.6;
        public const double ReapersTollMarkedBonusPercent = 0.50; // +50% vs marked, consumes mark
        public const double GraveOrbitRadiusUnits = 2.4;
        public const int GraveOrbitOrbits = 2;                    // each pass hits each enemy once
        public const double ScytheBasicArcDegrees = 200.0;

        // Ultimate-variant numbers (burst/+35%/2x/12 s reused from SkillCatalog).
        public const double TwinSeraphimPhantomApRatio = 0.40;    // per mirrored basic hit
        public const double TwinSeraphimDashCooldownMultiplier = 0.5;
        public const double TwinSeraphimStepInRangeMultiplier = 1.5;
        public const double CinderSovereignShieldMultiplier = 1.5;
        public const double PaleHarvestArcRadiusMultiplier = 1.4;
        public const double PaleHarvestMarkedExplosionApRatio = 1.50;

        private static readonly CrystalFormDefinition[] Forms =
        {
            new CrystalFormDefinition(
                FormId.DualBlades, "form.dual_blades", "Dual Blades", Element.Radiance, 1,
                new double[] { 0.60, 0.60, 0.70, 1.20 }, 0.92, 0.0,
                true, false,
                FormSkillId.DawnbrandArc, FormSkillId.TwinfallCross, FormSkillId.RadiantWaltz,
                FormSkillId.TwinSeraphim),
            new CrystalFormDefinition(
                FormId.Sword, "form.sword", "Sword", Element.Ember, 2,
                // Existing basic chain, reused verbatim (90/100/140 over 1.16 s).
                SkillCatalog.BasicChainApRatios, SkillCatalog.BasicChainDurationSeconds, 0.0,
                false, false,
                FormSkillId.CinderHalo, FormSkillId.EmberfallCleave, FormSkillId.ForgeheartAegis,
                FormSkillId.CinderSovereign),
            new CrystalFormDefinition(
                FormId.Scythe, "form.scythe", "Scythe", Element.Void, 4,
                new double[] { 1.10, 1.20, 1.70 }, 1.45, ScytheBasicArcDegrees,
                false, true,
                FormSkillId.UmbralLance, FormSkillId.ReapersToll, FormSkillId.GraveOrbit,
                FormSkillId.PaleHarvest),
        };

        private static readonly FormSkillDefinition[] Skills = BuildSkills();

        private static FormSkillDefinition[] BuildSkills()
        {
            // Legacy Skill 1s and the ultimates are built from SkillCatalog
            // so Dawnbrand/Cinder/Umbral/Eclipse numbers exist exactly once.
            SkillDefinition dawn = SkillCatalog.Get(SkillId.Dawnbrand);
            SkillDefinition cinder = SkillCatalog.Get(SkillId.CinderHalo);
            SkillDefinition umbral = SkillCatalog.Get(SkillId.UmbralLance);
            SkillDefinition eclipse = SkillCatalog.Get(SkillId.EclipseRequiem);

            return new[]
            {
                // Dual Blades - Radiance
                new FormSkillDefinition(
                    FormSkillId.DawnbrandArc, "skill.dawnbrand_arc", "Dawnbrand Arc",
                    FormId.DualBlades, 1, dawn.Element, 1, true, SkillId.Dawnbrand,
                    dawn.CooldownSeconds, dawn.ApRatio, dawn.HitCount,
                    dawn.ShieldPercentOfMaxHp, dawn.DurationSeconds,
                    dawn.StartupTicks, dawn.RecoveryTicks,
                    0.0, 0.0, 0.0, dawn.Effects, FormSkillEffectFlags.None),
                new FormSkillDefinition(
                    FormSkillId.TwinfallCross, "skill.twinfall_cross", "Twinfall Cross",
                    FormId.DualBlades, 2, Element.Radiance, 0, false, SkillId.BasicChain,
                    7.0, 2.40, 3, 0.0, 0.0, 10, 20,
                    0.0, TwinfallCrossTravelUnits, 0.0,
                    SkillEffectFlags.None, FormSkillEffectFlags.DashThroughTarget),
                new FormSkillDefinition(
                    FormSkillId.RadiantWaltz, "skill.radiant_waltz", "Radiant Waltz",
                    FormId.DualBlades, 3, Element.Radiance, 0, false, SkillId.BasicChain,
                    10.0, 2.75, 5, 0.0, 0.0, 14, 24,
                    RadiantWaltzRadiusUnits, 0.0, 0.0,
                    SkillEffectFlags.None, FormSkillEffectFlags.PullsLightEnemiesInward),

                // Sword - Ember
                new FormSkillDefinition(
                    FormSkillId.CinderHalo, "skill.cinder_halo", "Cinder Halo",
                    FormId.Sword, 1, cinder.Element, 2, true, SkillId.CinderHalo,
                    cinder.CooldownSeconds, cinder.ApRatio, cinder.HitCount,
                    cinder.ShieldPercentOfMaxHp, cinder.DurationSeconds,
                    cinder.StartupTicks, cinder.RecoveryTicks,
                    0.0, 0.0, 0.0, cinder.Effects, FormSkillEffectFlags.None),
                new FormSkillDefinition(
                    FormSkillId.EmberfallCleave, "skill.emberfall_cleave", "Emberfall Cleave",
                    FormId.Sword, 2, Element.Ember, 0, false, SkillId.BasicChain,
                    9.0, 2.20, 1, 0.0, EmberfallBurningGroundDurationSeconds, 20, 28,
                    0.0, EmberfallCleaveConeRangeUnits, 0.0,
                    SkillEffectFlags.Burn, FormSkillEffectFlags.BurningGround),
                new FormSkillDefinition(
                    FormSkillId.ForgeheartAegis, "skill.forgeheart_aegis", "Forgeheart Aegis",
                    FormId.Sword, 3, Element.Ember, 0, false, SkillId.BasicChain,
                    12.0, 1.20, 1, ForgeheartShieldPercentOfMaxHp, ForgeheartShieldDurationSeconds,
                    12, 22,
                    ForgeheartAegisRadiusUnits, 0.0, 0.0,
                    SkillEffectFlags.Knockback | SkillEffectFlags.AllyShield,
                    FormSkillEffectFlags.ShieldBurstOnEnd),

                // Scythe - Void
                new FormSkillDefinition(
                    FormSkillId.UmbralLance, "skill.umbral_lance", "Umbral Lance",
                    FormId.Scythe, 1, umbral.Element, 4, true, SkillId.UmbralLance,
                    umbral.CooldownSeconds, umbral.ApRatio, umbral.HitCount,
                    umbral.ShieldPercentOfMaxHp, umbral.DurationSeconds,
                    umbral.StartupTicks, umbral.RecoveryTicks,
                    0.0, 0.0, 0.0, umbral.Effects, FormSkillEffectFlags.None),
                new FormSkillDefinition(
                    FormSkillId.ReapersToll, "skill.reapers_toll", "Reaper's Toll",
                    FormId.Scythe, 2, Element.Void, 0, false, SkillId.BasicChain,
                    9.0, 1.80, 1, 0.0, 0.0, 22, 30,
                    ReapersTollRadiusUnits, 0.0, 360.0,
                    SkillEffectFlags.None,
                    FormSkillEffectFlags.MarkedBonusDamage | FormSkillEffectFlags.ConsumesMark),
                new FormSkillDefinition(
                    FormSkillId.GraveOrbit, "skill.grave_orbit", "Grave Orbit",
                    FormId.Scythe, 3, Element.Void, 0, false, SkillId.BasicChain,
                    11.0, 1.80, 4, 0.0, 0.0, 16, 26,
                    GraveOrbitRadiusUnits, 0.0, 0.0,
                    SkillEffectFlags.None,
                    FormSkillEffectFlags.OrbitingBlade
                    | FormSkillEffectFlags.MoveAtWalkSpeedWhileActive
                    | FormSkillEffectFlags.BlocksBasicAttackWhileActive),

                // Ultimate variants - Eclipse Requiem (burst 400%, +35%,
                // 2x cooldown speed, 12 s, cast ticks: all reused).
                new FormSkillDefinition(
                    FormSkillId.TwinSeraphim, "ult.twin_seraphim", "Eclipse Requiem: Twin Seraphim",
                    FormId.DualBlades, 0, eclipse.Element, UltimateUnlockChapter,
                    true, SkillId.EclipseRequiem,
                    eclipse.CooldownSeconds, eclipse.ApRatio, eclipse.HitCount,
                    eclipse.ShieldPercentOfMaxHp, eclipse.DurationSeconds,
                    eclipse.StartupTicks, eclipse.RecoveryTicks,
                    0.0, 0.0, 0.0, eclipse.Effects,
                    FormSkillEffectFlags.PhantomBlades
                    | FormSkillEffectFlags.DashCooldownHalved
                    | FormSkillEffectFlags.StepInRangeBonus),
                new FormSkillDefinition(
                    FormSkillId.CinderSovereign, "ult.cinder_sovereign", "Eclipse Requiem: Cinder Sovereign",
                    FormId.Sword, 0, eclipse.Element, UltimateUnlockChapter,
                    true, SkillId.EclipseRequiem,
                    eclipse.CooldownSeconds, eclipse.ApRatio, eclipse.HitCount,
                    eclipse.ShieldPercentOfMaxHp, eclipse.DurationSeconds,
                    eclipse.StartupTicks, eclipse.RecoveryTicks,
                    0.0, 0.0, 0.0, eclipse.Effects,
                    FormSkillEffectFlags.BurningGround
                    | FormSkillEffectFlags.ShieldsStronger
                    | FormSkillEffectFlags.KnockbackImmunity),
                new FormSkillDefinition(
                    FormSkillId.PaleHarvest, "ult.pale_harvest", "Eclipse Requiem: Pale Harvest",
                    FormId.Scythe, 0, eclipse.Element, UltimateUnlockChapter,
                    true, SkillId.EclipseRequiem,
                    eclipse.CooldownSeconds, eclipse.ApRatio, eclipse.HitCount,
                    eclipse.ShieldPercentOfMaxHp, eclipse.DurationSeconds,
                    eclipse.StartupTicks, eclipse.RecoveryTicks,
                    0.0, 0.0, 0.0, eclipse.Effects | SkillEffectFlags.Mark,
                    FormSkillEffectFlags.MarksAllHit
                    | FormSkillEffectFlags.ArcRadiusBonus
                    | FormSkillEffectFlags.MarkedDeathExplosion
                    | FormSkillEffectFlags.SpreadsMarkOnExplosion
                    | FormSkillEffectFlags.ReapersTollKeepsMarks),
            };
        }

        public static CrystalFormDefinition GetForm(FormId form)
        {
            return Forms[(int)form];
        }

        public static FormSkillDefinition GetSkill(FormSkillId skill)
        {
            return Skills[(int)skill];
        }

        /// <summary>Skill by form + slot (1-3 skills, 0 ultimate).</summary>
        public static FormSkillDefinition GetSkill(FormId form, int slot)
        {
            return Skills[(int)Forms[(int)form].SkillInSlot(slot)];
        }

        public static FormSkillDefinition GetUltimate(FormId form)
        {
            return GetSkill(form, 0);
        }

        public static string StableId(FormId form)
        {
            return Forms[(int)form].StableId;
        }

        public static string StableId(FormSkillId skill)
        {
            return Skills[(int)skill].StableId;
        }

        public static bool TryParseFormId(string stableId, out FormId form)
        {
            for (int i = 0; i < Forms.Length; i++)
                if (Forms[i].StableId == stableId) { form = Forms[i].Id; return true; }
            form = FormId.DualBlades;
            return false;
        }

        public static bool TryParseFormSkillId(string stableId, out FormSkillId skill)
        {
            for (int i = 0; i < Skills.Length; i++)
                if (Skills[i].StableId == stableId) { skill = Skills[i].Id; return true; }
            skill = FormSkillId.DawnbrandArc;
            return false;
        }

        /// <summary>Legacy SkillId -> form skill (Skill 1s only; the
        /// ultimate variant depends on the current form).</summary>
        public static bool TryMapLegacySkill(SkillId skill, out FormSkillId formSkill)
        {
            switch (skill)
            {
                case SkillId.Dawnbrand: formSkill = FormSkillId.DawnbrandArc; return true;
                case SkillId.CinderHalo: formSkill = FormSkillId.CinderHalo; return true;
                case SkillId.UmbralLance: formSkill = FormSkillId.UmbralLance; return true;
                default: formSkill = FormSkillId.DawnbrandArc; return false;
            }
        }

        /// <summary>Short HUD label for a form (button face).</summary>
        public static string ShortName(FormId form)
        {
            switch (form)
            {
                case FormId.Sword: return "SWORD";
                case FormId.Scythe: return "SCYTHE";
                default: return "DUAL";
            }
        }

        /// <summary>Short HUD label for a form skill/ultimate (button face).</summary>
        public static string ShortName(FormSkillId skill)
        {
            switch (skill)
            {
                case FormSkillId.DawnbrandArc: return "DAWN";
                case FormSkillId.TwinfallCross: return "TWIN";
                case FormSkillId.RadiantWaltz: return "WALTZ";
                case FormSkillId.CinderHalo: return "CINDER";
                case FormSkillId.EmberfallCleave: return "EMBER";
                case FormSkillId.ForgeheartAegis: return "AEGIS";
                case FormSkillId.UmbralLance: return "UMBRAL";
                case FormSkillId.ReapersToll: return "TOLL";
                case FormSkillId.GraveOrbit: return "ORBIT";
                default: return "ULT";
            }
        }

        /// <summary>
        /// Headless contract over the form tables; empty = legal. A failure
        /// blocks the tuning change, same convention as CombatValidator.
        /// </summary>
        // CS0162: constant comparisons below are provably unreachable while
        // the table is legal; change a constant and the check fires.
#pragma warning disable CS0162
        public static List<string> Validate()
        {
            var errors = new List<string>();

            if (Forms.Length != FormCount) errors.Add("form count is not " + FormCount);
            if (Skills.Length != FormCount * (SkillsPerForm + 1))
                errors.Add("form skill count is not 3 forms x (3 skills + ultimate)");
            if (MorphTicks != CombatClock.SecondsToTicksCeil(MorphSeconds))
                errors.Add("morph ticks/seconds disagree");
            if (SwitchCooldownTicks != CombatClock.SecondsToTicksCeil(SwitchCooldownSeconds))
                errors.Add("switch cooldown ticks/seconds disagree");
            if (SwitchCooldownTicks <= MorphTicks)
                errors.Add("switch cooldown must outlast the morph");

            var seenStableIds = new HashSet<string>();
            for (int f = 0; f < Forms.Length; f++)
            {
                CrystalFormDefinition form = Forms[f];
                if ((int)form.Id != f) errors.Add(form.DisplayName + " is out of table order");
                if (!seenStableIds.Add(form.StableId))
                    errors.Add("duplicate stable id " + form.StableId);
                if (form.Element == Element.None)
                    errors.Add(form.DisplayName + " has no element identity");
                if (form.UnlockChapter < 1)
                    errors.Add(form.DisplayName + " has no unlock chapter");
                if (form.BasicHitCount < 1 || form.BasicChainDurationSeconds <= 0.0)
                    errors.Add(form.DisplayName + " basic chain is malformed");
                for (int h = 0; h < form.BasicHitCount; h++)
                    if (form.BasicChainApRatios[h] <= 0.0)
                        errors.Add(form.DisplayName + " basic hit " + h + " deals no damage");

                for (int slot = 0; slot <= SkillsPerForm; slot++)
                {
                    FormSkillDefinition skill = GetSkill(form.Id, slot);
                    string where = form.DisplayName + " slot " + slot;
                    if (skill.Form != form.Id) errors.Add(where + " belongs to another form");
                    if (skill.Slot != slot) errors.Add(where + " reports slot " + skill.Slot);
                    if (slot > 0 && skill.Element != form.Element)
                        errors.Add(where + " element is not the form element (fixed forever)");
                    if (slot == 0 && skill.Element != Element.None)
                        errors.Add(where + " ultimate must stay Element.None (no fourth element)");
                    if (slot == 1 && skill.UnlockChapter != form.UnlockChapter)
                        errors.Add(where + " Skill 1 must unlock with its form");
                    if (slot == 0 && skill.UnlockChapter != UltimateUnlockChapter)
                        errors.Add(where + " ultimate must unlock in Ch." + UltimateUnlockChapter);
                    if (skill.ApRatio <= 0.0) errors.Add(where + " deals no damage");
                    if (skill.StartupTicks <= 0 || skill.RecoveryTicks <= 0)
                        errors.Add(where + " must have cast startup/recovery (no instant skills)");
                    if (slot > 0 && skill.CooldownSeconds <= 0.0)
                        errors.Add(where + " must have a cooldown");
                    if (slot == 0 && skill.CooldownSeconds != 0.0)
                        errors.Add(where + " ultimate is gauge-gated; no cooldown");
                    // Legacy parity: numbers built from SkillCatalog must
                    // still match it (guards a future hand-edit of the table).
                    if (skill.HasLegacySkillId)
                    {
                        SkillDefinition legacy = SkillCatalog.Get(skill.LegacySkillId);
                        if (skill.Element != legacy.Element
                            || Math.Abs(skill.CooldownSeconds - legacy.CooldownSeconds) > 1e-9
                            || Math.Abs(skill.ApRatio - legacy.ApRatio) > 1e-9
                            || skill.HitCount != legacy.HitCount
                            || skill.StartupTicks != legacy.StartupTicks
                            || skill.RecoveryTicks != legacy.RecoveryTicks)
                            errors.Add(where + " drifted from legacy " + skill.LegacySkillId);
                    }
                }
            }
            for (int s = 0; s < Skills.Length; s++)
            {
                if ((int)Skills[s].Id != s)
                    errors.Add(Skills[s].DisplayName + " is out of table order");
                if (!seenStableIds.Add(Skills[s].StableId))
                    errors.Add("duplicate stable id " + Skills[s].StableId);
            }
            return errors;
        }
#pragma warning restore CS0162
    }

    /// <summary>
    /// Pure form-switch state: current form, unlocked forms, morph and
    /// switch-cooldown timers, ultimate form lock. Gameplay calls Tick()
    /// once per 60 Hz sim step and acts on the result (cancelling basic
    /// recovery only, presentation morph); this class never grants
    /// i-frames and never touches skill cooldowns - those persist across
    /// forms in FormSkillCooldowns and keep ticking while morphed/away.
    ///
    /// Starts in Dual Blades with only Dual Blades unlocked (the Ch.1
    /// form); story code calls Unlock() at the Sword (Ch.2) and Scythe
    /// (Ch.4) beats. The Form button stays hidden until a second form is
    /// unlocked (FormButtonVisible). Sanctuary/death never re-locks.
    /// </summary>
    public sealed class FormState
    {
        private readonly bool[] _unlocked = new bool[CrystalFormCatalog.FormCount];
        private int _morphTicksRemaining;
        private int _switchCooldownTicksRemaining;
        private bool _ultimateLockActive;

        public FormState()
        {
            CurrentForm = FormId.DualBlades;
            PendingForm = FormId.DualBlades;
            _unlocked[(int)FormId.DualBlades] = true;
        }

        /// <summary>
        /// The form whose kit is live. During a morph this is still the old
        /// form; it becomes PendingForm on the tick the morph completes.
        /// </summary>
        public FormId CurrentForm { get; private set; }
        /// <summary>Morph target; equals CurrentForm when not morphing.</summary>
        public FormId PendingForm { get; private set; }
        public bool IsMorphing { get { return _morphTicksRemaining > 0; } }
        public int MorphTicksRemaining { get { return _morphTicksRemaining; } }
        public int SwitchCooldownTicksRemaining { get { return _switchCooldownTicksRemaining; } }
        /// <summary>True while the ultimate locks the form (its 12 s duration).</summary>
        public bool UltimateLockActive { get { return _ultimateLockActive; } }

        public int UnlockedCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _unlocked.Length; i++) if (_unlocked[i]) count++;
                return count;
            }
        }

        /// <summary>Hidden until Ch.2: one form means nothing to switch to.</summary>
        public bool FormButtonVisible { get { return UnlockedCount >= 2; } }

        public bool IsUnlocked(FormId form)
        {
            return IsDefined(form) && _unlocked[(int)form];
        }

        /// <summary>Story unlock (Sword Ch.2, Scythe Ch.4). Idempotent; never re-locks.</summary>
        public void Unlock(FormId form)
        {
            if (IsDefined(form)) _unlocked[(int)form] = true;
        }

        /// <summary>Sandbox/debug/loadout-complete saves only; story code unlocks one by one.</summary>
        public void UnlockAll()
        {
            for (int i = 0; i < _unlocked.Length; i++) _unlocked[i] = true;
        }

        /// <summary>
        /// Gameplay syncs this from EclipseState.IsActive: while the
        /// ultimate is live the form is locked and switching is denied.
        /// </summary>
        public void SetUltimateLock(bool active)
        {
            _ultimateLockActive = active;
        }

        /// <summary>Pure query: would TrySwitch(target) succeed right now?</summary>
        public bool CanSwitch(FormId target, out FormSwitchDenial denial)
        {
            if (!IsDefined(target)) { denial = FormSwitchDenial.InvalidForm; return false; }
            if (!_unlocked[(int)target]) { denial = FormSwitchDenial.FormLocked; return false; }
            if (_ultimateLockActive) { denial = FormSwitchDenial.UltimateLocked; return false; }
            if (IsMorphing) { denial = FormSwitchDenial.Morphing; return false; }
            if (target == CurrentForm) { denial = FormSwitchDenial.AlreadyInForm; return false; }
            if (_switchCooldownTicksRemaining > 0)
            { denial = FormSwitchDenial.SwitchCooldown; return false; }
            denial = FormSwitchDenial.None;
            return true;
        }

        /// <summary>
        /// Starts a morph to <paramref name="target"/> (21 ticks), starting
        /// the 60-tick switch cooldown at the same moment. False = denied,
        /// nothing changed, <paramref name="denial"/> says why for the HUD.
        /// </summary>
        public bool TrySwitch(FormId target, out FormSwitchDenial denial)
        {
            if (!CanSwitch(target, out denial)) return false;
            PendingForm = target;
            _morphTicksRemaining = CrystalFormCatalog.MorphTicks;
            _switchCooldownTicksRemaining = CrystalFormCatalog.SwitchCooldownTicks;
            return true;
        }

        /// <summary>
        /// Form-button tap: cycle to the next unlocked form in FormId order
        /// (hold-for-radial is a later HUD option). Denial reasons match
        /// TrySwitch, plus NoOtherForm when only one form is unlocked.
        /// </summary>
        public bool TrySwitchNext(out FormSwitchDenial denial)
        {
            if (UnlockedCount < 2) { denial = FormSwitchDenial.NoOtherForm; return false; }
            for (int step = 1; step <= CrystalFormCatalog.FormCount; step++)
            {
                FormId candidate = (FormId)(((int)CurrentForm + step) % CrystalFormCatalog.FormCount);
                if (_unlocked[(int)candidate]) return TrySwitch(candidate, out denial);
            }
            denial = FormSwitchDenial.NoOtherForm; // unreachable while UnlockedCount >= 2
            return false;
        }

        /// <summary>
        /// Advance one 60 Hz tick. Returns true on the tick a morph
        /// completes and CurrentForm becomes the pending form.
        /// </summary>
        public bool Tick()
        {
            if (_switchCooldownTicksRemaining > 0) _switchCooldownTicksRemaining--;
            if (_morphTicksRemaining <= 0) return false;
            _morphTicksRemaining--;
            if (_morphTicksRemaining > 0) return false;
            CurrentForm = PendingForm;
            return true;
        }

        /// <summary>
        /// Sanctuary/death: cancel any morph + switch cooldown + ultimate
        /// lock, keep the current form and every unlock (story progress).
        /// </summary>
        public void ResetTimers()
        {
            PendingForm = CurrentForm;
            _morphTicksRemaining = 0;
            _switchCooldownTicksRemaining = 0;
            _ultimateLockActive = false;
        }

        /// <summary>New game: back to Dual Blades only, timers and lock cleared.</summary>
        public void Reset()
        {
            Array.Clear(_unlocked, 0, _unlocked.Length);
            _unlocked[(int)FormId.DualBlades] = true;
            CurrentForm = FormId.DualBlades;
            PendingForm = FormId.DualBlades;
            _morphTicksRemaining = 0;
            _switchCooldownTicksRemaining = 0;
            _ultimateLockActive = false;
        }

        private static bool IsDefined(FormId form)
        {
            return form == FormId.DualBlades || form == FormId.Sword || form == FormId.Scythe;
        }
    }

    /// <summary>
    /// Independent per-form-skill cooldowns. Deliberately form-blind:
    /// cooldowns PERSIST across forms - switching never resets or pauses
    /// another form's cooldowns, they keep ticking (no rotation exploit).
    /// Tick once per 60 Hz sim step regardless of the current form; pass
    /// EclipseState.CooldownSpeedMultiplier (2 while the ultimate is live).
    /// Ultimates have no cooldown here - the shared gauge gates them.
    /// The legacy SkillCooldowns (array of 5) is untouched; wiring decides
    /// which table a cast consults, never both for one skill.
    /// </summary>
    public sealed class FormSkillCooldowns
    {
        private readonly int[] _remainingTicks =
            new int[CrystalFormCatalog.FormCount * (CrystalFormCatalog.SkillsPerForm + 1)];

        public bool IsReady(FormSkillId skill)
        {
            return _remainingTicks[(int)skill] <= 0;
        }

        /// <summary>Legacy SkillId view (Dawnbrand/Cinder/Umbral map to
        /// their form Skill 1; basic/ultimate have no cooldown).</summary>
        public bool IsReady(SkillId skill)
        {
            FormSkillId formSkill;
            return !CrystalFormCatalog.TryMapLegacySkill(skill, out formSkill)
                || IsReady(formSkill);
        }

        public int RemainingTicks(FormSkillId skill)
        {
            return _remainingTicks[(int)skill];
        }

        public double RemainingSeconds(FormSkillId skill)
        {
            int ticks = _remainingTicks[(int)skill];
            return ticks <= 0 ? 0.0 : CombatClock.TicksToSeconds(ticks);
        }

        /// <summary>0 = just cast, 1 = ready. For HUD sweep only.</summary>
        public double ReadyFraction(FormSkillId skill)
        {
            int total = CrystalFormCatalog.GetSkill(skill).CooldownTicks;
            if (total <= 0) return 1.0;
            double done = 1.0 - (double)_remainingTicks[(int)skill] / total;
            return done < 0.0 ? 0.0 : (done > 1.0 ? 1.0 : done);
        }

        /// <summary>Starts this skill's cooldown. False = still cooling down, nothing changed.</summary>
        public bool TryCast(FormSkillId skill)
        {
            if (!IsReady(skill)) return false;
            _remainingTicks[(int)skill] = CrystalFormCatalog.GetSkill(skill).CooldownTicks;
            return true;
        }

        public void Tick()
        {
            Tick(1);
        }

        /// <summary>Advance by <paramref name="steps"/> ticks (2 while Eclipse is live).</summary>
        public void Tick(int steps)
        {
            if (steps <= 0) return;
            for (int i = 0; i < _remainingTicks.Length; i++)
                if (_remainingTicks[i] > 0)
                    _remainingTicks[i] = Math.Max(0, _remainingTicks[i] - steps);
        }

        /// <summary>Sanctuary / respawn: every form skill ready.</summary>
        public void ResetAll()
        {
            Array.Clear(_remainingTicks, 0, _remainingTicks.Length);
        }
    }

    /// <summary>
    /// Which form skills Elyra has resonated with (ticket CF-2 wiring).
    /// Form unlock itself lives in FormState; this owns the 9 skills +
    /// the shared ultimate gate. Canon order: Dual Blades form from the
    /// start, Dawnbrand Arc at the Ch.1 shrine resonance; Sword + Cinder
    /// Halo Ch.2; Scythe + Umbral Lance Ch.4; Skill 2/3 by crystal-
    /// upgrade / skill-tree milestones in the form's arc (progression
    /// ticket owns the nodes; story code calls UnlockSkill then);
    /// ultimates (all 3 variants together) Ch.8. Gate 1A greybox is
    /// therefore Dual Blades + Dawnbrand only: every other button shows
    /// its locked reason and refuses before anything is spent.
    /// Sanctuary/death never re-locks.
    /// </summary>
    public sealed class FormSkillUnlocks
    {
        private readonly bool[] _skillUnlocked =
            new bool[CrystalFormCatalog.FormCount * CrystalFormCatalog.SkillsPerForm];
        private bool _ultimatesUnlocked;

        public bool UltimatesUnlocked { get { return _ultimatesUnlocked; } }

        /// <summary>Skill flag only (form gate checked separately).</summary>
        public bool IsSkillUnlocked(FormSkillId skill)
        {
            FormSkillDefinition def = CrystalFormCatalog.GetSkill(skill);
            if (def.IsUltimate) return _ultimatesUnlocked;
            return _skillUnlocked[(int)skill];
        }

        /// <summary>Full gate: form unlocked AND skill unlocked.</summary>
        public bool IsUnlocked(FormSkillId skill, FormState forms)
        {
            FormSkillDefinition def = CrystalFormCatalog.GetSkill(skill);
            if (forms != null && !forms.IsUnlocked(def.Form)) return false;
            return IsSkillUnlocked(skill);
        }

        /// <summary>Legacy SkillId view for save/HUD compatibility.</summary>
        public bool IsUnlocked(SkillId skill)
        {
            if (skill == SkillId.BasicChain) return true;
            if (skill == SkillId.EclipseRequiem) return _ultimatesUnlocked;
            FormSkillId formSkill;
            return CrystalFormCatalog.TryMapLegacySkill(skill, out formSkill)
                && IsSkillUnlocked(formSkill);
        }

        public void UnlockSkill(FormSkillId skill)
        {
            FormSkillDefinition def = CrystalFormCatalog.GetSkill(skill);
            if (def.IsUltimate) { _ultimatesUnlocked = true; return; }
            _skillUnlocked[(int)skill] = true;
        }

        /// <summary>Ch.8 Eclipse Requiem climax: all 3 variants together.</summary>
        public void UnlockUltimates()
        {
            _ultimatesUnlocked = true;
        }

        /// <summary>
        /// Legacy story unlock (skill flag only; ElyraAttackVerb.Unlock
        /// also unlocks the owning form for Cinder/Umbral).
        /// </summary>
        public void Unlock(SkillId skill)
        {
            if (skill == SkillId.EclipseRequiem) { UnlockUltimates(); return; }
            FormSkillId formSkill;
            if (CrystalFormCatalog.TryMapLegacySkill(skill, out formSkill))
                UnlockSkill(formSkill);
        }

        /// <summary>Sandbox/debug/loadout-complete saves only.</summary>
        public void UnlockAll()
        {
            for (int i = 0; i < _skillUnlocked.Length; i++)
                _skillUnlocked[i] = true;
            _ultimatesUnlocked = true;
        }

        /// <summary>New game: nothing resonated yet (basic chain only).</summary>
        public void Reset()
        {
            Array.Clear(_skillUnlocked, 0, _skillUnlocked.Length);
            _ultimatesUnlocked = false;
        }

        /// <summary>
        /// Short player-facing locked reason for the HUD button/toast;
        /// "" when unlocked. Never silent, never a spoiler beyond the
        /// chapter the design already names.
        /// </summary>
        public string LockedReason(FormSkillId skill, FormState forms)
        {
            FormSkillDefinition def = CrystalFormCatalog.GetSkill(skill);
            if (forms != null && !forms.IsUnlocked(def.Form))
            {
                CrystalFormDefinition form = CrystalFormCatalog.GetForm(def.Form);
                return "LOCKED CH." + form.UnlockChapter + " "
                    + CrystalFormCatalog.ShortName(def.Form);
            }
            if (IsSkillUnlocked(skill)) return "";
            if (def.IsUltimate)
                return "LOCKED CH." + CrystalFormCatalog.UltimateUnlockChapter;
            if (def.Slot == 1)
            {
                // Dawnbrand is the Ch.1 shrine resonance, not a chapter gate.
                if (skill == FormSkillId.DawnbrandArc) return "LOCKED RESONANCE";
                return "LOCKED CH." + def.UnlockChapter;
            }
            return "LOCKED CRYSTAL UPGRADE";
        }
    }
}
