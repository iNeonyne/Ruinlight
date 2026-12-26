// Framework-free self-tests for streaming residency. Call RunAll() from
// an EditMode test, a debug menu, or any headless harness; empty = pass.
// Covers the level_design open-world gates: predictive load, hysteresis
// anti-thrash, epoch invalidation, activation budget, collision-before-
// active, pins, delta persistence across eviction, shared-dependency
// refcounts, and the seam-walk simulation (no stall, no view gap).
using System.Collections.Generic;

namespace Eclipsia.Core.Streaming
{
    public static class StreamingSelfTests
    {
        public static List<string> RunAll()
        {
            var failures = new List<string>();
            TestCellCoord(failures);
            TestConfigValidation(failures);
            TestPredictiveLoad(failures);
            TestHysteresisAndMinResidency(failures);
            TestEpochInvalidation(failures);
            TestActivationBudgetAndCollisionGate(failures);
            TestPins(failures);
            TestDeltaPersistence(failures);
            TestDependencyRefcounts(failures);
            TestSeamWalk(failures);
            return failures;
        }

        private static void Check(List<string> failures, string name, bool condition)
        {
            if (!condition) failures.Add(name);
        }

        private static StreamingManager NewManager(WorldDeltaStore deltas)
        {
            return new StreamingManager(new StreamingConfig(), deltas);
        }

        /// <summary>Drive a cell Requested -&gt; CollisionReady directly.</summary>
        private static void MakeReady(StreamingManager manager, CellCoord cell)
        {
            manager.MarkDataReady(cell, manager.Epoch);
            manager.MarkCollisionReady(cell);
        }

        private static void TestCellCoord(List<string> failures)
        {
            Check(failures, "origin cell", CellCoord.FromWorld(new Vec2(0f, 0f), 32f) == new CellCoord(0, 0));
            Check(failures, "east cell", CellCoord.FromWorld(new Vec2(32f, 0f), 32f) == new CellCoord(1, 0));
            Check(failures, "just west of origin is cell -1",
                CellCoord.FromWorld(new Vec2(-0.01f, -0.01f), 32f) == new CellCoord(-1, -1));
            Check(failures, "negative cell rect",
                new CellCoord(-1, -2).Rect(32f).X == -32f);
            Check(failures, "chebyshev diagonal neighbour",
                new CellCoord(0, 0).ChebyshevDistance(new CellCoord(1, 1)) == 1);
            string region;
            CellCoord parsed;
            Check(failures, "id roundtrip",
                CellCoord.TryParseId(new CellCoord(3, -2).ToId("west"), out region, out parsed)
                && region == "west" && parsed == new CellCoord(3, -2));
            Check(failures, "bad id refused", !CellCoord.TryParseId("west", out region, out parsed));
            Check(failures, "bad id numbers refused",
                !CellCoord.TryParseId("west:a,b", out region, out parsed));
        }

        private static void TestConfigValidation(List<string> failures)
        {
            Check(failures, "default config valid",
                new StreamingConfig().Validate().Count == 0);

            var noHysteresis = new StreamingConfig();
            noHysteresis.UnloadRadius = noHysteresis.LoadRadius;
            Check(failures, "unload<=load refused", noHysteresis.Validate().Count > 0);

            var thinOverlap = new StreamingConfig();
            thinOverlap.OverlapMargin = 4f;
            Check(failures, "overlap below camera+lookahead refused",
                thinOverlap.Validate().Count > 0);

            var tinyCells = new StreamingConfig();
            tinyCells.CellSize = 6f;
            tinyCells.OverlapMargin = 5f;
            Check(failures, "cells crossed faster than load latency refused",
                tinyCells.Validate().Count > 0);

            var blindRing = new StreamingConfig();
            blindRing.CellSize = 12f;
            blindRing.OverlapMargin = 11f;
            Check(failures, "ring not covering camera view refused",
                blindRing.Validate().Count > 0);

            var noBudget = new StreamingConfig();
            noBudget.ActivationBudgetPerTick = 0;
            Check(failures, "zero activation budget refused", noBudget.Validate().Count > 0);
        }

        private static void TestPredictiveLoad(List<string> failures)
        {
            var manager = NewManager(null);
            var pos = new Vec2(50f, 16f); // cell (1,0)
            HashSet<CellCoord> still = manager.ComputeDesired(pos, Vec2.Zero);
            Check(failures, "ring requested when standing",
                still.Contains(new CellCoord(2, 0)) && still.Count == 9);

            // At the default 32 u cell size the load ring already covers
            // the full 2 s prediction reach: prediction is margin for
            // faster traversal / smaller cells, and must never shrink or
            // skew the desired set. Desired always contains the path cell.
            HashSet<CellCoord> dashing = manager.ComputeDesired(
                new Vec2(63f, 16f), new Vec2(16.25f, 0f));
            Check(failures, "desired contains predicted path cell",
                dashing.Contains(CellCoord.FromWorld(new Vec2(63f + 16.64f, 16f), 32f)));

            // Where prediction bites: dense-area 16 u cells, 2.5 s horizon.
            // Ring around cell (1,0) reaches x<48; capped dash prediction
            // from x=31 reaches x=51.8, entering cell (3,0) in horizon.
            var dense = new StreamingConfig();
            dense.CellSize = 16f;
            dense.PredictSeconds = 2.5f;
            Check(failures, "dense config valid", dense.Validate().Count == 0);
            var denseManager = new StreamingManager(dense, null);
            var densePos = new Vec2(31f, 8f);
            HashSet<CellCoord> denseStill = denseManager.ComputeDesired(densePos, Vec2.Zero);
            Check(failures, "standing still does not request predicted cell",
                !denseStill.Contains(new CellCoord(3, 0)));
            HashSet<CellCoord> denseDash = denseManager.ComputeDesired(
                densePos, new Vec2(16.25f, 0f));
            Check(failures, "dash prediction requests cell ahead of ring",
                denseDash.Contains(new CellCoord(3, 0)));
            // Near the west edge of cell (1,0): capped westward reach
            // 17 - 20.8 = -3.8 enters cell (-1,0), outside the ring.
            HashSet<CellCoord> denseWest = denseManager.ComputeDesired(
                new Vec2(17f, 8f), new Vec2(-16.25f, 0f));
            Check(failures, "prediction follows velocity direction",
                denseWest.Contains(new CellCoord(-1, 0))
                && !denseWest.Contains(new CellCoord(3, 0)));
            HashSet<CellCoord> denseRun = denseManager.ComputeDesired(
                densePos, new Vec2(ElyraMetrics.RunSpeed, 0f));
            Check(failures, "run prediction stays within ring at this horizon",
                !denseRun.Contains(new CellCoord(3, 0)));

            // Tick issues Load commands for the whole desired set, current
            // cell first.
            List<StreamingCommand> commands = manager.Tick(0f, pos, Vec2.Zero);
            Check(failures, "tick loads desired ring", commands.Count == 9);
            Check(failures, "current cell loads first",
                commands[0].Kind == StreamingCommandKind.Load
                && commands[0].Cell == new CellCoord(1, 0));
        }

        private static void TestHysteresisAndMinResidency(List<string> failures)
        {
            var manager = NewManager(null);
            var home = new Vec2(16f, 16f);
            manager.Tick(0f, home, Vec2.Zero);
            for (int y = -1; y <= 1; y++)
                for (int x = -1; x <= 1; x++)
                    MakeReady(manager, new CellCoord(x, y));
            // Activate all (budget 2/tick -> several ticks).
            for (int i = 0; i < 6; i++) manager.Tick(0.1f * i, home, Vec2.Zero);
            Check(failures, "ring active at home", manager.ActiveCount == 9);

            // Step one cell east: west column leaves desired set but is
            // inside the hysteresis band -> deactivated, NOT unloaded.
            var east = new Vec2(48f, 16f);
            List<StreamingCommand> commands = manager.Tick(1f, east, Vec2.Zero);
            bool unloadedWest = false;
            foreach (StreamingCommand cmd in commands)
                if (cmd.Kind == StreamingCommandKind.Unload) unloadedWest = true;
            Check(failures, "hysteresis band prevents unload", !unloadedWest);
            Check(failures, "west column resident-inactive",
                manager.StateOf(new CellCoord(-1, 0)) == CellState.CollisionReady);

            // Pace the border for 600 ticks: zero loads/unloads of the
            // west column (no thrash), it reactivates from residency.
            int westLoads = 0, westUnloads = 0;
            for (int i = 0; i < 600; i++)
            {
                Vec2 p = (i % 60 < 30) ? home : east;
                foreach (StreamingCommand cmd in manager.Tick(1f + i * ElyraMetrics.SimStep, p, Vec2.Zero))
                {
                    if (cmd.Cell.X != -1) continue;
                    if (cmd.Kind == StreamingCommandKind.Load) westLoads++;
                    if (cmd.Kind == StreamingCommandKind.Unload) westUnloads++;
                }
            }
            Check(failures, "border pacing: no west reloads", westLoads == 0);
            Check(failures, "border pacing: no west unloads", westUnloads == 0);

            // Sprint far east before min residency: far cells stay.
            var far = new Vec2(16f + 32f * 6f, 16f);
            manager.Tick(2f, far, Vec2.Zero);
            Check(failures, "min residency blocks early eviction",
                manager.StateOf(new CellCoord(0, 0)) != CellState.Absent);
            // After min residency passes, distant cells evict.
            manager.Tick(100f, far, Vec2.Zero);
            Check(failures, "distant cell evicts after min residency",
                manager.StateOf(new CellCoord(0, 0)) == CellState.Absent);
        }

        private static void TestEpochInvalidation(List<string> failures)
        {
            var manager = NewManager(null);
            var home = new Vec2(16f, 16f);
            manager.Tick(0f, home, Vec2.Zero);
            int staleEpoch = manager.Epoch;
            Check(failures, "cell requested", manager.StateOf(new CellCoord(0, 0)) == CellState.Requested);

            List<StreamingCommand> cancels = manager.BumpEpoch();
            Check(failures, "epoch bump cancels in-flight loads", cancels.Count == 9);
            Check(failures, "cancelled cell absent",
                manager.StateOf(new CellCoord(0, 0)) == CellState.Absent);
            Check(failures, "stale completion rejected",
                !manager.MarkDataReady(new CellCoord(0, 0), staleEpoch));

            // Re-request under the new epoch; old-epoch completion still
            // rejected, new-epoch accepted, duplicate rejected.
            manager.Tick(1f, home, Vec2.Zero);
            Check(failures, "old epoch rejected after re-request",
                !manager.MarkDataReady(new CellCoord(0, 0), staleEpoch));
            Check(failures, "new epoch accepted",
                manager.MarkDataReady(new CellCoord(0, 0), manager.Epoch));
            Check(failures, "duplicate completion rejected",
                !manager.MarkDataReady(new CellCoord(0, 0), manager.Epoch));

            // Data that already arrived survives a later epoch bump.
            manager.BumpEpoch();
            Check(failures, "arrived data survives epoch bump",
                manager.StateOf(new CellCoord(0, 0)) == CellState.DataReady);
            Check(failures, "collision can still complete after bump",
                manager.MarkCollisionReady(new CellCoord(0, 0)));
        }

        private static void TestActivationBudgetAndCollisionGate(List<string> failures)
        {
            var manager = NewManager(null);
            var home = new Vec2(16f, 16f);
            manager.Tick(0f, home, Vec2.Zero);

            // Data-ready but no collision: never activates.
            manager.MarkDataReady(new CellCoord(0, 0), manager.Epoch);
            List<StreamingCommand> commands = manager.Tick(0.1f, home, Vec2.Zero);
            bool activated = false;
            foreach (StreamingCommand cmd in commands)
                if (cmd.Kind == StreamingCommandKind.Activate) activated = true;
            Check(failures, "no activation before collision-ready", !activated);
            Check(failures, "current cell not ready without collision",
                !manager.CurrentCellReady);

            // All 9 collision-ready: budget caps activations per tick and
            // the current cell goes first.
            manager.MarkCollisionReady(new CellCoord(0, 0));
            for (int y = -1; y <= 1; y++)
                for (int x = -1; x <= 1; x++)
                    if (x != 0 || y != 0) MakeReady(manager, new CellCoord(x, y));
            commands = manager.Tick(0.2f, home, Vec2.Zero);
            int activations = 0;
            CellCoord firstActivated = new CellCoord(99, 99);
            foreach (StreamingCommand cmd in commands)
            {
                if (cmd.Kind != StreamingCommandKind.Activate) continue;
                if (activations == 0) firstActivated = cmd.Cell;
                activations++;
            }
            Check(failures, "activation budget respected",
                activations == new StreamingConfig().ActivationBudgetPerTick);
            Check(failures, "current cell activates first",
                firstActivated == new CellCoord(0, 0));
            Check(failures, "current cell ready after activation",
                manager.CurrentCellReady);
        }

        private static void TestPins(List<string> failures)
        {
            var manager = NewManager(null);
            var sanctuary = new CellCoord(-5, 3);
            manager.SetPinned(sanctuary, true);
            var far = new Vec2(16f + 32f * 10f, 16f);
            manager.Tick(0f, far, Vec2.Zero);
            Check(failures, "pinned cell requested from afar",
                manager.StateOf(sanctuary) == CellState.Requested);
            MakeReady(manager, sanctuary);
            manager.Tick(100f, far, Vec2.Zero);
            Check(failures, "pinned cell never evicted",
                manager.StateOf(sanctuary) != CellState.Absent);
            manager.SetPinned(sanctuary, false);
            manager.Tick(200f, far, Vec2.Zero);
            Check(failures, "unpinned distant cell evicts",
                manager.StateOf(sanctuary) == CellState.Absent);
        }

        private static void TestDeltaPersistence(List<string> failures)
        {
            var deltas = new WorldDeltaStore();
            var manager = NewManager(deltas);
            var home = new Vec2(16f, 16f);
            manager.Tick(0f, home, Vec2.Zero);
            MakeReady(manager, new CellCoord(0, 0));

            Check(failures, "record collected",
                deltas.Record("west/crystal_shard_07", new CellCoord(0, 0),
                    DeltaKind.Collected, 0));
            Check(failures, "invalid entity id refused",
                !deltas.Record("West Bad ID!", new CellCoord(0, 0),
                    DeltaKind.Collected, 0));
            Check(failures, "collected visible", deltas.Has(
                "west/crystal_shard_07", DeltaKind.Collected));

            // Unflushed delta pins the cell against eviction, however far
            // away and however long ago it loaded.
            var far = new Vec2(16f + 32f * 10f, 16f);
            manager.Tick(100f, far, Vec2.Zero);
            Check(failures, "unflushed delta blocks eviction",
                manager.StateOf(new CellCoord(0, 0)) != CellState.Absent);

            string saved = deltas.Flush();
            manager.Tick(101f, far, Vec2.Zero);
            Check(failures, "flushed cell evicts",
                manager.StateOf(new CellCoord(0, 0)) == CellState.Absent);

            // Reload the cell later: the delta still applies, the reward
            // does not respawn.
            manager.Tick(102f, home, Vec2.Zero);
            MakeReady(manager, new CellCoord(0, 0));
            List<WorldDelta> forCell = deltas.ForCell(new CellCoord(0, 0));
            Check(failures, "delta survives evict/reload",
                forCell.Count == 1 && forCell[0].Kind == DeltaKind.Collected);

            // Serialise/deserialise roundtrip is byte-stable.
            var restored = new WorldDeltaStore();
            string error;
            Check(failures, "deserialize ok", restored.TryDeserialize(saved, out error));
            Check(failures, "roundtrip byte-stable", restored.Serialize() == saved);
            Check(failures, "restored delta present",
                restored.Has("west/crystal_shard_07", DeltaKind.Collected));

            // Newer format refused, malformed refused, contents untouched.
            Check(failures, "newer format refused",
                !restored.TryDeserialize("eclipsia-deltas v99\n", out error));
            Check(failures, "malformed line refused",
                !restored.TryDeserialize("eclipsia-deltas v1\ngarbage\n", out error));
            Check(failures, "failed load leaves store intact",
                restored.Has("west/crystal_shard_07", DeltaKind.Collected));
        }

        private static void TestDependencyRefcounts(List<string> failures)
        {
            var manager = NewManager(null);
            manager.DeclareDependencies(new CellCoord(0, 0),
                new[] { "atlas/west_ground", "mat/marble" });
            manager.DeclareDependencies(new CellCoord(1, 0),
                new[] { "atlas/west_ground" });
            var home = new Vec2(16f, 16f);
            manager.Tick(0f, home, Vec2.Zero);
            Check(failures, "shared dep refcounted per resident cell",
                manager.DependencyRefCount("atlas/west_ground") == 2);
            Check(failures, "unshared dep counted once",
                manager.DependencyRefCount("mat/marble") == 1);

            MakeReady(manager, new CellCoord(0, 0));
            MakeReady(manager, new CellCoord(1, 0));
            var far = new Vec2(16f + 32f * 10f, 16f);
            manager.Tick(100f, far, Vec2.Zero);
            Check(failures, "eviction releases deps",
                manager.DependencyRefCount("atlas/west_ground") == 0
                && manager.DependencyRefCount("mat/marble") == 0);

            // Epoch cancel also releases.
            manager.Tick(101f, home, Vec2.Zero);
            Check(failures, "re-request re-acquires deps",
                manager.DependencyRefCount("atlas/west_ground") == 2);
            manager.BumpEpoch();
            Check(failures, "cancel releases deps",
                manager.DependencyRefCount("atlas/west_ground") == 0);
        }

        private static void TestSeamWalk(List<string> failures)
        {
            SeamWalkReport report = StreamingSimulation.RunSeamWalk(new StreamingConfig());
            Check(failures, "seam walk: no stall ticks (got " + report.StallTicks + ")",
                report.StallTicks == 0);
            Check(failures, "seam walk: no view-gap ticks (got " + report.ViewGapTicks + ")",
                report.ViewGapTicks == 0);
            Check(failures, "seam walk: activation budget held",
                report.MaxActivationsInTick <= new StreamingConfig().ActivationBudgetPerTick);
            Check(failures, "seam walk: residency bounded (max " + report.MaxResident + ")",
                report.MaxResident <= 30);
            Check(failures, "seam walk: cells actually streamed",
                report.LoadCommands > 40 && report.UnloadCommands > 10);
            // Teleport recovery: data+collision latency plus a few budget
            // ticks, well under 2 s. Adapter keeps the player in a
            // transition until CurrentCellReady; this bounds that wait.
            Check(failures, "seam walk: teleport recovers (ticks "
                + report.TeleportRecoveryTicks + ")",
                report.TeleportRecoveryTicks > 0 && report.TeleportRecoveryTicks < 120);
        }
    }
}
