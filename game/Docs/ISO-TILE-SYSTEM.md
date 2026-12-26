# Eclipsia — True 2:1 Isometric Tile System + Terrain Transitions/Corners

> Bible-gap ticket 1/5, 2026-12-26. Status: **candidate** (maker
> cannot self-final; independent QC + in-engine playtest still owed).
> Authority: doc 04 art bible (§4 palette, §6 two-tier PPU) and
> `isometric-merge.md` (conditional-diagonal 47-tile default) win on
> conflict. This doc is the measured tile spec the integrator folds
> into doc 04 §6/§11; it does not change canon or the PPU standard.

## 1. Tile geometry (measured, locked tiers)

One ground cell is **1×1 ground units**. Through the one transform
(`IsoMath.GroundToRender`) it renders as a diamond exactly
**2.0 wide × 1.0 tall world units — true 2:1 dimetric**. Vertices
(render offsets from tile centre): top/NE corner `(0, +0.5)`,
right/SE `(+1, 0)`, bottom/SW `(0, -0.5)`, left/NW `(-1, 0)`.
Lattice steps: east neighbour centre `(+1, +0.5)`, north `(-1, +0.5)`
render units. Centre pivot `(0.5, 0.5)`, point filtering, no
compression, no mipmaps, binary alpha — both tiers.

| Tier | PPU | Authored size | World size |
|---|---|---|---|
| All new production sprites | 256 | **512×256 px** | 2×1 u ground diamond |
| HD detailed-pixel | 128 | **256×128 px** | 2×1 u |

Code authority: `Assets/Core/Terrain/IsoTileSpec.cs` (geometry,
cell-centre mapping, picking inverse, tier validation, deterministic
weighted interior variants). Asset authority:
`Tools/validate_iso_tiles.py` over the PNGs + `.meta` files.

### ⚠ PPU conflict — flagged, not resolved

The pasted art-bible structure specifies a **64×32 px** diamond.
64×32 is also 2:1, but it is **not** Eclipsia's cell at either locked
tier: 1.333×0.667 u at PPU 48, 0.5×0.25 u at PPU 128. Making it
2×1 u requires **PPU 32 — a third density tier**, which doc 04 §6
forbids ("the exception does not extend to … any undeclared/third
density"). Resolution adopted here, without silently changing the
shared standard: **64×32 is the reference ratio; the authored sizes
are 96×48 (×1.5) and 256×128 (×4)**, the identical geometry at the
locked tiers. `IsoTileSpec.ValidateTilePixels` rejects 64×32 at
every PPU so the third tier cannot drift in. If Neonyne/coordinator
ever wants literal 64×32 authoring, that is a PPU-standard decision
touching characters/UI/VFX, not a tile ticket.

Second flagged inconsistency: doc 04 §6 reserves HD PPU 128 for
declared props, yet 16 HD ground tiles at 256×128 already exist and
are wired (`ProductionArt.HdTiles`). They are geometrically correct
(2×1 u); whether tiles join the HD exception formally is a doc 04
decision for the integrator. Nothing was re-tiered in this ticket.

## 2. Measured state of the current tile set

`python3 Tools/validate_iso_tiles.py` (2026-12-26): **30 Production
tiles, 0 hard failures, 4 gaps.**

- 14 tiles 96×48@48, 16 tiles 256×128@128; all centre pivot, point
  filter, uncompressed, binary alpha. Geometry spec is met.
- **Gap:** the PPU-48 family shares one alpha mask, but it is inset
  ~1 px from the exact diamond: 190 gap px per 4608 interior px
  (4.1%) on the iso lattice — seams can show through. (This is the
  rejected-but-retained PPU-48 set per doc 04 §9; HD is the live
  path, so this is recorded, not fixed by repainting a dead set.)
- HD tiles: **0 lattice gaps** (seamless field, see proof image).
  9 distinct alpha masks: 8 non-grass tiles share one full-diamond
  mask; grass/transition variants each overhang slightly (blades),
  204–364 overlap px, 102–182 px diamond deviation. Overlap is
  benign for ground (same sorting band), but family geometry is not
  one shared diamond — new pieces must use the canonical mask below.
- **Gap (the bible gap): zero directional transition pieces.** The
  only transition art is 3 fringe-ring tiles
  (`tile_hd_transition_grass_{dirt,road,corruption}`): grass centre,
  foreign material on **all four edges**, chosen by noise band /
  road distance in `PlaceholderVisualMap.TileKeyFor`. No neighbour
  awareness, no straight edges, no convex/concave corners, no
  T/X junctions. Material borders therefore read as scattered
  fringe diamonds, not as boundaries.

## 3. Transition/corner logic (implemented)

`Assets/Core/Terrain/TerrainTransition.cs` — pure, deterministic,
no UnityEngine. Input: centre material id + 8 neighbour material
ids (order N,NE,E,SE,S,SW,W,NW in ground coords). Output
`TransitionPiece`: kind, same-material mask, reduced mask, blob
index, canonical (flip-reduced) mask + FlipX/FlipY, dominant foreign
material, multi-material flag.

- **Conditional-diagonal reduction** (isometric-merge default): a
  diagonal neighbour counts only when both adjacent cardinals match.
  256 masks → **47 blob pieces** (measured, self-tested).
- **Flip reduction:** a diamond sprite survives flipX/flipY/flipBoth
  only (90° rotation would swap the 2:1 axes). 47 pieces →
  **20 authored pieces per ordered material pair** (measured).
  Note the asymmetry: one edge piece flips to all 4 edges, but a
  convex corner {N,E} flips only to {S,W} — {N,W}/{S,E} needs its
  own authored piece.
- **Kinds:** Interior, ConcaveCorner (foreign diagonal only — the
  classic missing inner corner), Edge, ConvexCorner,
  OppositeEdges (1-wide strip), Peninsula (3 foreign cardinals),
  Island. Simplified art set ignoring diagonal detail:
  **8 pieces per ordered pair** (interior, edge, convex×2, concave,
  opposite, peninsula, island); interior already exists, so
  **7 new pieces per pair**. Full blob fidelity: 19 new per pair.
- Multi-material 3×3 cells resolve against the dominant foreign
  material (tie: lowest id) and are flagged; the third material is
  a decal/dressing concern, never a silent second transition.
- `ResolveAt(gx, gy, materialAt)` requires `materialAt` to be a
  pure function of world cell coords, so streaming-cell seams
  resolve identically on both sides.
- Provisional keys (`PieceKey`, pending the naming-standard
  ticket): `tile_grass`, `tile_grass_dirt_edge_n`,
  `tile_grass_dirt_convex_ne`, `tile_grass_corruption_concave_ne`,
  `tile_grass_dirt_island`. Keys name the unflipped piece; the
  renderer applies FlipX/FlipY (UV swap in the ground merger)
  instead of authoring mirrored files.

Tests: `TerrainTransitionSelfTests` (geometry, picking incl.
negative cells and diamond edges, tier rejection incl. 64×32,
47/20 counts, classification, flip invariance, L-region
convex/concave, dominant-foreign, keys, variant determinism) +
EditMode wrapper `IsoTileTransitionTests`. Mutation-checked:
inverting Interior/ConcaveCorner fails 7 checks.

Proof: `Docs/iso-tile-proof.png` — **diagram, not an in-game
screenshot**: existing HD candidate tiles composited on the 2:1
lattice with the real `TerrainTransition` kind dotted per cell
(edge/convex/concave/opposite all land on the true borders).
In-engine screenshot is **unproven** (Unity lockfile present,
parallel agents; no editor launch in this ticket).

## 4. Art inventory still needed (candidate art, not placeholders)

Per ordered pair (centre→foreign), simplified set first, HD
256×128@128, canonical exact-diamond alpha mask, centre material
dominant, foreign material as an edge band following the diamond
edge, no baked props/shadows/rim that doubles at borders, palette
semantics hard (purple = corruption only, red = danger/heraldic
only, white = crystals only, navy = church only):

1. grass→dirt, grass→road, grass→corruption (pairs the fringe
   tiles already imply) — 7 pieces each.
2. Then dirt→road, stone→grass, marble/sanctuary→grass,
   dirt→grass, corruption→grass (reverse pairs are separate
   ordered sets; do not assume symmetry).
3. Full 20-piece blob sets only if diagonal detail reads wrong
   with the simplified set in-engine.

Fringe-ring tiles stay as interior-adjacent dressing variants;
they are not edge pieces and must not be wired as such. New pieces
are **candidates** until independent QC (consistency + measured
rubric + in-engine sorting/readability playtest); maker cannot
self-final. No placeholder pieces were created in this ticket.

## 5. Integration recipe (not wired yet — deliberate)

Ground building is shared/hot (`GreyboxLevelBuilder`,
`PlaceholderVisualMap`, `ProductionArt`) with parallel tickets, and
directional art does not exist yet, so wiring now would be a no-op
fallback or a magenta regression. When pieces land, integration is:

1. Material field: map `TileKeyFor` families to material ids
   (grass/dirt/road/stone/marble/plaza/field/graves/crater/
   corruption) in Data; `materialAt` stays a pure function of
   (zone, gx, gy) via the existing noise/road rules.
2. In `BuildGroundColumns`, resolve each cell with
   `TerrainTransition.ResolveAt`; interior/edge/corner key from
   `PieceKey`; missing piece = loud magenta + LogError (existing
   candidate rule), never silent fringe substitution.
3. `GroundMerger.AddSprite` gains FlipX/FlipY as UV swaps
   (u0↔u1, v0↔v1) — no extra renderers, same merged mesh.
4. Re-run `validate_iso_tiles.py --strict` (gaps must reach 0 for
   authored pairs), self-tests, and an in-engine border walk-test
   screenshot at phone resolution before any production claim.

## 6. Decisions for coordinator/Neonyne

- Literal 64×32 authoring vs locked tiers (§1): recommend keeping
  96×48/256×128; 64×32 stays reference ratio.
- Formalise HD tiles in doc 04 §6 exception, or re-author tiles at
  PPU 48 (density-gap decision already open for Elyra/cast).
- Simplified 8-piece vs full 20-piece sets per pair (§4), and pair
  priority order.
