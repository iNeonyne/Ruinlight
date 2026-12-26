// Dynamic quality / thermal ladder logic (pure C#, headless-tested).
// Order and invariants: eclipsia_game_dev/performance-and-packages.md.
// Degrade render scale -> cosmetic VFX -> shadows -> post -> VFX
// density -> FPS cap by panel divisor (120 Hz panel: 120 -> 60 -> 40,
// NEVER 90). Never reduce: 60 Hz sim tick, input polling/timestamp/
// buffer, interpolation, telegraph clarity/duration, enemy fairness,
// hit-feedback minimums. This class only DECIDES the step; applying
// render scale / caps is the integrator's wiring (bootstrap-owned).
using System.Collections.Generic;

namespace Eclipsia.Gameplay.Performance
{
    public enum QualityStep
    {
        Full = 0,
        RenderScaleDown = 1,
        CosmeticVfxDown = 2,
        ShadowsDown = 3,
        PostOff = 4,
        VfxDensityDown = 5,
        FpsCap60 = 6,   // panel divisor step (120 Hz panel)
        FpsCap40 = 7,   // last-resort thermal protection
    }

    public sealed class QualityLadder
    {
        public const float RenderScaleDefault = 0.85f;
        public const float RenderScaleFloor = 0.65f;
        public const float RenderScaleStep = 0.05f;
        /// <summary>Frames over budget (EMA) before stepping down, and
        /// cool frames before stepping back up. Asymmetric on purpose:
        /// protect fast, recover slow, never oscillate per frame.</summary>
        public const int HotFramesToStepDown = 60;    // 0.5 s at 120 FPS
        public const int CoolFramesToStepUp = 600;    // 5 s at 120 FPS

        private int _hotStreak;
        private int _coolStreak;

        public QualityStep Step { get; private set; }
        public int PanelHz { get; private set; }
        /// <summary>Every step change, oldest first ("Full->RenderScaleDown").
        /// Log to diagnostics; a ladder that stepped silently is a bug.</summary>
        public readonly List<string> StepLog = new List<string>();

        public QualityLadder(int panelHz)
        {
            PanelHz = panelHz > 0 ? panelHz : 120;
            Step = QualityStep.Full;
        }

        /// <summary>Panel-divisor FPS caps for a refresh rate. A cap
        /// that does not divide the panel presents unevenly and is
        /// never offered (no 90 on a 120 Hz panel).</summary>
        public static int[] FpsCapLadder(int panelHz)
        {
            switch (panelHz)
            {
                case 120: return new[] { 120, 60, 40 };
                case 90: return new[] { 90, 45, 30 };
                case 60: return new[] { 60, 30 };
                default:
                    // Unknown panel: full rate, then exact divisors only.
                    var caps = new List<int> { panelHz };
                    if (panelHz % 2 == 0) caps.Add(panelHz / 2);
                    if (panelHz % 3 == 0) caps.Add(panelHz / 3);
                    return caps.ToArray();
            }
        }

        public int CurrentFpsCap
        {
            get
            {
                int[] caps = FpsCapLadder(PanelHz);
                if (Step == QualityStep.FpsCap60)
                    return caps.Length > 1 ? caps[1] : caps[0];
                if (Step == QualityStep.FpsCap40)
                    return caps[caps.Length - 1];
                return caps[0];
            }
        }

        /// <summary>Render scale for the current step. Only the first
        /// step spends resolution, and only helps a GPU-bound frame;
        /// if the soak trace says CPU-bound, the integrator should
        /// skip straight past it (ForceStep) and cut submission/UI.</summary>
        public float CurrentRenderScale
        {
            get
            {
                return Step == QualityStep.Full ? 1.0f : RenderScaleDefault;
            }
        }

        /// <summary>Cosmetic particle cap for the step. Gameplay
        /// feedback and telegraphs are never cut by the ladder.</summary>
        public int CosmeticParticleCap
        {
            get
            {
                if (Step >= QualityStep.VfxDensityDown) return 75;
                if (Step >= QualityStep.CosmeticVfxDown) return 150;
                return PerformanceBudgets.MaxLiveParticlesNormal;
            }
        }

        // Fairness invariants, asserted by self-tests: the ladder has
        // no lever that touches these, at any step.
        public int SimHz { get { return 60; } }
        public int InputBufferMs { get { return 200; } }
        public int MaxTelegraphs { get { return PerformanceBudgets.MaxConcurrentTelegraphs; } }
        public int MaxLiveEnemies { get { return PerformanceBudgets.MaxLiveEnemies; } }

        /// <summary>Feed one rendered frame's work time. Returns true
        /// when the step changed (caller applies + logs the new step).</summary>
        public bool ObserveFrame(float workMs)
        {
            float budget = 1000f / CurrentFpsCap;
            // Judge work time against the sustained target, not the
            // vsync interval: a frame that only fits cold will miss
            // after soak.
            float threshold = Step == QualityStep.Full
                ? PerformanceBudgets.SustainedWorkMs120
                : budget * 0.8f;
            if (workMs > threshold)
            {
                _hotStreak++;
                _coolStreak = 0;
                if (_hotStreak >= HotFramesToStepDown
                    && Step < QualityStep.FpsCap40)
                {
                    SetStep(Step + 1);
                    _hotStreak = 0;
                    return true;
                }
            }
            else
            {
                _coolStreak++;
                _hotStreak = 0;
                if (_coolStreak >= CoolFramesToStepUp
                    && Step > QualityStep.Full)
                {
                    SetStep(Step - 1);
                    _coolStreak = 0;
                    return true;
                }
            }
            return false;
        }

        /// <summary>Explicit user battery mode / CPU-bound skip.
        /// Still bound by the same step order and fairness invariants.</summary>
        public void ForceStep(QualityStep step)
        {
            if (step < QualityStep.Full) step = QualityStep.Full;
            if (step > QualityStep.FpsCap40) step = QualityStep.FpsCap40;
            _hotStreak = 0;
            _coolStreak = 0;
            SetStep(step);
        }

        private void SetStep(QualityStep next)
        {
            if (next == Step) return;
            StepLog.Add(Step + "->" + next);
            Step = next;
        }
    }
}
