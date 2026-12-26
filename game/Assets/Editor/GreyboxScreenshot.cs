using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Eclipsia.Core;
using Eclipsia.Data;
using Eclipsia.Gameplay;
using Eclipsia.Gameplay.Streaming;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Eclipsia.Editor
{
    /// <summary>
    /// Headless greybox screenshot proof (placeholder art, not production).
    /// Batchmode usage (needs a display/Xvfb, not -nographics):
    ///   Unity -batchmode -quit -projectPath . \
    ///     -executeMethod Eclipsia.Editor.GreyboxScreenshot.CaptureGate1A \
    ///     -screenshotPath /abs/path/greybox-gate1a.png
    /// Builds the world by invoking GreyboxBootstrap.Awake in edit mode
    /// (reflection, so the Editor assembly needs no Presentation reference),
    /// then renders Camera.main to a 2400x1080 RenderTexture (POCO landscape
    /// aspect) and writes a PNG. Exits non-zero on failure.
    /// </summary>
    public static class GreyboxScreenshot
    {
        private const string ScenePath = "Assets/Scenes/GreyboxGate1A.unity";
        private const int Width = 2400;
        private const int Height = 1080;

        public static void CaptureGate1A()
        {
            string outPath = ArgValue("-screenshotPath");
            if (string.IsNullOrEmpty(outPath))
                outPath = Path.Combine(Application.dataPath, "..", "Docs",
                    "greybox-gate1a-screenshot.png");
            outPath = Path.GetFullPath(outPath);

            try
            {
                EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

                MonoBehaviour bootstrap = null;
                MonoBehaviour[] behaviours =
                    UnityEngine.Object.FindObjectsByType<MonoBehaviour>(
                        FindObjectsSortMode.None);
                for (int i = 0; i < behaviours.Length; i++)
                {
                    if (behaviours[i].GetType().Name == "GreyboxBootstrap")
                        bootstrap = behaviours[i];
                }
                if (bootstrap == null)
                    throw new InvalidOperationException(
                        "GreyboxBootstrap not found in " + ScenePath);

                MethodInfo awake = bootstrap.GetType().GetMethod("Awake",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                if (awake == null)
                    throw new InvalidOperationException("GreyboxBootstrap.Awake missing");
                awake.Invoke(bootstrap, null);
                SettleStreamingForCapture();
                // Optional sanctuary framing (-screenshotFocus shrine):
                // camera on the first sanctuary shrine with Elyra
                // repositioned beside it, capture-only. Default
                // (progress job) keeps spawn framing + proof staging.
                if (ArgValue("-screenshotFocus") == "shrine")
                    FrameSanctuaryShrine();
                else if (ArgValue("-screenshotFocus") == "tree")
                    FrameAncientTree();
                else if (ArgValue("-screenshotFocus") == "hdprops")
                    FrameHdProps(new Vec2(41f, -33f),
                        new Vec2(68f, 5f));
                else if (ArgValue("-screenshotFocus") == "hdgraves")
                    FrameHdProps(new Vec2(6f, -37f),
                        new Vec2(39f, -14f));
                else if (ArgValue("-screenshotFocus") == "boss")
                    // Remnant clearing (band 2): Elyra at the stair
                    // crest south of the boss, arena/pillars framed.
                    // Level walk-test proof (sorting band + arena read).
                    FrameHdProps(new Vec2(0f, 24.5f),
                        new Vec2(-28f, 15.7f));
                else if (ArgValue("-screenshotFocus") == "cast")
                    // Sanctuary: Elyra beside Nia/Maren HD cast.
                    FrameHdProps(new Vec2(13f, 9f),
                        new Vec2(5f, 14.5f));
                else if (ArgValue("-screenshotFocus") == "enemies")
                    // Crater/approach enemy pack HD views.
                    FrameHdProps(new Vec2(7f, 0f),
                        new Vec2(7f, 5f));
                else if (ArgValue("-screenshotFocus") == "housefront")
                    // Elyra against house_briar_a SE front face:
                    // centre-sort proof (she must draw IN FRONT of
                    // the HD house, not behind it).
                    FrameHdProps(new Vec2(36.25f, -34.7f),
                        new Vec2(69.75f, 2.8f));
                else
                    StageFinalAssetProof();

                // Depth layers re-anchor to the framed camera
                // (edit-mode capture never runs LateUpdate).
                MonoBehaviour[] all =
                    UnityEngine.Object.FindObjectsByType<MonoBehaviour>(
                        FindObjectsSortMode.None);
                for (int i = 0; i < all.Length; i++)
                {
                    if (all[i].GetType().Name != "DepthLayers") continue;
                    MethodInfo snap = all[i].GetType().GetMethod(
                        "SnapToCamera");
                    if (snap != null) snap.Invoke(all[i], null);
                }

                Camera cam = Camera.main;
                if (cam == null)
                    throw new InvalidOperationException("Camera.main missing after bootstrap");

                var rt = new RenderTexture(Width, Height, 24, RenderTextureFormat.ARGB32);
                cam.aspect = (float)Width / Height;
                cam.targetTexture = rt;
                cam.Render();

                RenderTexture.active = rt;
                var tex = new Texture2D(Width, Height, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, Width, Height), 0, 0);
                tex.Apply();
                RenderTexture.active = null;
                cam.targetTexture = null;

                Directory.CreateDirectory(Path.GetDirectoryName(outPath));
                File.WriteAllBytes(outPath, tex.EncodeToPNG());
                Renderer[] renderers =
                    UnityEngine.Object.FindObjectsByType<Renderer>(
                        FindObjectsSortMode.None);
                int active = 0, mergedGround = 0;
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (!renderers[i].gameObject.activeInHierarchy) continue;
                    active++;
                    if (renderers[i].gameObject.name.StartsWith(
                            "ground_merged_chunk_")) mergedGround++;
                }
                Debug.Log("[Gate1A] Active renderers: " + active
                          + " (merged ground chunks: " + mergedGround
                          + ", budget 2000)");
                Debug.Log("[Gate1A] Screenshot written: " + outPath
                          + " (" + Width + "x" + Height + ", greybox, FINAL env/shrine/UI/audio, VFX not final)");
                EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogError("[Gate1A] Screenshot FAILED: " + e);
                EditorApplication.Exit(1);
            }
        }

        /// <summary>
        /// Edit-mode capture never runs Update, so streaming cells
        /// would stay unloaded and the shot would be an empty frame.
        /// Swap in the synchronous fallback cell loader (same cell
        /// visuals the Addressables loader falls back to; async
        /// catalog/scene loads cannot complete without a player
        /// loop) and tick residency at 60 Hz sim time until the
        /// current cell is ready, so the PNG shows the real world
        /// as built by the bootstrap. Capture-only: no save, no
        /// gameplay state is touched.
        /// </summary>
        private static void SettleStreamingForCapture()
        {
            StreamingDirector director =
                UnityEngine.Object.FindFirstObjectByType<StreamingDirector>();
            if (director == null)
            {
                Debug.LogWarning("[Gate1A] Screenshot: no StreamingDirector; "
                                 + "capturing whatever is resident.");
                return;
            }
            if (director.Manager == null)
            {
                MethodInfo directorAwake = typeof(StreamingDirector).GetMethod(
                    "Awake", BindingFlags.Instance | BindingFlags.NonPublic);
                if (directorAwake != null) directorAwake.Invoke(director, null);
            }

            GameObject worldRoot = GameObject.Find("GreyboxWorld");
            LevelDef level = WestMapLevel.Build();
            var cells = CellPartition.Partition(level, 32f);
            director.SetLoader(new WestCellLoader(
                cells,
                worldRoot != null ? worldRoot.transform : null,
                level.Zones));

            MethodInfo tickOnce = typeof(StreamingDirector).GetMethod(
                "TickOnce", BindingFlags.Instance | BindingFlags.NonPublic);
            FieldInfo simTime = typeof(StreamingDirector).GetField(
                "_simTime", BindingFlags.Instance | BindingFlags.NonPublic);
            if (tickOnce == null || simTime == null)
                throw new InvalidOperationException(
                    "StreamingDirector tick internals missing");

            // 20 s of sim time is far past data+collision latency
            // (0.40 + 0.25 s) and the activation budget for the
            // resident ring; stop early once the current cell and
            // its view are ready and a few ticks have settled.
            for (int i = 0; i < 1200; i++)
            {
                simTime.SetValue(director,
                    (float)simTime.GetValue(director) + ElyraMetrics.SimStep);
                tickOnce.Invoke(director, null);
                if (i > 180 && director.CurrentCellReady) break;
            }
            Debug.Log("[Gate1A] Screenshot streaming settled: currentCellReady="
                      + director.CurrentCellReady);
        }

        /// <summary>Capture-only staging (labelled, not gameplay):
        /// place the wired telegraph (drawn==true circle, lock column)
        /// and slash flipbook frame beside Elyra so the screenshot
        /// proves the final-environment world + VFX structure render
        /// in-engine. VFX sheets are NOT final (re-QC FAIL).</summary>
        private static void StageFinalAssetProof()
        {
            GameObject elyra = GameObject.Find("Elyra");
            Vector3 at = elyra != null
                ? elyra.transform.position : Vector3.zero;
            Sprite tele = ProductionArt.VfxFrame("telegraph", 0, 3);
            if (tele != null)
            {
                var go = new GameObject("CaptureProof_Telegraph");
                go.transform.position = at + new Vector3(2.2f, -0.6f, 0f);
                float sc = 1.6f / 0.625f;
                go.transform.localScale = new Vector3(sc, sc, 1f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = tele;
                sr.sortingOrder = 9000;
            }
            Sprite slash = ProductionArt.VfxFrame("slash", 3, 3);
            if (slash != null)
            {
                var go = new GameObject("CaptureProof_Slash");
                go.transform.position = at + new Vector3(0f, 0.75f, 0f);
                var sr = go.AddComponent<SpriteRenderer>();
                sr.sprite = slash;
                sr.sortingOrder = 9001;
            }
            Debug.Log("[Gate1A] Capture staging: telegraph+slash proof "
                + "sprites placed at Elyra (VFX not final, re-QC FAIL); "
                + "environment/shrine/UI/audio are FINAL wired.");
        }

        /// <summary>Capture-only sanctuary framing: point the camera
        /// at the first sanctuary shrine prop node (the real in-game
        /// HD shrine sprite as built by GreyboxLevelBuilder) and move
        /// Elyra's visual beside it for scale. No gameplay/save state
        /// is touched; the scene is never saved.</summary>
        private static void FrameSanctuaryShrine()
        {
            GameObject shrine = GameObject.Find("shrine_hd");
            if (shrine == null)
                throw new InvalidOperationException(
                    "shrine prop node not resident for capture");
            var sr = shrine.GetComponent<SpriteRenderer>();
            if (sr == null || sr.sprite == null)
                throw new InvalidOperationException(
                    "shrine prop node has no sprite");
            Debug.Log("[Gate1A] Shrine focus: sprite="
                + sr.sprite.name + " texture="
                + sr.sprite.texture.name + " "
                + sr.sprite.texture.width + "x"
                + sr.sprite.texture.height
                + " scale=" + shrine.transform.localScale);
            Vector3 at = shrine.transform.position;
            GameObject elyra = GameObject.Find("Elyra");
            if (elyra != null)
                elyra.transform.position =
                    at + new Vector3(-2.2f, -3.2f, 0f);
            Camera cam = Camera.main;
            if (cam == null)
                throw new InvalidOperationException("Camera.main missing");
            cam.transform.position =
                new Vector3(at.x, at.y + 1.4f, -10f);
        }

        /// <summary>Capture-only tree framing: point the camera at
        /// the resident living-tree prop node nearest Elyra (the
        /// real in-game ancient tree HD sprite as built by
        /// GreyboxLevelBuilder) and move Elyra's visual beside it
        /// for scale. No gameplay/save state is touched; the scene
        /// is never saved.</summary>
        private static void FrameAncientTree()
        {
            GameObject elyra = GameObject.Find("Elyra");
            Vector3 from = elyra != null
                ? elyra.transform.position : Vector3.zero;
            SpriteRenderer best = null;
            float bestDist = float.MaxValue;
            SpriteRenderer[] renderers =
                UnityEngine.Object.FindObjectsByType<SpriteRenderer>(
                    FindObjectsSortMode.None);
            for (int i = 0; i < renderers.Length; i++)
            {
                SpriteRenderer sr = renderers[i];
                if (!sr.gameObject.activeInHierarchy
                    || sr.sprite == null || sr.sprite.texture == null
                    || sr.sprite.texture.name != "ancient_tree_hd")
                    continue;
                float d = (sr.transform.position - from).sqrMagnitude;
                if (d < bestDist) { bestDist = d; best = sr; }
            }
            if (best == null)
                throw new InvalidOperationException(
                    "no resident ancient tree HD prop node for capture");
            Debug.Log("[Gate1A] Tree focus: node=" + best.gameObject.name
                + " texture=" + best.sprite.texture.name + " "
                + best.sprite.texture.width + "x"
                + best.sprite.texture.height
                + " scale=" + best.transform.localScale);
            Vector3 at = best.transform.position;
            if (elyra != null)
                elyra.transform.position =
                    at + new Vector3(-2.4f, -2.6f, 0f);
            Camera cam = Camera.main;
            if (cam == null)
                throw new InvalidOperationException("Camera.main missing");
            cam.transform.position =
                new Vector3(at.x, at.y + 1.4f, -10f);
        }

        /// <summary>Capture-only Ch1 HD PASS prop framing: teleport
        /// Elyra (real controller Teleport, no save touched) so
        /// streaming loads the target cells, settle again, then
        /// point the camera at the given render-space centre and
        /// log every resident HD prop node (texture + scale) as
        /// in-engine proof. Scene is never saved.</summary>
        private static void FrameHdProps(Vec2 elyraGround,
                                         Vec2 cameraRender)
        {
            ElyraController elyra =
                UnityEngine.Object.FindFirstObjectByType<ElyraController>();
            if (elyra == null)
                throw new InvalidOperationException(
                    "ElyraController missing for HD capture");
            elyra.Teleport(elyraGround);
            SettleStreamingForCapture();
            string[] hdTextures =
            {
                "war_wagon_hd", "white_crystal_cluster_hd",
                "dead_tree_grave_hd", "briarford_signpost_hd",
                "briarford_market_stall_hd", "briar_bush_hd",
                "briarford_well_hd", "briarford_house_hd",
                "nia_hd", "maren_hd", "alba_hd", "boss_remnant_hd",
                "enemy_frontline_hd", "enemy_swarm_hd",
                "millow_house_hd", "veywatch_house_hd", "grave_hd",
                "marble_wall_hd", "wood_fence_hd",
                "corruption_crystal_hd",
            };
            SpriteRenderer[] renderers =
                UnityEngine.Object.FindObjectsByType<SpriteRenderer>(
                    FindObjectsSortMode.None);
            int found = 0;
            for (int i = 0; i < renderers.Length; i++)
            {
                SpriteRenderer sr = renderers[i];
                if (!sr.gameObject.activeInHierarchy
                    || sr.sprite == null || sr.sprite.texture == null)
                    continue;
                if (Array.IndexOf(hdTextures,
                        sr.sprite.texture.name) < 0) continue;
                found++;
                Debug.Log("[Gate1A] HD prop node: "
                    + sr.gameObject.name + " texture="
                    + sr.sprite.texture.name + " "
                    + sr.sprite.texture.width + "x"
                    + sr.sprite.texture.height + " scale="
                    + sr.transform.localScale + " pos="
                    + sr.transform.position);
            }
            if (found == 0)
                throw new InvalidOperationException(
                    "no resident HD prop nodes for capture");
            Camera cam = Camera.main;
            if (cam == null)
                throw new InvalidOperationException("Camera.main missing");
            cam.transform.position =
                new Vector3(cameraRender.X, cameraRender.Y, -10f);
            Debug.Log("[Gate1A] HD focus: " + found
                + " HD prop nodes resident, Elyra ground="
                + elyraGround.X + "," + elyraGround.Y);
        }

        private static string ArgValue(string flag)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i + 1 < args.Length; i++)
                if (args[i] == flag) return args[i + 1];
            return null;
        }
    }
}
