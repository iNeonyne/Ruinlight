// Eclipsia Framework V2 - Elyra's attack verb, gameplay side.
// Pure C# (no UnityEngine) so it runs headless: the MonoBehaviour layer
// feeds it sim-tick facts (positions, facing, AP) and reads results for
// presentation. All numbers come from Eclipsia.Core.Combat - this file
// forks none of them. Enemy AI/spawning/tokens stay in Gameplay/Enemies;
// a target's OnHit is where the integrator calls EnemyBrain.OnHit() /
// Kill() and frees encounter slots on death.
//
// Cast model (audit fix - skills/ultimate were instant): TryBeginCast /
// TryBeginUltimate enter Startup for the definition's StartupTicks,
// then one hit-ready tick (ResolveCast lands the strike, deduped per
// target per cast), then Recovery. Cancels: skill cancels basic
// recovery; dash and ultimate cancel cast recovery only; nothing
// cancels startup/active; ultimate never cancels a basic swing.
// Locked skills (SkillUnlocks) refuse before anything is spent.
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
        /// <summary>Effects actually applied by this hit (none if immune).</summary>
        public readonly SkillEffectFlags Effects;
        /// <summary>Knockback distance for gameplay to apply (0 = none).</summary>
        public readonly double KnockbackUnits;

        public ResolvedHit(int targetId, DamageQuote quote, HitOutcome outcome)
            : this(targetId, quote, outcome, SkillEffectFlags.None, 0.0)
        {
        }

        public ResolvedHit(int targetId, DamageQuote quote, HitOutcome outcome,
            SkillEffectFlags effects, double knockbackUnits)
        {
            TargetId = targetId;
            Quote = quote;
            Outcome = outcome;
            Effects = effects;
            KnockbackUnits = knockbackUnits;
        }
    }

    public enum CastPhase
    {
        Idle = 0,
        Startup = 1,  // commitment; strike not landed, nothing cancels
        Recovery = 2, // strike landed (or fizzled); dash/ultimate may cancel
    }

    [Flags]
    public enum CastTickEvents
    {
        None = 0,
        HitReady = 1,     // startup finished: ResolveCast THIS tick
        CastEnded = 2,    // recovery finished, back to Idle
        CastFizzled = 4,  // hit-ready tick passed without ResolveCast
    }

    /// <summary>Why a cast/ultimate refused - caller grey-flashes, never silent.</summary>
    public enum CastRefusal
    {
        None = 0,
        Locked = 1,
        OnCooldown = 2,
        AlreadyCasting = 3,
        BasicSwinging = 4,   // startup/active basic, or any basic vs ultimate
        NotASkill = 5,       // basic/ultimate passed to TryBeginCast
        GaugeNotFull = 6,
        Dead = 7,
    }

    /// <summary>
    /// Owns the basic chain, skill cooldowns, unlocks, cast state and
    /// Eclipse timer as one verb surface. Repair energy and the ultimate
    /// gauge stay separate pools (canon); this class only spends them at
    /// the priced moment and reports landed hits so the caller can fill
    /// them at authored rates - fill rates are never invented here.
    /// </summary>
    public sealed class ElyraAttackVerb
    {
        private readonly SwingHitRegistry _swingHits = new SwingHitRegistry();
        private readonly SwingHitRegistry _castHits = new SwingHitRegistry();
        private bool _hitReady;
        private bool _castResolved;

        public AttackChainState Chain { get; private set; }
        public SkillCooldowns Cooldowns { get; private set; }
        public SkillUnlocks Unlocks { get; private set; }
        public EclipseState Eclipse { get; private set; }

        public CastPhase CastPhase { get; private set; }
        /// <summary>Skill being cast; meaningful only while CastPhase != Idle.</summary>
        public SkillId CurrentCast { get; private set; }
        public int CastTicksInPhase { get; private set; }
        /// <summary>Increments per cast; keys the per-cast dedup registry.</summary>
        public int CastId { get; private set; }
        public bool IsCasting { get { return CastPhase != CastPhase.Idle; } }
        /// <summary>True only on the hit-ready tick: ResolveCast now or it fizzles.</summary>
        public bool IsCastHitReady { get { return _hitReady; } }
        public CastRefusal LastRefusal { get; private set; }
        /// <summary>Hitstop ticks presentation should freeze for the last resolve (0 = whiff).</summary>
        public int LastHitstopTicks { get; private set; }

        public ElyraAttackVerb()
        {
            Chain = new AttackChainState();
            Cooldowns = new SkillCooldowns();
            Unlocks = new SkillUnlocks();
            Eclipse = new EclipseState();
            CastPhase = CastPhase.Idle;
            CurrentCast = SkillId.BasicChain;
        }

        public AttackPressResult PressAttack()
        {
            if (IsCasting) return AttackPressResult.Refused;
            return Chain.Press();
        }

        /// <summary>
        /// One 60 Hz sim tick. Cooldowns drain at Eclipse speed (2x while
        /// live) before the Eclipse timer itself ticks down.
        /// </summary>
        public AttackTickEvents Tick(out CastTickEvents castEvents)
        {
            Cooldowns.Tick(Eclipse.CooldownSpeedMultiplier);
            Eclipse.Tick();
            AttackTickEvents chainEvents = Chain.Tick();
            castEvents = TickCast();
            return chainEvents;
        }

        public AttackTickEvents Tick()
        {
            CastTickEvents ignored;
            return Tick(out ignored);
        }

        /// <summary>Hitstop freeze: swing/cast hold, cooldowns/Eclipse keep time.</summary>
        public void TickCooldownsOnly()
        {
            Cooldowns.Tick(Eclipse.CooldownSpeedMultiplier);
            Eclipse.Tick();
        }

        private CastTickEvents TickCast()
        {
            CastTickEvents events = CastTickEvents.None;
            if (CastPhase == CastPhase.Idle) return events;
            if (_hitReady)
            {
                // The hit-ready tick passed. Resolved or not, recovery runs.
                _hitReady = false;
                if (!_castResolved) events |= CastTickEvents.CastFizzled;
            }
            CastTicksInPhase++;
            SkillDefinition def = SkillCatalog.Get(CurrentCast);
            if (CastPhase == CastPhase.Startup && CastTicksInPhase >= def.StartupTicks)
            {
                CastPhase = CastPhase.Recovery;
                CastTicksInPhase = 0;
                _hitReady = true;
                events |= CastTickEvents.HitReady;
            }
            else if (CastPhase == CastPhase.Recovery && CastTicksInPhase >= def.RecoveryTicks)
            {
                CastPhase = CastPhase.Idle;
                CastTicksInPhase = 0;
                events |= CastTickEvents.CastEnded;
            }
            return events;
        }

        /// <summary>Dash/skill cancel out of basic recovery. Caller starts
        /// the dash/skill only when this returns true (or was Idle).</summary>
        public bool TryCancelBasic(AttackCancelKind kind)
        {
            return Chain.TryCancel(kind);
        }

        /// <summary>
        /// Dash/ultimate cancel out of cast RECOVERY only. Startup is
        /// commitment; a skill never cancels another cast. Cancelling
        /// refunds nothing (cooldown/gauge were spent at cast begin).
        /// </summary>
        public bool TryCancelCast(AttackCancelKind kind)
        {
            if (CastPhase != CastPhase.Recovery || _hitReady) return false;
            if (kind != AttackCancelKind.Dash && kind != AttackCancelKind.Ultimate)
                return false;
            CastPhase = CastPhase.Idle;
            CastTicksInPhase = 0;
            _hitReady = false;
            return true;
        }

        /// <summary>
        /// Resolve the live basic swing against targets. Call every tick
        /// of the active window with current positions (swept arc); the
        /// registry guarantees one hit per target per swing. Dead targets
        /// are skipped without consuming a registry slot. Marked targets
        /// take the mark bonus. Returns hits written into results.
        /// </summary>
        public int ResolveBasicSwing(
            Vec2 origin, Vec2 facing, double attackPower,
            IReadOnlyList<IAttackTarget> targets, ResolvedHit[] results)
        {
            LastHitstopTicks = 0;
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
                    attackPower, spec.HitIndex, Eclipse.IsActive,
                    target.Vitals.MarkDamageMultiplier);
                HitOutcome outcome = target.Vitals.ApplyHit(quote);
                target.OnHit(outcome, quote);
                results[written++] = new ResolvedHit(target.Id, quote, outcome);
                NoteHitstop(SkillId.BasicChain, spec.HitIndex, quote, outcome);
            }
            return written;
        }

        /// <summary>
        /// Begin casting one fixed-element skill. Refusal (locked, on
        /// cooldown, already casting, basic startup/active) spends
        /// nothing; LastRefusal says why. A skill cancels basic recovery.
        /// Cooldown starts now; the strike lands via ResolveCast on the
        /// HitReady tick (definition StartupTicks later).
        /// </summary>
        public bool TryBeginCast(SkillId skill)
        {
            LastRefusal = CastRefusal.None;
            if (skill == SkillId.BasicChain || skill == SkillId.EclipseRequiem)
            { LastRefusal = CastRefusal.NotASkill; return false; }
            if (!Unlocks.IsUnlocked(skill))
            { LastRefusal = CastRefusal.Locked; return false; }
            if (IsCasting)
            { LastRefusal = CastRefusal.AlreadyCasting; return false; }
            if (!Cooldowns.IsReady(skill))
            { LastRefusal = CastRefusal.OnCooldown; return false; }
            if (Chain.IsSwinging && !Chain.TryCancel(AttackCancelKind.Skill))
            { LastRefusal = CastRefusal.BasicSwinging; return false; }
            Cooldowns.TryCast(skill);
            BeginCast(skill);
            return true;
        }

        /// <summary>
        /// Begin Eclipse Requiem: full gauge + unlocked, pay 8% max HP
        /// (never below 1 HP, bypasses shield) at cast begin; the 400%
        /// burst and +35%/2x-cooldown-speed buff land on ResolveCast.
        /// Cancels skill recovery; never cancels a basic swing or a
        /// cast startup. Refusal spends nothing.
        /// </summary>
        public bool TryBeginUltimate(UltimateGauge gauge, HealthState health)
        {
            LastRefusal = CastRefusal.None;
            if (!Unlocks.IsUnlocked(SkillId.EclipseRequiem))
            { LastRefusal = CastRefusal.Locked; return false; }
            if (gauge == null || health == null || health.IsDead)
            { LastRefusal = CastRefusal.Dead; return false; }
            if (Chain.IsSwinging)
            { LastRefusal = CastRefusal.BasicSwinging; return false; }
            if (!gauge.IsFull)
            { LastRefusal = CastRefusal.GaugeNotFull; return false; }
            if (IsCasting && !TryCancelCast(AttackCancelKind.Ultimate))
            { LastRefusal = CastRefusal.AlreadyCasting; return false; }
            gauge.TryConsumeAll();
            health.ApplyUltimateSelfDamage();
            BeginCast(SkillId.EclipseRequiem);
            return true;
        }

        private void BeginCast(SkillId skill)
        {
            CurrentCast = skill;
            CastPhase = CastPhase.Startup;
            CastTicksInPhase = 0;
            CastId++;
            _castHits.BeginSwing(CastId);
            _hitReady = false;
            _castResolved = false;
            LastHitstopTicks = 0;
        }

        /// <summary>
        /// Land the cast strike on its hit-ready tick into caller-selected
        /// targets (skill volume/aim is gameplay geometry; pricing,
        /// weakness, mark, burn, dedup and death are decided here).
        /// Each target is hit once per cast (Dawnbrand: both 110% hits);
        /// calling again, or on any other tick, deals nothing. Size
        /// results for targets x HitCount. shieldGranted is Cinder's 8%
        /// ally shield per ally (caller grants it + clears projectiles
        /// when effects say so, even on a whiff). Eclipse burst is not
        /// boosted by its own buff; the buff starts as the burst lands.
        /// </summary>
        public bool ResolveCast(
            double attackPower, double allyMaxHp,
            IReadOnlyList<IAttackTarget> targets, ResolvedHit[] results,
            out int hitCount, out double shieldGranted, out SkillEffectFlags effects)
        {
            hitCount = 0;
            shieldGranted = 0.0;
            effects = SkillEffectFlags.None;
            LastHitstopTicks = 0;
            if (!_hitReady || targets == null || results == null) return false;
            _hitReady = false;
            _castResolved = true;

            SkillDefinition def = SkillCatalog.Get(CurrentCast);
            effects = def.Effects;
            if (CurrentCast == SkillId.CinderHalo)
                shieldGranted = SkillCatalog.CinderShieldAmount(allyMaxHp);
            bool eclipseBoost = CurrentCast != SkillId.EclipseRequiem && Eclipse.IsActive;

            for (int i = 0; i < targets.Count; i++)
            {
                IAttackTarget target = targets[i];
                if (target == null || target.Vitals == null || target.Vitals.IsDead) continue;
                if (_castHits.Contains(target.Id)) continue;
                if (hitCount + def.HitCount > results.Length) continue;
                if (!_castHits.TryRegister(target.Id)) continue;
                for (int hit = 0; hit < def.HitCount; hit++)
                {
                    if (target.Vitals.IsDead && hit > 0) break;
                    DamageQuote quote = DamagePricing.PriceSkillHit(
                        attackPower, CurrentCast, target.Vitals.Affinities,
                        eclipseBoost, target.Vitals.MarkDamageMultiplier);
                    HitOutcome outcome = target.Vitals.ApplyHit(quote);
                    SkillEffectFlags applied = SkillEffectFlags.None;
                    double knockback = 0.0;
                    if (outcome.Kind == HitOutcomeKind.Applied)
                    {
                        applied = def.Effects;
                        if ((def.Effects & SkillEffectFlags.Burn) != 0)
                            target.Vitals.ApplyBurn(ElyraStats.Damage(
                                attackPower, SkillCatalog.CinderBurnTotalApRatio,
                                quote.Affinity, eclipseBoost));
                        if ((def.Effects & SkillEffectFlags.Mark) != 0)
                            target.Vitals.ApplyMark();
                        if ((def.Effects & SkillEffectFlags.Knockback) != 0)
                            knockback = SkillCatalog.CinderKnockbackUnits;
                    }
                    target.OnHit(outcome, quote);
                    results[hitCount++] = new ResolvedHit(
                        target.Id, quote, outcome, applied, knockback);
                    NoteHitstop(CurrentCast, 0, quote, outcome);
                }
            }

            if (CurrentCast == SkillId.EclipseRequiem) Eclipse.Activate();
            return true;
        }

        private void NoteHitstop(SkillId skill, int basicHitIndex,
            DamageQuote quote, HitOutcome outcome)
        {
            if (outcome.Kind != HitOutcomeKind.Applied) return;
            int ticks = HitstopRules.TicksFor(
                skill, basicHitIndex, quote.IsWeakness, outcome.Died);
            if (ticks > LastHitstopTicks) LastHitstopTicks = ticks;
        }

        /// <summary>
        /// Death / sanctuary: chain, cast, cooldowns, Eclipse, registries
        /// reset. Unlocks are story progress and are NOT reset.
        /// </summary>
        public void ResetForSanctuary()
        {
            Chain.Reset();
            Cooldowns.ResetAll();
            Eclipse.Clear();
            _swingHits.Clear();
            _castHits.Clear();
            CastPhase = CastPhase.Idle;
            CastTicksInPhase = 0;
            _hitReady = false;
            _castResolved = false;
            LastHitstopTicks = 0;
        }
    }
}
