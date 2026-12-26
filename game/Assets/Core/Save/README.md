# Eclipsia Core — Save (ticket B)

Atomic, versioned save files. Pure C#, **no `UnityEngine`** (Core is
`noEngineReferences`), no package owns the save format. Namespace:
`Eclipsia.Core.Save`. Rules source: `eclipsia_game_dev` skill,
`ui-systems-specs.md` Save integrity / tamper handling.

## Files

| File | Owns |
|---|---|
| `SaveData.cs` | Plain-data payload (stable IDs, numbers, flags only), sane-range bounds validation |
| `SaveSerializer.cs` | Envelope `{schemaVersion, checksum, payload}`, SHA-256 over raw payload, refuse-newer, ordered one-step migrations, unknown-field tolerance |
| `SaveStore.cs` | Atomic write (temp + flush + backup rotate + rename), primary→backup load, corrupt quarantine (never delete), separate throttled autosave file, `ISaveFileSystem` seam |
| `SaveSelfTests.cs` | Framework-free `RunAll()`; empty = pass. In-memory FS with crash fault injection |

## Contract for the integrator

- Construct once: `new SaveStore(Path.Combine(Application.persistentDataPath, "saves"))`.
- Autosave only at safe boundaries (sanctuary rest/arrival, fast-travel
  arrival, death respawn, region transition) — never mid-combat or
  mid-telegraph. `SaveStore` throttles (30 s default) but cannot see
  combat state; the caller guarantees the boundary.
- On `LoadedFromBackup`, tell the player the primary was unusable and
  the backup was restored. On `RefusedNewerVersion`, tell them to
  update; nothing was touched. On `NoValidSave`, offer new game —
  corrupt files are quarantined as `*.corrupt-<ticks>`, never deleted,
  never auto-wiped.
- Validate-then-apply: a `SaveData` from `Load*` is already validated;
  never apply a hand-built one to live state without `Validate()`.
- Schema changes: bump `SaveData.CurrentSchemaVersion`, add one
  `MigrateOneStep` case, add a kept fixture in `SaveSelfTests`
  (never edit old fixtures). Additive fields within a version are
  safe (missing = default, unknown = ignored).
- Checksum detects corruption/casual edits only; it is not anti-cheat.
  Bounds validation is the real defence.
- Slot count/model is still Neonyne's decision; indexed manual slots
  (0–7) + one autosave file is only the separation principle.
