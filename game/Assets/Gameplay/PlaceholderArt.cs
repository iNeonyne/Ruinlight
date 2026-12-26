using System.Collections.Generic;
using UnityEngine;

namespace Eclipsia.Gameplay
{
    /// <summary>
    /// PLACEHOLDER art sheets (greybox/testing only, not production,
    /// not Final Assets). Slices Resources/Placeholder sheets at 48 PPU,
    /// point-filtered. Layouts:
    ///  environment 4x4 cells 96x128, order in environment_placeholder.json
    ///    (tiles centred in cell, props foot pivot (0.5, 0.0625))
    ///  west 4x4 cells 96x128, order in west_placeholder.json (same
    ///    pivots; houses/signpost/gate/wall/fence/marker/dead tree/stall/
    ///    purple corruption crystal + West zone tiles)
    ///  nia/maren 8 rows (S,SE,E,NE,N,NW,W,SW) x 6 cols, 96x128,
    ///    foot pivot (0.5, 0.125)
    ///  enemy 4 rows (FrontLine,Rusher,Swarm,Shield) x 16 cols
    ///    (S/E/N/W x idle0,idle1,attack0,attack1), 96x128, pivot (0.5,0.125)
    ///  boss 5 cols 192x256 (idle0,idle1,windup,strike,telegraph),
    ///    pivot (0.5, 0.125)
    /// Returns null if a sheet is missing so greybox quads remain fallback.
    /// </summary>
    public static class PlaceholderArt
    {
        private static readonly Dictionary<string, Sprite[,]> Cache =
            new Dictionary<string, Sprite[,]>();

        private static Sprite[,] Sheet(string name, int cols, int rows,
            int cellW, int cellH, Vector2 pivot)
        {
            Sprite[,] frames;
            if (Cache.TryGetValue(name, out frames)) return frames;
            var tex = Resources.Load<Texture2D>("Placeholder/" + name);
            if (tex == null)
            {
                Debug.LogWarning("[Placeholder] sheet missing: " + name);
                Cache[name] = null;
                return null;
            }
            tex.filterMode = FilterMode.Point;
            frames = new Sprite[rows, cols];
            for (int row = 0; row < rows; row++)
            for (int col = 0; col < cols; col++)
                frames[row, col] = Sprite.Create(tex,
                    new Rect(col * cellW, tex.height - (row + 1) * cellH,
                        cellW, cellH),
                    pivot, 48f);
            Cache[name] = frames;
            return frames;
        }

        // Environment indices (environment_placeholder.json order).
        public const int TileStone = 0, TileGrass = 1, TileDirt = 2,
            TileSanctuary = 3, TileCrater = 4, PropColumn = 5,
            PropBanner = 6, PropWagon = 7, PropTree = 8, PropBush = 9,
            PropGrassTuft = 10, PropRubble = 11, PropGrave = 12,
            PropShrine = 13, PropPool = 14, PropWhiteCrystal = 15;

        public static Sprite Environment(int index)
        {
            Sprite[,] s = Sheet("environment_placeholder_sheet", 4, 4,
                96, 128, new Vector2(0.5f, 0.0625f));
            return s == null ? null : s[index / 4, index % 4];
        }

        // West indices (west_placeholder.json order).
        public const int WestHouseBriarford = 0, WestHouseMillow = 1,
            WestHouseVeywatch = 2, WestSignpost = 3, WestGate = 4,
            WestWall = 5, WestFence = 6, WestMarker = 7, WestTreeDead = 8,
            WestStall = 9, WestCrystalCorruption = 10, WestTileField = 11,
            WestTileCorruption = 12, WestTilePlaza = 13, WestTileGraves = 14,
            WestTileRoad = 15;

        public static Sprite West(int index)
        {
            Sprite[,] s = Sheet("west_placeholder_sheet", 4, 4,
                96, 128, new Vector2(0.5f, 0.0625f));
            return s == null ? null : s[index / 4, index % 4];
        }

        /// <summary>Tile variant: same cell, centre pivot for ground use.</summary>
        public static Sprite EnvironmentTile(int index)
        {
            return Tile("environment_placeholder_sheet", index);
        }

        /// <summary>West tile variant: centre pivot for ground use.</summary>
        public static Sprite WestTile(int index)
        {
            return Tile("west_placeholder_sheet", index);
        }

        private static Sprite Tile(string sheetName, int index)
        {
            string cacheKey = sheetName + "_tile";
            Sprite[,] s;
            Cache.TryGetValue(cacheKey, out s);
            // Same texture file as the prop sheet, centre-pivot slices.
            if (s == null)
            {
                var tex = Resources.Load<Texture2D>("Placeholder/" + sheetName);
                if (tex == null) { Cache[cacheKey] = null; return null; }
                tex.filterMode = FilterMode.Point;
                s = new Sprite[4, 4];
                for (int row = 0; row < 4; row++)
                for (int col = 0; col < 4; col++)
                    s[row, col] = Sprite.Create(tex,
                        new Rect(col * 96, tex.height - (row + 1) * 128, 96, 128),
                        new Vector2(0.5f, 0.5f), 48f);
                Cache[cacheKey] = s;
            }
            return s[index / 4, index % 4];
        }

        public static Sprite Cast(string who, int row, int col)
        {
            Sprite[,] s = Sheet(who + "_placeholder_sheet", 6, 8,
                96, 128, new Vector2(0.5f, 0.125f));
            return s == null ? null : s[row, col];
        }

        public static Sprite Enemy(int roleRow, int col)
        {
            Sprite[,] s = Sheet("enemy_placeholder_sheet", 16, 4,
                96, 128, new Vector2(0.5f, 0.125f));
            return s == null ? null : s[roleRow, col];
        }

        public static Sprite Boss(int frame)
        {
            Sprite[,] s = Sheet("boss_placeholder_sheet", 5, 1,
                192, 256, new Vector2(0.5f, 0.125f));
            return s == null ? null : s[0, frame];
        }
    }
}
