using System;
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Streaming;

namespace Eclipsia.Data
{
    /// <summary>
    /// Pure partition of one authored LevelDef into streaming-cell
    /// sub-LevelDefs (level_design, open world): the layout is authored as
    /// one continuous level first and cut into cells after; a cell is a
    /// loading/residency unit only, never a room. No UnityEngine here, so
    /// partitioning is headless-testable like the rest of Data.
    ///
    /// Ownership rule: every prop/terrace/stair belongs to exactly one
    /// cell, the cell containing its footprint centre (OwnerCell). Items
    /// are shared by reference with the source level (stable IDs, never
    /// duplicated, never cloned) — authored defs are read-only data, so
    /// do not mutate a def through a cell and expect the source level to
    /// stay unchanged.
    ///
    /// Overlap consequence: a long wall/terrace/stair crossing a cell
    /// border stays WHOLE in its owner cell; it is not split at the
    /// border. Its visual therefore extends into neighbouring cells and
    /// lives/dies with the owner cell's activation, not the neighbour's.
    /// With the streaming load ring (radius 1) this is invisible in play:
    /// anything crossing into the player's cell or camera view is owned
    /// by a cell at most one ring away, which is resident and active.
    /// It can only pop beyond the load ring, outside the camera view.
    /// Collision/heightfield are NOT partitioned at all: they stay global
    /// and persistent (built once from the whole level), so a seam can
    /// never lose collision even while a border-crossing visual's owner
    /// cell is inactive.
    ///
    /// Zones/edges (and POIs, when they exist) are global pacing/graph
    /// data and are NOT copied into cells; neither are Spawn/StartZone/
    /// GoalZone. A cell sub-LevelDef carries only Id, clipped
    /// GroundBounds, and its owned props/terraces/stairs.
    /// </summary>
    public static class CellPartition
    {
        /// <summary>
        /// The one owner cell of a footprint: the cell containing its
        /// centre. Floor division (via CellCoord.FromWorld), so a centre
        /// just west/south of a border — including the origin — belongs
        /// to the negative cell, and a centre exactly on a border belongs
        /// to the east/north cell. Deterministic for every input.
        /// </summary>
        public static CellCoord OwnerCell(Rect2 footprint, float cellSize)
        {
            if (cellSize <= 0f)
                throw new ArgumentOutOfRangeException("cellSize", "cellSize must be positive");
            return CellCoord.FromWorld(footprint.Center, cellSize);
        }

        /// <summary>
        /// Cut a level into the cells covering its GroundBounds. Cell
        /// GroundBounds are the cell rect clipped to the level bounds, so
        /// edge cells are smaller and the set tiles the bounds exactly
        /// (see Validate). Cell Id is CellCoord.ToId(level.Id), i.e.
        /// level.Id + ":" + x + "," + y — the parseable stable-id form
        /// (CellCoord.TryParseId round-trips it).
        ///
        /// An item whose footprint centre lies outside the level bounds
        /// (e.g. a retaining wall centred just past the map edge) is
        /// clamped to the nearest edge cell instead of being lost or
        /// creating an out-of-bounds cell that would break tiling; it is
        /// still assigned exactly once. Its visual may extend past the
        /// level bounds, exactly as authored.
        /// </summary>
        public static Dictionary<CellCoord, LevelDef> Partition(LevelDef level, float cellSize)
        {
            if (level == null) throw new ArgumentNullException("level");
            if (cellSize <= 0f)
                throw new ArgumentOutOfRangeException("cellSize", "cellSize must be positive");

            var cells = new Dictionary<CellCoord, LevelDef>();
            Rect2 bounds = level.GroundBounds;
            if (bounds.W <= 0f || bounds.H <= 0f) return cells;

            // Cells intersecting the bounds. The max side is exclusive:
            // bounds ending exactly on a border (e.g. MaxX = 64 at cell
            // size 32) do not spawn an extra empty column east of it.
            // The epsilon absorbs float noise on authored coordinates.
            const float eps = 1e-6f;
            int minX = (int)Math.Floor(bounds.X / cellSize + eps);
            int minY = (int)Math.Floor(bounds.Y / cellSize + eps);
            int maxX = (int)Math.Ceiling(bounds.MaxX / cellSize - eps) - 1;
            int maxY = (int)Math.Ceiling(bounds.MaxY / cellSize - eps) - 1;

            // Deterministic insertion order: Y then X (CellCoord order).
            for (int y = minY; y <= maxY; y++)
            for (int x = minX; x <= maxX; x++)
            {
                var coord = new CellCoord(x, y);
                Rect2 cellRect = coord.Rect(cellSize);
                float clipX = Math.Max(cellRect.X, bounds.X);
                float clipY = Math.Max(cellRect.Y, bounds.Y);
                float clipMaxX = Math.Min(cellRect.MaxX, bounds.MaxX);
                float clipMaxY = Math.Min(cellRect.MaxY, bounds.MaxY);
                cells[coord] = new LevelDef
                {
                    Id = coord.ToId(level.Id),
                    GroundBounds = new Rect2(
                        clipX, clipY, clipMaxX - clipX, clipMaxY - clipY),
                    // Spawn/StartZone/GoalZone/Zones/Edges stay unset:
                    // global data, owned by the source level only.
                };
            }

            for (int i = 0; i < level.Props.Count; i++)
            {
                PropDef prop = level.Props[i];
                cells[ClampOwner(OwnerCell(prop.Footprint, cellSize),
                                 minX, maxX, minY, maxY)].Props.Add(prop);
            }
            for (int i = 0; i < level.Terraces.Count; i++)
            {
                Terrace terrace = level.Terraces[i];
                cells[ClampOwner(OwnerCell(terrace.Rect, cellSize),
                                 minX, maxX, minY, maxY)].Terraces.Add(terrace);
            }
            for (int i = 0; i < level.Stairs.Count; i++)
            {
                Stair stair = level.Stairs[i];
                cells[ClampOwner(OwnerCell(stair.Rect, cellSize),
                                 minX, maxX, minY, maxY)].Stairs.Add(stair);
            }
            return cells;
        }

        /// <summary>
        /// Proof check for a partition, in the validator style (empty =
        /// valid): every prop/terrace/stair of the level is assigned to
        /// exactly one cell (none missing, duplicated or unknown), no
        /// cell carries copied global zone/edge data, cell Ids match
        /// their coords, and the cell GroundBounds tile the level bounds
        /// with no gaps and no overlap. Tiling is proved by: every cell
        /// rect lies inside the level bounds, every pair is disjoint,
        /// and the areas sum to the bounds area — a subset of the bounds
        /// that is pairwise disjoint with equal total area covers it.
        /// (Owner-cell correctness is not re-derived here: Validate has
        /// no cellSize, and clipped edge cells make it unrecoverable;
        /// OwnerCell/Partition own that rule and the self-tests pin it.)
        /// </summary>
        public static List<string> Validate(LevelDef level,
                                            Dictionary<CellCoord, LevelDef> cells)
        {
            var errors = new List<string>();
            if (level == null) { errors.Add("level is null"); return errors; }
            if (cells == null) { errors.Add("cells is null"); return errors; }

            Rect2 bounds = level.GroundBounds;
            if (bounds.W <= 0f || bounds.H <= 0f)
            {
                errors.Add("level GroundBounds is degenerate: " + bounds.W + "x" + bounds.H);
                return errors;
            }
            const float eps = 1e-4f;

            var coords = new List<CellCoord>(cells.Keys);
            coords.Sort();
            float totalArea = 0f;
            for (int i = 0; i < coords.Count; i++)
            {
                CellCoord coord = coords[i];
                LevelDef cell = cells[coord];
                if (cell == null)
                {
                    errors.Add("cell " + coord + " is null");
                    continue;
                }
                string expectedId = coord.ToId(level.Id);
                if (cell.Id != expectedId)
                    errors.Add("cell " + coord + " Id '" + cell.Id
                               + "' != expected '" + expectedId + "'");
                if (cell.Zones.Count > 0 || cell.Edges.Count > 0)
                    errors.Add("cell " + coord
                               + " carries copied global zones/edges");
                Rect2 r = cell.GroundBounds;
                if (r.W <= 0f || r.H <= 0f)
                    errors.Add("cell " + coord + " GroundBounds is degenerate: "
                               + r.W + "x" + r.H);
                if (r.X < bounds.X - eps || r.Y < bounds.Y - eps
                    || r.MaxX > bounds.MaxX + eps || r.MaxY > bounds.MaxY + eps)
                    errors.Add("cell " + coord + " GroundBounds escapes level bounds");
                totalArea += Math.Max(0f, r.W) * Math.Max(0f, r.H);

                for (int j = i + 1; j < coords.Count; j++)
                {
                    LevelDef other = cells[coords[j]];
                    if (other == null) continue;
                    Rect2 o = other.GroundBounds;
                    float overlapW = Math.Min(r.MaxX, o.MaxX) - Math.Max(r.X, o.X);
                    float overlapH = Math.Min(r.MaxY, o.MaxY) - Math.Max(r.Y, o.Y);
                    if (overlapW > eps && overlapH > eps)
                        errors.Add("cells " + coord + " and " + coords[j]
                                   + " GroundBounds overlap by "
                                   + (overlapW * overlapH) + " u^2");
                }
            }

            float boundsArea = bounds.W * bounds.H;
            if (Math.Abs(totalArea - boundsArea) > eps * Math.Max(1f, boundsArea))
                errors.Add("cell GroundBounds area " + totalArea
                           + " != level bounds area " + boundsArea
                           + " (gap or overlap in tiling)");

            CheckExactlyOnce(errors, "prop", PropIds(level), CellPropIds(cells, coords));
            CheckExactlyOnce(errors, "terrace", TerraceIds(level), CellTerraceIds(cells, coords));
            CheckExactlyOnce(errors, "stair", StairIds(level), CellStairIds(cells, coords));
            return errors;
        }

        private static CellCoord ClampOwner(CellCoord owner,
                                            int minX, int maxX, int minY, int maxY)
        {
            int x = owner.X < minX ? minX : (owner.X > maxX ? maxX : owner.X);
            int y = owner.Y < minY ? minY : (owner.Y > maxY ? maxY : owner.Y);
            return new CellCoord(x, y);
        }

        private static void CheckExactlyOnce(List<string> errors, string kind,
                                             List<string> expected, List<string> actual)
        {
            var expectedSet = new HashSet<string>(expected);
            var counts = new Dictionary<string, int>();
            for (int i = 0; i < actual.Count; i++)
            {
                int n;
                counts.TryGetValue(actual[i], out n);
                counts[actual[i]] = n + 1;
                if (!expectedSet.Contains(actual[i]))
                    errors.Add(kind + " '" + actual[i]
                               + "' is in a cell but not in the level");
            }
            for (int i = 0; i < expected.Count; i++)
            {
                int n;
                counts.TryGetValue(expected[i], out n);
                if (n == 0)
                    errors.Add(kind + " '" + expected[i] + "' assigned to no cell");
                else if (n > 1)
                    errors.Add(kind + " '" + expected[i] + "' assigned "
                               + n + " times (must be exactly once)");
            }
        }

        private static List<string> PropIds(LevelDef level)
        {
            var ids = new List<string>();
            for (int i = 0; i < level.Props.Count; i++) ids.Add(level.Props[i].Id);
            return ids;
        }

        private static List<string> TerraceIds(LevelDef level)
        {
            var ids = new List<string>();
            for (int i = 0; i < level.Terraces.Count; i++) ids.Add(level.Terraces[i].Id);
            return ids;
        }

        private static List<string> StairIds(LevelDef level)
        {
            var ids = new List<string>();
            for (int i = 0; i < level.Stairs.Count; i++) ids.Add(level.Stairs[i].Id);
            return ids;
        }

        private static List<string> CellPropIds(
            Dictionary<CellCoord, LevelDef> cells, List<CellCoord> coords)
        {
            var ids = new List<string>();
            for (int i = 0; i < coords.Count; i++)
            {
                LevelDef cell = cells[coords[i]];
                if (cell == null) continue;
                for (int j = 0; j < cell.Props.Count; j++) ids.Add(cell.Props[j].Id);
            }
            return ids;
        }

        private static List<string> CellTerraceIds(
            Dictionary<CellCoord, LevelDef> cells, List<CellCoord> coords)
        {
            var ids = new List<string>();
            for (int i = 0; i < coords.Count; i++)
            {
                LevelDef cell = cells[coords[i]];
                if (cell == null) continue;
                for (int j = 0; j < cell.Terraces.Count; j++) ids.Add(cell.Terraces[j].Id);
            }
            return ids;
        }

        private static List<string> CellStairIds(
            Dictionary<CellCoord, LevelDef> cells, List<CellCoord> coords)
        {
            var ids = new List<string>();
            for (int i = 0; i < coords.Count; i++)
            {
                LevelDef cell = cells[coords[i]];
                if (cell == null) continue;
                for (int j = 0; j < cell.Stairs.Count; j++) ids.Add(cell.Stairs[j].Id);
            }
            return ids;
        }
    }
}
