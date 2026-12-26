// Eclipsia Framework V2 ticket A - the basic attack verb (pure rules,
// no UnityEngine). Three floating-shard swings, swing-paced: the chain
// advances only when a swing's recovery ends, so a buffered mash can
// never beat the priced chain duration (3.30 AP / 1.16 s, SkillCatalog).
// Dash/skill cancels are the only way to shorten a swing, and only out
// of recovery (design-specs: "attack recovery -> dash, skill cancels
// basic recovery, ultimate cancels skill recovery only").
//
// Timing (design-specs combat table, ms -> nearest 60 Hz tick):
//   hit 1: startup 70 / active 90  / recovery 150 ->  4 / 5 /  9 = 18
//   hit 2: startup 80 / active 100 / recovery 170 ->  5 / 6 / 10 = 21
//   hit 3: startup 110/ active 140 / recovery 260 ->  7 / 8 / 16 = 31
//   total 70 ticks = 1.167 s, matching SkillCatalog.BasicChainDurationSeconds.
// Arc/range: 2.35 u / 120 deg, finisher 2.75 u / 155 deg, point-blank
// always hits (enforced in HitResolution.ArcHitTest).
// Hitstop is a local clock: the caller simply does not Tick() this state
// during hitstop, which also freezes buffer expiry. Durations are
// HitstopRules below (audit: numbers were absent). Input buffering
// lives here for the attack verb only; dash/skill buffers are the
// caller's, with priority dash > ultimate > skill > basic. Buffer
// widened (audit: 120 ms was harsh): 200 ms in startup/active, and a
// press anywhere in recovery is held to recovery end - chaining is
// about choosing to continue, not hitting a 7-tick window.
using System;

namespace Eclipsia.Core.Combat
{
    public enum SwingPhase
    {
        Idle = 0,
        Startup = 1,   // anticipation; hit volume not live yet
        Active = 2,    // hit volume live; resolve hits now
        Recovery = 3,  // commitment; dash/skill may cancel, chain waits
    }

    public enum AttackPressResult
    {
        Started = 0,   // idle -> hit 1 begins this tick
        Buffered = 1,  // remembered; chain advances at recovery end
        Refused = 2,   // (reserved) caller grey-flashes, never silent
    }

    public enum AttackCancelKind
    {
        Dash = 0,
        Skill = 1,
        Ultimate = 2, // cancels skill recovery only, never a basic swing
    }

    [Flags]
    public enum AttackTickEvents
    {
        None = 0,
        HitWindowOpened = 1,    // entered Active: start resolving this swing
        HitWindowClosed = 2,    // left Active: whiff if nothing was hit
        SwingEnded = 4,         // recovery finished
        ChainAdvanced = 8,      // next chain hit began (SwingEnded too)
        ChainReset = 16,        // back to Idle; next press is hit 1
        BufferedPressExpired = 32,
    }

    public readonly struct SwingSpec
    {
        public readonly int HitIndex;        // 0, 1, 2 (2 = finisher)
        public readonly int StartupTicks;
        public readonly int ActiveTicks;
        public readonly int RecoveryTicks;
        public readonly double ApRatio;      // from SkillCatalog, one source
        public readonly float RangeUnits;
        public readonly float ArcDegrees;
        public bool IsFinisher { get { return HitIndex == AttackChainRules.HitCount - 1; } }
        public int TotalTicks { get { return StartupTicks + ActiveTicks + RecoveryTicks; } }

        public SwingSpec(int hitIndex, int startupTicks, int activeTicks, int recoveryTicks,
            double apRatio, float rangeUnits, float arcDegrees)
        {
            HitIndex = hitIndex;
            StartupTicks = startupTicks;
            ActiveTicks = activeTicks;
            RecoveryTicks = recoveryTicks;
            ApRatio = apRatio;
            RangeUnits = rangeUnits;
            ArcDegrees = arcDegrees;
        }
    }

    public static class AttackChainRules
    {
        public const int HitCount = 3;
        /// <summary>200 ms input buffer at 60 Hz. In recovery the buffer
        /// does not age at all (see AttackChainState.Tick).</summary>
        public const int BufferTicks = 12;
        public const float RangeUnits = 2.35f;
        public const float ArcDegrees = 120f;
        public const float FinisherRangeUnits = 2.75f;
        public const float FinisherArcDegrees = 155f;
        /// <summary>Step-in lunge cap; gameplay moves Elyra, never past reach.</summary>
        public const float StepInLungeUnits = 0.55f;

        private static readonly SwingSpec[] Specs =
        {
            new SwingSpec(0, 4, 5, 9,  SkillCatalog.BasicChainApRatios[0], RangeUnits, ArcDegrees),
            new SwingSpec(1, 5, 6, 10, SkillCatalog.BasicChainApRatios[1], RangeUnits, ArcDegrees),
            new SwingSpec(2, 7, 8, 16, SkillCatalog.BasicChainApRatios[2],
                FinisherRangeUnits, FinisherArcDegrees),
        };

        public static SwingSpec SpecFor(int hitIndex)
        {
            if (hitIndex < 0 || hitIndex >= HitCount)
                throw new ArgumentOutOfRangeException("hitIndex");
            return Specs[hitIndex];
        }

        public static int TotalChainTicks
        {
            get
            {
                int total = 0;
                for (int i = 0; i < Specs.Length; i++) total += Specs[i].TotalTicks;
                return total;
            }
        }
    }

    /// <summary>
    /// Mutable basic-chain state. Advance exactly once per 60 Hz sim tick
    /// (skip ticks for local hitstop). Presentation reads Phase/HitIndex;
    /// it never writes back.
    /// </summary>
    public sealed class AttackChainState
    {
        private int _bufferedTicksLeft;

        public SwingPhase Phase { get; private set; }
        /// <summary>Current chain hit 0..2, or -1 while Idle.</summary>
        public int HitIndex { get; private set; }
        public int TicksInPhase { get; private set; }
        /// <summary>Increments per swing; keys the one-hit-per-swing registry.</summary>
        public int SwingId { get; private set; }
        public bool IsSwinging { get { return Phase != SwingPhase.Idle; } }
        public bool IsHitWindowOpen { get { return Phase == SwingPhase.Active; } }
        public bool HasBufferedPress { get { return _bufferedTicksLeft > 0; } }

        public SwingSpec CurrentSpec
        {
            get { return AttackChainRules.SpecFor(HitIndex < 0 ? 0 : HitIndex); }
        }

        public AttackChainState()
        {
            Phase = SwingPhase.Idle;
            HitIndex = -1;
        }

        /// <summary>
        /// One attack press. Idle starts hit 1 immediately; mid-swing the
        /// press is buffered and consumed at recovery end (after the
        /// finisher it starts a fresh chain). The buffer ages only in
        /// startup/active; once recovery begins it is held, so any
        /// recovery press chains. A press in early finisher startup can
        /// still expire before recovery - commitment stays readable.
        /// </summary>
        public AttackPressResult Press()
        {
            if (Phase == SwingPhase.Idle)
            {
                StartSwing(0);
                return AttackPressResult.Started;
            }
            _bufferedTicksLeft = AttackChainRules.BufferTicks;
            return AttackPressResult.Buffered;
        }

        public bool CanCancel(AttackCancelKind kind)
        {
            if (Phase != SwingPhase.Recovery) return false;
            return kind == AttackCancelKind.Dash || kind == AttackCancelKind.Skill;
        }

        /// <summary>
        /// Dash/skill cancel out of recovery only. Startup/active are
        /// commitment; the ultimate never cancels a basic swing. A cancel
        /// also drops any buffered press (the cancel IS the next verb).
        /// </summary>
        public bool TryCancel(AttackCancelKind kind)
        {
            if (!CanCancel(kind)) return false;
            Phase = SwingPhase.Idle;
            HitIndex = -1;
            TicksInPhase = 0;
            _bufferedTicksLeft = 0;
            return true;
        }

        public AttackTickEvents Tick()
        {
            AttackTickEvents events = AttackTickEvents.None;
            if (Phase == SwingPhase.Idle) return events;

            TicksInPhase++;
            SwingSpec spec = CurrentSpec;
            switch (Phase)
            {
                case SwingPhase.Startup:
                    if (TicksInPhase >= spec.StartupTicks)
                    {
                        Phase = SwingPhase.Active;
                        TicksInPhase = 0;
                        events |= AttackTickEvents.HitWindowOpened;
                    }
                    break;
                case SwingPhase.Active:
                    if (TicksInPhase >= spec.ActiveTicks)
                    {
                        Phase = SwingPhase.Recovery;
                        TicksInPhase = 0;
                        events |= AttackTickEvents.HitWindowClosed;
                    }
                    break;
                case SwingPhase.Recovery:
                    if (TicksInPhase >= spec.RecoveryTicks)
                    {
                        events |= AttackTickEvents.SwingEnded;
                        if (HasBufferedPress)
                        {
                            _bufferedTicksLeft = 0;
                            StartSwing(HitIndex + 1 < AttackChainRules.HitCount ? HitIndex + 1 : 0);
                            events |= AttackTickEvents.ChainAdvanced;
                        }
                        else
                        {
                            Phase = SwingPhase.Idle;
                            HitIndex = -1;
                            TicksInPhase = 0;
                            events |= AttackTickEvents.ChainReset;
                        }
                    }
                    break;
            }

            // Buffer ages after the transition check, and never during
            // recovery: a recovery press is held to recovery end.
            if ((Phase == SwingPhase.Startup || Phase == SwingPhase.Active)
                && _bufferedTicksLeft > 0)
            {
                _bufferedTicksLeft--;
                if (_bufferedTicksLeft == 0) events |= AttackTickEvents.BufferedPressExpired;
            }
            return events;
        }

        /// <summary>Death / sanctuary / cutscene: back to Idle, buffer dropped.</summary>
        public void Reset()
        {
            Phase = SwingPhase.Idle;
            HitIndex = -1;
            TicksInPhase = 0;
            _bufferedTicksLeft = 0;
        }

        private void StartSwing(int hitIndex)
        {
            HitIndex = hitIndex;
            Phase = SwingPhase.Startup;
            TicksInPhase = 0;
            SwingId++;
        }
    }

    /// <summary>
    /// Hitstop (local-clock freeze) durations in 60 Hz ticks. ASSUMPTION
    /// tuning - the audit found no numbers at all; these are the starting
    /// values presentation applies by not ticking chain/cast state (see
    /// ElyraAttackVerb.TickCooldownsOnly). Whiffs never hitstop.
    /// </summary>
    public static class HitstopRules
    {
        public const int BasicHitTicks = 2;       // ~33 ms
        public const int BasicFinisherTicks = 4;  // ~67 ms
        public const int SkillHitTicks = 3;       // ~50 ms
        public const int UltimateBurstTicks = 6;  // 100 ms
        public const int WeaknessBonusTicks = 1;
        public const int KillBonusTicks = 2;
        public const int MaxTicks = 8;

        /// <summary>Ticks to freeze for one landed hit; 0 for a whiff/immune tickle.</summary>
        public static int TicksFor(SkillId skill, int basicHitIndex, bool weakness, bool killed)
        {
            int ticks;
            switch (skill)
            {
                case SkillId.BasicChain:
                    ticks = basicHitIndex >= AttackChainRules.HitCount - 1
                        ? BasicFinisherTicks : BasicHitTicks;
                    break;
                case SkillId.EclipseRequiem:
                    ticks = UltimateBurstTicks;
                    break;
                default:
                    ticks = SkillHitTicks;
                    break;
            }
            if (weakness) ticks += WeaknessBonusTicks;
            if (killed) ticks += KillBonusTicks;
            return ticks > MaxTicks ? MaxTicks : ticks;
        }
    }
}
