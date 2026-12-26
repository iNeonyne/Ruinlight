using System;
using System.IO;
using System.Reflection;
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
                Debug.Log("[Gate1A] Screenshot written: " + outPath
                          + " (" + Width + "x" + Height + ", greybox placeholder)");
                EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogError("[Gate1A] Screenshot FAILED: " + e);
                EditorApplication.Exit(1);
            }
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
