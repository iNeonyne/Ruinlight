using System;
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Streaming;

namespace Eclipsia.Gameplay.Streaming
{
    /// <summary>
    /// Framework-free proof for AddressableCellLoaderCore against a fake
    /// backend with manual completion (same RunAll style as the other
    /// suites; empty list = pass). Proves the loader state machine,
    /// epoch cancellation, failure/catalog fallback, concurrency and
    /// residency caps, and the open-world perf-budget arithmetic.
    /// Does NOT prove a real Addressables bundle build, scene
    /// integration hitch, or POCO memory/FPS — see
    /// Docs/ADDRESSABLES-PROOF.md for the unproven remainder.
    /// </summary>
    public static class AddressableCellLoaderSelfTests
    {
        private sealed class FakeBackend : ICellSceneBackend
        {
            public HashSet<string> Catalog; // null = unavailable
            public bool CatalogResolved;
            private Action<HashSet<string>> _catalogDone;
            public readonly List<string> LoadRequests = new List<string>();
            public readonly List<object> UnloadedTokens = new List<object>();
            public readonly Dictionary<object, bool> ActiveByToken =
                new Dictionary<object, bool>();
            private readonly Queue<KeyValuePair<string, Action<object>>> _pendingLoads =
                new Queue<KeyValuePair<string, Action<object>>>();
            private readonly Queue<Action<string>> _pendingFailures =
                new Queue<Action<string>>();
            public int MaxSimultaneousLoads;
            private int _open;

            public void BeginCatalogCheck(string label,
                                          Action<HashSet<string>> onDone)
            {
                _catalogDone = onDone;
                if (CatalogResolved) ResolveCatalog();
            }

            public void ResolveCatalog()
            {
                CatalogResolved = true;
                if (_catalogDone != null) _catalogDone(Catalog);
            }

            public void BeginLoad(string address, Action<object> onLoaded,
                                  Action<string> onFailed)
            {
                LoadRequests.Add(address);
                _open++;
                if (_open > MaxSimultaneousLoads) MaxSimultaneousLoads = _open;
                _pendingLoads.Enqueue(
                    new KeyValuePair<string, Action<object>>(address, onLoaded));
                _pendingFailures.Enqueue(onFailed);
            }

            /// <summary>Complete the oldest pending load. Returns token.</summary>
            public object CompleteNextLoad()
            {
                KeyValuePair<string, Action<object>> pending =
                    _pendingLoads.Dequeue();
                _pendingFailures.Dequeue();
                _open--;
                object token = "token:" + pending.Key;
                pending.Value(token);
                return token;
            }

            public void FailNextLoad(string error)
            {
                _pendingLoads.Dequeue();
                Action<string> onFailed = _pendingFailures.Dequeue();
                _open--;
                onFailed(error);
            }

            public void BeginUnload(object token, Action onDone)
            {
                UnloadedTokens.Add(token);
                onDone();
            }

            public void SetSceneActive(object token, bool active)
            {
                ActiveByToken[token] = active;
            }
        }

        private sealed class Fixture
        {
            public StreamingManager Manager;
            public FakeBackend Backend;
            public FakeCellLoader Fallback;
            public AddressableCellLoaderCore Loader;
            public List<string> Warnings = new List<string>();
            public HashSet<CellCoord> Known = new HashSet<CellCoord>();

            public Fixture(HashSet<string> catalog, bool resolveCatalog)
            {
                Manager = new StreamingManager(
                    new StreamingConfig(), new WorldDeltaStore());
                Backend = new FakeBackend { Catalog = catalog };
                Fallback = new FakeCellLoader();
                // West partition shape: 4x4 cells, x/y in [-2, 1].
                for (int y = -2; y <= 1; y++)
                for (int x = -2; x <= 1; x++)
                    Known.Add(new CellCoord(x, y));
                Loader = new AddressableCellLoaderCore(
                    Backend, Fallback, Known, Warnings.Add);
                if (resolveCatalog) Backend.ResolveCatalog();
            }

            public void Load(CellCoord cell, int epoch)
            {
                Loader.Execute(new StreamingCommand(
                    StreamingCommandKind.Load, cell, epoch), Manager);
            }

            /// <summary>Put the manager in Requested state for a cell the
            /// way Tick does, then hand the command to the loader.</summary>
            public void RequestViaTick(Vec2 pos)
            {
                RequestViaTick(pos, 0f);
            }

            public void RequestViaTick(Vec2 pos, float now)
            {
                List<StreamingCommand> commands =
                    Manager.Tick(now, pos, Vec2.Zero);
                for (int i = 0; i < commands.Count; i++)
                    Loader.Execute(commands[i], Manager);
            }

            /// <summary>Tick at a cell centre so the manager records it
            /// Requested (production flow: loader only ever sees
            /// manager-issued commands).</summary>
            public void RequestCell(CellCoord cell)
            {
                RequestViaTick(cell.Center(32f));
            }
        }

        private static HashSet<string> CatalogOf(params CellCoord[] cells)
        {
            var set = new HashSet<string>();
            for (int i = 0; i < cells.Length; i++)
                set.Add(WestCellAddressing.Address(cells[i]));
            return set;
        }

        public static List<string> RunAll()
        {
            var failures = new List<string>();
            Action<bool, string> check = delegate(bool ok, string name)
            {
                if (!ok) failures.Add(name);
            };

            // --- Addressing: stable, round-trips, negatives included.
            CellCoord parsed;
            check(WestCellAddressing.Address(new CellCoord(-1, 0))
                      == "west/cell/-1,0", "address format");
            check(WestCellAddressing.TryParseAddress("west/cell/-2,1", out parsed)
                      && parsed == new CellCoord(-2, 1), "address round-trip");
            check(!WestCellAddressing.TryParseAddress("west:-2,1", out parsed),
                  "delta id is not an address");
            check(WestCellAddressing.ScenePath(new CellCoord(0, -1))
                      == "Assets/Scenes/WestCells/WestCell_0_-1.unity",
                  "scene path");

            // --- No synchronous completion: Execute(Load) must not report
            // DataReady on the command tick (frame-spike guard).
            {
                var f = new Fixture(CatalogOf(new CellCoord(-1, -1)), true);
                check(f.Loader.Mode
                          == AddressableCellLoaderCore.CatalogMode.Addressables,
                      "catalog mode addressables");
                f.RequestViaTick(new Vec2(-3f, -3f)); // spawn cell (-1,-1)
                check(f.Manager.StateOf(new CellCoord(-1, -1))
                          == CellState.Requested,
                      "load does not complete synchronously in Execute");
                check(f.Backend.LoadRequests.Count >= 1
                          && f.Backend.LoadRequests.Contains("west/cell/-1,-1"),
                      "backend load started for spawn cell");
                // Complete loads until spawn cell is collision-ready.
                int guard = 0;
                while (f.Manager.StateOf(new CellCoord(-1, -1))
                           == CellState.Requested && guard++ < 32)
                    f.Backend.CompleteNextLoad();
                check(f.Manager.StateOf(new CellCoord(-1, -1))
                          == CellState.CollisionReady,
                      "async completion reports data+collision ready");
                check(f.Loader.ResidentAddressableCount >= 1,
                      "resident addressable count tracks loaded scenes");
            }

            // --- Activate/deactivate/unload toggle + release exactly once.
            {
                var cell = new CellCoord(0, 0);
                var f = new Fixture(CatalogOf(cell), true);
                f.RequestCell(cell);
                object token = f.Backend.CompleteNextLoad();
                f.Loader.Execute(new StreamingCommand(
                    StreamingCommandKind.Activate, cell, f.Manager.Epoch),
                    f.Manager);
                bool active;
                check(f.Backend.ActiveByToken.TryGetValue(token, out active)
                          && active, "activate shows scene");
                f.Loader.Execute(new StreamingCommand(
                    StreamingCommandKind.Deactivate, cell, f.Manager.Epoch),
                    f.Manager);
                check(f.Backend.ActiveByToken.TryGetValue(token, out active)
                          && !active, "deactivate hides resident scene");
                f.Loader.Execute(new StreamingCommand(
                    StreamingCommandKind.Unload, cell, f.Manager.Epoch),
                    f.Manager);
                check(f.Backend.UnloadedTokens.Count == 1
                          && f.Backend.UnloadedTokens[0] == token,
                      "unload releases token exactly once");
                check(f.Loader.ResidentAddressableCount == 0,
                      "residency drops after unload");
            }

            // --- Epoch cancellation: in-flight load cancelled, late
            // completion unloaded, never reported, never fallback.
            {
                var cell = new CellCoord(0, -1);
                var f = new Fixture(CatalogOf(cell), true);
                f.RequestCell(cell);
                // Teleport/death path: epoch bump cancels in-flight.
                List<StreamingCommand> cancels = f.Manager.BumpEpoch();
                for (int i = 0; i < cancels.Count; i++)
                    f.Loader.Execute(cancels[i], f.Manager);
                object token = f.Backend.CompleteNextLoad();
                check(f.Backend.UnloadedTokens.Contains(token),
                      "cancelled load unloaded on late completion");
                check(f.Manager.StateOf(cell) == CellState.Absent,
                      "cancelled load never reported ready");
                check(f.Loader.FallbackOwnedCount == 0,
                      "cancelled load not handed to fallback");
                check(f.Loader.ResidentAddressableCount == 0,
                      "cancelled load not resident");
            }

            // --- Catalog unavailable: queued loads replay to fallback,
            // warning logged, residency still completes via fallback.
            {
                var f = new Fixture(null, false);
                f.RequestViaTick(new Vec2(-3f, -3f));
                check(f.Loader.Mode
                          == AddressableCellLoaderCore.CatalogMode.Checking,
                      "loads queue while catalog checks");
                f.Backend.ResolveCatalog();
                check(f.Loader.Mode
                          == AddressableCellLoaderCore.CatalogMode.FallbackAll,
                      "no catalog = fallback-all mode");
                check(f.Warnings.Count == 1, "fallback-all warned once");
                check(f.Backend.LoadRequests.Count == 0,
                      "no backend loads without catalog");
                for (float t = 0f; t <= 2f; t += 1f / 60f)
                    f.Loader.Pump(t, f.Manager);
                check(f.Manager.StateOf(new CellCoord(-1, -1))
                          == CellState.CollisionReady,
                      "fallback completes queued residency");
            }

            // --- Proof subset / unknown cell: per-cell fallback, mixed mode.
            {
                var inCatalog = new CellCoord(-1, -1);
                var notInCatalog = new CellCoord(1, 1);
                var outsideMap = new CellCoord(5, 5);
                var f = new Fixture(CatalogOf(inCatalog), true);
                f.Load(inCatalog, f.Manager.Epoch);
                f.Load(notInCatalog, f.Manager.Epoch);
                f.Load(outsideMap, f.Manager.Epoch);
                check(f.Backend.LoadRequests.Count == 1,
                      "only catalogued known cell uses backend");
                check(f.Loader.FallbackOwnedCount == 2,
                      "subset-missing + outside cells use fallback");
            }

            // --- Backend failure: visible warning + fallback same epoch.
            {
                var cell = new CellCoord(-1, 0);
                var f = new Fixture(CatalogOf(cell), true);
                f.RequestCell(cell);
                f.Backend.FailNextLoad("bundle missing (test)");
                check(f.Warnings.Count == 1
                          && f.Warnings[0].Contains("west/cell/-1,0"),
                      "load failure warned with address");
                check(f.Loader.FallbackOwnedCount >= 1,
                      "failed cell handed to fallback");
                for (float t = 0f; t <= 2f; t += 1f / 60f)
                    f.Loader.Pump(t, f.Manager);
                check(f.Manager.StateOf(cell) == CellState.CollisionReady,
                      "fallback completes failed cell residency");
            }

            // --- Concurrency cap: at most MaxConcurrentLoads in flight,
            // queue drains FIFO as slots free. Driven by a real manager
            // tick: 3x3 desired ring, all catalogued.
            {
                var ring = new List<CellCoord>();
                for (int y = -1; y <= 1; y++)
                for (int x = -1; x <= 1; x++)
                    ring.Add(new CellCoord(x, y));
                var f = new Fixture(CatalogOf(ring.ToArray()), true);
                f.RequestCell(new CellCoord(0, 0));
                check(f.Backend.LoadRequests.Count
                          == f.Loader.MaxConcurrentLoads,
                      "concurrency cap holds at issue");
                check(f.Loader.QueuedLoads
                          == ring.Count - f.Loader.MaxConcurrentLoads,
                      "excess loads queue");
                f.Backend.CompleteNextLoad();
                check(f.Backend.LoadRequests.Count
                          == f.Loader.MaxConcurrentLoads + 1,
                      "slot frees next queued load");
                check(f.Backend.MaxSimultaneousLoads
                          <= f.Loader.MaxConcurrentLoads,
                      "never exceeded concurrency cap");
            }

            // --- Residency cap: addressable residency capped at
            // PerformanceBudgets.MaxResidentBuiltCells (13), below the
            // 16-cell map and the 25-cell hysteresis ring; excess loads
            // queue and drain when an eviction frees a slot.
            {
                var all = new List<CellCoord>();
                for (int y = -2; y <= 1; y++)
                for (int x = -2; x <= 1; x++)
                    all.Add(new CellCoord(x, y));
                var f = new Fixture(CatalogOf(all.ToArray()), true);
                // Quadrant ticks request every West cell (min-residency
                // blocks eviction at t=0, so requests accumulate).
                f.RequestViaTick(new Vec2(-48f, -48f));
                f.RequestViaTick(new Vec2(16f, -48f));
                f.RequestViaTick(new Vec2(-48f, 16f));
                f.RequestViaTick(new Vec2(16f, 16f));
                int guard = 0;
                while (f.Loader.ResidentAddressableCount
                           < f.Loader.MaxResidentAddressableCells
                       && guard++ < 64)
                    f.Backend.CompleteNextLoad();
                check(f.Loader.MaxResidentAddressableCells
                          == Performance.PerformanceBudgets
                                 .MaxResidentBuiltCells,
                      "residency cap tied to PerformanceBudgets (13)");
                check(f.Loader.ResidentAddressableCount == 13,
                      "residency stops at cap, not at 16-cell map size");
                check(f.Loader.QueuedLoads == 3,
                      "loads beyond cap queue instead of loading");
                check(f.Loader.ResidentSlotCount() <= 13,
                      "slot count (incl. in-flight) within cap");
                // Evict one resident cell: a queued load must start.
                int requestsBefore = f.Backend.LoadRequests.Count;
                f.Loader.Execute(new StreamingCommand(
                    StreamingCommandKind.Unload, all[0], f.Manager.Epoch),
                    f.Manager);
                check(f.Backend.LoadRequests.Count == requestsBefore + 1,
                      "eviction frees slot for queued load");
                f.Backend.CompleteNextLoad();
                check(f.Loader.ResidentAddressableCount == 13,
                      "residency back at cap after drain");
            }

            // --- Perf-budget arithmetic (measured config, not POCO):
            // predictive reach vs run speed, hysteresis, activation
            // budget, cell crossing vs assumed latency.
            {
                var config = new StreamingConfig();
                check(config.Validate().Count == 0, "streaming config valid");
                float runReach = config.PredictSeconds * ElyraMetrics.RunSpeed;
                check(Math.Abs(runReach - 10.4f) < 0.01f,
                      "predictive reach at run 5.2u/s = 10.4u");
                check(runReach < config.CellSize,
                      "predictive reach inside one 32u cell");
                check(config.PredictSeconds * config.MaxPredictSpeed
                          <= config.CellSize,
                      "capped predictive reach <= one cell");
                check(config.CellSize / ElyraMetrics.RunSpeed
                          > config.AssumedLoadLatencySeconds * 4f,
                      "cell crossing ~6.2s >> assumed 1.5s load latency");
                check(config.UnloadRadius > config.LoadRadius
                          && config.MinResidencySeconds >= 5f,
                      "hysteresis band + min residency anti-thrash");
                int maxResidentRing = (2 * config.UnloadRadius + 1)
                                      * (2 * config.UnloadRadius + 1);
                check(maxResidentRing == 25,
                      "hysteresis ring bounds residency at 25 cells");
                check(config.ActivationBudgetPerTick == 2,
                      "activation budget 2/tick spreads scene activation");
                check(config.LoadRadius * config.CellSize
                          >= config.CameraHalfWidth
                             + ElyraMetrics.CameraLookahead,
                      "load ring covers camera half-view + lookahead");
                // Tie streaming config to the perf-budget constants so
                // the two cannot drift apart silently.
                check(config.CellSize
                          == Performance.PerformanceBudgets.CellSizeUnits,
                      "cell size matches perf budget (32u)");
                check(Performance.PerformanceBudgets.GroundTilesPerCell
                          == 1024,
                      "ground tiles per cell = 1024 (sync-build risk)");
                check(Math.Abs(config.AssumedLoadLatencySeconds * 1000f
                          - Performance.PerformanceBudgets
                                .CellLoadActivateMsAssumedWorst) < 0.01f,
                      "assumed latency matches budget worst case 1500ms");
                check(Performance.PerformanceBudgets.MaxActiveCells == 9
                          && Performance.PerformanceBudgets
                                 .MaxResidentBuiltCells
                             > Performance.PerformanceBudgets.MaxActiveCells,
                      "resident cap leaves hysteresis headroom over 3x3");
                check(Performance.PerformanceBudgets.SliceStreamingMs
                          <= 0.5f,
                      "streaming slice budget 0.5ms/frame (unmeasured)");
            }

            return failures;
        }
    }
}
