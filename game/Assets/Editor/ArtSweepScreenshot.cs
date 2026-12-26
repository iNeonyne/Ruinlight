using System;
using System.IO;
using Eclipsia.Gameplay;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Eclipsia.Editor
{
    /// <summary>
    /// Real Unity capture of the Ch1 art-sweep HD candidates
    /// (E-11 interior + L-04 night + variants) staged in-engine.
    /// Capture-only staging, labelled candidate, strict-final = 0.
    ///   Unity -batchmode -quit -projectPath . \
    ///     -executeMethod Eclipsia.Editor.ArtSweepScreenshot.Capture \
    ///     -screenshotPath /abs/path/art-sweep-unity.png
    /// </summary>
    public static class ArtSweepScreenshot
    {
        public static void Capture()
        {
            string outPath = ArgValue("-screenshotPath");
            if (string.IsNullOrEmpty(outPath))
                outPath = Path.Combine(Application.dataPath, "..",
                    "Docs", "art-sweep-unity.png");
            outPath = Path.GetFullPath(outPath);
            try
            {
                EditorSceneManager.NewScene(
                    NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var camGo = new GameObject("CaptureCamera");
                var cam = camGo.AddComponent<Camera>();
                cam.orthographic = true;
                cam.orthographicSize = 5.2f;
                cam.transform.position = new Vector3(0f, 2.6f, -10f);
                cam.backgroundColor = new Color(0.16f, 0.13f, 0.20f);
                cam.clearFlags = CameraClearFlags.SolidColor;

                // Interior floor tiles (iso diamonds, centre pivot)
                for (int ix = -3; ix <= 3; ix++)
                    for (int iy = -2; iy <= 2; iy++)
                    {
                        string tile = (ix + iy) % 3 == 0
                            ? "tile_hd_rug" : "tile_hd_floorboards";
                        Place(tile, ix * 1.02f + (iy % 2) * 0.51f,
                            iy * 0.51f - 1.4f, -20 + iy);
                    }
                // E-11 interior row
                Place("alba_hearth_hd", -4.6f, -0.6f, 0);
                Place("alba_shelves_hd", -2.9f, -0.6f, 0);
                Place("alba_table_hd", -0.9f, -1.15f, 2);
                Place("alba_bench_hd", -0.9f, -2.0f, 4);
                Place("ambient_steam_hd", -0.9f, 0.15f, 6);
                Place("alba_register_desk_hd", 1.15f, -0.7f, 0);
                Place("alba_bed_hd", 3.1f, -0.85f, 0);
                Place("alba_door_closed_hd", 4.9f, -0.6f, 0);
                // Variants row (back)
                Place("navy_banner_torn_hd", -5.4f, 1.55f, -5);
                Place("marble_column_broken_hd", -4.0f, 1.55f, -5);
                Place("hero_helmet_hd", -2.8f, 1.55f, -5);
                Place("grave_variant_a_hd", -1.7f, 1.55f, -5);
                Place("terrace_stairs_hd", -0.2f, 1.55f, -5);
                Place("fence_gate_hd", 1.5f, 1.55f, -5);
                Place("orchard_tree_hd", 3.0f, 1.55f, -5);
                Place("wake_heart_crystal_hd", 4.4f, 1.55f, -5);
                Place("night_shrine_point_hd", 5.6f, 2.2f, -4);
                Place("night_light_pool_hd", -0.9f, -1.5f, 1);
                Place("contact_shadow_large_hd", 3.1f, -1.35f, 1);

                var rt = new RenderTexture(2400, 1080, 24,
                    RenderTextureFormat.ARGB32);
                cam.aspect = 2400f / 1080f;
                cam.targetTexture = rt;
                cam.Render();
                RenderTexture.active = rt;
                var tex = new Texture2D(2400, 1080,
                    TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, 2400, 1080), 0, 0);
                tex.Apply();
                RenderTexture.active = null;
                cam.targetTexture = null;
                Directory.CreateDirectory(
                    Path.GetDirectoryName(outPath));
                File.WriteAllBytes(outPath, tex.EncodeToPNG());
                Debug.Log("[ArtSweep] Screenshot written: " + outPath
                    + " (2400x1080, HD candidates, strict-final 0)");
                EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogError("[ArtSweep] Screenshot FAILED: " + e);
                EditorApplication.Exit(1);
            }
        }

        private static void Place(string name, float x, float y, int order)
        {
            Sprite s = ArtSweepArt.Sprite(name);
            if (s == null) throw new InvalidOperationException(
                "missing candidate sprite " + name);
            var go = new GameObject("ArtSweep_" + name);
            go.transform.position = new Vector3(x, y, 0f);
            go.transform.localScale = ArtSweepArt.Scale(name);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = s;
            sr.sortingOrder = order;
        }

        private static string ArgValue(string key)
        {
            string[] args = Environment.GetCommandLineArgs();
            for (int i = 0; i + 1 < args.Length; i++)
                if (args[i] == key) return args[i + 1];
            return null;
        }
    }
}
