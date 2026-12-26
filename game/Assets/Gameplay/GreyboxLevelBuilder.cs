using System;
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Data;
using Eclipsia.Gameplay.Performance;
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
        // ---- Performance wiring (pooling + sliced cell build) ----
        // PoolHost is set by GreyboxBootstrap in play mode only.
        // Pooled sprite/mesh nodes replace new GameObject +
        // AddComponent for prop/shadow/diamond/cliff nodes in the
        // streaming cell path, and WestCellLoader returns them on
        // unload/cancel instead of Destroy-ing the whole subtree's
        // nodes. Edit-mode baking (Addressables cell scenes) and
        // the synchronous whole-level build never pool: baked
        // scenes must not serialize pooled-node components, and a
        // non-streaming build has no unload to return nodes at.
        private static PerformancePoolHost _poolHost;

        public static void SetPoolHost(PerformancePoolHost host)
        {
            _poolHost = host;
        }

        public static void ClearPoolHost(PerformancePoolHost host)
        {
            if (_poolHost == host) _poolHost = null;
        }

        private static bool PoolingActive(CellVisualBuildJob job)
        {
            return job != null && job.UsePools && _poolHost != null
                && Application.isPlaying;
        }

        private static SpriteRenderer CreateSpriteNode(
            Transform parent, string name, CellVisualBuildJob job)
        {
            if (PoolingActive(job))
            {
                PooledSpriteNode node = _poolHost.SpriteNodes.Get();
                job.TrackSpriteNode(node);
                node.transform.SetParent(parent, false);
                node.gameObject.name = name;
                node.gameObject.SetActive(true);
                return node.Renderer;
            }
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go.AddComponent<SpriteRenderer>();
        }

        private static MeshRenderer CreateMeshNode(
            Transform parent, string name, CellVisualBuildJob job,
            out MeshFilter filter)
        {
            if (PoolingActive(job))
            {
                PooledMeshNode node = _poolHost.MeshNodes.Get();
                job.TrackMeshNode(node);
                node.transform.SetParent(parent, false);
                node.gameObject.name = name;
                node.gameObject.SetActive(true);
                filter = node.Filter;
                return node.Renderer;
            }
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            filter = go.AddComponent<MeshFilter>();
            return go.AddComponent<MeshRenderer>();
        }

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

        /// <summary>
        /// Resumable cell-visual build (performance wiring): the
        /// same node-creation order as the synchronous build, cut
        /// into weighted steps so WestCellLoader can spread it over
        /// sim ticks under CellBuildScheduler's slice budget
        /// instead of building ~160 renderer nodes + the 1024-tile
        /// ground-merge loop in one Load command. Work units are
        /// weighted: 1 unit ~= 1 renderer node created, or ~8
        /// ground-tile merge iterations. A single step may exceed
        /// the slice budget (a long wall's segments); Step always
        /// executes at least one step, so progress is guaranteed
        /// and the overshoot is charged to that slice.
        /// Pooled nodes created by this job are tracked here and
        /// returned via ReturnPooledNodes on unload/cancel.
        /// </summary>
        public sealed class CellVisualBuildJob
        {
            private struct PlanStep
            {
                public int Work;
                public Action Run;
            }

            private readonly List<PlanStep> _steps = new List<PlanStep>();
            private readonly List<PooledSpriteNode> _spriteNodes =
                new List<PooledSpriteNode>();
            private readonly List<PooledMeshNode> _meshNodes =
                new List<PooledMeshNode>();
            private readonly List<Mesh> _ownedMeshes = new List<Mesh>();
            private int _next;

            internal CellVisualBuildJob(bool usePools) { UsePools = usePools; }

            public bool UsePools { get; private set; }
            public int TotalWork { get; private set; }
            public int WorkDone { get; private set; }
            public int StepsTotal { get { return _steps.Count; } }
            public int StepsDone { get { return _next; } }
            public bool Complete { get { return _next >= _steps.Count; } }
            public int PooledNodeCount
            {
                get { return _spriteNodes.Count + _meshNodes.Count; }
            }

            internal void AddStep(int work, Action run)
            {
                if (work < 1) work = 1;
                _steps.Add(new PlanStep { Work = work, Run = run });
                TotalWork += work;
            }

            internal void TrackSpriteNode(PooledSpriteNode node)
            {
                _spriteNodes.Add(node);
            }

            internal void TrackMeshNode(PooledMeshNode node)
            {
                _meshNodes.Add(node);
            }

            /// <summary>Uncached runtime mesh (cache-cap overflow):
            /// destroyed when the cell's nodes are returned, never
            /// leaked across rebuilds.</summary>
            internal void TrackOwnedMesh(Mesh mesh)
            {
                if (mesh != null) _ownedMeshes.Add(mesh);
            }

            /// <summary>Execute steps until the work budget is met
            /// (always at least one step). Returns work consumed,
            /// which may exceed the budget by one indivisible step.</summary>
            public int Step(int workBudget)
            {
                int consumed = 0;
                while (_next < _steps.Count
                       && (consumed == 0 || consumed < workBudget))
                {
                    PlanStep step = _steps[_next++];
                    step.Run();
                    consumed += step.Work;
                    WorkDone += step.Work;
                }
                return consumed;
            }

            public void RunToCompletion()
            {
                while (!Complete) Step(int.MaxValue);
            }

            /// <summary>Return every pooled node this job created to
            /// the pool host (reset + deactivate + reparent there).
            /// Call on cell unload/cancel BEFORE destroying the cell
            /// root, which then only holds merged-ground meshes
            /// (freed by their owner) and any unpooled nodes. If the
            /// host is gone (scene teardown) the nodes die with the
            /// root instead; releasing into a dead pool would throw.</summary>
            public int ReturnPooledNodes()
            {
                int returned = 0;
                PerformancePoolHost host = _poolHost;
                if (host != null)
                {
                    for (int i = 0; i < _spriteNodes.Count; i++)
                        if (_spriteNodes[i] != null
                            && host.SpriteNodes.Release(_spriteNodes[i]))
                            returned++;
                    for (int i = 0; i < _meshNodes.Count; i++)
                        if (_meshNodes[i] != null
                            && host.MeshNodes.Release(_meshNodes[i]))
                            returned++;
                }
                for (int i = 0; i < _ownedMeshes.Count; i++)
                    if (_ownedMeshes[i] != null)
                        UnityEngine.Object.Destroy(_ownedMeshes[i]);
                _ownedMeshes.Clear();
                _spriteNodes.Clear();
                _meshNodes.Clear();
                return returned;
            }
        }

        /// <summary>Plan a sliced cell-visual build. The caller
        /// (WestCellLoader) drives Step() under the scheduler slice
        /// and must not activate the root until Complete: a partial
        /// cell is never shown. usePools only for the streaming
        /// path in play mode (see SetPoolHost).</summary>
        public static CellVisualBuildJob BeginCellVisuals(
            LevelDef cellLevel, Transform parent, IList<ZoneDef> sourceZones,
            bool usePools)
        {
            var job = new CellVisualBuildJob(usePools);
            // Ground merge (renderer-budget fix): all ground + terrace-top
            // tiles collect into combined meshes, grouped by sheet texture,
            // sorting order and 32x32 world chunk (= one streaming cell),
            // instead of one SpriteRenderer per 1x1 tile (~10k active
            // renderers in a 3x3 ring vs the 2000 budget). A cell now
            // costs <=2 ground renderers; see Docs/PERFORMANCE-BUDGETS.md.
            var ground = new GroundMerger(parent);
            Rect2 b = cellLevel.GroundBounds;
            int groundRows = Math.Max(1, (int)Math.Ceiling(b.H));
            for (float gx = b.X; gx < b.MaxX; gx += 8f)
            {
                float x0 = gx, x1 = Math.Min(gx + 8f, b.MaxX);
                int tiles = (int)Math.Ceiling(x1 - x0) * groundRows;
                job.AddStep(Math.Max(1, tiles / 8),
                    delegate { BuildGroundColumns(cellLevel, ground, sourceZones, x0, x1); });
            }
            for (int i = 0; i < cellLevel.Terraces.Count; i++)
            {
                Terrace terrace = cellLevel.Terraces[i];
                job.AddStep(3, delegate { BuildTerraceHead(terrace, parent, job); });
                int terraceRows = Math.Max(1, (int)Math.Ceiling(terrace.Rect.H));
                for (float gx = terrace.Rect.X; gx < terrace.Rect.MaxX; gx += 8f)
                {
                    float x0 = gx, x1 = Math.Min(gx + 8f, terrace.Rect.MaxX);
                    int tiles = (int)Math.Ceiling(x1 - x0) * terraceRows;
                    job.AddStep(Math.Max(1, tiles / 8),
                        delegate { BuildTerraceTileColumns(terrace, ground, sourceZones, x0, x1); });
                }
            }
            job.AddStep(16, ground.Flush);
            for (int i = 0; i < cellLevel.Stairs.Count; i++)
            {
                Stair stair = cellLevel.Stairs[i];
                for (int step = 0; step < 5; step++)
                {
                    int stairStep = step;
                    job.AddStep(2,
                        delegate { BuildStairStep(stair, parent, job, stairStep); });
                }
            }
            for (int i = 0; i < cellLevel.Props.Count; i++)
            {
                PropDef prop = cellLevel.Props[i];
                job.AddStep(PropWorkEstimate(prop, sourceZones),
                    delegate { BuildProp(prop, parent, sourceZones, job); });
            }
            return job;
        }

        private static int PropWorkEstimate(PropDef prop, IList<ZoneDef> zones)
        {
            if (prop.Kind == "pool") return 2;
            if (prop.Kind == "wall")
            {
                string zoneId = PlaceholderVisualMap.ZoneIdAt(
                    zones, prop.Footprint.Center);
                Sprite sprite = PropSpriteFor(
                    PlaceholderVisualMap.PropKeyFor(prop, zoneId));
                if (sprite != null) return 2 + WallSegmentCount(prop);
            }
            return 5; // shadows + body/face/top worst case
        }

        private static void BuildVisuals(LevelDef level, Transform parent,
                                         IList<ZoneDef> zones)
        {
            // Synchronous path (editor bake, whole-level build):
            // identical plan/order to the sliced streaming build,
            // run to completion, never pooled.
            BeginCellVisuals(level, parent, zones, false).RunToCompletion();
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

        // One column band of ground tiles. Column chunking preserves
        // the synchronous build's exact tile insertion order into
        // the merger (gx outer, gy inner), so sliced and sync
        // builds produce identical merged meshes.
        private static void BuildGroundColumns(LevelDef level, GroundMerger ground,
                                               IList<ZoneDef> zones,
                                               float gxMin, float gxMax)
        {
            // PLACEHOLDER tiles by authored zone (not production): 1x1
            // ground diamond = 96x48 tile at 48 PPU, centre pivot,
            // unscaled. Falls back to grey diamonds if a sheet is missing.
            Rect2 b = level.GroundBounds;
            for (float gx = gxMin; gx < gxMax; gx += 1f)
            for (float gy = b.Y; gy < b.MaxY; gy += 1f)
            {
                string zoneId = PlaceholderVisualMap.ZoneIdAt(zones,
                    new Vec2(gx + 0.5f, gy + 0.5f));
                string tileKey = PlaceholderVisualMap.TileKeyFor(zoneId, gx, gy);
                // Candidate _b variants seeded by cell hash (deterministic
                // across streaming seams), ~1/3 of eligible tiles.
                int vhash = ((int)gx * 73856093) ^ ((int)gy * 19349663);
                if ((vhash & 3) == 0
                    && ProductionArt.IsProductionEnvironmentKey(tileKey + "_b"))
                    tileKey += "_b";
                Sprite sprite = TileSpriteFor(tileKey);
                if (sprite == null)
                {
                    // candidate-only scope: missing candidate tile fails loudly
                    // (magenta), never a placeholder/grey tile.
                    Debug.LogError("[CANDIDATE] tile missing: " + tileKey);
                    ground.AddDiamond(new Rect2(gx, gy, 1f, 1f), 0f,
                        new Color(1f, 0f, 1f), -1000);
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


        // Sprite lookup caches: TileSpriteFor runs per ground tile
        // (~1024/cell) and PlaceholderArt.Tile builds a string cache
        // key per call; caching by visual key removes that per-tile
        // allocation + dictionary work after the first cell. Null
        // (missing sheet) is cached too. Process-life, bounded by
        // the fixed visual-key set.
        private static readonly Dictionary<string, Sprite> TileSpriteCache =
            new Dictionary<string, Sprite>();
        private static readonly Dictionary<string, Sprite> PropSpriteCache =
            new Dictionary<string, Sprite>();

        private static Sprite TileSpriteFor(string key)
        {
            Sprite sprite;
            if (key != null && TileSpriteCache.TryGetValue(key, out sprite))
                return sprite;
            sprite = TileSpriteForUncached(key);
            if (key != null) TileSpriteCache[key] = sprite;
            return sprite;
        }

        private static Sprite PropSpriteFor(string key)
        {
            Sprite sprite;
            if (key != null && PropSpriteCache.TryGetValue(key, out sprite))
                return sprite;
            sprite = PropSpriteForUncached(key);
            if (key != null) PropSpriteCache[key] = sprite;
            return sprite;
        }

        private static Sprite TileSpriteForUncached(string key)
        {
            // Candidate environment tiles (native PPU48, scale 1 in merger).
            // No placeholder fallback for final keys (Neonyne scope).
            if (ProductionArt.IsProductionEnvironmentKey(key))
                return ProductionArt.Environment(key);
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

        private static void BuildTerraceHead(Terrace t, Transform parent,
                                             CellVisualBuildJob job)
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
                    sw, se, t.Band, new Color(0.20f, 0.19f, 0.23f), order - 2, -1f, job);
                CliffFace(parent, "terrace_" + t.Id + "_cliff_sw_nw",
                    nw, sw, t.Band, new Color(0.27f, 0.26f, 0.30f), order - 2, -1f, job);
            }
            Diamond(parent, "terrace_" + t.Id, t.Rect, t.Band,
                    new Color(0.30f, 0.29f, 0.33f), order, job);
        }

        private static void BuildTerraceTileColumns(Terrace t, GroundMerger ground,
                                                    IList<ZoneDef> zones,
                                                    float gxMin, float gxMax)
        {
            int order = -900 + t.Band * 10;
            // PLACEHOLDER zone tiles on the terrace top at band height
            // (cliff faces above keep the height readable).
            for (float gx = gxMin; gx < gxMax; gx += 1f)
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

        private static void BuildStairStep(Stair s, Transform parent,
                                           CellVisualBuildJob job, int i)
        {
            int steps = 5;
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
                        new Color(v, v, v + 0.03f), order, job);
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
                        order - 1, rise, job);
                }
            }
        }

        private static void BuildProp(PropDef prop, Transform parent,
                                      IList<ZoneDef> zones,
                                      CellVisualBuildJob job)
        {
            Vec2 centre = prop.Footprint.Center;
            Vec2 frontCorner = new Vec2(prop.Footprint.X, prop.Footprint.Y); // min x+y = front
            int order = IsoMath.SortingOrder(frontCorner, prop.Band);

            if (prop.Kind == "pool")
            {
                // Candidate corruption pool at authored PPU48 size (scale 1)
                // over the true-footprint diamond (drawn == blocking
                // footprint read). Missing final = loud error, no
                // placeholder pool.
                Diamond(parent, prop.Id, prop.Footprint, prop.Band,
                        new Color(0.35f, 0.10f, 0.55f, 0.85f), order - 300, job);
                Sprite pool = ProductionArt.Environment("prop_corruption_pool");
                if (pool == null)
                    Debug.LogError("[CANDIDATE] prop_corruption_pool missing");
                else
                {
                    SpriteRenderer poolSr = CreateSpriteNode(
                        parent, prop.Id + "_final", job);
                    Vec2 pc = IsoMath.GroundToRender(centre, prop.Band);
                    poolSr.transform.position = new Vector3(pc.X, pc.Y, 0f);
                    poolSr.transform.localScale = Vector3.one;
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
                    new Color(0f, 0f, 0f, 0.20f), order - 2, job);
            Diamond(parent, prop.Id + "_shadow", prop.Footprint, prop.Band,
                    new Color(0f, 0f, 0f, 0.38f), order - 1, job);

            // PLACEHOLDER sprite by zone/kind/id (PlaceholderVisualMap);
            // grey volume only if the sheet/key is missing.
            string zoneId = PlaceholderVisualMap.ZoneIdAt(zones, centre);
            string key = PlaceholderVisualMap.PropKeyFor(prop, zoneId);
            // Candidate variants by deterministic id hash (battlefield wear):
            // torn banners / broken columns, stable across cell reloads.
            int idHash = 0;
            for (int i = 0; i < prop.Id.Length; i++)
                idHash = idHash * 31 + prop.Id[i];
            if (key == "prop_banner" && (idHash & 3) == 0)
                key = "prop_banner_torn";
            else if (key == "prop_column" && idHash % 3 == 0)
                key = "prop_column_broken";
            Sprite placeholder = PropSpriteFor(key);

            // Long walls/fences repeat their segment sprite along the
            // footprint's long axis, each segment foot-Y sorted at its
            // own ground point, so a 128u region edge or a village fence
            // reads as a built boundary with depth, not one stretched
            // card. Footprint/collision are authored and unchanged.
            if (placeholder != null && prop.Kind == "wall")
            {
                // Candidate _ne variant for Y-axis (NE-running) walls/fences:
                // authored variant, never a rotated/stretched bitmap.
                bool alongY = prop.Footprint.H > prop.Footprint.W;
                Sprite wallSprite = placeholder;
                if (alongY && ProductionArt.IsProductionEnvironmentKey(key + "_ne"))
                {
                    Sprite ne = PropSpriteFor(key + "_ne");
                    if (ne != null) wallSprite = ne;
                    else Debug.LogError("[CANDIDATE] wall _ne missing: " + key);
                }
                BuildWallSegments(prop, parent, wallSprite, job,
                    ProductionArt.IsProductionEnvironmentKey(
                        alongY ? key + "_ne" : key));
                return;
            }

            SpriteRenderer sr = CreateSpriteNode(
                parent, prop.Id + "_placeholder", job);
            GameObject go = sr.gameObject;
            Vec2 footRender = IsoMath.GroundToRender(centre, prop.Band);
            go.transform.position = new Vector3(footRender.X, footRender.Y, 0f);
            sr.sortingOrder = order;

            if (placeholder != null)
            {
                sr.sprite = placeholder;
                sr.color = PropTint(prop);
                // SCALE AUTHORITY: Candidate env/shrine sprites are authored
                // at world size PPU48 -> scale 1. PropScale is retired
                // for final keys (kept only for out-of-scope character
                // placeholders: cast/boss/marker). Shrine variants keep
                // ShrineScale so smaller authored shrines (3.0-3.5u)
                // match their footprint heights.
                if (key == "prop_sanctuary_shrine")
                {
                    go.transform.localScale =
                        ProductionArt.SanctuaryShrine() != null
                            ? ProductionArt.ShrineScale(prop.HeightUnits)
                            : Vector3.one;
                    if (Application.isPlaying
                        && go.GetComponent<ShrineStateView>() == null)
                        go.AddComponent<ShrineStateView>();
                }
                else if (key == "prop_tree")
                {
                    // Ancient tree HD (430x512 @ PPU128): scale to
                    // authored HeightUnits like the shrine.
                    go.transform.localScale =
                        ProductionArt.AncientTree() != null
                            ? ProductionArt.TreeScale(prop.HeightUnits)
                            : Vector3.one;
                }
                else if (ProductionArt.IsHdPropKey(key))
                {
                    // Ch1 HD PASS props @ PPU128: one declared world
                    // height per kind (ProductionArt scale table,
                    // Elyra 1.5u). Footprint/collision/sorting are
                    // authored data, unchanged.
                    go.transform.localScale =
                        ProductionArt.HdPropScale(key);
                }
                else if (ProductionArt.IsProductionEnvironmentKey(key))
                    go.transform.localScale = Vector3.one;
                else
                    go.transform.localScale = PropScale(prop);
            }
            else if (ProductionArt.IsProductionEnvironmentKey(key)
                     || ProductionArt.IsHdPropKey(key)
                     || key == "prop_sanctuary_shrine")
            {
                // Candidate-only: missing candidate prop fails loudly (magenta
                // marker), never grey/placeholder volume.
                Debug.LogError("[CANDIDATE] prop missing: " + key
                    + " (" + prop.Id + ")");
                sr.sprite = UnitSprite;
                sr.color = new Color(1f, 0f, 1f);
                go.transform.localScale = new Vector3(0.5f, 1f, 1f);
            }
            else
            {
                // Grey volume (out-of-scope character placeholders only),
                // not a flat card: two front faces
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
                SpriteRenderer rightSr = CreateSpriteNode(
                    parent, prop.Id + "_face_r", job);
                rightSr.transform.position = new Vector3(
                    footRender.X + bodyWidth * 0.25f, footRender.Y, 0f);
                rightSr.transform.localScale =
                    new Vector3(bodyWidth * 0.5f, prop.HeightUnits, 1f);
                rightSr.sprite = UnitSprite;
                rightSr.color = baseColour * 0.62f;
                rightSr.sortingOrder = order;
                Diamond(parent, prop.Id + "_top", prop.Footprint,
                    prop.Band + prop.HeightUnits / ElyraMetrics.HeightBandLift,
                    baseColour * 1.25f, order + 1, job);
            }
        }


        /// <summary>Wall/fence segment repetition along the long axis.
        /// Segments overlap ~half a sprite width so the boundary is
        /// continuous; each sorts by its own foot point (front segments
        /// draw in front), matching the foot-Y rule for tall props.</summary>
        private static int WallSegmentCount(PropDef prop)
        {
            bool alongX = prop.Footprint.W >= prop.Footprint.H;
            float length = alongX ? prop.Footprint.W : prop.Footprint.H;
            // Candidate wall/fence segment is authored 96px = 2u wide at
            // PPU48, scale 1: one segment per 2u of footprint.
            float step = 2f;
            return Mathf.Max(1, Mathf.CeilToInt(length / step));
        }

        private static void BuildWallSegments(PropDef prop, Transform parent,
                                              Sprite sprite,
                                              CellVisualBuildJob job,
                                              bool finalSprite = true)
        {
            bool alongX = prop.Footprint.W >= prop.Footprint.H;
            float scale = finalSprite ? 1f
                : Mathf.Clamp(prop.HeightUnits / 2.667f, 0.5f, 1.6f);
            int count = WallSegmentCount(prop);
            for (int i = 0; i < count; i++)
            {
                float t = count == 1 ? 0.5f : (i + 0.5f) / count;
                Vec2 ground = alongX
                    ? new Vec2(prop.Footprint.X + prop.Footprint.W * t,
                               prop.Footprint.Center.Y)
                    : new Vec2(prop.Footprint.Center.X,
                               prop.Footprint.Y + prop.Footprint.H * t);
                SpriteRenderer sr = CreateSpriteNode(
                    parent, prop.Id + "_placeholder_seg" + i, job);
                Vec2 foot = IsoMath.GroundToRender(ground, prop.Band);
                sr.transform.position = new Vector3(foot.X, foot.Y, 0f);
                sr.transform.localScale = new Vector3(scale, scale, 1f);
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

        private static Sprite PropSpriteForUncached(string key)
        {
            // Candidate environment props first; no placeholder fallback
            // for final keys. Character keys (cast/boss/marker) stay
            // placeholder - out of scope, flagged non-final.
            // Living trees use the ancient tree HD sprite (dead
            // trees keep prop_tree_dead); no placeholder fallback.
            if (key == "prop_tree")
                return ProductionArt.AncientTree();
            // Ch1 HD PASS props shadow their PPU48 env sprites
            // (retained as replaced set); FAIL assets never enter
            // the HD table, so they keep existing sprites.
            if (ProductionArt.IsHdPropKey(key))
                return ProductionArt.HdProp(key);
            if (ProductionArt.IsProductionEnvironmentKey(key))
                return ProductionArt.Environment(key);
            switch (key)
            {
                case "prop_column": return PlaceholderArt.Environment(PlaceholderArt.PropColumn);
                case "prop_banner": return PlaceholderArt.Environment(PlaceholderArt.PropBanner);
                case "prop_tree": return PlaceholderArt.Environment(PlaceholderArt.PropTree);
                case "prop_rubble": return PlaceholderArt.Environment(PlaceholderArt.PropRubble);
                case "prop_grave": return PlaceholderArt.Environment(PlaceholderArt.PropGrave);
                case "prop_sanctuary_shrine":
                    // Candidate shrine HD (354x512 @ PPU128). No placeholder
                    // fallback (Neonyne final-only scope).
                    return ProductionArt.SanctuaryShrine();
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
                case "stall": return new Color(0.65f, 0.45f, 0.30f);
                case "tree": return new Color(0.30f, 0.52f, 0.28f);
                case "grave": return new Color(0.66f, 0.66f, 0.62f);
                case "signpost": return new Color(0.55f, 0.40f, 0.24f);
                default: return new Color(0.52f, 0.50f, 0.52f);         // wall grey
            }
        }

        // Cliff/riser meshes are cached by exact geometry+colour
        // (bounded): previously every face created a new Mesh that
        // Destroy(root) on cell unload never freed, so each cell
        // rebuild leaked its cliff meshes. Authored faces repeat
        // identically on every rebuild, so the cache hits; overflow
        // past the cap creates an owned mesh destroyed with the
        // cell (job tracking + owner component backstop).
        private const int MaxCachedMeshes = 512;
        private static readonly Dictionary<CliffKey, Mesh> CliffMeshes =
            new Dictionary<CliffKey, Mesh>();
        public static int CachedCliffMeshCount { get { return CliffMeshes.Count; } }
        public static int CachedDiamondMeshCount { get { return DiamondMeshes.Count; } }

        private struct CliffKey : IEquatable<CliffKey>
        {
            private readonly int _ax, _ay, _bx, _by, _band, _drop, _colour;
            public CliffKey(Vec2 a, Vec2 b, float band, float drop, Color colour)
            {
                _ax = Mathf.RoundToInt(a.X * 1000f);
                _ay = Mathf.RoundToInt(a.Y * 1000f);
                _bx = Mathf.RoundToInt(b.X * 1000f);
                _by = Mathf.RoundToInt(b.Y * 1000f);
                _band = Mathf.RoundToInt(band * 1000f);
                _drop = Mathf.RoundToInt(drop * 1000f);
                Color32 c = colour;
                _colour = (c.r << 24) | (c.g << 16) | (c.b << 8) | c.a;
            }
            public bool Equals(CliffKey o)
            {
                return _ax == o._ax && _ay == o._ay && _bx == o._bx
                    && _by == o._by && _band == o._band && _drop == o._drop
                    && _colour == o._colour;
            }
            public override bool Equals(object obj)
            {
                return obj is CliffKey && Equals((CliffKey)obj);
            }
            public override int GetHashCode()
            {
                unchecked
                {
                    int h = _ax;
                    h = h * 397 ^ _ay; h = h * 397 ^ _bx;
                    h = h * 397 ^ _by; h = h * 397 ^ _band;
                    h = h * 397 ^ _drop; h = h * 397 ^ _colour;
                    return h;
                }
            }
        }

        private static Mesh CliffMesh(Vec2 a, Vec2 b, float band, float drop,
                                      Color colour, string name,
                                      CellVisualBuildJob job, out bool cached)
        {
            var key = new CliffKey(a, b, band, drop, colour);
            Mesh mesh;
            if (CliffMeshes.TryGetValue(key, out mesh))
            {
                cached = true;
                return mesh;
            }
            cached = false;
            Vec2 topA = IsoMath.GroundToRender(a, band);
            Vec2 topB = IsoMath.GroundToRender(b, band);
            Vec2 botA = IsoMath.GroundToRender(a, band - drop);
            Vec2 botB = IsoMath.GroundToRender(b, band - drop);
            mesh = new Mesh { name = name };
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
            if (CliffMeshes.Count < MaxCachedMeshes)
            {
                CliffMeshes[key] = mesh;
                cached = true;
            }
            else if (job != null) job.TrackOwnedMesh(mesh);
            return mesh;
        }

        /// <summary>Vertical cliff/riser face: quad from ground edge
        /// a-b at height band down by dropBands (default: to ground).
        /// Render-space quad, vertex-coloured, sorted with its terrace.
        /// Mesh is shared from the bounded cliff cache (leak fix).</summary>
        private static void CliffFace(Transform parent, string name,
            Vec2 a, Vec2 b, float band, Color colour, int sortingOrder,
            float dropBands, CellVisualBuildJob job)
        {
            float drop = dropBands < 0f ? band : dropBands;
            MeshFilter filter;
            MeshRenderer renderer = CreateMeshNode(parent, name, job, out filter);
            bool cached;
            Mesh mesh = CliffMesh(a, b, band, drop, colour, name, job, out cached);
            filter.sharedMesh = mesh;
            if (Application.isPlaying && !cached)
                renderer.gameObject.AddComponent<MergedGroundMeshOwner>().Mesh = mesh;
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
                                    float height, Color colour, int sortingOrder,
                                    CellVisualBuildJob job)
        {
            MeshFilter filter;
            MeshRenderer renderer = CreateMeshNode(parent, name, job, out filter);
            Vec2 centre = IsoMath.GroundToRender(groundRect.Center, height);
            renderer.transform.position = new Vector3(centre.X, centre.Y, 0f);

            bool cached;
            Mesh mesh = DiamondMesh(groundRect.W, groundRect.H, colour, out cached);
            filter.sharedMesh = mesh;
            if (!cached)
            {
                if (job != null) job.TrackOwnedMesh(mesh);
                if (Application.isPlaying)
                    renderer.gameObject.AddComponent<MergedGroundMeshOwner>().Mesh = mesh;
            }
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

            // Struct group key: the old string key allocated once
            // per ground tile (~1024 allocations per cell build).
            private struct GroupKey : IEquatable<GroupKey>
            {
                public int TextureId;
                public int SortingOrder;
                public int ChunkX, ChunkY;
                public bool Equals(GroupKey o)
                {
                    return TextureId == o.TextureId
                        && SortingOrder == o.SortingOrder
                        && ChunkX == o.ChunkX && ChunkY == o.ChunkY;
                }
                public override bool Equals(object obj)
                {
                    return obj is GroupKey && Equals((GroupKey)obj);
                }
                public override int GetHashCode()
                {
                    unchecked
                    {
                        int h = TextureId;
                        h = h * 397 ^ SortingOrder;
                        h = h * 397 ^ ChunkX;
                        h = h * 397 ^ ChunkY;
                        return h;
                    }
                }
            }

            private readonly Transform _parent;
            private readonly Dictionary<GroupKey, Group> _groups =
                new Dictionary<GroupKey, Group>();
            private GroupKey _lastKey;
            private Group _lastGroup;

            public GroundMerger(Transform parent) { _parent = parent; }

            private Group GroupFor(Texture texture, int sortingOrder,
                                   float gx, float gy)
            {
                var key = new GroupKey
                {
                    TextureId = texture == null ? 0 : texture.GetInstanceID(),
                    SortingOrder = sortingOrder,
                    ChunkX = Mathf.FloorToInt(gx / ChunkTiles),
                    ChunkY = Mathf.FloorToInt(gy / ChunkTiles),
                };
                // Consecutive tiles usually share a group (same
                // sheet/sorting/chunk down a column).
                if (_lastGroup != null && key.Equals(_lastKey))
                    return _lastGroup;
                Group g;
                if (!_groups.TryGetValue(key, out g))
                {
                    g = new Group
                    {
                        Texture = texture, SortingOrder = sortingOrder,
                        ChunkX = key.ChunkX, ChunkY = key.ChunkY
                    };
                    _groups[key] = g;
                }
                _lastKey = key;
                _lastGroup = g;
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
                foreach (KeyValuePair<GroupKey, Group> pair in _groups)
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
                _lastGroup = null;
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

        private static Mesh DiamondMesh(float w, float h, Color colour, out bool cached)
        {
            // Colour is baked into vertices, so it is part of the cache key.
            Color32 c32 = colour;
            long key = ((long)Mathf.RoundToInt(w * 1000f) << 48)
                     | ((long)Mathf.RoundToInt(h * 1000f) << 32)
                     | (long)c32.r << 24 | (long)c32.g << 16
                     | (long)c32.b << 8 | c32.a;
            Mesh mesh;
            if (DiamondMeshes.TryGetValue(key, out mesh))
            {
                cached = true;
                return mesh;
            }
            cached = false;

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
            // Bounded cache (was unbounded, colour in the key):
            // overflow meshes are owned by the cell job / node and
            // destroyed on unload instead of accumulating forever.
            if (DiamondMeshes.Count < MaxCachedMeshes)
            {
                DiamondMeshes[key] = mesh;
                cached = true;
            }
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
