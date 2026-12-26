# Eclipsia Gameplay — Sanctuary (ticket B)

Discover / rest-heal / fast-travel / death-return state machine.
Namespace: `Eclipsia.Gameplay.Sanctuary`. Persistence is
`Eclipsia.Core.Save`; this folder owns rules only.

Canon: death returns Elyra to the last sanctuary as a **gameplay rule
only** — no in-story explanation, nothing here carries story text.
Dawnbrand's Ch.1 sanctuary resonance hooks onto `Rested` from
content wiring; it is not decided in this folder.

## Files

| File | Owns |
|---|---|
| `SanctuaryService.cs` | Registry, discover-once, rest (heal + respawn point + autosave request), fast-travel gating matrix, death respawn plan, save sync by stable ID |
| `SanctuaryZone.cs` | Thin scene adapter: authored id/region/respawn point/radius, ground-plane `Contains()` (greybox has no physics triggers — poll on sim tick or key off `CurrentZoneId`) |
| `SanctuarySelfTests.cs` | Framework-free `RunAll()`; empty = pass |

## Contract for the integrator

1. Register defs at bootstrap (`SanctuaryZone.BuildDef()` per placed
   zone, or authored `SanctuaryDef`s). Gate 1A id is `"sanctuary"`,
   matching the `Gate1ALevel` zone id; respawn point still needs
   authoring at the shrine (terrace centre is only a placeholder).
2. Zone entry → `Discover(id)`; interact/rest → `Rest(id, health)`,
   then autosave if `AutosaveRequested`.
3. Fast-travel UI lists discovered sanctuaries; call
   `TryFastTravel(currentId, targetId, inCombat, health)` and show
   the refusal reason. On success, prepare the destination before
   committing the teleport (streaming rule), hard-cut via
   `ElyraController.Teleport(def.RespawnPoint)`, autosave.
4. On death: `OnDeath(health, level.Spawn)` → hard-cut to
   `plan.Position` (camera snaps, no interpolation smear), autosave.
5. Save/load: `ApplyToSave(data)` before every write;
   `LoadFromSave(data)` after a validated load.

## Flagged assumptions (playtest / Neonyne decision, change in one place)

- Fast-travel arrival counts as rest (full heal + respawn point move).
- Death has no currency/progress penalty (none decided in canon).
- Rest/fast-travel/death all request autosave; `SaveStore` throttles.
