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
    /// crystals are PURPLE (white crystals are Elyra's alone), stalls and
    /// fences are recognised by id. Collision, footprints, bands and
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
        public static string TileKeyFor(string zoneId, float gx, float gy)
        {
            int ix = (int)Math.Floor(gx);
            int iy = (int)Math.Floor(gy);
            bool alt = ((ix + iy) & 1) == 0;
            int hash = Mod(ix * 73856093 ^ iy * 19349663, 997);
            switch (zoneId)
            {
                case "crater":
                    return hash % 11 == 0 ? "tile_crater"
                        : alt ? "tile_dirt_path" : "tile_stone";
                case "approach":
                case "causeway":
                    return alt ? "tile_stone" : "tile_dirt_path";
                case "sanctuary":
                    return alt ? "tile_sanctuary_floor" : "tile_stone";
                case "clearing":
                    return hash % 13 == 0 ? "tile_crater"
                        : alt ? "tile_grass" : "tile_stone";
                case "banner_road":
                    return hash % 9 == 0 ? "tile_stone"
                        : alt ? "tile_road" : "tile_dirt_path";
                case "briarford":
                    return hash % 5 == 0 ? "tile_grass"
                        : alt ? "tile_village_plaza" : "tile_stone";
                case "millow":
                    if (Mod(iy, 4) == 0) return "tile_dirt_path";
                    return hash % 6 == 0 ? "tile_village_plaza"
                        : alt ? "tile_field" : "tile_grass";
                case "veywatch":
                    return alt ? "tile_stone" : "tile_village_plaza";
                case "aldenmere_approach":
                    return hash % 17 == 0 ? "tile_corruption_ground"
                        : alt ? "tile_sanctuary_floor" : "tile_stone";
                case "graves":
                    return alt ? "tile_graves_ground" : "tile_grass";
                case "corruption_front":
                    return alt ? "tile_corruption_ground" : "tile_crater";
                default: // west_wilds + unknown/no zone
                    return hash % 13 == 0 ? "tile_stone"
                        : alt ? "tile_grass" : "tile_dirt_path";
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
                    return id.IndexOf("_stall_", StringComparison.Ordinal) >= 0
                        ? "prop_stall_market" : "prop_rubble";
                case "crystal":
                    return zoneId == "corruption_front"
                        || id.IndexOf("corruption", StringComparison.Ordinal) >= 0
                        ? "prop_crystal_corruption"
                        : "prop_white_crystal_cluster";
                case "marker":
                    if (id == "marker_nia") return "cast_nia";
                    if (id == "marker_maren") return "cast_maren";
                    if (id.IndexOf("secret", StringComparison.Ordinal) >= 0)
                        return "prop_white_crystal_cluster";
                    return "prop_marker_villager";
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
