// Framework-free self-tests for CellPartition (ticket B: streaming cells
// for the bigger West map). Call RunAll() from an EditMode test, a debug
// menu, or any headless harness; empty = pass. No UnityEngine: this file
// must stay compilable in run_self_tests.sh phase 2 (pure sources).
// Covers: Gate1A partition coverage, synthetic 128x128 -> 16 cells,
// owner-cell border/negative cases, exactly-once assignment, tiling
// validation, and Validate() catching tampered partitions.
using System;
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Streaming;
using Eclipsia.Data;

namespace Eclipsia.Gameplay.Streaming
{
    public static class CellPartitionSelfTests
    {
        private const float CellSize = 32f;

        public static List<string> RunAll()
        {
            var failures = new List<string>();
            OwnerCellBorderCases(failures);
            Gate1APartition(failures);
            SyntheticWestPartition(failures);
            ValidateCatchesTampering(failures);
            DeterminismAndGuards(failures);
            return failures;
        }

        private static void OwnerCellBorderCases(List<string> f)
        {
            // Centre just west/south of the origin: negative cell, not 0.
            Check(f, "owner centre (-0.1,-0.1) is (-1,-1)",
                CellPartition.OwnerCell(new Rect2(-0.6f, -0.6f, 1f, 1f), CellSize)
                    == new CellCoord(-1, -1));
            // Centre exactly on a border belongs to the east/north cell.
            Check(f, "owner centre (0,0) is (0,0)",
                CellPartition.OwnerCell(new Rect2(-0.5f, -0.5f, 1f, 1f), CellSize)
                    == new CellCoord(0, 0));
            Check(f, "owner centre (32,32) is (1,1)",
                CellPartition.OwnerCell(new Rect2(31.5f, 31.5f, 1f, 1f), CellSize)
                    == new CellCoord(1, 1));
            Check(f, "owner centre (-32,-32) is (-1,-1)",
                CellPartition.OwnerCell(new Rect2(-32.5f, -32.5f, 1f, 1f), CellSize)
                    == new CellCoord(-1, -1));
            Check(f, "owner centre (-32.1,31.9) is (-2,0)",
                CellPartition.OwnerCell(new Rect2(-32.6f, 31.4f, 1f, 1f), CellSize)
                    == new CellCoord(-2, 0));
            // Long wall crossing several borders: one owner, by centre.
            Check(f, "owner of 80u wall centred (0,0) is (0,0)",
                CellPartition.OwnerCell(new Rect2(-40f, -1f, 80f, 2f), CellSize)
                    == new CellCoord(0, 0));
            Check(f, "owner of wall centred (-48,0) is (-2,0)",
                CellPartition.OwnerCell(new Rect2(-88f, -1f, 80f, 2f), CellSize)
                    == new CellCoord(-2, 0));
        }

        private static void Gate1APartition(List<string> f)
        {
            LevelDef level = Gate1ALevel.Build();
            Dictionary<CellCoord, LevelDef> cells =
                CellPartition.Partition(level, CellSize);

            // Bounds -10..24 x -10..36 at 32u: columns -1,0; rows -1,0,1.
            Check(f, "gate1a partitions into 6 cells", cells.Count == 6);
            Check(f, "gate1a validate empty",
                CellPartition.Validate(level, cells).Count == 0);
            Check(f, "gate1a prop count preserved",
                CountCellProps(cells) == level.Props.Count);
            Check(f, "gate1a terrace count preserved",
                CountCellTerraces(cells) == level.Terraces.Count);
            Check(f, "gate1a stair count preserved",
                CountCellStairs(cells) == level.Stairs.Count);

            LevelDef sw;
            Check(f, "gate1a has cell (-1,-1)",
                cells.TryGetValue(new CellCoord(-1, -1), out sw));
            if (sw != null)
            {
                Check(f, "gate1a cell (-1,-1) id",
                    sw.Id == level.Id + ":-1,-1");
                Check(f, "gate1a cell (-1,-1) bounds clipped to (-10,-10,10,10)",
                    Approx(sw.GroundBounds.X, -10f) && Approx(sw.GroundBounds.Y, -10f)
                    && Approx(sw.GroundBounds.W, 10f) && Approx(sw.GroundBounds.H, 10f));
            }
            LevelDef north;
            Check(f, "gate1a has cell (0,1)",
                cells.TryGetValue(new CellCoord(0, 1), out north));
            if (north != null)
                Check(f, "gate1a cell (0,1) bounds clipped to (0,32,24,4)",
                    Approx(north.GroundBounds.X, 0f) && Approx(north.GroundBounds.Y, 32f)
                    && Approx(north.GroundBounds.W, 24f) && Approx(north.GroundBounds.H, 4f));

            Check(f, "shrine owned by (0,0)",
                PropOwners(cells, "shrine").Count == 1
                && PropOwners(cells, "shrine")[0] == new CellCoord(0, 0));
            Check(f, "crater_rim_nw owned by (-1,0)",
                PropOwners(cells, "crater_rim_nw").Count == 1
                && PropOwners(cells, "crater_rim_nw")[0] == new CellCoord(-1, 0));
            Check(f, "clear_wall_n owned by (0,1)",
                PropOwners(cells, "clear_wall_n").Count == 1
                && PropOwners(cells, "clear_wall_n")[0] == new CellCoord(0, 1));

            bool globalCopied = false;
            foreach (KeyValuePair<CellCoord, LevelDef> pair in cells)
                if (pair.Value.Zones.Count > 0 || pair.Value.Edges.Count > 0
                    || pair.Value.StartZone != null || pair.Value.GoalZone != null)
                    globalCopied = true;
            Check(f, "gate1a cells carry no global zones/edges/start/goal",
                !globalCopied);
        }

        /// <summary>Synthetic stand-in for the 128x128 West map
        /// (bounds -64..64 both axes), authored inline so this suite does
        /// not depend on WestMapLevel.</summary>
        private static LevelDef SyntheticWest()
        {
            var level = new LevelDef
            {
                Id = "synthetic_west",
                GroundBounds = new Rect2(-64f, -64f, 128f, 128f),
                Spawn = new Vec2(-48f, -48f),
                StartZone = "south",
                GoalZone = "north",
            };
            level.Zones.Add(new ZoneDef("south", new Rect2(-64f, -64f, 128f, 64f),
                                        0.2f, "teach", ""));
            level.Zones.Add(new ZoneDef("north", new Rect2(-64f, 0f, 128f, 64f),
                                        0.8f, "climax", ""));
            level.Edges.Add(new EdgeDef("south", "north", ""));

            level.Props.Add(new PropDef("prop_sw", new Rect2(-49f, -49f, 2f, 2f),
                                        0, true, true, 3f, "column"));
            level.Props.Add(new PropDef("prop_ne", new Rect2(47f, 47f, 2f, 2f),
                                        0, true, true, 3f, "column"));
            // Crosses x borders -32, 0 and 32; centre (0,0) owns it whole.
            level.Props.Add(new PropDef("long_wall_crossing",
                                        new Rect2(-40f, -1f, 80f, 2f),
                                        0, true, false, 2.2f, "wall"));
            // Centre exactly on the x=32 border: east cell owns it.
            level.Props.Add(new PropDef("wall_centre_on_border",
                                        new Rect2(30f, 10f, 4f, 2f),
                                        0, true, false, 2.2f, "wall"));
            // Centre (65,1) is past the east map edge: clamped to (1,0),
            // assigned exactly once, never lost.
            level.Props.Add(new PropDef("prop_centre_outside_east",
                                        new Rect2(63f, 0f, 4f, 2f),
                                        0, true, false, 2.2f, "wall"));
            // Centre exactly (-32,-32): cell (-1,-1), not (-2,-2).
            level.Props.Add(new PropDef("prop_negative_border",
                                        new Rect2(-33f, -33f, 2f, 2f),
                                        0, true, true, 3f, "column"));

            level.Terraces.Add(new Terrace("terrace_crossing",
                                           new Rect2(-10f, -40f, 20f, 8f), 1));
            level.Terraces.Add(new Terrace("terrace_sw",
                                           new Rect2(-60f, -60f, 8f, 8f), 1));
            level.Stairs.Add(new Stair("stair_crossing",
                                       new Rect2(-1f, 20f, 2f, 16f), 0, 1, false));
            level.Stairs.Add(new Stair("stair_ne",
                                       new Rect2(40f, 40f, 2f, 4f), 0, 1, false));
            return level;
        }

        private static void SyntheticWestPartition(List<string> f)
        {
            LevelDef level = SyntheticWest();
            Dictionary<CellCoord, LevelDef> cells =
                CellPartition.Partition(level, CellSize);

            Check(f, "128x128 at 32u partitions into 16 cells", cells.Count == 16);
            bool keysInRange = true;
            for (int y = -2; y <= 1; y++)
            for (int x = -2; x <= 1; x++)
                if (!cells.ContainsKey(new CellCoord(x, y))) keysInRange = false;
            Check(f, "16 cells are exactly x,y in -2..1", keysInRange);
            Check(f, "synthetic validate empty",
                CellPartition.Validate(level, cells).Count == 0);
            Check(f, "synthetic prop count preserved",
                CountCellProps(cells) == level.Props.Count);
            Check(f, "synthetic terrace count preserved",
                CountCellTerraces(cells) == level.Terraces.Count);
            Check(f, "synthetic stair count preserved",
                CountCellStairs(cells) == level.Stairs.Count);

            // Full-size cells, no clipping needed on aligned bounds.
            LevelDef corner = cells[new CellCoord(-2, -2)];
            Check(f, "cell (-2,-2) bounds (-64,-64,32,32)",
                Approx(corner.GroundBounds.X, -64f) && Approx(corner.GroundBounds.Y, -64f)
                && Approx(corner.GroundBounds.W, 32f) && Approx(corner.GroundBounds.H, 32f));
            Check(f, "cell (-2,-2) id", corner.Id == "synthetic_west:-2,-2");

            Check(f, "prop_sw owned by (-2,-2) once",
                PropOwners(cells, "prop_sw").Count == 1
                && PropOwners(cells, "prop_sw")[0] == new CellCoord(-2, -2));
            Check(f, "prop_ne owned by (1,1) once",
                PropOwners(cells, "prop_ne").Count == 1
                && PropOwners(cells, "prop_ne")[0] == new CellCoord(1, 1));
            Check(f, "long_wall_crossing owned whole by (0,0) once",
                PropOwners(cells, "long_wall_crossing").Count == 1
                && PropOwners(cells, "long_wall_crossing")[0] == new CellCoord(0, 0));
            Check(f, "wall_centre_on_border owned by (1,0)",
                PropOwners(cells, "wall_centre_on_border").Count == 1
                && PropOwners(cells, "wall_centre_on_border")[0] == new CellCoord(1, 0));
            Check(f, "prop_centre_outside_east clamped to (1,0) once",
                PropOwners(cells, "prop_centre_outside_east").Count == 1
                && PropOwners(cells, "prop_centre_outside_east")[0] == new CellCoord(1, 0));
            Check(f, "prop_negative_border owned by (-1,-1)",
                PropOwners(cells, "prop_negative_border").Count == 1
                && PropOwners(cells, "prop_negative_border")[0] == new CellCoord(-1, -1));
            Check(f, "terrace_crossing owned by (0,-2)",
                TerraceOwners(cells, "terrace_crossing").Count == 1
                && TerraceOwners(cells, "terrace_crossing")[0] == new CellCoord(0, -2));
            Check(f, "stair_crossing owned by (0,0)",
                StairOwners(cells, "stair_crossing").Count == 1
                && StairOwners(cells, "stair_crossing")[0] == new CellCoord(0, 0));

            bool globalCopied = false;
            foreach (KeyValuePair<CellCoord, LevelDef> pair in cells)
                if (pair.Value.Zones.Count > 0 || pair.Value.Edges.Count > 0)
                    globalCopied = true;
            Check(f, "synthetic cells carry no global zones/edges", !globalCopied);
        }

        private static void ValidateCatchesTampering(List<string> f)
        {
            LevelDef level = SyntheticWest();

            Dictionary<CellCoord, LevelDef> dup =
                CellPartition.Partition(level, CellSize);
            dup[new CellCoord(1, 1)].Props.Add(level.Props[0]); // prop_sw twice
            Check(f, "validate catches duplicated prop",
                CellPartition.Validate(level, dup).Count > 0);

            Dictionary<CellCoord, LevelDef> missing =
                CellPartition.Partition(level, CellSize);
            missing[new CellCoord(-2, -2)].Props.RemoveAt(0);
            Check(f, "validate catches missing prop",
                CellPartition.Validate(level, missing).Count > 0);

            Dictionary<CellCoord, LevelDef> unknown =
                CellPartition.Partition(level, CellSize);
            unknown[new CellCoord(0, 0)].Props.Add(
                new PropDef("not_in_level", new Rect2(0f, 0f, 1f, 1f),
                            0, false, false, 1f, "marker"));
            Check(f, "validate catches unknown prop",
                CellPartition.Validate(level, unknown).Count > 0);

            Dictionary<CellCoord, LevelDef> gap =
                CellPartition.Partition(level, CellSize);
            Rect2 shrunk = gap[new CellCoord(0, 0)].GroundBounds;
            gap[new CellCoord(0, 0)].GroundBounds =
                new Rect2(shrunk.X, shrunk.Y, shrunk.W - 1f, shrunk.H);
            Check(f, "validate catches tiling gap",
                CellPartition.Validate(level, gap).Count > 0);

            Dictionary<CellCoord, LevelDef> overlap =
                CellPartition.Partition(level, CellSize);
            Rect2 grown = overlap[new CellCoord(0, 0)].GroundBounds;
            overlap[new CellCoord(0, 0)].GroundBounds =
                new Rect2(grown.X, grown.Y, grown.W + 1f, grown.H);
            Check(f, "validate catches tiling overlap",
                CellPartition.Validate(level, overlap).Count > 0);

            Dictionary<CellCoord, LevelDef> zoned =
                CellPartition.Partition(level, CellSize);
            zoned[new CellCoord(0, 0)].Zones.Add(level.Zones[0]);
            Check(f, "validate catches copied global zone",
                CellPartition.Validate(level, zoned).Count > 0);

            Check(f, "validate catches empty partition of non-empty level",
                CellPartition.Validate(level,
                    new Dictionary<CellCoord, LevelDef>()).Count > 0);
        }

        private static void DeterminismAndGuards(List<string> f)
        {
            LevelDef level = Gate1ALevel.Build();
            Dictionary<CellCoord, LevelDef> a =
                CellPartition.Partition(level, CellSize);
            Dictionary<CellCoord, LevelDef> b =
                CellPartition.Partition(level, CellSize);
            bool same = a.Count == b.Count;
            foreach (KeyValuePair<CellCoord, LevelDef> pair in a)
            {
                LevelDef other;
                if (!b.TryGetValue(pair.Key, out other)
                    || other.Id != pair.Value.Id
                    || other.Props.Count != pair.Value.Props.Count
                    || other.Terraces.Count != pair.Value.Terraces.Count
                    || other.Stairs.Count != pair.Value.Stairs.Count)
                    same = false;
            }
            Check(f, "partition is deterministic (keys, ids, counts)", same);

            Check(f, "partition rejects cellSize 0", ThrowsOutOfRange(delegate
            {
                CellPartition.Partition(level, 0f);
            }));
            Check(f, "ownerCell rejects negative cellSize", ThrowsOutOfRange(delegate
            {
                CellPartition.OwnerCell(new Rect2(0f, 0f, 1f, 1f), -32f);
            }));
        }

        private static bool ThrowsOutOfRange(Action action)
        {
            try { action(); return false; }
            catch (ArgumentOutOfRangeException) { return true; }
        }

        private static bool Approx(float a, float b)
        {
            return Math.Abs(a - b) < 1e-4f;
        }

        private static int CountCellProps(Dictionary<CellCoord, LevelDef> cells)
        {
            int n = 0;
            foreach (KeyValuePair<CellCoord, LevelDef> pair in cells)
                n += pair.Value.Props.Count;
            return n;
        }

        private static int CountCellTerraces(Dictionary<CellCoord, LevelDef> cells)
        {
            int n = 0;
            foreach (KeyValuePair<CellCoord, LevelDef> pair in cells)
                n += pair.Value.Terraces.Count;
            return n;
        }

        private static int CountCellStairs(Dictionary<CellCoord, LevelDef> cells)
        {
            int n = 0;
            foreach (KeyValuePair<CellCoord, LevelDef> pair in cells)
                n += pair.Value.Stairs.Count;
            return n;
        }

        private static List<CellCoord> PropOwners(
            Dictionary<CellCoord, LevelDef> cells, string id)
        {
            var owners = new List<CellCoord>();
            foreach (KeyValuePair<CellCoord, LevelDef> pair in cells)
                for (int i = 0; i < pair.Value.Props.Count; i++)
                    if (pair.Value.Props[i].Id == id) owners.Add(pair.Key);
            return owners;
        }

        private static List<CellCoord> TerraceOwners(
            Dictionary<CellCoord, LevelDef> cells, string id)
        {
            var owners = new List<CellCoord>();
            foreach (KeyValuePair<CellCoord, LevelDef> pair in cells)
                for (int i = 0; i < pair.Value.Terraces.Count; i++)
                    if (pair.Value.Terraces[i].Id == id) owners.Add(pair.Key);
            return owners;
        }

        private static List<CellCoord> StairOwners(
            Dictionary<CellCoord, LevelDef> cells, string id)
        {
            var owners = new List<CellCoord>();
            foreach (KeyValuePair<CellCoord, LevelDef> pair in cells)
                for (int i = 0; i < pair.Value.Stairs.Count; i++)
                    if (pair.Value.Stairs[i].Id == id) owners.Add(pair.Key);
            return owners;
        }

        private static void Check(List<string> f, string name, bool condition)
        {
            if (!condition) f.Add(name);
        }
    }
}
