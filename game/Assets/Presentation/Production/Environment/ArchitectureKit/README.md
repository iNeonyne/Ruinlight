# Modular Architecture Kit — candidate (maker; independent QC owed)

Bible-gap ticket 2/5, 2026-12-26. Prefab-equivalent definitions +
placement/sorting/collision contract for pillars, stairs, doors,
windows, roofs, floors, bridges, towers and ruined/corrupted
variants. **Status: candidate** — maker-built, not final QC
(doc 04 §1). No placeholders: pieces without finished art are
`art_needed` specs with no sprite; placing one fails loudly.

- Canonical data: `architecture_kit_manifest.json` (this folder),
  mirrored in code by `Assets/Data/ArchitectureKit.cs`
  (`ArchitectureKit.Pieces`, pure C#, no UnityEngine).
  `Tools/validate_architecture_kit.py` cross-checks manifest ↔ C#
  ↔ PNG files on disk; `ArchitectureKitSelfTests` checks the rules
  headless. Keep all three in sync — validator enforces it.
- **Walls are external.** Wall runs / wall-connection geometry is
  owned by the modular-walls ticket. This kit only declares the
  socket contract walls mate with: 2.0u run module, 0.5u thick
  footprint, declared height 1.55u, `WallRun`/`WallCorner` sockets
  at both ends. Kit pieces never redefine walls.

## Contract

- Module grid 1u; placement origins snap 0.5u; footprint sizes
  authored in 0.1u steps to the measured visual base (house
  3.0×1.7, pillar 0.8) so Elyra never bumps air.
- HD detailed-pixel tier (doc 04 §6): PPU 128, foot pivot
  (0.5, 0.02), binary alpha, point filter, no compression, one
  declared world height per piece kind, density 110–240 px/unit
  (floor tiles: px per footprint unit).
- Collision: footprint is the only shape. `BlockingTall` blocks
  every height band, `BlockingBand` its own band; stairs/bridge
  decks/floors are walkable and need Core `Stair`/`Terrace` data
  authored by the level (visual alone never lifts Elyra); arches
  and open doors are pass-through (gating = separate toggleable
  blocker); roofs/windows are overhead, no ground blocker.
- Sorting: foot-Y key `IsoMath.SortingOrder(footprint centre,
  band)`, same as props/actors; floors −300 (ground decal);
  roofs/windows overhead-fade when Elyra is behind/under them.
- Sockets mate only same-kind on facing edges
  (`ArchitectureKit.CanMate`): WallRun, WallCorner, PillarTop/Base,
  StairTop/Bottom, DoorOpening, WindowOpening, RoofEave/Ridge,
  BridgeEnd, TowerTop, FloorEdge.
- Palette semantics (doc 04 §4, hard): white = crystals only;
  purple = corruption (black-violet cracked/glowing) or Elyra
  lining, never roofs/cloth/accents; red = telegraphs/gems/
  heraldic cross, muted brick roof planes only (≤35% opaque,
  never coral); navy = church banners/signage only (≤10% opaque,
  ≤1 banner per village prop), never roofs/walls/awnings; gold =
  sanctuary fittings + Radiance edge only.

## Kingdom architecture identity (West first/full)

One shared Threnos root, then divergence (doc 04 §10); mixed
populations everywhere, never species-exclusive styling.

| Kingdom | Identity |
|---|---|
| **West** (Aldenmere, ruined, no king) | Classical Threnos echo: white marble columns/arches, warm cracked stone, timber-and-plaster village houses, muted brick gable roofs, square watchtowers, navy church banners with red cross, gold only on sanctuary fittings. Battlefield ruins overgrown; corruption black-violet where it touched. **Full kit below.** |
| South (Kharum Gathering) | No throne, no permanent capital: hide/reed/bone-wood seasonal structures, communal pots, story-fire circles, hunt-law posts, ochre/umber pigments. Nothing monumental. |
| East (Karadun) | Terraced forge-city: dark basalt, dwarf-cut stone, iron/brass fittings, lift towers, squat buttressed silhouettes, ember-orange glow in openings only, high gate toward dragon peaks. |
| North (Lirathen) | Frozen-lake archive-city: pale ice-stone, silvered timber, frost-etched glass, tall narrow spires, steep snow roofs, arched archive windows, pale silver-blue ice light. |
| Center (Threnos) | Shared root at grandest scale: white marble, gold pantheon-shrine fittings, common road/bridge/sanctuary forms — broken, ending as memorial garden, never a restored empire. |

South/East/North/Center pieces are identity + spec stage until
their chapters author art (concept first, Consistency/QC gate).

## West kit inventory (32 pieces)

Wired to existing HD art (16): marble pillar (final HD-10),
broken pillar, terrace stairs ×2 (NW/NE), house door closed/open,
marble arch gate (final HD-10), fence gate, floorboards floor,
Veywatch watchtower, broken balustrade, Briarford house (final
HD-10), Alba house, Briarford house B, Millow mill, Millow silo.
All candidate except the three HD-10 final kinds; Resources copies
byte-identical to source PNGs (validator-checked).

`art_needed` specs (15, full spec in manifest notes): corrupted
pillar, ruined stairs, navy church door, shuttered / arched-church
/ ruined windows, gable / hip-tower / collapsed roofs, marble
sanctuary + cracked-ruin floors, stone-arch + plank-ruined
bridges, ruined tower, intact balustrade. Rooftop treatment was a
doc 07 open gap; the roof pieces above are the kit contract for
it, art still owed — not a silent final design.

## Placement recipe

1. Snap origin to 0.5u; pick band; rotate for NE runs.
2. Add `ArchitectureKit.BlockerFor(...)` if non-null.
3. Author Core `Stair`/`Terrace` for stairs/bridges/terraces.
4. Sort with `ArchitectureKit.SortingOrderFor(...)`; overhead
   pieces fade behind Elyra.
5. Mate sockets; a door/stair/bridge clear width is ≥1.2u
   (2× Elyra foot width) on required paths.
