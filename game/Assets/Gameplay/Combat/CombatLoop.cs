// Integrator combat loop: the one 60 Hz tick that wires buffered input
// -> dash/verb verbs -> hit resolution -> pools, per the Core Combat
// integration contract. Pure C# (no UnityEngine): bootstrap feeds
// positions/facing/targets and owns movement, enemies and drawing.
//
// Buffer: 200 ms (12 ticks) per action, priority dash > ultimate >
// skill > basic. Hitstop freezes chain/cast/dash and buffer ageing;
// cooldowns and Eclipse keep time (ElyraAttackVerb.TickCooldownsOnly).
// Locked skills refuse before anything is spent (SkillUnlocks in the
// verb); Cinder/Umbral/Eclipse stay locked until story unlocks them.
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
        Skill1 = 2,   // Dawnbrand
        Skill2 = 3,   // Cinder Halo
        Skill3 = 4,   // Umbral Lance
        Ultimate = 5, // Eclipse Requiem
        Repair = 6,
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
        /// <summary>Non-null when a queued press was refused for good (dropped).</summary>
        public string Refusal;
        /// <summary>Soft auto-aim facing the controller should adopt, if set.</summary>
        public bool HasFacingOverride;
        public Vec2 FacingOverride;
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

        private readonly int[] _bufferTicksLeft = new int[7];
        private readonly ResolvedHit[] _results = new ResolvedHit[64];
        private readonly List<IAttackTarget> _castTargets = new List<IAttackTarget>();
        private int _hitstopTicksLeft;
        private readonly DifficultySelection _difficulty; // null = Standard

        public int Level { get; private set; }
        public ElyraAttackVerb Verb { get; private set; }
        public HealthState Health { get; private set; }
        public RepairEnergyPool Repair { get; private set; }
        public UltimateGauge Ultimate { get; private set; }
        public DashState Dash { get; private set; }
        public ShieldTimer Shield { get; private set; }
        public bool IsDead { get { return Health.IsDead; } }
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
            get
            {
                if (Dash.IsDashing) return 0f; // dash velocity replaces move
                if (Verb.IsCasting) return CastMoveScale;
                if (Verb.Chain.IsSwinging) return BasicMoveScale;
                return 1f;
            }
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

        /// <summary>Story/shrine unlock (Dawnbrand Ch.1 resonance; rest later).</summary>
        public void Unlock(SkillId skill)
        {
            Verb.Unlocks.Unlock(skill);
        }

        public bool IsUnlocked(SkillId skill)
        {
            return Verb.Unlocks.IsUnlocked(skill);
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
            IReadOnlyList<IAttackTarget> targets, bool attackHeld)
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
                result.Frozen = true;
                return result;
            }

            AgeBuffers();
            ProcessQueued(origin, facing, targets, attackHeld, ref result);
            if (result.HasFacingOverride) facing = result.FacingOverride;

            CastTickEvents castEvents;
            Verb.Tick(out castEvents);
            if ((castEvents & CastTickEvents.HitReady) != 0)
                ResolveCastNow(origin, facing, targets, ref result);
            if (Verb.Chain.IsHitWindowOpen)
                ResolveBasicNow(origin, facing, targets, ref result);

            if (Shield.Tick()) Health.ClearShield();
            Dash.Tick();
            return result;
        }

        private void AgeBuffers()
        {
            for (int i = 0; i < _bufferTicksLeft.Length; i++)
                if (_bufferTicksLeft[i] > 0) _bufferTicksLeft[i]--;
        }

        private void ProcessQueued(Vec2 origin, Vec2 facing,
            IReadOnlyList<IAttackTarget> targets, bool attackHeld,
            ref CombatTickResult result)
        {
            // Priority: dash > ultimate > skill > basic (repair is free).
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
                    result.Refusal = "Eclipse Requiem is locked";
                }
                // GaugeNotFull / BasicSwinging / AlreadyCasting: stay
                // buffered until the 200 ms window closes.
            }

            CombatAction[] skills =
                { CombatAction.Skill1, CombatAction.Skill2, CombatAction.Skill3 };
            for (int i = 0; i < skills.Length; i++)
            {
                if (!IsBuffered(skills[i])) continue;
                SkillId skill = SkillFor(skills[i]);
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
                    result.Refusal = skill + " is locked";
                }
            }

            if (IsBuffered(CombatAction.Attack) || attackHeld)
            {
                if (Verb.PressAttack() != AttackPressResult.Refused)
                {
                    Consume(CombatAction.Attack);
                    AimAtNearest(origin, targets, PricedSoftAimRange, ref result);
                }
                // Refused while casting: buffered press retries next tick.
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

        private bool TryStartDash(ref CombatTickResult result)
        {
            if (!Dash.IsReady) return false;
            // Dash cancels basic/cast recovery only; startup is commitment.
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

        private static SkillId SkillFor(CombatAction action)
        {
            switch (action)
            {
                case CombatAction.Skill1: return SkillId.Dawnbrand;
                case CombatAction.Skill2: return SkillId.CinderHalo;
                default: return SkillId.UmbralLance;
            }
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
            ApplyHitRewards(origin, targets, hits, ref result);
            if (Verb.LastHitstopTicks > _hitstopTicksLeft)
                _hitstopTicksLeft = Verb.LastHitstopTicks;
        }

        private void ResolveCastNow(Vec2 origin, Vec2 facing,
            IReadOnlyList<IAttackTarget> targets, ref CombatTickResult result)
        {
            SelectCastTargets(Verb.CurrentCast, origin, facing, targets);
            int hitCount;
            double shieldGranted;
            SkillEffectFlags effects;
            bool resolved = Verb.ResolveCast(AttackPower, Health.MaxHp,
                _castTargets, _results, out hitCount, out shieldGranted, out effects);
            result.CastResolved = resolved;
            if (!resolved) return;

            if (shieldGranted > 0.0)
            {
                Health.AddShield(shieldGranted);
                Shield.Activate();
            }
            // ClearsProjectiles: no enemy projectiles exist in greybox yet;
            // the flag is honoured here when they land, even on a whiff.
            ApplyHitRewards(origin, _castTargets, hitCount, ref result);
            if (Verb.LastHitstopTicks > _hitstopTicksLeft)
                _hitstopTicksLeft = Verb.LastHitstopTicks;
        }

        private void SelectCastTargets(SkillId skill, Vec2 origin, Vec2 facing,
            IReadOnlyList<IAttackTarget> targets)
        {
            _castTargets.Clear();
            if (targets == null) return;
            for (int i = 0; i < targets.Count; i++)
            {
                IAttackTarget t = targets[i];
                if (t == null || t.Vitals == null || t.Vitals.IsDead) continue;
                Vec2 delta = t.Position - origin;
                float dist = delta.Length;
                bool inside;
                switch (skill)
                {
                    case SkillId.Dawnbrand:
                        inside = ArcHitTest.IsInArc(origin, facing, t.Position,
                            t.Radius, DawnbrandRange, DawnbrandArcDegrees);
                        break;
                    case SkillId.CinderHalo:
                        inside = dist <= CinderRadius + t.Radius;
                        break;
                    case SkillId.UmbralLance:
                        float along = delta.X * facing.X + delta.Y * facing.Y;
                        float lateral = Math.Abs(delta.X * facing.Y - delta.Y * facing.X);
                        inside = along >= -t.Radius
                            && along <= UmbralLength + t.Radius
                            && lateral <= UmbralHalfWidth + t.Radius;
                        break;
                    case SkillId.EclipseRequiem:
                        inside = dist <= EclipseRadius + t.Radius;
                        break;
                    default:
                        inside = false;
                        break;
                }
                if (inside) _castTargets.Add(t);
            }
        }

        private void ApplyHitRewards(Vec2 origin,
            IReadOnlyList<IAttackTarget> targets, int hitCount,
            ref CombatTickResult result)
        {
            for (int i = 0; i < hitCount; i++)
            {
                ResolvedHit hit = _results[i];
                if (hit.Outcome.Kind != HitOutcomeKind.Applied) continue;
                result.HitsLanded++;
                Repair.Add(EnemyPricing.RepairPerLandedHit);
                Ultimate.Add(EnemyPricing.UltimatePerLandedHit);

                IAttackTarget target = FindTarget(targets, hit.TargetId);
                if (target != null && hit.KnockbackUnits > 0.0)
                {
                    EnemyActor actor = target as EnemyActor;
                    if (actor != null) actor.ApplyKnockback(origin, hit.KnockbackUnits);
                    // Boss is anchored: knockback does not move the remnant.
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
                }
            }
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
        /// dash + buffers reset. Unlocks persist (story progress); repair
        /// and ult pools persist (ASSUMPTION: no death penalty decided).
        /// </summary>
        public void ResetForSanctuary()
        {
            Verb.ResetForSanctuary();
            Health.RestoreFull();
            Shield.Clear();
            Dash.Reset();
            _hitstopTicksLeft = 0;
            Array.Clear(_bufferTicksLeft, 0, _bufferTicksLeft.Length);
        }
    }
}
