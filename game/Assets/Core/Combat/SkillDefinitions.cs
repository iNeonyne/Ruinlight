// The fixed kit: basic shard chain + 3 skills + ultimate, elements fixed
// forever (no node may change an element or add a fourth skill button).
// Proposal numbers:
//   Basic chain    0.42 + 0.48 + 0.72 AP over 1.16 s
//   Dawnbrand      Radiance, 5 s CD, 1.60 AP
//   Cinder Halo    Ember,    9 s CD, 1.10 AP + 12% shield
//   Umbral Lance   Void,    13 s CD, 2.60 AP
//   Eclipse Requiem ultimate, 12 s, +35% damage, cost 8% HP, floor 1 HP
using System;

namespace Eclipsia.Core.Combat
{
    public readonly struct SkillDefinition
    {
        public readonly SkillId Id;
        public readonly Element Element;
        /// <summary>0 for basic chain (swing-paced) and ultimate (gauge-gated).</summary>
        public readonly double CooldownSeconds;
        /// <summary>Damage as a multiple of AP. 0 for the Eclipse buff itself.</summary>
        public readonly double ApRatio;
        /// <summary>Cinder Halo only: shield as a fraction of Elyra's max HP.</summary>
        public readonly double ShieldPercentOfMaxHp;
        /// <summary>Shield lifetime / Eclipse buff lifetime. 0 = instant.</summary>
        public readonly double DurationSeconds;

        public SkillDefinition(
            SkillId id, Element element, double cooldownSeconds, double apRatio,
            double shieldPercentOfMaxHp, double durationSeconds)
        {
            Id = id;
            Element = element;
            CooldownSeconds = cooldownSeconds;
            ApRatio = apRatio;
            ShieldPercentOfMaxHp = shieldPercentOfMaxHp;
            DurationSeconds = durationSeconds;
        }

        public int CooldownTicks
        {
            get { return CombatClock.SecondsToTicksCeil(CooldownSeconds); }
        }

        public int DurationTicks
        {
            get { return CombatClock.SecondsToTicksCeil(DurationSeconds); }
        }
    }

    public static class SkillCatalog
    {
        // Basic chain: three shard hits, finisher is the heavy one.
        public static readonly double[] BasicChainApRatios = { 0.42, 0.48, 0.72 };
        public const double BasicChainTotalApRatio = 1.62; // 0.42 + 0.48 + 0.72
        public const double BasicChainDurationSeconds = 1.16;

        public const double EclipseDamageBonusPercent = 0.35;

        /// <summary>
        /// ASSUMPTION: the proposal's "12 s" for Eclipse Requiem is its buff
        /// DURATION. It cannot be a cooldown - the ultimate is gauge-gated
        /// (skilled fill ~45-75 s), so a 12 s cooldown would never bind.
        /// </summary>
        public const double EclipseDurationSeconds = 12.0;

        /// <summary>
        /// ASSUMPTION: Cinder Halo shield = 12% of max HP lasting 6 s
        /// (proposal gives the 12% but no basis or lifetime). 6 s is under
        /// its 9 s cooldown, so it can never be permanently up.
        /// </summary>
        public const double CinderShieldPercentOfMaxHp = 0.12;
        public const double CinderShieldDurationSeconds = 6.0;

        private static readonly SkillDefinition[] Definitions =
        {
            new SkillDefinition(SkillId.BasicChain, Element.None, 0.0, BasicChainTotalApRatio, 0.0, BasicChainDurationSeconds),
            new SkillDefinition(SkillId.Dawnbrand, Element.Radiance, 5.0, 1.60, 0.0, 0.0),
            new SkillDefinition(SkillId.CinderHalo, Element.Ember, 9.0, 1.10, CinderShieldPercentOfMaxHp, CinderShieldDurationSeconds),
            new SkillDefinition(SkillId.UmbralLance, Element.Void, 13.0, 2.60, 0.0, 0.0),
            new SkillDefinition(SkillId.EclipseRequiem, Element.None, 0.0, 0.0, 0.0, EclipseDurationSeconds),
        };

        public static SkillDefinition Get(SkillId id)
        {
            return Definitions[(int)id];
        }

        /// <summary>Shield granted by one Cinder Halo cast at this max HP.</summary>
        public static double CinderShieldAmount(double maxHp)
        {
            return maxHp <= 0.0 ? 0.0 : maxHp * CinderShieldPercentOfMaxHp;
        }
    }

    /// <summary>
    /// Independent per-skill cooldowns (canon: casting one never touches
    /// another). Tick once per 60 Hz sim step. Basic chain and ultimate
    /// have no cooldown here - swing pacing and the gauge gate them.
    /// </summary>
    public sealed class SkillCooldowns
    {
        private readonly int[] _remainingTicks = new int[5];

        public bool IsReady(SkillId id)
        {
            return _remainingTicks[(int)id] <= 0;
        }

        public double RemainingSeconds(SkillId id)
        {
            int ticks = _remainingTicks[(int)id];
            return ticks <= 0 ? 0.0 : CombatClock.TicksToSeconds(ticks);
        }

        /// <summary>0 = just cast, 1 = ready. For HUD sweep only.</summary>
        public double ReadyFraction(SkillId id)
        {
            int total = SkillCatalog.Get(id).CooldownTicks;
            if (total <= 0) return 1.0;
            double done = 1.0 - (double)_remainingTicks[(int)id] / total;
            return done < 0.0 ? 0.0 : (done > 1.0 ? 1.0 : done);
        }

        /// <summary>Starts this skill's cooldown. False = still cooling down, nothing changed.</summary>
        public bool TryCast(SkillId id)
        {
            if (!IsReady(id)) return false;
            _remainingTicks[(int)id] = SkillCatalog.Get(id).CooldownTicks;
            return true;
        }

        public void Tick()
        {
            for (int i = 0; i < _remainingTicks.Length; i++)
                if (_remainingTicks[i] > 0) _remainingTicks[i]--;
        }

        /// <summary>Sanctuary / respawn: every skill ready.</summary>
        public void ResetAll()
        {
            Array.Clear(_remainingTicks, 0, _remainingTicks.Length);
        }
    }

    /// <summary>
    /// Eclipse Requiem buff timer. Activation itself (gauge consume +
    /// self-damage) is sequenced by the caller so each resource stays
    /// visibly separate; this class only answers "is +35% live, for how long".
    /// Re-activating while active refreshes to full duration (never stacks).
    /// </summary>
    public sealed class EclipseState
    {
        private int _remainingTicks;

        public bool IsActive { get { return _remainingTicks > 0; } }
        public double RemainingSeconds
        {
            get { return _remainingTicks <= 0 ? 0.0 : CombatClock.TicksToSeconds(_remainingTicks); }
        }
        public double DamageMultiplier
        {
            get { return IsActive ? 1.0 + SkillCatalog.EclipseDamageBonusPercent : 1.0; }
        }

        public void Activate()
        {
            _remainingTicks = CombatClock.SecondsToTicksCeil(SkillCatalog.EclipseDurationSeconds);
        }

        public void Tick()
        {
            if (_remainingTicks > 0) _remainingTicks--;
        }

        public void Clear()
        {
            _remainingTicks = 0;
        }
    }

    /// <summary>Cinder Halo shield lifetime; pair with HealthState shield HP.</summary>
    public sealed class ShieldTimer
    {
        private int _remainingTicks;

        public bool IsActive { get { return _remainingTicks > 0; } }
        public double RemainingSeconds
        {
            get { return _remainingTicks <= 0 ? 0.0 : CombatClock.TicksToSeconds(_remainingTicks); }
        }

        public void Activate()
        {
            _remainingTicks = CombatClock.SecondsToTicksCeil(SkillCatalog.CinderShieldDurationSeconds);
        }

        /// <summary>Returns true on the tick the shield expires (caller clears shield HP).</summary>
        public bool Tick()
        {
            if (_remainingTicks <= 0) return false;
            _remainingTicks--;
            return _remainingTicks == 0;
        }

        public void Clear()
        {
            _remainingTicks = 0;
        }
    }
}
