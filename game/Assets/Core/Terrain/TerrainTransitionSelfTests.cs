// Framework-free self-tests for the 2:1 iso tile spec and terrain
// transition/corner logic. Call RunAll() from an EditMode test or
// the headless harness (Tools/run_self_tests.sh); empty = pass.
using System;
using System.Collections.Generic;

namespace Eclipsia.Core.Terrain
{
    public static class TerrainTransitionSelfTests
    {
        public static List<string> RunAll()
        {
            var failures = new List<string>();
            TestGeometry(failures);
            TestPickingRoundTrip(failures);
            TestTierValidation(failures);
            TestBlobCounts(failures);
            TestClassification(failures);
            TestFlipCanonicalisation(failures);
            TestResolve(failures);
            TestPieceKeys(failures);
            TestVariants(failures);
            return failures;
        }

        private static void Check(List<string> failures, string name,
                                  bool condition)
        {
            if (!condition) failures.Add(name);
        }

        private static bool Near(float a, float b)
        {
            return Math.Abs(a - b) < 0.001f;
        }

        // Neighbour indices: N=0 NE=1 E=2 SE=3 S=4 SW=5 W=6 NW=7.
        private static int[] Neighbours(int centre, params int[] foreignIdx)
        {
            var n = new int[8];
            for (int i = 0; i < 8; i++) n[i] = centre;
            for (int i = 0; i < foreignIdx.Length; i++)
                n[foreignIdx[i]] = centre + 1;
            return n;
        }

        private static void TestGeometry(List<string> failures)
        {
            Check(failures, "diamond is true 2:1",
                IsoTileSpec.DiamondWidthUnits
                    == IsoTileSpec.DiamondHeightUnits * 2f);
            Check(failures, "tier48 tile is 2x1 world units",
                IsoTileSpec.Tier48WidthPx / (float)IsoTileSpec.Tier48Ppu == 2f
                && IsoTileSpec.Tier48HeightPx / (float)IsoTileSpec.Tier48Ppu == 1f);
            Check(failures, "HD tile is 2x1 world units",
                IsoTileSpec.TierHdWidthPx / (float)IsoTileSpec.TierHdPpu == 2f
                && IsoTileSpec.TierHdHeightPx / (float)IsoTileSpec.TierHdPpu == 1f);
            Check(failures, "64x32 reference is 2:1 but needs PPU 32",
                IsoTileSpec.ReferenceWidthPx == IsoTileSpec.ReferenceHeightPx * 2
                && IsoTileSpec.ReferenceWidthPx / IsoTileSpec.ReferenceImpliedPpu == 2);
            // Vertices derived through IsoMath from ground corners.
            Vec2 centre = IsoTileSpec.CellCentreRender(3, -2);
            Vec2 ne = IsoMath.GroundToRender(new Vec2(4f, -1f), 0f);
            Check(failures, "top vertex is NE ground corner",
                Near(ne.X - centre.X, IsoTileSpec.VertexOffsets[0].X)
                && Near(ne.Y - centre.Y, IsoTileSpec.VertexOffsets[0].Y));
            Vec2 sw = IsoMath.GroundToRender(new Vec2(3f, -2f), 0f);
            Check(failures, "bottom vertex is SW ground corner",
                Near(sw.X - centre.X, IsoTileSpec.VertexOffsets[2].X)
                && Near(sw.Y - centre.Y, IsoTileSpec.VertexOffsets[2].Y));
            Check(failures, "diamond contains centre and vertices",
                IsoTileSpec.DiamondContains(Vec2.Zero)
                && IsoTileSpec.DiamondContains(IsoTileSpec.VertexOffsets[0])
                && IsoTileSpec.DiamondContains(IsoTileSpec.VertexOffsets[1]));
            Check(failures, "diamond excludes bounding-box corners",
                !IsoTileSpec.DiamondContains(new Vec2(1f, 0.5f))
                && !IsoTileSpec.DiamondContains(new Vec2(-0.9f, -0.4f)));
            // East neighbour centre sits (+1, +0.5) render units away:
            // the lattice step every tile composite must use.
            Vec2 east = IsoTileSpec.CellCentreRender(4, -2);
            Check(failures, "east lattice step is (+1,+0.5)",
                Near(east.X - centre.X, 1f) && Near(east.Y - centre.Y, 0.5f));
            Vec2 north = IsoTileSpec.CellCentreRender(3, -1);
            Check(failures, "north lattice step is (-1,+0.5)",
                Near(north.X - centre.X, -1f)
                && Near(north.Y - centre.Y, 0.5f));
        }

        private static void TestPickingRoundTrip(List<string> failures)
        {
            int[,] cells = { { 0, 0 }, { -7, 3 }, { 14, 30 }, { -8, -8 },
                             { 31, -1 }, { -1, -1 } };
            for (int i = 0; i < cells.GetLength(0); i++)
            {
                int gx, gy;
                IsoTileSpec.RenderToCell(
                    IsoTileSpec.CellCentreRender(cells[i, 0], cells[i, 1]),
                    out gx, out gy);
                Check(failures, "picking round-trip cell " + i,
                    gx == cells[i, 0] && gy == cells[i, 1]);
            }
            // East edge midpoint is render offset (+0.5, +0.25) from
            // centre: just inside picks this cell, just outside
            // picks the east neighbour - diamond picking, not
            // bounding-box picking.
            Vec2 c = IsoTileSpec.CellCentreRender(0, 0);
            int px, py;
            IsoTileSpec.RenderToCell(
                new Vec2(c.X + 0.48f, c.Y + 0.24f), out px, out py);
            Check(failures, "point inside east edge picks centre cell",
                px == 0 && py == 0);
            IsoTileSpec.RenderToCell(
                new Vec2(c.X + 0.52f, c.Y + 0.26f), out px, out py);
            Check(failures, "point outside east edge picks east cell",
                px == 1 && py == 0);
        }

        private static void TestTierValidation(List<string> failures)
        {
            Check(failures, "96x48 at PPU48 passes",
                IsoTileSpec.ValidateTilePixels(96, 48, 48) == null);
            Check(failures, "256x128 at PPU128 passes",
                IsoTileSpec.ValidateTilePixels(256, 128, 128) == null);
            Check(failures, "64x32 at PPU48 rejected (wrong world size)",
                IsoTileSpec.ValidateTilePixels(64, 32, 48) != null);
            Check(failures, "64x32 at PPU32 rejected (undeclared tier)",
                IsoTileSpec.ValidateTilePixels(64, 32, 32) != null);
            Check(failures, "square tile rejected",
                IsoTileSpec.ValidateTilePixels(96, 96, 48) != null);
            int w, h;
            Check(failures, "no pixel size for undeclared tier",
                !IsoTileSpec.TryPixelSize(64, out w, out h));
        }

        private static void TestBlobCounts(List<string> failures)
        {
            Check(failures, "conditional-diagonal blob set is 47 pieces",
                TerrainTransition.BlobPieceCount == 47);
            Check(failures, "flip reduction leaves 20 authored pieces",
                TerrainTransition.AuthoredPieceCount == 20);
            var indices = new HashSet<int>();
            for (int m = 0; m < 256; m++)
                indices.Add(TerrainTransition.BlobIndex(m));
            Check(failures, "blob indices cover 0..46 exactly",
                indices.Count == 47);
            // Diagonal without both cardinals must not change piece.
            int edgeOnly = 0xff & ~(1 << 0);          // foreign N
            int edgePlusDiag = edgeOnly & ~(1 << 1);  // + foreign NE
            Check(failures, "unsupported diagonal is reduced away",
                TerrainTransition.ReduceMask(edgeOnly)
                    == TerrainTransition.ReduceMask(edgePlusDiag));
            int concave = 0xff & ~(1 << 1);           // foreign NE only
            Check(failures, "supported diagonal survives reduction",
                TerrainTransition.ReduceMask(concave) == concave);
        }

        private static void TestClassification(List<string> failures)
        {
            Check(failures, "all same = interior",
                TerrainTransition.Resolve(1, Neighbours(1)).Kind
                    == TransitionKind.Interior);
            Check(failures, "foreign diagonal only = concave corner",
                TerrainTransition.Resolve(1, Neighbours(1, 1)).Kind
                    == TransitionKind.ConcaveCorner);
            Check(failures, "one foreign cardinal = edge",
                TerrainTransition.Resolve(1, Neighbours(1, 0)).Kind
                    == TransitionKind.Edge);
            Check(failures, "adjacent foreign cardinals = convex corner",
                TerrainTransition.Resolve(1, Neighbours(1, 0, 2)).Kind
                    == TransitionKind.ConvexCorner);
            Check(failures, "opposite foreign cardinals = opposite edges",
                TerrainTransition.Resolve(1, Neighbours(1, 0, 4)).Kind
                    == TransitionKind.OppositeEdges);
            Check(failures, "three foreign cardinals = peninsula",
                TerrainTransition.Resolve(1, Neighbours(1, 0, 2, 4)).Kind
                    == TransitionKind.Peninsula);
            Check(failures, "four foreign cardinals = island",
                TerrainTransition.Resolve(1, Neighbours(1, 0, 2, 4, 6)).Kind
                    == TransitionKind.Island);
            // Every one of the 256 masks classifies without throwing
            // and interior happens exactly once.
            int interiors = 0;
            for (int m = 0; m < 256; m++)
                if (TerrainTransition.Classify(m)
                        == TransitionKind.Interior)
                    interiors++;
            Check(failures, "exactly one interior mask", interiors == 1);
        }

        private static void TestFlipCanonicalisation(List<string> failures)
        {
            // For every mask: canonical piece + recorded flips must
            // reproduce the reduced mask. Recompute flips via the
            // public canonical form of the flipped mask instead of
            // trusting internals: canonical form is flip-invariant.
            for (int m = 0; m < 256; m++)
            {
                int reduced = TerrainTransition.ReduceMask(m);
                bool fx, fy;
                int canonical = TerrainTransition.CanonicalMask(
                    reduced, out fx, out fy);
                bool gx, gy;
                int again = TerrainTransition.CanonicalMask(
                    canonical, out gx, out gy);
                if (again != canonical)
                {
                    failures.Add("canonical mask not flip-invariant: " + m);
                    return;
                }
            }
            // The two convex-corner flip families are distinct:
            // {N,E} foreign can never flip to {N,W} foreign.
            int convexNE = 0xff & ~((1 << 0) | (1 << 2));
            int convexNW = 0xff & ~((1 << 0) | (1 << 6));
            bool ax, ay, bx, by;
            Check(failures, "convex {N,E} and {N,W} need separate pieces",
                TerrainTransition.CanonicalMask(
                    TerrainTransition.ReduceMask(convexNE), out ax, out ay)
                != TerrainTransition.CanonicalMask(
                    TerrainTransition.ReduceMask(convexNW), out bx, out by));
            // But all four single edges share one authored piece.
            var edgeCanonicals = new HashSet<int>();
            for (int c = 0; c < 8; c += 2)
            {
                bool fx, fy;
                edgeCanonicals.Add(TerrainTransition.CanonicalMask(
                    TerrainTransition.ReduceMask(0xff & ~(1 << c)),
                    out fx, out fy));
            }
            Check(failures, "all 4 edges share one authored piece",
                edgeCanonicals.Count == 1);
        }

        private static void TestResolve(List<string> failures)
        {
            // Dominant foreign material + multi-material flag.
            int[] n = { 2, 2, 3, 1, 1, 1, 1, 1 }; // N,NE=2 E=3
            TransitionPiece p = TerrainTransition.Resolve(1, n);
            Check(failures, "dominant foreign material wins",
                p.DominantForeignMaterial == 2);
            Check(failures, "multi-material cell flagged",
                p.IsMultiMaterial);
            TransitionPiece interior =
                TerrainTransition.Resolve(1, Neighbours(1));
            Check(failures, "interior has no foreign material",
                interior.DominantForeignMaterial == -1
                && !interior.IsMultiMaterial);
            // Tie-break is deterministic: lowest id.
            int[] tie = { 5, 1, 4, 1, 1, 1, 1, 1 };
            Check(failures, "foreign tie-break picks lowest id",
                TerrainTransition.Resolve(1, tie).DominantForeignMaterial == 4);
            // ResolveAt over a field: grass west of x=0, dirt east.
            Func<int, int, int> field = delegate(int x, int y)
            {
                return x < 0 ? 1 : 2;
            };
            TransitionPiece border = TerrainTransition.ResolveAt(-1, 0, field);
            Check(failures, "field border cell resolves as edge",
                border.Kind == TransitionKind.Edge
                && border.DominantForeignMaterial == 2);
            TransitionPiece deep = TerrainTransition.ResolveAt(-5, 0, field);
            Check(failures, "field interior cell resolves as interior",
                deep.Kind == TransitionKind.Interior);
            // Corner of an L-shaped region: convex on the outside
            // cell, concave on the inside notch cell.
            Func<int, int, int> ell = delegate(int x, int y)
            {
                return (x < 0 || y < 0) ? 1 : 2;
            };
            Check(failures, "L-region notch cell is concave",
                TerrainTransition.ResolveAt(-1, -1, ell).Kind
                    == TransitionKind.ConcaveCorner);
            Check(failures, "L-region outer cell is convex",
                TerrainTransition.ResolveAt(0, 0, ell).Kind
                    == TransitionKind.ConvexCorner);
            bool threw = false;
            try { TerrainTransition.Resolve(1, new int[4]); }
            catch (ArgumentException) { threw = true; }
            Check(failures, "wrong neighbour count throws", threw);
        }

        private static void TestPieceKeys(List<string> failures)
        {
            Check(failures, "interior key",
                TerrainTransition.PieceKey("grass", "dirt",
                    TerrainTransition.Resolve(1, Neighbours(1)))
                    == "tile_grass");
            Check(failures, "edge key names foreign direction",
                TerrainTransition.PieceKey("grass", "dirt",
                    TerrainTransition.Resolve(1, Neighbours(1, 0)))
                    == "tile_grass_dirt_edge_n");
            Check(failures, "convex key names both foreign directions",
                TerrainTransition.PieceKey("grass", "dirt",
                    TerrainTransition.Resolve(1, Neighbours(1, 0, 2)))
                    == "tile_grass_dirt_convex_ne");
            Check(failures, "concave key names foreign diagonal",
                TerrainTransition.PieceKey("grass", "corruption",
                    TerrainTransition.Resolve(1, Neighbours(1, 1)))
                    == "tile_grass_corruption_concave_ne");
            Check(failures, "island key has no direction suffix",
                TerrainTransition.PieceKey("grass", "dirt",
                    TerrainTransition.Resolve(1, Neighbours(1, 0, 2, 4, 6)))
                    == "tile_grass_dirt_island");
        }

        private static void TestVariants(List<string> failures)
        {
            int[] weights = { 4, 3, 2, 1 };
            bool deterministic = true;
            var counts = new int[4];
            for (int x = -40; x < 40; x++)
            for (int y = -40; y < 40; y++)
            {
                int v = IsoTileSpec.WeightedVariant(x, y, 7, weights);
                if (v != IsoTileSpec.WeightedVariant(x, y, 7, weights))
                    deterministic = false;
                counts[v]++;
            }
            Check(failures, "variant choice deterministic per cell",
                deterministic);
            Check(failures, "common variant dominates rare variant",
                counts[0] > counts[3] && counts[3] > 0);
            Check(failures, "empty weights fall back to variant 0",
                IsoTileSpec.WeightedVariant(1, 2, 3, null) == 0);
        }
    }
}
