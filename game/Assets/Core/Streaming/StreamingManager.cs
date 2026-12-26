using System;
using System.Collections.Generic;

namespace Eclipsia.Core.Streaming
{
    /// <summary>Residency states. Requested -&gt; DataReady -&gt;
    /// CollisionReady -&gt; Active are separate gates: a cell never
    /// activates before its collision exists, so the player can never
    /// stand on visible-but-not-solid (or solid-but-invisible) ground.
    /// A resident cell that leaves the desired set drops back to
    /// CollisionReady (resident-inactive) instead of unloading, until it
    /// also leaves the hysteresis band.</summary>
    public enum CellState
    {
        Absent = 0,
        Requested = 1,       // load issued, data not yet arrived
        DataReady = 2,       // data arrived, collision not yet built
        CollisionReady = 3,  // resident-inactive; safe to activate
        Active = 4,          // live in the world
    }

    public enum StreamingCommandKind
    {
        Load = 0,      // start loading cell data (adapter: Addressables later)
        CancelLoad = 1,// in-flight request invalidated by an epoch bump
        Activate = 2,  // make a collision-ready cell live
        Deactivate = 3,// keep resident, stop ticking/rendering as live
        Unload = 4,    // evict; release handles/deps
    }

    /// <summary>One instruction from the manager to the platform adapter.
    /// The manager is pure logic: it decides, the adapter executes
    /// (fake loader in the proof, Addressables additive scenes later).
    /// Epoch is the request generation the command belongs to.</summary>
    public struct StreamingCommand
    {
        public StreamingCommandKind Kind;
        public CellCoord Cell;
        public int Epoch;

        public StreamingCommand(StreamingCommandKind kind, CellCoord cell, int epoch)
        {
            Kind = kind;
            Cell = cell;
            Epoch = epoch;
        }

        public override string ToString()
        {
            return Kind + " " + Cell + " e" + Epoch;
        }
    }

    /// <summary>
    /// The one streaming authority for a region. Each sim tick it computes
    /// the desired set (current cell + load ring + predictive path cells +
    /// quest/sanctuary pins), diffs it against residency, and emits
    /// commands: predictive loads, budgeted activations (current cell
    /// first), deactivations into the hysteresis band, and evictions that
    /// respect unload radius, minimum residency, pins and unflushed
    /// deltas. Stale load completions are rejected by epoch: fast travel
    /// or death bumps the epoch and in-flight requests are cancelled,
    /// never activated late.
    ///
    /// Shared dependencies (atlases, materials) are refcounted: cells
    /// declare dependency IDs up front, the manager acquires on request
    /// and releases on evict/cancel, so a shared atlas survives until its
    /// last resident cell leaves.
    ///
    /// Time is supplied by the caller (seconds, monotonic) so the whole
    /// system is deterministic and headless-testable at 60 Hz.
    /// </summary>
    public sealed class StreamingManager
    {
        private sealed class CellRecord
        {
            public CellState State = CellState.Absent;
            public int Epoch;
            public float RequestedAt;
            public string[] Dependencies = new string[0];
        }

        private readonly StreamingConfig _config;
        private readonly WorldDeltaStore _deltas; // may be null
        private readonly Dictionary<CellCoord, CellRecord> _cells =
            new Dictionary<CellCoord, CellRecord>();
        private readonly Dictionary<CellCoord, string[]> _declaredDeps =
            new Dictionary<CellCoord, string[]>();
        private readonly Dictionary<string, int> _depRefCounts =
            new Dictionary<string, int>();
        private readonly HashSet<CellCoord> _pins = new HashSet<CellCoord>();

        private int _epoch = 1;
        private CellCoord _currentCell;
        private bool _hasCurrentCell;

        public StreamingManager(StreamingConfig config, WorldDeltaStore deltas)
        {
            if (config == null) throw new ArgumentNullException("config");
            _config = config;
            _deltas = deltas;
        }

        public StreamingConfig Config { get { return _config; } }
        public int Epoch { get { return _epoch; } }
        public CellCoord CurrentCell { get { return _currentCell; } }

        public int ResidentCount
        {
            get
            {
                int n = 0;
                foreach (KeyValuePair<CellCoord, CellRecord> pair in _cells)
                    if (pair.Value.State != CellState.Absent) n++;
                return n;
            }
        }

        public int ActiveCount
        {
            get
            {
                int n = 0;
                foreach (KeyValuePair<CellCoord, CellRecord> pair in _cells)
                    if (pair.Value.State == CellState.Active) n++;
                return n;
            }
        }

        public CellState StateOf(CellCoord cell)
        {
            CellRecord rec;
            return _cells.TryGetValue(cell, out rec) ? rec.State : CellState.Absent;
        }

        /// <summary>True when the player's own cell is live. False means
        /// residency cannot keep up: the adapter must slow traversal
        /// honestly (gate/sanctuary transition), never invisible walls or
        /// missing floor (level_design failure rule).</summary>
        public bool CurrentCellReady
        {
            get { return _hasCurrentCell && StateOf(_currentCell) == CellState.Active; }
        }

        /// <summary>True when every cell intersecting the camera ground
        /// view at pos is at least CollisionReady: visible ground exists
        /// and is solid. This, not CurrentCellReady alone, is the commit
        /// gate for fast travel/death — the current cell can activate a
        /// few ticks before a jitter-delayed view neighbour lands, and
        /// committing then would show missing ground at the screen edge
        /// (found by the seam-walk simulation).</summary>
        public bool ViewReady(Vec2 pos)
        {
            CellCoord min = CellCoord.FromWorld(new Vec2(
                pos.X - _config.CameraHalfWidth,
                pos.Y - _config.CameraHalfHeight), _config.CellSize);
            CellCoord max = CellCoord.FromWorld(new Vec2(
                pos.X + _config.CameraHalfWidth,
                pos.Y + _config.CameraHalfHeight), _config.CellSize);
            for (int y = min.Y; y <= max.Y; y++)
                for (int x = min.X; x <= max.X; x++)
                {
                    CellState state = StateOf(new CellCoord(x, y));
                    if (state != CellState.CollisionReady && state != CellState.Active)
                        return false;
                }
            return true;
        }

        /// <summary>Declare a cell's shared dependencies before it loads.
        /// Authored data calls this for every cell in the region at setup.</summary>
        public void DeclareDependencies(CellCoord cell, string[] dependencyIds)
        {
            _declaredDeps[cell] = dependencyIds ?? new string[0];
        }

        public int DependencyRefCount(string dependencyId)
        {
            int n;
            return _depRefCounts.TryGetValue(dependencyId, out n) ? n : 0;
        }

        /// <summary>Quest/sanctuary pins: pinned cells are always desired
        /// and never evicted, wherever the player goes.</summary>
        public void SetPinned(CellCoord cell, bool pinned)
        {
            if (pinned) _pins.Add(cell);
            else _pins.Remove(cell);
        }

        public bool IsPinned(CellCoord cell) { return _pins.Contains(cell); }

        /// <summary>
        /// Invalidate in-flight requests (fast travel, death, teleport).
        /// Requested cells are cancelled and their deps released; cells
        /// whose data already arrived stay resident (content is valid)
        /// and evict by the normal distance rules. Returns the cancel
        /// commands for the adapter. The destination should be pinned /
        /// ticked first and the source kept recoverable until commit;
        /// that sequencing is the adapter's job, epoch safety is here.
        /// </summary>
        public List<StreamingCommand> BumpEpoch()
        {
            _epoch++;
            var commands = new List<StreamingCommand>();
            var cancelled = new List<CellCoord>();
            foreach (KeyValuePair<CellCoord, CellRecord> pair in _cells)
                if (pair.Value.State == CellState.Requested) cancelled.Add(pair.Key);
            cancelled.Sort();
            foreach (CellCoord cell in cancelled)
            {
                CellRecord rec = _cells[cell];
                ReleaseDependencies(rec);
                rec.State = CellState.Absent;
                commands.Add(new StreamingCommand(
                    StreamingCommandKind.CancelLoad, cell, rec.Epoch));
            }
            return commands;
        }

        /// <summary>Adapter reports cell data arrived. Accepted only for a
        /// cell still Requested under the current epoch; a stale
        /// completion (pre-teleport request, already-evicted cell,
        /// duplicate) returns false and changes nothing.</summary>
        public bool MarkDataReady(CellCoord cell, int epoch)
        {
            CellRecord rec;
            if (!_cells.TryGetValue(cell, out rec)) return false;
            if (rec.State != CellState.Requested) return false;
            if (epoch != _epoch || rec.Epoch != epoch) return false;
            rec.State = CellState.DataReady;
            return true;
        }

        /// <summary>Adapter reports collision built for arrived data.
        /// No epoch needed: data arrival was already epoch-checked, and
        /// collision is local work on that validated data.</summary>
        public bool MarkCollisionReady(CellCoord cell)
        {
            CellRecord rec;
            if (!_cells.TryGetValue(cell, out rec)) return false;
            if (rec.State != CellState.DataReady) return false;
            rec.State = CellState.CollisionReady;
            return true;
        }

        /// <summary>Desired set for a position/velocity: load ring around
        /// the current cell, cells entered along the predictive path
        /// (velocity capped, sampled every half cell so a fast diagonal
        /// cannot skip a corner cell), and pins.</summary>
        public HashSet<CellCoord> ComputeDesired(Vec2 pos, Vec2 velocity)
        {
            var desired = new HashSet<CellCoord>();
            CellCoord current = CellCoord.FromWorld(pos, _config.CellSize);
            AddRing(desired, current, _config.LoadRadius);

            Vec2 v = velocity;
            float speed = v.Length;
            if (speed > _config.MaxPredictSpeed)
                v = v * (_config.MaxPredictSpeed / speed);
            Vec2 end = pos + v * _config.PredictSeconds;
            float reach = (end - pos).Length;
            int steps = Math.Max(1, (int)Math.Ceiling(reach / (_config.CellSize * 0.5f)));
            for (int i = 1; i <= steps; i++)
            {
                Vec2 sample = pos + (end - pos) * (i / (float)steps);
                desired.Add(CellCoord.FromWorld(sample, _config.CellSize));
            }

            foreach (CellCoord pin in _pins) desired.Add(pin);
            return desired;
        }

        private void AddRing(HashSet<CellCoord> set, CellCoord center, int radius)
        {
            for (int dy = -radius; dy <= radius; dy++)
                for (int dx = -radius; dx <= radius; dx++)
                    set.Add(center.Offset(dx, dy));
        }

        /// <summary>Advance residency one tick. Returns commands in
        /// execution order: loads (nearest first), activations (current
        /// cell first, within budget), deactivations, evictions.</summary>
        public List<StreamingCommand> Tick(float now, Vec2 pos, Vec2 velocity)
        {
            var commands = new List<StreamingCommand>();
            _currentCell = CellCoord.FromWorld(pos, _config.CellSize);
            _hasCurrentCell = true;
            HashSet<CellCoord> desired = ComputeDesired(pos, velocity);

            // 1. Request newly desired cells, nearest first so a bounded
            //    adapter queue spends its budget closest to the player.
            var toLoad = new List<CellCoord>();
            foreach (CellCoord cell in desired)
                if (StateOf(cell) == CellState.Absent) toLoad.Add(cell);
            toLoad.Sort(delegate(CellCoord a, CellCoord b)
            {
                int da = a.ChebyshevDistance(_currentCell);
                int db = b.ChebyshevDistance(_currentCell);
                return da != db ? da.CompareTo(db) : a.CompareTo(b);
            });
            foreach (CellCoord cell in toLoad)
            {
                CellRecord rec = GetOrCreate(cell);
                rec.State = CellState.Requested;
                rec.Epoch = _epoch;
                rec.RequestedAt = now;
                string[] deps;
                rec.Dependencies = _declaredDeps.TryGetValue(cell, out deps)
                    ? deps : new string[0];
                AcquireDependencies(rec);
                commands.Add(new StreamingCommand(
                    StreamingCommandKind.Load, cell, _epoch));
            }

            // 2. Activate collision-ready desired cells within budget.
            //    Current cell first, then nearest: the floor under the
            //    player outranks decoration two cells away.
            var toActivate = new List<CellCoord>();
            foreach (CellCoord cell in desired)
                if (StateOf(cell) == CellState.CollisionReady) toActivate.Add(cell);
            toActivate.Sort(delegate(CellCoord a, CellCoord b)
            {
                int da = a.ChebyshevDistance(_currentCell);
                int db = b.ChebyshevDistance(_currentCell);
                return da != db ? da.CompareTo(db) : a.CompareTo(b);
            });
            int budget = _config.ActivationBudgetPerTick;
            foreach (CellCoord cell in toActivate)
            {
                if (budget <= 0) break;
                budget--;
                _cells[cell].State = CellState.Active;
                commands.Add(new StreamingCommand(
                    StreamingCommandKind.Activate, cell, _epoch));
            }

            // 3. Deactivate live cells that left the desired set but are
            //    still inside the hysteresis band: resident-inactive,
            //    cheap to reactivate on a border re-cross.
            // 4. Evict cells beyond the unload ring once minimum residency
            //    has passed, unless pinned or holding unflushed deltas.
            var resident = new List<CellCoord>(_cells.Keys);
            resident.Sort();
            foreach (CellCoord cell in resident)
            {
                CellRecord rec = _cells[cell];
                if (rec.State == CellState.Absent || desired.Contains(cell)) continue;

                int distance = cell.ChebyshevDistance(_currentCell);
                bool evictable = distance > _config.UnloadRadius
                    && !_pins.Contains(cell)
                    && now - rec.RequestedAt >= _config.MinResidencySeconds
                    && (_deltas == null || !_deltas.HasUnflushedForCell(cell));

                if (evictable && rec.State != CellState.Requested)
                {
                    ReleaseDependencies(rec);
                    rec.State = CellState.Absent;
                    commands.Add(new StreamingCommand(
                        StreamingCommandKind.Unload, cell, _epoch));
                }
                else if (rec.State == CellState.Active)
                {
                    rec.State = CellState.CollisionReady;
                    commands.Add(new StreamingCommand(
                        StreamingCommandKind.Deactivate, cell, _epoch));
                }
                // Requested cells outside the desired set are left to
                // finish (or be epoch-cancelled): cancelling on every
                // direction change would restart loads the hysteresis
                // band exists to protect. They deactivate/evict by the
                // same rules once their data lands.
            }

            return commands;
        }

        private CellRecord GetOrCreate(CellCoord cell)
        {
            CellRecord rec;
            if (!_cells.TryGetValue(cell, out rec))
            {
                rec = new CellRecord();
                _cells[cell] = rec;
            }
            return rec;
        }

        private void AcquireDependencies(CellRecord rec)
        {
            foreach (string dep in rec.Dependencies)
                _depRefCounts[dep] = DependencyRefCount(dep) + 1;
        }

        private void ReleaseDependencies(CellRecord rec)
        {
            foreach (string dep in rec.Dependencies)
            {
                int n = DependencyRefCount(dep) - 1;
                if (n <= 0) _depRefCounts.Remove(dep);
                else _depRefCounts[dep] = n;
            }
            rec.Dependencies = new string[0];
        }
    }
}
