using System.Collections.Generic;
using UnityEngine;

namespace Eclipsia.Gameplay
{
    /// <summary>
    /// Chapter 1 art-sweep HD candidates (2026-12-26): E-11 Alba
    /// interior, L-04 night-close, V-04 ambient, terrace/fence,
    /// crater/graves variants, village/Millow/Veywatch variants,
    /// F-08 West map. CANDIDATES ONLY: strict-final = 0 until
    /// Neonyne verdict + device/sorting gates. Kept in its own file
    /// so parallel grass/depth/no-placeholder work in
    /// ProductionArt/GreyboxLevelBuilder is not overwritten; the
    /// integrator merges Keys into the prop table when placing.
    /// Sprites: Resources/Production/&lt;name&gt;, PPU 128, foot pivot
    /// (0.5, 0.02) except tiles/map/grade (centre). Missing file =
    /// loud LogError, no placeholder fallback.
    /// </summary>
    public static class ArtSweepArt
    {
        // name -> declared world height (units above foot pivot)
        private static readonly Dictionary<string, float> Heights =
            new Dictionary<string, float>
        {
            { "alba_table_hd", 1.55f }, { "alba_bench_hd", 1.05f },
            { "alba_hearth_hd", 2.45f }, { "alba_bed_hd", 1.75f },
            { "alba_register_desk_hd", 1.75f },
            { "alba_register_closed_hd", 1.75f },
            { "alba_door_closed_hd", 2.35f },
            { "alba_door_open_hd", 2.35f },
            { "alba_shelves_hd", 2.35f },
            { "navy_banner_torn_hd", 2.6f },
            { "navy_banner_hung_hd", 2.3f },
            { "navy_banner_hung_hd_sway", 2.3f },
            { "marble_column_broken_hd", 2.2f },
            { "grave_variant_a_hd", 1.7f },
            { "memorial_slab_hd", 2.4f },
            { "hero_helmet_hd", 1.45f },
            { "war_shield_sword_hd", 1.55f },
            { "grass_tuft_hd", 1.3f }, { "grass_tuft_hd_sway", 1.3f },
            { "herb_bundle_hd", 1.55f },
            { "orchard_tree_hd", 2.9f },
            { "orchard_tree_hd_sway", 2.9f },
            { "ford_stones_hd", 1.35f },
            { "mile_shrine_hd", 1.95f },
            { "briarford_house_b_hd", 3.4f },
            { "alba_house_hd", 3.4f },
            { "crates_barrels_hd", 1.85f },
            { "village_shrine_hd", 2.45f },
            { "millow_mill_hd", 3.6f }, { "millow_silo_hd", 3.6f },
            { "veywatch_palisade_hd", 2.1f },
            { "veywatch_palisade_ne_hd", 2.1f },
            { "veywatch_tower_hd", 3.9f },
            { "terrace_stairs_hd", 2.45f },
            { "terrace_stairs_ne_hd", 2.45f },
            { "terrace_balustrade_broken_hd", 1.75f },
            { "terrace_balustrade_broken_ne_hd", 1.75f },
            { "terrace_wall_corner_hd", 2.0f },
            { "terrace_wall_corner_ne_hd", 2.0f },
            { "fence_gate_hd", 2.0f }, { "fence_gate_ne_hd", 2.0f },
            { "wake_heart_crystal_hd", 2.0f },
            { "ambient_dust_hd", 1.5f }, { "ambient_leaves_hd", 1.5f },
            { "ambient_steam_hd", 1.5f },
            { "ambient_hearth_flame_hd", 1.5f },
            { "ambient_splash_hd", 1.3f },
            { "contact_shadow_small_hd", 0.75f },
            { "contact_shadow_large_hd", 0.95f },
            { "occluder_fade_mask_hd", 2.4f },
            { "night_light_pool_hd", 1.1f },
            { "night_window_pool_hd", 1.3f },
            { "night_shrine_point_hd", 1.5f },
            { "alba_table_night_hd", 1.55f },
            { "alba_hearth_night_hd", 2.45f },
            { "alba_bed_night_hd", 1.75f },
            { "alba_door_closed_night_hd", 2.35f },
            { "alba_house_night_hd", 3.4f },
        };

        private static readonly Dictionary<string, Sprite> Cache =
            new Dictionary<string, Sprite>();

        public static IEnumerable<string> Names { get { return Heights.Keys; } }

        public static float WorldHeight(string name)
        {
            float h;
            return name != null && Heights.TryGetValue(name, out h) ? h : 0f;
        }

        /// <summary>HD candidate sprite by file stem (no extension).
        /// Centre-pivot names: tile_hd_*, west_map_fragment_hd,
        /// night_grade_overlay_hd. Null + LogError if missing.</summary>
        public static Sprite Sprite(string name)
        {
            Sprite cached;
            if (name != null && Cache.TryGetValue(name, out cached))
                return cached;
            var tex = Resources.Load<Texture2D>("Production/" + name);
            Sprite sprite = null;
            if (tex != null)
            {
                tex.filterMode = FilterMode.Point;
                bool centre = name.StartsWith("tile_hd_")
                    || name == "west_map_fragment_hd"
                    || name == "night_grade_overlay_hd"
                    || name.StartsWith("contact_shadow")
                    || name.StartsWith("night_light")
                    || name.StartsWith("night_window");
                sprite = UnityEngine.Sprite.Create(tex,
                    new Rect(0, 0, tex.width, tex.height),
                    centre ? new Vector2(0.5f, 0.5f)
                           : new Vector2(0.5f, 0.02f), 128f);
            }
            else Debug.LogError("[CANDIDATE] art-sweep sprite MISSING: "
                + name + " - no placeholder fallback");
            Cache[name] = sprite;
            return sprite;
        }

        /// <summary>Uniform scale to declared world height. Height
        /// above pivot approximated from texture (pad included);
        /// exact pxAbovePivot is in the sweep manifest.</summary>
        public static Vector3 Scale(string name)
        {
            Sprite s = Sprite(name);
            float h = WorldHeight(name);
            if (s == null || h <= 0f) return Vector3.one;
            float aboveUnits = s.rect.height / 128f * 0.94f;
            float sc = h / aboveUnits;
            return new Vector3(sc, sc, 1f);
        }
    }
}
