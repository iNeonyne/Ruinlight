// Eclipsia Framework V2 ticket A - Elyra's attack verb, gameplay side.
// Pure C# (no UnityEngine) so it runs headless: the MonoBehaviour layer
// feeds it sim-tick facts (positions, facing, AP) and reads results for
// presentation (hitstop/flash/numbers are presentation, never decided
// here). All numbers come from Eclipsia.Core.Combat - this file forks
// none of them. Enemy AI/spawning/tokens stay in Gameplay/Enemies; a
// target's OnHit is where the integrator calls EnemyBrain.OnHit() /
// Kill() and frees encounter slots on death.
using System;
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Combat;

namespace Eclipsia.Gameplay.Combat
{
    /// <summary>One hittable enemy as the attack verb sees it.</summary>
    public interface IAttackTarget
    {
        int Id { get; }
        Vec2 Position { get; }
        float Radius { get; }
        EnemyVitals Vitals { get; }
        /// <summary>Landed-hit hook (interrupt points, aggro, death cleanup).</summary>
        void OnHit(HitOutcome outcome, DamageQuote quote);
    }

    public readonly struct ResolvedHit
    {
        public readonly int TargetId;
        public readonly DamageQuote Quote;
        public readonly HitOutcome Outcome;

        public ResolvedHit(int targetId, DamageQuote quote, HitOutcome outcome)
        {
            TargetId = targetId;
            Quote = quote;
            Outcome = outcome;
        }
    }

    /// <summary>
    /// Owns the basic chain, skill cooldowns and Eclipse timer as one
    /// verb surface. Repair energy and the ultimate gauge stay separate
    /// pools (canon); this class only spends them at the priced moment
    /// and reports landed hits so the caller can fill them at authored
    /// rates - fill rates are never invented here.
    /// </summary>
    public sealed class ElyraAttackVerb
    {
        private readonly SwingHitRegistry _swingHits = new SwingHitRegistry();

        public AttackChainState Chain { get; private set; }
        public SkillCooldowns Cooldowns { get; private set; }
        public EclipseState Eclipse { get; private set; }

        public ElyraAttackVerb()
        {
            Chain = new AttackChainState();
            Cooldowns = new SkillCooldowns();
            Eclipse = new EclipseState();
        }

        public AttackPressResult PressAttack()
        {
            return Chain.Press();
        }

        /// <summary>One 60 Hz sim tick. Skip Chain ticks only via hitstop:
        /// call TickCooldownsOnly() then, so cooldowns/Eclipse keep time
        /// while the swing freezes (local clocks, design-specs).</summary>
        public AttackTickEvents Tick()
        {
            Cooldowns.Tick();
            Eclipse.Tick();
            return Chain.Tick();
        }

        public void TickCooldownsOnly()
        {
            Cooldowns.Tick();
            Eclipse.Tick();
        }

        /// <summary>Dash/skill cancel out of basic recovery. Caller starts
        /// the dash/skill only when this returns true (or was Idle).</summary>
        public bool TryCancelBasic(AttackCancelKind kind)
        {
            return Chain.TryCancel(kind);
        }

        /// <summary>
        /// Resolve the live basic swing against targets. Call every tick
        /// of the active window with current positions (swept arc); the
        /// registry guarantees one hit per target per swing. Dead targets
        /// are skipped without consuming a registry slot. Returns the
        /// number of hits written into <paramref name="results"/>.
        /// </summary>
        public int ResolveBasicSwing(
            Vec2 origin, Vec2 facing, double attackPower,
            IReadOnlyList<IAttackTarget> targets, ResolvedHit[] results)
        {
            if (!Chain.IsHitWindowOpen || targets == null || results == null) return 0;
            _swingHits.BeginSwing(Chain.SwingId);
            SwingSpec spec = Chain.CurrentSpec;
            int written = 0;
            for (int i = 0; i < targets.Count && written < results.Length; i++)
            {
                IAttackTarget target = targets[i];
                if (target == null || target.Vitals == null || target.Vitals.IsDead) continue;
                if (_swingHits.Contains(target.Id)) continue;
                if (!ArcHitTest.IsInArc(origin, facing, target.Position, target.Radius,
                        spec.RangeUnits, spec.ArcDegrees))
                    continue;
                if (!_swingHits.TryRegister(target.Id)) continue;
                DamageQuote quote = DamagePricing.PriceBasicHit(
                    attackPower, spec.HitIndex, Eclipse.IsActive);
                HitOutcome outcome = target.Vitals.ApplyHit(quote);
                target.OnHit(outcome, quote);
                results[written++] = new ResolvedHit(target.Id, quote, outcome);
            }
            return written;
        }

        /// <summary>
        /// Cast one fixed-element skill into caller-selected targets
        /// (skill volume/aim is gameplay geometry; pricing, weakness,
        /// cooldown and death are decided here). Refusal - on cooldown,
        /// or not a damage skill - changes nothing and deals no damage;
        /// the caller grey-flashes. Cinder Halo's shield amount is
        /// reported for the caller to grant to Elyra's HealthState.
        /// A skill cast cancels basic recovery (caller checks
        /// TryCancelBasic(Skill) first when a swing is live).
        /// </summary>
        public bool TryCastSkill(
            SkillId skill, double attackPower, double elyraMaxHp,
            IReadOnlyList<IAttackTarget> targets, ResolvedHit[] results,
            out int hitCount, out double shieldGranted)
        {
            hitCount = 0;
            shieldGranted = 0.0;
            if (skill == SkillId.BasicChain || skill == SkillId.EclipseRequiem) return false;
            if (targets == null || results == null) return false;
            if (!Cooldowns.TryCast(skill)) return false;

            if (skill == SkillId.CinderHalo)
                shieldGranted = SkillCatalog.CinderShieldAmount(elyraMaxHp);

            for (int i = 0; i < targets.Count && hitCount < results.Length; i++)
            {
                IAttackTarget target = targets[i];
                if (target == null || target.Vitals == null || target.Vitals.IsDead) continue;
                DamageQuote quote = DamagePricing.PriceSkill(
                    attackPower, skill, target.Vitals.Affinities, Eclipse.IsActive);
                HitOutcome outcome = target.Vitals.ApplyHit(quote);
                target.OnHit(outcome, quote);
                results[hitCount++] = new ResolvedHit(target.Id, quote, outcome);
            }
            return true;
        }

        /// <summary>
        /// Eclipse Requiem: consume the full gauge, pay 8% max HP (never
        /// below 1 HP, bypasses shield), start +35% for 12 s. All three
        /// resources stay visibly separate; refusal spends nothing.
        /// </summary>
        public bool TryActivateUltimate(UltimateGauge gauge, HealthState health)
        {
            if (gauge == null || health == null || health.IsDead) return false;
            if (!gauge.TryConsumeAll()) return false;
            health.ApplyUltimateSelfDamage();
            Eclipse.Activate();
            return true;
        }

        /// <summary>Death / sanctuary: chain, cooldowns, Eclipse, registry reset.</summary>
        public void ResetForSanctuary()
        {
            Chain.Reset();
            Cooldowns.ResetAll();
            Eclipse.Clear();
            _swingHits.Clear();
        }
    }
}
