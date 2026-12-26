using System;

namespace Eclipsia.Core.Terrain
{
    /// <summary>
    /// Measured true-2:1 isometric tile geometry (bible-gap ticket 1/5,
    /// 2026-12-26). One ground cell is 1x1 ground units; through
    /// IsoMath.GroundToRender it renders as a diamond exactly
    /// 2.0 wide x 1.0 tall world units (2:1 dimetric). Every ground
    /// tile sprite, in either locked PPU tier, is that diamond at
    /// centre pivot (0.5, 0.5):
    ///
    ///   PPU 48 tier  (characters/tiles/UI/VFX):  96x48 px  = 2x1 u
    ///   HD PPU 128 tier (declared HD props):    256x128 px = 2x1 u
    ///     (HD ground tiles already in Production/Environment use
    ///      this size; doc 04 section 6 reserves the HD tier for
    ///      declared props, so HD tiles are a declared exception in
    ///      practice - flagged in Docs/ISO-TILE-SYSTEM.md, not
    ///      silently re-tiered here.)
    ///
    /// PPU CONFLICT, flagged not resolved: the pasted art-bible
    /// structure specifies a 64x32 px diamond. 64x32 is also 2:1,
    /// but at Eclipsia's tiers it is 1.333x0.667 u (PPU 48) or
    /// 0.5x0.25 u (PPU 128) - neither is the 1x1 ground cell, and
    /// making it 2x1 u needs PPU 32, a third density tier that
    /// doc 04 section 6 forbids. So 64x32 is kept below as a
    /// REFERENCE ratio only; the authored sizes are 96x48 / 256x128,
    /// which are the same geometry scaled x1.5 / x4. Changing the
    /// shared PPU standard is a Neonyne/coordinator decision, never
    /// a ticket-local change.
    ///
    /// Neighbour order everywhere in this folder (ground coords,
    /// x east, y north): 0=N(0,+1) 1=NE(+1,+1) 2=E(+1,0)
    /// 3=SE(+1,-1) 4=S(0,-1) 5=SW(-1,-1) 6=W(-1,0) 7=NW(-1,+1).
    /// Cardinal neighbours share a diamond edge; diagonal neighbours
    /// touch only at a diamond vertex.
    /// </summary>
    public static class IsoTileSpec
    {
        // Ground cell + rendered diamond, world units.
        public const float CellGroundSize = 1f;
        public const float DiamondWidthUnits = 2f;
        public const float DiamondHeightUnits = 1f;
        public const float DiamondRatio = 2f; // width : height

        // Locked PPU tiers (doc 04 section 6). Do not add a tier here.
        public const int Tier48Ppu = 48;
        public const int Tier48WidthPx = 96;
        public const int Tier48HeightPx = 48;
        public const int TierHdPpu = 128;
        public const int TierHdWidthPx = 256;
        public const int TierHdHeightPx = 128;

        // Pasted-bible reference diamond: ratio authority only.
        // ImpliedPpu is what 64x32 would need to cover a 1x1 cell;
        // it is NOT an approved tier (see class summary).
        public const int ReferenceWidthPx = 64;
        public const int ReferenceHeightPx = 32;
        public const int ReferenceImpliedPpu = 32;

        // Centre pivot for every ground tile, both tiers.
        public const float PivotX = 0.5f;
        public const float PivotY = 0.5f;

        /// <summary>Neighbour ground offsets, order N,NE,E,SE,S,SW,W,NW.</summary>
        public static readonly int[] NeighbourDx = { 0, 1, 1, 1, 0, -1, -1, -1 };
        public static readonly int[] NeighbourDy = { 1, 1, 0, -1, -1, -1, 0, 1 };
        public static readonly string[] NeighbourNames =
            { "n", "ne", "e", "se", "s", "sw", "w", "nw" };

        /// <summary>Diamond vertices as render offsets from the tile
        /// centre, order: top (NE ground corner), right (SE),
        /// bottom (SW), left (NW). Derived from IsoMath, not eyeballed:
        /// ground corner offset (dx,dy) renders at (dx-dy, (dx+dy)/2).</summary>
        public static readonly Vec2[] VertexOffsets =
        {
            new Vec2(0f, 0.5f),   // top
            new Vec2(1f, 0f),     // right
            new Vec2(0f, -0.5f),  // bottom
            new Vec2(-1f, 0f),    // left
        };

        /// <summary>Render-space centre of ground cell (gx, gy), where
        /// the cell covers [gx, gx+1] x [gy, gy+1]. This is the one
        /// centre mapping ground placement must use (cell-centre
        /// authority, isometric-merge).</summary>
        public static Vec2 CellCentreRender(int gx, int gy)
        {
            return IsoMath.GroundToRender(
                new Vec2(gx + 0.5f, gy + 0.5f), 0f);
        }

        /// <summary>Picking inverse: render point -> ground cell.
        /// Explicit floor after the inverse transform, so negative
        /// coordinates and diamond corners resolve to the cell whose
        /// diamond actually contains the point.</summary>
        public static void RenderToCell(Vec2 render, out int gx, out int gy)
        {
            Vec2 ground = IsoMath.RenderToGround(render, 0f);
            gx = (int)Math.Floor(ground.X);
            gy = (int)Math.Floor(ground.Y);
        }

        /// <summary>True when a render offset from a tile centre lies
        /// inside the 2:1 diamond: |x|/1 + |y|/0.5 &lt;= 1.</summary>
        public static bool DiamondContains(Vec2 renderOffset)
        {
            return Math.Abs(renderOffset.X) / (DiamondWidthUnits * 0.5f)
                 + Math.Abs(renderOffset.Y) / (DiamondHeightUnits * 0.5f)
                 <= 1f;
        }

        /// <summary>Authored pixel size for a declared PPU tier.
        /// Returns false for any other PPU - including 32, the
        /// 64x32 reference density - so an undeclared third tier
        /// fails loudly instead of drifting in.</summary>
        public static bool TryPixelSize(int ppu, out int widthPx,
                                        out int heightPx)
        {
            if (ppu == Tier48Ppu)
            {
                widthPx = Tier48WidthPx; heightPx = Tier48HeightPx;
                return true;
            }
            if (ppu == TierHdPpu)
            {
                widthPx = TierHdWidthPx; heightPx = TierHdHeightPx;
                return true;
            }
            widthPx = 0; heightPx = 0;
            return false;
        }

        /// <summary>Validate one tile sprite's measured size against
        /// its declared tier. Null = pass; otherwise the exact defect.
        /// Used by self-tests; Tools/validate_iso_tiles.py is the
        /// asset-side twin over the PNGs and .meta files.</summary>
        public static string ValidateTilePixels(int widthPx, int heightPx,
                                                int declaredPpu)
        {
            int wantW, wantH;
            if (!TryPixelSize(declaredPpu, out wantW, out wantH))
                return "undeclared PPU tier " + declaredPpu
                     + " (locked tiers are 48 and HD 128; 64x32 at "
                     + "PPU 32 is reference-only, see IsoTileSpec)";
            if (widthPx != wantW || heightPx != wantH)
                return "tile is " + widthPx + "x" + heightPx
                     + " px, tier PPU " + declaredPpu + " requires "
                     + wantW + "x" + wantH + " px (2x1 world units)";
            if (widthPx != heightPx * 2)
                return "tile ratio is not true 2:1";
            return null;
        }

        /// <summary>Deterministic per-cell hash (stable across loads,
        /// streaming seams and platforms; integer-only). Interior
        /// variant choice must use this, never a per-load roll, or
        /// the world flickers between visits.</summary>
        public static int CellHash(int gx, int gy, int seed)
        {
            unchecked
            {
                int h = gx * 374761393 + gy * 668265263
                      + seed * 974634211;
                h = (h ^ (h >> 13)) * 1274126177;
                return (h ^ (h >> 16)) & 0x7fffffff;
            }
        }

        /// <summary>Weighted interior-variant index for a cell:
        /// common variant dominant, rare variant rare, chosen by
        /// CellHash so every streaming cell agrees at seams.
        /// Weights must be positive; returns 0 for empty input.</summary>
        public static int WeightedVariant(int gx, int gy, int seed,
                                          int[] weights)
        {
            if (weights == null || weights.Length == 0) return 0;
            int total = 0;
            for (int i = 0; i < weights.Length; i++)
                total += Math.Max(0, weights[i]);
            if (total <= 0) return 0;
            int roll = CellHash(gx, gy, seed) % total;
            for (int i = 0; i < weights.Length; i++)
            {
                roll -= Math.Max(0, weights[i]);
                if (roll < 0) return i;
            }
            return weights.Length - 1;
        }
    }
}
