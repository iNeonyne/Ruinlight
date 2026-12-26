using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Data;
using UnityEngine;

namespace Eclipsia.Gameplay
{
    /// <summary>
    /// Builds the greybox from authored data: grey primitives only, value
    /// hierarchy ground darkest -> props mid -> cast brightest, contact
    /// shadows under props, foot-Y sorting on everything. Assets are made to
    /// fit this proven layout later; nothing here is production art.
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
            BuildVisuals(level, parent);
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
        /// Placeholder caveats inherited from Build(): TileFor still
        /// hard-codes Gate 1A rects (sanctuary/battlefield/grass bands),
        /// so a bigger West map gets Gate-1A-flavoured tile choice until
        /// tile selection becomes authored data; and ground tiles step
        /// 1 u from GroundBounds min, so cell bounds are assumed
        /// integer-aligned (true for Gate 1A and the 128x128 West map)
        /// or neighbouring cells' tile grids would misalign at seams.
        /// </summary>
        public static void BuildCellVisuals(LevelDef cellLevel, Transform parent)
        {
            BuildVisuals(cellLevel, parent);
        }

        private static void BuildVisuals(LevelDef level, Transform parent)
        {
            BuildGround(level, parent);
            for (int i = 0; i < level.Terraces.Count; i++)
                BuildTerrace(level.Terraces[i], parent);
            for (int i = 0; i < level.Stairs.Count; i++)
                BuildStair(level.Stairs[i], parent);
            for (int i = 0; i < level.Props.Count; i++)
                BuildProp(level.Props[i], parent);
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

        private static void BuildGround(LevelDef level, Transform parent)
        {
            // PLACEHOLDER environment tiles (not production): 1x1 ground
            // diamond = 96x48 tile at 48 PPU, centre pivot, unscaled.
            // Falls back to grey diamonds if the sheet is missing.
            Rect2 b = level.GroundBounds;
            for (float gx = b.X; gx < b.MaxX; gx += 1f)
            for (float gy = b.Y; gy < b.MaxY; gy += 1f)
            {
                int tile = TileFor(gx, gy);
                Sprite sprite = PlaceholderArt.EnvironmentTile(tile);
                if (sprite == null)
                {
                    bool alt = ((int)(gx - b.X) + (int)(gy - b.Y)) % 2 == 0;
                    Color c = alt ? new Color(0.16f, 0.15f, 0.18f)
                                  : new Color(0.19f, 0.18f, 0.21f);
                    Diamond(parent, "ground", new Rect2(gx, gy, 1f, 1f), 0f, c, -1000);
                    continue;
                }
                var go = new GameObject("ground_tile_placeholder");
                go.transform.SetParent(parent, false);
                Vec2 centre = IsoMath.GroundToRender(
                    new Vec2(gx + 0.5f, gy + 0.5f), 0f);
                go.transform.position = new Vector3(centre.X, centre.Y, 0f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                // Depth: deterministic per-tile value variation so the
                // ground plane never reads as one flat sheet. Hash of
                // tile coords only - stable across cells/reloads.
                int hash = ((int)gx * 73856093) ^ ((int)gy * 19349663);
                float v = 0.88f + ((hash & 0xff) / 255f) * 0.16f;
                sr.color = new Color(v, v, v * 1.02f);
                sr.sortingOrder = -1000;
            }
        }

        private static int TileFor(float gx, float gy)
        {
            bool alt = ((int)Mathf.Floor(gx) + (int)Mathf.Floor(gy)) % 2 == 0;
            if (gx >= 10f && gx < 22f && gy >= 8f && gy < 18f)
                return alt ? PlaceholderArt.TileSanctuary : PlaceholderArt.TileStone;
            if (gx >= -8f && gx < 8f && gy >= -8f && gy < 6f)
                return ((int)gx * 7 + (int)gy * 13) % 11 == 0
                    ? PlaceholderArt.TileCrater
                    : (alt ? PlaceholderArt.TileDirt : PlaceholderArt.TileStone);
            if (gy >= 22f)
                return alt ? PlaceholderArt.TileGrass : PlaceholderArt.TileStone;
            return alt ? PlaceholderArt.TileGrass : PlaceholderArt.TileDirt;
        }

        private static void BuildTerrace(Terrace t, Transform parent)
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
            // PLACEHOLDER tiles on the terrace top at band height.
            for (float gx = t.Rect.X; gx < t.Rect.MaxX; gx += 1f)
            for (float gy = t.Rect.Y; gy < t.Rect.MaxY; gy += 1f)
            {
                Sprite sprite = PlaceholderArt.EnvironmentTile(TileFor(gx, gy));
                if (sprite == null) return;
                var go = new GameObject("terrace_tile_placeholder");
                go.transform.SetParent(parent, false);
                Vec2 centre = IsoMath.GroundToRender(
                    new Vec2(gx + 0.5f, gy + 0.5f), t.Band);
                go.transform.position = new Vector3(centre.X, centre.Y, 0f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = sprite;
                sr.color = new Color(1.06f, 1.04f, 1.0f); // raised = lighter
                sr.sortingOrder = order + 1;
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

        private static void BuildProp(PropDef prop, Transform parent)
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

            // Body: width from footprint diamond, height authored. Grey value
            // by kind; shrine/gate/boss get the reserved signal accents.
            var go = new GameObject(prop.Id);
            go.transform.SetParent(parent, false);
            Vec2 footRender = IsoMath.GroundToRender(centre, prop.Band);
            go.transform.position = new Vector3(footRender.X, footRender.Y, 0f);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sortingOrder = order;

            // PLACEHOLDER sprite by kind/id; grey quad fallback (walls/gate).
            Sprite placeholder = PlaceholderFor(prop);
            if (placeholder != null)
            {
                sr.sprite = placeholder;
                float scale = Mathf.Clamp(prop.HeightUnits / 2.667f, 0.55f, 1.5f);
                if (prop.Kind == "boss") scale = 1.25f;
                if (prop.Kind == "marker") scale = 1f;
                go.transform.localScale = new Vector3(scale, scale, 1f);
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


        private static Sprite PlaceholderFor(PropDef prop)
        {
            if (prop.Id == "marker_nia") return PlaceholderArt.Cast("nia", 0, 0);
            if (prop.Id == "marker_maren") return PlaceholderArt.Cast("maren", 0, 0);
            switch (prop.Kind)
            {
                case "column": return PlaceholderArt.Environment(PlaceholderArt.PropColumn);
                case "banner": return PlaceholderArt.Environment(PlaceholderArt.PropBanner);
                case "rubble": return PlaceholderArt.Environment(PlaceholderArt.PropRubble);
                case "shrine": return PlaceholderArt.Environment(PlaceholderArt.PropShrine);
                case "crystal": return PlaceholderArt.Environment(PlaceholderArt.PropWhiteCrystal);
                case "boss": return PlaceholderArt.Boss(0);
                default: return null; // wall/gate stay greybox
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
}
