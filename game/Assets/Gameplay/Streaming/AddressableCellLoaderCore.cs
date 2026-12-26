using System;
using System.Collections.Generic;
using Eclipsia.Core.Streaming;

namespace Eclipsia.Gameplay.Streaming
{
    /// <summary>
    /// Stable Addressables naming for West streaming cells. One address
    /// per 32 u cell, one label for the whole region catalog check, one
    /// group. Addresses are stable IDs: renaming one after bundles/deltas
    /// ship is a migration, not an edit (same rule as POI IDs).
    /// </summary>
    public static class WestCellAddressing
    {
        public const string RegionId = "west";
        public const string Label = "west-cells";
        public const string GroupName = "WestCells";

        /// <summary>e.g. "west/cell/-1,0". Distinct from the delta/save
        /// id CellCoord.ToId("west") = "west:-1,0".</summary>
        public static string Address(CellCoord cell)
        {
            return RegionId + "/cell/" + cell.X + "," + cell.Y;
        }

        public static bool TryParseAddress(string address, out CellCoord cell)
        {
            cell = new CellCoord(0, 0);
            const string prefix = RegionId + "/cell/";
            if (string.IsNullOrEmpty(address)
                || !address.StartsWith(prefix, StringComparison.Ordinal))
                return false;
            string rest = address.Substring(prefix.Length);
            int comma = rest.IndexOf(',');
            if (comma <= 0 || comma == rest.Length - 1) return false;
            int x, y;
            if (!int.TryParse(rest.Substring(0, comma), out x)) return false;
            if (!int.TryParse(rest.Substring(comma + 1), out y)) return false;
            cell = new CellCoord(x, y);
            return true;
        }

        /// <summary>Editor-generated additive cell scene path. Cell
        /// scenes are Addressables-only: never in Build Settings, so the
        /// persistent base scene is the only scene the player boots.</summary>
        public static string ScenePath(CellCoord cell)
        {
            return "Assets/Scenes/WestCells/WestCell_"
                   + cell.X + "_" + cell.Y + ".unity";
        }
    }

    /// <summary>
    /// Async scene backend seam under AddressableCellLoaderCore. The
    /// production implementation is AddressablesCellSceneBackend
    /// (Addressables.LoadSceneAsync additive, handles released on
    /// unload); self-tests drive a fake with manual completion so epoch
    /// cancellation, failure fallback and concurrency caps are proven
    /// headless without Unity or a bundle build.
    ///
    /// Contract: every Begin* completes exactly once via its callback,
    /// never synchronously inside the Begin* call (a synchronous
    /// completion would put load work back on the command tick — the
    /// frame-spike this loader exists to remove). Tokens are opaque
    /// backend handles; the core never inspects them.
    /// </summary>
    public interface ICellSceneBackend
    {
        /// <summary>Resolve which addresses exist under a label.
        /// onDone(null) = catalog unavailable (no Addressables data
        /// built/initialised); onDone(empty) = catalog exists but holds
        /// no cell scenes. Both mean: use the fallback loader.</summary>
        void BeginCatalogCheck(string label, Action<HashSet<string>> onDone);

        void BeginLoad(string address, Action<object> onLoaded,
                       Action<string> onFailed);

        /// <summary>Unload the scene and release its handle/bundle
        /// reference. onDone fires when the release is issued/complete.</summary>
        void BeginUnload(object token, Action onDone);

        /// <summary>Show/hide an already-loaded cell scene (root
        /// activation toggle; the scene stays resident).</summary>
        void SetSceneActive(object token, bool active);
    }

    /// <summary>
    /// Addressables proof loader: ICellLoader that streams known West
    /// cells as additive Addressable scenes, driven entirely by the
    /// existing residency director/manager commands. Pure C# (no
    /// UnityEngine) so the state machine is headless-testable; all
    /// Unity/Addressables contact lives in the backend.
    ///
    /// Honest scope / fallback rules (failure is visible, never silent):
    /// - Catalog check first: Load commands queue until it resolves.
    ///   Catalog unavailable/empty =&gt; every cell delegates to the
    ///   fallback loader (WestCellLoader activation path, current
    ///   behaviour) and one warning is logged. Nothing is left
    ///   Requested forever.
    /// - Per-cell: a known cell whose address is not in the catalog
    ///   (proof subset), a cell outside the partition, or a cell whose
    ///   Addressables load fails delegates to the fallback for that
    ///   residency cycle. Mixed mode is by design, not an error state.
    /// - Epoch: CancelLoad of an in-flight load marks it cancelled;
    ///   when the backend completion eventually arrives the scene is
    ///   unloaded/released immediately, never reported DataReady and
    ///   never handed to the fallback. Stale completions the manager
    ///   rejects (MarkDataReady false) are likewise unloaded at once.
    /// - Collision: cell scenes carry visuals only; collision/height
    ///   stay global and persistent in the base scene (CellPartition
    ///   rule), so MarkCollisionReady follows DataReady immediately.
    ///   Wiring this loader without global collision built first would
    ///   report solid ground that is not there — same contract as
    ///   WestCellLoader.
    ///
    /// Frame/memory budgets enforced here (POCO numbers still
    /// unmeasured, see Docs/ADDRESSABLES-PROOF.md):
    /// - No synchronous load work: Execute(Load) only queues/starts an
    ///   async backend load; DataReady is reported from the completion
    ///   callback, never inside Execute.
    /// - At most MaxConcurrentLoads backend loads in flight (manager
    ///   issues loads nearest-first, the queue is FIFO, so priority is
    ///   preserved); activation stays budgeted by the manager
    ///   (ActivationBudgetPerTick).
    /// - Addressable residency is capped at
    ///   PerformanceBudgets.MaxResidentBuiltCells (13 = 3x3 active ring
    ///   + one hysteresis row), below the manager's theoretical 5x5
    ///   hysteresis ring (25) and the 16-cell West map. Loads beyond
    ///   the cap queue and drain as evictions free slots; the desired
    ///   set (max 9 + pins) therefore never waits on the cap during
    ///   traversal, and a teleport that outruns it waits behind the
    ///   transition gate (ViewReady), bounded by min-residency expiry.
    ///   ResidentAddressableCount is the trace number to watch.
    /// </summary>
    public sealed class AddressableCellLoaderCore : ICellLoader
    {
        public enum CatalogMode
        {
            Checking = 0,     // catalog check in flight; loads queue
            Addressables = 1, // catalog has at least one cell address
            FallbackAll = 2,  // no catalog/cells: fallback owns everything
        }

        private enum CellOwnership
        {
            QueuedForCatalog = 0,
            QueuedForSlot = 1,   // waiting for a concurrency slot
            Loading = 2,         // backend load in flight
            Loaded = 3,          // token held, scene resident
            Fallback = 4,        // fallback loader owns this cycle
            Cancelled = 5,       // in flight but epoch-cancelled/unloaded
        }

        private sealed class CellRecord
        {
            public CellOwnership Ownership;
            public int Epoch;
            public object Token;
            public bool DesiredActive;
            public bool ErrorLogged;
        }

        /// <summary>Bounded async load concurrency. 2 keeps bundle IO /
        /// scene integration spread over frames at 120 FPS; raise only
        /// with POCO frame data.</summary>
        public int MaxConcurrentLoads = 2;

        /// <summary>Memory residency cap for addressable cell scenes
        /// (PerformanceBudgets.MaxResidentBuiltCells). Counts loaded,
        /// loading, slot-queued and cancelled-but-not-yet-released
        /// scenes — everything still holding bundle memory.</summary>
        public int MaxResidentAddressableCells =
            Performance.PerformanceBudgets.MaxResidentBuiltCells;

        private readonly ICellSceneBackend _backend;
        private readonly ICellLoader _fallback;
        private readonly HashSet<CellCoord> _knownCells;
        private readonly Action<string> _logWarning;
        private readonly Dictionary<CellCoord, CellRecord> _cells =
            new Dictionary<CellCoord, CellRecord>();
        private readonly Queue<CellCoord> _slotQueue = new Queue<CellCoord>();
        private HashSet<string> _catalog; // null until check resolves
        private StreamingManager _manager;
        private int _inFlight;

        public CatalogMode Mode { get; private set; }
        public int CatalogAddressCount
        {
            get { return _catalog == null ? 0 : _catalog.Count; }
        }
        public int InFlightLoads { get { return _inFlight; } }
        public int QueuedLoads { get { return _slotQueue.Count; } }

        public int ResidentAddressableCount
        {
            get
            {
                int n = 0;
                foreach (KeyValuePair<CellCoord, CellRecord> pair in _cells)
                    if (pair.Value.Ownership == CellOwnership.Loaded) n++;
                return n;
            }
        }

        public int FallbackOwnedCount
        {
            get
            {
                int n = 0;
                foreach (KeyValuePair<CellCoord, CellRecord> pair in _cells)
                    if (pair.Value.Ownership == CellOwnership.Fallback) n++;
                return n;
            }
        }

        /// <param name="knownCells">Partition cells that have authored
        /// content (16 for West). Cells outside it are empty readiness
        /// only and always delegate to the fallback.</param>
        /// <param name="logWarning">Visible-failure sink (Debug.LogWarning
        /// in Unity, collector in tests). May be null.</param>
        public AddressableCellLoaderCore(ICellSceneBackend backend,
                                         ICellLoader fallback,
                                         HashSet<CellCoord> knownCells,
                                         Action<string> logWarning)
        {
            if (backend == null) throw new ArgumentNullException("backend");
            if (fallback == null) throw new ArgumentNullException("fallback");
            _backend = backend;
            _fallback = fallback;
            _knownCells = knownCells ?? new HashSet<CellCoord>();
            _logWarning = logWarning;
            Mode = CatalogMode.Checking;
            _backend.BeginCatalogCheck(WestCellAddressing.Label, OnCatalog);
        }

        private void Warn(string message)
        {
            if (_logWarning != null) _logWarning(message);
        }

        private void OnCatalog(HashSet<string> addresses)
        {
            _catalog = addresses;
            if (addresses == null || addresses.Count == 0)
            {
                Mode = CatalogMode.FallbackAll;
                Warn("[Streaming] Addressables catalog has no '"
                     + WestCellAddressing.Label + "' cell scenes; West "
                     + "cells use the fallback activation loader (content "
                     + "stays in memory). Generate/build cell scenes via "
                     + "Eclipsia > Addressables to enable scene streaming.");
            }
            else
            {
                Mode = CatalogMode.Addressables;
            }

            // Replay queued loads in arrival order (nearest-first from
            // the manager). Collect first: StartLoad mutates records.
            var queued = new List<CellCoord>();
            foreach (KeyValuePair<CellCoord, CellRecord> pair in _cells)
                if (pair.Value.Ownership == CellOwnership.QueuedForCatalog)
                    queued.Add(pair.Key);
            queued.Sort();
            for (int i = 0; i < queued.Count; i++)
            {
                CellRecord rec;
                if (!_cells.TryGetValue(queued[i], out rec)) continue;
                if (rec.Ownership != CellOwnership.QueuedForCatalog) continue;
                StartLoad(queued[i], rec);
            }
        }

        public void Execute(StreamingCommand command, StreamingManager manager)
        {
            _manager = manager;
            switch (command.Kind)
            {
                case StreamingCommandKind.Load: OnLoad(command); break;
                case StreamingCommandKind.CancelLoad: OnCancel(command); break;
                case StreamingCommandKind.Activate: OnSetActive(command, true); break;
                case StreamingCommandKind.Deactivate: OnSetActive(command, false); break;
                case StreamingCommandKind.Unload: OnUnload(command); break;
            }
        }

        public void Pump(float now, StreamingManager manager)
        {
            _manager = manager;
            _fallback.Pump(now, manager);
        }

        private void OnLoad(StreamingCommand command)
        {
            CellRecord existing;
            if (_cells.TryGetValue(command.Cell, out existing)
                && existing.Ownership != CellOwnership.Cancelled)
            {
                // Duplicate Load for a cell already owned this cycle:
                // residency authority should not emit it; ignore rather
                // than double-load or double-report readiness.
                return;
            }
            var rec = new CellRecord { Epoch = command.Epoch };
            _cells[command.Cell] = rec;
            if (Mode == CatalogMode.Checking)
            {
                rec.Ownership = CellOwnership.QueuedForCatalog;
                return;
            }
            StartLoad(command.Cell, rec);
        }

        private void StartLoad(CellCoord cell, CellRecord rec)
        {
            bool addressable = Mode == CatalogMode.Addressables
                               && _knownCells.Contains(cell)
                               && _catalog.Contains(WestCellAddressing.Address(cell));
            if (!addressable)
            {
                rec.Ownership = CellOwnership.Fallback;
                _fallback.Execute(new StreamingCommand(
                    StreamingCommandKind.Load, cell, rec.Epoch), _manager);
                return;
            }
            if (_inFlight >= MaxConcurrentLoads
                || ResidentSlotCount() >= MaxResidentAddressableCells)
            {
                rec.Ownership = CellOwnership.QueuedForSlot;
                _slotQueue.Enqueue(cell);
                return;
            }
            BeginBackendLoad(cell, rec);
        }

        private void BeginBackendLoad(CellCoord cell, CellRecord rec)
        {
            rec.Ownership = CellOwnership.Loading;
            _inFlight++;
            int epoch = rec.Epoch;
            _backend.BeginLoad(
                WestCellAddressing.Address(cell),
                delegate(object token) { OnBackendLoaded(cell, epoch, token); },
                delegate(string error) { OnBackendFailed(cell, epoch, error); });
        }

        /// <summary>Scenes holding (or about to hold) bundle memory:
        /// loaded + loading + cancelled awaiting release. Slot-queued
        /// cells hold nothing yet and do not count against the cap
        /// until they start.</summary>
        public int ResidentSlotCount()
        {
            int n = 0;
            foreach (KeyValuePair<CellCoord, CellRecord> pair in _cells)
            {
                CellOwnership o = pair.Value.Ownership;
                if (o == CellOwnership.Loaded
                    || o == CellOwnership.Loading
                    || o == CellOwnership.Cancelled) n++;
            }
            return n;
        }

        private void PumpSlotQueue()
        {
            while (_inFlight < MaxConcurrentLoads
                   && ResidentSlotCount() < MaxResidentAddressableCells
                   && _slotQueue.Count > 0)
            {
                CellCoord cell = _slotQueue.Dequeue();
                CellRecord rec;
                if (!_cells.TryGetValue(cell, out rec)) continue;
                if (rec.Ownership != CellOwnership.QueuedForSlot) continue;
                BeginBackendLoad(cell, rec);
            }
        }

        private void OnBackendLoaded(CellCoord cell, int epoch, object token)
        {
            _inFlight--;
            CellRecord rec;
            bool current = _cells.TryGetValue(cell, out rec)
                           && rec.Ownership == CellOwnership.Loading
                           && rec.Epoch == epoch;
            if (!current)
            {
                // Epoch-cancelled / unloaded / superseded while loading:
                // release the scene immediately, report nothing.
                _backend.BeginUnload(token, delegate { });
                PumpSlotQueue();
                return;
            }
            rec.Token = token;
            rec.Ownership = CellOwnership.Loaded;
            if (_manager == null || !_manager.MarkDataReady(cell, epoch))
            {
                // Manager rejected it (stale epoch): do not keep a scene
                // residency no longer wants.
                _cells.Remove(cell);
                _backend.BeginUnload(token, delegate { });
                PumpSlotQueue();
                return;
            }
            // Global collision is already resident in the base scene.
            _manager.MarkCollisionReady(cell);
            if (rec.DesiredActive) _backend.SetSceneActive(token, true);
            PumpSlotQueue();
        }

        private void OnBackendFailed(CellCoord cell, int epoch, string error)
        {
            _inFlight--;
            CellRecord rec;
            bool current = _cells.TryGetValue(cell, out rec)
                           && rec.Ownership == CellOwnership.Loading
                           && rec.Epoch == epoch;
            if (current)
            {
                if (!rec.ErrorLogged)
                {
                    rec.ErrorLogged = true;
                    Warn("[Streaming] Addressables load failed for "
                         + WestCellAddressing.Address(cell) + " (" + error
                         + "); falling back to activation loader for this "
                         + "cell so residency never stalls on missing floor.");
                }
                rec.Ownership = CellOwnership.Fallback;
                _fallback.Execute(new StreamingCommand(
                    StreamingCommandKind.Load, cell, epoch), _manager);
            }
            PumpSlotQueue();
        }

        private void OnCancel(StreamingCommand command)
        {
            CellRecord rec;
            if (!_cells.TryGetValue(command.Cell, out rec)) return;
            switch (rec.Ownership)
            {
                case CellOwnership.QueuedForCatalog:
                case CellOwnership.QueuedForSlot:
                    _cells.Remove(command.Cell);
                    break;
                case CellOwnership.Loading:
                    // Completion will unload/release and report nothing.
                    rec.Ownership = CellOwnership.Cancelled;
                    break;
                case CellOwnership.Loaded:
                    // Manager normally cancels only Requested cells; if a
                    // loaded scene is cancelled, release it — the manager
                    // will not send Unload for a cancelled cell.
                    _cells.Remove(command.Cell);
                    _backend.BeginUnload(rec.Token, delegate { });
                    PumpSlotQueue();
                    break;
                case CellOwnership.Fallback:
                    _cells.Remove(command.Cell);
                    _fallback.Execute(command, _manager);
                    break;
                case CellOwnership.Cancelled:
                    break;
            }
        }

        private void OnSetActive(StreamingCommand command, bool active)
        {
            CellRecord rec;
            if (!_cells.TryGetValue(command.Cell, out rec))
            {
                // No record (e.g. loader swapped mid-cycle): forward to
                // the fallback so activation is never silently dropped.
                _fallback.Execute(command, _manager);
                return;
            }
            rec.DesiredActive = active;
            if (rec.Ownership == CellOwnership.Loaded)
                _backend.SetSceneActive(rec.Token, active);
            else if (rec.Ownership == CellOwnership.Fallback)
                _fallback.Execute(command, _manager);
            // Loading/queued: DesiredActive applies on completion.
        }

        private void OnUnload(StreamingCommand command)
        {
            CellRecord rec;
            if (!_cells.TryGetValue(command.Cell, out rec))
            {
                _fallback.Execute(command, _manager);
                return;
            }
            switch (rec.Ownership)
            {
                case CellOwnership.Loaded:
                    _cells.Remove(command.Cell);
                    _backend.BeginUnload(rec.Token, delegate { });
                    PumpSlotQueue(); // freed slot may start a queued load
                    break;
                case CellOwnership.Loading:
                    rec.Ownership = CellOwnership.Cancelled;
                    break;
                case CellOwnership.Fallback:
                    _cells.Remove(command.Cell);
                    _fallback.Execute(command, _manager);
                    break;
                default: // queued / cancelled: nothing resident to release
                    _cells.Remove(command.Cell);
                    break;
            }
        }
    }
}
