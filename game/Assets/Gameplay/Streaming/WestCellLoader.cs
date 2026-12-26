using System.Collections.Generic;
using System.Diagnostics;
using Eclipsia.Core.Streaming;
using Eclipsia.Data;
using Eclipsia.Gameplay.Performance;
using UnityEngine;

namespace Eclipsia.Gameplay.Streaming
{
    /// <summary>
    /// Greybox ICellLoader over a CellPartition of an authored level:
    /// residency-driven activation of cell visuals. Load queues a
    /// sliced visual build under a per-cell root GameObject
    /// (inactive); Activate shows the root, Deactivate hides it,
    /// Unload/CancelLoad return pooled nodes and destroy the root.
    ///
    /// Performance wiring (this ticket): builds are no longer
    /// synchronous inside Load. Each cell's build is planned by
    /// GreyboxLevelBuilder.BeginCellVisuals and driven through
    /// CellBuildScheduler, one slice of
    /// PerformanceBudgets.CellBuildNodesPerFrame work units per
    /// Pump (60 Hz sim tick — stricter than the per-rendered-frame
    /// budget), in the manager's nearest-first Load order. Several
    /// Load commands in one tick therefore queue instead of
    /// spiking, and a cancelled cell's partial build is discarded
    /// (pooled nodes returned) and never shown: DataReady is
    /// reported only when the build is complete AND the simulated
    /// data latency has elapsed, so a partial cell can never
    /// activate. Prop/shadow/diamond/cliff nodes come from
    /// PerformancePoolHost pools in play mode (bootstrap sets the
    /// host) and are returned on unload/cancel; merged-ground
    /// meshes are freed by their owner on root destroy, cliff/
    /// diamond meshes are shared from bounded caches.
    ///
    /// Honest scope: this is NOT Addressables and NOT memory streaming.
    /// The whole level's authored data (and, once built, every resident
    /// cell's GameObjects) stays in memory; only visibility follows
    /// residency, and load latency is simulated with the same fixed
    /// deterministic delays as FakeCellLoader so activation pacing and
    /// epoch/cancel behaviour match the headless proof. Where an
    /// Addressable cell scene exists, AddressableCellLoaderCore owns
    /// the cell and this loader is only its fallback.
    ///
    /// Collision/heightfield are global and persistent (built once from
    /// the whole level by the integrator) and are never built or torn
    /// down here. MarkCollisionReady therefore asserts that global
    /// collision already exists; wiring this loader without building
    /// global collision first would report solid ground that is not
    /// there.
    ///
    /// Cells outside the partition (the manager's load ring reaches past
    /// the map edge) are empty cells: they complete data/collision
    /// readiness on the same schedule with no root built, so ViewReady
    /// at the map edge is not blocked by content that does not exist.
    /// </summary>
    public sealed class WestCellLoader : ICellLoader
    {
        private struct Pending
        {
            public float DueAt;
            public CellCoord Cell;
            public int Epoch;
            public bool IsCollision;
        }

        private sealed class CellRecord
        {
            public GameObject Root;
            public GreyboxLevelBuilder.CellVisualBuildJob Job;
            public int Epoch;
            public bool BuildComplete;
            public int Slices;
            public double BuildMs;
        }

        private readonly Dictionary<CellCoord, LevelDef> _partition;
        private readonly Transform _parent;
        private readonly IList<ZoneDef> _sourceZones;
        private readonly Dictionary<CellCoord, CellRecord> _cells =
            new Dictionary<CellCoord, CellRecord>();
        private readonly HashSet<CellCoord> _live = new HashSet<CellCoord>();
        private readonly List<Pending> _pending = new List<Pending>();
        private readonly CellBuildScheduler _scheduler = new CellBuildScheduler();
        private readonly List<CellBuildJob> _completedJobs =
            new List<CellBuildJob>();
        private readonly List<CellBuildGrant> _grants =
            new List<CellBuildGrant>();
        private readonly Stopwatch _sliceWatch = new Stopwatch();
        private int _nextPriority;
        private float _now;

        /// <summary>Simulated latencies, fixed (no jitter) so greybox
        /// runs are deterministic; same defaults as FakeCellLoader.</summary>
        public float DataLatencySeconds = StreamingSimulation.DataLatencySeconds;
        public float CollisionLatencySeconds = StreamingSimulation.CollisionLatencySeconds;

        /// <summary>Work units granted per Pump (one 60 Hz sim tick).
        /// Defaults to the frame budget; raise only with POCO data.</summary>
        public int BuildWorkPerTick = PerformanceBudgets.CellBuildNodesPerFrame;

        /// <summary>Cells currently activated (root visible; empty
        /// out-of-partition cells count as live with no root).</summary>
        public ICollection<CellCoord> LiveCells { get { return _live; } }

        /// <summary>Cells with a root built or building (active or
        /// not). Cancelled/unloaded cells leave this set; a gap
        /// between BuiltCells and the manager's resident set is a
        /// loader bug worth surfacing in a debug view.</summary>
        public ICollection<CellCoord> BuiltCells { get { return _cells.Keys; } }

        public int PendingCount { get { return _pending.Count; } }
        /// <summary>Diagnostics: queued/in-progress cell builds and
        /// their remaining work units (slice evidence).</summary>
        public int QueuedBuilds { get { return _scheduler.QueuedJobs; } }
        public int QueuedBuildWork { get { return _scheduler.QueuedNodes; } }

        /// <param name="partition">CellPartition.Partition output for
        /// the level; treated as read-only.</param>
        /// <param name="parent">Root transform cell roots are parented
        /// under (may be null for scene root). Cell visuals are built
        /// in world/render coordinates, so the parent must stay at
        /// identity transform.</param>
        /// <param name="sourceZones">Source level's zones, for
        /// placeholder tile/prop choice by zone. Cells carry no zones
        /// (global data, never copied); null = wilds tile fallback.</param>
        public WestCellLoader(Dictionary<CellCoord, LevelDef> partition,
                              Transform parent,
                              IList<ZoneDef> sourceZones = null)
        {
            _partition = partition ?? new Dictionary<CellCoord, LevelDef>();
            _parent = parent;
            _sourceZones = sourceZones;
        }

        public void Execute(StreamingCommand command, StreamingManager manager)
        {
            switch (command.Kind)
            {
                case StreamingCommandKind.Load:
                    BeginCellBuild(command.Cell, command.Epoch);
                    _pending.Add(new Pending
                    {
                        DueAt = _now + DataLatencySeconds,
                        Cell = command.Cell,
                        Epoch = command.Epoch,
                        IsCollision = false,
                    });
                    break;
                case StreamingCommandKind.CancelLoad:
                    RemovePending(command.Cell, command.Epoch, false);
                    // The manager cancelled this cell to Absent and will
                    // not send Unload for it. Discard the (partial)
                    // build so cancelled cells (fast travel, death) do
                    // not accumulate visuals in memory; a later Load
                    // rebuilds it, reusing pooled nodes.
                    if (!_live.Contains(command.Cell))
                        DiscardCell(command.Cell);
                    break;
                case StreamingCommandKind.Activate:
                    _live.Add(command.Cell);
                    SetRootActive(command.Cell, true);
                    break;
                case StreamingCommandKind.Deactivate:
                    _live.Remove(command.Cell);
                    SetRootActive(command.Cell, false);
                    break;
                case StreamingCommandKind.Unload:
                    _live.Remove(command.Cell);
                    RemovePending(command.Cell, 0, true);
                    DiscardCell(command.Cell);
                    break;
            }
        }

        public void Pump(float now, StreamingManager manager)
        {
            _now = now;
            RunBuildSlice();
            for (int i = _pending.Count - 1; i >= 0; i--)
            {
                if (_pending[i].DueAt > now) continue;
                Pending p = _pending[i];
                if (!p.IsCollision && !IsBuildComplete(p.Cell))
                    continue; // latency elapsed, build still slicing
                _pending.RemoveAt(i);
                if (p.IsCollision)
                {
                    // Global collision is already resident (see header);
                    // this report only paces activation.
                    manager.MarkCollisionReady(p.Cell);
                }
                else if (manager.MarkDataReady(p.Cell, p.Epoch))
                {
                    _pending.Add(new Pending
                    {
                        DueAt = now + CollisionLatencySeconds,
                        Cell = p.Cell,
                        Epoch = p.Epoch,
                        IsCollision = true,
                    });
                }
                // Stale-epoch data is dropped exactly as FakeCellLoader
                // drops it: cancelled work stays cancelled, and its root
                // was already discarded by CancelLoad.
            }
        }

        /// <summary>One scheduler slice: grant up to BuildWorkPerTick
        /// work units across queued cell builds, manager Load order
        /// (nearest first) preserved by priority sequence.</summary>
        private void RunBuildSlice()
        {
            if (_scheduler.QueuedJobs == 0) return;
            using (PerfMarkers.CellBuildSlice.Auto())
            {
                _completedJobs.Clear();
                _scheduler.RunSlice(BuildWorkPerTick, _completedJobs, _grants);
                for (int i = 0; i < _grants.Count; i++)
                {
                    CellBuildGrant grant = _grants[i];
                    var cell = new CellCoord(grant.CellX, grant.CellY);
                    CellRecord rec;
                    if (!_cells.TryGetValue(cell, out rec)) continue;
                    if (rec.Job == null || rec.Job.Complete) continue;
                    _sliceWatch.Restart();
                    rec.Job.Step(grant.Nodes);
                    _sliceWatch.Stop();
                    rec.Slices++;
                    rec.BuildMs += _sliceWatch.Elapsed.TotalMilliseconds;
                    if (rec.Job.Complete)
                    {
                        rec.BuildComplete = true;
                        // Job may finish ahead of the scheduler when
                        // an indivisible step overshot its grant.
                        _scheduler.Cancel(cell.X, cell.Y);
                        LogBuildComplete(cell, rec);
                    }
                }
            }
        }

        private void LogBuildComplete(CellCoord cell, CellRecord rec)
        {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
            UnityEngine.Debug.Log("[Streaming] cell " + cell + " built in "
                + rec.Slices + " slice(s), " + rec.Job.TotalWork
                + " work units, " + rec.BuildMs.ToString("0.00")
                + " ms build CPU (editor/dev timing, not a POCO result), "
                + rec.Job.PooledNodeCount + " pooled nodes");
#endif
        }

        private bool IsBuildComplete(CellCoord cell)
        {
            CellRecord rec;
            // No record = empty out-of-partition cell: ready on the
            // latency schedule alone.
            return !_cells.TryGetValue(cell, out rec) || rec.BuildComplete;
        }

        private void BeginCellBuild(CellCoord cell, int epoch)
        {
            CellRecord existing;
            if (_cells.TryGetValue(cell, out existing))
            {
                // Reuse a built/building root, never duplicate. A
                // re-Load under a new epoch adopts the record so its
                // completion reports under the live epoch.
                existing.Epoch = epoch;
                return;
            }
            LevelDef cellLevel;
            if (!_partition.TryGetValue(cell, out cellLevel))
                return; // empty out-of-map cell: readiness only, no root
            var root = new GameObject("cell_" + cellLevel.Id);
            if (_parent != null) root.transform.SetParent(_parent, false);
            root.SetActive(false); // built inactive; Activate shows it
            var rec = new CellRecord { Root = root, Epoch = epoch };
            rec.Job = GreyboxLevelBuilder.BeginCellVisuals(
                cellLevel, root.transform, _sourceZones,
                Application.isPlaying);
            rec.BuildComplete = rec.Job.Complete;
            _cells[cell] = rec;
            if (!rec.BuildComplete)
                _scheduler.Enqueue(cell.X, cell.Y, _scheduler.Epoch,
                    rec.Job.TotalWork, _nextPriority++);
        }

        private void SetRootActive(CellCoord cell, bool active)
        {
            CellRecord rec;
            if (_cells.TryGetValue(cell, out rec) && rec.Root != null)
                rec.Root.SetActive(active);
        }

        private void DiscardCell(CellCoord cell)
        {
            _scheduler.Cancel(cell.X, cell.Y);
            CellRecord rec;
            if (!_cells.TryGetValue(cell, out rec)) return;
            _cells.Remove(cell);
            // Return pooled nodes first (reset + reparent to the
            // pool host); the root then holds only merged-ground
            // meshes (owner-freed) and unpooled nodes.
            if (rec.Job != null) rec.Job.ReturnPooledNodes();
            if (rec.Root != null) Object.Destroy(rec.Root);
        }

        private void RemovePending(CellCoord cell, int epoch, bool anyEpoch)
        {
            // Manual sweep: no RemoveAll delegate allocation.
            for (int i = _pending.Count - 1; i >= 0; i--)
                if (_pending[i].Cell == cell
                    && (anyEpoch || _pending[i].Epoch == epoch))
                    _pending.RemoveAt(i);
        }
    }
}
