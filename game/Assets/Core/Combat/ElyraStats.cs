// Elyra stat scaling, affinity damage, health/shield and the two
// non-cooldown resources' price tags (repair, ultimate self-damage).
// Proposal: L1 HP 1000 / AP 100, HP x1.05 and AP x1.045 per level, cap 50;
// weak x1.35, resist x0.65; repair 25 energy = 18% HP; ultimate costs 8% HP
// (applied mechanics, gdd-canon 2026-12-26; reconciled at Framework V2 integration)
// and never drops Elyra below 1 HP.
using System;

namespace Eclipsia.Core.Combat
{
    public static class ElyraStats
    {
        public const int MinLevel = 1;
        public const int LevelCap = 50;
        public const double BaseMaxHp = 1000.0;
        public const double BaseAttackPower = 100.0;
        public const double HpGrowthPerLevel = 1.05;
        public const double ApGrowthPerLevel = 1.045;

        public const double WeakMultiplier = 1.35;
        public const double ResistantMultiplier = 0.65;

        /// <summary>Crystal-repair price: 25 energy restores 18% of max HP.</summary>
        public const double RepairEnergyCost = 25.0;
        public const double RepairHealPercentOfMaxHp = 0.18;

        /// <summary>
        /// ASSUMPTION (proposal says "8% HP"): 8% of MAX HP, so the price is
        /// predictable at every health level. The 1 HP floor still makes
        /// ult-at-near-death cheap; that is a deliberate, priced decision
        /// (see README) - change the basis here only, nowhere else.
        /// </summary>
        public const double UltimateSelfDamagePercentOfMaxHp = 0.08;
        public const double UltimateHpFloor = 1.0;

        public static int ClampLevel(int level)
        {
            if (level < MinLevel) return MinLevel;
            if (level > LevelCap) return LevelCap;
            return level;
        }

        public static double MaxHp(int level)
        {
            return BaseMaxHp * Math.Pow(HpGrowthPerLevel, ClampLevel(level) - 1);
        }

        public static double AttackPower(int level)
        {
            return BaseAttackPower * Math.Pow(ApGrowthPerLevel, ClampLevel(level) - 1);
        }

        public static double AffinityMultiplier(Affinity affinity)
        {
            switch (affinity)
            {
                case Affinity.Weak: return WeakMultiplier;
                case Affinity.Resistant: return ResistantMultiplier;
                case Affinity.Immune: return 0.0;
                default: return 1.0;
            }
        }

        /// <summary>
        /// One hit's damage. Everything-scales lives in the inputs (AP and
        /// enemy HP both scale); this function adds no hidden multiplier.
        /// <paramref name="otherMultiplier"/> is for authored tree/route
        /// bonuses - callers must be able to name every factor they pass.
        /// </summary>
        public static double Damage(
            double attackPower,
            double apRatio,
            Affinity affinity,
            bool eclipseActive,
            double otherMultiplier = 1.0)
        {
            if (attackPower <= 0.0 || apRatio <= 0.0 || otherMultiplier <= 0.0)
                return 0.0;
            double eclipse = eclipseActive ? 1.0 + SkillCatalog.EclipseDamageBonusPercent : 1.0;
            return attackPower * apRatio * AffinityMultiplier(affinity) * eclipse * otherMultiplier;
        }

        public static double RepairHealAmount(double maxHp)
        {
            return maxHp <= 0.0 ? 0.0 : maxHp * RepairHealPercentOfMaxHp;
        }

        /// <summary>Self-damage actually paid: 8% of max HP, clamped at the 1 HP floor. Never lethal.</summary>
        public static double UltimateSelfDamage(double currentHp, double maxHp)
        {
            if (maxHp <= 0.0 || currentHp <= UltimateHpFloor) return 0.0;
            double price = maxHp * UltimateSelfDamagePercentOfMaxHp;
            double payable = currentHp - UltimateHpFloor;
            return price < payable ? price : payable;
        }
    }

    /// <summary>
    /// Mutable HP + shield for one actor. Shield (Cinder Halo) absorbs first
    /// and is not HP: it never heals, and expiry is the caller's timer.
    /// </summary>
    public sealed class HealthState
    {
        public double MaxHp { get; private set; }
        public double CurrentHp { get; private set; }
        public double ShieldHp { get; private set; }

        public bool IsDead { get { return CurrentHp <= 0.0; } }
        public double HpFraction { get { return MaxHp <= 0.0 ? 0.0 : CurrentHp / MaxHp; } }

        public HealthState(double maxHp)
        {
            MaxHp = maxHp > 0.0 ? maxHp : 1.0;
            CurrentHp = MaxHp;
            ShieldHp = 0.0;
        }

        /// <summary>Level-up / rescale: keep the HP fraction, never silently full-heal.</summary>
        public void RescaleMaxHp(double newMaxHp)
        {
            if (newMaxHp <= 0.0) return;
            double fraction = HpFraction;
            MaxHp = newMaxHp;
            CurrentHp = IsDead ? 0.0 : Math.Min(MaxHp, Math.Max(1.0, MaxHp * fraction));
            if (ShieldHp > MaxHp) ShieldHp = MaxHp;
        }

        public void AddShield(double amount)
        {
            if (amount <= 0.0 || IsDead) return;
            ShieldHp += amount;
        }

        public void ClearShield()
        {
            ShieldHp = 0.0;
        }

        /// <summary>Returns damage that reached HP (after shield). Overkill clamps at 0 HP.</summary>
        public double ApplyDamage(double amount)
        {
            if (amount <= 0.0 || IsDead) return 0.0;
            double absorbed = Math.Min(ShieldHp, amount);
            ShieldHp -= absorbed;
            double toHp = amount - absorbed;
            CurrentHp = Math.Max(0.0, CurrentHp - toHp);
            return toHp;
        }

        /// <summary>Ultimate price: bypasses shield, stops at the 1 HP floor. Returns amount paid.</summary>
        public double ApplyUltimateSelfDamage()
        {
            double paid = ElyraStats.UltimateSelfDamage(CurrentHp, MaxHp);
            CurrentHp -= paid;
            return paid;
        }

        /// <summary>Returns amount actually healed (overheal is reported, not banked).</summary>
        public double Heal(double amount)
        {
            if (amount <= 0.0 || IsDead) return 0.0;
            double healed = Math.Min(amount, MaxHp - CurrentHp);
            CurrentHp += healed;
            return healed;
        }

        /// <summary>Sanctuary / respawn reset. Death itself is handled by the caller.</summary>
        public void RestoreFull()
        {
            CurrentHp = MaxHp;
            ShieldHp = 0.0;
        }
    }

    /// <summary>
    /// Crystal-repair energy: its own pool, separate from cooldowns and the
    /// ultimate gauge (canon). ASSUMPTION: cap 100 (proposal gives only the
    /// 25-energy price); overflow is wasted, never silently converted.
    /// </summary>
    public sealed class RepairEnergyPool
    {
        public const double DefaultMax = 100.0;

        public double Max { get; private set; }
        public double Current { get; private set; }

        public RepairEnergyPool(double max = DefaultMax)
        {
            Max = max > 0.0 ? max : DefaultMax;
            Current = 0.0;
        }

        /// <summary>Returns amount actually stored; the rest is overflow waste.</summary>
        public double Add(double amount)
        {
            if (amount <= 0.0) return 0.0;
            double stored = Math.Min(amount, Max - Current);
            Current += stored;
            return stored;
        }

        public bool CanRepair
        {
            get { return Current >= ElyraStats.RepairEnergyCost; }
        }

        /// <summary>Spends exactly one repair (25). False = not enough, nothing spent.</summary>
        public bool TrySpendRepair()
        {
            if (!CanRepair) return false;
            Current -= ElyraStats.RepairEnergyCost;
            return true;
        }
    }

    /// <summary>
    /// Ultimate gauge: its own pool. Fill rates are authored by gameplay
    /// (landed hits; skilled fill ~45-75 s per design specs - there is
    /// no perfect-dodge mechanic) -
    /// this class only owns cap, full-check and consume-all semantics.
    /// ASSUMPTION: cap 100.
    /// </summary>
    public sealed class UltimateGauge
    {
        public const double DefaultMax = 100.0;

        public double Max { get; private set; }
        public double Current { get; private set; }
        public bool IsFull { get { return Current >= Max; } }
        public double Fraction { get { return Max <= 0.0 ? 0.0 : Current / Max; } }

        public UltimateGauge(double max = DefaultMax)
        {
            Max = max > 0.0 ? max : DefaultMax;
            Current = 0.0;
        }

        public double Add(double amount)
        {
            if (amount <= 0.0) return 0.0;
            double stored = Math.Min(amount, Max - Current);
            Current += stored;
            return stored;
        }

        /// <summary>Eclipse Requiem consumes the whole gauge. False = not full, nothing spent.</summary>
        public bool TryConsumeAll()
        {
            if (!IsFull) return false;
            Current = 0.0;
            return true;
        }
    }
}
