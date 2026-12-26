// Framework-free self-tests for performance budgets, quality
// ladder, frame stats, cell-build scheduler and the pool reset
// contract (fake item; real GameObject pools are covered by
// PoolStateEqualitySelfTest in EditMode). Empty = pass. No
// UnityEngine: must stay compilable in run_self_tests.sh phase 2.
using System.Collections.Generic;

namespace Eclipsia.Gameplay.Performance
{
    public static class PerformanceSelfTests
    {
        public static List<string> RunAll()
        {
            var failures = new List<string>();
            BudgetTable(failures);
            ParticleAdmission(failures);
            LadderDivisorsAndFairness(failures);
            LadderStepsDownAndRecovers(failures);
            FrameStatsPercentiles(failures);
            SchedulerSlicesAndEpoch(failures);
            PoolResetContractFake(failures);
            return failures;
        }

        private static void Check(List<string> f, string name, bool ok)
        {
            if (!ok) f.Add(name);
        }

        private static void BudgetTable(List<string> f)
        {
            List<string> errors = PerformanceBudgets.Validate();
            for (int i = 0; i < errors.Count; i++)
                f.Add("budget table: " + errors[i]);
            Check(f, "32u cell is 1024 ground tiles",
                PerformanceBudgets.GroundTilesPerCell == 1024);
            // Worst authored cell C2,2 after ground merge:
            // <=2 merged ground + 160 prop renderers.
            Check(f, "worst cell node estimate after ground merge",
                PerformanceBudgets.EstimateCellNodes(160, 0) == 162);
            Check(f, "worst cell spreads over 2 frames at 128/frame",
                PerformanceBudgets.CellBuildFrames(162) == 2);
            Check(f, "empty cell build takes 0 frames",
                PerformanceBudgets.CellBuildFrames(0) == 0);
            // Renderer budget: merged ground keeps even the worst-case
            // 3x3 ring (every cell at worst prop count) under 2000.
            Check(f, "merged ground fits renderer budget worst case",
                PerformanceBudgets.EstimateActiveRenderersWorstCase(160)
                    == 1458
                && PerformanceBudgets.EstimateActiveRenderersWorstCase(160)
                    <= PerformanceBudgets.MaxActiveRenderers);
            Check(f, "merged ground per ring is <=18 renderers",
                PerformanceBudgets.MaxActiveCells
                    * PerformanceBudgets.MaxGroundRenderersPerCell == 18);
        }

        private static void ParticleAdmission(List<string> f)
        {
            Check(f, "cosmetic admitted under normal cap",
                PerformanceBudgets.AdmitParticles(200, 100, true, false));
            Check(f, "cosmetic refused over normal cap even at peak moment",
                !PerformanceBudgets.AdmitParticles(250, 100, true, true));
            Check(f, "gameplay peak allowance only when peakAllowed",
                PerformanceBudgets.AdmitParticles(450, 50, false, true)
                && !PerformanceBudgets.AdmitParticles(450, 50, false, false));
            Check(f, "per-emitter cap enforced",
                !PerformanceBudgets.AdmitParticles(0, 101, false, true));
            Check(f, "negative request refused",
                !PerformanceBudgets.AdmitParticles(0, -1, false, true));
        }

        private static void LadderDivisorsAndFairness(List<string> f)
        {
            int[] caps120 = QualityLadder.FpsCapLadder(120);
            Check(f, "120Hz ladder is 120/60/40",
                caps120.Length == 3 && caps120[0] == 120
                && caps120[1] == 60 && caps120[2] == 40);
            bool has90 = false;
            for (int i = 0; i < caps120.Length; i++)
                if (caps120[i] == 90) has90 = true;
            Check(f, "never 90 FPS on a 120Hz panel", !has90);
            int[] caps90 = QualityLadder.FpsCapLadder(90);
            Check(f, "90Hz ladder is 90/45/30",
                caps90.Length == 3 && caps90[1] == 45 && caps90[2] == 30);

            var ladder = new QualityLadder(120);
            for (int step = 0; step <= (int)QualityStep.FpsCap40; step++)
            {
                ladder.ForceStep((QualityStep)step);
                Check(f, "sim stays 60Hz at step " + step, ladder.SimHz == 60);
                Check(f, "input buffer stays 200ms at step " + step,
                    ladder.InputBufferMs == 200);
                Check(f, "telegraph cap stays 3 at step " + step,
                    ladder.MaxTelegraphs == 3);
                Check(f, "enemy cap stays 6 at step " + step,
                    ladder.MaxLiveEnemies == 6);
            }
            ladder.ForceStep(QualityStep.FpsCap60);
            Check(f, "FpsCap60 step caps at 60 on 120Hz panel",
                ladder.CurrentFpsCap == 60);
            ladder.ForceStep(QualityStep.FpsCap40);
            Check(f, "FpsCap40 step caps at 40 on 120Hz panel",
                ladder.CurrentFpsCap == 40);
            Check(f, "cosmetic cap shrinks before fps cap",
                new QualityLadder(120).CosmeticParticleCap
                    == PerformanceBudgets.MaxLiveParticlesNormal);
        }

        private static void LadderStepsDownAndRecovers(List<string> f)
        {
            var ladder = new QualityLadder(120);
            bool changed = false;
            for (int i = 0; i < QualityLadder.HotFramesToStepDown; i++)
                changed |= ladder.ObserveFrame(9f); // over sustained target
            Check(f, "hot streak steps down once",
                changed && ladder.Step == QualityStep.RenderScaleDown);
            Check(f, "step change is logged", ladder.StepLog.Count == 1);
            for (int i = 0; i < QualityLadder.CoolFramesToStepUp; i++)
                ladder.ObserveFrame(3f);
            Check(f, "cool streak recovers upward",
                ladder.Step == QualityStep.Full && ladder.StepLog.Count == 2);
            // A single hitch must not step the ladder.
            var calm = new QualityLadder(120);
            calm.ObserveFrame(40f);
            Check(f, "single hitch does not step down",
                calm.Step == QualityStep.Full);
        }

        private static void FrameStatsPercentiles(List<string> f)
        {
            var stats = new FrameStats(100);
            Check(f, "empty stats are unproven (-1), never zero",
                stats.Percentile(50f) == -1f && stats.Worst == -1f);
            for (int i = 1; i <= 100; i++) stats.Record(i * 0.1f); // 0.1..10 ms
            Check(f, "p50 of 0.1..10ms is 5.0",
                System.Math.Abs(stats.Percentile(50f) - 5.0f) < 0.001f);
            Check(f, "p95 of 0.1..10ms is 9.5",
                System.Math.Abs(stats.Percentile(95f) - 9.5f) < 0.001f);
            Check(f, "worst is 10ms",
                System.Math.Abs(stats.Worst - 10f) < 0.001f);
            Check(f, "missed 8.33ms refresh count is 17",
                stats.MissedRefreshCount(PerformanceBudgets.FrameMs120) == 17);
            Check(f, "hitch census over 2x8.33ms is 0",
                stats.HitchCount(PerformanceBudgets.FrameMs120) == 0);
            stats.Record(25f);
            Check(f, "25ms frame is a hitch",
                stats.HitchCount(PerformanceBudgets.FrameMs120) == 1);
            // Ring wraps: capacity bounds memory, count saturates.
            var ring = new FrameStats(16);
            for (int i = 0; i < 100; i++) ring.Record(1f);
            Check(f, "ring count saturates at capacity", ring.Count == 16);
        }

        private static void SchedulerSlicesAndEpoch(List<string> f)
        {
            var scheduler = new CellBuildScheduler();
            var completed = new List<CellBuildJob>();
            Check(f, "enqueue worst cell",
                scheduler.Enqueue(2, 2, scheduler.Epoch, 1184, 0));
            Check(f, "duplicate cell+epoch deduped",
                !scheduler.Enqueue(2, 2, scheduler.Epoch, 1184, 0));
            Check(f, "stale epoch refused",
                !scheduler.Enqueue(0, 0, scheduler.Epoch + 1, 100, 1));
            int frames = 0;
            while (scheduler.QueuedJobs > 0 && frames < 100)
            {
                int granted = scheduler.RunSlice(
                    PerformanceBudgets.CellBuildNodesPerFrame, completed);
                Check(f, "slice never exceeds node budget",
                    granted <= PerformanceBudgets.CellBuildNodesPerFrame);
                frames++;
            }
            Check(f, "1184 nodes spread over 10 slices", frames == 10);
            Check(f, "completed job reported once", completed.Count == 1
                && completed[0].Complete);

            // Nearest first: priority 0 completes before priority 2.
            var ordered = new CellBuildScheduler();
            ordered.Enqueue(3, 3, ordered.Epoch, 10, 2);
            ordered.Enqueue(2, 2, ordered.Epoch, 10, 0);
            var done = new List<CellBuildJob>();
            ordered.RunSlice(10, done);
            Check(f, "nearest cell builds first",
                done.Count == 1 && done[0].CellX == 2);

            // Epoch bump drops stale work, never builds it late.
            var stale = new CellBuildScheduler();
            stale.Enqueue(1, 1, stale.Epoch, 500, 0);
            Check(f, "epoch bump drops queued jobs",
                stale.BumpEpoch() == 1 && stale.QueuedJobs == 0);
            Check(f, "cancel removes queued job",
                stale.Enqueue(1, 1, stale.Epoch, 500, 0)
                && stale.Cancel(1, 1) && stale.QueuedJobs == 0);
        }

        // Fake pooled item proving the reset contract pattern that
        // PooledSpriteNode/PooledMeshNode implement for real.
        private sealed class FakePooledItem : IPoolResettable, IPoolStateSnapshot
        {
            public float Timer;
            public string TargetRef;
            public int Subscriptions;
            public float Alpha = 1f;
            public float Scale = 1f;

            public void ResetForPool()
            {
                Timer = 0f;
                TargetRef = null;
                Subscriptions = 0;
                Alpha = 1f;
                Scale = 1f;
            }

            public string DescribePoolState()
            {
                return "timer=" + Timer + " target=" + (TargetRef ?? "null")
                    + " subs=" + Subscriptions + " alpha=" + Alpha
                    + " scale=" + Scale;
            }
        }

        private static void PoolResetContractFake(List<string> f)
        {
            var fresh = new FakePooledItem();
            var item = new FakePooledItem();
            // Spawn -> dirty -> release (reset) -> spawn.
            item.Timer = 2.5f;
            item.TargetRef = "elyra";
            item.Subscriptions = 3;
            item.Alpha = 0.25f;
            item.Scale = 4f;
            item.ResetForPool();
            string drift = PoolContract.CheckStateEquality(fresh, item);
            Check(f, "spawn-release-spawn state equality"
                     + (drift == null ? "" : ": " + drift), drift == null);
            // A reset that forgets a field must be caught.
            item.Timer = 1f;
            Check(f, "state drift is detected",
                PoolContract.CheckStateEquality(fresh, item) != null);
        }
    }
}
