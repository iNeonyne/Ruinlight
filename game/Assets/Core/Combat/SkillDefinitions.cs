// The fixed kit: basic shard chain + 3 skills + ultimate, elements fixed
// forever (no node may change an element or add a fourth skill button).
// Mechanics-plan numbers (audit-aligned 2026-12-26):
//   Basic chain    90% + 100% + 140% AP over 1.16 s
//   Dawnbrand      Radiance, 5 s CD, 2 x 110% AP
//   Cinder Halo    Ember,    8 s CD, 160% AP + burn/knockback/
//                  projectile-clear + 8% ally shield
//   Umbral Lance   Void,    12 s CD, 300% AP, pierce + mark
//   Eclipse Requiem ultimate, 400% burst, then 12 s of +35% damage and
//                  2x cooldown speed; gauge-gated, costs 8% HP (floor 1)
// Cast startup/recovery ticks below are ASSUMPTION tuning (the plan prices
// damage/cooldowns, not cast locks); change them here only.
using System;

namespace Eclipsia.Core.Combat
{
    /// <summary>Non-damage payload a cast carries; gameplay/presentation act on flags.</summary>
    [Flags]
    public enum SkillEffectFlags
    {
        None = 0,
        Burn = 1,              // Cinder Halo: damage over time (see catalog)
        Knockback = 2,         // Cinder Halo: push targets away from Elyra
        ClearsProjectiles = 4, // Cinder Halo: delete enemy projectiles in the halo
        AllyShield = 8,        // Cinder Halo: shield for Elyra/allies in the halo
        Pierce = 16,           // Umbral Lance: hits every target in the lane
        Mark = 32,             // Umbral Lance: marked targets take bonus damage
        Burst = 64,            // Eclipse Requiem: one burst, then the buff
        CooldownSpeed = 128,   // Eclipse Requiem: cooldowns tick 2x while live
    }

    public readonly struct SkillDefinition
    {
        public readonly SkillId Id;
        public readonly Element Element;
        /// <summary>0 for basic chain (swing-paced) and ultimate (gauge-gated).</summary>
        public readonly double CooldownSeconds;
        /// <summary>Total damage as a multiple of AP, all hits summed.</summary>
        public readonly double ApRatio;
        /// <summary>Hits per cast. Basic chain hits vary; see BasicChainApRatios.</summary>
        public readonly int HitCount;
        /// <summary>Cinder Halo only: shield as a fraction of the ally's max HP.</summary>
        public readonly double ShieldPercentOfMaxHp;
        /// <summary>Shield lifetime / Eclipse buff lifetime. 0 = instant.</summary>
        public readonly double DurationSeconds;
        /// <summary>Cast commitment before the strike lands (60 Hz ticks).</summary>
        public readonly int StartupTicks;
        /// <summary>Cast commitment after the strike (dash/ultimate may cancel).</summary>
        public readonly int RecoveryTicks;
        public readonly SkillEffectFlags Effects;

        public SkillDefinition(
            SkillId id, Element element, double cooldownSeconds, double apRatio,
            int hitCount, double shieldPercentOfMaxHp, double durationSeconds,
            int startupTicks, int recoveryTicks, SkillEffectFlags effects)
        {
            Id = id;
            Element = element;
            CooldownSeconds = cooldownSeconds;
            ApRatio = apRatio;
            HitCount = hitCount < 1 ? 1 : hitCount;
            ShieldPercentOfMaxHp = shieldPercentOfMaxHp;
            DurationSeconds = durationSeconds;
            StartupTicks = startupTicks;
            RecoveryTicks = recoveryTicks;
            Effects = effects;
        }

        /// <summary>One hit's AP ratio (Dawnbrand 1.10; basic is an average - use the chain table).</summary>
        public double ApRatioPerHit
        {
            get { return ApRatio / HitCount; }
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
        // Basic chain: 90% + 100% + 140% AP, finisher is the heavy one.
        public static readonly double[] BasicChainApRatios = { 0.90, 1.00, 1.40 };
        public const double BasicChainTotalApRatio = 3.30; // 0.90 + 1.00 + 1.40
        public const double BasicChainDurationSeconds = 1.16;

        public const double EclipseBurstApRatio = 4.00;
        public const double EclipseDamageBonusPercent = 0.35;
        /// <summary>While Eclipse is live, skill cooldowns tick this fast.</summary>
        public const int EclipseCooldownSpeedMultiplier = 2;

        /// <summary>
        /// ASSUMPTION: the plan's "12 s" for Eclipse Requiem is its buff
        /// DURATION. It cannot be a cooldown - the ultimate is gauge-gated
        /// (skilled fill ~45-75 s), so a 12 s cooldown would never bind.
        /// </summary>
        public const double EclipseDurationSeconds = 12.0;

        /// <summary>
        /// Cinder Halo ally shield = 8% of each shielded ally's max HP.
        /// ASSUMPTION: 6 s lifetime (plan gives the 8% but no lifetime);
        /// 6 s is under its 8 s cooldown, so it can never be permanently up.
        /// </summary>
        public const double CinderShieldPercentOfMaxHp = 0.08;
        public const double CinderShieldDurationSeconds = 6.0;

        /// <summary>ASSUMPTION tuning: burn totals 60% AP over 3 s, refresh never stacks.</summary>
        public const double CinderBurnTotalApRatio = 0.60;
        public const double CinderBurnDurationSeconds = 3.0;
        /// <summary>ASSUMPTION tuning: knockback distance gameplay applies per hit.</summary>
        public const double CinderKnockbackUnits = 1.2;

        /// <summary>ASSUMPTION tuning: mark lasts 6 s; marked targets take +15% from Elyra.</summary>
        public const double UmbralMarkDurationSeconds = 6.0;
        public const double UmbralMarkDamageBonusPercent = 0.15;

        private static readonly SkillDefinition[] Definitions =
        {
            new SkillDefinition(SkillId.BasicChain, Element.None, 0.0, BasicChainTotalApRatio, 3, 0.0, BasicChainDurationSeconds, 0, 0, SkillEffectFlags.None),
            new SkillDefinition(SkillId.Dawnbrand, Element.Radiance, 5.0, 2.20, 2, 0.0, 0.0, 12, 18, SkillEffectFlags.None),
            new SkillDefinition(SkillId.CinderHalo, Element.Ember, 8.0, 1.60, 1, CinderShieldPercentOfMaxHp, CinderShieldDurationSeconds, 15, 24,
                SkillEffectFlags.Burn | SkillEffectFlags.Knockback
                | SkillEffectFlags.ClearsProjectiles | SkillEffectFlags.AllyShield),
            new SkillDefinition(SkillId.UmbralLance, Element.Void, 12.0, 3.00, 1, 0.0, 0.0, 18, 30,
                SkillEffectFlags.Pierce | SkillEffectFlags.Mark),
            new SkillDefinition(SkillId.EclipseRequiem, Element.None, 0.0, EclipseBurstApRatio, 1, 0.0, EclipseDurationSeconds, 10, 24,
                SkillEffectFlags.Burst | SkillEffectFlags.CooldownSpeed),
        };

        public static SkillDefinition Get(SkillId id)
        {
            return Definitions[(int)id];
        }

        /// <summary>Shield granted to one ally by Cinder Halo at that ally's max HP.</summary>
        public static double CinderShieldAmount(double allyMaxHp)
        {
            return allyMaxHp <= 0.0 ? 0.0 : allyMaxHp * CinderShieldPercentOfMaxHp;
        }
    }

    /// <summary>
    /// Which verbs Elyra has resonated with. Only the basic chain starts
    /// unlocked; story/shrine code calls Unlock() (Dawnbrand first area,
    /// then Cinder, Umbral, Eclipse in canon order). Sanctuary/death never
    /// re-locks. The attack verb refuses locked casts - HUD grey-flashes.
    /// </summary>
    public sealed class SkillUnlocks
    {
        private readonly bool[] _unlocked = new bool[5];

        public SkillUnlocks()
        {
            _unlocked[(int)SkillId.BasicChain] = true;
        }

        public bool IsUnlocked(SkillId id)
        {
            return _unlocked[(int)id];
        }

        public void Unlock(SkillId id)
        {
            _unlocked[(int)id] = true;
        }

        /// <summary>Sandbox/debug/loadout-complete saves only; story code unlocks one by one.</summary>
        public void UnlockAll()
        {
            for (int i = 0; i < _unlocked.Length; i++) _unlocked[i] = true;
        }

        /// <summary>New game: back to basic chain only.</summary>
        public void Reset()
        {
            Array.Clear(_unlocked, 0, _unlocked.Length);
            _unlocked[(int)SkillId.BasicChain] = true;
        }
    }

    /// <summary>
    /// Independent per-skill cooldowns (canon: casting one never touches
    /// another). Tick once per 60 Hz sim step; while Eclipse Requiem is
    /// live pass its 2x speed so cooldowns drain twice as fast. Basic
    /// chain and ultimate have no cooldown here - swing pacing and the
    /// gauge gate them.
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

        /// <summary>Sanctuary / respawn: every skill ready.</summary>
        public void ResetAll()
        {
            Array.Clear(_remainingTicks, 0, _remainingTicks.Length);
        }
    }

    /// <summary>
    /// Eclipse Requiem buff timer: +35% damage and 2x cooldown speed for
    /// 12 s after the burst. Activation itself (gauge consume + self-
    /// damage + burst) is sequenced by the attack verb so each resource
    /// stays visibly separate; this class only answers "is it live, for
    /// how long, at what multipliers". Re-activating refreshes, never stacks.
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
        /// <summary>Cooldown ticks drained per sim tick while live (2), else 1.</summary>
        public int CooldownSpeedMultiplier
        {
            get { return IsActive ? SkillCatalog.EclipseCooldownSpeedMultiplier : 1; }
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

    /// <summary>Shield lifetime (Cinder/Forgeheart); pair with HealthState shield HP.</summary>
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
            Activate(SkillCatalog.CinderShieldDurationSeconds);
        }

        /// <summary>Shield lifetime by source (Cinder 6 s, Forgeheart 5 s).</summary>
        public void Activate(double durationSeconds)
        {
            _remainingTicks = CombatClock.SecondsToTicksCeil(durationSeconds);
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
