using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Streaming;
using UnityEngine;

namespace Eclipsia.Gameplay.Streaming
{
    /// <summary>
    /// MonoBehaviour host for the pure StreamingManager: feeds it the
    /// player's ground-plane position/velocity at the 60 Hz sim rate and
    /// executes its commands through an ICellLoader. Owns no residency
    /// rules itself — every decision lives in Core and is headless-tested.
    ///
    /// Not wired into any scene yet (ticket C is the logic proof). To use
    /// in a greybox scene: add to the persistent base scene, set
    /// GroundPositionProvider to Elyra's ground-plane Vec2 (her transform
    /// is render space, NOT ground space — reading it as X/Z would stream
    /// the wrong cells), and Configure() a real loader (WestCellLoader
    /// for greybox, Addressables later). Fast travel / death: call
    /// PrepareTeleport (epoch bump + destination pin), keep the transition up until
    /// ViewReady at the destination, then CommitTeleport and hard-cut
    /// the camera — never drop the player into a non-active cell or a
    /// view with missing ground at its edge.
    /// </summary>
    public sealed class StreamingDirector : MonoBehaviour
    {
        [Tooltip("Legacy fallback only: read as ground X/Z when GroundPositionProvider is unset. Elyra's transform is render space, so prefer the provider.")]
        public Transform Player;

        /// <summary>
        /// Elyra's ground-plane position in Vec2 ground coords (x = east,
        /// y = north), e.g. () => elyra.GroundPosition. This is the
        /// correct source for residency: the isometric transform is
        /// render space, so deriving ground position from it streams
        /// wrong cells. When set, Player may be left unassigned. When
        /// unset, TickOnce falls back to the old transform X/Z read.
        /// </summary>
        public System.Func<Vec2> GroundPositionProvider;

        private StreamingManager _manager;
        private WorldDeltaStore _deltas;
        private ICellLoader _loader;
        private float _simTime;
        private float _tickAccumulator;
        private Vec2 _lastPos;
        private bool _hasLastPos;
        private CellCoord _teleportPin;
        private bool _hasTeleportPin;

        public StreamingManager Manager { get { return _manager; } }
        public WorldDeltaStore Deltas { get { return _deltas; } }

        /// <summary>False while residency cannot keep up. Callers gate
        /// traversal honestly (transition/gate); never invisible walls.</summary>
        public bool CurrentCellReady
        {
            get { return _manager != null && _manager.CurrentCellReady; }
        }

        /// <summary>Commit gate for teleport/respawn at a destination:
        /// every cell in the camera view there is collision-ready.</summary>
        public bool ViewReady(Vec2 destination)
        {
            return _manager != null && _manager.ViewReady(destination);
        }

        private void Awake()
        {
            _deltas = new WorldDeltaStore();
            _manager = new StreamingManager(new StreamingConfig(), _deltas);
            // Keep a loader Configure()d before Awake (inactive object);
            // only default to the fake when nobody configured one.
            if (_loader == null) _loader = new FakeCellLoader();

            List<string> errors = _manager.Config.Validate();
            foreach (string error in errors)
                Debug.LogError("[Streaming] config invalid: " + error, this);
        }

        /// <summary>Swap the loader (Addressables loader later). Call
        /// before the first tick; in-flight fake loads are abandoned and
        /// the epoch bump invalidates their completions.</summary>
        public void SetLoader(ICellLoader loader)
        {
            if (loader == null) return;
            _loader = loader;
            if (_manager == null) return; // pre-Awake: Awake keeps this loader
            foreach (StreamingCommand cmd in _manager.BumpEpoch())
                _loader.Execute(cmd, _manager);
        }

        /// <summary>Configure the loader before the first tick (the
        /// integrator's setup call; same swap + epoch bump as SetLoader).
        /// Safe before Awake too: the loader is stored and Awake will not
        /// replace it with the fake.</summary>
        public void Configure(ICellLoader loader)
        {
            SetLoader(loader);
        }

        /// <summary>Begin fast travel / sanctuary respawn: cancel stale
        /// in-flight loads and pin the destination so it streams in
        /// before the player is committed there.</summary>
        public void PrepareTeleport(Vec2 destination)
        {
            foreach (StreamingCommand cmd in _manager.BumpEpoch())
                _loader.Execute(cmd, _manager);
            _teleportPin = CellCoord.FromWorld(destination, _manager.Config.CellSize);
            _hasTeleportPin = true;
            _manager.SetPinned(_teleportPin, true);
            _hasLastPos = false; // velocity estimate must not span the jump
        }

        /// <summary>Destination reached and committed; the pin's job is
        /// done and normal residency rules take over.</summary>
        public void CommitTeleport()
        {
            if (!_hasTeleportPin) return;
            _manager.SetPinned(_teleportPin, false);
            _hasTeleportPin = false;
        }

        private void Update()
        {
            if (_manager == null) return;
            if (GroundPositionProvider == null && Player == null) return;

            // Fixed 60 Hz residency decisions, matching the combat sim;
            // render rate never changes streaming behaviour.
            _tickAccumulator += Time.deltaTime;
            while (_tickAccumulator >= ElyraMetrics.SimStep)
            {
                _tickAccumulator -= ElyraMetrics.SimStep;
                _simTime += ElyraMetrics.SimStep;
                TickOnce();
            }
        }

        private void TickOnce()
        {
            // Ground coords from the provider (Elyra's Vec2 ground
            // position). Fallback only: world X = east, world Z = north
            // off the transform — wrong for the iso render transform,
            // kept so pre-provider greybox wiring keeps its behaviour.
            Vec2 pos = GroundPositionProvider != null
                ? GroundPositionProvider()
                : new Vec2(Player.position.x, Player.position.z);
            Vec2 velocity = _hasLastPos
                ? (pos - _lastPos) * (1f / ElyraMetrics.SimStep)
                : Vec2.Zero;
            _lastPos = pos;
            _hasLastPos = true;

            _loader.Pump(_simTime, _manager);
            List<StreamingCommand> commands = _manager.Tick(_simTime, pos, velocity);
            foreach (StreamingCommand cmd in commands)
                _loader.Execute(cmd, _manager);
        }
    }
}
