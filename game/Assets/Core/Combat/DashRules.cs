// Dash: 3.6 u over 0.32 s, i-frames 0.00-0.26 s, cooldown 0.55 s,
// 1 charge. I-frames start on the dash-start tick itself (audit fix:
// the old 0.04 s start quantised to tick 3 at 60 Hz, so a dash pressed
// on the impact tick still took the hit - "tick late"). There is NO
// perfect-dodge mechanic (rejected): dashing through a strike simply
// consumes it (TelegraphRules.Strike). Direction, collision (through
// enemies, never walls/boss body) and swept movement belong to
// gameplay; this file owns timing only.
using System;

namespace Eclipsia.Core.Combat
{
    public static class DashRules
    {
        public const double DistanceUnits = 3.6;
        public const double DurationSeconds = 0.32;
        public const double IFrameStartSeconds = 0.0;
        public const double IFrameEndSeconds = 0.26;

        /// <summary>
        /// ASSUMPTION: cooldown is measured from dash START, so the dash is
        /// ready again 0.55 s after it began (0.23 s after it ends). If
        /// playtest wants it from dash end, change ReadyTick only.
        /// </summary>
        public const double CooldownSeconds = 0.55;
        public const int Charges = 1;

        /// <summary>Input buffering window, widened 120 -> 200 ms (audit:
        /// 120 ms read as dropped inputs); buffer storage is gameplay's.
        /// Integrator-aligned 2026-12-26: ElyraMetrics, the controller
        /// and the HUD buffer all carry this same 200 ms / 3.6 u /
        /// 0.32 s tune - one dash, no forks.</summary>
        public const double InputBufferSeconds = 0.20;

        public const double SpeedUnitsPerSecond = DistanceUnits / DurationSeconds; // 11.25 u/s

        // Tick quantisation at 60 Hz (elapsed = ticks/60, compared in seconds):
        //   i-frames live on elapsed ticks 0..15  (0.000 s .. 0.250 s)
        //   dash movement ends at tick 20         (0.333 s; last move tick 19)
        //   ready again at tick 33                (0.550 s exactly)
        public static bool IsInvulnerableAt(double elapsedSeconds)
        {
            return elapsedSeconds >= IFrameStartSeconds && elapsedSeconds < IFrameEndSeconds;
        }

        public static bool IsDashingAt(double elapsedSeconds)
        {
            return elapsedSeconds >= 0.0 && elapsedSeconds < DurationSeconds;
        }

        /// <summary>Distance covered by <paramref name="elapsedSeconds"/>, clamped to the full 3.6 u.</summary>
        public static double DistanceAt(double elapsedSeconds)
        {
            if (elapsedSeconds <= 0.0) return 0.0;
            if (elapsedSeconds >= DurationSeconds) return DistanceUnits;
            return SpeedUnitsPerSecond * elapsedSeconds;
        }
    }

    /// <summary>One-charge dash state machine, advanced once per 60 Hz tick.</summary>
    public sealed class DashState
    {
        private int _elapsedTicks;
        private bool _started;

        /// <summary>Cooldown multiplier (0.5 while Twin Seraphim is live,
        /// else 1). Gameplay syncs it each tick; duration/i-frames unchanged.</summary>
        public double CooldownScale { get; set; } = 1.0;

        public double EffectiveCooldownSeconds
        {
            get { return DashRules.CooldownSeconds * (CooldownScale > 0.0 ? CooldownScale : 1.0); }
        }

        public bool IsReady
        {
            get { return !_started || CombatClock.TicksToSeconds(_elapsedTicks) >= EffectiveCooldownSeconds - 1e-9; }
        }

        public bool IsDashing
        {
            get { return _started && DashRules.IsDashingAt(ElapsedSeconds); }
        }

        public bool IsInvulnerable
        {
            get { return _started && DashRules.IsInvulnerableAt(ElapsedSeconds); }
        }

        public double ElapsedSeconds
        {
            get { return _started ? CombatClock.TicksToSeconds(_elapsedTicks) : 0.0; }
        }

        public double CooldownRemainingSeconds
        {
            get
            {
                if (IsReady) return 0.0;
                return EffectiveCooldownSeconds - ElapsedSeconds;
            }
        }

        /// <summary>Distance this dash should have covered by now (for swept movement).</summary>
        public double DistanceCovered
        {
            get { return _started ? DashRules.DistanceAt(ElapsedSeconds) : 0.0; }
        }

        /// <summary>False = still on cooldown; the press belongs in the input buffer.</summary>
        public bool TryStart()
        {
            if (!IsReady) return false;
            _started = true;
            _elapsedTicks = 0;
            return true;
        }

        public void Tick()
        {
            if (_started && !IsReady) _elapsedTicks++;
            else if (_started) _started = false; // cooldown done; back to idle-ready
        }

        /// <summary>Death / sanctuary / scene change: dash ready, no i-frames carried over.</summary>
        public void Reset()
        {
            _started = false;
            _elapsedTicks = 0;
        }
    }
}
