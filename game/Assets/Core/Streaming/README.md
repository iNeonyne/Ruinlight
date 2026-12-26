# Streaming (ticket C — residency proof)

Pure C# cell-residency logic for the seamless open world. No UnityEngine,
no Addressables, no scenes: this is the decision layer, proven headless.
Design source: `level_design` skill, "Open world: seamless chunks,
invisible streaming". Cells are loading units only — authored layout,
paths, landmarks and arenas ignore cell borders.

## Files

| File | Role |
|---|---|
| `CellCoord.cs` | Cell address, floor-division world mapping, stable `region:x,y` IDs |
| `StreamingConfig.cs` | Tunables sized from `ElyraMetrics` + `Validate()` invariants |
| `StreamingManager.cs` | The one residency authority: desired set, commands, epoch, pins, dep refcounts |
| `WorldDeltaStore.cs` | Delta persistence by stable entity ID; unflushed deltas pin cells |
| `StreamingSimulation.cs` | Deterministic seam-walk proof (fake loader, 60 Hz walker) |
| `StreamingSelfTests.cs` | `RunAll()` framework-free tests; empty list = pass |

Gameplay side: `Assets/Gameplay/Streaming/` (`ICellLoader` seam,
`FakeCellLoader`, `StreamingDirector` MonoBehaviour, not in any scene).

## Rules implemented

- **Predictive residency**: desired = current cell + load ring + cells
  entered within `PredictSeconds` at velocity capped to
  `MaxPredictSpeed` (dash peak must not over-request) + quest/sanctuary
  pins. At the default 32 u cell the ring already covers the 2 s reach;
  prediction is margin for smaller dense-area cells / faster traversal,
  and is tested where it bites (16 u cells).
- **Hysteresis**: `UnloadRadius > LoadRadius` plus minimum residency.
  Cells leaving the desired set deactivate to resident-inactive inside
  the band; border pacing causes zero load/unload thrash (tested).
- **States**: Requested → DataReady → CollisionReady → Active, separate
  gates. Activation is budgeted per tick, current cell first; nothing
  activates before its collision exists.
- **Epoch**: fast travel/death bumps the epoch; in-flight requests are
  cancelled and stale completions rejected. Arrived data stays valid.
- **Delta persistence**: only changes saved, keyed by stable IDs,
  deterministic line format v1, refuse-newer on load. A cell with
  unflushed deltas is never evicted, so collected rewards never respawn.
- **Shared deps**: atlases/materials refcounted across resident cells.
- **Honest failure**: `CurrentCellReady == false` means residency cannot
  keep up; the adapter gates traversal (transition), never invisible
  walls or missing floor.

## Proof

`StreamingSimulation.RunSeamWalk`: east at run speed with dash bursts,
diagonal NE, back west, 20 s border pacing, teleport 10 cells (epoch
bump), fake loader at 0.40 s data + 0.25 s collision latency (+jitter).
Pass = zero stall ticks, zero view-gap ticks (every cell intersecting
the camera ground view at least CollisionReady) after warmup, bounded
residency, activation budget held, teleport recovery bounded.

## Not yet / next tickets

- Addressables additive cell scenes behind `ICellLoader`
  (`com.unity.addressables` 2.7.4 already pinned, official Unity
  package — no licence blocker; scene work deferred until this proof
  and the POCO trace exist).
- POCO residency trace: replace assumed latency/overlap numbers with
  measured load+activate time, frame p95/max across seams, peak memory.
- Authored overlap content (≥ camera half-view + lookahead) with
  single-owner border props and stable IDs.
- Cross-cell actor ownership transfer; distance-scaled AI ticking.
- A `Requested` cell whose loader never completes stays resident until
  epoch cancel — loaders must surface load failure, not swallow it.
