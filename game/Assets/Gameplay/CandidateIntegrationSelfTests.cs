// Framework-free self-tests for the Ch1 candidate integrator
// table (placements vs authored West level, Alba staging state,
// zone audio/footstep mapping). Empty list = pass.
using System.Collections.Generic;
using Eclipsia.Data;

namespace Eclipsia.Gameplay
{
    public static class CandidateIntegrationSelfTests
    {
        public static List<string> RunAll()
        {
            var f = new List<string>();
            PlacementsValid(f);
            Coverage(f);
            Staging(f);
            AudioMapping(f);
            return f;
        }

        private static void Check(List<string> f, string name, bool ok)
        {
            if (!ok) f.Add(name);
        }

        private static void PlacementsValid(List<string> f)
        {
            List<string> errors =
                CandidateIntegration.Validate(WestMapLevel.Build());
            for (int i = 0; i < errors.Count; i++)
                f.Add("placement: " + errors[i]);
            Check(f, "placements >= 45",
                CandidateIntegration.Placements.Length >= 45);
        }

        private static void Coverage(List<string> f)
        {
            var sprites = new HashSet<string>();
            int world = 0, interior = 0, night = 0, ambient = 0;
            for (int i = 0;
                 i < CandidateIntegration.Placements.Length; i++)
            {
                CandidatePlacement p =
                    CandidateIntegration.Placements[i];
                sprites.Add(p.Sprite);
                if (p.NightSprite.Length > 0) sprites.Add(p.NightSprite);
                if (p.SwaySprite.Length > 0) sprites.Add(p.SwaySprite);
                switch (p.Group)
                {
                    case CandidateGroup.World: world++; break;
                    case CandidateGroup.Interior: interior++; break;
                    case CandidateGroup.NightOnly: night++; break;
                    case CandidateGroup.Ambient: ambient++; break;
                }
            }
            Check(f, "world placements >= 30", world >= 30);
            Check(f, "interior placements >= 8", interior >= 8);
            Check(f, "night placements >= 3", night >= 3);
            Check(f, "ambient emitters >= 6", ambient >= 6);
            Check(f, "distinct candidate sprites >= 40",
                sprites.Count >= 40);
            // The sets that were loadable-but-unused must be placed.
            string[] required =
            {
                "alba_table_hd", "alba_hearth_hd", "alba_bed_hd",
                "alba_register_desk_hd", "alba_door_open_hd",
                "alba_table_night_hd", "alba_house_night_hd",
                "night_light_pool_hd", "night_shrine_point_hd",
                "ambient_dust_hd", "ambient_leaves_hd",
                "ambient_steam_hd", "ambient_hearth_flame_hd",
                "ambient_splash_hd", "briarford_house_b_hd",
                "millow_mill_hd", "veywatch_tower_hd",
                "grave_variant_a_hd", "wake_heart_crystal_hd",
                "terrace_stairs_hd", "fence_gate_hd",
            };
            for (int i = 0; i < required.Length; i++)
                Check(f, "placed " + required[i],
                    sprites.Contains(required[i]));
            Check(f, "ui sprites wired >= 30",
                CandidateIntegration.UiSprites.Length >= 30);
            Check(f, "audio keys hooked >= 20",
                CandidateIntegration.AudioKeys.Length >= 20);
            Check(f, "interior rug centre",
                CandidateIntegration.InteriorTile(0, 0)
                    == "tile_hd_rug");
            Check(f, "interior floorboards edge",
                CandidateIntegration.InteriorTile(3, 2)
                    == "tile_hd_floorboards");
        }

        private static void Staging(List<string> f)
        {
            Check(f, "meal = day interior",
                CandidateIntegration.StageFor("first_meal", false)
                    == CandidateIntegration.AlbaStage.Meal);
            Check(f, "close = night",
                CandidateIntegration.StageFor("chapter1_close", false)
                    == CandidateIntegration.AlbaStage.Night);
            Check(f, "close seen = night rest",
                CandidateIntegration.StageFor(null, true)
                    == CandidateIntegration.AlbaStage.Night);
            Check(f, "other dialogue = hidden",
                CandidateIntegration.StageFor("game_start", false)
                    == CandidateIntegration.AlbaStage.Hidden);
            Check(f, "no dialogue = hidden",
                CandidateIntegration.StageFor(null, false)
                    == CandidateIntegration.AlbaStage.Hidden);
        }

        private static void AudioMapping(List<string> f)
        {
            var night = CandidateIntegration.AlbaStage.Night;
            var meal = CandidateIntegration.AlbaStage.Meal;
            var hidden = CandidateIntegration.AlbaStage.Hidden;
            Check(f, "briarford day ambience",
                CandidateIntegration.AmbienceFor("briarford", false)
                    == "amb_briarford_day_loop");
            Check(f, "briarford night ambience",
                CandidateIntegration.AmbienceFor("briarford", true)
                    == "amb_interior_night_loop");
            Check(f, "graves road ambience",
                CandidateIntegration.AmbienceFor("graves", false)
                    == "amb_road_ruins_loop");
            Check(f, "sanctuary hum",
                CandidateIntegration.AmbienceFor("sanctuary", false)
                    == "sfx_sanctuary_hum_loop");
            Check(f, "unknown zone keeps ambience",
                CandidateIntegration.AmbienceFor("nope", false) == "");
            Check(f, "night close stem",
                CandidateIntegration.MusicFor("briarford", night)
                    == "music_west_close_stem");
            Check(f, "meal sanctuary stem",
                CandidateIntegration.MusicFor("briarford", meal)
                    == "music_west_sanctuary_stem");
            Check(f, "explore stem",
                CandidateIntegration.MusicFor("banner_road", hidden)
                    == "music_west_explore_stem");
            Check(f, "interior footsteps wood",
                CandidateIntegration.StepSurfaceFor("briarford", meal)
                    == "wood");
            Check(f, "village footsteps stone",
                CandidateIntegration.StepSurfaceFor("millow", hidden)
                    == "stone");
            Check(f, "sanctuary footsteps marble",
                CandidateIntegration.StepSurfaceFor("sanctuary", hidden)
                    == "marble");
        }
    }
}
