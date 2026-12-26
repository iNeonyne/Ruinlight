using System.Collections.Generic;
using Eclipsia.Core.Streaming;

namespace Eclipsia.Gameplay.Streaming
{
    /// <summary>
    /// Platform seam between the pure residency logic
    /// (Eclipsia.Core.Streaming.StreamingManager) and however cell content
    /// actually arrives. The manager decides; a loader executes commands
    /// and reports completions back through the manager.
    ///
    /// This ticket ships only the seam plus a fake loader for the greybox
    /// proof. The production loader is Addressables additive cell scenes
    /// (persistent base scene + async load/unload, handles released on
    /// eviction): com.unity.addressables 2.7.4 is already pinned in
    /// Packages/manifest.json and is an official Unity package, so there
    /// is no licence blocker — the scene work is simply a later ticket,
    /// gated on the greybox seam proof and POCO residency trace.
    /// </summary>
    public interface ICellLoader
    {
        /// <summary>Execute one manager command. Load completions must be
        /// reported via manager.MarkDataReady(cell, epoch) then
        /// MarkCollisionReady(cell); stale-epoch reports are rejected by
        /// the manager, so a loader never needs its own staleness logic.
        /// A Load that will never complete must be surfaced as an error
        /// by the loader: the manager leaves Requested cells resident
        /// until completion or epoch cancel, by design.</summary>
        void Execute(StreamingCommand command, StreamingManager manager);

        /// <summary>Advance async work (deliver due completions). Called
        /// once per sim tick before the manager ticks.</summary>
        void Pump(float now, StreamingManager manager);
    }

    /// <summary>
    /// Deterministic in-memory loader for greybox streaming proof and
    /// Play-mode seam walks before Addressables scenes exist. Simulates
    /// data + collision latency; Activate/Deactivate/Unload only record
    /// state so a debug view can draw resident cells. Not production
    /// content: no scenes, no assets, no persistence.
    /// </summary>
    public sealed class FakeCellLoader : ICellLoader
    {
        private struct Pending
        {
            public float DueAt;
            public CellCoord Cell;
            public int Epoch;
            public bool IsCollision;
        }

        private readonly List<Pending> _pending = new List<Pending>();
        private readonly HashSet<CellCoord> _live = new HashSet<CellCoord>();

        public float DataLatencySeconds = StreamingSimulation.DataLatencySeconds;
        public float CollisionLatencySeconds = StreamingSimulation.CollisionLatencySeconds;

        /// <summary>Cells the fake world currently shows as live.</summary>
        public ICollection<CellCoord> LiveCells { get { return _live; } }

        public void Execute(StreamingCommand command, StreamingManager manager)
        {
            switch (command.Kind)
            {
                case StreamingCommandKind.Load:
                    _pending.Add(new Pending
                    {
                        DueAt = _now + DataLatencySeconds,
                        Cell = command.Cell,
                        Epoch = command.Epoch,
                        IsCollision = false,
                    });
                    break;
                case StreamingCommandKind.CancelLoad:
                    // Manual sweep, no RemoveAll delegate allocation.
                    for (int i = _pending.Count - 1; i >= 0; i--)
                        if (_pending[i].Cell == command.Cell
                            && _pending[i].Epoch == command.Epoch)
                            _pending.RemoveAt(i);
                    break;
                case StreamingCommandKind.Activate:
                    _live.Add(command.Cell);
                    break;
                case StreamingCommandKind.Deactivate:
                case StreamingCommandKind.Unload:
                    _live.Remove(command.Cell);
                    break;
            }
        }

        private float _now;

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
                // Stale-epoch data is dropped here exactly as the
                // simulation drops it: cancelled work stays cancelled.
            }
        }
    }
}
