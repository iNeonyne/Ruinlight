# Asset spec — <name>

- ID: `asset_<slug>` · Type: sprite / tile / animation / VFX / audio / UI
- Status: PRODUCTION / IN_REVIEW / PLACEHOLDER (testing-only, labelled;
  first-area assets are production, not placeholder) · Owner:
- Source/reference + licence/provenance (free assets only; CC0 only if
  it fits, recoloured/reworked; Asset Store files stay out of repo):

## Purpose & visual requirements
- In-game purpose, silhouette, palette hexes, style-family check against
  Elyra + unified cast, signature details, do-not-change list:
- Presentation: white/light/dark/battlefield at gameplay scale on
  POCO X6 Pro 5G, contact shadow separate, binary alpha:

## Technical requirements (locked values)
- Dimensions/cell: · **256 PPU for new world-space art** (UI: screen-space rules) · legacy PPU + migration status if applicable · foot-centre pivot from metadata ·
  point filtering, no compression, integer scaling, atlas padding ≥4 px:
- Sorting band/role + occlusion cases: · Collision footprint if any:
- Animation states/timings/directions (16-dir hero/boss target; mirror
  only after asymmetry audit): · Source files vs exports (separate;
  export preset recorded; `.meta`/GUID preserved):

## Dependencies & acceptance
- Depends on / blocks: · Final Assets Space entry when production-final:
- Evidence: in-context capture, import check, reviewer verdict:

## Manifest fields (one row per shipped asset)
Record these in the asset manifest when the asset lands; a spec without
a manifest row is not integrated, and a row without a spec is untracked.
| Field | Value |
|---|---|
| Stable ID + project path (+ `.meta` GUID, never regenerated) | |
| Kind / variant (base, corrupted, directional set) + supersedes ID | |
| Source file + export preset/version; content hash of the export | |
| Import settings (PPU, filter, compression, atlas/page, padding) | |
| Size on disk + in build; Addressables group / build inclusion | |
| Dependencies (materials, atlases, audio, other assets) | |
| Licence/provenance + reviewer verdict + verified-in build/revision | |
Hash or GUID changing without a spec change is a review flag, not a
routine update: it means the shipped bytes moved under the same name.
