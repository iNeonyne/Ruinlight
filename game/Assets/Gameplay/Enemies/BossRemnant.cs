// Ch.1 boss: the corrupted battlefield remnant, anchored in the
// clearing arena (band 2). Pure C# (no UnityEngine); bootstrap spawns
// it at the remnant_boss prop and draws its telegraphs.
//
// Rules honoured: every damaging attack telegraphed (pose/shape/colour/
// sound are presentation's; shape+windup+damage% are here), a committed
// telegraph is never shortened - phase changes queue at the next
// decision boundary, strikes resolve exactly once (dash pass-through
// consumes), at most 3 live telegraphs, damage authored as % of Elyra
// max HP inside its tier band, weakness Radiance (Dawnbrand answer).
//
// ASSUMPTION tuning (labelled; change here only): anchored/rooted (the
// greybox prop is its body; movement is a later art ticket), attack
// set + cadence below, phase thresholds 66%/33%, pool telegraphs in
// phase 2+, faster cadence + double pools in phase 3, HP via
// EnemyPricing.RemnantBossMaxHp (60 s realised, first-boss exception).
using System;
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Core.Difficulty;
using Eclipsia.Gameplay.Combat;

namespace Eclipsia.Gameplay.Enemies
{
    public enum BossAttackKind
    {
        Sweep = 0, // cone in front of the remnant
        Slam = 1,  // big circle around the remnant
        Pool = 2,  // corruption pool circle at Elyra's snapshot position
    }

    /// <summary>One live boss telegraph + its strike-once volume.</summary>
    public sealed class BossTelegraph
    {
        public BossAttackKind Kind { get; private set; }
        public TelegraphInstance Telegraph { get; private set; }
        public Strike Strike { get; private set; }
        public Vec2 Origin { get; private set; }
        public Vec2 Direction { get; private set; }
        public float Radius { get; private set; }      // circle/pool; cone reach
        public float ArcDegrees { get; private set; }  // cone only

        internal BossTelegraph(BossAttackKind kind, TelegraphSpec spec,
            Vec2 origin, Vec2 direction, float radius, float arcDegrees)
        {
            Kind = kind;
            Telegraph = new TelegraphInstance(spec);
            Strike = new Strike();
            Origin = origin;
            Direction = direction;
            Radius = radius;
            ArcDegrees = arcDegrees;
        }

        public bool Overlaps(Vec2 playerPosition, float playerRadius)
        {
            if (Kind == BossAttackKind.Sweep)
                return ArcHitTest.IsInArc(Origin, Direction, playerPosition,
                    playerRadius, Radius, ArcDegrees);
            return (playerPosition - Origin).Length <= Radius + playerRadius;
        }

        /// <summary>
        /// Wall-clipping applies to strikes that travel from the remnant
        /// (Sweep cone, Slam circle): cover between boss and Elyra stops
        /// them. Pool is exempt: its origin is Elyra's snapshot position,
        /// the hazard is already placed and telegraphed there, so a wall
        /// behind her must not silently cancel a pool she is standing in
        /// (the telegraph read would lie). Leaving the pool is the answer.
        /// </summary>
        public static bool IsWallClippable(BossAttackKind kind)
        {
            return kind != BossAttackKind.Pool;
        }
    }

    public sealed class BossRemnant : IAttackTarget
    {
        public const int BossTargetId = 9001;
        public const float SweepReach = 3.6f;
        public const float SweepArcDegrees = 130f;
        public const float SlamRadius = 3.4f;
        public const float PoolRadius = 1.8f;
        // First-engage trigger only (anchored boss; once engaged the
        // whole arena keeps the fight live). 7.5u + home at (0,30.5)
        // gives an arena read at the stair crest (1,22) instead of
        // instant engage (QC-04); still >2x sweep/slam reach, and Ch.1
        // has no ranged form to chip from outside it.
        public const float AggroRange = 7.5f;
        public const double Phase2Fraction = 0.66;
        public const double Phase3Fraction = 0.33;

        private readonly double _elyraMaxHp;
        private readonly double _authoredMaxHp;
        private readonly DifficultySelection _difficulty; // null = Standard
        private readonly List<BossTelegraph> _live = new List<BossTelegraph>();
        private int _decisionCooldownTicks;
        private int _attackRotation;
        private bool _rewardPaid;
        private bool _wasEngaged;

        public Vec2 Position { get; private set; }
        public Rect2 Arena { get; private set; }
        public EnemyVitals Vitals { get; private set; }
        public double MaxHp { get; private set; }
        public int Phase { get; private set; }          // 1, 2, 3
        public bool Engaged { get; private set; }
        public bool IsDead { get { return Vitals.IsDead; } }
        public IReadOnlyList<BossTelegraph> LiveTelegraphs { get { return _live; } }
        public int LiveTelegraphCount { get { return _live.Count; } }
        /// <summary>Phase the HP bar has earned; applied at decision boundaries.</summary>
        public int EarnedPhase
        {
            get
            {
                if (Vitals.HpFraction <= Phase3Fraction) return 3;
                if (Vitals.HpFraction <= Phase2Fraction) return 2;
                return 1;
            }
        }

        public int Id { get { return BossTargetId; } }
        public float Radius { get { return 1.1f; } } // remnant_boss prop is 2x2

        public BossRemnant(Vec2 position, Rect2 arena, int elyraLevel, double elyraMaxHp,
            DifficultySelection difficulty = null)
        {
            Position = position;
            Arena = arena;
            _difficulty = difficulty;
            _elyraMaxHp = elyraMaxHp > 0.0 ? elyraMaxHp : ElyraStats.BaseMaxHp;
            _authoredMaxHp = EnemyPricing.RemnantBossMaxHp(elyraLevel);
            MaxHp = PricedMaxHp();
            Vitals = NewVitals();
            Phase = 1;
        }

        /// <summary>Boss HP after difficulty (spawn/reset pricing only).</summary>
        private double PricedMaxHp()
        {
            return _difficulty == null ? _authoredMaxHp
                : DifficultyRules.EnemyMaxHp(_authoredMaxHp, _difficulty.Active);
        }

        private EnemyVitals NewVitals()
        {
            return new EnemyVitals(MaxHp, EnemyTier.Boss,
                EnemyPricing.RemnantBossAffinities);
        }

        public void OnHit(HitOutcome outcome, DamageQuote quote)
        {
            // No stagger/interrupt: the remnant's reads stay true. Death
            // retires every live telegraph without striking.
            if (outcome.Died) RetireAllTelegraphs();
        }

        /// <summary>
        /// One 60 Hz tick. onStrike fires once per resolved telegraph;
        /// the handler consumes telegraph.Strike (overlap/i-frames) and
        /// applies spec damage on CleanHit. Returns true on the tick
        /// burn kills the boss (reward claim is the caller's).
        /// </summary>
        public bool Tick(Vec2 playerPosition, bool playerInArena, bool playerDead,
            Action<BossTelegraph> onStrike)
        {
            if (IsDead) return false;

            bool burnKilled = false;
            Vitals.TickStatus();
            if (Vitals.IsDead)
            {
                RetireAllTelegraphs();
                burnKilled = true;
                return burnKilled;
            }

            bool inRange = (playerPosition - Position).Length <= AggroRange;
            // AggroRange gates the FIRST engage only. Once engaged,
            // staying inside the authored arena keeps the fight live:
            // the clearing's far corners sit beyond AggroRange of the
            // anchored remnant, and kiting there must not silently
            // full-reset the boss (HP/phase/telegraphs) mid-fight.
            // Leaving the arena (or death) is the reset, below.
            Engaged = playerInArena && !playerDead && (inRange || _wasEngaged);
            if (!Engaged)
            {
                // Left the arena / died: full reset, no chip exploit, no
                // reward until a real kill. Only after having engaged.
                if (_wasEngaged) ResetEncounter();
                _wasEngaged = false;
                return false;
            }
            _wasEngaged = true;

            // Tick live telegraphs; resolve each exactly once at windup end.
            for (int i = _live.Count - 1; i >= 0; i--)
            {
                BossTelegraph t = _live[i];
                t.Telegraph.Tick();
                if (t.Telegraph.TryResolve())
                {
                    _live.RemoveAt(i);
                    if (onStrike != null) onStrike(t);
                }
            }

            if (_decisionCooldownTicks > 0) _decisionCooldownTicks--;
            bool mainAttackLive = false;
            for (int i = 0; i < _live.Count; i++)
                if (_live[i].Kind != BossAttackKind.Pool) mainAttackLive = true;

            if (!mainAttackLive && _decisionCooldownTicks <= 0)
                Decide(playerPosition);
            return false;
        }

        private void Decide(Vec2 playerPosition)
        {
            // Phase changes land only here, at a decision boundary: a
            // committed telegraph above was never shortened or re-aimed.
            if (EarnedPhase > Phase) Phase = EarnedPhase;

            float dist = (playerPosition - Position).Length;
            Vec2 toPlayer = (playerPosition - Position).Normalized;
            if (toPlayer.LengthSquared < 1e-6f) toPlayer = new Vec2(0f, -1f);

            // Rotation keeps both reads in play; range breaks ties.
            _attackRotation++;
            bool slam = dist <= SlamRadius + 0.4f && (_attackRotation % 2 == 0);
            if (slam)
                TryBegin(BossAttackKind.Slam, TelegraphTier.Heavy,
                    TelegraphShape.Circle, 0.95, Position, toPlayer, SlamRadius, 0f);
            else
                TryBegin(BossAttackKind.Sweep, TelegraphTier.Heavy,
                    TelegraphShape.Cone, 0.85, Position, toPlayer,
                    SweepReach, SweepArcDegrees);

            if (Phase >= 2)
            {
                TryBegin(BossAttackKind.Pool, TelegraphTier.Standard,
                    TelegraphShape.Circle, 1.0, playerPosition, toPlayer,
                    PoolRadius, 0f);
                if (Phase >= 3)
                {
                    // Second pool offset toward the arena centre: denies
                    // the straight retreat line, still escapable sideways.
                    Vec2 offset = (Arena.Center - playerPosition).Normalized * 2.2f;
                    TryBegin(BossAttackKind.Pool, TelegraphTier.Standard,
                        TelegraphShape.Circle, 1.15, playerPosition + offset,
                        toPlayer, PoolRadius, 0f);
                }
            }

            // Punish window between decisions; phase 3 presses harder.
            // Difficulty scales it inside the recovery floor.
            int authoredCooldown = Phase >= 3 ? 42 : (Phase == 2 ? 54 : 66);
            _decisionCooldownTicks = _difficulty == null ? authoredCooldown
                : CombatClock.SecondsToTicksCeil(
                    DifficultyRules.EnemyRecoverySeconds(
                        authoredCooldown * CombatClock.TickSeconds,
                        _difficulty.Active));
        }

        /// <summary>Hard cap: never more than 3 live telegraphs, whatever phase asks.</summary>
        private bool TryBegin(BossAttackKind kind, TelegraphTier tier,
            TelegraphShape shape, double windupSeconds, Vec2 origin,
            Vec2 direction, float radius, float arcDegrees)
        {
            if (_live.Count >= TelegraphRules.MaxConcurrentTelegraphs) return false;
            // Difficulty windup trims authored slack only, never the tier
            // floor; damage percent stays authored in-band and difficulty
            // re-prices at resolve (see EnemyBrain).
            double pricedWindup = _difficulty == null ? windupSeconds
                : DifficultyRules.WindupSeconds(tier, windupSeconds,
                    _difficulty.Active);
            var spec = new TelegraphSpec(tier, shape, pricedWindup,
                EnemyPricing.StrikeDamagePercent(tier), _elyraMaxHp);
            string error;
            if (!spec.ValidateAgainst(_elyraMaxHp, out error)) return false;
            _live.Add(new BossTelegraph(kind, spec, origin, direction, radius, arcDegrees));
            return true;
        }

        private void RetireAllTelegraphs()
        {
            for (int i = 0; i < _live.Count; i++) _live[i].Telegraph.Retire();
            _live.Clear();
        }

        /// <summary>Death return / arena exit: full restore, phase 1, no telegraphs.</summary>
        public void ResetEncounter()
        {
            if (IsDead) return; // a kill is permanent; reward idempotent
            RetireAllTelegraphs();
            MaxHp = PricedMaxHp(); // boundary re-price point
            Vitals = NewVitals();
            Phase = 1;
            Engaged = false;
            _wasEngaged = false; // next engage needs AggroRange again
            _decisionCooldownTicks = 0;
            _attackRotation = 0;
        }

        /// <summary>
        /// Save restore: the remnant was already broken in a previous
        /// session (GameSaveSession cleared-encounter id). Starts dead,
        /// telegraphs retired, reward already paid so it can never be
        /// farmed across reloads; ResetEncounter will not revive it.
        /// </summary>
        public void MarkClearedFromSave()
        {
            if (IsDead) { _rewardPaid = true; return; }
            RetireAllTelegraphs();
            Vitals.ApplyHit(new DamageQuote(SkillId.Dawnbrand, Element.Radiance,
                Affinity.Weak, 1.0, MaxHp, MaxHp));
            _rewardPaid = true;
            Engaged = false;
            _wasEngaged = false;
        }

        public bool TryClaimKillReward(out double repair, out double ultimate)
        {
            repair = 0.0;
            ultimate = 0.0;
            if (!IsDead || _rewardPaid) return false;
            _rewardPaid = true;
            EnemyPricing.KillReward(EnemyTier.Boss, out repair, out ultimate);
            return true;
        }
    }
}
