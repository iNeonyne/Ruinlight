using System;
using System.Collections.Generic;
using Eclipsia.Core;

namespace Eclipsia.Data
{
    /// <summary>
    /// PLACEHOLDER visual choice for greybox props/tiles (not production
    /// art): pure data -> sprite-key mapping, no UnityEngine, so the whole
    /// West map's placeholder coverage is headless-testable
    /// (PlaceholderVisualSelfTests). GreyboxLevelBuilder turns keys into
    /// sprites via PlaceholderArt; a null key means "grey volume fallback"
    /// and must not happen for any authored West/Gate 1A prop.
    ///
    /// Tile choice is by authored ZONE (smallest containing zone wins, so
    /// the full-bounds west_wilds fallback never shadows a settlement),
    /// replacing the old hard-coded Gate 1A rects. Prop choice is by kind,
    /// refined by zone/id where the West needs variants: houses differ per
    /// settlement, trees are dead in graves/corruption, corruption
    /// crystals are PURPLE (white crystals are Elyra's alone), stalls are
    /// their own blocking kind, fences are recognised by id. Secret
    /// crystal glints use the small prop_white_crystal_secret key (0.7u);
    /// landmark white clusters stay prop_white_crystal_cluster (2.4u). Collision, footprints, bands and
    /// foot-Y sorting are authored data and are never touched here.
    /// </summary>
    public static class PlaceholderVisualMap
    {
        /// <summary>Smallest-area zone containing the point, or "" if none.
        /// Deterministic: ties keep the first authored zone.</summary>
        public static string ZoneIdAt(IList<ZoneDef> zones, Vec2 point)
        {
            if (zones == null) return "";
            string best = "";
            float bestArea = float.MaxValue;
            for (int i = 0; i < zones.Count; i++)
            {
                ZoneDef z = zones[i];
                if (!z.Rect.Contains(point)) continue;
                float area = z.Rect.W * z.Rect.H;
                if (area < bestArea) { bestArea = area; best = z.Id; }
            }
            return best;
        }

        /// <summary>Placeholder ground-tile sprite key for one 1x1 ground
        /// cell in a zone. Checker + coordinate hash only: deterministic
        /// across cells, reloads and streaming seams.</summary>
        // Authored road centrelines (ground units), mirroring the
        // banner-pair lines in WestMapLevel/Gate1ALevel. Roads read as
        // a ~4.4u tile ribbon inside the banner pairs, not as a whole
        // zone rect of road checker (banner_road rect is 30x44) and not
        // as invisible lines across the wilds (south/north/Aldenmere/
        // Millow roads had no ground read at all). Settlement plaza,
        // sanctuary floor and village streets keep their zone tiles.
        // Segment endpoints: ax, ay, bx, by. Keep in sync with the
        // banner pairs; PlaceholderVisualSelfTests samples the lines.
        private static readonly float[,] RoadSegments =
        {
            { 42f, -22f, 42f, 24f },      // banner spine Briarford<->Veywatch
            { 22f, 13f, 42f, 13f },       // sanctuary east stairs -> spine
            { 38.5f, -6f, 27f, 12.8f },   // shrine shortcut desire line
            { -30f, -38f, 32f, -38f },    // south road Millow->graves->Briarford
            { -42f, -19f, -42f, 33f },    // north road Millow->corruption
            { -32f, 44f, 2f, 44f },       // Aldenmere approach road
            { 2f, 44f, 16f, 47.5f },      // vista checkpoint road
            { 0f, 34.5f, 0f, 44f },       // clearing drop landing road
            { 35f, 32.5f, 20.5f, 44f },   // Veywatch -> Aldenmere road
            { -8.5f, -8.5f, -30f, -24f }, // crater SW breach -> Millow
            { 1f, 3.5f, 15f, 3.5f },      // crater exit -> approach
            { 15f, 3.5f, 15f, 8f },       // approach -> sanctuary stairs
            { 9.5f, 16f, 1.2f, 16f },     // causeway
            { 1.2f, 16f, 1.2f, 24f },     // clearing stairs + arena axis
        };

        private const float RoadHalfWidth = 2.2f;

        /// <summary>True when the 1u cell centre sits on an authored
        /// road centreline (see RoadSegments). Pure + deterministic, so
        /// streaming seams agree on both sides of a border.</summary>
        public static bool OnRoad(float gx, float gy)
        {
            return RoadDistance(gx, gy) <= RoadHalfWidth;
        }

        /// <summary>Distance (ground units) from cell centre to the
        /// nearest authored road centreline. Grass pass: cells just
        /// off the ribbon use the grass/road fringe tile so road
        /// edges blend instead of checker-cutting into the field.</summary>
        public static float RoadDistance(float gx, float gy)
        {
            float px = gx + 0.5f, py = gy + 0.5f;
            float best = float.MaxValue;
            for (int i = 0; i < RoadSegments.GetLength(0); i++)
            {
                float ax = RoadSegments[i, 0], ay = RoadSegments[i, 1];
                float dx = RoadSegments[i, 2] - ax;
                float dy = RoadSegments[i, 3] - ay;
                float len2 = dx * dx + dy * dy;
                float t = len2 > 0f
                    ? ((px - ax) * dx + (py - ay) * dy) / len2 : 0f;
                if (t < 0f) t = 0f; else if (t > 1f) t = 1f;
                float ex = px - (ax + dx * t), ey = py - (ay + dy * t);
                float d = (float)Math.Sqrt(ex * ex + ey * ey);
                if (d < best) best = d;
            }
            return best;
        }

        // Grass variants by hash, never by checker parity: a/b/c/d
        // share one mean value, so fields read as continuous meadow
        // with patches, not alternating diamonds (grass pass).
        private static string GrassVariant(int hash)
        {
            int m = hash % 10;
            return m < 4 ? "tile_grass" : m < 7 ? "tile_grass_b"
                : m < 9 ? "tile_grass_c" : "tile_grass_d";
        }

        /// <summary>Coherent value-noise patch field 0..1 (depth
        /// pass 2026-12-26): material choice follows 4-6 tile
        /// patches, never checker parity or singleton hash tiles,
        /// so ground reads as worn areas with transitions instead
        /// of alternating diamonds. Pure function of world coords:
        /// streaming seams/reloads agree. Also drives the builder's
        /// smooth rolling-light tint.</summary>
        public static float PatchNoise(float gx, float gy,
                                       float scale, int seed)
        {
            float fx = (gx + 0.5f) / scale, fy = (gy + 0.5f) / scale;
            int ix = (int)Math.Floor(fx), iy = (int)Math.Floor(fy);
            float tx = fx - ix, ty = fy - iy;
            float sx = tx * tx * (3f - 2f * tx);
            float sy = ty * ty * (3f - 2f * ty);
            float a = Lattice(ix, iy, seed);
            float b = Lattice(ix + 1, iy, seed);
            float c = Lattice(ix, iy + 1, seed);
            float d = Lattice(ix + 1, iy + 1, seed);
            float top = a + (b - a) * sx;
            float bot = c + (d - c) * sx;
            return top + (bot - top) * sy;
        }

        private static float Lattice(int ix, int iy, int seed)
        {
            unchecked
            {
                int h = ix * 374761393 + iy * 668265263
                    + seed * 974634211;
                h = (h ^ (h >> 13)) * 1274126177;
                return ((h ^ (h >> 16)) & 0xffff) / 65535f;
            }
        }

        public static string TileKeyFor(string zoneId, float gx, float gy)
        {
            int ix = (int)Math.Floor(gx);
            int iy = (int)Math.Floor(gy);
            int hash = Mod(ix * 73856093 ^ iy * 19349663, 997);
            // Patch fields: n = large worn-area patches, m = smaller
            // accent clusters. Threshold bands between materials use
            // the transition tile where one exists (grass/dirt).
            float n = PatchNoise(gx, gy, 5f, 11);
            float m = PatchNoise(gx, gy, 2.6f, 29);
            // Road ribbon wins over zone floor except where the zone
            // floor is the read (settlement plaza / sanctuary floor).
            // Core = stone, outer ribbon = worn dirt edge, so the
            // road has a centre, shoulders and a fringe (below).
            if (zoneId != "briarford" && zoneId != "millow"
                && zoneId != "veywatch" && zoneId != "sanctuary")
            {
                float rd = RoadDistance(gx, gy);
                if (rd <= 1.2f) return "tile_road";
                if (rd <= RoadHalfWidth)
                    return m > 0.72f ? "tile_road" : "tile_dirt_path";
            }
            // Grass/road fringe: one tile of stone-dirt creeping into
            // grass beside the ribbon (grassy zones only).
            if ((zoneId == "west_wilds" || zoneId == "banner_road"
                    || zoneId == "clearing" || zoneId == "graves"
                    || zoneId == "" || zoneId == null)
                && RoadDistance(gx, gy) <= RoadHalfWidth + 1.2f)
                return "tile_grass_road_edge";
            // Zone recipes: one dominant material, a second material
            // in coherent worn patches, accents in clusters only.
            switch (zoneId)
            {
                case "crater":
                    return m > 0.74f ? "tile_crater"
                        : n > 0.62f ? "tile_stone" : "tile_dirt_path";
                case "approach":
                case "causeway":
                    return n > 0.64f ? "tile_dirt_path" : "tile_stone";
                case "sanctuary":
                    // Marble floor dominant, older stone paving in
                    // patches, grass reclaiming the far corners.
                    return m > 0.84f ? GrassVariant(hash)
                        : n > 0.66f ? "tile_stone"
                        : "tile_sanctuary_floor";
                case "clearing":
                    return m > 0.80f ? "tile_crater"
                        : n > 0.68f ? "tile_grass_dirt_edge"
                        : n > 0.60f ? "tile_dirt_path"
                        : GrassVariant(hash);
                case "banner_road":
                    // Off-ribbon banner fields: meadow with worn dirt
                    // patches so the road ribbon is the only road read.
                    return m > 0.88f ? "tile_stone"
                        : n > 0.66f ? "tile_grass_dirt_edge"
                        : n > 0.58f ? "tile_dirt_path"
                        : GrassVariant(hash);
                case "briarford":
                    // Plaza dominant, stone paving patches, grass
                    // yards in clusters (not single green diamonds).
                    return m > 0.74f ? GrassVariant(hash)
                        : n > 0.62f ? "tile_stone"
                        : "tile_village_plaza";
                case "millow":
                    // Crop rows read as field structure; dirt furrows
                    // only inside worn patches, plaza near the centre
                    // clusters, field grass elsewhere.
                    if (Mod(iy, 4) == 0 && n > 0.38f)
                        return "tile_dirt_path";
                    return m > 0.80f ? "tile_village_plaza"
                        : n > 0.60f ? GrassVariant(hash) : "tile_field";
                case "veywatch":
                    return m > 0.86f ? GrassVariant(hash)
                        : n > 0.60f ? "tile_village_plaza"
                        : "tile_stone";
                case "aldenmere_approach":
                    return m > 0.86f ? "tile_corruption_ground"
                        : n > 0.64f ? "tile_stone"
                        : "tile_sanctuary_floor";
                case "graves":
                    return n > 0.66f ? "tile_dirt_path"
                        : m > 0.55f ? "tile_graves_ground"
                        : GrassVariant(hash);
                case "corruption_front":
                    // Reclaiming fringe: sick grass with purple veins
                    // at the front, corruption stays the signature.
                    return m > 0.82f ? "tile_grass_corruption_edge"
                        : n > 0.64f ? "tile_crater"
                        : "tile_corruption_ground";
                default: // west_wilds + unknown/no zone: meadow first,
                    // dirt worn patches with a transition band, rare
                    // clustered stone outcrops.
                    return m > 0.88f ? "tile_stone"
                        : n > 0.66f ? "tile_dirt_path"
                        : n > 0.58f ? "tile_grass_dirt_edge"
                        : GrassVariant(hash);
            }
        }

        /// <summary>Placeholder prop sprite key by kind, refined by zone/id.
        /// Null = unknown kind, grey-volume fallback in the builder.</summary>
        public static string PropKeyFor(PropDef prop, string zoneId)
        {
            if (prop == null) return null;
            string id = prop.Id ?? "";
            switch (prop.Kind)
            {
                case "column": return "prop_column";
                case "banner": return "prop_banner";
                case "shrine": return "prop_sanctuary_shrine";
                case "pool": return "prop_corruption_pool";
                case "boss": return "boss_remnant";
                case "grave": return "prop_grave";
                case "signpost": return "prop_signpost";
                // Ch1 HD PASS prop kinds (ProductionArt HD table).
                case "wagon": return "prop_wagon";
                case "bush": return "prop_bush";
                case "well": return "prop_well";
                case "stall": return "prop_stall_market";
                case "gate": return "prop_gate_marble";
                case "tree":
                    return zoneId == "graves" || zoneId == "corruption_front"
                        || id.IndexOf("corruption", StringComparison.Ordinal) >= 0
                        || id.IndexOf("graves", StringComparison.Ordinal) >= 0
                        ? "prop_tree_dead" : "prop_tree";
                case "house":
                    if (zoneId == "millow" || id.StartsWith("house_millow", StringComparison.Ordinal))
                        return "prop_house_millow";
                    if (zoneId == "veywatch" || id.StartsWith("house_vey", StringComparison.Ordinal))
                        return "prop_house_veywatch";
                    return "prop_house_briarford";
                case "wall":
                    return id.IndexOf("fence", StringComparison.Ordinal) >= 0
                        ? "prop_fence_wood" : "prop_wall_marble";
                case "rubble":
                    return "prop_rubble";
                case "crystal":
                    if (id.IndexOf("secret", StringComparison.Ordinal) >= 0)
                        return "prop_white_crystal_secret";
                    return zoneId == "corruption_front"
                        || id.IndexOf("corruption", StringComparison.Ordinal) >= 0
                        ? "prop_crystal_corruption"
                        : "prop_white_crystal_cluster";
                case "marker":
                    if (id == "marker_nia") return "cast_nia";
                    if (id == "marker_maren") return "cast_maren";
                    if (id == "marker_alba") return "cast_alba";
                    if (id == "marker_vey") return "cast_vey";
                    if (id == "marker_tomas") return "cast_tomas";
                    if (id.IndexOf("secret", StringComparison.Ordinal) >= 0)
                        return "prop_white_crystal_secret";
                    return "cast_tomas"; // generic villager marker
                default:
                    return null;
            }
        }

        private static int Mod(int value, int modulus)
        {
            int r = value % modulus;
            return r < 0 ? r + modulus : r;
        }
    }
}
