using System.Collections.Generic;
using UnityEngine;

namespace Eclipsia.Gameplay
{
    /// <summary>
    /// PRODUCTION prop loader (HD shrine + ancient tree, env/UI/VFX). Mirrors
    /// PlaceholderArt's Resources pattern so GreyboxLevelBuilder can
    /// swap one prop kind at a time with a placeholder fallback.
    /// Sanctuary shrine HD (2026-12-26, Neonyne: detailed pixel
    /// look; v3 192x256 set retained as replaced set): 354x512
    /// concept-first HD sprite at PPU 128, foot pivot (0.5, 0.02),
    /// height above pivot ~497px = 3.88u (ShrineScale maps it to
    /// each prop's authored HeightUnits; main shrine 4.0u).
    /// Source of truth: Assets/Presentation/Production/
    /// SanctuaryShrine/sanctuary_shrine_hd.png; the Resources copy
    /// must stay byte-identical. Returns null if missing.
    /// State variants: Resources/Production/
    /// sanctuary_shrine_hd_{idle,resonance,secured}.png (same
    /// canvas/pivot/PPU as canonical, final-candidates); absent
    /// variant = canonical HD sprite. Never the replaced v3
    /// frames. Candle flicker is a scale/alpha pulse in
    /// ShrineStateView, not per-frame files.
    /// Footprint/collision unchanged (2.4x1.6u, SPEC E-04).
    /// </summary>
    public static class ProductionArt
    {
        public const float ShrineHeightAbovePivotUnits = 497f / 128f;

        private static Sprite _shrine;
        private static bool _shrineTried;

        public static Sprite SanctuaryShrine()
        {
            if (_shrineTried) return _shrine;
            _shrineTried = true;
            var tex = Resources.Load<Texture2D>(
                "Production/sanctuary_shrine_hd");
            if (tex == null)
            {
                Debug.LogError("[CANDIDATE] shrine HD MISSING - no placeholder fallback (Neonyne final-only scope)");
                return null;
            }
            tex.filterMode = FilterMode.Point;
            _shrine = Sprite.Create(tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.02f), 128f);
            return _shrine;
        }

        private static readonly Dictionary<string, Sprite> _shrineStates =
            new Dictionary<string, Sprite>();

        /// <summary>State variant: state in {idle,resonance,secured}
        /// (unknown = idle), frame 1..3 is the flicker phase only
        /// (ShrineStateView pulses scale/alpha; no per-frame files).
        /// Loads Production/sanctuary_shrine_hd_{state} if present,
        /// else the canonical HD sprite; the replaced v3 frames are
        /// never swapped back in during play. Variants must share the
        /// canonical canvas, foot pivot (0.5, 0.02) and PPU 128.</summary>
        public static Sprite SanctuaryShrine(string state, int frame)
        {
            if (state != "idle" && state != "resonance"
                && state != "secured") state = "idle";
            Sprite cached;
            if (_shrineStates.TryGetValue(state, out cached))
                return cached;
            Sprite sprite = null;
            var tex = Resources.Load<Texture2D>(
                "Production/sanctuary_shrine_hd_" + state);
            if (tex != null)
            {
                tex.filterMode = FilterMode.Point;
                sprite = Sprite.Create(tex,
                    new Rect(0, 0, tex.width, tex.height),
                    new Vector2(0.5f, 0.02f), 128f);
            }
            else sprite = SanctuaryShrine(); // canonical fallback
            _shrineStates[state] = sprite;
            return sprite;
        }

        /// <summary>Uniform scale so the shrine's authored height
        /// matches the prop's HeightUnits (main/banner shrines:
        /// 4.0/3.88 = 1.03; smaller shrines scale down).
        /// Footprint/collision are authored data, unchanged.</summary>
        public static Vector3 ShrineScale(float heightUnits)
        {
            float s = heightUnits / ShrineHeightAbovePivotUnits;
            return new Vector3(s, s, 1f);
        }

        // ---- Ancient tree HD (2026-12-26, Neonyne: "Put the tree
        // too"; detailed pixel look, concept-first extraction) ----
        // 430x512 at PPU 128, foot pivot (0.5, 0.02), content top
        // ~506px from bottom => height above pivot ~496px = 3.88u
        // (TreeScale maps it to each prop's authored HeightUnits;
        // living trees are authored 3.0u => scale ~0.77, canopy
        // ~2.6u wide, matching the replaced prop_tree read).
        // Source of truth: Assets/Presentation/Production/
        // Environment/ancient_tree_hd.png; the Resources copy must
        // stay byte-identical. Living trees only: prop_tree_dead
        // (graves/corruption) keeps its own sprite. The replaced
        // 128x192 prop_tree set is retained as replaced set.
        // Footprint/collision unchanged (0.8x0.8u authored).
        public const float TreeHeightAbovePivotUnits = 498f / 128f;

        private static Sprite _tree;
        private static bool _treeTried;

        public static Sprite AncientTree()
        {
            if (_treeTried) return _tree;
            _treeTried = true;
            var tex = Resources.Load<Texture2D>(
                "Production/ancient_tree_hd");
            if (tex == null)
            {
                Debug.LogError("[CANDIDATE] ancient tree HD MISSING - no placeholder fallback (Neonyne final-only scope)");
                return null;
            }
            tex.filterMode = FilterMode.Point;
            _tree = Sprite.Create(tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.02f), 128f);
            return _tree;
        }

        /// <summary>Uniform scale so the tree's authored height
        /// matches the prop's HeightUnits (3.0/3.88 = 0.77).
        /// Footprint/collision are authored data, unchanged.</summary>
        public static Vector3 TreeScale(float heightUnits)
        {
            float s = heightUnits / TreeHeightAbovePivotUnits;
            return new Vector3(s, s, 1f);
        }

        // ---- Ch1 HD PASS props (2026-12-26, independent QC
        // your_files/ch1-hd-team/QC-REPORT.md: 8/13 props PASS;
        // FAIL tiles/VFX/props NOT integrated here) ----
        // HD SCALE STANDARD (locked, supersedes PPU48 for HD props):
        // HD props import at PPU 128, point filter, no compression,
        // foot pivot (0.5, 0.02) exactly like shrine/tree above.
        // Elyra is 1.5u tall. Each prop declares ONE world height
        // (content height above the foot pivot, QC scale table);
        // HdPropScale = declared / (heightAbovePivotPx / 128), so
        // pixel density is uniform per prop and never per-instance.
        // Footprint/collision/sorting are authored data in
        // WestMapLevel/Gate1ALevel, shrunk centre-preserved to the
        // measured visual base (alpha content width at declared
        // height: house ~3.7u, wagon ~3.1u, stall ~2.7u, well
        // ~2.1u, bush ~1.1u wide at 1.15u tall) so Elyra no longer bumps
        // into air beside them. Elyra is 1.5u: bush 1.15u sits below
        // her, signpost 1.9u is a readable post, not a monument.
        //   key                          file                        px      heightAbovePivot  worldH  footprint/collision (authored)
        //   prop_wagon                   war_wagon_hd                488x512 496px=3.88u       3.2u    2.4x1.3 blocking/tall
        //   prop_white_crystal_cluster   white_crystal_cluster_hd    395x512 496px=3.88u       2.4u    0.8-1.2 sq landmark
        //   prop_white_crystal_secret    white_crystal_cluster_hd    (same file)               0.7u    0.4x0.4 secret glint
        //   prop_tree_dead               dead_tree_grave_hd          437x512 499px=3.90u       3.6u    0.8x0.8 (unchanged)
        //   prop_signpost                briarford_signpost_hd       214x448 435px=3.40u       1.9u    0.3x0.3 (unchanged)
        //   prop_stall_market            briarford_market_stall_hd   435x512 498px=3.89u       3.2u    2.2x1.2 blocking/tall, kind stall
        //   prop_bush                    briar_bush_hd               370x384 372px=2.91u       1.1u    0.9x0.6 blocking
        //   prop_well                    briarford_well_hd           377x512 498px=3.89u       2.8u    1.6x1.2 blocking/tall
        //   prop_house_briarford         briarford_house_hd          472x512 496px=3.88u       4.0u    3.0x1.7 blocking/tall
        // Reference heights already in game: shrine 4.0u main
        // (3.0-3.5 variants), living tree 3.0u authored.
        // Millow/Veywatch houses, single prop_grave, purple
        // corruption crystals and every FAIL asset keep their
        // existing sprites. Source of truth:
        // Assets/Presentation/Production/Environment/<file>.png;
        // Resources/Production copies must stay byte-identical.
        // Missing HD prop = loud error, no placeholder fallback.
        private sealed class HdPropSpec
        {
            public string File;
            public float HeightAbovePivotPx;
            public float WorldHeightUnits;
        }
        private static readonly Dictionary<string, HdPropSpec> HdProps =
            new Dictionary<string, HdPropSpec>
        {
            { "prop_wagon", new HdPropSpec { File = "war_wagon_hd",
                HeightAbovePivotPx = 496f, WorldHeightUnits = 3.2f } },
            { "prop_white_crystal_cluster", new HdPropSpec {
                File = "white_crystal_cluster_hd",
                HeightAbovePivotPx = 496f, WorldHeightUnits = 2.4f } },
            // Secret glint: same cluster file at its own declared
            // small height (one height per key, never per-instance
            // scaling); landmark clusters keep 2.4u above.
            { "prop_white_crystal_secret", new HdPropSpec {
                File = "white_crystal_cluster_hd",
                HeightAbovePivotPx = 496f, WorldHeightUnits = 0.7f } },
            { "prop_tree_dead", new HdPropSpec {
                File = "dead_tree_grave_hd",
                HeightAbovePivotPx = 499f, WorldHeightUnits = 3.6f } },
            { "prop_signpost", new HdPropSpec {
                File = "briarford_signpost_hd",
                HeightAbovePivotPx = 435f, WorldHeightUnits = 1.9f } },
            { "prop_stall_market", new HdPropSpec {
                File = "briarford_market_stall_hd",
                HeightAbovePivotPx = 498f, WorldHeightUnits = 3.2f } },
            { "prop_bush", new HdPropSpec { File = "briar_bush_hd",
                HeightAbovePivotPx = 266f, WorldHeightUnits = 1.15f } },
            { "prop_well", new HdPropSpec { File = "briarford_well_hd",
                HeightAbovePivotPx = 498f, WorldHeightUnits = 2.8f } },
            { "prop_house_briarford", new HdPropSpec {
                File = "briarford_house_hd",
                HeightAbovePivotPx = 496f, WorldHeightUnits = 4.0f } },
            // HD advance batch (QC-REPORT-V2 PASS candidates, integrated
            // 2026-12-26; candidate not final, verdict/device pending):
            // banner 502px/2.6u=193, column 502/3.0=167, gate 500/3.2=156
            // (coordinator scale-table height vs authored 2.6-3.0 gate
            // props; QC landmark suggestion was 4.0), rubble 312/1.4=223,
            // pool 376/1.9=198 ground decal (builder footprint-fits it).
            // All densities in 110-240 band, semi-alpha 0, palette
            // measured (banner/rubble bright-red muted to 0% >budget).
            { "prop_banner", new HdPropSpec { File = "navy_banner_hd",
                HeightAbovePivotPx = 502f, WorldHeightUnits = 2.6f } },
            { "prop_column", new HdPropSpec { File = "marble_column_hd",
                HeightAbovePivotPx = 502f, WorldHeightUnits = 3.0f } },
            { "prop_gate_marble", new HdPropSpec { File = "marble_gate_hd",
                HeightAbovePivotPx = 500f, WorldHeightUnits = 3.2f } },
            { "prop_rubble", new HdPropSpec {
                File = "battlefield_rubble_hd",
                HeightAbovePivotPx = 312f, WorldHeightUnits = 1.4f } },
            { "prop_corruption_pool", new HdPropSpec {
                File = "corruption_pool_hd",
                HeightAbovePivotPx = 376f, WorldHeightUnits = 1.9f } },
            // NO-PLACEHOLDERS pass (2026-12-26): remaining reachable
            // PPU48 rejected env replaced by HD candidates (candidate,
            // not final, verdict/device pending). Wall/fence _ne are
            // mirrored segments for NE-running runs.
            { "prop_grave", new HdPropSpec { File = "grave_hd",
                HeightAbovePivotPx = 223f, WorldHeightUnits = 1.15f } },
            { "prop_house_millow", new HdPropSpec {
                File = "millow_house_hd",
                HeightAbovePivotPx = 380f, WorldHeightUnits = 3.6f } },
            { "prop_house_veywatch", new HdPropSpec {
                File = "veywatch_house_hd",
                HeightAbovePivotPx = 458f, WorldHeightUnits = 4.3f } },
            { "prop_wall_marble", new HdPropSpec {
                File = "marble_wall_hd",
                HeightAbovePivotPx = 302f, WorldHeightUnits = 1.55f } },
            { "prop_wall_marble_ne", new HdPropSpec {
                File = "marble_wall_hd_ne",
                HeightAbovePivotPx = 302f, WorldHeightUnits = 1.55f } },
            { "prop_fence_wood", new HdPropSpec {
                File = "wood_fence_hd",
                HeightAbovePivotPx = 223f, WorldHeightUnits = 1.05f } },
            { "prop_fence_wood_ne", new HdPropSpec {
                File = "wood_fence_hd_ne",
                HeightAbovePivotPx = 223f, WorldHeightUnits = 1.05f } },
            // Modular-wall junction post, cropped from wood_fence_hd
            // centre post (same art family/palette).
            { "prop_fence_post", new HdPropSpec {
                File = "fence_post_hd",
                HeightAbovePivotPx = 171f, WorldHeightUnits = 1.05f } },
            // Wall/fence variation set (2026-12-26, Neonyne: walls
            // repeat too much): v2 clean, v3 mossy, v4 repaired/
            // broken, v5 weathered. Derived from the base segment
            // by Tools/make_wall_variants.py; candidate, not final.
            // Builder picks per segment, no adjacent repeats.
            { "prop_wall_marble_v2", new HdPropSpec {
                File = "Props/PROP_MarbleWallV2",
                HeightAbovePivotPx = 302f, WorldHeightUnits = 1.55f } },
            { "prop_wall_marble_ne_v2", new HdPropSpec {
                File = "Props/PROP_MarbleWallV2_NE",
                HeightAbovePivotPx = 302f, WorldHeightUnits = 1.55f } },
            { "prop_wall_marble_v3", new HdPropSpec {
                File = "Props/PROP_MarbleWallV3",
                HeightAbovePivotPx = 302f, WorldHeightUnits = 1.55f } },
            { "prop_wall_marble_ne_v3", new HdPropSpec {
                File = "Props/PROP_MarbleWallV3_NE",
                HeightAbovePivotPx = 302f, WorldHeightUnits = 1.55f } },
            { "prop_wall_marble_v4", new HdPropSpec {
                File = "Props/PROP_MarbleWallV4",
                HeightAbovePivotPx = 302f, WorldHeightUnits = 1.55f } },
            { "prop_wall_marble_ne_v4", new HdPropSpec {
                File = "Props/PROP_MarbleWallV4_NE",
                HeightAbovePivotPx = 302f, WorldHeightUnits = 1.55f } },
            { "prop_wall_marble_v5", new HdPropSpec {
                File = "Props/PROP_MarbleWallV5",
                HeightAbovePivotPx = 302f, WorldHeightUnits = 1.55f } },
            { "prop_wall_marble_ne_v5", new HdPropSpec {
                File = "Props/PROP_MarbleWallV5_NE",
                HeightAbovePivotPx = 302f, WorldHeightUnits = 1.55f } },
            { "prop_fence_wood_v2", new HdPropSpec {
                File = "Props/PROP_WoodFenceV2",
                HeightAbovePivotPx = 223f, WorldHeightUnits = 1.05f } },
            { "prop_fence_wood_ne_v2", new HdPropSpec {
                File = "Props/PROP_WoodFenceV2_NE",
                HeightAbovePivotPx = 223f, WorldHeightUnits = 1.05f } },
            { "prop_fence_wood_v3", new HdPropSpec {
                File = "Props/PROP_WoodFenceV3",
                HeightAbovePivotPx = 223f, WorldHeightUnits = 1.05f } },
            { "prop_fence_wood_ne_v3", new HdPropSpec {
                File = "Props/PROP_WoodFenceV3_NE",
                HeightAbovePivotPx = 223f, WorldHeightUnits = 1.05f } },
            { "prop_fence_wood_v4", new HdPropSpec {
                File = "Props/PROP_WoodFenceV4",
                HeightAbovePivotPx = 223f, WorldHeightUnits = 1.05f } },
            { "prop_fence_wood_ne_v4", new HdPropSpec {
                File = "Props/PROP_WoodFenceV4_NE",
                HeightAbovePivotPx = 223f, WorldHeightUnits = 1.05f } },
            { "prop_fence_wood_v5", new HdPropSpec {
                File = "Props/PROP_WoodFenceV5",
                HeightAbovePivotPx = 223f, WorldHeightUnits = 1.05f } },
            { "prop_fence_wood_ne_v5", new HdPropSpec {
                File = "Props/PROP_WoodFenceV5_NE",
                HeightAbovePivotPx = 223f, WorldHeightUnits = 1.05f } },
            { "prop_crystal_corruption", new HdPropSpec {
                File = "corruption_crystal_hd",
                HeightAbovePivotPx = 302f, WorldHeightUnits = 1.55f } },
            // Grass pass: HD tuft (256x256, foot pivot) for authored
            // tuft props; tile blades carry the field read meanwhile.
            { "prop_grass_tuft", new HdPropSpec {
                File = "grass_tuft_hd",
                HeightAbovePivotPx = 231f, WorldHeightUnits = 0.55f } },
        };
        private static readonly Dictionary<string, Sprite> _hdProps =
            new Dictionary<string, Sprite>();

        public static bool IsHdPropKey(string key)
        {
            return key != null && HdProps.ContainsKey(key);
        }

        /// <summary>Declared world height (units above foot pivot)
        /// for an HD prop key, 0 if not an HD key.</summary>
        public static float HdPropWorldHeight(string key)
        {
            HdPropSpec s;
            return key != null && HdProps.TryGetValue(key, out s)
                ? s.WorldHeightUnits : 0f;
        }

        /// <summary>Uniform scale mapping the HD sprite's height
        /// above pivot to its declared world height (scale table
        /// above). One scale per prop kind, never per instance.</summary>
        public static Vector3 HdPropScale(string key)
        {
            HdPropSpec s;
            if (key == null || !HdProps.TryGetValue(key, out s))
                return Vector3.one;
            float scale = s.WorldHeightUnits
                / (s.HeightAbovePivotPx / 128f);
            return new Vector3(scale, scale, 1f);
        }

        /// <summary>HD PASS prop sprite by key, PPU128, foot pivot
        /// (0.5, 0.02), point filter. Null if not an HD key or the
        /// file is missing (caller fails loudly, no fallback).</summary>
        public static Sprite HdProp(string key)
        {
            HdPropSpec s;
            if (key == null || !HdProps.TryGetValue(key, out s))
                return null;
            Sprite cached;
            if (_hdProps.TryGetValue(key, out cached)) return cached;
            var tex = Resources.Load<Texture2D>("Production/" + s.File);
            Sprite sprite = null;
            if (tex != null)
            {
                tex.filterMode = FilterMode.Point;
                sprite = Sprite.Create(tex,
                    new Rect(0, 0, tex.width, tex.height),
                    new Vector2(0.5f, 0.02f), 128f);
            }
            else Debug.LogError("[CANDIDATE] HD prop MISSING: " + s.File
                + " (" + key + ") - no placeholder fallback");
            _hdProps[key] = sprite;
            return sprite;
        }

        // ---- Chapter 1 candidate production environment (PPU48 set rejected by Neonyne; HD PPU128 props above supersede where integrated; strictly-final = 0) (E-01..E-14,
        // excl. E-04 shrine above / E-11 interior) ----
        // SCALE AUTHORITY (QC-ENVIRONMENT): authored size_px + pivot at
        // PPU 48 ARE the world size. Loaders create sprites at 48 PPU and
        // builders use scale 1 for these keys; PropScale and the JSON
        // legacy_scale_multiplier must NOT be applied on top. Pivot table
        // transcribed from ch1_environment_production.json entries.
        private static readonly Dictionary<string, Vector2> EnvPivots =
            new Dictionary<string, Vector2>
        {
            { "tile_stone", new Vector2(0.5f, 0.5f) },
            { "tile_stone_b", new Vector2(0.5f, 0.5f) },
            { "tile_dirt_path", new Vector2(0.5f, 0.5f) },
            { "tile_dirt_path_b", new Vector2(0.5f, 0.5f) },
            { "tile_crater", new Vector2(0.5f, 0.5f) },
            { "tile_grass", new Vector2(0.5f, 0.5f) },
            { "tile_grass_b", new Vector2(0.5f, 0.5f) },
            { "tile_grass_c", new Vector2(0.5f, 0.5f) },
            { "tile_grass_d", new Vector2(0.5f, 0.5f) },
            { "tile_grass_dirt_edge", new Vector2(0.5f, 0.5f) },
            { "tile_grass_road_edge", new Vector2(0.5f, 0.5f) },
            { "tile_grass_corruption_edge", new Vector2(0.5f, 0.5f) },
            { "tile_road", new Vector2(0.5f, 0.5f) },
            { "tile_sanctuary_floor", new Vector2(0.5f, 0.5f) },
            { "tile_sanctuary_floor_b", new Vector2(0.5f, 0.5f) },
            { "tile_village_plaza", new Vector2(0.5f, 0.5f) },
            { "tile_graves_ground", new Vector2(0.5f, 0.5f) },
            { "tile_corruption_ground", new Vector2(0.5f, 0.5f) },
            { "tile_field", new Vector2(0.5f, 0.5f) },
            { "prop_column", new Vector2(0.5f, 0.125f) },
            { "prop_column_broken", new Vector2(0.5f, 0.1875f) },
            { "prop_banner", new Vector2(0.5f, 0.087f) },
            { "prop_banner_torn", new Vector2(0.5f, 0.087f) },
            { "prop_wagon", new Vector2(0.5f, 0.1875f) },
            { "prop_tree", new Vector2(0.5f, 0.125f) },
            { "prop_tree_dead", new Vector2(0.5f, 0.125f) },
            { "prop_bush", new Vector2(0.5f, 0.1875f) },
            { "prop_grass_tuft", new Vector2(0.5f, 0.1875f) },
            { "prop_rubble", new Vector2(0.5f, 0.1875f) },
            { "prop_grave", new Vector2(0.5f, 0.1875f) },
            { "prop_house_briarford", new Vector2(0.5f, 0.2292f) },
            { "prop_house_millow", new Vector2(0.5f, 0.2292f) },
            { "prop_house_veywatch", new Vector2(0.5f, 0.2292f) },
            { "prop_signpost", new Vector2(0.5f, 0.1875f) },
            { "prop_fence_wood", new Vector2(0.5f, 0.1875f) },
            { "prop_fence_wood_ne", new Vector2(0.5f, 0.1875f) },
            { "prop_wall_marble", new Vector2(0.5f, 0.1875f) },
            { "prop_wall_marble_ne", new Vector2(0.5f, 0.1875f) },
            { "prop_gate_marble", new Vector2(0.5f, 0.1562f) },
            { "prop_stall_market", new Vector2(0.5f, 0.1719f) },
            { "prop_corruption_pool", new Vector2(0.5f, 0.1875f) },
            { "prop_white_crystal_cluster", new Vector2(0.5f, 0.1875f) },
            { "prop_crystal_corruption", new Vector2(0.5f, 0.1875f) },
            { "prop_stairs_terrace", new Vector2(0.5f, 0.1875f) },
            { "prop_terrace_edge", new Vector2(0.5f, 0.1875f) },
        };
        private static readonly Dictionary<string, Sprite> _env =
            new Dictionary<string, Sprite>();

        public static bool IsProductionEnvironmentKey(string key)
        {
            return key != null && EnvPivots.ContainsKey(key);
        }

        /// <summary>Candidate production env sprite by manifest id
        /// (tile_*/prop_* incl. _b and _ne variants), native PPU48,
        /// authored pivot. Null if not a production key / missing file
        /// (caller falls back to placeholder, never grey-by-accident).</summary>
        // HD tiles (maker-c-v2 PASS 15/18, PPU128, 256x128 = 2x1u,
        // same world size as 96x48@48; centre pivot). Keys without an
        // HD material (crater/graves) keep the PPU48 candidate tile.
        private static readonly Dictionary<string, string> HdTiles =
            new Dictionary<string, string>
        {
            { "tile_grass", "tile_hd_grass_a" },
            { "tile_grass_b", "tile_hd_grass_b" },
            { "tile_grass_c", "tile_hd_grass_c" },
            { "tile_grass_d", "tile_hd_grass_d" },
            { "tile_grass_dirt_edge", "tile_hd_transition_grass_dirt" },
            { "tile_grass_road_edge", "tile_hd_transition_grass_road" },
            { "tile_grass_corruption_edge",
                "tile_hd_transition_grass_corruption" },
            { "tile_field", "tile_hd_grass_field" },
            { "tile_stone", "tile_hd_stone_road_a" },
            { "tile_stone_b", "tile_hd_stone_road_b" },
            { "tile_road", "tile_hd_stone_road_b" },
            { "tile_village_plaza", "tile_hd_marble_plaza_b" },
            { "tile_sanctuary_floor", "tile_hd_marble_plaza_a" },
            { "tile_sanctuary_floor_b", "tile_hd_marble_plaza_b" },
            { "tile_dirt_path", "tile_hd_dirt_a" },
            { "tile_dirt_path_b", "tile_hd_dirt_b" },
            { "tile_corruption_ground", "tile_hd_corruption_a" },
            { "tile_crater", "tile_hd_crater" },
            { "tile_graves_ground", "tile_hd_graves" },
        };

        public static Sprite Environment(string key)
        {
            Vector2 pivot;
            if (key == null || !EnvPivots.TryGetValue(key, out pivot))
                return null;
            string hdTile;
            if (HdTiles.TryGetValue(key, out hdTile))
            {
                Sprite hdCached;
                if (_env.TryGetValue(key, out hdCached)) return hdCached;
                var hdTex = Resources.Load<Texture2D>(
                    "Production/" + hdTile);
                Sprite hdSprite = null;
                if (hdTex != null)
                {
                    hdTex.filterMode = FilterMode.Point;
                    hdSprite = Sprite.Create(hdTex,
                        new Rect(0, 0, hdTex.width, hdTex.height),
                        new Vector2(0.5f, 0.5f), 128f);
                }
                else Debug.LogError("[CANDIDATE] HD tile MISSING: "
                    + hdTile + " (" + key + ")");
                _env[key] = hdSprite;
                return hdSprite;
            }
            Sprite cached;
            if (_env.TryGetValue(key, out cached)) return cached;
            var tex = Resources.Load<Texture2D>(
                "Production/Environment/" + key);
            Sprite sprite = null;
            if (tex != null)
            {
                tex.filterMode = FilterMode.Point;
                sprite = Sprite.Create(tex,
                    new Rect(0, 0, tex.width, tex.height), pivot, 48f);
            }
            else Debug.LogError("[CANDIDATE] env MISSING: " + key + " - no placeholder fallback");
            _env[key] = sprite;
            return sprite;
        }

        // ---- VFX sheets sliced by ch1-vfx.json grid ----
        // VFX re-authored 2026-12-26 (dawnbrand/slash/heal/telegraph/boss
        // ground-plane, clipped, plum-outlined); candidate, re-QC pending.
        // structure wired so fixed sheets drop in unchanged.
        // Row 0 is the TOP row in the JSON/preview; Unity texture rects
        // are bottom-origin, so rect y = height-(row+1)*cellH.
        private sealed class SheetSpec
        {
            public string File; public int Cols, Rows, CellW, CellH;
            public Vector2 Pivot; public float Fps;
        }
        private static readonly Dictionary<string, SheetSpec> Sheets =
            new Dictionary<string, SheetSpec>
        {
            { "slash", new SheetSpec { File = "vfx_dual_blade_slash_sheet",
                Cols = 6, Rows = 4, CellW = 128, CellH = 128,
                Pivot = new Vector2(0.3f, 0.5f), Fps = 16f } },
            { "dawnbrand", new SheetSpec { File = "vfx_dawnbrand_arc_sheet",
                Cols = 8, Rows = 1, CellW = 160, CellH = 160,
                Pivot = new Vector2(0.3f, 0.5f), Fps = 14f } },
            { "telegraph", new SheetSpec { File = "vfx_enemy_telegraph_sheet",
                Cols = 4, Rows = 5, CellW = 96, CellH = 48,
                Pivot = new Vector2(0.5f, 0.5f), Fps = 8f } },
            { "boss_telegraph", new SheetSpec { File = "vfx_boss_sweep_slam_sheet",
                Cols = 8, Rows = 2, CellW = 192, CellH = 96,
                Pivot = new Vector2(0.5f, 0.46f), Fps = 10f } },
            { "hit_spark", new SheetSpec { File = "vfx_hit_spark_sheet",
                Cols = 5, Rows = 4, CellW = 64, CellH = 64,
                Pivot = new Vector2(0.5f, 0.5f), Fps = 18f } },
            { "heal", new SheetSpec { File = "vfx_sanctuary_heal_sheet",
                Cols = 8, Rows = 1, CellW = 96, CellH = 128,
                Pivot = new Vector2(0.5f, 0.19f), Fps = 10f } },
            { "unlock", new SheetSpec { File = "vfx_shrine_unlock_burst_sheet",
                Cols = 10, Rows = 1, CellW = 192, CellH = 192,
                Pivot = new Vector2(0.5f, 0.5f), Fps = 12f } },
        };
        private static readonly Dictionary<string, Sprite> _vfx =
            new Dictionary<string, Sprite>();

        public static int VfxFrames(string sheet)
        {
            SheetSpec s; return Sheets.TryGetValue(sheet, out s) ? s.Cols : 0;
        }
        public static float VfxFps(string sheet)
        {
            SheetSpec s; return Sheets.TryGetValue(sheet, out s) ? s.Fps : 12f;
        }

        /// <summary>One flipbook frame (row, col clamped), PPU48,
        /// JSON pivot. Telegraph rows: 0 circle,1 cone,2 lane,3 ring,
        /// 4 targeted; cols = fill 25/55/85/100%+lock. Slash rows =
        /// basic-chain hit 0..3. Null if sheet missing.</summary>
        public static Sprite VfxFrame(string sheet, int row, int col)
        {
            SheetSpec s;
            if (sheet == null || !Sheets.TryGetValue(sheet, out s))
                return null;
            row = row < 0 ? 0 : (row >= s.Rows ? s.Rows - 1 : row);
            col = col < 0 ? 0 : (col >= s.Cols ? s.Cols - 1 : col);
            string key = sheet + ":" + row + ":" + col;
            Sprite cached;
            if (_vfx.TryGetValue(key, out cached)) return cached;
            var tex = Resources.Load<Texture2D>("Production/VFX/" + s.File);
            Sprite sprite = null;
            if (tex != null)
            {
                tex.filterMode = FilterMode.Point;
                sprite = Sprite.Create(tex, new Rect(
                    col * s.CellW, tex.height - (row + 1) * s.CellH,
                    s.CellW, s.CellH), s.Pivot, 48f);
            }
            else Debug.LogError("[VFX-not-final] sheet MISSING: " + s.File + " - no placeholder fallback");
            _vfx[key] = sprite;
            return sprite;
        }

        /// <summary>Telegraph fill column for windup progress 0..1.
        /// The drawn shape is full-size from tick 0 (drawn == true
        /// radius); only the fill/lock column advances.</summary>
        public static int TelegraphColumn(float progress)
        {
            if (progress >= 0.97f) return 3;
            if (progress >= 0.70f) return 2;
            if (progress >= 0.40f) return 1;
            return 0;
        }

        // ---- HD characters (NO-PLACEHOLDERS pass 2026-12-26) ----
        // Cast/enemies/boss detailed-pixel candidates in Elyra v3
        // style family (dark plum outline, chunky clusters), PPU128,
        // foot pivot (0.5,0.02), one declared world height per key.
        // Frames: 0 idle, 1 idle-breath, 2 attack lean (enemies/boss).
        // Candidate, not final: single south-facing pose set, no
        // 8-direction sheets yet; missing file = loud error, NO
        // placeholder fallback.
        private sealed class CharSpec
        {
            public string File; public float AbovePx; public float WorldH;
        }
        private static readonly Dictionary<string, CharSpec> Characters =
            new Dictionary<string, CharSpec>
        {
            { "cast_nia", new CharSpec { File = "nia_hd", AbovePx = 262f, WorldH = 1.30f } },
            { "cast_maren", new CharSpec { File = "maren_hd", AbovePx = 302f, WorldH = 1.55f } },
            { "cast_alba", new CharSpec { File = "alba_hd", AbovePx = 292f, WorldH = 1.45f } },
            { "cast_vey", new CharSpec { File = "vey_hd", AbovePx = 302f, WorldH = 1.55f } },
            { "cast_tomas", new CharSpec { File = "tomas_hd", AbovePx = 302f, WorldH = 1.55f } },
            { "enemy_frontline", new CharSpec { File = "enemy_frontline_hd", AbovePx = 302f, WorldH = 1.55f } },
            { "enemy_rusher", new CharSpec { File = "enemy_rusher_hd", AbovePx = 292f, WorldH = 1.50f } },
            { "enemy_swarm", new CharSpec { File = "enemy_swarm_hd", AbovePx = 174f, WorldH = 0.85f } },
            { "enemy_shield", new CharSpec { File = "enemy_shield_hd", AbovePx = 321f, WorldH = 1.70f } },
            { "boss_remnant", new CharSpec { File = "boss_remnant_hd", AbovePx = 458f, WorldH = 3.10f } },
        };
        private static readonly Dictionary<string, Sprite> _chars =
            new Dictionary<string, Sprite>();
        public static bool IsCharacterKey(string key)
        {
            return key != null && Characters.ContainsKey(key);
        }
        public static Vector3 CharacterScale(string key)
        {
            CharSpec s;
            if (key == null || !Characters.TryGetValue(key, out s))
                return Vector3.one;
            float sc = s.WorldH / (s.AbovePx / 128f);
            return new Vector3(sc, sc, 1f);
        }
        public static Sprite Character(string key, int frame)
        {
            CharSpec s;
            if (key == null || !Characters.TryGetValue(key, out s))
                return null;
            string suffix = frame == 2 ? "_attack"
                : frame == 1 ? "_idle" : "";
            string cacheKey = key + suffix;
            Sprite cached;
            if (_chars.TryGetValue(cacheKey, out cached)) return cached;
            var tex = Resources.Load<Texture2D>(
                "Production/" + s.File + suffix);
            Sprite sprite = null;
            if (tex != null)
            {
                tex.filterMode = FilterMode.Point;
                sprite = Sprite.Create(tex,
                    new Rect(0, 0, tex.width, tex.height),
                    new Vector2(0.5f, 0.02f), 128f);
            }
            else Debug.LogError("[CANDIDATE] HD character MISSING: "
                + s.File + suffix + " - no placeholder fallback");
            _chars[cacheKey] = sprite;
            return sprite;
        }

        // ---- Crystal form weapons + depth layers + cliff texture ----
        private static readonly Dictionary<string, Sprite> _misc =
            new Dictionary<string, Sprite>();
        private static Sprite MiscSprite(string file, Vector2 pivot)
        {
            Sprite cached;
            if (_misc.TryGetValue(file, out cached)) return cached;
            var tex = Resources.Load<Texture2D>("Production/" + file);
            Sprite sprite = null;
            if (tex != null)
            {
                tex.filterMode = FilterMode.Point;
                sprite = Sprite.Create(tex,
                    new Rect(0, 0, tex.width, tex.height), pivot, 128f);
            }
            else Debug.LogError("[CANDIDATE] HD sprite MISSING: " + file
                + " - no placeholder fallback");
            _misc[file] = sprite;
            return sprite;
        }
        /// <summary>White-crystal form weapon (dual/sword/scythe).</summary>
        public static Sprite FormWeapon(string form)
        {
            string file = form == "sword" ? "form_sword_hd"
                : form == "scythe" ? "form_scythe_hd"
                : "form_dual_blades_hd";
            return MiscSprite(file, new Vector2(0.5f, 0.5f));
        }
        public static Sprite DepthSkyline()
        { return MiscSprite("depth_skyline_hd", new Vector2(0.5f, 0f)); }
        public static Sprite DepthForeground()
        { return MiscSprite("depth_foreground_hd", new Vector2(0.5f, 1f)); }
        private static Texture2D _cliffTex;
        public static Texture2D CliffTexture()
        {
            if (_cliffTex == null)
            {
                _cliffTex = Resources.Load<Texture2D>(
                    "Production/cliff_strata_hd");
                if (_cliffTex != null)
                {
                    _cliffTex.filterMode = FilterMode.Point;
                    _cliffTex.wrapMode = TextureWrapMode.Repeat;
                }
                else Debug.LogError("[CANDIDATE] cliff texture MISSING");
            }
            return _cliffTex;
        }

        // ---- UI textures (OnGUI DrawTexture; visuals only) ----
        private static readonly Dictionary<string, Texture2D> _ui =
            new Dictionary<string, Texture2D>();
        public static Texture2D UiTexture(string name)
        {
            Texture2D cached;
            if (name == null) return null;
            if (_ui.TryGetValue(name, out cached)) return cached;
            var tex = Resources.Load<Texture2D>("Production/UI/" + name);
            if (tex != null) tex.filterMode = FilterMode.Point;
            _ui[name] = tex;
            return tex;
        }
    }
}
