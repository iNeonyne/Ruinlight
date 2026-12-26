// Telegraphs and encounter budgets. Applied mechanics (gdd-canon S5.7,
// 2026-12-26): max 6 live enemies, max 3 simultaneous telegraphs, attack
// tokens 1 (Ch.1) / 2 (standard) / 3 (late); windups light 0.45 /
// standard 0.60 / heavy 0.85 / signature 1.05 s; threat budget by pack
// kind: standard pack 8-12 pts, peak pack 14-18 pts. This file is the
// single source for those numbers; Gameplay/Enemies mirrors by reference.
// Hard rules (encounters-balance): every damaging attack is telegraphed,
// a telegraph is never shortened (phase changes queue at decision
// boundaries), no attack resolves during its own telegraph, and a strike
// resolves exactly once - including dash i-frame pass-through.
using System;

namespace Eclipsia.Core.Combat
{
    public static class TelegraphRules
    {
        public const int MaxLiveEnemies = 6;
        public const int MaxConcurrentTelegraphs = 3;

        // Threat budget by pack kind (composition gate, not a phase ramp).
        public const int StandardThreatMin = 8;
        public const int StandardThreatMax = 12;
        public const int PeakThreatMin = 14;
        public const int PeakThreatMax = 18;

        // Attack tokens by chapter: 1 teaches reading one telegraph in Ch.1.
        public const int AttackTokensChapter1 = 1;
        public const int AttackTokensStandard = 2;
        public const int AttackTokensLate = 3;
        public const int LateTokenChapterStart = 9;

        /// <summary>Fairness floor: reaction 0.25 s + dash i-frame startup 0.04 s + latency margin.</summary>
        public const double ReactionSeconds = 0.25;
        public const double AbsoluteMinWindupSeconds = 0.38;

        public static double WindupSeconds(TelegraphTier tier)
        {
            switch (tier)
            {
                case TelegraphTier.Light: return 0.45;
                case TelegraphTier.Standard: return 0.60;
                case TelegraphTier.Heavy: return 0.85;
                case TelegraphTier.Signature: return 1.05;
                default: return 0.60;
            }
        }

        /// <summary>
        /// Salience rank must rise with tier (heavier hit = louder cue).
        /// Presentation maps rank to outline/pulse/sound; colour never alone.
        /// </summary>
        public static int SalienceRank(TelegraphTier tier)
        {
            return (int)tier;
        }

        /// <summary>Legal threat range for a pack: standard 8-12, peak 14-18.</summary>
        public static void ThreatRange(bool peak, out int min, out int max)
        {
            min = peak ? PeakThreatMin : StandardThreatMin;
            max = peak ? PeakThreatMax : StandardThreatMax;
        }

        public static int ThreatCap(bool peak)
        {
            return peak ? PeakThreatMax : StandardThreatMax;
        }

        /// <summary>Simultaneous-attacker cap: 1 in Ch.1, 2 standard, 3 late.</summary>
        public static int AttackTokenCapForChapter(int chapter)
        {
            if (chapter <= 1) return AttackTokensChapter1;
            if (chapter >= LateTokenChapterStart) return AttackTokensLate;
            return AttackTokensStandard;
        }

        /// <summary>A windup is legal only at/above its tier's proposal value and the fairness floor.</summary>
        public static bool IsWindupLegal(TelegraphTier tier, double windupSeconds)
        {
            return windupSeconds >= WindupSeconds(tier) - 1e-9
                && windupSeconds >= AbsoluteMinWindupSeconds;
        }
    }

    /// <summary>One authored enemy attack's telegraph contract.</summary>
    public readonly struct TelegraphSpec
    {
        public readonly TelegraphTier Tier;
        public readonly TelegraphShape Shape;
        public readonly double WindupSeconds;
        /// <summary>Damage if it lands clean. Must be &gt; 0: no untelegraphed damage, no fake telegraphs.</summary>
        public readonly double Damage;

        public TelegraphSpec(TelegraphTier tier, TelegraphShape shape, double windupSeconds, double damage)
        {
            Tier = tier;
            Shape = shape;
            WindupSeconds = windupSeconds;
            Damage = damage;
        }

        public static TelegraphSpec Proposal(TelegraphTier tier, TelegraphShape shape, double damage)
        {
            return new TelegraphSpec(tier, shape, TelegraphRules.WindupSeconds(tier), damage);
        }

        public bool Validate(out string error)
        {
            if (!Enum.IsDefined(typeof(TelegraphTier), Tier)) { error = "unknown telegraph tier"; return false; }
            if (!Enum.IsDefined(typeof(TelegraphShape), Shape)) { error = "unknown telegraph shape"; return false; }
            if (Damage <= 0.0) { error = "telegraphed attack must deal damage"; return false; }
            if (!TelegraphRules.IsWindupLegal(Tier, WindupSeconds))
            {
                error = "windup " + WindupSeconds + "s below legal minimum for " + Tier;
                return false;
            }
            error = null;
            return true;
        }
    }

    /// <summary>
    /// A live telegraph. Windup can only ever grow (TryExtend); shortening
    /// is refused outright, so boss phase changes must queue the NEXT
    /// attack instead of altering the committed one.
    /// </summary>
    public sealed class TelegraphInstance
    {
        private int _elapsedTicks;
        private double _windupSeconds;

        public TelegraphSpec Spec { get; private set; }
        public bool IsResolved { get; private set; }

        public double WindupSeconds { get { return _windupSeconds; } }
        public double ElapsedSeconds { get { return CombatClock.TicksToSeconds(_elapsedTicks); } }
        public double RemainingSeconds
        {
            get { double r = _windupSeconds - ElapsedSeconds; return r > 0.0 ? r : 0.0; }
        }
        /// <summary>0 at cast, 1 at strike. Drives the shrinking-inner fill.</summary>
        public double Progress
        {
            get
            {
                if (_windupSeconds <= 0.0) return 1.0;
                double p = ElapsedSeconds / _windupSeconds;
                return p > 1.0 ? 1.0 : p;
            }
        }
        /// <summary>True only once the full windup has elapsed - never during the telegraph.</summary>
        public bool CanResolve
        {
            get { return !IsResolved && ElapsedSeconds >= _windupSeconds - 1e-9; }
        }

        public TelegraphInstance(TelegraphSpec spec)
        {
            Spec = spec;
            _windupSeconds = spec.WindupSeconds;
            _elapsedTicks = 0;
            IsResolved = false;
        }

        /// <summary>Always false: a committed telegraph is never shortened. Exists so callers fail loudly.</summary>
        public bool TryShorten(double newWindupSeconds)
        {
            return false;
        }

        public bool TryExtend(double newWindupSeconds)
        {
            if (IsResolved || newWindupSeconds <= _windupSeconds) return false;
            _windupSeconds = newWindupSeconds;
            return true;
        }

        public void Tick()
        {
            if (!IsResolved) _elapsedTicks++;
        }

        /// <summary>Marks the strike fired. False if already resolved or windup not finished.</summary>
        public bool TryResolve()
        {
            if (!CanResolve) return false;
            IsResolved = true;
            return true;
        }

        /// <summary>Owner died / staggered / cell unloaded: hazard retires without striking.</summary>
        public void Retire()
        {
            IsResolved = true;
        }
    }

    public enum StrikeOutcome
    {
        NoOverlap = 0,    // strike volume never touched Elyra; not consumed yet
        CleanHit = 1,     // damage applies
        DashConsumed = 2, // i-frame pass-through consumed the strike; no lingering hitbox
        WallStopped = 3,  // cover clipped the lane; telegraph/VFX must shorten to match
        AlreadyConsumed = 4,
    }

    /// <summary>
    /// One strike, resolved once, swept per tick by gameplay. The first
    /// valid overlap consumes it - including dashing through it - so
    /// i-frames ending inside the volume can never cause a late hit.
    /// </summary>
    public sealed class Strike
    {
        public bool IsConsumed { get; private set; }

        public StrikeOutcome TryConsume(bool overlapsTarget, bool targetInvulnerable, bool wallBlocked)
        {
            if (IsConsumed) return StrikeOutcome.AlreadyConsumed;
            if (wallBlocked) { IsConsumed = true; return StrikeOutcome.WallStopped; }
            if (!overlapsTarget) return StrikeOutcome.NoOverlap;
            IsConsumed = true;
            return targetInvulnerable ? StrikeOutcome.DashConsumed : StrikeOutcome.CleanHit;
        }
    }

    /// <summary>
    /// Live encounter budget: enemies, telegraphs, attack tokens, threat.
    /// Spawn/AI code must acquire before acting; refusal means stagger the
    /// spawn or hold the attack, never breach the cap. Chapter sets the
    /// token cap, pack kind (standard/peak) sets the threat cap.
    /// </summary>
    public sealed class EncounterBudget
    {
        public int Chapter { get; private set; }
        public bool Peak { get; private set; }
        public int AttackTokenCap { get { return TelegraphRules.AttackTokenCapForChapter(Chapter); } }
        public int LiveEnemies { get; private set; }
        public int ActiveTelegraphs { get; private set; }
        public int AttackTokensHeld { get; private set; }
        public double ThreatUsed { get; private set; }

        public EncounterBudget(int chapter, bool peak)
        {
            Chapter = chapter;
            Peak = peak;
        }

        public bool TryAddEnemy(double threatCost)
        {
            if (threatCost < 0.0) return false;
            if (LiveEnemies >= TelegraphRules.MaxLiveEnemies) return false;
            if (ThreatUsed + threatCost > TelegraphRules.ThreatCap(Peak) + 1e-9) return false;
            LiveEnemies++;
            ThreatUsed += threatCost;
            return true;
        }

        public void RemoveEnemy(double threatCost)
        {
            if (LiveEnemies > 0) LiveEnemies--;
            ThreatUsed = Math.Max(0.0, ThreatUsed - Math.Max(0.0, threatCost));
        }

        public bool TryBeginTelegraph()
        {
            if (ActiveTelegraphs >= TelegraphRules.MaxConcurrentTelegraphs) return false;
            ActiveTelegraphs++;
            return true;
        }

        public void EndTelegraph()
        {
            if (ActiveTelegraphs > 0) ActiveTelegraphs--;
        }

        public bool TryAcquireAttackToken()
        {
            if (AttackTokensHeld >= AttackTokenCap) return false;
            AttackTokensHeld++;
            return true;
        }

        public void ReleaseAttackToken()
        {
            if (AttackTokensHeld > 0) AttackTokensHeld--;
        }

        public void Reset()
        {
            LiveEnemies = 0;
            ActiveTelegraphs = 0;
            AttackTokensHeld = 0;
            ThreatUsed = 0.0;
        }
    }
}
