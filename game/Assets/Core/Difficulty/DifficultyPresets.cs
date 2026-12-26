// Difficulty presets (Ticket B, Framework V2). Pure C#, no UnityEngine.
//
// Recommended presets: Story / Standard / Hard, plus Custom (the same
// granular sliders moved by hand). Per ui-systems-specs "Difficulty
// options": presets are named bundles of granular sliders described by
// effect, changeable from pause, applied at the next encounter boundary
// (never mid-telegraph), assists never lock story/rewards, no hidden
// dynamic difficulty. Everything-scales balance is tuned at Standard;
// presets move the player side, not the world's rules.
//
// FAIRNESS INVARIANTS (never unfair, on ANY preset incl. Custom extremes;
// enforced in DifficultyRules, not left to the numbers below):
//  - No one-shot: a single enemy strike can never exceed its telegraph
//    tier's authored damage-band ceiling (TelegraphRules: light 8% /
//    standard 14% / heavy 22% / signature 35% of Elyra's max HP), so
//    Hard pushes strikes toward the band ceiling, never past it, and a
//    full-HP Elyra always survives any single hit with >= 65% HP.
//  - Same-tick melt guard: combined enemy strike damage landing in one
//    sim tick is capped (MaxSameTickDamagePercent), so overlapping
//    telegraphs cannot delete a full HP bar in one tick.
//  - Telegraphs are never shortened below their tier floor
//    (0.45/0.60/0.85/1.05 s) or the absolute 0.38 s fairness floor;
//    Hard's windup multiplier only trims authored slack above the floor.
//  - Encounter caps never move: <= 6 live enemies, <= 3 simultaneous
//    telegraphs, attack tokens <= 3, and Chapter 1 keeps exactly 1 token
//    on every preset (it teaches reading one telegraph).
//  - Enemy recovery (the punish window) never drops below its floor.
//  - Rewards, story, unlocks and endings are identical on all presets.
using System;
using Eclipsia.Core.Combat;

namespace Eclipsia.Core.Difficulty
{
    public enum DifficultyPreset
    {
        Story = 0,
        Standard = 1, // default; balance is tuned here
        Hard = 2,
        Custom = 3,   // sliders moved by hand; not a stored bundle
    }

    /// <summary>
    /// One bundle of granular sliders. All values are multipliers on the
    /// Standard (authored) numbers; 1.0 = exactly as authored.
    /// </summary>
    public struct DifficultySliders
    {
        /// <summary>Enemy strike damage taken by Elyra (still band-capped).</summary>
        public double DamageTaken;
        /// <summary>Elyra's damage dealt.</summary>
        public double DamageDealt;
        /// <summary>Enemy max HP (kept modest: Hard is pressure, not sponge).</summary>
        public double EnemyHp;
        /// <summary>Enemy windup length; Hard trims slack only, never the floor.</summary>
        public double Windup;
        /// <summary>Enemy recovery / punish-window length.</summary>
        public double EnemyRecovery;
        /// <summary>Soft-auto-aim cone/lunge strength; never changes damage.</summary>
        public double SoftAim;
        /// <summary>Extra attack tokens (Chapter 2+ only; Ch.1 stays at 1).</summary>
        public int AttackTokenDelta;

        public bool NearlyEquals(DifficultySliders other)
        {
            return Near(DamageTaken, other.DamageTaken)
                && Near(DamageDealt, other.DamageDealt)
                && Near(EnemyHp, other.EnemyHp)
                && Near(Windup, other.Windup)
                && Near(EnemyRecovery, other.EnemyRecovery)
                && Near(SoftAim, other.SoftAim)
                && AttackTokenDelta == other.AttackTokenDelta;
        }

        private static bool Near(double a, double b)
        {
            return Math.Abs(a - b) <= 1e-9;
        }
    }

    public static class DifficultyPresets
    {
        public const DifficultyPreset Default = DifficultyPreset.Standard;

        /// <summary>Plain-language effect summary for the settings UI (no shaming labels).</summary>
        public static string Describe(DifficultyPreset preset)
        {
            switch (preset)
            {
                case DifficultyPreset.Story:
                    return "Story: gentler hits, longer telegraphs, stronger aim help. Same story and rewards.";
                case DifficultyPreset.Hard:
                    return "Hard: heavier hits up to the fair ceiling, tighter windows, more pressure. Same story and rewards.";
                case DifficultyPreset.Custom:
                    return "Custom: your own slider mix, inside the same fairness limits.";
                default:
                    return "Standard: the authored balance.";
            }
        }

        /// <summary>The stored bundle for a preset. Custom has no bundle: it is whatever the sliders say.</summary>
        public static DifficultySliders For(DifficultyPreset preset)
        {
            switch (preset)
            {
                case DifficultyPreset.Story:
                    return new DifficultySliders
                    {
                        DamageTaken = 0.55,
                        DamageDealt = 1.15,
                        EnemyHp = 0.85,
                        Windup = 1.30,
                        EnemyRecovery = 1.20,
                        SoftAim = 1.25,
                        AttackTokenDelta = 0, // Ch.1 already teaches with 1
                    };
                case DifficultyPreset.Hard:
                    return new DifficultySliders
                    {
                        DamageTaken = 1.35, // band ceiling caps the result; see header
                        DamageDealt = 1.00,
                        EnemyHp = 1.15,
                        Windup = 0.90,      // trims authored slack only; floor holds
                        EnemyRecovery = 0.85,
                        SoftAim = 0.90,
                        AttackTokenDelta = 1, // Chapter 2+ only, capped at 3
                    };
                default: // Standard (and Custom fallback = authored balance)
                    return new DifficultySliders
                    {
                        DamageTaken = 1.00,
                        DamageDealt = 1.00,
                        EnemyHp = 1.00,
                        Windup = 1.00,
                        EnemyRecovery = 1.00,
                        SoftAim = 1.00,
                        AttackTokenDelta = 0,
                    };
            }
        }

        /// <summary>Which preset label a slider set earns; any hand-moved slider reads Custom.</summary>
        public static DifficultyPreset LabelFor(DifficultySliders sliders)
        {
            if (sliders.NearlyEquals(For(DifficultyPreset.Story))) return DifficultyPreset.Story;
            if (sliders.NearlyEquals(For(DifficultyPreset.Standard))) return DifficultyPreset.Standard;
            if (sliders.NearlyEquals(For(DifficultyPreset.Hard))) return DifficultyPreset.Hard;
            return DifficultyPreset.Custom;
        }
    }

    /// <summary>
    /// The fairness clamps. Every difficulty-scaled combat number goes
    /// through here, so no preset or Custom slider extreme can produce an
    /// unfair hit. Integrators: price strikes with StrikeDamagePercent,
    /// windups with WindupSeconds, tokens with AttackTokenCap.
    /// </summary>
    public static class DifficultyRules
    {
        /// <summary>Hardest single strike in the game: signature band ceiling.</summary>
        public const double MaxSingleStrikePercent = 0.35;
        /// <summary>Combined enemy strikes landing in one 60 Hz tick cap here.</summary>
        public const double MaxSameTickDamagePercent = 0.45;
        /// <summary>Design-spec windup multiplier floor, before the tier-floor clamp.</summary>
        public const double MinWindupMultiplier = 0.85;
        public const double MaxWindupMultiplier = 1.60;
        /// <summary>Punish window floor for normal enemies (boss windows are longer).</summary>
        public const double MinEnemyRecoverySeconds = 0.45;

        // Legal slider ranges (Custom UI bounds). Fairness clamps below
        // hold even at these extremes.
        public const double MinDamageTaken = 0.40;
        public const double MaxDamageTaken = 1.50;
        public const double MinDamageDealt = 0.70;
        public const double MaxDamageDealt = 1.40;
        public const double MinEnemyHp = 0.70;
        public const double MaxEnemyHp = 1.40;
        public const double MinEnemyRecovery = 0.80;
        public const double MaxEnemyRecovery = 1.40;
        public const double MinSoftAim = 0.75;
        public const double MaxSoftAim = 1.40;

        /// <summary>Clamp hand-set sliders into their legal ranges (NaN/invalid -> Standard value).</summary>
        public static DifficultySliders ClampSliders(DifficultySliders s)
        {
            s.DamageTaken = Clamp(s.DamageTaken, MinDamageTaken, MaxDamageTaken);
            s.DamageDealt = Clamp(s.DamageDealt, MinDamageDealt, MaxDamageDealt);
            s.EnemyHp = Clamp(s.EnemyHp, MinEnemyHp, MaxEnemyHp);
            s.Windup = Clamp(s.Windup, MinWindupMultiplier, MaxWindupMultiplier);
            s.EnemyRecovery = Clamp(s.EnemyRecovery, MinEnemyRecovery, MaxEnemyRecovery);
            s.SoftAim = Clamp(s.SoftAim, MinSoftAim, MaxSoftAim);
            if (s.AttackTokenDelta < 0) s.AttackTokenDelta = 0;
            if (s.AttackTokenDelta > 1) s.AttackTokenDelta = 1;
            return s;
        }

        /// <summary>
        /// Strike damage as a fraction of Elyra's max HP after difficulty.
        /// Capped at the tier's authored band ceiling: Hard reaches the
        /// ceiling, nothing passes it, so no single hit one-shots from
        /// full HP. Story may go below the band floor (assist moves the
        /// player side; the authored spec itself stays in-band).
        /// </summary>
        public static double StrikeDamagePercent(
            TelegraphTier tier, double authoredPercentOfMaxHp, DifficultySliders sliders)
        {
            if (authoredPercentOfMaxHp <= 0.0) return 0.0;
            double taken = Clamp(sliders.DamageTaken, MinDamageTaken, MaxDamageTaken);
            double scaled = authoredPercentOfMaxHp * taken;
            double bandMin, bandMax;
            TelegraphRules.DamagePercentBand(tier, out bandMin, out bandMax);
            double cap = Math.Min(bandMax, MaxSingleStrikePercent);
            return scaled > cap ? cap : scaled;
        }

        /// <summary>Absolute strike damage at Elyra's current max HP (everything scales).</summary>
        public static double StrikeDamage(
            TelegraphTier tier, double authoredPercentOfMaxHp,
            double elyraMaxHp, DifficultySliders sliders)
        {
            if (elyraMaxHp <= 0.0) return 0.0;
            return elyraMaxHp * StrikeDamagePercent(tier, authoredPercentOfMaxHp, sliders);
        }

        /// <summary>
        /// Cap combined enemy strike damage landing in one sim tick, as a
        /// fraction of max HP. Overlapping telegraphs stay dangerous but
        /// can never melt a full bar in a single tick.
        /// </summary>
        public static double CapSameTickDamagePercent(double combinedPercentOfMaxHp)
        {
            if (combinedPercentOfMaxHp <= 0.0) return 0.0;
            return combinedPercentOfMaxHp > MaxSameTickDamagePercent
                ? MaxSameTickDamagePercent : combinedPercentOfMaxHp;
        }

        /// <summary>
        /// Windup after difficulty. Story lengthens; Hard trims only the
        /// authored slack above the tier floor. The result is always a
        /// legal windup for the tier (TelegraphRules.IsWindupLegal) and
        /// never below the absolute fairness floor.
        /// </summary>
        public static double WindupSeconds(
            TelegraphTier tier, double authoredWindupSeconds, DifficultySliders sliders)
        {
            double floor = Math.Max(
                TelegraphRules.WindupSeconds(tier),
                TelegraphRules.AbsoluteMinWindupSeconds);
            double authored = authoredWindupSeconds > floor ? authoredWindupSeconds : floor;
            double multiplier = Clamp(sliders.Windup, MinWindupMultiplier, MaxWindupMultiplier);
            double scaled = authored * multiplier;
            return scaled < floor ? floor : scaled;
        }

        /// <summary>Enemy recovery (punish window) after difficulty, floored.</summary>
        public static double EnemyRecoverySeconds(
            double authoredRecoverySeconds, DifficultySliders sliders)
        {
            if (authoredRecoverySeconds <= 0.0) return MinEnemyRecoverySeconds;
            double multiplier = Clamp(
                sliders.EnemyRecovery, MinEnemyRecovery, MaxEnemyRecovery);
            double scaled = authoredRecoverySeconds * multiplier;
            return scaled < MinEnemyRecoverySeconds ? MinEnemyRecoverySeconds : scaled;
        }

        /// <summary>
        /// Simultaneous-attacker cap. Chapter 1 is always 1 (teaching);
        /// Hard's +1 applies from Chapter 2 and never passes the global
        /// telegraph cap of 3.
        /// </summary>
        public static int AttackTokenCap(int chapter, DifficultySliders sliders)
        {
            int cap = TelegraphRules.AttackTokenCapForChapter(chapter);
            if (chapter >= 2 && sliders.AttackTokenDelta > 0) cap += 1;
            if (cap > TelegraphRules.MaxConcurrentTelegraphs)
                cap = TelegraphRules.MaxConcurrentTelegraphs;
            return cap < 1 ? 1 : cap;
        }

        /// <summary>Live-enemy cap: difficulty never raises it.</summary>
        public static int MaxLiveEnemies(DifficultySliders sliders)
        {
            return TelegraphRules.MaxLiveEnemies;
        }

        /// <summary>Simultaneous-telegraph cap: difficulty never raises it.</summary>
        public static int MaxConcurrentTelegraphs(DifficultySliders sliders)
        {
            return TelegraphRules.MaxConcurrentTelegraphs;
        }

        public static double EnemyMaxHp(double authoredMaxHp, DifficultySliders sliders)
        {
            if (authoredMaxHp <= 0.0) return 0.0;
            return authoredMaxHp * Clamp(sliders.EnemyHp, MinEnemyHp, MaxEnemyHp);
        }

        public static double PlayerDamage(double authoredDamage, DifficultySliders sliders)
        {
            if (authoredDamage <= 0.0) return 0.0;
            return authoredDamage * Clamp(sliders.DamageDealt, MinDamageDealt, MaxDamageDealt);
        }

        /// <summary>Soft-aim strength multiplier (cone/lunge only, never damage).</summary>
        public static double SoftAimStrength(DifficultySliders sliders)
        {
            return Clamp(sliders.SoftAim, MinSoftAim, MaxSoftAim);
        }

        private static double Clamp(double value, double min, double max)
        {
            if (double.IsNaN(value) || double.IsInfinity(value)) return 1.0;
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }
    }

    /// <summary>
    /// Active vs pending difficulty. A change requested from pause is
    /// pending until the next encounter boundary, so a committed
    /// telegraph is never re-priced or re-timed mid-flight. The
    /// integrator calls ApplyAtEncounterBoundary() when an encounter
    /// ends / a sanctuary rest / a respawn begins a fresh encounter.
    /// </summary>
    public sealed class DifficultySelection
    {
        public DifficultySliders Active { get; private set; }
        public DifficultySliders? Pending { get; private set; }
        public bool HasPending { get { return Pending.HasValue; } }
        public DifficultyPreset ActiveLabel
        {
            get { return DifficultyPresets.LabelFor(Active); }
        }

        public DifficultySelection()
            : this(DifficultyPresets.For(DifficultyPresets.Default))
        {
        }

        public DifficultySelection(DifficultySliders initial)
        {
            Active = DifficultyRules.ClampSliders(initial);
        }

        /// <summary>Queue a preset change; takes effect at the next encounter boundary.</summary>
        public void RequestPreset(DifficultyPreset preset)
        {
            if (preset == DifficultyPreset.Custom) return; // Custom goes through sliders
            RequestSliders(DifficultyPresets.For(preset));
        }

        /// <summary>Queue hand-set sliders (label becomes Custom unless they match a preset).</summary>
        public void RequestSliders(DifficultySliders sliders)
        {
            Pending = DifficultyRules.ClampSliders(sliders);
        }

        /// <summary>One-tap reset to the authored balance, also boundary-applied.</summary>
        public void RequestResetToDefault()
        {
            RequestPreset(DifficultyPresets.Default);
        }

        /// <summary>
        /// Apply any pending change. Returns true if the active sliders
        /// changed. Call only at an encounter boundary, never mid-telegraph.
        /// </summary>
        public bool ApplyAtEncounterBoundary()
        {
            if (!Pending.HasValue) return false;
            bool changed = !Active.NearlyEquals(Pending.Value);
            Active = Pending.Value;
            Pending = null;
            return changed;
        }
    }
}
