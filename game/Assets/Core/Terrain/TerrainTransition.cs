using System;
using System.Collections.Generic;

namespace Eclipsia.Core.Terrain
{
    /// <summary>Shape of one terrain-transition piece, from the
    /// centre material's point of view. Masks on TransitionPiece
    /// carry the exact directions; the kind is the art-family name.</summary>
    public enum TransitionKind
    {
        /// <summary>All 8 neighbours are the centre material.</summary>
        Interior,
        /// <summary>No foreign cardinal, but a foreign diagonal:
        /// the classic inner (concave) corner notch. Missing this
        /// piece is the standard autotile bug.</summary>
        ConcaveCorner,
        /// <summary>Exactly one foreign cardinal: a straight edge.</summary>
        Edge,
        /// <summary>Two adjacent foreign cardinals: outer corner.</summary>
        ConvexCorner,
        /// <summary>Two opposite foreign cardinals: 1-wide strip.</summary>
        OppositeEdges,
        /// <summary>Three foreign cardinals: peninsula / T-junction
        /// from the foreign side.</summary>
        Peninsula,
        /// <summary>All four cardinals foreign: isolated island.</summary>
        Island,
    }

    /// <summary>
    /// Resolved transition for one ground cell. Neighbour bit order
    /// is IsoTileSpec's N,NE,E,SE,S,SW,W,NW (bit i = neighbour i).
    /// SameMask bit set = that neighbour is the centre material.
    /// ReducedMask is SameMask after conditional-diagonal reduction
    /// (a diagonal only counts when both adjacent cardinals match);
    /// BlobIndex is its index in the 47-piece blob set.
    /// CanonicalMask is the smallest mask reachable by sprite flips
    /// (flipX/flipY/flipBoth - the only transforms a diamond sprite
    /// survives; 90-degree rotation would swap the 2:1 axes), and
    /// FlipX/FlipY say how to flip the canonical authored piece to
    /// get this cell's piece. 47 blob pieces collapse to 20 authored
    /// pieces per ordered material pair under flips (measured,
    /// self-tested); the simplified kind set needs 8 (see
    /// Docs/ISO-TILE-SYSTEM.md).
    /// </summary>
    public struct TransitionPiece
    {
        public TransitionKind Kind;
        public int SameMask;
        public int ReducedMask;
        public int BlobIndex;
        public int CanonicalMask;
        public bool FlipX;
        public bool FlipY;
        /// <summary>Most frequent foreign material among the 8
        /// neighbours (ties: lowest id), or -1 when Interior.
        /// Multi-material cells (3+ materials in the 3x3) still
        /// resolve against this dominant foreign material; the
        /// remaining material is a dressing/decal concern, never a
        /// silent second transition.</summary>
        public int DominantForeignMaterial;
        public bool IsMultiMaterial;
    }

    /// <summary>
    /// Neighbour-aware terrain transition/corner logic (bible-gap
    /// ticket 1/5). Pure and deterministic: material field in,
    /// piece out. This replaces the current fringe-only approach
    /// (three all-edge ring tiles chosen by noise band, no
    /// direction, no corners) once directional pieces are authored;
    /// until then the builder keeps its existing tiles and this
    /// logic is the measured spec + validator authority.
    ///
    /// Material ids are caller-owned ints (registry in
    /// Docs/ISO-TILE-SYSTEM.md); this class never invents materials.
    /// </summary>
    public static class TerrainTransition
    {
        // Flip permutations over neighbour indices. Render centres:
        // N(-1,.5) NE(0,1) E(1,.5) SE(1,0) S(1,-.5) SW(0,-1)
        // W(-1,-.5) NW(-1,0). FlipX swaps N<->E and S<->W (so one
        // authored edge piece covers all 4 edges, but a convex
        // corner {N,E} flips only to {S,W} - the {N,W}/{S,E} pair
        // needs its own authored piece; that is why the simplified
        // set has 2 convex pieces, not 1).
        private static readonly int[] FlipXPerm = { 2, 1, 0, 7, 6, 5, 4, 3 };
        private static readonly int[] FlipYPerm = { 6, 5, 4, 3, 2, 1, 0, 7 };
        private static readonly int[] FlipBothPerm = { 4, 5, 6, 7, 0, 1, 2, 3 };

        private static readonly Dictionary<int, int> BlobIndexByMask =
            BuildBlobTable();

        /// <summary>Distinct conditional-diagonal masks. Must be 47.</summary>
        public static int BlobPieceCount
        {
            get { return BlobIndexByMask.Count; }
        }

        /// <summary>Distinct authored pieces per ordered material
        /// pair after flip reduction. Must be 20.</summary>
        public static int AuthoredPieceCount
        {
            get
            {
                var seen = new HashSet<int>();
                foreach (int mask in BlobIndexByMask.Keys)
                {
                    bool fx, fy;
                    seen.Add(CanonicalMask(mask, out fx, out fy));
                }
                return seen.Count;
            }
        }

        private static Dictionary<int, int> BuildBlobTable()
        {
            var masks = new SortedSet<int>();
            for (int m = 0; m < 256; m++) masks.Add(ReduceMask(m));
            var table = new Dictionary<int, int>();
            int i = 0;
            foreach (int m in masks) table[m] = i++;
            return table;
        }

        /// <summary>Conditional-diagonal reduction: a diagonal
        /// neighbour only affects the piece when both cardinals
        /// beside it are also the centre material. Without this,
        /// concave corners read wrong; with full 8-neighbour
        /// matching the set balloons to 256 hand-painted pieces.</summary>
        public static int ReduceMask(int sameMask)
        {
            int r = sameMask & 0xff;
            // Diagonal bit -> its two adjacent cardinal bits.
            if (!Both(r, 0, 2)) r &= ~(1 << 1); // NE needs N+E
            if (!Both(r, 2, 4)) r &= ~(1 << 3); // SE needs E+S
            if (!Both(r, 4, 6)) r &= ~(1 << 5); // SW needs S+W
            if (!Both(r, 6, 0)) r &= ~(1 << 7); // NW needs W+N
            return r;
        }

        private static bool Both(int mask, int a, int b)
        {
            return (mask & (1 << a)) != 0 && (mask & (1 << b)) != 0;
        }

        public static int BlobIndex(int sameMask)
        {
            return BlobIndexByMask[ReduceMask(sameMask)];
        }

        private static int ApplyPerm(int mask, int[] perm)
        {
            int r = 0;
            for (int i = 0; i < 8; i++)
                if ((mask & (1 << i)) != 0) r |= 1 << perm[i];
            return r;
        }

        /// <summary>Smallest flip-equivalent mask, plus the flips
        /// that turn the canonical piece into the requested mask.
        /// Flips are their own inverse, so the same flags apply in
        /// both directions.</summary>
        public static int CanonicalMask(int reducedMask,
                                        out bool flipX, out bool flipY)
        {
            int best = reducedMask;
            flipX = false; flipY = false;
            int fx = ApplyPerm(reducedMask, FlipXPerm);
            if (fx < best) { best = fx; flipX = true; flipY = false; }
            int fy = ApplyPerm(reducedMask, FlipYPerm);
            if (fy < best) { best = fy; flipX = false; flipY = true; }
            int fb = ApplyPerm(reducedMask, FlipBothPerm);
            if (fb < best) { best = fb; flipX = true; flipY = true; }
            return best;
        }

        /// <summary>Classify a same-material mask into its art kind.
        /// Diagonal detail stays in the mask/blob index; the kind
        /// is the family a simplified 8-piece set authors.</summary>
        public static TransitionKind Classify(int sameMask)
        {
            int foreignCardinals = 0;
            int first = -1, second = -1;
            for (int c = 0; c < 8; c += 2)
            {
                if ((sameMask & (1 << c)) == 0)
                {
                    foreignCardinals++;
                    if (first < 0) first = c; else second = c;
                }
            }
            switch (foreignCardinals)
            {
                case 0:
                    return ReduceMask(sameMask) == 0xff
                        ? TransitionKind.Interior
                        : TransitionKind.ConcaveCorner;
                case 1:
                    return TransitionKind.Edge;
                case 2:
                    return second - first == 4
                        ? TransitionKind.OppositeEdges
                        : TransitionKind.ConvexCorner;
                case 3:
                    return TransitionKind.Peninsula;
                default:
                    return TransitionKind.Island;
            }
        }

        /// <summary>Resolve one cell. neighbours must hold exactly
        /// 8 material ids in IsoTileSpec neighbour order.</summary>
        public static TransitionPiece Resolve(int centreMaterial,
                                              int[] neighbours)
        {
            if (neighbours == null || neighbours.Length != 8)
                throw new ArgumentException(
                    "neighbours must hold 8 material ids (N,NE,E,SE,S,SW,W,NW)",
                    "neighbours");

            int sameMask = 0;
            var foreignCounts = new Dictionary<int, int>();
            for (int i = 0; i < 8; i++)
            {
                if (neighbours[i] == centreMaterial)
                {
                    sameMask |= 1 << i;
                }
                else
                {
                    int n;
                    foreignCounts.TryGetValue(neighbours[i], out n);
                    foreignCounts[neighbours[i]] = n + 1;
                }
            }

            int dominant = -1, dominantCount = 0;
            foreach (KeyValuePair<int, int> pair in foreignCounts)
            {
                if (pair.Value > dominantCount
                    || (pair.Value == dominantCount && pair.Key < dominant))
                {
                    dominant = pair.Key;
                    dominantCount = pair.Value;
                }
            }

            int reduced = ReduceMask(sameMask);
            bool flipX, flipY;
            int canonical = CanonicalMask(reduced, out flipX, out flipY);
            return new TransitionPiece
            {
                Kind = Classify(sameMask),
                SameMask = sameMask,
                ReducedMask = reduced,
                BlobIndex = BlobIndexByMask[reduced],
                CanonicalMask = canonical,
                FlipX = flipX,
                FlipY = flipY,
                DominantForeignMaterial = dominant,
                IsMultiMaterial = foreignCounts.Count > 1,
            };
        }

        /// <summary>Convenience over a material field accessor:
        /// materialAt(gx, gy) for the centre cell and its 8
        /// neighbours. The accessor must be a pure function of
        /// world cell coords so streaming seams resolve identically
        /// on both sides of a cell border.</summary>
        public static TransitionPiece ResolveAt(int gx, int gy,
                                                Func<int, int, int> materialAt)
        {
            if (materialAt == null)
                throw new ArgumentNullException("materialAt");
            var neighbours = new int[8];
            for (int i = 0; i < 8; i++)
                neighbours[i] = materialAt(
                    gx + IsoTileSpec.NeighbourDx[i],
                    gy + IsoTileSpec.NeighbourDy[i]);
            return Resolve(materialAt(gx, gy), neighbours);
        }

        /// <summary>
        /// Provisional sprite key for a piece, e.g.
        /// tile_grass_dirt_edge_n, tile_grass_dirt_convex_ne,
        /// tile_grass_dirt_concave_ne, tile_grass (interior).
        /// Direction suffix lists the FOREIGN cardinal directions
        /// (edge/convex/peninsula/island) or foreign diagonal
        /// directions (concave), in neighbour order. Keys name the
        /// unflipped piece; renderers apply FlipX/FlipY from the
        /// piece instead of authoring mirrored files. Provisional
        /// pending the naming-standard ticket - do not treat as the
        /// project naming canon.
        /// </summary>
        public static string PieceKey(string centreName,
                                      string foreignName,
                                      TransitionPiece piece)
        {
            if (piece.Kind == TransitionKind.Interior)
                return "tile_" + centreName;
            string kind;
            switch (piece.Kind)
            {
                case TransitionKind.Edge: kind = "edge"; break;
                case TransitionKind.ConvexCorner: kind = "convex"; break;
                case TransitionKind.ConcaveCorner: kind = "concave"; break;
                case TransitionKind.OppositeEdges: kind = "opposite"; break;
                case TransitionKind.Peninsula: kind = "peninsula"; break;
                default: kind = "island"; break;
            }
            string dirs = "";
            bool diagonals = piece.Kind == TransitionKind.ConcaveCorner;
            for (int i = diagonals ? 1 : 0; i < 8; i += 2)
            {
                if ((piece.SameMask & (1 << i)) == 0)
                    dirs += IsoTileSpec.NeighbourNames[i];
            }
            string key = "tile_" + centreName + "_" + foreignName
                       + "_" + kind;
            if (dirs.Length > 0 && piece.Kind != TransitionKind.Island)
                key += "_" + dirs;
            return key;
        }
    }
}
