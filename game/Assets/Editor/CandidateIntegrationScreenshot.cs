using System;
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
    /// Real Unity capture of the Ch1 candidate integrator in the
    /// actual game scene: Alba interior cutaway alcove (meal day /
    /// night close) + Briarford candidate placements, framed at
    /// Sister Alba's marker. Capture-only stage forcing via
    /// CandidateIntegrationView.ForcedStage (reflection: Editor
    /// assembly has no Presentation reference); no save/gameplay
    /// state touched, scene never saved. Candidates, QC decides
    /// final.
    ///   Unity -batchmode -quit -projectPath . \
    ///     -executeMethod Eclipsia.Editor.CandidateIntegrationScreenshot.Capture \
    ///     -candidateStage night -screenshotPath /abs/path.png
    /// </summary>
    public static class CandidateIntegrationScreenshot
    {
        public static void Capture()
        {
            string outPath = ArgValue("-screenshotPath");
            if (string.IsNullOrEmpty(outPath))
                outPath = Path.Combine(Application.dataPath, "..",
                    "Docs", "candidate-integration-unity.png");
            outPath = Path.GetFullPath(outPath);
            string stageName = ArgValue("-candidateStage") ?? "night";
            try
            {
                EditorSceneManager.OpenScene(
                    "Assets/Scenes/GreyboxGate1A.unity",
                    OpenSceneMode.Single);
                ForceStage(stageName);

                MonoBehaviour bootstrap = null;
                MonoBehaviour[] behaviours =
                    UnityEngine.Object.FindObjectsByType<MonoBehaviour>(
                        FindObjectsSortMode.None);
                for (int i = 0; i < behaviours.Length; i++)
                    if (behaviours[i].GetType().Name
                        == "GreyboxBootstrap")
                        bootstrap = behaviours[i];
                if (bootstrap == null)
                    throw new InvalidOperationException(
                        "GreyboxBootstrap not found");
                MethodInfo awake = bootstrap.GetType().GetMethod(
                    "Awake",
                    BindingFlags.Instance | BindingFlags.NonPublic);
                awake.Invoke(bootstrap, null);
                // Edit-mode capture: components added during Awake
                // do not get their own Awake called (play mode does).
                MonoBehaviour[] after =
                    UnityEngine.Object.FindObjectsByType<MonoBehaviour>(
                        FindObjectsSortMode.None);
                for (int i = 0; i < after.Length; i++)
                {
                    if (after[i].GetType().Name
                        != "CandidateIntegrationView") continue;
                    MethodInfo viewAwake = after[i].GetType()
                        .GetMethod("Awake", BindingFlags.Instance
                            | BindingFlags.NonPublic);
                    if (viewAwake != null)
                        viewAwake.Invoke(after[i], null);
                }

                // Move Elyra to Alba so streaming settles Briarford.
                ElyraController elyra =
                    UnityEngine.Object.FindFirstObjectByType
                        <ElyraController>();
                Vec2 alba = new Vec2(CandidateIntegration.AlbaX,
                    CandidateIntegration.AlbaY);
                if (elyra != null)
                    elyra.Teleport(new Vec2(alba.X - 1.2f,
                        alba.Y - 1.6f));
                SettleStreaming();

                Camera cam = Camera.main;
                if (cam == null)
                    throw new InvalidOperationException(
                        "Camera.main missing after bootstrap");
                Vec2 render = IsoMath.GroundToRender(alba, 0f);
                cam.orthographic = true;
                cam.orthographicSize = 6.2f;
                cam.transform.position = new Vector3(render.X,
                    render.Y + 1.3f, -10f);
                cam.aspect = 2400f / 1080f;
                // Re-anchor camera-locked night grade (edit mode
                // never runs LateUpdate).
                MonoBehaviour[] views =
                    UnityEngine.Object.FindObjectsByType<MonoBehaviour>(
                        FindObjectsSortMode.None);
                for (int i = 0; i < views.Length; i++)
                {
                    if (views[i].GetType().Name
                        != "CandidateIntegrationView") continue;
                    MethodInfo late = views[i].GetType().GetMethod(
                        "LateUpdate", BindingFlags.Instance
                            | BindingFlags.NonPublic);
                    if (late != null) late.Invoke(views[i], null);
                }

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

                int placed = 0, active = 0;
                SpriteRenderer[] renderers =
                    UnityEngine.Object.FindObjectsByType
                        <SpriteRenderer>(FindObjectsSortMode.None);
                for (int i = 0; i < renderers.Length; i++)
                {
                    if (!renderers[i].gameObject.name
                            .StartsWith("cand_")
                        && !renderers[i].gameObject.name
                            .StartsWith("alba_floor_"))
                        continue;
                    placed++;
                    if (renderers[i].gameObject.activeInHierarchy
                        && renderers[i].sprite != null)
                        active++;
                }
                Debug.Log("[CandidateIntegration] Screenshot written: "
                    + outPath + " (2400x1080, stage=" + stageName
                    + ", candidate nodes=" + placed + ", active="
                    + active + ", candidates QC-final pending)");
                if (active < 20)
                    throw new InvalidOperationException(
                        "too few active candidate nodes: " + active);
                EditorApplication.Exit(0);
            }
            catch (Exception e)
            {
                Debug.LogError("[CandidateIntegration] Screenshot "
                    + "FAILED: " + e);
                EditorApplication.Exit(1);
            }
        }

        private static void ForceStage(string stageName)
        {
            Type viewType = null;
            Assembly[] assemblies =
                AppDomain.CurrentDomain.GetAssemblies();
            for (int i = 0; i < assemblies.Length && viewType == null;
                 i++)
                viewType = assemblies[i].GetType(
                    "Eclipsia.Presentation.CandidateIntegrationView");
            if (viewType == null)
                throw new InvalidOperationException(
                    "CandidateIntegrationView type not found");
            object stage = Enum.Parse(
                typeof(CandidateIntegration.AlbaStage),
                stageName == "meal" ? "Meal" : "Night");
            viewType.GetField("ForcedStage",
                BindingFlags.Public | BindingFlags.Static)
                .SetValue(null, stage);
        }

        private static void SettleStreaming()
        {
            StreamingDirector director =
                UnityEngine.Object.FindFirstObjectByType
                    <StreamingDirector>();
            if (director == null) return;
            if (director.Manager == null)
            {
                MethodInfo directorAwake = typeof(StreamingDirector)
                    .GetMethod("Awake", BindingFlags.Instance
                        | BindingFlags.NonPublic);
                if (directorAwake != null)
                    directorAwake.Invoke(director, null);
            }
            GameObject worldRoot = GameObject.Find("GreyboxWorld");
            LevelDef level = WestMapLevel.Build();
            var cells = CellPartition.Partition(level, 32f);
            director.SetLoader(new WestCellLoader(cells,
                worldRoot != null ? worldRoot.transform : null,
                level.Zones));
            MethodInfo tickOnce = typeof(StreamingDirector)
                .GetMethod("TickOnce", BindingFlags.Instance
                    | BindingFlags.NonPublic);
            FieldInfo simTime = typeof(StreamingDirector).GetField(
                "_simTime", BindingFlags.Instance
                    | BindingFlags.NonPublic);
            for (int i = 0; i < 1200; i++)
            {
                simTime.SetValue(director,
                    (float)simTime.GetValue(director)
                    + ElyraMetrics.SimStep);
                tickOnce.Invoke(director, null);
                if (i > 180 && director.CurrentCellReady) break;
            }
            Debug.Log("[CandidateIntegration] streaming settled: "
                + "currentCellReady=" + director.CurrentCellReady);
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
