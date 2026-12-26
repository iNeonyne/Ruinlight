// TTK bands and realised-DPS maths. Proposal TTK (seconds, at intended
// level for the area - everything scales, so bands are level-relative):
//   fodder 1.5-2.5, standard 4-6, bruiser 9-14, elite 18-30, boss 90-150.
// Balance rule: judge by REALISED dps (nominal x hit rate x offensive
// uptime x average targets), never sheet dps. A movement-forcing enemy
// has more effective HP than its nominal TTK says.
using System;

namespace Eclipsia.Core.Combat
{
    public readonly struct TtkBand
    {
        public readonly double MinSeconds;
        public readonly double MaxSeconds;

        public TtkBand(double minSeconds, double maxSeconds)
        {
            MinSeconds = minSeconds;
            MaxSeconds = maxSeconds;
        }

        public double MidSeconds { get { return (MinSeconds + MaxSeconds) * 0.5; } }

        public bool Contains(double seconds)
        {
            return seconds >= MinSeconds - 1e-9 && seconds <= MaxSeconds + 1e-9;
        }
    }

    public enum SurvivalVerdict
    {
        Failing = 0,     // margin <= 1: set up to die at intended execution
        Tight = 1,       // boss/elite territory
        Comfortable = 2, // ordinary encounters
        Trivial = 3,     // margin >> 1: merely slow, not a fight
    }

    public enum DominanceSeverity
    {
        None = 0,
        P2 = 1, // asymmetry worth a tuning pass
        P1 = 2, // >60% damage share, or a dead choice
        P0 = 3, // >80% damage share / right answer almost everywhere
    }

    public static class TtkBalance
    {
        public static TtkBand BandFor(EnemyTier tier)
        {
            switch (tier)
            {
                case EnemyTier.Fodder: return new TtkBand(1.5, 2.5);
                case EnemyTier.Standard: return new TtkBand(4.0, 6.0);
                case EnemyTier.Bruiser: return new TtkBand(9.0, 14.0);
                case EnemyTier.Elite: return new TtkBand(18.0, 30.0);
                case EnemyTier.Boss: return new TtkBand(90.0, 150.0);
                default: return new TtkBand(4.0, 6.0);
            }
        }

        /// <summary>Sheet basic-chain dps: 3.30 AP per 1.16 s = 2.845 AP/s (284.5 at L1).</summary>
        public static double NominalBasicDps(double attackPower)
        {
            return attackPower * SkillCatalog.BasicChainTotalApRatio
                 / SkillCatalog.BasicChainDurationSeconds;
        }

        /// <summary>
        /// One skill's sustained AP/s if cast on cooldown, single target:
        /// Dawnbrand 0.440, Cinder Halo 0.200 (+burn 0.075, +shield value),
        /// Umbral Lance 0.250. Eclipse burst is gauge-gated, not a CD line.
        /// </summary>
        public static double SkillApPerSecond(SkillId id)
        {
            SkillDefinition def = SkillCatalog.Get(id);
            if (def.CooldownSeconds <= 0.0) return 0.0;
            return def.ApRatio / def.CooldownSeconds;
        }

        /// <summary>
        /// Upper-bound rotation dps: basics + all three skills on cooldown,
        /// single target, neutral affinity, no cast-lock/uptime loss
        /// (373.5 at L1, burn excluded). Real fights land below this -
        /// that gap is the realised-DPS discount, not a tuning error.
        /// </summary>
        public static double RotationDpsUpperBound(double attackPower)
        {
            double apPerSecond =
                SkillCatalog.BasicChainTotalApRatio / SkillCatalog.BasicChainDurationSeconds
                + SkillApPerSecond(SkillId.Dawnbrand)
                + SkillApPerSecond(SkillId.CinderHalo)
                + SkillApPerSecond(SkillId.UmbralLance);
            return attackPower * apPerSecond;
        }

        /// <summary>Realised dps from sheet dps and honest fight conditions.</summary>
        public static double RealisedDps(
            double nominalDps, double hitRate, double offensiveUptime, double averageTargets)
        {
            if (nominalDps <= 0.0 || averageTargets <= 0.0) return 0.0;
            double hit = Clamp01(hitRate);
            double uptime = Clamp01(offensiveUptime);
            return nominalDps * hit * uptime * averageTargets;
        }

        public static double TtkSeconds(double enemyHp, double realisedDps)
        {
            if (enemyHp <= 0.0) return 0.0;
            if (realisedDps <= 0.0) return double.PositiveInfinity;
            return enemyHp / realisedDps;
        }

        /// <summary>Enemy HP range that lands this tier inside its TTK band at the given realised dps.</summary>
        public static void EnemyHpRangeForBand(
            EnemyTier tier, double realisedDps, out double minHp, out double maxHp)
        {
            TtkBand band = BandFor(tier);
            minHp = band.MinSeconds * Math.Max(0.0, realisedDps);
            maxHp = band.MaxSeconds * Math.Max(0.0, realisedDps);
        }

        public static bool IsTtkInBand(EnemyTier tier, double enemyHp, double realisedDps)
        {
            return BandFor(tier).Contains(TtkSeconds(enemyHp, realisedDps));
        }

        /// <summary>
        /// Expected time-to-die / expected clear time at realistic dodge
        /// success. Ordinary comfortable, elite tighter, boss tightest but
        /// above 1 at intended build/execution.
        /// ASSUMPTION thresholds: &lt;1.5 tight, &gt;3 trivial (starting audit values).
        /// </summary>
        public static double SurvivalMargin(double expectedTimeToDieSeconds, double expectedClearSeconds)
        {
            if (expectedClearSeconds <= 0.0) return double.PositiveInfinity;
            return expectedTimeToDieSeconds / expectedClearSeconds;
        }

        public static SurvivalVerdict ClassifySurvival(double margin)
        {
            if (margin <= 1.0) return SurvivalVerdict.Failing;
            if (margin < 1.5) return SurvivalVerdict.Tight;
            if (margin <= 3.0) return SurvivalVerdict.Comfortable;
            return SurvivalVerdict.Trivial;
        }

        /// <summary>
        /// Rare variant = budget replacement: its multiplied threat replaces
        /// part of the encounter budget (fewer concurrent attackers), it is
        /// never added on top. Cap the TTK increase too - special, not spongy.
        /// </summary>
        public static double RareVariantThreat(double baseThreat, double threatMultiplier)
        {
            return Math.Max(0.0, baseThreat) * Math.Max(1.0, threatMultiplier);
        }

        /// <summary>Damage-share dominance audit (encounters-balance severity tags).</summary>
        public static DominanceSeverity ClassifyDamageShare(double share)
        {
            if (share > 0.80) return DominanceSeverity.P0;
            if (share > 0.60) return DominanceSeverity.P1;
            if (share > 0.45) return DominanceSeverity.P2;
            return DominanceSeverity.None;
        }

        private static double Clamp01(double value)
        {
            if (value < 0.0) return 0.0;
            if (value > 1.0) return 1.0;
            return value;
        }
    }
}
