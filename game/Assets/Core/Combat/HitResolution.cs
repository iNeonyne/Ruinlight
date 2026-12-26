// Eclipsia Framework V2 ticket A - hit resolution, damage pricing,
// weakness and enemy HP/death (pure rules, no UnityEngine).
//
// Pricing has exactly one formula, ElyraStats.Damage; this file only
// names its inputs (which verb, which element, how the target answers
// that element) so every factor in a hit can be audited. Weakness is
// elemental: the basic chain (Element.None) is always Neutral, so a
// weakness can never be farmed by mashing - it is the reason to spend
// a fixed-element skill. Corruption is not an element (CombatTypes)
// and therefore can never appear in an AffinityProfile.
using System;

namespace Eclipsia.Core.Combat
{
    /// <summary>How one enemy answers each fixed skill element.</summary>
    public readonly struct AffinityProfile
    {
        public readonly Affinity Radiance;
        public readonly Affinity Ember;
        public readonly Affinity Void;

        public AffinityProfile(Affinity radiance, Affinity ember, Affinity voidAffinity)
        {
            Radiance = radiance;
            Ember = ember;
            Void = voidAffinity;
        }

        public static AffinityProfile Neutral
        {
            get { return new AffinityProfile(Affinity.Neutral, Affinity.Neutral, Affinity.Neutral); }
        }

        /// <summary>Weak to one element, neutral to the rest (common case).</summary>
        public static AffinityProfile WeakTo(Element element)
        {
            return new AffinityProfile(
                element == Element.Radiance ? Affinity.Weak : Affinity.Neutral,
                element == Element.Ember ? Affinity.Weak : Affinity.Neutral,
                element == Element.Void ? Affinity.Weak : Affinity.Neutral);
        }

        public Affinity For(Element element)
        {
            switch (element)
            {
                case Element.Radiance: return Radiance;
                case Element.Ember: return Ember;
                case Element.Void: return Void;
                default: return Affinity.Neutral; // basic chain / Eclipse buff
            }
        }
    }

    /// <summary>One priced hit, before it touches HP. All factors named.</summary>
    public readonly struct DamageQuote
    {
        public readonly SkillId Skill;
        /// <summary>Form skill that priced this hit, -1 = basic/legacy.
        /// Skill stays the legacy id (or BasicChain) for old readers.</summary>
        public readonly int FormSkillIndex;
        public readonly Element Element;
        public readonly Affinity Affinity;
        public readonly double ApRatio;
        /// <summary>AP x ratio, before affinity/Eclipse/other multipliers.</summary>
        public readonly double RawDamage;
        /// <summary>Final / Raw (0 when immune or raw is 0).</summary>
        public readonly double TotalMultiplier;
        public readonly double FinalDamage;
        public bool IsWeakness { get { return Affinity == Affinity.Weak && FinalDamage > 0.0; } }
        public bool IsResisted { get { return Affinity == Affinity.Resistant; } }
        public bool IsImmune { get { return Affinity == Affinity.Immune; } }

        public DamageQuote(SkillId skill, Element element, Affinity affinity,
            double apRatio, double rawDamage, double finalDamage,
            int formSkillIndex = -1)
        {
            Skill = skill;
            FormSkillIndex = formSkillIndex;
            Element = element;
            Affinity = affinity;
            ApRatio = apRatio;
            RawDamage = rawDamage;
            FinalDamage = finalDamage;
            TotalMultiplier = rawDamage > 0.0 ? finalDamage / rawDamage : 0.0;
        }
    }

    public static class DamagePricing
    {
        /// <summary>Price one basic-chain hit. Always Neutral (no element).</summary>
        public static DamageQuote PriceBasicHit(
            double attackPower, int hitIndex, bool eclipseActive, double otherMultiplier = 1.0)
        {
            return PriceBasicHit(attackPower, FormId.Sword, hitIndex,
                eclipseActive, otherMultiplier);
        }

        /// <summary>Price one hit of a form's basic chain (element-neutral).</summary>
        public static DamageQuote PriceBasicHit(
            double attackPower, FormId form, int hitIndex,
            bool eclipseActive, double otherMultiplier = 1.0)
        {
            double ratio = AttackChainRules.SpecFor(form, hitIndex).ApRatio;
            return Price(attackPower, SkillId.BasicChain, Element.None, ratio,
                AffinityProfile.Neutral, eclipseActive, otherMultiplier);
        }

        /// <summary>Price one hit of a form skill/ultimate variant at its
        /// fixed element (ultimates Element.None, as catalogued).</summary>
        public static DamageQuote PriceFormSkillHit(
            double attackPower, FormSkillId skill, AffinityProfile target,
            bool eclipseActive, double otherMultiplier = 1.0)
        {
            FormSkillDefinition def = CrystalFormCatalog.GetSkill(skill);
            SkillId legacy = def.HasLegacySkillId
                ? def.LegacySkillId : SkillId.BasicChain;
            Affinity affinity = target.For(def.Element);
            double raw = attackPower > 0.0 && def.ApRatioPerHit > 0.0
                ? attackPower * def.ApRatioPerHit : 0.0;
            double final = ElyraStats.Damage(attackPower, def.ApRatioPerHit,
                affinity, eclipseActive, otherMultiplier);
            return new DamageQuote(legacy, def.Element, affinity,
                def.ApRatioPerHit, raw, final, (int)skill);
        }

        /// <summary>
        /// Price a whole skill cast at its fixed element (all hits summed:
        /// Dawnbrand 220%, Eclipse burst 400%). For per-hit resolution use
        /// PriceSkillHit so each hit can kill/weakness-flag separately.
        /// </summary>
        public static DamageQuote PriceSkill(
            double attackPower, SkillId skill, AffinityProfile target,
            bool eclipseActive, double otherMultiplier = 1.0)
        {
            SkillDefinition def = SkillCatalog.Get(skill);
            return Price(attackPower, skill, def.Element, def.ApRatio,
                target, eclipseActive, otherMultiplier);
        }

        /// <summary>Price one hit of a skill (Dawnbrand: 110% per hit, twice).</summary>
        public static DamageQuote PriceSkillHit(
            double attackPower, SkillId skill, AffinityProfile target,
            bool eclipseActive, double otherMultiplier = 1.0)
        {
            SkillDefinition def = SkillCatalog.Get(skill);
            return Price(attackPower, skill, def.Element, def.ApRatioPerHit,
                target, eclipseActive, otherMultiplier);
        }

        public static DamageQuote Price(
            double attackPower, SkillId skill, Element element, double apRatio,
            AffinityProfile target, bool eclipseActive, double otherMultiplier = 1.0)
        {
            Affinity affinity = target.For(element);
            double raw = attackPower > 0.0 && apRatio > 0.0 ? attackPower * apRatio : 0.0;
            double final = ElyraStats.Damage(
                attackPower, apRatio, affinity, eclipseActive, otherMultiplier);
            return new DamageQuote(skill, element, affinity, apRatio, raw, final);
        }
    }

    /// <summary>
    /// Ground-plane melee arc test. Caller supplies positions/facing from
    /// the sim (soft auto-aim chooses facing at swing startup; this only
    /// answers "is the target inside the authored arc"). Swept each tick
    /// of the active window by the caller; one-hit-per-swing is the
    /// registry below, so sweeping cannot multi-hit.
    /// </summary>
    public static class ArcHitTest
    {
        /// <summary>ASSUMPTION: centre distance at/under this (+ radius) always hits,
        /// even behind Elyra - point-blank whiffs read as bugs (design-specs).</summary>
        public const float PointBlankUnits = 0.25f;

        public static bool IsInArc(
            Vec2 origin, Vec2 facing, Vec2 target, float targetRadius,
            float rangeUnits, float arcDegrees)
        {
            float radius = targetRadius > 0.0f ? targetRadius : 0.0f;
            Vec2 toTarget = target - origin;
            float distance = toTarget.Length;
            if (distance <= radius + PointBlankUnits) return true;
            if (distance - radius > rangeUnits) return false;
            float facingLength = facing.Length;
            if (facingLength <= 1e-6f) return false; // no facing, no arc hit
            double cos = (facing.X * toTarget.X + facing.Y * toTarget.Y)
                / (facingLength * distance);
            double halfArcCos = Math.Cos(arcDegrees * 0.5 * Math.PI / 180.0);
            return cos >= halfArcCos - 1e-6;
        }
    }

    /// <summary>
    /// One hit per target per swing, however many ticks the swept arc
    /// overlaps it. Fixed capacity (encounter cap is 6 live enemies);
    /// no allocation after construction, safe on the 60 Hz tick.
    /// </summary>
    public sealed class SwingHitRegistry
    {
        public const int DefaultCapacity = 16;

        private readonly int[] _hitIds;
        private int _count;
        private int _swingId;
        private bool _hasSwing;

        public int Count { get { return _count; } }
        public int Capacity { get { return _hitIds.Length; } }

        public SwingHitRegistry(int capacity = DefaultCapacity)
        {
            _hitIds = new int[capacity > 0 ? capacity : DefaultCapacity];
        }

        /// <summary>Begin (or re-enter, same id) a swing. A new id clears hits.</summary>
        public void BeginSwing(int swingId)
        {
            if (_hasSwing && swingId == _swingId) return;
            _swingId = swingId;
            _hasSwing = true;
            _count = 0;
        }

        /// <summary>True exactly once per target per swing.</summary>
        public bool TryRegister(int targetId)
        {
            if (!_hasSwing || Contains(targetId) || _count >= _hitIds.Length) return false;
            _hitIds[_count++] = targetId;
            return true;
        }

        public bool Contains(int targetId)
        {
            for (int i = 0; i < _count; i++)
                if (_hitIds[i] == targetId) return true;
            return false;
        }

        public void Clear()
        {
            _count = 0;
            _hasSwing = false;
        }
    }

    public enum HitOutcomeKind
    {
        Applied = 0,     // damage reached HP (may have killed)
        Immune = 1,      // element immunity: 0 damage, still a landed hit
        NoDamage = 2,    // zero-priced verb (e.g. Eclipse buff) - not a hit
        AlreadyDead = 3, // corpse: nothing applies, death never re-fires
    }

    public readonly struct HitOutcome
    {
        public readonly HitOutcomeKind Kind;
        /// <summary>Damage that actually removed HP (clamped at remaining HP).</summary>
        public readonly double DamageDealt;
        /// <summary>Final damage beyond remaining HP; wasted, reported for feel/telemetry.</summary>
        public readonly double Overkill;
        public readonly double HpBefore;
        public readonly double HpAfter;
        /// <summary>True only on the killing blow, exactly once per enemy.</summary>
        public readonly bool Died;

        public HitOutcome(HitOutcomeKind kind, double damageDealt, double overkill,
            double hpBefore, double hpAfter, bool died)
        {
            Kind = kind;
            DamageDealt = damageDealt;
            Overkill = overkill;
            HpBefore = hpBefore;
            HpAfter = hpAfter;
            Died = died;
        }
    }

    /// <summary>
    /// Enemy HP/death. Deliberately not Elyra's HealthState: no shield,
    /// no repair, no 1 HP floor - enemies die at 0, once. Author MaxHp
    /// from TtkBalance at the encounter's realised DPS and area level
    /// (everything scales); this class adds no hidden scaling.
    /// </summary>
    public sealed class EnemyVitals
    {
        public EnemyTier Tier { get; private set; }
        public AffinityProfile Affinities { get; private set; }
        public double MaxHp { get; private set; }
        public double CurrentHp { get; private set; }
        public bool IsDead { get { return CurrentHp <= 0.0; } }
        public double HpFraction { get { return MaxHp <= 0.0 ? 0.0 : CurrentHp / MaxHp; } }
        /// <summary>0 while alive, 1 after the killing blow. Never more.</summary>
        public int DeathCount { get; private set; }

        // Status payloads (Cinder burn / Umbral mark). The enemy tick loop
        // calls TickStatus() once per 60 Hz sim tick; the attack verb only
        // applies/refreshes them on a landed hit.
        private int _burnTicksLeft;
        private double _burnDamagePerTick;
        private int _markTicksLeft;

        public bool IsBurning { get { return _burnTicksLeft > 0 && !IsDead; } }
        public bool IsMarked { get { return _markTicksLeft > 0 && !IsDead; } }
        /// <summary>Multiplier Elyra's damage gets against this target (mark).</summary>
        public double MarkDamageMultiplier
        {
            get { return IsMarked ? 1.0 + SkillCatalog.UmbralMarkDamageBonusPercent : 1.0; }
        }

        public EnemyVitals(double maxHp, EnemyTier tier, AffinityProfile affinities)
        {
            MaxHp = maxHp > 0.0 ? maxHp : 1.0;
            CurrentHp = MaxHp;
            Tier = tier;
            Affinities = affinities;
        }

        public HitOutcome ApplyHit(DamageQuote quote)
        {
            double before = CurrentHp;
            if (IsDead)
                return new HitOutcome(HitOutcomeKind.AlreadyDead, 0.0, 0.0, before, before, false);
            if (quote.IsImmune)
                return new HitOutcome(HitOutcomeKind.Immune, 0.0, 0.0, before, before, false);
            if (quote.FinalDamage <= 0.0)
                return new HitOutcome(HitOutcomeKind.NoDamage, 0.0, 0.0, before, before, false);

            double dealt = Math.Min(quote.FinalDamage, before);
            CurrentHp = before - dealt;
            bool died = CurrentHp <= 0.0;
            if (died) DeathCount++;
            return new HitOutcome(HitOutcomeKind.Applied, dealt,
                quote.FinalDamage - dealt, before, CurrentHp, died);
        }

        /// <summary>
        /// Apply/refresh Cinder burn: totalDamage spread evenly over the
        /// burn duration. Refresh replaces (never stacks); dead/immune
        /// handling is the caller's - this refuses corpses.
        /// </summary>
        public void ApplyBurn(double totalDamage)
        {
            if (IsDead || totalDamage <= 0.0) return;
            _burnTicksLeft = CombatClock.SecondsToTicksCeil(
                SkillCatalog.CinderBurnDurationSeconds);
            _burnDamagePerTick = totalDamage / _burnTicksLeft;
        }

        /// <summary>Apply/refresh Umbral mark (refresh to full, never stacks).</summary>
        public void ApplyMark()
        {
            if (IsDead) return;
            _markTicksLeft = CombatClock.SecondsToTicksCeil(
                SkillCatalog.UmbralMarkDurationSeconds);
        }

        /// <summary>Reaper's Toll consumes the mark on its payoff hit.</summary>
        public void ClearMark()
        {
            _markTicksLeft = 0;
        }

        /// <summary>
        /// One sim tick of burn + mark countdown. Returns burn damage that
        /// removed HP this tick (0 = none); a burn kill sets Died via
        /// DeathCount/IsDead exactly once, like any killing blow - the
        /// ticking caller frees the encounter slot when it sees the death.
        /// </summary>
        public double TickStatus()
        {
            if (_markTicksLeft > 0) _markTicksLeft--;
            if (IsDead || _burnTicksLeft <= 0) return 0.0;
            _burnTicksLeft--;
            double dealt = Math.Min(_burnDamagePerTick, CurrentHp);
            CurrentHp -= dealt;
            if (CurrentHp <= 0.0) DeathCount++;
            return dealt;
        }

        public void ClearStatus()
        {
            _burnTicksLeft = 0;
            _burnDamagePerTick = 0.0;
            _markTicksLeft = 0;
        }

        /// <summary>Support-role healing. Never revives: dead stays dead.</summary>
        public double Heal(double amount)
        {
            if (amount <= 0.0 || IsDead) return 0.0;
            double healed = Math.Min(amount, MaxHp - CurrentHp);
            CurrentHp += healed;
            return healed;
        }
    }
}
