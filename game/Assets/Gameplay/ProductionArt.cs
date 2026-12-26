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
    /// No state/flicker frames yet for HD: every state returns the
    /// canonical HD sprite (never the replaced v3 frames).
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
                Debug.LogError("[FINAL] shrine HD MISSING - no placeholder fallback (Neonyne final-only scope)");
                return null;
            }
            tex.filterMode = FilterMode.Point;
            _shrine = Sprite.Create(tex,
                new Rect(0, 0, tex.width, tex.height),
                new Vector2(0.5f, 0.02f), 128f);
            return _shrine;
        }

        /// <summary>State/frame variant: state in
        /// {idle,resonance,secured}, frame 1..3. HD shrine has no
        /// state/flicker frames yet, so every state returns the
        /// canonical HD sprite; the replaced v3 frames are never
        /// swapped back in during play.</summary>
        public static Sprite SanctuaryShrine(string state, int frame)
        {
            return SanctuaryShrine();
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
        public const float TreeHeightAbovePivotUnits = 496f / 128f;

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
                Debug.LogError("[FINAL] ancient tree HD MISSING - no placeholder fallback (Neonyne final-only scope)");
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

        // ---- Chapter 1 FINAL production environment (E-01..E-14,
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

        /// <summary>FINAL production env sprite by manifest id
        /// (tile_*/prop_* incl. _b and _ne variants), native PPU48,
        /// authored pivot. Null if not a production key / missing file
        /// (caller falls back to placeholder, never grey-by-accident).</summary>
        public static Sprite Environment(string key)
        {
            Vector2 pivot;
            if (key == null || !EnvPivots.TryGetValue(key, out pivot))
                return null;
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
            else Debug.LogError("[FINAL] env MISSING: " + key + " - no placeholder fallback");
            _env[key] = sprite;
            return sprite;
        }

        // ---- VFX sheets sliced by ch1-vfx.json grid ----
        // NOT FINAL: VFX re-QC FAIL (all sets), fix agent running;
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
