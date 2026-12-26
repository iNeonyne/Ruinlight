using System;

namespace Eclipsia.Core.Streaming
{
    /// <summary>
    /// Integer address of one streaming cell in a region's ground-plane grid.
    /// A cell is a loading unit only, never a room the player feels
    /// (level_design, open world): authored layout, paths and landmarks
    /// ignore cell borders; cells exist so residency can be decided.
    /// X = east, Y = north, matching Vec2. Coordinates may be negative.
    /// </summary>
    public struct CellCoord : IEquatable<CellCoord>, IComparable<CellCoord>
    {
        public int X;
        public int Y;

        public CellCoord(int x, int y) { X = x; Y = y; }

        /// <summary>Cell containing a world position. Floor division, so a
        /// position just west/south of the origin lands in cell -1, not 0.</summary>
        public static CellCoord FromWorld(Vec2 pos, float cellSize)
        {
            return new CellCoord(
                (int)Math.Floor(pos.X / cellSize),
                (int)Math.Floor(pos.Y / cellSize));
        }

        /// <summary>Ground-plane rect covered by this cell (min corner + size).</summary>
        public Rect2 Rect(float cellSize)
        {
            return new Rect2(X * cellSize, Y * cellSize, cellSize, cellSize);
        }

        public Vec2 Center(float cellSize)
        {
            return new Vec2((X + 0.5f) * cellSize, (Y + 0.5f) * cellSize);
        }

        /// <summary>Ring distance: 0 = same cell, 1 = any of the 8 neighbours.
        /// Residency radii are Chebyshev because the load set is a square ring
        /// around the player, matching the rectangular camera view.</summary>
        public int ChebyshevDistance(CellCoord other)
        {
            return Math.Max(Math.Abs(X - other.X), Math.Abs(Y - other.Y));
        }

        public CellCoord Offset(int dx, int dy) { return new CellCoord(X + dx, Y + dy); }

        /// <summary>Stable string id for saves, delta keys and Addressables
        /// labels later, e.g. "west:3,-2". Region ids are authored data;
        /// this only formats/parses, it does not invent regions.</summary>
        public string ToId(string regionId)
        {
            return regionId + ":" + X.ToString() + "," + Y.ToString();
        }

        public static bool TryParseId(string id, out string regionId, out CellCoord coord)
        {
            regionId = null;
            coord = new CellCoord(0, 0);
            if (string.IsNullOrEmpty(id)) return false;
            int colon = id.IndexOf(':');
            if (colon <= 0 || colon == id.Length - 1) return false;
            string rest = id.Substring(colon + 1);
            int comma = rest.IndexOf(',');
            if (comma <= 0 || comma == rest.Length - 1) return false;
            int x, y;
            if (!int.TryParse(rest.Substring(0, comma), out x)) return false;
            if (!int.TryParse(rest.Substring(comma + 1), out y)) return false;
            regionId = id.Substring(0, colon);
            coord = new CellCoord(x, y);
            return true;
        }

        public bool Equals(CellCoord other) { return X == other.X && Y == other.Y; }
        public override bool Equals(object obj) { return obj is CellCoord && Equals((CellCoord)obj); }

        public override int GetHashCode()
        {
            unchecked { return X * 397 ^ Y; }
        }

        /// <summary>Deterministic ordering (Y then X) so command lists and
        /// saved deltas are byte-stable between runs.</summary>
        public int CompareTo(CellCoord other)
        {
            int byY = Y.CompareTo(other.Y);
            return byY != 0 ? byY : X.CompareTo(other.X);
        }

        public static bool operator ==(CellCoord a, CellCoord b) { return a.Equals(b); }
        public static bool operator !=(CellCoord a, CellCoord b) { return !a.Equals(b); }

        public override string ToString() { return "(" + X + "," + Y + ")"; }
    }
}
