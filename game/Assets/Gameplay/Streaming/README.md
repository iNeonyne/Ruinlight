# Gameplay streaming adapter (ticket C)

Unity-facing seam for the pure residency logic in
`Assets/Core/Streaming/` (read its README first). Wired in
GreyboxBootstrap: persistent base scene + Addressables proof loader
with WestCellLoader fallback (Docs/ADDRESSABLES-PROOF.md).

- `ICellLoader.cs` — loader interface + `FakeCellLoader` (deterministic
  latency, records live cells) for greybox seam walks.
- `StreamingDirector.cs` — MonoBehaviour host: 60 Hz manager ticks from
  the player transform, command execution, teleport prepare/commit
  (epoch bump + destination pin, commit only when `CurrentCellReady`).

- `AddressableCellLoaderCore.cs` — pure loader state machine
  (catalog check, bounded concurrency, 13-cell residency cap, epoch
  cancellation, per-cell fallback); `AddressablesCellSceneBackend.cs`
  — real Addressables additive scenes (2.7.4, already pinned);
  `AddressableCellLoaderSelfTests.cs` — fake-backend headless proof.
  Editor generation: `Assets/Editor/AddressablesWestCells.cs`
  (proof subset 2x2 cells; all-16 is a menu action).

Next: POCO residency trace (load/activate ms, memory, seam frame p95);
the fake loader remains proof scaffolding, not production content.
