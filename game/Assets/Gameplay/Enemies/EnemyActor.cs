// One live enemy as combat sees it: brain (AI/telegraphs) + vitals
// (HP/burn/mark) + pricing, behind the attack verb's IAttackTarget.
// Pure C# (no UnityEngine); presentation reads Brain/Vitals and draws.
// Death and rewards fire exactly once per life; leash reset restores
// vitals so the chip-damage exploit stays closed (brain comment).
using System;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Core.Difficulty;
using Eclipsia.Gameplay.Combat;

namespace Eclipsia.Gameplay.Enemies
{
    public sealed class EnemyActor : IAttackTarget
    {
        private bool _rewardPaid;
        private bool _wasReturning;
        private readonly double _authoredMaxHp;
        private readonly DifficultySelection _difficulty; // null = Standard

        public EnemyBrain Brain { get; private set; }
        public EnemyVitals Vitals { get; private set; }
        public double MaxHp { get; private set; }

        public int Id { get { return Brain.Id; } }
        public Vec2 Position { get { return Brain.Position; } }
        public float Radius { get { return EnemyPricing.RadiusFor(Brain.Role); } }
        public bool IsDead { get { return Vitals.IsDead; } }

        public EnemyActor(EnemyBrain brain, int elyraLevel,
            DifficultySelection difficulty = null)
        {
            if (brain == null) throw new ArgumentNullException("brain");
            Brain = brain;
            _difficulty = difficulty;
            _authoredMaxHp = EnemyPricing.MaxHpFor(
                brain.Role, brain.Modifier, elyraLevel);
            MaxHp = PricedMaxHp();
            Vitals = NewVitals();
        }

        /// <summary>HP after difficulty (spawn/reset pricing; a boundary
        /// difficulty change re-prices on the next reset, never mid-fight).</summary>
        private double PricedMaxHp()
        {
            return _difficulty == null ? _authoredMaxHp
                : DifficultyRules.EnemyMaxHp(_authoredMaxHp, _difficulty.Active);
        }

        private EnemyVitals NewVitals()
        {
            return new EnemyVitals(
                MaxHp,
                EnemyPricing.TierFor(Brain.Role, Brain.Modifier),
                EnemyPricing.AffinitiesFor(Brain.Role));
        }

        /// <summary>
        /// Landed-hit hook from the attack verb: interrupt points / aggro
        /// via the brain, death cleanup exactly once. Reward payment is
        /// the caller's (it owns the pools) via TryClaimKillReward.
        /// </summary>
        public void OnHit(HitOutcome outcome, DamageQuote quote)
        {
            if (outcome.Died)
            {
                Brain.Kill();
                return;
            }
            if (outcome.Kind == HitOutcomeKind.Applied)
                Brain.OnHit();
        }

        /// <summary>Cinder knockback: displacement only; collision stays movement code's job.</summary>
        public void ApplyKnockback(Vec2 fromPosition, double units)
        {
            if (IsDead || units <= 0.0) return;
            Vec2 away = (Position - fromPosition).Normalized;
            if (away.LengthSquared < 1e-6f) return;
            Brain.ApplyDisplacement(away * (float)units);
        }

        /// <summary>Pull toward Elyra (Radiant Waltz / Scythe finisher):
        /// light enemies only, never past 0.6 u from her.</summary>
        public void ApplyPull(Vec2 towardPosition, double units)
        {
            if (IsDead || units <= 0.0) return;
            if (Vitals.Tier != EnemyTier.Fodder
                && Vitals.Tier != EnemyTier.Standard) return;
            Vec2 delta = towardPosition - Position;
            float distance = delta.Length;
            if (distance <= 0.6f) return;
            float step = (float)System.Math.Min(units, distance - 0.6f);
            Brain.ApplyDisplacement(delta.Normalized * step);
        }

        /// <summary>
        /// One sim tick of burn/mark. Returns true only on the tick burn
        /// kills (death cleanup done here; reward claim is the caller's).
        /// </summary>
        public bool TickStatus()
        {
            if (IsDead) return false;
            Vitals.TickStatus();
            if (!Vitals.IsDead) return false;
            Brain.Kill();
            return true;
        }

        /// <summary>
        /// Leash/reset bookkeeping, call after Brain.Tick: an enemy that
        /// gave up and walked home (Return -> Idle) restores full HP and
        /// clears status, so hit-and-run chip damage never accumulates.
        /// Dead enemies never restore (rewards stay idempotent).
        /// </summary>
        public void AfterBrainTick()
        {
            if (Brain.State == EnemyState.Return) _wasReturning = true;
            else if (_wasReturning && Brain.State == EnemyState.Idle && !IsDead)
            {
                _wasReturning = false;
                RestoreFull();
            }
            else if (Brain.State == EnemyState.Combat || Brain.State == EnemyState.Alert)
                _wasReturning = false;
        }

        public void RestoreFull()
        {
            if (IsDead) return;
            MaxHp = PricedMaxHp(); // encounter-boundary re-price point
            Vitals = NewVitals();
        }

        /// <summary>Kill reward, paid exactly once per life. False = already paid / not dead.</summary>
        public bool TryClaimKillReward(out double repair, out double ultimate)
        {
            repair = 0.0;
            ultimate = 0.0;
            if (!IsDead || _rewardPaid) return false;
            _rewardPaid = true;
            EnemyPricing.KillReward(Vitals.Tier, out repair, out ultimate);
            return true;
        }
    }
}

namespace Eclipsia.Gameplay.Enemies
{
    /// <summary>
    /// Strike-volume overlap from the telegraph snapshot (origin +
    /// direction captured at windup begin). ASSUMPTION geometry, sized
    /// from the role's preferred range so the volume the player read is
    /// the volume that resolves: circle r = range+0.6, cone 120 deg at
    /// range+0.6, line length range+1.2 / half-width 0.7, ring safe
    /// inside 1.2 (step in) and live to range+0.6. This is overlap only:
    /// wall clipping is resolved by the caller against
    /// LevelLineOfSight.StrikeLine (StrikeOutcome.WallStopped), so cover
    /// between the telegraph origin and Elyra stops the strike.
    /// </summary>
    public static class EnemyStrikeVolume
    {
        public static bool Overlaps(EnemyBrain brain, Vec2 playerPosition, float playerRadius)
        {
            if (brain == null || !brain.HasTelegraphVolume) return false;
            return Overlaps(brain.ActiveTelegraph.Spec.Shape, brain.TelegraphOrigin,
                brain.TelegraphDirection, brain.Profile.PreferredRange,
                playerPosition, playerRadius);
        }

        public static bool Overlaps(TelegraphShape shape, Vec2 origin, Vec2 direction,
            float preferredRange, Vec2 playerPosition, float playerRadius)
        {
            float reach = preferredRange + 0.6f;
            float dist = (playerPosition - origin).Length;
            switch (shape)
            {
                case TelegraphShape.Circle:
                    return dist <= reach + playerRadius;
                case TelegraphShape.Ring:
                    return dist >= 1.2f - playerRadius && dist <= reach + playerRadius;
                case TelegraphShape.Cone:
                    return ArcHitTest.IsInArc(origin, direction, playerPosition,
                        playerRadius, reach, 120f);
                case TelegraphShape.Line:
                    Vec2 rel = playerPosition - origin;
                    float along = rel.X * direction.X + rel.Y * direction.Y;
                    float lateral = Math.Abs(rel.X * direction.Y - rel.Y * direction.X);
                    return along >= -playerRadius
                        && along <= preferredRange + 1.2f + playerRadius
                        && lateral <= 0.7f + playerRadius;
                default:
                    return false;
            }
        }
    }
}
