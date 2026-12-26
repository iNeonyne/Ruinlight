# Gameplay streaming adapter (ticket C)

Unity-facing seam for the pure residency logic in
`Assets/Core/Streaming/` (read its README first). No scene wiring and no
Addressables calls in this ticket.

- `ICellLoader.cs` — loader interface + `FakeCellLoader` (deterministic
  latency, records live cells) for greybox seam walks.
- `StreamingDirector.cs` — MonoBehaviour host: 60 Hz manager ticks from
  the player transform, command execution, teleport prepare/commit
  (epoch bump + destination pin, commit only when `CurrentCellReady`).

Next: Addressables additive-scene loader implementing `ICellLoader`
(package already pinned, no licence blocker), persistent base scene,
POCO residency trace. Until then the fake loader is proof scaffolding,
not production content.
