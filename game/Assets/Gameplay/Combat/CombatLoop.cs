// Integrator combat loop: the one 60 Hz tick that wires buffered input
// -> dash/form/verb verbs -> hit resolution -> pools, per the Core
// Combat integration contract. Pure C# (no UnityEngine): bootstrap
// feeds positions/facing/targets and owns movement, enemies and drawing.
//
// Buffer: 200 ms (12 ticks) per action, priority dash > ultimate >
// form > skill > basic (repair free). Form before skill so a deliberate
// kit change is never eaten by a stale skill press; skill presses
// during the 0.35 s morph stay buffered then expire with a reason -
// the new kit is never cast early and the old kit never casts mid-morph.
// Hitstop freezes chain/cast/dash/morph and buffer ageing; cooldowns
// and Eclipse keep time (ElyraAttackVerb.TickCooldownsOnly).
//
// Crystal forms (CF-2): Skill1/2/3 + Ultimate buttons cast the CURRENT
// form's kit; locked forms/skills refuse with their locked reason
// before anything is spent (Gate 1A = Dual Blades + Dawnbrand only,
// Form button hidden until a second form unlocks). Per-skill cooldowns
// persist across forms; ult gauge is shared; ultimate locks the form
// 12 s. Switching grants no i-frames (dash keeps its own).
using System;
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Core.Difficulty;
using Eclipsia.Gameplay.Enemies;

namespace Eclipsia.Gameplay.Combat
{
    public enum CombatAction
    {
        Attack = 0,
        Dash = 1,
        Skill1 = 2,   // current form Skill 1
        Skill2 = 3,   // current form Skill 2
        Skill3 = 4,   // current form Skill 3
        Ultimate = 5, // current form Eclipse Requiem variant
        Repair = 6,
        Form = 7,     // cycle crystal form (hidden until 2nd form)
    }

    public struct CombatTickResult
    {
        /// <summary>Hitstop tick: caller skips movement/enemy/boss ticks.</summary>
        public bool Frozen;
        public int HitsLanded;
        public int Kills;
        public bool DashStarted;
        public bool CastStarted;
        public bool CastResolved;
        /// <summary>Form morph started this tick (presentation: shards orbit).</summary>
        public bool FormSwitchStarted;
        /// <summary>Morph completed this tick; new form kit is live.</summary>
        public bool FormSwitchCompleted;
        /// <summary>Non-null when a queued press was refused for good (dropped).</summary>
        public string Refusal;
        /// <summary>Soft auto-aim facing the controller should adopt, if set.</summary>
        public bool HasFacingOverride;
        public Vec2 FacingOverride;
        /// <summary>Step-in / Twinfall displacement the controller must
        /// apply through collision this tick (no i-frames attached).</summary>
        public bool HasDisplacement;
        public Vec2 Displacement;
    }

    public sealed class CombatLoop
    {
        public const int BufferTicks = 12; // 200 ms at 60 Hz, one tune everywhere
        // ASSUMPTION cast volumes (skill geometry is gameplay's; pricing is Core's).
        public const float DawnbrandRange = 3.2f;
        public const float DawnbrandArcDegrees = 150f;
        public const float CinderRadius = 2.6f;
        public const float UmbralLength = 7.0f;
        public const float UmbralHalfWidth = 0.6f;
        public const float EclipseRadius = 4.5f;
        public const float SoftAimRange = 3.5f;
        // ASSUMPTION movement commitment: fluid, never rooted.
        public const float BasicMoveScale = 0.35f;
        public const float CastMoveScale = 0.4f;
        // ASSUMPTION lingering-effect geometry/timing (design prices the
        // damage; these are the greybox volumes, tune here only).
        public const float BurningGroundRadius = 0.9f;
        public const int BurningGroundDamageIntervalTicks = 15; // 0.25 s
        public const float PaleExplosionRadius = 2.2f;
        public const int GraveOrbitHitIntervalTicks = 30; // one pass per 0.5 s

        private struct BurningZone
        {
            public Vec2 Centre;
            public float Radius;
            public int TicksLeft;
            public int DamageCounter;
        }

        private readonly int[] _bufferTicksLeft = new int[8];
        private readonly ResolvedHit[] _results = new ResolvedHit[64];
        private readonly List<IAttackTarget> _castTargets = new List<IAttackTarget>();
        private readonly List<BurningZone> _burningZones = new List<BurningZone>();
        private readonly Dictionary<int, int> _orbitHitsByTarget =
            new Dictionary<int, int>();
        private readonly Dictionary<int, int> _orbitLastHitTickByTarget =
            new Dictionary<int, int>();
        private int _hitstopTicksLeft;
        private int _tickCount;
        private int _aegisTicksLeft;
        private string _lastFormDenialText = "";
        private readonly DifficultySelection _difficulty; // null = Standard

        public int Level { get; private set; }
        public ElyraAttackVerb Verb { get; private set; }
        public HealthState Health { get; private set; }
        public RepairEnergyPool Repair { get; private set; }
        public UltimateGauge Ultimate { get; private set; }
        public DashState Dash { get; private set; }
        public ShieldTimer Shield { get; private set; }
        public bool IsDead { get { return Health.IsDead; } }
        public FormId CurrentForm { get { return Verb.CurrentForm; } }
        /// <summary>Cinder Sovereign knockback immunity (not damage).
        /// Enemy strikes currently apply no knockback to Elyra in the
        /// greybox; bootstrap/future strike code must honour this.</summary>
        public bool KnockbackImmune
        {
            get
            {
                FormId form;
                return Verb.TryGetActiveUltimateForm(out form)
                    && form == FormId.Sword;
            }
        }
        /// <summary>Dash cooldown total for HUD (halved under Twin Seraphim).</summary>
        public double DashCooldownTotalSeconds
        {
            get { return Dash.EffectiveCooldownSeconds; }
        }
        /// <summary>AP after difficulty DamageDealt (Story hits harder,
        /// Hard never weaker than authored by preset design).</summary>
        public double AttackPower
        {
            get
            {
                double authored = ElyraStats.AttackPower(Level);
                return _difficulty == null ? authored
                    : DifficultyRules.PlayerDamage(authored, _difficulty.Active);
            }
        }
        /// <summary>Soft-aim reach after difficulty (cone/lunge help only).</summary>
        public float PricedSoftAimRange
        {
            get
            {
                return _difficulty == null ? SoftAimRange
                    : SoftAimRange * (float)DifficultyRules.SoftAimStrength(
                        _difficulty.Active);
            }
        }
        public bool InHitstop { get { return _hitstopTicksLeft > 0; } }

        public float MoveSpeedScale
        {
            get { return MoveSpeedScaleFor(false); }
        }

        /// <summary>Grave Orbit caps movement at walk speed (design);
        /// morphing keeps full movement (commitment is the weapon).</summary>
        public float MoveSpeedScaleFor(bool runHeld)
        {
            if (Dash.IsDashing) return 0f; // dash velocity replaces move
            if (Verb.GraveOrbitActive)
                return runHeld ? ElyraMetrics.WalkSpeed / ElyraMetrics.RunSpeed : 1f;
            if (Verb.IsCasting) return CastMoveScale;
            if (Verb.Chain.IsSwinging) return BasicMoveScale;
            return 1f;
        }

        public CombatLoop(int level, DifficultySelection difficulty = null)
        {
            _difficulty = difficulty;
            Level = ElyraStats.ClampLevel(level);
            Verb = new ElyraAttackVerb();
            Health = new HealthState(ElyraStats.MaxHp(Level));
            Repair = new RepairEnergyPool();
            Ultimate = new UltimateGauge();
            Dash = new DashState();
            Shield = new ShieldTimer();
        }

        public void QueueAction(CombatAction action)
        {
            _bufferTicksLeft[(int)action] = BufferTicks;
        }

        public bool IsBuffered(CombatAction action)
        {
            return _bufferTicksLeft[(int)action] > 0;
        }

        private void Consume(CombatAction action)
        {
            _bufferTicksLeft[(int)action] = 0;
        }

        /// <summary>Legacy story/shrine unlock (Dawnbrand Ch.1 resonance;
        /// Cinder/Umbral also unlock Sword/Scythe; Eclipse = ultimates).</summary>
        public void Unlock(SkillId skill)
        {
            Verb.Unlock(skill);
        }

        public bool IsUnlocked(SkillId skill)
        {
            return Verb.IsUnlocked(skill);
        }

        /// <summary>Form beat unlock (form + Skill 1).</summary>
        public void UnlockForm(FormId form)
        {
            Verb.UnlockForm(form);
        }

        /// <summary>Skill 2/3 milestone unlock.</summary>
        public void UnlockFormSkill(FormSkillId skill)
        {
            Verb.UnlockFormSkill(skill);
        }

        public void UnlockUltimates()
        {
            Verb.UnlockUltimates();
        }

        public bool IsUnlocked(FormSkillId skill)
        {
            return Verb.IsUnlocked(skill);
        }

        /// <summary>Kill rewards from burn/boss deaths outside Elyra's resolves.</summary>
        public void GrantReward(double repair, double ultimate)
        {
            Repair.Add(repair);
            Ultimate.Add(ultimate);
        }

        /// <summary>Enemy strike that landed clean (dash/shield already resolved).</summary>
        public double TakeDamage(double amount)
        {
            return Health.ApplyDamage(amount);
        }

        /// <summary>
        /// One 60 Hz tick. targets = every hittable actor (pack + boss);
        /// dead ones are skipped by the verb. facing = Elyra's current
        /// ground facing (soft-aim may override it in the result).
        /// </summary>
        public CombatTickResult Tick(Vec2 origin, Vec2 facing,
            IReadOnlyList<IAttackTarget> targets, bool attackHeld,
            bool runHeld = false)
        {
            var result = new CombatTickResult();
            if (IsDead)
            {
                Array.Clear(_bufferTicksLeft, 0, _bufferTicksLeft.Length);
                return result;
            }

            if (_hitstopTicksLeft > 0)
            {
                _hitstopTicksLeft--;
                Verb.TickCooldownsOnly();
                SyncDashCooldownScale();
                result.Frozen = true;
                return result;
            }

            _tickCount++;
            bool formBufferExpired = AgeBuffers();
            if (formBufferExpired && _lastFormDenialText.Length > 0)
                result.Refusal = _lastFormDenialText;
            ProcessQueued(origin, facing, targets, attackHeld, ref result);
            if (result.HasFacingOverride) facing = result.FacingOverride;

            CastTickEvents castEvents;
            Verb.Tick(out castEvents);
            if ((castEvents & CastTickEvents.MorphCompleted) != 0)
                result.FormSwitchCompleted = true;
            SyncDashCooldownScale();
            if ((castEvents & CastTickEvents.HitReady) != 0)
                ResolveCastNow(origin, facing, targets, ref result);
            if (Verb.Chain.IsHitWindowOpen)
                ResolveBasicNow(origin, facing, targets, ref result);

            TickGraveOrbit(origin, targets, ref result);
            TickBurningGround(targets, ref result);
            TickAegis(origin, targets, ref result);
            if (Shield.Tick()) Health.ClearShield();
            Dash.Tick();
            return result;
        }

        private void SyncDashCooldownScale()
        {
            FormId form;
            Dash.CooldownScale = Verb.TryGetActiveUltimateForm(out form)
                && form == FormId.DualBlades
                ? CrystalFormCatalog.TwinSeraphimDashCooldownMultiplier : 1.0;
        }

        /// <returns>True when a buffered Form press expired this tick.</returns>
        private bool AgeBuffers()
        {
            bool formExpired = false;
            for (int i = 0; i < _bufferTicksLeft.Length; i++)
            {
                if (_bufferTicksLeft[i] <= 0) continue;
                _bufferTicksLeft[i]--;
                if (_bufferTicksLeft[i] == 0 && i == (int)CombatAction.Form)
                    formExpired = true;
            }
            return formExpired;
        }

        private void ProcessQueued(Vec2 origin, Vec2 facing,
            IReadOnlyList<IAttackTarget> targets, bool attackHeld,
            ref CombatTickResult result)
        {
            // Priority: dash > ultimate > form > skill > basic (repair free).
            if (IsBuffered(CombatAction.Dash) && TryStartDash(ref result))
                Consume(CombatAction.Dash);

            if (IsBuffered(CombatAction.Ultimate))
            {
                if (Verb.TryBeginUltimate(Ultimate, Health))
                {
                    Consume(CombatAction.Ultimate);
                    result.CastStarted = true;
                    AimAtNearest(origin, targets, EclipseRadius, ref result);
                }
                else if (Verb.LastRefusal == CastRefusal.Locked)
                {
                    Consume(CombatAction.Ultimate);
                    FormSkillId ult = CrystalFormCatalog
                        .GetForm(Verb.CurrentForm).Ultimate;
                    result.Refusal = Verb.LockedReason(ult) + " - "
                        + CrystalFormCatalog.GetSkill(ult).DisplayName;
                }
                // GaugeNotFull / BasicSwinging / AlreadyCasting / Morphing:
                // stay buffered until the 200 ms window closes.
            }

            if (IsBuffered(CombatAction.Form))
            {
                FormSwitchDenial denial;
                bool started;
                if (Dash.IsDashing)
                {
                    denial = FormSwitchDenial.Dashing;
                    started = false;
                }
                else
                {
                    started = Verb.TrySwitchNextForm(out denial);
                }
                if (started)
                {
                    Consume(CombatAction.Form);
                    result.FormSwitchStarted = true;
                    _lastFormDenialText = "";
                }
                else if (denial == FormSwitchDenial.NoOtherForm
                    || denial == FormSwitchDenial.FormLocked
                    || denial == FormSwitchDenial.UltimateLocked)
                {
                    // Permanent for now: refuse with reason, drop press.
                    Consume(CombatAction.Form);
                    result.Refusal = FormDenialText(denial);
                }
                else
                {
                    // Transient (morphing/switch cooldown/casting/basic
                    // commitment/orbit/dash): buffered retry, reason
                    // reported if the window closes first.
                    _lastFormDenialText = FormDenialText(denial);
                }
            }

            CombatAction[] skills =
                { CombatAction.Skill1, CombatAction.Skill2, CombatAction.Skill3 };
            for (int i = 0; i < skills.Length; i++)
            {
                if (!IsBuffered(skills[i])) continue;
                FormSkillId skill = CrystalFormCatalog
                    .GetSkill(Verb.CurrentForm, i + 1).Id;
                if (Verb.TryBeginCast(skill))
                {
                    Consume(skills[i]);
                    result.CastStarted = true;
                    AimAtNearest(origin, targets, PricedSoftAimRange, ref result);
                    break; // one cast at a time
                }
                if (Verb.LastRefusal == CastRefusal.Locked)
                {
                    Consume(skills[i]);
                    result.Refusal = Verb.LockedReason(skill) + " - "
                        + CrystalFormCatalog.GetSkill(skill).DisplayName;
                }
            }

            if ((IsBuffered(CombatAction.Attack) || attackHeld)
                && !Verb.IsMorphing)
            {
                if (Verb.PressAttack() != AttackPressResult.Refused)
                {
                    Consume(CombatAction.Attack);
                    AimAtNearest(origin, targets, PricedSoftAimRange, ref result);
                }
                // Refused while casting/orbiting: buffered press retries.
            }

            if (IsBuffered(CombatAction.Repair))
            {
                Consume(CombatAction.Repair);
                if (Health.CurrentHp >= Health.MaxHp)
                    result.Refusal = "HP full";
                else if (Repair.TrySpendRepair())
                    Health.Heal(ElyraStats.RepairHealAmount(Health.MaxHp));
                else
                    result.Refusal = "Need " + (int)ElyraStats.RepairEnergyCost + " repair energy";
            }
        }

        /// <summary>Player-facing form-switch denial (HUD toast/log).</summary>
        public static string FormDenialText(FormSwitchDenial denial)
        {
            switch (denial)
            {
                case FormSwitchDenial.NoOtherForm: return "NO OTHER FORM YET";
                case FormSwitchDenial.FormLocked: return "FORM LOCKED";
                case FormSwitchDenial.UltimateLocked: return "ECLIPSE ACTIVE - FORM LOCKED";
                case FormSwitchDenial.Morphing: return "MORPHING";
                case FormSwitchDenial.SwitchCooldown: return "FORM COOLDOWN";
                case FormSwitchDenial.Casting: return "CASTING";
                case FormSwitchDenial.BasicCommitment: return "SWING COMMITMENT";
                case FormSwitchDenial.OrbitActive: return "GRAVE ORBIT ACTIVE";
                case FormSwitchDenial.Dashing: return "DASHING";
                case FormSwitchDenial.AlreadyInForm: return "ALREADY IN FORM";
                default: return "FORM SWITCH DENIED";
            }
        }

        private bool TryStartDash(ref CombatTickResult result)
        {
            if (!Dash.IsReady) return false;
            // Dash cancels basic/cast recovery only; startup is commitment.
            // Morphing does not block dash (and dash grants its own
            // i-frames; the morph itself grants none).
            if (Verb.IsCasting)
            {
                if (!Verb.TryCancelCast(AttackCancelKind.Dash)) return false;
            }
            else if (Verb.Chain.IsSwinging)
            {
                if (!Verb.TryCancelBasic(AttackCancelKind.Dash)) return false;
            }
            if (!Dash.TryStart()) return false;
            result.DashStarted = true;
            return true;
        }

        /// <summary>Soft auto-aim: snap facing to the nearest live target in range.</summary>
        private static void AimAtNearest(Vec2 origin,
            IReadOnlyList<IAttackTarget> targets, float range,
            ref CombatTickResult result)
        {
            if (targets == null) return;
            float best = range;
            Vec2 bestDir = Vec2.Zero;
            for (int i = 0; i < targets.Count; i++)
            {
                IAttackTarget t = targets[i];
                if (t == null || t.Vitals == null || t.Vitals.IsDead) continue;
                Vec2 delta = t.Position - origin;
                float dist = delta.Length;
                if (dist < best && dist > 1e-4f)
                {
                    best = dist;
                    bestDir = delta.Normalized;
                }
            }
            if (bestDir.LengthSquared > 0.5f)
            {
                result.HasFacingOverride = true;
                result.FacingOverride = bestDir;
            }
        }

        private void ResolveBasicNow(Vec2 origin, Vec2 facing,
            IReadOnlyList<IAttackTarget> targets, ref CombatTickResult result)
        {
            int hits = Verb.ResolveBasicSwing(
                origin, facing, AttackPower, targets, _results);
            ApplyHitRewards(origin, targets, hits, ref result, 0);
            if (hits > 0)
            {
                // Dual Blades step-in on every basic hit (x1.5 under
                // Twin Seraphim); Cinder Sovereign arcs burn the ground.
                CrystalFormDefinition form =
                    CrystalFormCatalog.GetForm(Verb.CurrentForm);
                if (form.StepInOnBasicHit)
                {
                    Vec2 step = StepInDisplacement(origin, targets);
                    if (step.LengthSquared > 1e-6f)
                    {
                        result.HasDisplacement = true;
                        result.Displacement = step;
                    }
                }
                if (KnockbackImmune) // Cinder Sovereign live
                    AddBurningZone(origin, 1.6f,
                        CrystalFormCatalog.EmberfallBurningGroundDurationSeconds);
            }
            if (Verb.LastHitstopTicks > _hitstopTicksLeft)
                _hitstopTicksLeft = Verb.LastHitstopTicks;
        }

        private Vec2 StepInDisplacement(Vec2 origin,
            IReadOnlyList<IAttackTarget> targets)
        {
            if (targets == null) return Vec2.Zero;
            float best = float.MaxValue;
            Vec2 bestDelta = Vec2.Zero;
            for (int i = 0; i < targets.Count; i++)
            {
                IAttackTarget t = targets[i];
                if (t == null || t.Vitals == null || t.Vitals.IsDead) continue;
                Vec2 delta = t.Position - origin;
                if (delta.Length < best && delta.Length > 1e-4f)
                {
                    best = delta.Length;
                    bestDelta = delta;
                }
            }
            if (best == float.MaxValue) return Vec2.Zero;
            FormId ultForm;
            double cap = AttackChainRules.StepInLungeUnits;
            if (Verb.TryGetActiveUltimateForm(out ultForm)
                && ultForm == FormId.DualBlades)
                cap *= CrystalFormCatalog.TwinSeraphimStepInRangeMultiplier;
            float step = (float)Math.Min(cap, Math.Max(0.0, best - 0.8));
            return step <= 0f ? Vec2.Zero : bestDelta.Normalized * step;
        }

        private void ResolveCastNow(Vec2 origin, Vec2 facing,
            IReadOnlyList<IAttackTarget> targets, ref CombatTickResult result)
        {
            FormSkillId cast = Verb.CurrentFormCast;
            SelectCastTargets(cast, origin, facing, targets);
            int hitCount;
            double shieldGranted;
            SkillEffectFlags effects;
            bool resolved = Verb.ResolveCast(AttackPower, Health.MaxHp,
                _castTargets, _results, out hitCount, out shieldGranted, out effects);
            result.CastResolved = resolved;
            if (!resolved) return;

            FormSkillDefinition def = CrystalFormCatalog.GetSkill(cast);
            if (shieldGranted > 0.0)
            {
                Health.AddShield(shieldGranted);
                Shield.Activate(def.DurationSeconds > 0.0
                    ? def.DurationSeconds : SkillCatalog.CinderShieldDurationSeconds);
                if (cast == FormSkillId.ForgeheartAegis)
                    _aegisTicksLeft = def.DurationTicks;
            }
            // ClearsProjectiles: no enemy projectiles exist in greybox yet;
            // the flag is honoured here when they land, even on a whiff.
            ApplyHitRewards(origin, targets, hitCount, ref result, 0);

            if (cast == FormSkillId.TwinfallCross)
            {
                // Fixed 3.2 u dash-through, NO i-frames: controller
                // applies it through collision; telegraphs still hurt.
                result.HasDisplacement = true;
                result.Displacement = facing.Normalized
                    * (float)CrystalFormCatalog.TwinfallCrossTravelUnits;
            }
            if (cast == FormSkillId.EmberfallCleave)
            {
                for (int i = 1; i <= 3; i++)
                    AddBurningZone(origin + facing.Normalized * (0.8f * i),
                        BurningGroundRadius,
                        CrystalFormCatalog.EmberfallBurningGroundDurationSeconds);
            }
            if (KnockbackImmune && !def.IsUltimate)
                AddBurningZone(origin, 1.6f,
                    CrystalFormCatalog.EmberfallBurningGroundDurationSeconds);
            if (cast == FormSkillId.GraveOrbit)
            {
                _orbitHitsByTarget.Clear();
                _orbitLastHitTickByTarget.Clear();
            }
            if (Verb.LastHitstopTicks > _hitstopTicksLeft)
                _hitstopTicksLeft = Verb.LastHitstopTicks;
        }

        private float PaleRadiusScale()
        {
            FormId form;
            return Verb.TryGetActiveUltimateForm(out form)
                && form == FormId.Scythe
                ? (float)CrystalFormCatalog.PaleHarvestArcRadiusMultiplier : 1f;
        }

        private void SelectCastTargets(FormSkillId skill, Vec2 origin, Vec2 facing,
            IReadOnlyList<IAttackTarget> targets)
        {
            _castTargets.Clear();
            if (targets == null) return;
            float pale = PaleRadiusScale();
            for (int i = 0; i < targets.Count; i++)
            {
                IAttackTarget t = targets[i];
                if (t == null || t.Vitals == null || t.Vitals.IsDead) continue;
                Vec2 delta = t.Position - origin;
                float dist = delta.Length;
                bool inside;
                switch (skill)
                {
                    case FormSkillId.DawnbrandArc:
                        inside = ArcHitTest.IsInArc(origin, facing, t.Position,
                            t.Radius, DawnbrandRange, DawnbrandArcDegrees);
                        break;
                    case FormSkillId.TwinfallCross:
                        inside = InLane(delta, facing,
                            (float)CrystalFormCatalog.TwinfallCrossTravelUnits,
                            0.7f, t.Radius);
                        break;
                    case FormSkillId.RadiantWaltz:
                        inside = dist <= (float)CrystalFormCatalog
                            .RadiantWaltzRadiusUnits + t.Radius;
                        break;
                    case FormSkillId.CinderHalo:
                        inside = dist <= CinderRadius + t.Radius;
                        break;
                    case FormSkillId.EmberfallCleave:
                        inside = ArcHitTest.IsInArc(origin, facing, t.Position,
                            t.Radius,
                            (float)CrystalFormCatalog.EmberfallCleaveConeRangeUnits,
                            100f);
                        break;
                    case FormSkillId.ForgeheartAegis:
                    case FormSkillId.GraveOrbit:
                        // Shield/orbit payloads only at resolve; damage
                        // lands on aegis burst / orbit passes, not here.
                        inside = false;
                        break;
                    case FormSkillId.UmbralLance:
                        inside = InLane(delta, facing, UmbralLength,
                            UmbralHalfWidth, t.Radius);
                        break;
                    case FormSkillId.ReapersToll:
                        inside = dist <= (float)CrystalFormCatalog
                            .ReapersTollRadiusUnits * pale + t.Radius;
                        break;
                    case FormSkillId.TwinSeraphim:
                        inside = ArcHitTest.IsInArc(origin, facing, t.Position,
                            t.Radius, EclipseRadius, 180f);
                        break;
                    case FormSkillId.CinderSovereign:
                        inside = dist <= EclipseRadius + t.Radius;
                        break;
                    case FormSkillId.PaleHarvest:
                        inside = ArcHitTest.IsInArc(origin, facing, t.Position,
                            t.Radius, EclipseRadius * pale,
                            (float)CrystalFormCatalog.ScytheBasicArcDegrees);
                        break;
                    default:
                        inside = false;
                        break;
                }
                if (inside) _castTargets.Add(t);
            }
        }

        private static bool InLane(Vec2 delta, Vec2 facing, float length,
            float halfWidth, float targetRadius)
        {
            float along = delta.X * facing.X + delta.Y * facing.Y;
            float lateral = Math.Abs(delta.X * facing.Y - delta.Y * facing.X);
            return along >= -targetRadius
                && along <= length + targetRadius
                && lateral <= halfWidth + targetRadius;
        }

        // ---------------------------------------------- lingering effects

        private void AddBurningZone(Vec2 centre, float radius, double durationSeconds)
        {
            int ticks = CombatClock.SecondsToTicksCeil(durationSeconds);
            for (int i = 0; i < _burningZones.Count; i++)
            {
                if ((_burningZones[i].Centre - centre).Length <= 0.5f)
                {
                    BurningZone zone = _burningZones[i];
                    zone.TicksLeft = Math.Max(zone.TicksLeft, ticks); // refresh, never stacks
                    _burningZones[i] = zone;
                    return;
                }
            }
            _burningZones.Add(new BurningZone
            {
                Centre = centre,
                Radius = radius,
                TicksLeft = ticks,
                DamageCounter = 0,
            });
        }

        private void TickBurningGround(IReadOnlyList<IAttackTarget> targets,
            ref CombatTickResult result)
        {
            if (_burningZones.Count == 0 || targets == null) return;
            double ratioPerPulse = CrystalFormCatalog
                .EmberfallBurningGroundApRatioPerSecond
                * BurningGroundDamageIntervalTicks / CombatClock.TicksPerSecond;
            for (int z = _burningZones.Count - 1; z >= 0; z--)
            {
                BurningZone zone = _burningZones[z];
                zone.TicksLeft--;
                zone.DamageCounter++;
                bool pulse = zone.DamageCounter >= BurningGroundDamageIntervalTicks;
                if (pulse) zone.DamageCounter = 0;
                _burningZones[z] = zone;
                if (pulse)
                {
                    int written = 0;
                    for (int i = 0; i < targets.Count
                        && written < _results.Length; i++)
                    {
                        IAttackTarget t = targets[i];
                        if (t == null || t.Vitals == null || t.Vitals.IsDead) continue;
                        if ((t.Position - zone.Centre).Length
                            > zone.Radius + t.Radius) continue;
                        DamageQuote quote = DamagePricing.Price(
                            AttackPower, SkillId.BasicChain, Element.Ember,
                            ratioPerPulse, t.Vitals.Affinities,
                            EclipseBoost(), t.Vitals.MarkDamageMultiplier);
                        HitOutcome outcome = t.Vitals.ApplyHit(quote);
                        t.OnHit(outcome, quote);
                        _results[written++] = new ResolvedHit(t.Id, quote, outcome);
                    }
                    ApplyHitRewards(zone.Centre, targets, written, ref result, 0);
                }
                if (_burningZones[z].TicksLeft <= 0)
                    _burningZones.RemoveAt(z);
            }
        }

        private bool EclipseBoost()
        {
            return Verb.Eclipse.IsActive;
        }

        private void TickGraveOrbit(Vec2 origin,
            IReadOnlyList<IAttackTarget> targets, ref CombatTickResult result)
        {
            if (!Verb.GraveOrbitActive || targets == null) return;
            float radius = (float)CrystalFormCatalog.GraveOrbitRadiusUnits
                * PaleRadiusScale();
            int written = 0;
            for (int i = 0; i < targets.Count && written < _results.Length; i++)
            {
                IAttackTarget t = targets[i];
                if (t == null || t.Vitals == null || t.Vitals.IsDead) continue;
                if ((t.Position - origin).Length > radius + t.Radius) continue;
                int hits;
                _orbitHitsByTarget.TryGetValue(t.Id, out hits);
                if (hits >= CrystalFormCatalog.GraveOrbitOrbits) continue;
                int lastTick;
                if (_orbitLastHitTickByTarget.TryGetValue(t.Id, out lastTick)
                    && _tickCount - lastTick < GraveOrbitHitIntervalTicks)
                    continue;
                ResolvedHit hit;
                if (!Verb.ResolveGraveOrbitHit(AttackPower, t, out hit)) continue;
                _orbitHitsByTarget[t.Id] = hits + 1;
                _orbitLastHitTickByTarget[t.Id] = _tickCount;
                _results[written++] = hit;
            }
            if (written > 0)
                ApplyHitRewards(origin, targets, written, ref result, 0);
        }

        private void TickAegis(Vec2 origin, IReadOnlyList<IAttackTarget> targets,
            ref CombatTickResult result)
        {
            if (_aegisTicksLeft <= 0) return;
            _aegisTicksLeft--;
            bool expired = _aegisTicksLeft == 0;
            bool broken = Health.ShieldHp <= 0.0;
            if (!expired && !broken) return;
            _aegisTicksLeft = 0;
            Health.ClearShield();
            Shield.Clear();
            if (targets == null) return;
            // Burst: 120% Ember + knockback in the aegis radius. Priced
            // as Forgeheart Aegis; shield pools are shared with Cinder,
            // so a Cinder shield expiring first can end the aegis early
            // (greybox approximation, noted in the ticket report).
            float radius = (float)CrystalFormCatalog.ForgeheartAegisRadiusUnits;
            int written = 0;
            for (int i = 0; i < targets.Count && written < _results.Length; i++)
            {
                IAttackTarget t = targets[i];
                if (t == null || t.Vitals == null || t.Vitals.IsDead) continue;
                if ((t.Position - origin).Length > radius + t.Radius) continue;
                DamageQuote quote = DamagePricing.PriceFormSkillHit(
                    AttackPower, FormSkillId.ForgeheartAegis,
                    t.Vitals.Affinities, EclipseBoost(),
                    t.Vitals.MarkDamageMultiplier);
                HitOutcome outcome = t.Vitals.ApplyHit(quote);
                t.OnHit(outcome, quote);
                _results[written++] = new ResolvedHit(t.Id, quote, outcome,
                    SkillEffectFlags.Knockback,
                    outcome.Kind == HitOutcomeKind.Applied
                        ? ElyraAttackVerb.ForgeheartKnockbackUnits : 0.0);
            }
            if (written > 0)
                ApplyHitRewards(origin, targets, written, ref result, 0);
        }

        private void ApplyHitRewards(Vec2 origin,
            IReadOnlyList<IAttackTarget> targets, int hitCount,
            ref CombatTickResult result, int explosionDepth)
        {
            // Snapshot: Pale Harvest explosions append their own rewards.
            ResolvedHit[] hits = new ResolvedHit[hitCount];
            Array.Copy(_results, hits, hitCount);
            for (int i = 0; i < hitCount; i++)
            {
                ResolvedHit hit = hits[i];
                if (hit.Outcome.Kind != HitOutcomeKind.Applied) continue;
                result.HitsLanded++;
                Repair.Add(EnemyPricing.RepairPerLandedHit);
                Ultimate.Add(EnemyPricing.UltimatePerLandedHit);

                IAttackTarget target = FindTarget(targets, hit.TargetId);
                if (target != null && hit.KnockbackUnits != 0.0)
                {
                    EnemyActor actor = target as EnemyActor;
                    if (actor != null)
                    {
                        if (hit.KnockbackUnits > 0.0)
                            actor.ApplyKnockback(origin, hit.KnockbackUnits);
                        else
                            actor.ApplyPull(origin, -hit.KnockbackUnits);
                    }
                    // Boss is anchored: knockback/pull does not move it.
                }
                if (hit.Outcome.Died)
                {
                    result.Kills++;
                    double repair, ultimate;
                    EnemyActor actor = target as EnemyActor;
                    BossRemnant boss = target as BossRemnant;
                    if (actor != null && actor.TryClaimKillReward(out repair, out ultimate))
                        GrantReward(repair, ultimate);
                    else if (boss != null && boss.TryClaimKillReward(out repair, out ultimate))
                        GrantReward(repair, ultimate);
                    if (explosionDepth == 0 && target != null
                        && target.Vitals.IsMarked)
                        PaleHarvestExplosion(target, targets, ref result);
                }
            }
        }

        /// <summary>Pale Harvest: marked enemies explode on death for
        /// 150% Void and spread the mark (one chain level).</summary>
        private void PaleHarvestExplosion(IAttackTarget dead,
            IReadOnlyList<IAttackTarget> targets, ref CombatTickResult result)
        {
            FormId form;
            if (!Verb.TryGetActiveUltimateForm(out form)
                || form != FormId.Scythe || targets == null)
                return;
            int written = 0;
            for (int i = 0; i < targets.Count && written < _results.Length; i++)
            {
                IAttackTarget t = targets[i];
                if (t == null || t.Id == dead.Id || t.Vitals == null
                    || t.Vitals.IsDead) continue;
                if ((t.Position - dead.Position).Length
                    > PaleExplosionRadius + t.Radius) continue;
                DamageQuote quote = DamagePricing.Price(
                    AttackPower, SkillId.BasicChain, Element.Void,
                    CrystalFormCatalog.PaleHarvestMarkedExplosionApRatio,
                    t.Vitals.Affinities, true, t.Vitals.MarkDamageMultiplier);
                HitOutcome outcome = t.Vitals.ApplyHit(quote);
                if (outcome.Kind == HitOutcomeKind.Applied)
                    t.Vitals.ApplyMark(); // spread
                t.OnHit(outcome, quote);
                _results[written++] = new ResolvedHit(t.Id, quote, outcome);
            }
            if (written > 0)
                ApplyHitRewards(dead.Position, targets, written, ref result, 1);
        }

        private static IAttackTarget FindTarget(
            IReadOnlyList<IAttackTarget> targets, int id)
        {
            if (targets == null) return null;
            for (int i = 0; i < targets.Count; i++)
                if (targets[i] != null && targets[i].Id == id) return targets[i];
            return null;
        }

        /// <summary>
        /// Sanctuary rest / death return: full HP, shield cleared, verb +
        /// dash + buffers + lingering effects reset. Unlocks and current
        /// form persist (story progress); repair and ult pools persist
        /// (ASSUMPTION: no death penalty decided).
        /// </summary>
        public void ResetForSanctuary()
        {
            Verb.ResetForSanctuary();
            Health.RestoreFull();
            Shield.Clear();
            Dash.Reset();
            Dash.CooldownScale = 1.0;
            _hitstopTicksLeft = 0;
            _aegisTicksLeft = 0;
            _burningZones.Clear();
            _orbitHitsByTarget.Clear();
            _orbitLastHitTickByTarget.Clear();
            _lastFormDenialText = "";
            Array.Clear(_bufferTicksLeft, 0, _bufferTicksLeft.Length);
        }
    }
}
