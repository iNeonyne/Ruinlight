using System.Collections.Generic;
using Eclipsia.Core;

namespace Eclipsia.Data
{
    /// <summary>
    /// Pure headless checks for the PLACEHOLDER West visual mapping: every
    /// authored prop (Gate 1A + West) resolves to a placeholder sprite key
    /// (no grey-quad fallbacks), houses/trees/crystals get their zone
    /// variants, tile choice follows zones (not Gate 1A rects), and the
    /// smallest containing zone wins over the west_wilds fallback.
    /// Returns failure strings; empty list = pass.
    /// </summary>
    public static class PlaceholderVisualSelfTests
    {
        public static List<string> RunAll()
        {
            var failures = new List<string>();
            LevelDef west = WestMapLevel.Build();
            LevelDef gate = Gate1ALevel.Build();

            // Coverage: no authored prop falls back to a grey quad.
            CheckCoverage(failures, west, "west");
            CheckCoverage(failures, gate, "gate1a");

            // Zone resolution: settlement beats full-bounds west_wilds.
            Expect(failures, "briarford centre zone",
                PlaceholderVisualMap.ZoneIdAt(west.Zones, new Vec2(42f, -30f)),
                "briarford");
            Expect(failures, "millow centre zone",
                PlaceholderVisualMap.ZoneIdAt(west.Zones, new Vec2(-42f, -30f)),
                "millow");
            Expect(failures, "corruption zone",
                PlaceholderVisualMap.ZoneIdAt(west.Zones, new Vec2(-44f, 42f)),
                "corruption_front");
            Expect(failures, "wilds fallback zone",
                PlaceholderVisualMap.ZoneIdAt(west.Zones, new Vec2(-60f, -60f)),
                "west_wilds");
            Expect(failures, "sanctuary zone",
                PlaceholderVisualMap.ZoneIdAt(west.Zones, new Vec2(16f, 12f)),
                "sanctuary");

            // House variants per settlement.
            ExpectProp(failures, west, "house_briar_a", "prop_house_briarford");
            ExpectProp(failures, west, "house_millow_a", "prop_house_millow");
            ExpectProp(failures, west, "house_vey_a", "prop_house_veywatch");

            // Dead trees in graves/corruption, living trees on roads.
            ExpectProp(failures, west, "tree_graves_a", "prop_tree_dead");
            ExpectProp(failures, west, "tree_corruption_a", "prop_tree_dead");
            ExpectProp(failures, west, "tree_briar_a", "prop_tree");

            // Corruption crystals purple; Elyra/shrine-side crystals white.
            ExpectProp(failures, west, "crystal_corruption_a",
                "prop_crystal_corruption");
            ExpectProp(failures, west, "crater_heart",
                "prop_white_crystal_cluster");
            // Secret glints are the small 0.7u crystal, not the
            // 2.4u landmark cluster (crater_heart above).
            ExpectProp(failures, west, "crystal_graves_secret",
                "prop_white_crystal_secret");
            ExpectProp(failures, west, "marker_graves_secret",
                "prop_white_crystal_secret");

            // New West kinds + id-refined variants.
            ExpectProp(failures, west, "grave_a", "prop_grave");
            ExpectProp(failures, west, "signpost_briarford", "prop_signpost");
            ExpectProp(failures, west, "gate_aldenmere_vista", "prop_gate_marble");
            ExpectProp(failures, gate, Gate1ALevel.ResonanceGateId,
                "prop_gate_marble");
            ExpectProp(failures, west, "briar_fence_n_w", "prop_fence_wood");
            ExpectProp(failures, west, "west_edge_n_0", "prop_wall_marble");
            // Stalls are their own kind now (ids kept stable);
            // plain rubble stays rubble.
            ExpectProp(failures, west, "rubble_briar_stall_a",
                "prop_stall_market");
            ExpectProp(failures, west, "rubble_millow_stall_b",
                "prop_stall_market");
            ExpectProp(failures, west, "rubble_road_e_a",
                "prop_rubble");
            // Ch1 HD PASS prop kinds.
            ExpectProp(failures, west, "wagon_graves", "prop_wagon");
            ExpectProp(failures, west, "well_briarford", "prop_well");
            ExpectProp(failures, west, "bush_briarford_gate", "prop_bush");
            ExpectProp(failures, west, "marker_alba", "cast_alba");
            ExpectProp(failures, west, "marker_vey", "cast_vey");
            ExpectProp(failures, west, "marker_tomas", "cast_tomas");
            ExpectProp(failures, west, "marker_nia", "cast_nia");
            ExpectProp(failures, west, "marker_maren", "cast_maren");
            ExpectProp(failures, west, "pool_corruption_a",
                "prop_corruption_pool");
            ExpectProp(failures, west, "shrine_banner_road",
                "prop_sanctuary_shrine");

            // Tile choice by zone: sample each zone, require its signature
            // tile to appear and Gate-1A-only leakage to stay out.
            ExpectTileSeen(failures, "briarford", "tile_village_plaza");
            ExpectTileSeen(failures, "millow", "tile_field");
            ExpectTileSeen(failures, "banner_road", "tile_road");
            ExpectTileSeen(failures, "graves", "tile_graves_ground");
            ExpectTileSeen(failures, "corruption_front",
                "tile_corruption_ground");
            ExpectTileSeen(failures, "sanctuary", "tile_sanctuary_floor");
            ExpectTileSeen(failures, "crater", "tile_crater");
            // Same coordinates, different zone -> different tile family:
            // proves choice is zone-driven, not the old fixed rects.
            string inBriarford = PlaceholderVisualMap.TileKeyFor(
                "briarford", 42f, -30f);
            string inWilds = PlaceholderVisualMap.TileKeyFor(
                "west_wilds", 42f, -30f);
            if (inBriarford == inWilds)
                failures.Add("tile choice not zone-driven at 42,-30: " +
                             inBriarford);
            // Road ribbon: centrelines read as road, off-line zone
            // fields do not (route readability, not zone checker).
            Expect(failures, "spine road tile",
                PlaceholderVisualMap.TileKeyFor("banner_road", 42f, 0f),
                "tile_road");
            if (PlaceholderVisualMap.TileKeyFor("banner_road", 24f, -18f)
                    == "tile_road")
                failures.Add("banner field off-ribbon reads as road");
            Expect(failures, "south road tile in wilds",
                PlaceholderVisualMap.TileKeyFor("west_wilds", -18f, -38f),
                "tile_road");
            Expect(failures, "north road tile in wilds",
                PlaceholderVisualMap.TileKeyFor("west_wilds", -42f, 10f),
                "tile_road");
            if (!PlaceholderVisualMap.OnRoad(34f, 3f))
                failures.Add("shortcut desire line not on road ribbon");
            if (PlaceholderVisualMap.OnRoad(24f, -18f))
                failures.Add("banner field wrongly on road ribbon");
            // Settlement plaza keeps its floor on the spine line.
            if (PlaceholderVisualMap.TileKeyFor("briarford", 42f, -30f)
                    == "tile_road")
                failures.Add("Briarford plaza overridden by road ribbon");

            // Depth pass: NO checkerboard. In every zone the share
            // of adjacent tile pairs with different materials must
            // stay patch-like (<45%; parity checker = 100%), and
            // transition tiles must appear in natural zones.
            string[] zones = { "crater", "approach", "sanctuary",
                "clearing", "banner_road", "briarford", "millow",
                "veywatch", "aldenmere_approach", "graves",
                "corruption_front", "west_wilds" };
            for (int zi = 0; zi < zones.Length; zi++)
            {
                int diff = 0, pairs = 0;
                for (int gx = -40; gx < 40; gx++)
                for (int gy = -40; gy < 40; gy++)
                {
                    // Grass a/b/c/d + field are one material family
                    // (shared mean value, hash variant only).
                    string a = TileFamily(PlaceholderVisualMap
                        .TileKeyFor(zones[zi], gx, gy));
                    if (a != TileFamily(PlaceholderVisualMap
                            .TileKeyFor(zones[zi], gx + 1, gy))) diff++;
                    if (a != TileFamily(PlaceholderVisualMap
                            .TileKeyFor(zones[zi], gx, gy + 1))) diff++;
                    pairs += 2;
                }
                if (diff > pairs * 0.45f)
                    failures.Add("zone " + zones[zi]
                        + " ground reads as checkerboard: "
                        + diff + "/" + pairs + " adjacent pairs differ");
            }
            ExpectTileSeen(failures, "west_wilds",
                "tile_grass_dirt_edge");
            ExpectTileSeen(failures, "briarford", "tile_stone");
            // Road shoulders: worn dirt between stone core and field.
            bool shoulder = false;
            for (int gy = -20; gy < 20 && !shoulder; gy++)
                shoulder = PlaceholderVisualMap.TileKeyFor(
                    "banner_road", 43f, gy) == "tile_dirt_path";
            if (!shoulder)
                failures.Add("road shoulder dirt edge missing");

            // Determinism (streaming seams must agree).
            if (PlaceholderVisualMap.TileKeyFor("millow", -42f, -30f) !=
                PlaceholderVisualMap.TileKeyFor("millow", -42f, -30f))
                failures.Add("tile choice not deterministic");

            return failures;
        }

        private static string TileFamily(string key)
        {
            return key != null && (key.StartsWith("tile_grass")
                    && key != "tile_grass_dirt_edge"
                    && key != "tile_grass_road_edge"
                    && key != "tile_grass_corruption_edge"
                    || key == "tile_field")
                ? "grass" : key;
        }

        private static void CheckCoverage(List<string> failures,
            LevelDef level, string label)
        {
            for (int i = 0; i < level.Props.Count; i++)
            {
                PropDef prop = level.Props[i];
                string zoneId = PlaceholderVisualMap.ZoneIdAt(
                    level.Zones, prop.Footprint.Center);
                string key = PlaceholderVisualMap.PropKeyFor(prop, zoneId);
                if (key == null)
                    failures.Add(label + " prop has no placeholder sprite: " +
                                 prop.Id + " kind=" + prop.Kind);
            }
        }

        private static void ExpectProp(List<string> failures, LevelDef level,
            string propId, string expectedKey)
        {
            for (int i = 0; i < level.Props.Count; i++)
            {
                PropDef prop = level.Props[i];
                if (prop.Id != propId) continue;
                string zoneId = PlaceholderVisualMap.ZoneIdAt(
                    level.Zones, prop.Footprint.Center);
                Expect(failures, "prop " + propId,
                    PlaceholderVisualMap.PropKeyFor(prop, zoneId), expectedKey);
                return;
            }
            failures.Add("prop not found: " + propId);
        }

        private static void ExpectTileSeen(List<string> failures,
            string zoneId, string expectedKey)
        {
            for (int gx = -60; gx < 60; gx += 3)
            for (int gy = -60; gy < 60; gy += 3)
                if (PlaceholderVisualMap.TileKeyFor(zoneId, gx, gy) == expectedKey)
                    return;
            failures.Add("zone " + zoneId + " never uses tile " + expectedKey);
        }

        private static void Expect(List<string> failures, string what,
            string actual, string expected)
        {
            if (actual != expected)
                failures.Add(what + ": expected " + expected +
                             ", got " + (actual ?? "null"));
        }
    }
}
