using System.Collections.Generic;
using Eclipsia.Core.Streaming;
using Eclipsia.Data;
using UnityEngine;

namespace Eclipsia.Gameplay.Streaming
{
    /// <summary>
    /// Greybox ICellLoader over a CellPartition of an authored level:
    /// residency-driven activation of cell visuals. Load builds the
    /// cell's visuals (GreyboxLevelBuilder.BuildCellVisuals) under a
    /// per-cell root GameObject, inactive; Activate shows the root,
    /// Deactivate hides it, Unload destroys it, CancelLoad drops the
    /// pending completion and discards the never-activated root.
    ///
    /// Honest scope: this is NOT Addressables and NOT memory streaming.
    /// The whole level's authored data (and, once built, every resident
    /// cell's GameObjects) stays in memory; only visibility follows
    /// residency, and load latency is simulated with the same fixed
    /// deterministic delays as FakeCellLoader so activation pacing and
    /// epoch/cancel behaviour match the headless proof. Real additive
    /// cell scenes with handles released on eviction remain a later
    /// ticket. Build-on-Load is also synchronous: a 32 u cell is ~1024
    /// placeholder ground-tile GameObjects, and the manager can issue
    /// several Load commands in one tick, so first entry into an area
    /// will spike. That is a greybox proof cost to measure on the POCO,
    /// not a production loading path.
    ///
    /// Collision/heightfield are global and persistent (built once from
    /// the whole level by the integrator, e.g. GreyboxLevelBuilder.Build
    /// for collision or an equivalent whole-level pass) and are never
    /// built or torn down here. MarkCollisionReady therefore asserts
    /// that global collision already exists; wiring this loader without
    /// building global collision first would report solid ground that
    /// is not there.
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

        private readonly Dictionary<CellCoord, LevelDef> _partition;
        private readonly Transform _parent;
        private readonly IList<ZoneDef> _sourceZones;
        private readonly Dictionary<CellCoord, GameObject> _roots =
            new Dictionary<CellCoord, GameObject>();
        private readonly HashSet<CellCoord> _live = new HashSet<CellCoord>();
        private readonly List<Pending> _pending = new List<Pending>();
        private float _now;

        /// <summary>Simulated latencies, fixed (no jitter) so greybox
        /// runs are deterministic; same defaults as FakeCellLoader.</summary>
        public float DataLatencySeconds = StreamingSimulation.DataLatencySeconds;
        public float CollisionLatencySeconds = StreamingSimulation.CollisionLatencySeconds;

        /// <summary>Cells currently activated (root visible; empty
        /// out-of-partition cells count as live with no root).</summary>
        public ICollection<CellCoord> LiveCells { get { return _live; } }

        /// <summary>Cells whose visuals are currently built (root
        /// exists, active or not). Cancelled/unloaded cells leave this
        /// set; a gap between BuiltCells and the manager's resident set
        /// is a loader bug worth surfacing in a debug view.</summary>
        public ICollection<CellCoord> BuiltCells { get { return _roots.Keys; } }

        public int PendingCount { get { return _pending.Count; } }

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
                    BuildCellRoot(command.Cell);
                    _pending.Add(new Pending
                    {
                        DueAt = _now + DataLatencySeconds,
                        Cell = command.Cell,
                        Epoch = command.Epoch,
                        IsCollision = false,
                    });
                    break;
                case StreamingCommandKind.CancelLoad:
                    _pending.RemoveAll(delegate(Pending p)
                    {
                        return p.Cell == command.Cell && p.Epoch == command.Epoch;
                    });
                    // The manager cancelled this cell to Absent and will
                    // not send Unload for it. Discard the built-but-never-
                    // activated root so cancelled cells (fast travel,
                    // death) do not accumulate visuals in memory; a
                    // later Load rebuilds it.
                    if (!_live.Contains(command.Cell))
                        DestroyCellRoot(command.Cell);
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
                    _pending.RemoveAll(delegate(Pending p)
                    {
                        return p.Cell == command.Cell;
                    });
                    DestroyCellRoot(command.Cell);
                    break;
            }
        }

        public void Pump(float now, StreamingManager manager)
        {
            _now = now;
            for (int i = _pending.Count - 1; i >= 0; i--)
            {
                if (_pending[i].DueAt > now) continue;
                Pending p = _pending[i];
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

        private void BuildCellRoot(CellCoord cell)
        {
            if (_roots.ContainsKey(cell)) return; // reuse, never duplicate
            LevelDef cellLevel;
            if (!_partition.TryGetValue(cell, out cellLevel))
                return; // empty out-of-map cell: readiness only, no root
            var root = new GameObject("cell_" + cellLevel.Id);
            if (_parent != null) root.transform.SetParent(_parent, false);
            root.SetActive(false); // built inactive; Activate shows it
            GreyboxLevelBuilder.BuildCellVisuals(cellLevel, root.transform,
                _sourceZones);
            _roots[cell] = root;
        }

        private void SetRootActive(CellCoord cell, bool active)
        {
            GameObject root;
            if (_roots.TryGetValue(cell, out root) && root != null)
                root.SetActive(active);
        }

        private void DestroyCellRoot(CellCoord cell)
        {
            GameObject root;
            if (!_roots.TryGetValue(cell, out root)) return;
            _roots.Remove(cell);
            if (root != null) Object.Destroy(root);
        }
    }
}
