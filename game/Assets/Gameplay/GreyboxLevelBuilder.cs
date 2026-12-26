using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Data;
using UnityEngine;

namespace Eclipsia.Gameplay
{
    /// <summary>
    /// Builds the greybox from authored data: PLACEHOLDER sprites by
    /// zone/kind (PlaceholderVisualMap, pure and self-tested) over the
    /// greybox depth rules - value hierarchy ground darkest -> props mid
    /// -> cast brightest, cliff faces, cast + contact shadows under
    /// props, foot-Y sorting on everything, foot-box collision unchanged
    /// (authored data owns it; visuals never move it). Grey volume is
    /// only the fallback if a placeholder sheet is missing. Nothing here
    /// is production art.
    /// Flat ground shapes (tiles, terraces, stairs, pools, shadows) are
    /// true isometric footprints: a sheared quad whose four vertices are
    /// the ground rect's corners through IsoMath.GroundToRender (2:1
    /// diamond/parallelogram), never an axis-aligned rectangle. Upright
    /// prop bodies stay vertical quads, as sprites will.
    /// </summary>
    public static class GreyboxLevelBuilder
    {
        private static Sprite _unitSprite;

        public static Sprite UnitSprite
        {
            get
            {
                if (_unitSprite == null)
                {
                    var tex = new Texture2D(1, 1, TextureFormat.RGBA32, false);
                    tex.SetPixel(0, 0, Color.white);
                    tex.Apply();
                    tex.filterMode = FilterMode.Point;
                    // 1x1 px at 1 PPU = 1x1 unit quad, pivot at foot centre-bottom.
                    _unitSprite = Sprite.Create(tex, new Rect(0, 0, 1, 1),
                        new Vector2(0.5f, 0f), 1f);
                }
                return _unitSprite;
            }
        }

        private static Sprite _diamondSprite;

        /// <summary>
        /// Generated 2:1 iso diamond (128x64, point-filtered, centre pivot,
        /// 128 PPU = 1.0 x 0.5 units). Scale uniformly by the desired
        /// diamond width; height follows at half. For actor shadows and
        /// telegraph footprints; authored ground rects use the exact
        /// sheared-quad mesh below so non-square footprints stay true.
        /// </summary>
        public static Sprite DiamondSprite
        {
            get
            {
                if (_diamondSprite == null)
                {
                    const int w = 128, h = 64;
                    var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
                    var pixels = new Color32[w * h];
                    for (int y = 0; y < h; y++)
                    for (int x = 0; x < w; x++)
                    {
                        float dx = Mathf.Abs(x + 0.5f - w * 0.5f) / (w * 0.5f);
                        float dy = Mathf.Abs(y + 0.5f - h * 0.5f) / (h * 0.5f);
                        pixels[y * w + x] = dx + dy <= 1f
                            ? new Color32(255, 255, 255, 255)
                            : new Color32(255, 255, 255, 0);
                    }
                    tex.SetPixels32(pixels);
                    tex.Apply();
                    tex.filterMode = FilterMode.Point;
                    _diamondSprite = Sprite.Create(tex, new Rect(0, 0, w, h),
                        new Vector2(0.5f, 0.5f), 128f);
                }
                return _diamondSprite;
            }
        }

        public sealed class BuiltLevel
        {
            public CollisionWorld Collision;
            public HeightField HeightField;
            public Rect2 RenderBounds;
        }

        public static BuiltLevel Build(LevelDef level, Transform parent)
        {
            var built = new BuiltLevel
            {
                Collision = new CollisionWorld(),
                HeightField = new HeightField()
            };
            BuildVisuals(level, parent, level.Zones);
            AddGlobalRules(level, built);
            return built;
        }

        /// <summary>Global collision + heightfield + render bounds for the
        /// whole level, NO visuals. Streaming integration: rules stay
        /// persistent across every cell seam while cell visuals stream
        /// in/out via BuildCellVisuals (WestCellLoader).</summary>
        public static BuiltLevel BuildGlobalRules(LevelDef level)
        {
            var built = new BuiltLevel
            {
                Collision = new CollisionWorld(),
                HeightField = new HeightField()
            };
            AddGlobalRules(level, built);
            return built;
        }

        private static void AddGlobalRules(LevelDef level, BuiltLevel built)
        {
            for (int i = 0; i < level.Terraces.Count; i++)
                built.HeightField.AddTerrace(level.Terraces[i]);
            for (int i = 0; i < level.Stairs.Count; i++)
                built.HeightField.AddStair(level.Stairs[i]);
            for (int i = 0; i < level.Props.Count; i++)
            {
                PropDef prop = level.Props[i];
                if (prop.Blocking)
                    built.Collision.Add(new Blocker(prop.Id, prop.Footprint, prop.Band, prop.Tall));
            }

            built.RenderBounds = RenderBoundsOf(level.GroundBounds);
        }

        /// <summary>
        /// Visuals only for one streaming cell sub-LevelDef (see
        /// CellPartition): ground tiles for the cell's clipped
        /// GroundBounds, plus its owned terraces, stairs and props.
        /// Deliberately builds NO collision and NO heightfield: those
        /// stay global/persistent, built once from the whole level via
        /// Build(), so activating/deactivating/unloading a cell visual
        /// can never open a collision hole at a seam. The caller owns
        /// the parent root's active state (WestCellLoader builds cells
        /// inactive and activates on the manager's command).
        ///
        /// Tile/prop placeholder choice is by authored zone/kind
        /// (PlaceholderVisualMap). Cells carry no zones of their own
        /// (CellPartition forbids copying global data), so the caller
        /// passes the SOURCE level's zones via the overload below;
        /// without them, tiles fall back to the wilds family. Ground
        /// tiles step 1 u from GroundBounds min, so cell bounds are
        /// assumed integer-aligned (true for Gate 1A and the 128x128
        /// West map) or neighbouring cells' tile grids would misalign
        /// at seams; tile keys hash world coords, so seams agree.
        /// </summary>
        public static void BuildCellVisuals(LevelDef cellLevel, Transform parent)
        {
            BuildVisuals(cellLevel, parent, null);
        }

        public static void BuildCellVisuals(LevelDef cellLevel, Transform parent,
                                            IList<ZoneDef> sourceZones)
        {
            BuildVisuals(cellLevel, parent, sourceZones);
        }

        private static void BuildVisuals(LevelDef level, Transform parent,
                                         IList<ZoneDef> zones)
        {
            // Ground merge (renderer-budget fix): all ground + terrace-top
            // tiles collect into combined meshes, grouped by sheet texture,
            // sorting order and 32x32 world chunk (= one streaming cell),
            // instead of one SpriteRenderer per 1x1 tile (~10k active
            // renderers in a 3x3 ring vs the 2000 budget). A cell now
            // costs <=2 ground renderers; see Docs/PERFORMANCE-BUDGETS.md.
            var ground = new GroundMerger(parent);
            BuildGround(level, ground, zones);
            for (int i = 0; i < level.Terraces.Count; i++)
                BuildTerrace(level.Terraces[i], parent, zones, ground);
            ground.Flush();
            for (int i = 0; i < level.Stairs.Count; i++)
                BuildStair(level.Stairs[i], parent);
            for (int i = 0; i < level.Props.Count; i++)
                BuildProp(level.Props[i], parent, zones);
        }

        public static Rect2 RenderBoundsOf(Rect2 ground)
        {
            Vec2[] corners =
            {
                IsoMath.GroundToRender(new Vec2(ground.X, ground.Y), 0f),
                IsoMath.GroundToRender(new Vec2(ground.MaxX, ground.Y), 0f),
                IsoMath.GroundToRender(new Vec2(ground.X, ground.MaxY), 2f),
                IsoMath.GroundToRender(new Vec2(ground.MaxX, ground.MaxY), 2f)
            };
            float minX = float.MaxValue, minY = float.MaxValue;
            float maxX = float.MinValue, maxY = float.MinValue;
            for (int i = 0; i < corners.Length; i++)
            {
                minX = Mathf.Min(minX, corners[i].X); maxX = Mathf.Max(maxX, corners[i].X);
                minY = Mathf.Min(minY, corners[i].Y); maxY = Mathf.Max(maxY, corners[i].Y);
            }
            return new Rect2(minX, minY, maxX - minX, maxY - minY);
        }

        private static void BuildGround(LevelDef level, GroundMerger ground,
                                        IList<ZoneDef> zones)
        {
            // PLACEHOLDER tiles by authored zone (not production): 1x1
            // ground diamond = 96x48 tile at 48 PPU, centre pivot,
            // unscaled. Falls back to grey diamonds if a sheet is missing.
            Rect2 b = level.GroundBounds;
            for (float gx = b.X; gx < b.MaxX; gx += 1f)
            for (float gy = b.Y; gy < b.MaxY; gy += 1f)
            {
                string zoneId = PlaceholderVisualMap.ZoneIdAt(zones,
                    new Vec2(gx + 0.5f, gy + 0.5f));
                Sprite sprite = TileSpriteFor(
                    PlaceholderVisualMap.TileKeyFor(zoneId, gx, gy));
                if (sprite == null)
                {
                    bool alt = ((int)(gx - b.X) + (int)(gy - b.Y)) % 2 == 0;
                    Color c = alt ? new Color(0.16f, 0.15f, 0.18f)
                                  : new Color(0.19f, 0.18f, 0.21f);
                    ground.AddDiamond(new Rect2(gx, gy, 1f, 1f), 0f, c, -1000);
                    continue;
                }
                Vec2 centre = IsoMath.GroundToRender(
                    new Vec2(gx + 0.5f, gy + 0.5f), 0f);
                // Depth: deterministic per-tile value variation so the
                // ground plane never reads as one flat sheet, times the
                // zone tint (corruption dark/purple, graves pale,
                // settlements warm). Hash of tile coords only - stable
                // across cells/reloads/seams.
                int hash = ((int)gx * 73856093) ^ ((int)gy * 19349663);
                float v = 0.88f + ((hash & 0xff) / 255f) * 0.16f;
                Color tint = ZoneTint(zoneId);
                ground.AddSprite(sprite, centre, gx, gy,
                    new Color(v * tint.r, v * tint.g, v * tint.b), -1000);
            }
        }

        /// <summary>Zone ground tint (placeholder signal colours, one
        /// meaning per hue: gold sanctuary, purple corruption, warm
        /// settlement, pale graves; colour never carries meaning alone -
        /// tile pattern and props back it up).</summary>
        private static Color ZoneTint(string zoneId)
        {
            switch (zoneId)
            {
                case "corruption_front": return new Color(0.82f, 0.72f, 1.05f);
                case "graves": return new Color(0.92f, 0.95f, 0.88f);
                case "briarford": return new Color(1.05f, 1.0f, 0.9f);
                case "millow": return new Color(1.02f, 1.03f, 0.88f);
                case "veywatch": return new Color(0.95f, 0.97f, 1.05f);
                case "sanctuary": return new Color(1.06f, 1.02f, 0.92f);
                case "aldenmere_approach": return new Color(0.98f, 0.96f, 1.02f);
                case "crater": return new Color(0.94f, 0.9f, 0.88f);
                default: return Color.white;
            }
        }

        private static Sprite TileSpriteFor(string key)
        {
            switch (key)
            {
                case "tile_stone": return PlaceholderArt.EnvironmentTile(PlaceholderArt.TileStone);
                case "tile_grass": return PlaceholderArt.EnvironmentTile(PlaceholderArt.TileGrass);
                case "tile_dirt_path": return PlaceholderArt.EnvironmentTile(PlaceholderArt.TileDirt);
                case "tile_sanctuary_floor": return PlaceholderArt.EnvironmentTile(PlaceholderArt.TileSanctuary);
                case "tile_crater": return PlaceholderArt.EnvironmentTile(PlaceholderArt.TileCrater);
                case "tile_field": return PlaceholderArt.WestTile(PlaceholderArt.WestTileField);
                case "tile_corruption_ground": return PlaceholderArt.WestTile(PlaceholderArt.WestTileCorruption);
                case "tile_village_plaza": return PlaceholderArt.WestTile(PlaceholderArt.WestTilePlaza);
                case "tile_graves_ground": return PlaceholderArt.WestTile(PlaceholderArt.WestTileGraves);
                case "tile_road": return PlaceholderArt.WestTile(PlaceholderArt.WestTileRoad);
                default: return null;
            }
        }

        private static void BuildTerrace(Terrace t, Transform parent,
                                         IList<ZoneDef> zones,
                                         GroundMerger ground)
        {
            int order = -900 + t.Band * 10;
            // Depth (not flat): extruded cliff faces on the two front
            // edges, darker than the top, left face lighter than right
            // (locked light above/front-left). Without these a terrace
            // is a floating diamond and height does not read.
            if (t.Band > 0)
            {
                Vec2 sw = new Vec2(t.Rect.X, t.Rect.Y);
                Vec2 se = new Vec2(t.Rect.MaxX, t.Rect.Y);
                Vec2 nw = new Vec2(t.Rect.X, t.Rect.MaxY);
                CliffFace(parent, "terrace_" + t.Id + "_cliff_sw_se",
                    sw, se, t.Band, new Color(0.20f, 0.19f, 0.23f), order - 2);
                CliffFace(parent, "terrace_" + t.Id + "_cliff_sw_nw",
                    nw, sw, t.Band, new Color(0.27f, 0.26f, 0.30f), order - 2);
            }
            Diamond(parent, "terrace_" + t.Id, t.Rect, t.Band,
                    new Color(0.30f, 0.29f, 0.33f), order);
            // PLACEHOLDER zone tiles on the terrace top at band height
            // (cliff faces above keep the height readable).
            for (float gx = t.Rect.X; gx < t.Rect.MaxX; gx += 1f)
            for (float gy = t.Rect.Y; gy < t.Rect.MaxY; gy += 1f)
            {
                string zoneId = PlaceholderVisualMap.ZoneIdAt(zones,
                    new Vec2(gx + 0.5f, gy + 0.5f));
                Sprite sprite = TileSpriteFor(
                    PlaceholderVisualMap.TileKeyFor(zoneId, gx, gy));
                if (sprite == null) continue;
                Vec2 centre = IsoMath.GroundToRender(
                    new Vec2(gx + 0.5f, gy + 0.5f), t.Band);
                ground.AddSprite(sprite, centre, gx, gy,
                    new Color(1.06f, 1.04f, 1.0f), order + 1); // raised = lighter
            }
        }

        private static void BuildStair(Stair s, Transform parent)
        {
            int steps = 5;
            for (int i = 0; i < steps; i++)
            {
                float t0 = i / (float)steps;
                float t1 = (i + 1) / (float)steps;
                Rect2 slice = s.AlongX
                    ? new Rect2(s.Rect.X + s.Rect.W * t0, s.Rect.Y, s.Rect.W * (t1 - t0), s.Rect.H)
                    : new Rect2(s.Rect.X, s.Rect.Y + s.Rect.H * t0, s.Rect.W, s.Rect.H * (t1 - t0));
                float height = s.FromBand + (s.ToBand - s.FromBand) * t0;
                int order = IsoMath.SortingOrder(slice.Center, height) - 400;
                float v = 0.34f + 0.05f * i;
                Diamond(parent, "stair_" + s.Id, slice, height,
                        new Color(v, v, v + 0.03f), order);
                // Riser: dark vertical face under the tread's front
                // edge so steps read as steps, not a ramp decal.
                float rise = Mathf.Abs(s.ToBand - s.FromBand) / steps;
                if (rise > 0.01f)
                {
                    Vec2 a = new Vec2(slice.X, slice.Y);
                    Vec2 b = s.AlongX
                        ? new Vec2(slice.X, slice.MaxY)
                        : new Vec2(slice.MaxX, slice.Y);
                    CliffFace(parent, "stair_" + s.Id + "_riser_" + i,
                        a, b, height, new Color(0.16f, 0.15f, 0.19f),
                        order - 1, rise);
                }
            }
        }

        private static void BuildProp(PropDef prop, Transform parent,
                                      IList<ZoneDef> zones)
        {
            Vec2 centre = prop.Footprint.Center;
            Vec2 frontCorner = new Vec2(prop.Footprint.X, prop.Footprint.Y); // min x+y = front
            int order = IsoMath.SortingOrder(frontCorner, prop.Band);

            if (prop.Kind == "pool")
            {
                // PLACEHOLDER corruption pool sprite over purple diamond.
                Diamond(parent, prop.Id, prop.Footprint, prop.Band,
                        new Color(0.35f, 0.10f, 0.55f, 0.85f), order - 300);
                Sprite pool = PlaceholderArt.Environment(PlaceholderArt.PropPool);
                if (pool != null)
                {
                    var poolGo = new GameObject(prop.Id + "_placeholder");
                    poolGo.transform.SetParent(parent, false);
                    Vec2 pc = IsoMath.GroundToRender(centre, prop.Band);
                    poolGo.transform.position = new Vector3(pc.X, pc.Y - 0.25f, 0f);
                    poolGo.transform.localScale = new Vector3(
                        Mathf.Max(0.8f, prop.Footprint.W * 0.8f), 0.55f, 1f);
                    var poolSr = poolGo.AddComponent<SpriteRenderer>();
                    poolSr.sprite = pool;
                    poolSr.sortingOrder = order - 299;
                }
                return;
            }

            // Directional cast shadow: footprint stretched away from
            // the locked front-left light (toward back-right on the
            // ground), length scales with prop height. Then the darker
            // contact shadow at the foot print. Two shadows = volume.
            float castLen = Mathf.Clamp(prop.HeightUnits * 0.35f, 0.15f, 1.2f);
            var castRect = new Rect2(
                prop.Footprint.X + castLen * 0.6f,
                prop.Footprint.Y + castLen * 0.6f,
                prop.Footprint.W + castLen * 0.5f,
                prop.Footprint.H + castLen * 0.5f);
            Diamond(parent, prop.Id + "_cast_shadow", castRect, prop.Band,
                    new Color(0f, 0f, 0f, 0.20f), order - 2);
            Diamond(parent, prop.Id + "_shadow", prop.Footprint, prop.Band,
                    new Color(0f, 0f, 0f, 0.38f), order - 1);

            // PLACEHOLDER sprite by zone/kind/id (PlaceholderVisualMap);
            // grey volume only if the sheet/key is missing.
            string zoneId = PlaceholderVisualMap.ZoneIdAt(zones, centre);
            string key = PlaceholderVisualMap.PropKeyFor(prop, zoneId);
            Sprite placeholder = PropSpriteFor(key);

            // Long walls/fences repeat their segment sprite along the
            // footprint's long axis, each segment foot-Y sorted at its
            // own ground point, so a 128u region edge or a village fence
            // reads as a built boundary with depth, not one stretched
            // card. Footprint/collision are authored and unchanged.
            if (placeholder != null && prop.Kind == "wall")
            {
                BuildWallSegments(prop, parent, placeholder);
                return;
            }

            var go = new GameObject(prop.Id + "_placeholder");
            go.transform.SetParent(parent, false);
            Vec2 footRender = IsoMath.GroundToRender(centre, prop.Band);
            go.transform.position = new Vector3(footRender.X, footRender.Y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = order;

            if (placeholder != null)
            {
                sr.sprite = placeholder;
                sr.color = PropTint(prop);
                go.transform.localScale = PropScale(prop);
            }
            else
            {
                // Grey volume, not a flat card: two front faces
                // (left lighter, right darker - locked front-left
                // light) meeting at a centre edge, plus a top cap
                // diamond at full height. Footprint/collision unchanged.
                float bodyWidth = Mathf.Max(0.35f,
                    (prop.Footprint.W + prop.Footprint.H) * 0.62f);
                Color baseColour = ColourFor(prop.Kind);
                go.transform.localScale =
                    new Vector3(bodyWidth * 0.5f, prop.HeightUnits, 1f);
                go.transform.position = new Vector3(
                    footRender.X - bodyWidth * 0.25f, footRender.Y, 0f);
                sr.sprite = UnitSprite;
                sr.color = baseColour;
                var rightGo = new GameObject(prop.Id + "_face_r");
                rightGo.transform.SetParent(parent, false);
                rightGo.transform.position = new Vector3(
                    footRender.X + bodyWidth * 0.25f, footRender.Y, 0f);
                rightGo.transform.localScale =
                    new Vector3(bodyWidth * 0.5f, prop.HeightUnits, 1f);
                var rightSr = rightGo.AddComponent<SpriteRenderer>();
                rightSr.sprite = UnitSprite;
                rightSr.color = baseColour * 0.62f;
                rightSr.sortingOrder = order;
                Diamond(parent, prop.Id + "_top", prop.Footprint,
                    prop.Band + prop.HeightUnits / ElyraMetrics.HeightBandLift,
                    baseColour * 1.25f, order + 1);
            }
        }


        /// <summary>Wall/fence segment repetition along the long axis.
        /// Segments overlap ~half a sprite width so the boundary is
        /// continuous; each sorts by its own foot point (front segments
        /// draw in front), matching the foot-Y rule for tall props.</summary>
        private static void BuildWallSegments(PropDef prop, Transform parent,
                                              Sprite sprite)
        {
            bool alongX = prop.Footprint.W >= prop.Footprint.H;
            float length = alongX ? prop.Footprint.W : prop.Footprint.H;
            float scale = Mathf.Clamp(prop.HeightUnits / 2.667f, 0.5f, 1.6f);
            // Sprite is 2u wide at scale 1; advance less than that in
            // ground units along the axis (render dx = ground step).
            float step = Mathf.Max(0.7f, 2f * scale * 0.55f);
            int count = Mathf.Max(1, Mathf.CeilToInt(length / step));
            for (int i = 0; i < count; i++)
            {
                float t = count == 1 ? 0.5f : (i + 0.5f) / count;
                Vec2 ground = alongX
                    ? new Vec2(prop.Footprint.X + prop.Footprint.W * t,
                               prop.Footprint.Center.Y)
                    : new Vec2(prop.Footprint.Center.X,
                               prop.Footprint.Y + prop.Footprint.H * t);
                var go = new GameObject(prop.Id + "_placeholder_seg" + i);
                go.transform.SetParent(parent, false);
                Vec2 foot = IsoMath.GroundToRender(ground, prop.Band);
                go.transform.position = new Vector3(foot.X, foot.Y, 0f);
                go.transform.localScale = new Vector3(scale, scale, 1f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.sortingOrder = IsoMath.SortingOrder(
                    new Vec2(ground.X - prop.Footprint.W * 0.5f / count,
                             ground.Y - prop.Footprint.H * 0.5f / count),
                    prop.Band);
            }
        }

        /// <summary>Placeholder sprite scale from authored height, with
        /// per-kind readability: houses/gates size from footprint length
        /// (their sprites are drawn wide), landmark columns stretch
        /// vertically toward their authored spire height without
        /// ballooning sideways, markers stay character-sized.</summary>
        private static Vector3 PropScale(PropDef prop)
        {
            float scale = Mathf.Clamp(prop.HeightUnits / 2.667f, 0.55f, 1.5f);
            switch (prop.Kind)
            {
                case "boss": return new Vector3(1.25f, 1.25f, 1f);
                case "marker":
                    float m = prop.Id.IndexOf("secret",
                        System.StringComparison.Ordinal) >= 0 ? 0.55f : 1f;
                    return new Vector3(m, m, 1f);
                case "house":
                    float house = Mathf.Clamp(
                        Mathf.Max(prop.Footprint.W, prop.Footprint.H) / 2.8f,
                        1.1f, 1.9f);
                    return new Vector3(house, house, 1f);
                case "gate":
                    float gate = Mathf.Clamp(
                        Mathf.Max(prop.Footprint.W, prop.Footprint.H) / 3.2f,
                        0.9f, 2.2f);
                    return new Vector3(gate, gate, 1f);
                case "column":
                    float tall = Mathf.Clamp(prop.HeightUnits / 2.667f,
                        0.55f, 2.4f);
                    return new Vector3(Mathf.Min(tall, 1.35f), tall, 1f);
                case "grave":
                    return new Vector3(0.6f, 0.6f, 1f);
                default:
                    return new Vector3(scale, scale, 1f);
            }
        }

        /// <summary>Marker identity tint only (generic villager sprite;
        /// Alba warm, Vey navy, Tomas green-brown). No character art is
        /// claimed for these stand-ins.</summary>
        private static Color PropTint(PropDef prop)
        {
            if (prop.Id == "marker_alba") return new Color(1.05f, 0.98f, 0.88f);
            if (prop.Id == "marker_vey") return new Color(0.82f, 0.88f, 1.1f);
            if (prop.Id == "marker_tomas") return new Color(0.92f, 1.02f, 0.85f);
            return Color.white;
        }

        private static Sprite PropSpriteFor(string key)
        {
            switch (key)
            {
                case "prop_column": return PlaceholderArt.Environment(PlaceholderArt.PropColumn);
                case "prop_banner": return PlaceholderArt.Environment(PlaceholderArt.PropBanner);
                case "prop_tree": return PlaceholderArt.Environment(PlaceholderArt.PropTree);
                case "prop_rubble": return PlaceholderArt.Environment(PlaceholderArt.PropRubble);
                case "prop_grave": return PlaceholderArt.Environment(PlaceholderArt.PropGrave);
                case "prop_sanctuary_shrine": return PlaceholderArt.Environment(PlaceholderArt.PropShrine);
                case "prop_corruption_pool": return PlaceholderArt.Environment(PlaceholderArt.PropPool);
                case "prop_white_crystal_cluster": return PlaceholderArt.Environment(PlaceholderArt.PropWhiteCrystal);
                case "prop_house_briarford": return PlaceholderArt.West(PlaceholderArt.WestHouseBriarford);
                case "prop_house_millow": return PlaceholderArt.West(PlaceholderArt.WestHouseMillow);
                case "prop_house_veywatch": return PlaceholderArt.West(PlaceholderArt.WestHouseVeywatch);
                case "prop_signpost": return PlaceholderArt.West(PlaceholderArt.WestSignpost);
                case "prop_gate_marble": return PlaceholderArt.West(PlaceholderArt.WestGate);
                case "prop_wall_marble": return PlaceholderArt.West(PlaceholderArt.WestWall);
                case "prop_fence_wood": return PlaceholderArt.West(PlaceholderArt.WestFence);
                case "prop_marker_villager": return PlaceholderArt.West(PlaceholderArt.WestMarker);
                case "prop_tree_dead": return PlaceholderArt.West(PlaceholderArt.WestTreeDead);
                case "prop_stall_market": return PlaceholderArt.West(PlaceholderArt.WestStall);
                case "prop_crystal_corruption": return PlaceholderArt.West(PlaceholderArt.WestCrystalCorruption);
                case "cast_nia": return PlaceholderArt.Cast("nia", 0, 0);
                case "cast_maren": return PlaceholderArt.Cast("maren", 0, 0);
                case "boss_remnant": return PlaceholderArt.Boss(0);
                default: return null;
            }
        }

        private static Color ColourFor(string kind)
        {
            switch (kind)
            {
                case "shrine": return new Color(0.85f, 0.64f, 0.25f);   // landmark gold
                case "gate": return new Color(0.95f, 0.45f, 0.20f);     // signal: go/interact
                case "boss": return new Color(0.45f, 0.12f, 0.60f);     // corruption
                case "crystal": return new Color(0.55f, 0.35f, 0.80f);
                case "banner": return new Color(0.15f, 0.20f, 0.45f);   // navy banner
                case "marker": return new Color(0.80f, 0.80f, 0.85f);
                case "column": return new Color(0.62f, 0.60f, 0.58f);
                case "rubble": return new Color(0.45f, 0.43f, 0.42f);
                case "house": return new Color(0.72f, 0.58f, 0.42f);
                case "tree": return new Color(0.30f, 0.52f, 0.28f);
                case "grave": return new Color(0.66f, 0.66f, 0.62f);
                case "signpost": return new Color(0.55f, 0.40f, 0.24f);
                default: return new Color(0.52f, 0.50f, 0.52f);         // wall grey
            }
        }

        /// <summary>Vertical cliff/riser face: quad from ground edge
        /// a-b at height band down by dropBands (default: to ground).
        /// Render-space quad, vertex-coloured, sorted with its terrace.</summary>
        private static void CliffFace(Transform parent, string name,
            Vec2 a, Vec2 b, float band, Color colour, int sortingOrder,
            float dropBands = -1f)
        {
            float drop = dropBands < 0f ? band : dropBands;
            Vec2 topA = IsoMath.GroundToRender(a, band);
            Vec2 topB = IsoMath.GroundToRender(b, band);
            Vec2 botA = IsoMath.GroundToRender(a, band - drop);
            Vec2 botB = IsoMath.GroundToRender(b, band - drop);
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var mesh = new Mesh { name = name };
            mesh.vertices = new[]
            {
                new Vector3(botA.X, botA.Y, 0f),
                new Vector3(botB.X, botB.Y, 0f),
                new Vector3(topB.X, topB.Y, 0f),
                new Vector3(topA.X, topA.Y, 0f),
            };
            mesh.colors = new[] { colour * 0.8f, colour * 0.8f, colour, colour };
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            mesh.RecalculateBounds();
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = DiamondMaterial;
            renderer.sortingOrder = sortingOrder;
            renderer.shadowCastingMode =
                UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        // Shared flat-colour material + per-size mesh cache for diamonds.
        // Vertex colours carry the grey value; one material for all tiles
        // keeps the greybox to a handful of draw setups.
        private static Material _diamondMaterial;
        private static readonly Dictionary<long, Mesh> DiamondMeshes =
            new Dictionary<long, Mesh>();

        private static Material DiamondMaterial
        {
            get
            {
                if (_diamondMaterial == null)
                {
                    Shader shader = Shader.Find("Sprites/Default");
                    _diamondMaterial = new Material(shader);
                    _diamondMaterial.color = Color.white;
                }
                return _diamondMaterial;
            }
        }

        /// <summary>
        /// Exact isometric footprint of a ground rect: a sheared quad whose
        /// vertices are the rect corners (SW, SE, NE, NW) mapped through
        /// IsoMath.GroundToRender. A square rect renders as the canonical
        /// 2:1 diamond; a long wall footprint renders as the true slanted
        /// parallelogram, so what blocks is what you see. Meshes are cached
        /// by rect size (vertices relative to the rect centre).
        /// </summary>
        private static void Diamond(Transform parent, string name, Rect2 groundRect,
                                    float height, Color colour, int sortingOrder)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Vec2 centre = IsoMath.GroundToRender(groundRect.Center, height);
            go.transform.position = new Vector3(centre.X, centre.Y, 0f);

            var filter = go.AddComponent<MeshFilter>();
            filter.sharedMesh = DiamondMesh(groundRect.W, groundRect.H, colour);
            var renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = DiamondMaterial;
            renderer.sortingOrder = sortingOrder;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }


        // ---- Ground merge (renderer budget) ----
        // One combined mesh per (sheet texture, sorting order, 32x32
        // world chunk). Tile quads keep exact sprite size/UV/vertex tint,
        // so the merged ground renders identically to per-tile sprites;
        // only the renderer count changes (1024 -> <=2 per cell).
        private sealed class GroundMerger
        {
            private const int ChunkTiles = 32; // = streaming cell size

            private sealed class Group
            {
                public Texture Texture; // null = grey fallback diamonds
                public int SortingOrder;
                public int ChunkX, ChunkY;
                public readonly List<Vector3> Vertices = new List<Vector3>();
                public readonly List<Vector2> Uvs = new List<Vector2>();
                public readonly List<Color> Colours = new List<Color>();
                public readonly List<int> Triangles = new List<int>();
            }

            private readonly Transform _parent;
            private readonly Dictionary<string, Group> _groups =
                new Dictionary<string, Group>();

            public GroundMerger(Transform parent) { _parent = parent; }

            private Group GroupFor(Texture texture, int sortingOrder,
                                   float gx, float gy)
            {
                int cx = Mathf.FloorToInt(gx / ChunkTiles);
                int cy = Mathf.FloorToInt(gy / ChunkTiles);
                string key = (texture == null ? 0 : texture.GetInstanceID())
                    + ":" + sortingOrder + ":" + cx + ":" + cy;
                Group g;
                if (!_groups.TryGetValue(key, out g))
                {
                    g = new Group
                    {
                        Texture = texture, SortingOrder = sortingOrder,
                        ChunkX = cx, ChunkY = cy
                    };
                    _groups[key] = g;
                }
                return g;
            }

            /// <summary>Sprite tile quad centred at render centre, exact
            /// sprite bounds (centre pivot) and sheet UVs.</summary>
            public void AddSprite(Sprite sprite, Vec2 centre,
                                  float gx, float gy, Color colour,
                                  int sortingOrder)
            {
                Group g = GroupFor(sprite.texture, sortingOrder, gx, gy);
                float hw = sprite.bounds.size.x * 0.5f;
                float hh = sprite.bounds.size.y * 0.5f;
                Rect r = sprite.textureRect;
                float tw = sprite.texture.width, th = sprite.texture.height;
                float u0 = r.x / tw, u1 = (r.x + r.width) / tw;
                float v0 = r.y / th, v1 = (r.y + r.height) / th;
                int b = g.Vertices.Count;
                g.Vertices.Add(new Vector3(centre.X - hw, centre.Y - hh, 0f));
                g.Vertices.Add(new Vector3(centre.X + hw, centre.Y - hh, 0f));
                g.Vertices.Add(new Vector3(centre.X + hw, centre.Y + hh, 0f));
                g.Vertices.Add(new Vector3(centre.X - hw, centre.Y + hh, 0f));
                g.Uvs.Add(new Vector2(u0, v0));
                g.Uvs.Add(new Vector2(u1, v0));
                g.Uvs.Add(new Vector2(u1, v1));
                g.Uvs.Add(new Vector2(u0, v1));
                for (int i = 0; i < 4; i++) g.Colours.Add(colour);
                g.Triangles.Add(b); g.Triangles.Add(b + 1); g.Triangles.Add(b + 2);
                g.Triangles.Add(b); g.Triangles.Add(b + 2); g.Triangles.Add(b + 3);
            }

            /// <summary>Grey fallback tile: exact iso diamond footprint,
            /// vertex-coloured, untextured (sheet missing).</summary>
            public void AddDiamond(Rect2 rect, float height, Color colour,
                                   int sortingOrder)
            {
                Group g = GroupFor(null, sortingOrder, rect.X, rect.Y);
                Vec2[] corners =
                {
                    IsoMath.GroundToRender(new Vec2(rect.X, rect.Y), height),
                    IsoMath.GroundToRender(new Vec2(rect.MaxX, rect.Y), height),
                    IsoMath.GroundToRender(new Vec2(rect.MaxX, rect.MaxY), height),
                    IsoMath.GroundToRender(new Vec2(rect.X, rect.MaxY), height),
                };
                int b = g.Vertices.Count;
                for (int i = 0; i < 4; i++)
                {
                    g.Vertices.Add(new Vector3(corners[i].X, corners[i].Y, 0f));
                    g.Uvs.Add(Vector2.zero);
                    g.Colours.Add(colour);
                }
                g.Triangles.Add(b); g.Triangles.Add(b + 1); g.Triangles.Add(b + 2);
                g.Triangles.Add(b); g.Triangles.Add(b + 2); g.Triangles.Add(b + 3);
            }

            public void Flush()
            {
                foreach (KeyValuePair<string, Group> pair in _groups)
                {
                    Group g = pair.Value;
                    if (g.Vertices.Count == 0) continue;
                    var go = new GameObject("ground_merged_chunk_"
                        + g.ChunkX + "_" + g.ChunkY + "_sort" + g.SortingOrder
                        + (g.Texture == null ? "_grey" : "_" + g.Texture.name));
                    go.transform.SetParent(_parent, false);
                    var mesh = new Mesh { name = go.name };
                    if (g.Vertices.Count > 65535)
                        mesh.indexFormat =
                            UnityEngine.Rendering.IndexFormat.UInt32;
                    mesh.SetVertices(g.Vertices);
                    mesh.SetUVs(0, g.Uvs);
                    mesh.SetColors(g.Colours);
                    mesh.SetTriangles(g.Triangles, 0);
                    mesh.RecalculateBounds();
                    go.AddComponent<MeshFilter>().sharedMesh = mesh;
                    var renderer = go.AddComponent<MeshRenderer>();
                    renderer.sharedMaterial = g.Texture == null
                        ? DiamondMaterial : GroundMaterial(g.Texture);
                    renderer.sortingOrder = g.SortingOrder;
                    renderer.shadowCastingMode =
                        UnityEngine.Rendering.ShadowCastingMode.Off;
                    renderer.receiveShadows = false;
                    // Runtime mesh ownership: cell unload Destroy(root)
                    // must free the mesh (not an asset). Edit-mode scene
                    // baking keeps the mesh for the saved scene instead.
                    if (Application.isPlaying)
                        go.AddComponent<MergedGroundMeshOwner>().Mesh = mesh;
                }
                _groups.Clear();
            }
        }

        private static readonly Dictionary<Texture, Material> GroundMaterials =
            new Dictionary<Texture, Material>();

        private static Material GroundMaterial(Texture texture)
        {
            Material m;
            if (GroundMaterials.TryGetValue(texture, out m)) return m;
            m = new Material(Shader.Find("Sprites/Default"))
            {
                mainTexture = texture, color = Color.white
            };
            GroundMaterials[texture] = m;
            return m;
        }

        private static Mesh DiamondMesh(float w, float h, Color colour)
        {
            // Colour is baked into vertices, so it is part of the cache key.
            Color32 c32 = colour;
            long key = ((long)Mathf.RoundToInt(w * 1000f) << 48)
                     | ((long)Mathf.RoundToInt(h * 1000f) << 32)
                     | (long)c32.r << 24 | (long)c32.g << 16
                     | (long)c32.b << 8 | c32.a;
            Mesh mesh;
            if (DiamondMeshes.TryGetValue(key, out mesh)) return mesh;

            // Corners relative to centre, through the one iso transform.
            Vec2 c = IsoMath.GroundToRender(new Vec2(w * 0.5f, h * 0.5f), 0f);
            Vec2[] corners =
            {
                IsoMath.GroundToRender(new Vec2(0f, 0f), 0f), // SW (front)
                IsoMath.GroundToRender(new Vec2(w, 0f), 0f),  // SE
                IsoMath.GroundToRender(new Vec2(w, h), 0f),   // NE (back)
                IsoMath.GroundToRender(new Vec2(0f, h), 0f),  // NW
            };
            var vertices = new Vector3[4];
            var colours = new Color[4];
            for (int i = 0; i < 4; i++)
            {
                vertices[i] = new Vector3(corners[i].X - c.X, corners[i].Y - c.Y, 0f);
                colours[i] = colour;
            }
            mesh = new Mesh { name = "iso_diamond_" + w + "x" + h };
            mesh.vertices = vertices;
            mesh.colors = colours;
            mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
            mesh.RecalculateBounds();
            DiamondMeshes[key] = mesh;
            return mesh;
        }
    }

    /// <summary>Owns a runtime merged-ground mesh; frees it when the
    /// streaming cell root is destroyed (meshes are not assets).</summary>
    public sealed class MergedGroundMeshOwner : MonoBehaviour
    {
        public Mesh Mesh;
        private void OnDestroy()
        {
            if (Mesh != null) Destroy(Mesh);
        }
    }
}
