// Enemy AI brain: Idle -> Alert -> Combat -> Search -> Return (proposal S5).
// Deterministic 60 Hz tick, ground-plane Vec2, no UnityEngine: presentation
// reads State / MoveIntent / ActiveTelegraph and never decides hits.
// Hard rules: sanctuary no-aggro, leash 16u, reset restores a regular enemy
// (never boss/reward - bosses use their own controller, not this brain),
// chip-damage exploit closed by full reset, interrupt points not poise.
// Strike damage is percent-priced (EnemyPricing), never placeholder 1.0.
using System;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Core.Difficulty;

namespace Eclipsia.Gameplay.Enemies
{
    public enum EnemyState
    {
        Idle = 0,
        Alert = 1,   // noticed Elyra, brief orient before combat (fair first read)
        Combat = 2,
        Search = 3,  // lost sight: go to last known position, then give up
        Return = 4,  // leashed / gave up: walk home, invulnerable to chip exploit via reset
        Dead = 5,
    }

    /// <summary>Per-tick world facts the encounter supplies; brain owns no scene refs.</summary>
    public struct EnemyPerception
    {
        public Vec2 PlayerPosition;
        public bool PlayerVisible;      // line-of-sight + range already resolved by caller
        public bool PlayerInSanctuary;  // sanctuary = no-aggro, always
        public bool PlayerDead;
    }

    public sealed class EnemyBrain
    {
        public const float LeashRange = 16f;
        public const int AlertTicks = 18;        // 0.30 s orient
        public const int SearchTicks = 180;      // 3 s at last known position
        public const int RecoveryTicks = 36;     // punish window after a strike
        public const float HomeArriveRange = 0.4f;

        private readonly AttackTokenPool _pool;
        private int _stateTicks;
        private int _recoveryTicks;
        private int _interruptHits;
        private Vec2 _lastKnownPlayer;
        private TelegraphInstance _telegraph;
        private Strike _strike;
        private readonly double _elyraMaxHp;
        private readonly double _strikeDamagePercent;
        private readonly DifficultySelection _difficulty; // null = Standard

        public int Id { get; private set; }
        public EnemyRole Role { get; private set; }
        public EnemyModifier Modifier { get; private set; }
        public EnemyRoleProfile Profile { get { return EnemyRoles.Profile(Role); } }
        public EnemyState State { get; private set; }
        public Vec2 Home { get; private set; }
        public Vec2 Position { get; private set; }
        /// <summary>Desired velocity this tick (units/s); collision/sorting stay with movement code.</summary>
        public Vec2 MoveIntent { get; private set; }
        public TelegraphInstance ActiveTelegraph { get { return _telegraph; } }
        public bool IsTelegraphing { get { return _telegraph != null && !_telegraph.IsResolved; } }
        public bool InRecovery { get { return _recoveryTicks > 0; } }
        /// <summary>Set on the tick a strike fires; caller resolves overlap via the Strike (once).</summary>
        public Strike PendingStrike { get { return _strike; } }
        /// <summary>Telegraph snapshot: where the strike volume sits. Captured
        /// at telegraph begin so the read the player dodged is the volume
        /// that resolves (never re-aimed mid-windup).</summary>
        public Vec2 TelegraphOrigin { get; private set; }
        public Vec2 TelegraphDirection { get; private set; }
        public bool HasTelegraphVolume { get { return _telegraph != null; } }

        /// <param name="elyraMaxHp">Strike damage re-prices from % of this
        /// (everything scales); defaults to L1 max HP.</param>
        /// <param name="strikeDamagePercent">Authored % of Elyra max HP;
        /// 0 = EnemyPricing default for the role's telegraph tier. The old
        /// placeholder absolute 1.0 is retired.</param>
        public EnemyBrain(int id, EnemyRole role, EnemyModifier modifier, Vec2 home,
            AttackTokenPool pool, double elyraMaxHp = 0.0, double strikeDamagePercent = 0.0,
            DifficultySelection difficulty = null)
        {
            _difficulty = difficulty;
            if (pool == null) throw new ArgumentNullException("pool");
            Id = id; Role = role; Modifier = modifier; Home = home; Position = home;
            _pool = pool; State = EnemyState.Idle; MoveIntent = Vec2.Zero;
            _elyraMaxHp = elyraMaxHp > 0.0 ? elyraMaxHp : ElyraStats.BaseMaxHp;
            _strikeDamagePercent = strikeDamagePercent > 0.0
                ? strikeDamagePercent
                : EnemyPricing.StrikeDamagePercent(Profile.DefaultTier);
            TelegraphDirection = new Vec2(0f, -1f);
        }

        private float DistanceTo(Vec2 p) { return (p - Position).Length; }

        private void SetState(EnemyState next) { State = next; _stateTicks = 0; }

        /// <summary>Advance one 60 Hz tick. Returns true on the tick a strike fires.</summary>
        public bool Tick(EnemyPerception perception)
        {
            MoveIntent = Vec2.Zero;
            if (State == EnemyState.Dead) return false;
            _stateTicks++;
            if (_recoveryTicks > 0) _recoveryTicks--;

            bool canAggro = perception.PlayerVisible && !perception.PlayerInSanctuary
                && !perception.PlayerDead
                && DistanceTo(perception.PlayerPosition) <= Profile.AggroRange;
            bool leashed = DistanceTo(Home) > LeashRange
                || DistanceTo(perception.PlayerPosition) > LeashRange;

            switch (State)
            {
                case EnemyState.Idle:
                    if (canAggro) { _lastKnownPlayer = perception.PlayerPosition; SetState(EnemyState.Alert); }
                    break;

                case EnemyState.Alert:
                    if (perception.PlayerInSanctuary || perception.PlayerDead) SetState(EnemyState.Return);
                    else if (_stateTicks >= AlertTicks) SetState(EnemyState.Combat);
                    break;

                case EnemyState.Combat:
                    if (perception.PlayerInSanctuary || perception.PlayerDead || leashed)
                    {
                        CancelAttack();
                        SetState(EnemyState.Return);
                        break;
                    }
                    if (perception.PlayerVisible) _lastKnownPlayer = perception.PlayerPosition;
                    else if (!IsTelegraphing) { SetState(EnemyState.Search); break; }
                    return TickCombat(perception);

                case EnemyState.Search:
                    if (canAggro) { SetState(EnemyState.Combat); break; }
                    MoveToward(_lastKnownPlayer, 0.6f);
                    if (_stateTicks >= SearchTicks) SetState(EnemyState.Return);
                    break;

                case EnemyState.Return:
                    MoveToward(Home, 1f);
                    if (DistanceTo(Home) <= HomeArriveRange) ResetToIdle();
                    else if (canAggro && DistanceTo(Home) <= LeashRange)
                    { _lastKnownPlayer = perception.PlayerPosition; SetState(EnemyState.Alert); }
                    break;
            }
            Integrate();
            return false;
        }

        private bool TickCombat(EnemyPerception perception)
        {
            // Committed telegraph: stand, count down, strike exactly once.
            // It is never shortened (TelegraphInstance refuses); stagger/death retire it.
            if (IsTelegraphing)
            {
                _telegraph.Tick();
                if (_telegraph.TryResolve())
                {
                    _pool.ReleaseAll(Id); // token rotates during recovery punish window
                    _recoveryTicks = DifficultyRecoveryTicks();
                    _interruptHits = 0;
                    Integrate();
                    return true; // caller consumes PendingStrike against Elyra/cover/dash
                }
                Integrate();
                return false;
            }
            _telegraph = null;

            float dist = DistanceTo(perception.PlayerPosition);
            float preferred = Profile.PreferredRange;
            bool inBand = Profile.IsRanged
                ? dist <= preferred + 0.5f && dist >= preferred - 2.0f
                : dist <= preferred + 0.3f;

            if (!inBand || InRecovery)
            {
                // No token / recovering: reposition to the role's band, never attack.
                if (dist > preferred) MoveToward(perception.PlayerPosition, 1f);
                else if (Profile.IsRanged && dist < preferred - 1.0f)
                    MoveToward(Position + (Position - perception.PlayerPosition), 1f); // kite away
                Integrate();
                return false;
            }

            // In band and ready: need a token, then a legal telegraph.
            if (!_pool.TryAcquireToken(Id))
            {
                // Circle at band edge instead of stacking on Elyra.
                Vec2 away = (Position - perception.PlayerPosition).Normalized;
                MoveIntent = new Vec2(-away.Y, away.X) * Profile.MoveSpeed * 0.5f;
                Integrate();
                return false;
            }
            // Difficulty windup: Story lengthens, Hard trims slack only,
            // never below the tier floor (DifficultyRules). The spec's
            // damage percent stays the AUTHORED in-band value; difficulty
            // re-prices the strike at resolve (Story may go below the
            // band floor, which a spec must never carry).
            double windup = _difficulty == null
                ? TelegraphRules.WindupSeconds(Profile.DefaultTier)
                : DifficultyRules.WindupSeconds(Profile.DefaultTier,
                    TelegraphRules.WindupSeconds(Profile.DefaultTier),
                    _difficulty.Active);
            var spec = new TelegraphSpec(
                Profile.DefaultTier, Profile.DefaultShape, windup,
                _strikeDamagePercent, _elyraMaxHp);
            string error;
            if (!_pool.TryBeginTelegraph(Id, spec, out error))
            {
                _pool.ReleaseAll(Id);
                Integrate();
                return false;
            }
            _telegraph = new TelegraphInstance(spec);
            _strike = new Strike();
            TelegraphOrigin = Position;
            Vec2 toPlayer = perception.PlayerPosition - Position;
            if (toPlayer.LengthSquared > 1e-6f)
                TelegraphDirection = toPlayer.Normalized;
            _interruptHits = 0;
            Integrate();
            return false;
        }

        /// <summary>Punish window after difficulty, floored (DifficultyRules).</summary>
        private int DifficultyRecoveryTicks()
        {
            if (_difficulty == null) return RecoveryTicks;
            double seconds = DifficultyRules.EnemyRecoverySeconds(
                RecoveryTicks * CombatClock.TickSeconds, _difficulty.Active);
            int ticks = CombatClock.SecondsToTicksCeil(seconds);
            return ticks < 1 ? 1 : ticks;
        }

        private void MoveToward(Vec2 target, float speedScale)
        {
            Vec2 delta = target - Position;
            if (delta.LengthSquared < 1e-6f) { MoveIntent = Vec2.Zero; return; }
            MoveIntent = delta.Normalized * Profile.MoveSpeed * speedScale;
        }

        private void Integrate()
        {
            Position = Position + MoveIntent * (float)CombatClock.TickSeconds;
        }

        /// <summary>
        /// A hit landed. Channelled roles (caster/support/summoner/sniper) break
        /// after their interrupt points during a telegraph; others do not stagger
        /// out of a committed telegraph (fairness: the read stays true).
        /// Returns true if the channel was interrupted.
        /// </summary>
        public bool OnHit()
        {
            if (State == EnemyState.Idle || State == EnemyState.Return)
            {
                // Being hit aggros (unless returning home: reset closes chip exploit).
                if (State == EnemyState.Idle) SetState(EnemyState.Alert);
                return false;
            }
            if (!IsTelegraphing || Profile.InterruptPoints <= 0) return false;
            _interruptHits++;
            if (_interruptHits < Profile.InterruptPoints) return false;
            CancelAttack();
            _recoveryTicks = DifficultyRecoveryTicks();
            return true;
        }

        /// <summary>Stagger/death/unload: retire telegraph without striking, free token+slot.</summary>
        public void CancelAttack()
        {
            if (_telegraph != null) _telegraph.Retire();
            _telegraph = null;
            _strike = null;
            _pool.ReleaseAll(Id);
        }

        public void Kill()
        {
            CancelAttack();
            MoveIntent = Vec2.Zero;
            SetState(EnemyState.Dead);
        }

        /// <summary>Knockback displacement (Cinder Halo). No collision here:
        /// enemy-vs-prop collision is movement code's, still owed.</summary>
        public void ApplyDisplacement(Vec2 delta)
        {
            if (State == EnemyState.Dead) return;
            Position = Position + delta;
        }

        /// <summary>Leash/search reset: full restore is the caller's HP reset; brain returns home-state.</summary>
        public void ResetToIdle()
        {
            CancelAttack();
            Position = Home;
            MoveIntent = Vec2.Zero;
            _recoveryTicks = 0;
            _interruptHits = 0;
            SetState(EnemyState.Idle);
        }
    }
}
