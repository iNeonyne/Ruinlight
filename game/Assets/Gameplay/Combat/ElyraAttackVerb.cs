// Eclipsia Framework V2 - Elyra's attack verb, gameplay side.
// Pure C# (no UnityEngine) so it runs headless: the MonoBehaviour layer
// feeds it sim-tick facts (positions, facing, AP) and reads results for
// presentation. All numbers come from Eclipsia.Core.Combat - this file
// forks none of them. Enemy AI/spawning/tokens stay in Gameplay/Enemies;
// a target's OnHit is where the integrator calls EnemyBrain.OnHit() /
// Kill() and frees encounter slots on death.
//
// Crystal forms (ticket CF-2, canon crystal-forms/DESIGN.md): the verb
// owns FormState (current/unlocked/morph/switch-cooldown/ult lock),
// FormSkillUnlocks (story gating) and FormSkillCooldowns (per skill,
// persist across forms, keep ticking). Skill buttons cast the CURRENT
// form's kit only; a legacy SkillId cast maps to its form Skill 1 and
// refuses in the wrong form - no early access, no rotation exploit.
// Switching: 0.35 s morph + 1 s switch cooldown, cancels basic recovery
// only, never cancels a cast or basic startup/active, grants no
// i-frames. During the morph basic/skill/ultimate refuse (shards are
// reassembling; ASSUMPTION where the design is silent) - dash, repair
// and movement stay live in CombatLoop. The ultimate locks the form
// from cast begin until its 12 s buff ends.
//
// Cast model: TryBeginCast / TryBeginUltimate enter Startup for the
// definition's StartupTicks, then one hit-ready tick (ResolveCast
// lands the strike, deduped per target per cast), then Recovery.
// Cancels: skill cancels basic recovery; dash and ultimate cancel cast
// recovery only; nothing cancels startup/active; ultimate never
// cancels a basic swing. Locked skills refuse before anything is spent.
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
        /// <summary>Knockback distance for gameplay to apply (0 = none;
        /// negative = pull toward Elyra, Radiant Waltz / Scythe finisher).</summary>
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
        MorphCompleted = 8, // form morph finished this tick; new kit live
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
        Morphing = 8,        // shards reassembling; weapon not formed yet
        WrongForm = 9,       // skill belongs to another form's kit
        OrbitActive = 10,    // Grave Orbit: basic blocked while blade orbits
    }

    /// <summary>
    /// Owns the basic chain, crystal form state, skill cooldowns,
    /// unlocks, cast state and Eclipse timer as one verb surface.
    /// Repair energy and the ultimate gauge stay separate pools (canon);
    /// this class only spends them at the priced moment and reports
    /// landed hits so the caller can fill them at authored rates.
    /// </summary>
    public sealed class ElyraAttackVerb
    {
        /// <summary>ASSUMPTION Grave Orbit lifetime: 2 orbits over 2.0 s
        /// (design prices radius/orbits, not duration).</summary>
        public const int GraveOrbitDurationTicks = 120;
        /// <summary>ASSUMPTION pull distance, Waltz / Scythe finisher.</summary>
        public const double PullUnits = 0.8;
        /// <summary>ASSUMPTION knockback for Forgeheart burst / Waltz none;
        /// Cinder keeps its catalogued 1.2 u.</summary>
        public const double ForgeheartKnockbackUnits = 1.2;

        private readonly SwingHitRegistry _swingHits = new SwingHitRegistry();
        private readonly SwingHitRegistry _castHits = new SwingHitRegistry();
        private bool _hitReady;
        private bool _castResolved;
        private int _graveOrbitTicksLeft;
        private FormId _activeUltimateForm;
        private bool _hasActiveUltimateForm;

        public AttackChainState Chain { get; private set; }
        /// <summary>Per-form-skill cooldowns; persist across forms.</summary>
        public FormSkillCooldowns Cooldowns { get; private set; }
        /// <summary>Story unlock flags for the 9 skills + ultimates.</summary>
        public FormSkillUnlocks Unlocks { get; private set; }
        /// <summary>Current/unlocked forms, morph + switch timers, ult lock.</summary>
        public FormState Forms { get; private set; }
        public EclipseState Eclipse { get; private set; }

        public CastPhase CastPhase { get; private set; }
        /// <summary>Legacy view of the live cast; meaningful only while casting.</summary>
        public SkillId CurrentCast { get; private set; }
        /// <summary>Form skill being cast; meaningful only while casting.</summary>
        public FormSkillId CurrentFormCast { get; private set; }
        public int CastTicksInPhase { get; private set; }
        /// <summary>Increments per cast; keys the per-cast dedup registry.</summary>
        public int CastId { get; private set; }
        public bool IsCasting { get { return CastPhase != CastPhase.Idle; } }
        /// <summary>True only on the hit-ready tick: ResolveCast now or it fizzles.</summary>
        public bool IsCastHitReady { get { return _hitReady; } }
        public CastRefusal LastRefusal { get; private set; }
        /// <summary>Hitstop ticks presentation should freeze for the last resolve (0 = whiff).</summary>
        public int LastHitstopTicks { get; private set; }

        public FormId CurrentForm { get { return Forms.CurrentForm; } }
        public bool IsMorphing { get { return Forms.IsMorphing; } }
        public bool GraveOrbitActive { get { return _graveOrbitTicksLeft > 0; } }
        public int GraveOrbitTicksLeft { get { return _graveOrbitTicksLeft; } }
        /// <summary>Form whose ultimate variant is enhancing Elyra now.</summary>
        public bool TryGetActiveUltimateForm(out FormId form)
        {
            form = _activeUltimateForm;
            return _hasActiveUltimateForm && Eclipse.IsActive;
        }

        public ElyraAttackVerb()
        {
            Chain = new AttackChainState();
            Cooldowns = new FormSkillCooldowns();
            Unlocks = new FormSkillUnlocks();
            Forms = new FormState();
            Eclipse = new EclipseState();
            CastPhase = CastPhase.Idle;
            CurrentCast = SkillId.BasicChain;
            CurrentFormCast = FormSkillId.DawnbrandArc;
        }

        // ---------------------------------------------------------- unlocks

        /// <summary>
        /// Legacy story unlock: Dawnbrand = Ch.1 resonance skill;
        /// Cinder/Umbral also unlock their form (Ch.2 Sword / Ch.4
        /// Scythe beats); Eclipse = ultimates (Ch.8).
        /// </summary>
        public void Unlock(SkillId skill)
        {
            FormSkillId formSkill;
            if (CrystalFormCatalog.TryMapLegacySkill(skill, out formSkill))
            {
                FormSkillDefinition def = CrystalFormCatalog.GetSkill(formSkill);
                if (def.Form != FormId.DualBlades) Forms.Unlock(def.Form);
            }
            Unlocks.Unlock(skill);
        }

        /// <summary>Form unlock beat: form + its Skill 1 together.</summary>
        public void UnlockForm(FormId form)
        {
            Forms.Unlock(form);
            Unlocks.UnlockSkill(CrystalFormCatalog.GetForm(form).Skill1);
        }

        /// <summary>Skill 2/3 milestone (crystal upgrade / skill tree).</summary>
        public void UnlockFormSkill(FormSkillId skill)
        {
            Unlocks.UnlockSkill(skill);
        }

        public void UnlockUltimates()
        {
            Unlocks.UnlockUltimates();
        }

        public bool IsUnlocked(SkillId skill)
        {
            FormSkillId formSkill;
            if (CrystalFormCatalog.TryMapLegacySkill(skill, out formSkill))
                return Unlocks.IsUnlocked(formSkill, Forms);
            return Unlocks.IsUnlocked(skill);
        }

        public bool IsUnlocked(FormSkillId skill)
        {
            return Unlocks.IsUnlocked(skill, Forms);
        }

        /// <summary>HUD locked reason for a form skill; "" when unlocked.</summary>
        public string LockedReason(FormSkillId skill)
        {
            return Unlocks.LockedReason(skill, Forms);
        }

        // ---------------------------------------------------------- switching

        /// <summary>
        /// Start a morph to <paramref name="target"/>. Cancels basic
        /// recovery only; refuses (nothing spent, denial says why) while
        /// casting, in basic startup/active, orbiting, ult-locked,
        /// morphing, on switch cooldown, or into a locked form.
        /// </summary>
        public bool TrySwitchForm(FormId target, out FormSwitchDenial denial)
        {
            if (Forms.UltimateLockActive)
            { denial = FormSwitchDenial.UltimateLocked; return false; }
            if (IsCasting) { denial = FormSwitchDenial.Casting; return false; }
            if (GraveOrbitActive) { denial = FormSwitchDenial.OrbitActive; return false; }
            if (Chain.IsSwinging && Chain.Phase != SwingPhase.Recovery)
            { denial = FormSwitchDenial.BasicCommitment; return false; }
            if (!Forms.CanSwitch(target, out denial)) return false;
            if (Chain.IsSwinging)
                Chain.TryCancel(AttackCancelKind.FormSwitch);
            return Forms.TrySwitch(target, out denial);
        }

        /// <summary>Form-button tap: cycle to the next unlocked form.</summary>
        public bool TrySwitchNextForm(out FormSwitchDenial denial)
        {
            if (Forms.UnlockedCount < 2)
            { denial = FormSwitchDenial.NoOtherForm; return false; }
            for (int step = 1; step <= CrystalFormCatalog.FormCount; step++)
            {
                FormId candidate = (FormId)(((int)Forms.CurrentForm + step)
                    % CrystalFormCatalog.FormCount);
                if (Forms.IsUnlocked(candidate))
                    return TrySwitchForm(candidate, out denial);
            }
            denial = FormSwitchDenial.NoOtherForm;
            return false;
        }

        public AttackPressResult PressAttack()
        {
            if (IsCasting || IsMorphing || GraveOrbitActive)
                return AttackPressResult.Refused;
            return Chain.Press();
        }

        /// <summary>
        /// One 60 Hz sim tick. Cooldowns drain at Eclipse speed (2x while
        /// live) in every form; morph/switch timers and Grave Orbit
        /// advance; morph completion adopts the new form's basic chain.
        /// </summary>
        public AttackTickEvents Tick(out CastTickEvents castEvents)
        {
            Cooldowns.Tick(Eclipse.CooldownSpeedMultiplier);
            Eclipse.Tick();
            if (!Eclipse.IsActive) _hasActiveUltimateForm = false;
            SyncUltimateLock();
            if (_graveOrbitTicksLeft > 0) _graveOrbitTicksLeft--;
            AttackTickEvents chainEvents = Chain.Tick();
            castEvents = TickCast();
            if (Forms.Tick())
            {
                Chain.SetForm(Forms.CurrentForm);
                castEvents |= CastTickEvents.MorphCompleted;
            }
            return chainEvents;
        }

        public AttackTickEvents Tick()
        {
            CastTickEvents ignored;
            return Tick(out ignored);
        }

        /// <summary>Hitstop freeze: swing/cast/morph hold, cooldowns/Eclipse keep time.</summary>
        public void TickCooldownsOnly()
        {
            Cooldowns.Tick(Eclipse.CooldownSpeedMultiplier);
            Eclipse.Tick();
            if (!Eclipse.IsActive) _hasActiveUltimateForm = false;
            SyncUltimateLock();
        }

        private void SyncUltimateLock()
        {
            bool ultCasting = IsCasting
                && CrystalFormCatalog.GetSkill(CurrentFormCast).IsUltimate;
            Forms.SetUltimateLock(Eclipse.IsActive || ultCasting);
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
            FormSkillDefinition def = CrystalFormCatalog.GetSkill(CurrentFormCast);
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
            SyncUltimateLock();
            return true;
        }

        /// <summary>
        /// Resolve the live basic swing against targets. Call every tick
        /// of the active window with current positions (swept arc); the
        /// registry guarantees one hit per target per swing. Dead targets
        /// are skipped without consuming a registry slot. Marked targets
        /// take the mark bonus. Twin Seraphim phantom blades mirror each
        /// landed basic hit at 40% AP. Returns hits written into results.
        /// </summary>
        public int ResolveBasicSwing(
            Vec2 origin, Vec2 facing, double attackPower,
            IReadOnlyList<IAttackTarget> targets, ResolvedHit[] results)
        {
            LastHitstopTicks = 0;
            if (!Chain.IsHitWindowOpen || targets == null || results == null) return 0;
            _swingHits.BeginSwing(Chain.SwingId);
            SwingSpec spec = Chain.CurrentSpec;
            FormId form = Forms.CurrentForm;
            FormId ultForm;
            bool paleHarvest = TryGetActiveUltimateForm(out ultForm)
                && ultForm == FormId.Scythe;
            bool phantom = TryGetActiveUltimateForm(out ultForm)
                && ultForm == FormId.DualBlades;
            float range = spec.RangeUnits * (paleHarvest
                ? (float)CrystalFormCatalog.PaleHarvestArcRadiusMultiplier : 1f);
            bool finisherPull = spec.IsFinisher
                && CrystalFormCatalog.GetForm(form).FinisherPullsLightEnemies;
            int written = 0;
            for (int i = 0; i < targets.Count && written < results.Length; i++)
            {
                IAttackTarget target = targets[i];
                if (target == null || target.Vitals == null || target.Vitals.IsDead) continue;
                if (_swingHits.Contains(target.Id)) continue;
                if (!ArcHitTest.IsInArc(origin, facing, target.Position, target.Radius,
                        range, spec.ArcDegrees))
                    continue;
                if (!_swingHits.TryRegister(target.Id)) continue;
                DamageQuote quote = DamagePricing.PriceBasicHit(
                    attackPower, form, spec.HitIndex, Eclipse.IsActive,
                    target.Vitals.MarkDamageMultiplier);
                HitOutcome outcome = target.Vitals.ApplyHit(quote);
                target.OnHit(outcome, quote);
                double pull = finisherPull
                    && outcome.Kind == HitOutcomeKind.Applied ? -PullUnits : 0.0;
                results[written++] = new ResolvedHit(
                    target.Id, quote, outcome, SkillEffectFlags.None, pull);
                NoteBasicHitstop(form, spec.HitIndex, quote, outcome);
                if (phantom && written < results.Length
                    && outcome.Kind == HitOutcomeKind.Applied
                    && !target.Vitals.IsDead)
                {
                    DamageQuote phantomQuote = DamagePricing.Price(
                        attackPower, SkillId.BasicChain, Element.None,
                        CrystalFormCatalog.TwinSeraphimPhantomApRatio,
                        AffinityProfile.Neutral, Eclipse.IsActive,
                        target.Vitals.MarkDamageMultiplier);
                    HitOutcome phantomOutcome = target.Vitals.ApplyHit(phantomQuote);
                    target.OnHit(phantomOutcome, phantomQuote);
                    results[written++] = new ResolvedHit(
                        target.Id, phantomQuote, phantomOutcome);
                }
            }
            return written;
        }

        /// <summary>
        /// Begin casting a skill of the CURRENT form. Refusal (locked,
        /// wrong form, morphing, on cooldown, already casting, basic
        /// startup/active) spends nothing; LastRefusal says why. A skill
        /// cancels basic recovery. Cooldown starts now and persists
        /// across forms; the strike lands via ResolveCast on the
        /// HitReady tick (definition StartupTicks later).
        /// </summary>
        public bool TryBeginCast(FormSkillId skill)
        {
            LastRefusal = CastRefusal.None;
            FormSkillDefinition def = CrystalFormCatalog.GetSkill(skill);
            if (def.IsUltimate) { LastRefusal = CastRefusal.NotASkill; return false; }
            if (IsCasting) { LastRefusal = CastRefusal.AlreadyCasting; return false; }
            if (IsMorphing) { LastRefusal = CastRefusal.Morphing; return false; }
            if (def.Form != Forms.CurrentForm)
            { LastRefusal = CastRefusal.WrongForm; return false; }
            if (!Unlocks.IsUnlocked(skill, Forms))
            { LastRefusal = CastRefusal.Locked; return false; }
            if (!Cooldowns.IsReady(skill))
            { LastRefusal = CastRefusal.OnCooldown; return false; }
            if (Chain.IsSwinging && !Chain.TryCancel(AttackCancelKind.Skill))
            { LastRefusal = CastRefusal.BasicSwinging; return false; }
            Cooldowns.TryCast(skill);
            BeginCast(skill);
            return true;
        }

        /// <summary>Legacy cast: maps to the form Skill 1, same gating.</summary>
        public bool TryBeginCast(SkillId skill)
        {
            FormSkillId formSkill;
            if (!CrystalFormCatalog.TryMapLegacySkill(skill, out formSkill))
            { LastRefusal = CastRefusal.NotASkill; return false; }
            return TryBeginCast(formSkill);
        }

        /// <summary>
        /// Begin the current form's Eclipse Requiem variant: ultimates
        /// unlocked (Ch.8), full shared gauge, pay 8% max HP (never
        /// below 1 HP, bypasses shield) at cast begin; the 400% burst
        /// and 12 s form enhancement land on ResolveCast, and the form
        /// locks from cast begin until the buff ends. Cancels skill
        /// recovery; never cancels a basic swing or a cast startup.
        /// Refusal spends nothing.
        /// </summary>
        public bool TryBeginUltimate(UltimateGauge gauge, HealthState health)
        {
            LastRefusal = CastRefusal.None;
            if (!Unlocks.UltimatesUnlocked)
            { LastRefusal = CastRefusal.Locked; return false; }
            if (gauge == null || health == null || health.IsDead)
            { LastRefusal = CastRefusal.Dead; return false; }
            if (IsMorphing) { LastRefusal = CastRefusal.Morphing; return false; }
            if (Chain.IsSwinging)
            { LastRefusal = CastRefusal.BasicSwinging; return false; }
            if (!gauge.IsFull)
            { LastRefusal = CastRefusal.GaugeNotFull; return false; }
            if (IsCasting && !TryCancelCast(AttackCancelKind.Ultimate))
            { LastRefusal = CastRefusal.AlreadyCasting; return false; }
            gauge.TryConsumeAll();
            health.ApplyUltimateSelfDamage();
            BeginCast(CrystalFormCatalog.GetForm(Forms.CurrentForm).Ultimate);
            SyncUltimateLock();
            return true;
        }

        private void BeginCast(FormSkillId skill)
        {
            CurrentFormCast = skill;
            FormSkillDefinition def = CrystalFormCatalog.GetSkill(skill);
            CurrentCast = def.HasLegacySkillId ? def.LegacySkillId : SkillId.BasicChain;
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
        /// Each target is hit once per cast (multi-hit skills land every
        /// hit); calling again, or on any other tick, deals nothing.
        /// Size results for targets x HitCount. shieldGranted is the
        /// cast's shield per ally (Cinder 8%, Forgeheart 14%, +50% under
        /// Cinder Sovereign); caller grants it even on a whiff, and
        /// clears enemy projectiles when effects say so. The Eclipse
        /// burst is not boosted by its own buff; the buff + form lock
        /// run from the burst. Grave Orbit starts its orbit here.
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

            FormSkillDefinition def = CrystalFormCatalog.GetSkill(CurrentFormCast);
            effects = def.Effects;
            FormId ultForm;
            bool sovereign = TryGetActiveUltimateForm(out ultForm)
                && ultForm == FormId.Sword;
            bool paleHarvest = TryGetActiveUltimateForm(out ultForm)
                && ultForm == FormId.Scythe;
            if (def.ShieldPercentOfMaxHp > 0.0 && allyMaxHp > 0.0)
            {
                shieldGranted = allyMaxHp * def.ShieldPercentOfMaxHp;
                if (sovereign)
                    shieldGranted *= CrystalFormCatalog.CinderSovereignShieldMultiplier;
            }
            bool eclipseBoost = !def.IsUltimate && Eclipse.IsActive;

            for (int i = 0; i < targets.Count; i++)
            {
                IAttackTarget target = targets[i];
                if (target == null || target.Vitals == null || target.Vitals.IsDead) continue;
                if (_castHits.Contains(target.Id)) continue;
                if (hitCount + def.HitCount > results.Length) continue;
                if (!_castHits.TryRegister(target.Id)) continue;
                bool wasMarked = target.Vitals.IsMarked;
                for (int hit = 0; hit < def.HitCount; hit++)
                {
                    if (target.Vitals.IsDead && hit > 0) break;
                    double other = target.Vitals.MarkDamageMultiplier;
                    if (CurrentFormCast == FormSkillId.ReapersToll && wasMarked)
                        other *= 1.0 + CrystalFormCatalog.ReapersTollMarkedBonusPercent;
                    DamageQuote quote = DamagePricing.PriceFormSkillHit(
                        attackPower, CurrentFormCast, target.Vitals.Affinities,
                        eclipseBoost, other);
                    HitOutcome outcome = target.Vitals.ApplyHit(quote);
                    SkillEffectFlags applied = SkillEffectFlags.None;
                    double knockback = 0.0;
                    if (outcome.Kind == HitOutcomeKind.Applied)
                    {
                        applied = def.Effects;
                        // Cinder's burn is its own payload; Emberfall's
                        // burning ground is a CombatLoop zone, not a DoT
                        // on every cleaved target.
                        if (CurrentFormCast == FormSkillId.CinderHalo)
                            target.Vitals.ApplyBurn(ElyraStats.Damage(
                                attackPower, SkillCatalog.CinderBurnTotalApRatio,
                                quote.Affinity, eclipseBoost));
                        if ((def.Effects & SkillEffectFlags.Mark) != 0)
                            target.Vitals.ApplyMark();
                        if ((def.Effects & SkillEffectFlags.Knockback) != 0)
                            knockback = CurrentFormCast == FormSkillId.ForgeheartAegis
                                ? ForgeheartKnockbackUnits
                                : SkillCatalog.CinderKnockbackUnits;
                        if ((def.FormEffects & FormSkillEffectFlags.PullsLightEnemiesInward) != 0)
                            knockback = -PullUnits;
                    }
                    target.OnHit(outcome, quote);
                    results[hitCount++] = new ResolvedHit(
                        target.Id, quote, outcome, applied, knockback);
                    NoteHitstop(def, quote, outcome);
                }
                // Reaper's Toll consumes the mark it paid out on, unless
                // Pale Harvest suspends consumption.
                if (CurrentFormCast == FormSkillId.ReapersToll && wasMarked
                    && !paleHarvest)
                    target.Vitals.ClearMark();
            }

            if (CurrentFormCast == FormSkillId.GraveOrbit)
                _graveOrbitTicksLeft = GraveOrbitDurationTicks;
            if (def.IsUltimate)
            {
                Eclipse.Activate();
                _activeUltimateForm = def.Form;
                _hasActiveUltimateForm = true;
                SyncUltimateLock();
            }
            return true;
        }

        /// <summary>
        /// One Grave Orbit pass hit (CombatLoop owns orbit geometry and
        /// per-target pass counting; pricing/mark/death decided here).
        /// </summary>
        public bool ResolveGraveOrbitHit(
            double attackPower, IAttackTarget target, out ResolvedHit result)
        {
            result = new ResolvedHit();
            if (!GraveOrbitActive || target == null || target.Vitals == null
                || target.Vitals.IsDead)
                return false;
            DamageQuote quote = DamagePricing.PriceFormSkillHit(
                attackPower, FormSkillId.GraveOrbit, target.Vitals.Affinities,
                Eclipse.IsActive, target.Vitals.MarkDamageMultiplier);
            HitOutcome outcome = target.Vitals.ApplyHit(quote);
            target.OnHit(outcome, quote);
            result = new ResolvedHit(target.Id, quote, outcome);
            return true;
        }

        private void NoteBasicHitstop(FormId form, int hitIndex,
            DamageQuote quote, HitOutcome outcome)
        {
            if (outcome.Kind != HitOutcomeKind.Applied) return;
            int ticks = HitstopRules.TicksFor(
                form, hitIndex, quote.IsWeakness, outcome.Died);
            if (ticks > LastHitstopTicks) LastHitstopTicks = ticks;
        }

        private void NoteHitstop(FormSkillDefinition def,
            DamageQuote quote, HitOutcome outcome)
        {
            if (outcome.Kind != HitOutcomeKind.Applied) return;
            int ticks = HitstopRules.TicksFor(
                def.IsUltimate ? SkillId.EclipseRequiem
                    : (def.HasLegacySkillId ? def.LegacySkillId : SkillId.Dawnbrand),
                0, quote.IsWeakness, outcome.Died);
            if (ticks > LastHitstopTicks) LastHitstopTicks = ticks;
        }

        /// <summary>
        /// Death / sanctuary: chain, cast, cooldowns, Eclipse, morph,
        /// orbit and registries reset. Form + skill unlocks are story
        /// progress and are NOT reset; current form is kept.
        /// </summary>
        public void ResetForSanctuary()
        {
            Chain.SetForm(Forms.CurrentForm);
            Cooldowns.ResetAll();
            Eclipse.Clear();
            _hasActiveUltimateForm = false;
            Forms.ResetTimers();
            _graveOrbitTicksLeft = 0;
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
