// Framework-free self-tests for performance budgets, quality
// ladder, frame stats, cell-build scheduler and the pool reset
// contract (fake item; real GameObject pools are covered by
// PoolStateEqualitySelfTest in EditMode). Empty = pass. No
// UnityEngine: must stay compilable in run_self_tests.sh phase 2.
using System;
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Streaming;
using Eclipsia.Data;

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
            SchedulerGrants(failures);
            BroadphaseEquivalenceWest(failures);
            StreamingTickIntoEquivalenceAndAlloc(failures);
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


        private static void SchedulerGrants(List<string> f)
        {
            var scheduler = new CellBuildScheduler();
            scheduler.Enqueue(0, 0, scheduler.Epoch, 200, 0);
            scheduler.Enqueue(1, 0, scheduler.Epoch, 200, 1);
            var completed = new List<CellBuildJob>();
            var grants = new List<CellBuildGrant>();
            int total = scheduler.RunSlice(128, completed, grants);
            Check(f, "grant slice total is the budget", total == 128);
            Check(f, "grant goes to nearest job first",
                grants.Count == 1 && grants[0].CellX == 0
                && grants[0].Nodes == 128);
            total = scheduler.RunSlice(128, completed, grants);
            int grantSum = 0;
            for (int i = 0; i < grants.Count; i++) grantSum += grants[i].Nodes;
            Check(f, "grants sum to slice total across jobs",
                total == 128 && grantSum == 128 && grants.Count == 2
                && completed.Count == 1);
        }

        // Deterministic LCG so equivalence walks are reproducible.
        private struct Lcg
        {
            public uint State;
            public float Next(float min, float max)
            {
                State = State * 1664525u + 1013904223u;
                float t = (State >> 8) / 16777216f;
                return min + t * (max - min);
            }
        }

        /// <summary>Broadphase pruning must never change a result:
        /// collision/height/LOS over the real West sets compared
        /// against brute-force scans of the same lists, plus
        /// candidate-count evidence that pruning actually prunes.</summary>
        private static void BroadphaseEquivalenceWest(List<string> f)
        {
            LevelDef level = WestMapLevel.Build();
            var collision = new CollisionWorld();
            var heights = new HeightField();
            for (int i = 0; i < level.Terraces.Count; i++)
                heights.AddTerrace(level.Terraces[i]);
            for (int i = 0; i < level.Stairs.Count; i++)
                heights.AddStair(level.Stairs[i]);
            for (int i = 0; i < level.Props.Count; i++)
            {
                PropDef prop = level.Props[i];
                if (prop.Blocking)
                    collision.Add(new Blocker(prop.Id, prop.Footprint,
                        prop.Band, prop.Tall));
            }
            LineOfSightWorld los = LevelLineOfSight.Build(level);
            Check(f, "west blocker set is large enough to prune",
                collision.Blockers.Count > 200);
            Check(f, "west occluder set is large enough to prune",
                los.Occluders.Count > 80);

            var rng = new Lcg { State = 1234567u };
            Rect2 b = level.GroundBounds;
            int collisionCandidates = 0, losCandidates = 0, samples = 0;
            int mismatches = 0;
            for (int i = 0; i < 400; i++)
            {
                var p = new Vec2(rng.Next(b.X, b.MaxX), rng.Next(b.Y, b.MaxY));
                var q = new Vec2(p.X + rng.Next(-8f, 8f),
                                 p.Y + rng.Next(-8f, 8f));
                int band = i % 3;

                // Height: brute first-stair / max-terrace.
                float bruteHeight = -999f;
                for (int j = 0; j < level.Stairs.Count; j++)
                    if (level.Stairs[j].Rect.Contains(p))
                    { bruteHeight = level.Stairs[j].HeightAt(p); break; }
                if (bruteHeight < -900f)
                {
                    int bb = 0;
                    for (int j = 0; j < level.Terraces.Count; j++)
                        if (level.Terraces[j].Rect.Contains(p)
                            && level.Terraces[j].Band > bb)
                            bb = level.Terraces[j].Band;
                    bruteHeight = bb;
                }
                if (Math.Abs(heights.HeightAt(p) - bruteHeight) > 1e-6f)
                    mismatches++;
                bool bruteStair = false;
                for (int j = 0; j < level.Stairs.Count; j++)
                    if (level.Stairs[j].Rect.Contains(p)) bruteStair = true;
                if (heights.IsOnStair(p) != bruteStair) mismatches++;

                // Collision IsFree + Move vs brute axis sweep.
                var box = new Rect2(p.X - ElyraMetrics.FootWidth * 0.5f,
                    p.Y - ElyraMetrics.FootDepth * 0.5f,
                    ElyraMetrics.FootWidth, ElyraMetrics.FootDepth);
                bool bruteFree = true;
                for (int j = 0; j < collision.Blockers.Count; j++)
                {
                    Blocker bl = collision.Blockers[j];
                    if (bl.BlocksBand(band) && box.Overlaps(bl.Footprint))
                        bruteFree = false;
                }
                if (collision.IsFree(p, band) != bruteFree) mismatches++;
                collisionCandidates += collision.LastQueryCandidateCount;

                Vec2 delta = new Vec2(rng.Next(-0.4f, 0.4f),
                                      rng.Next(-0.4f, 0.4f));
                Vec2 moved = collision.Move(p, delta, band);
                Vec2 bruteMoved = BruteMove(collision, p, delta, band);
                if (Math.Abs(moved.X - bruteMoved.X) > 1e-6f
                    || Math.Abs(moved.Y - bruteMoved.Y) > 1e-6f)
                    mismatches++;

                // LOS vs brute scan (same narrowphase, no pruning).
                LineOfSightResult fast = los.Query(p, 1.1f, q, 1.1f);
                losCandidates += los.LastQueryCandidateCount;
                LineOfSightResult brute = BruteLos(los, p, 1.1f, q, 1.1f);
                if (fast.Blocked != brute.Blocked
                    || Math.Abs(fast.ClipFraction - brute.ClipFraction) > 1e-6f
                    || fast.BlockerId != brute.BlockerId)
                    mismatches++;
                samples++;
            }
            Check(f, "broadphase results identical to brute force ("
                + samples + " samples)", mismatches == 0);
            float avgCollision = collisionCandidates / (float)samples;
            float avgLos = losCandidates / (float)samples;
            Check(f, "collision candidates prune hard (avg "
                + avgCollision.ToString("0.0") + " of "
                + collision.Blockers.Count + ")",
                avgCollision < collision.Blockers.Count * 0.25f);
            Check(f, "LOS candidates prune hard (avg "
                + avgLos.ToString("0.0") + " of "
                + los.Occluders.Count + ")",
                avgLos < los.Occluders.Count * 0.5f);

            // Find is O(1) dictionary now; gate toggle still works.
            Blocker gate = collision.Find(Gate1ALevel.ResonanceGateId);
            Check(f, "collision Find by id", gate != null);
            Check(f, "LOS SetEnabled by id",
                los.SetEnabled(Gate1ALevel.ResonanceGateId, false)
                && !los.Find(Gate1ALevel.ResonanceGateId).Enabled);
            los.SetEnabled(Gate1ALevel.ResonanceGateId, true);
        }

        private static Vec2 BruteMove(CollisionWorld world, Vec2 from,
                                      Vec2 delta, int band)
        {
            Vec2 pos = from;
            Vec2 tryX = new Vec2(pos.X + delta.X, pos.Y);
            if (BruteAxisFree(world, pos, tryX, band)) pos = tryX;
            Vec2 tryY = new Vec2(pos.X, pos.Y + delta.Y);
            if (BruteAxisFree(world, pos, tryY, band)) pos = tryY;
            return pos;
        }

        private static bool BruteAxisFree(CollisionWorld world, Vec2 from,
                                          Vec2 to, int band)
        {
            var startBox = new Rect2(from.X - ElyraMetrics.FootWidth * 0.5f,
                from.Y - ElyraMetrics.FootDepth * 0.5f,
                ElyraMetrics.FootWidth, ElyraMetrics.FootDepth);
            var endBox = new Rect2(to.X - ElyraMetrics.FootWidth * 0.5f,
                to.Y - ElyraMetrics.FootDepth * 0.5f,
                ElyraMetrics.FootWidth, ElyraMetrics.FootDepth);
            var swept = new Rect2(
                Math.Min(startBox.X, endBox.X), Math.Min(startBox.Y, endBox.Y),
                Math.Max(startBox.MaxX, endBox.MaxX) - Math.Min(startBox.X, endBox.X),
                Math.Max(startBox.MaxY, endBox.MaxY) - Math.Min(startBox.Y, endBox.Y));
            for (int i = 0; i < world.Blockers.Count; i++)
            {
                Blocker bl = world.Blockers[i];
                if (!bl.BlocksBand(band)) continue;
                if (startBox.Overlaps(bl.Footprint)) continue;
                if (swept.Overlaps(bl.Footprint)) return false;
            }
            return true;
        }

        private static LineOfSightResult BruteLos(LineOfSightWorld world,
            Vec2 origin, float originHeight, Vec2 target, float targetHeight)
        {
            // Independent re-derivation via dense sampling is too
            // coarse for clip fractions; instead verify the fast
            // result's blocker truly blocks and no earlier occluder
            // does, by scanning all occluders with the public
            // geometry contract (segment-rect slab clip).
            var result = new LineOfSightResult
            {
                Blocked = false, ClipFraction = 1f, BlockerId = null
            };
            Vec2 delta = target - origin;
            if (delta.LengthSquared < 1e-12f) return result;
            int bestIndex = -1;
            for (int i = 0; i < world.Occluders.Count; i++)
            {
                Occluder o = world.Occluders[i];
                if (!o.Enabled) continue;
                if (o.Footprint.Contains(origin)
                    || o.Footprint.Contains(target)) continue;
                float tEnter = 0f, tExit = 1f;
                if (!ClipAxis(origin.X, delta.X, o.Footprint.X,
                        o.Footprint.MaxX, ref tEnter, ref tExit)) continue;
                if (!ClipAxis(origin.Y, delta.Y, o.Footprint.Y,
                        o.Footprint.MaxY, ref tEnter, ref tExit)) continue;
                if (tExit - tEnter <= 1e-4f) continue;
                float hEnter = originHeight + (targetHeight - originHeight) * tEnter;
                float hExit = originHeight + (targetHeight - originHeight) * tExit;
                if (Math.Min(hEnter, hExit) >= o.TopHeight - 1e-4f) continue;
                if (Math.Max(hEnter, hExit) <= o.BaseHeight + 1e-4f) continue;
                if (!result.Blocked || tEnter < result.ClipFraction
                    || (tEnter == result.ClipFraction && i < bestIndex))
                {
                    result.Blocked = true;
                    result.ClipFraction = tEnter;
                    result.BlockerId = o.Id;
                    bestIndex = i;
                }
            }
            return result;
        }

        private static bool ClipAxis(float start, float direction,
            float min, float max, ref float tEnter, ref float tExit)
        {
            if (Math.Abs(direction) < 1e-9f)
                return start > min && start < max;
            float t1 = (min - start) / direction;
            float t2 = (max - start) / direction;
            if (t1 > t2) { float swap = t1; t1 = t2; t2 = swap; }
            if (t1 > tEnter) tEnter = t1;
            if (t2 < tExit) tExit = t2;
            return tEnter <= tExit;
        }

        /// <summary>TickInto must emit byte-identical commands to
        /// Tick over a walk, counters must match a brute state
        /// scan, and steady-state ticks must allocate ~0 B.</summary>
        private static void StreamingTickIntoEquivalenceAndAlloc(
            List<string> f)
        {
            var config = new StreamingConfig();
            var a = new StreamingManager(config, null);
            var b = new StreamingManager(new StreamingConfig(), null);
            var buffer = new List<StreamingCommand>();
            bool identical = true;
            float now = 0f;
            // Walk east across several cells, completing loads
            // instantly in both managers via the same reports.
            for (int tick = 0; tick < 600; tick++)
            {
                now += ElyraMetrics.SimStep;
                var pos = new Vec2(-40f + tick * 0.09f, (tick % 120) * 0.05f - 3f);
                var vel = new Vec2(5.2f, 0.5f);
                List<StreamingCommand> cmdsA = a.Tick(now, pos, vel);
                b.TickInto(now, pos, vel, buffer);
                if (cmdsA.Count != buffer.Count) identical = false;
                else
                    for (int i = 0; i < cmdsA.Count; i++)
                        if (cmdsA[i].Kind != buffer[i].Kind
                            || cmdsA[i].Cell != buffer[i].Cell
                            || cmdsA[i].Epoch != buffer[i].Epoch)
                            identical = false;
                CompleteLoads(a, cmdsA);
                CompleteLoads(b, buffer);
                if (a.ResidentCount != b.ResidentCount
                    || a.ActiveCount != b.ActiveCount)
                    identical = false;
            }
            Check(f, "TickInto commands identical to Tick over 600-tick walk",
                identical);

            // Counters vs brute scan of a cell grid.
            int bruteResident = 0, bruteActive = 0;
            for (int y = -4; y <= 4; y++)
            for (int x = -4; x <= 4; x++)
            {
                CellState state = b.StateOf(new CellCoord(x, y));
                if (state != CellState.Absent) bruteResident++;
                if (state == CellState.Active) bruteActive++;
            }
            Check(f, "resident/active counters match brute scan ("
                + b.ResidentCount + "/" + b.ActiveCount + ")",
                b.ResidentCount == bruteResident
                && b.ActiveCount == bruteActive);

            // Steady-state allocation: stationary ticks after warmup.
            var posStill = new Vec2(10f, 10f);
            for (int i = 0; i < 120; i++)
            {
                now += ElyraMetrics.SimStep;
                b.TickInto(now, posStill, Vec2.Zero, buffer);
                CompleteLoads(b, buffer);
            }
            long before = GC.GetAllocatedBytesForCurrentThread();
            for (int i = 0; i < 600; i++)
            {
                now += ElyraMetrics.SimStep;
                b.TickInto(now, posStill, Vec2.Zero, buffer);
            }
            long allocated = GC.GetAllocatedBytesForCurrentThread() - before;
            Check(f, "steady-state TickInto allocates ~0 B ("
                + allocated + " B / 600 ticks)", allocated < 1024);
        }

        private static void CompleteLoads(StreamingManager manager,
                                          List<StreamingCommand> commands)
        {
            // Copy: MarkDataReady does not mutate the list, but the
            // caller reuses buffer next tick.
            for (int i = 0; i < commands.Count; i++)
            {
                if (commands[i].Kind != StreamingCommandKind.Load) continue;
                if (manager.MarkDataReady(commands[i].Cell, commands[i].Epoch))
                    manager.MarkCollisionReady(commands[i].Cell);
            }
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
