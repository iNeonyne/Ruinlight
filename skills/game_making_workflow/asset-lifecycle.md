# Asset lifecycle and manifest contract

Every production asset has one stable ID, one accountable owner, one canonical source file and an explicit status. Filenames are not identity; IDs are never reused. Removed assets are tombstoned rather than silently recycled.

## Lifecycle

`BRIEF → CONCEPT → IDENTITY_APPROVED → IN_PRODUCTION → TECH_VALIDATED → INTEGRATED → CONSISTENCY_REVIEWED → QC_APPROVED → PLAYTESTED → FINAL`

Allowed side states: `BLOCKED`, `REJECTED`, `DEPRECATED`, `TOMBSTONED`. Record the previous state and reason when moving to a side state. Do not skip required stages; low-risk assets may combine review sessions but must retain evidence for each applicable check.

- **BRIEF:** purpose, player-facing use, source authority, constraints and acceptance checks.
- **CONCEPT:** exploration only; not production-ready or canon.
- **IDENTITY_APPROVED:** style, silhouette, palette/material and key design decisions approved by the appropriate owner.
- **IN_PRODUCTION:** maker creates the asset against the approved brief.
- **TECH_VALIDATED:** dimensions, format, import settings, pivots, animation, collision, sorting and runtime constraints checked.
- **INTEGRATED:** appears in its target scene/system; integration commit recorded.
- **CONSISTENCY_REVIEWED:** checked against the relevant style family and neighbouring content.
- **QC_APPROVED:** independent reviewer approves the exact asset revision.
- **PLAYTESTED:** evaluated in its actual gameplay context where applicable.
- **FINAL:** all required evidence exists; final status is granted by independent QC, not by the maker.

A concept can be rejected without being deleted. Reopening a final asset creates a new revision and returns it to the appropriate earlier state; preserve the prior approved revision.

## Manifest fields

Use YAML, JSON or CSV consistently within a project. The reusable YAML entry template is `templates/asset-manifest-entry.yaml`. The following fields are required unless explicitly marked optional:

| Field | Meaning |
|---|---|
| `id` | Stable unique ID, never reused |
| `name` | Human-readable asset name |
| `type` | Character, environment, prop, tile, VFX, UI, audio, animation, etc. |
| `source_path` | Canonical editable source path |
| `runtime_paths` | Integrated output paths |
| `status` | Lifecycle status above |
| `owner` | Accountable maker/integrator |
| `revision` | Asset revision or source commit |
| `source_authority` | Brief/spec/canon reference and revision |
| `license_provenance` | Original / generated / third-party; licence and attribution where relevant |
| `dimensions` | Pixel dimensions or duration/channel data as appropriate |
| `world_size` | World-space footprint where applicable |
| `density` | PPU or other project density where applicable |
| `pivot` | Pivot convention/coordinates where applicable |
| `animation` | Frame size, frame count, frame rate/timing, loop and event notes where applicable |
| `palette_material` | Palette/material family reference |
| `collision_sorting` | Collision footprint, sorting anchor/layer or explicit N/A |
| `integration_target` | Scene, prefab, addressable group, UI screen or audio bus |
| `evidence` | Brief, previews, validation logs, captures, review and playtest references |
| `known_limits` | Unverified assumptions, platform limits, known defects |
| `supersedes` | Optional prior asset ID/revision |

## Example

```yaml
id: ENV-PROP-0001
name: Broken Sanctuary Pillar
type: environment_prop
source_path: Art/Environment/Pillars/BrokenSanctuaryPillar.aseprite
runtime_paths:
  - Assets/Art/Environment/Pillars/BrokenSanctuaryPillar.png
status: IN_PRODUCTION
owner: environment-art
revision: 1
source_authority: docs/ART_BRIEF_SANCTUARY_PILLAR.md@rev-1
license_provenance: original
dimensions: 128x256
world_size: 0.5x1.0
density: 256
pivot: bottom-center
animation: null
palette_material: palette/ruined-stone
collision_sorting: footpoint-sorting; collision-none
integration_target: FirstArea/Sanctuary
evidence:
  brief: docs/ART_BRIEF_SANCTUARY_PILLAR.md
  preview: Art/Reviews/ENV-PROP-0001/
known_limits:
  - In-engine lighting review not yet complete
supersedes: null
```

The example is illustrative, not a claim that this asset exists. Adapt optional technical fields to the asset type; do not fill unknown values with guesses. Use `unknown` or `N/A` with a reason.

## Enforcement

- Validate unique IDs, allowed statuses, required fields and referenced paths.
- Block promotion to FINAL if provenance, technical checks, integration or independent QC evidence is missing.
- Generate status dashboards from the manifest rather than maintaining a second manually edited status list.
- Tombstones retain ID, removal reason, date/revision and replacement ID if any.
