// Ch1 candidate integrator pass (2026-12-26): pure placement /
// staging / audio-mapping data for the art-sweep HD candidates,
// UI sprites and audio clips that were loadable but not used in
// the game. No UnityEngine here: CandidateIntegrationView
// (Presentation) renders/plays this table, and
// CandidateIntegrationSelfTests validates it headless against
// the authored West level. Everything named here is a production
// CANDIDATE (independent QC decides final; 10 HD props are final
// per QC-RUBRIC §13) - no placeholders, no fallback art.
//
// INTERIOR STAGING DECISION (E-11, was open SPEC §10.3):
// cutaway alcove, NOT a separate scene. When the first_meal or
// chapter1_close dialogue is open at Sister Alba's marker in
// Briarford, the interior set (floorboards/rug, hearth, shelves,
// table+bench, register, bed, door) is staged as a cutaway
// diorama around the marker and hidden again when the scene
// ends. Rationale: the West map is one seamless streaming world
// with proximity dialogue and no door/transition verb; a scene
// load would break streaming, save position and the Alba
// recovery path for one meal + one night close. The alcove is
// visual only - authored prop collision/LOS/sorting are
// untouched, and the village reads unchanged outside the scenes.
// Night close (L-04): same alcove with night variants, closed
// door, light/window pools, shrine point and a screen-space
// night grade; night persists in Briarford after the close is
// seen (chapter-complete rest), with hearth/night ambience.
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Data;

namespace Eclipsia.Gameplay
{
    public enum CandidateGroup
    {
        World,      // always placed in the West map
        Interior,   // Alba cutaway alcove (meal + night close)
        NightOnly,  // alcove/village night dressing
        Ambient,    // animated 3-frame ambient VFX (V-04)
    }

    public sealed class CandidatePlacement
    {
        public string Id;
        public string Sprite;       // ArtSweepArt file stem
        public string NightSprite;  // "" = same at night
        public string SwaySprite;   // "" = static
        public float X, Y;          // ground position (foot centre)
        public int Band;
        public int Layer;           // sorting offset vs foot-Y order
        public float ScaleMul;
        public CandidateGroup Group;
        public bool Overlay;        // intentionally over an authored prop

        public CandidatePlacement(string id, string sprite, float x,
            float y, CandidateGroup group)
        {
            Id = id; Sprite = sprite; NightSprite = ""; SwaySprite = "";
            X = x; Y = y; Band = 0; Layer = 0; ScaleMul = 1f;
            Group = group; Overlay = false;
        }
    }

    public static class CandidateIntegration
    {
        /// <summary>Alba marker centre (WestMapLevel marker_alba).</summary>
        public const float AlbaX = 44.75f;
        public const float AlbaY = -27.25f;

        private static CandidatePlacement P(string id, string sprite,
            float x, float y)
        {
            return new CandidatePlacement(id, sprite, x, y,
                CandidateGroup.World);
        }

        private static CandidatePlacement I(string id, string sprite,
            float dx, float dy, string night)
        {
            var p = new CandidatePlacement(id, sprite, AlbaX + dx,
                AlbaY + dy, CandidateGroup.Interior);
            p.NightSprite = night;
            return p;
        }

        /// <summary>All placements. Coordinates are authored against
        /// WestMapLevel: clear of paths/gates and of blocking prop
        /// footprints (validated), except Overlay house variants
        /// which dress an existing authored house.</summary>
        public static readonly CandidatePlacement[] Placements = Build();

        private static CandidatePlacement[] Build()
        {
            var list = new List<CandidatePlacement>();

            // ---- Briarford variants/dressing (E-10) ----
            var albaHouse = P("cand_alba_house", "alba_house_hd",
                49.5f, -34.25f);
            albaHouse.NightSprite = "alba_house_night_hd";
            albaHouse.Overlay = true; albaHouse.Layer = 2;
            albaHouse.ScaleMul = 1.18f;
            list.Add(albaHouse);
            var houseB = P("cand_house_b", "briarford_house_b_hd",
                49.25f, -27.5f);
            houseB.Overlay = true; houseB.Layer = 2;
            houseB.ScaleMul = 1.18f;
            list.Add(houseB);
            var albaDoor = P("cand_alba_house_door",
                "alba_door_closed_hd", 49.5f, -32.4f);
            albaDoor.Overlay = true; albaDoor.Layer = 3;
            albaDoor.ScaleMul = 0.8f;
            list.Add(albaDoor);
            list.Add(P("cand_briar_fence_gate", "fence_gate_hd",
                41.75f, -21.6f));
            list.Add(P("cand_briar_crates", "crates_barrels_hd",
                44.9f, -32.6f));
            list.Add(P("cand_briar_village_shrine", "village_shrine_hd",
                50.6f, -38.6f));
            var orchard = P("cand_briar_orchard", "orchard_tree_hd",
                51.2f, -30.8f);
            orchard.SwaySprite = "orchard_tree_hd_sway";
            list.Add(orchard);
            list.Add(P("cand_briar_herbs", "herb_bundle_hd",
                36.6f, -39.6f));

            // ---- Millow (E-13) / Veywatch (E-14) landmarks ----
            list.Add(P("cand_millow_mill", "millow_mill_hd",
                -43.4f, -24.2f));
            list.Add(P("cand_millow_silo", "millow_silo_hd",
                -45.9f, -25.6f));
            list.Add(P("cand_millow_crates", "crates_barrels_hd",
                -34.8f, -31.2f));
            var millOrchard = P("cand_millow_orchard",
                "orchard_tree_hd", -51.8f, -38.2f);
            millOrchard.SwaySprite = "orchard_tree_hd_sway";
            list.Add(millOrchard);
            list.Add(P("cand_vey_tower", "veywatch_tower_hd",
                50.9f, 38.6f));
            list.Add(P("cand_vey_palisade", "veywatch_palisade_hd",
                38.2f, 25.1f));
            list.Add(P("cand_vey_palisade_ne",
                "veywatch_palisade_ne_hd", 51.2f, 28.2f));
            list.Add(P("cand_vey_crates", "crates_barrels_hd",
                47.2f, 29.4f));

            // ---- Graves / war remains variants (E-07/E-12) ----
            list.Add(P("cand_grave_variant", "grave_variant_a_hd",
                6.2f, -44.3f));
            list.Add(P("cand_memorial_slab", "memorial_slab_hd",
                14.6f, -38.2f));
            list.Add(P("cand_hero_helmet", "hero_helmet_hd",
                2.1f, -37.4f));
            list.Add(P("cand_shield_sword", "war_shield_sword_hd",
                10.2f, -37.4f));
            list.Add(P("cand_graves_torn_banner",
                "navy_banner_torn_hd", -4.2f, -35.2f));

            // ---- Crater wake / battlefield / roads (L-01/E-09) ----
            list.Add(P("cand_wake_crystal", "wake_heart_crystal_hd",
                4.6f, -6.2f));
            list.Add(P("cand_crater_torn_banner",
                "navy_banner_torn_hd", -6.4f, -12.8f));
            list.Add(P("cand_broken_column",
                "marble_column_broken_hd", 28.2f, 17.6f));
            var hung = P("cand_sanctuary_hung_banner",
                "navy_banner_hung_hd", 17.6f, 8.6f);
            hung.SwaySprite = "navy_banner_hung_hd_sway";
            hung.Band = 1;
            list.Add(hung);
            list.Add(P("cand_mile_shrine", "mile_shrine_hd",
                46.6f, -10.2f));
            var ford = P("cand_ford_stones", "ford_stones_hd",
                18f, -38f);
            ford.Layer = -6; // flat crossing stones on the road
            list.Add(ford);
            list.Add(P("cand_road_herbs", "herb_bundle_hd",
                30.2f, -18.4f));
            float[,] tufts = { { 26f, 4f }, { 36.4f, -16.4f },
                { -14.2f, -30.4f }, { 47.8f, -19f } };
            for (int i = 0; i < tufts.GetLength(0); i++)
            {
                var tuft = P("cand_grass_tuft_" + i, "grass_tuft_hd",
                    tufts[i, 0], tufts[i, 1]);
                tuft.SwaySprite = "grass_tuft_hd_sway";
                list.Add(tuft);
            }

            // ---- Terrace dressing by the sanctuary stairs (E-03) ----
            list.Add(P("cand_terrace_stairs", "terrace_stairs_hd",
                25.6f, 17.8f));
            list.Add(P("cand_terrace_stairs_ne",
                "terrace_stairs_ne_hd", 31.2f, 14.2f));
            list.Add(P("cand_terrace_balustrade",
                "terrace_balustrade_broken_hd", 18.6f, 17.6f));
            list.Add(P("cand_terrace_balustrade_ne",
                "terrace_balustrade_broken_ne_hd", 27.2f, 20.2f));
            list.Add(P("cand_terrace_wall_corner",
                "terrace_wall_corner_hd", 23.6f, 19.4f));
            list.Add(P("cand_terrace_wall_corner_ne",
                "terrace_wall_corner_ne_hd", 30.6f, 20.6f));

            // ---- Contact shadows (V-04) under big new props ----
            string[,] shadows =
            {
                { "cand_shadow_mill", "contact_shadow_large_hd",
                    "-43.4", "-24.2" },
                { "cand_shadow_tower", "contact_shadow_large_hd",
                    "50.9", "38.6" },
                { "cand_shadow_shrine", "contact_shadow_large_hd",
                    "50.6", "-38.6" },
                { "cand_shadow_memorial", "contact_shadow_small_hd",
                    "14.6", "-38.2" },
                { "cand_shadow_crates", "contact_shadow_small_hd",
                    "44.9", "-32.6" },
            };
            for (int i = 0; i < shadows.GetLength(0); i++)
            {
                var sh = P(shadows[i, 0], shadows[i, 1],
                    float.Parse(shadows[i, 2],
                        System.Globalization.CultureInfo.InvariantCulture),
                    float.Parse(shadows[i, 3],
                        System.Globalization.CultureInfo.InvariantCulture));
                sh.Layer = -5;
                list.Add(sh);
            }

            // ---- Alba interior cutaway alcove (E-11) ----
            // Back row (north, +y): hearth / shelves / door.
            list.Add(I("cand_int_hearth", "alba_hearth_hd",
                -2.6f, 1.6f, "alba_hearth_night_hd"));
            list.Add(I("cand_int_shelves", "alba_shelves_hd",
                -0.6f, 1.9f, ""));
            var door = I("cand_int_door", "alba_door_open_hd",
                1.8f, 1.9f, "alba_door_closed_night_hd");
            list.Add(door);
            // Sides: register desk (open meal / closed night), bed.
            list.Add(I("cand_int_register", "alba_register_desk_hd",
                2.9f, 0.2f, "alba_register_closed_hd"));
            list.Add(I("cand_int_bed", "alba_bed_hd",
                -3.1f, -0.4f, "alba_bed_night_hd"));
            // Centre: table + bench (the meal itself).
            list.Add(I("cand_int_table", "alba_table_hd",
                0f, 0.1f, "alba_table_night_hd"));
            list.Add(I("cand_int_bench", "alba_bench_hd",
                0f, -1.3f, ""));
            var intShadow = I("cand_int_shadow",
                "contact_shadow_large_hd", 0f, -0.2f, "");
            intShadow.Layer = -5;
            list.Add(intShadow);

            // ---- Night-only dressing (L-04) ----
            var pool = new CandidatePlacement("cand_night_pool",
                "night_light_pool_hd", AlbaX, AlbaY - 0.2f,
                CandidateGroup.NightOnly);
            pool.Layer = -4;
            list.Add(pool);
            var window = new CandidatePlacement("cand_night_window",
                "night_window_pool_hd", AlbaX + 1.8f, AlbaY + 1.2f,
                CandidateGroup.NightOnly);
            window.Layer = -4;
            list.Add(window);
            list.Add(new CandidatePlacement("cand_night_shrine_point",
                "night_shrine_point_hd", 50.6f, -37.4f,
                CandidateGroup.NightOnly));
            // occluder_fade_mask_hd deliberately NOT placed: in the
            // Unity capture it read as a flat purple rectangle, not
            // a fade. Revisit only with a shader/alpha ramp.

            // ---- Ambient VFX emitters (V-04, 3 frames each) ----
            list.Add(Ambient("cand_amb_dust_crater",
                "ambient_dust_hd", 2f, -3f));
            list.Add(Ambient("cand_amb_dust_graves",
                "ambient_dust_hd", 6f, -38f));
            list.Add(Ambient("cand_amb_leaves_briar",
                "ambient_leaves_hd", 51.2f, -30.8f));
            list.Add(Ambient("cand_amb_leaves_millow",
                "ambient_leaves_hd", -51.8f, -38.2f));
            list.Add(Ambient("cand_amb_splash_well",
                "ambient_splash_hd", 39.5f, -29.6f));
            list.Add(Ambient("cand_amb_splash_ford",
                "ambient_splash_hd", 18f, -38f));
            var steam = Ambient("cand_amb_steam_table",
                "ambient_steam_hd", AlbaX, AlbaY + 0.9f);
            steam.Group = CandidateGroup.Interior;
            steam.Layer = 8;
            list.Add(steam);
            var flame = Ambient("cand_amb_hearth_flame",
                "ambient_hearth_flame_hd", AlbaX - 2.6f, AlbaY + 2.2f);
            flame.Group = CandidateGroup.Interior;
            flame.Layer = 8;
            list.Add(flame);

            return list.ToArray();
        }

        private static CandidatePlacement Ambient(string id,
            string sprite, float x, float y)
        {
            var p = new CandidatePlacement(id, sprite, x, y,
                CandidateGroup.Ambient);
            p.Layer = 8; // above props, below HUD; never a telegraph
            return p;
        }

        /// <summary>Interior floor: floorboards + rug diamonds
        /// (tile_hd_* centre pivot, 1 ground unit each).</summary>
        public static string InteriorTile(int dx, int dy)
        {
            return (dx == 0 && dy >= -1 && dy <= 0)
                || (dx == -1 && dy == 0) || (dx == 1 && dy == -1)
                ? "tile_hd_rug" : "tile_hd_floorboards";
        }

        // ---- Staging state (pure; view polls dialogue/session) ----
        public enum AlbaStage { Hidden, Meal, Night }

        /// <summary>Meal scene = day interior; close scene or
        /// close already seen (rest) = night. Anything else hidden,
        /// so the village is untouched outside the beats.</summary>
        public static AlbaStage StageFor(string activeTrigger,
            bool closeSeen)
        {
            if (activeTrigger == "first_meal") return AlbaStage.Meal;
            if (activeTrigger == "chapter1_close" || closeSeen)
                return AlbaStage.Night;
            return AlbaStage.Hidden;
        }

        // ---- Zone audio mapping (more hooks for 111 clips) ----
        /// <summary>Ambience loop per zone; night Briarford swaps
        /// to the interior-night loop. "" = keep current.</summary>
        public static string AmbienceFor(string zoneId, bool night)
        {
            switch (zoneId)
            {
                case "briarford":
                    return night ? "amb_interior_night_loop"
                                 : "amb_briarford_day_loop";
                case "millow":
                case "veywatch":
                case "graves":
                    return "amb_road_ruins_loop";
                case "banner_road":
                case "west_wilds":
                    return "amb_road_ruins_loop";
                case "aldenmere_approach":
                    return "amb_aldenmere_approach_loop";
                case "sanctuary":
                case "clearing":
                    return "sfx_sanctuary_hum_loop";
                case "corruption_front":
                    return "sfx_corruption_pool_loop";
                case "crater":
                case "approach":
                case "causeway":
                    return "amb_battlefield_loop";
                default: return "";
            }
        }

        /// <summary>Music stem per zone/stage. Boss/combat stems
        /// stay owned by the bootstrap combat hooks; this only
        /// moves explore/sanctuary/close by place. "" = keep.</summary>
        public static string MusicFor(string zoneId, AlbaStage stage)
        {
            if (stage == AlbaStage.Night)
                return "music_west_close_stem";
            if (stage == AlbaStage.Meal)
                return "music_west_sanctuary_stem";
            switch (zoneId)
            {
                case "sanctuary":
                case "clearing":
                    return "music_west_sanctuary_stem";
                case "briarford":
                case "millow":
                case "veywatch":
                case "banner_road":
                case "graves":
                case "west_wilds":
                case "aldenmere_approach":
                case "corruption_front":
                case "crater":
                case "approach":
                case "causeway":
                    return "music_west_explore_stem";
                default: return "";
            }
        }

        /// <summary>Footstep surface by zone/stage (H-02 variants).</summary>
        public static string StepSurfaceFor(string zoneId,
            AlbaStage stage)
        {
            if (stage != AlbaStage.Hidden) return "wood";
            switch (zoneId)
            {
                case "briarford":
                case "millow":
                case "veywatch": return "stone";
                case "sanctuary":
                case "clearing":
                case "causeway": return "marble";
                case "graves":
                case "crater":
                case "corruption_front": return "dirt";
                default: return "grass";
            }
        }

        /// <summary>UI candidate sprites wired by this pass
        /// (dialogue/HUD/map/card). Validator checks files exist.</summary>
        public static readonly string[] UiSprites =
        {
            "dialogue_plate", "dialogue_name_plate",
            "dialogue_advance_chevron", "dialogue_choice_plate",
            "icon_skip", "objective_line_plate", "icon_objective",
            "bar_hp_frame", "bar_hp_fill", "bar_hp_ghost",
            "bar_hp_low_pulse_frame", "bar_repair_frame",
            "bar_repair_fill", "bar_repair_cost_tick",
            "bar_ult_frame", "bar_ult_fill", "bar_ult_locked_fill",
            "bar_boss_frame", "bar_boss_fill", "boss_nameplate",
            "stick_base", "stick_knob", "icon_map", "icon_close",
            "map_panel_plate", "marker_player", "marker_objective",
            "marker_sanctuary", "marker_settlement", "marker_boss",
            "card_plate", "logo_eclipsia", "icon_sanctuary_safe",
            "btn_interact", "icon_interact",
        };

        /// <summary>Audio keys newly hooked by this pass (zone
        /// loops/stems above + footsteps/UI/dialogue/interact).</summary>
        public static readonly string[] AudioKeys =
        {
            "amb_briarford_day_loop", "amb_interior_hearth_loop",
            "amb_interior_night_loop", "amb_road_ruins_loop",
            "amb_aldenmere_approach_loop", "sfx_sanctuary_hum_loop",
            "sfx_corruption_pool_loop", "music_west_close_stem",
            "music_west_sanctuary_stem", "music_west_explore_stem",
            "sfx_step_grass", "sfx_step_dirt", "sfx_step_stone",
            "sfx_step_marble", "sfx_step_wood", "sfx_step_ford",
            "sfx_dialogue_advance", "sfx_ui_skip", "sfx_ui_choice",
            "sfx_ui_confirm", "sfx_ui_cancel", "sfx_ui_tap",
            "sfx_interact_prompt", "sfx_interact_confirm",
            "sfx_unlock_card", "sfx_save_confirm",
        };

        /// <summary>Validate placements against the authored level:
        /// unique ids, inside bounds, sprite named, and (except
        /// overlays/interior/ambient) centre clear of blocking
        /// prop footprints so dressing never sits inside a wall.</summary>
        public static List<string> Validate(LevelDef level)
        {
            var errors = new List<string>();
            if (level == null)
            {
                errors.Add("level null");
                return errors;
            }
            var ids = new HashSet<string>();
            for (int i = 0; i < Placements.Length; i++)
            {
                CandidatePlacement p = Placements[i];
                if (!ids.Add(p.Id))
                    errors.Add("duplicate placement id " + p.Id);
                if (string.IsNullOrEmpty(p.Sprite))
                    errors.Add(p.Id + " has no sprite");
                if (!level.GroundBounds.Contains(new Vec2(p.X, p.Y)))
                    errors.Add(p.Id + " outside ground bounds");
                if (p.Overlay || p.Group != CandidateGroup.World)
                    continue;
                for (int j = 0; j < level.Props.Count; j++)
                {
                    PropDef prop = level.Props[j];
                    if (!prop.Blocking) continue;
                    Rect2 f = prop.Footprint;
                    if (p.X > f.X - 0.15f && p.X < f.MaxX + 0.15f
                        && p.Y > f.Y - 0.15f && p.Y < f.MaxY + 0.15f)
                        errors.Add(p.Id + " centre inside blocking "
                            + "prop " + prop.Id);
                }
            }
            return errors;
        }
    }
}
