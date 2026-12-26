using System;
using System.Collections.Generic;
using System.IO;
using Eclipsia.Core.Streaming;
using Eclipsia.Data;
using Eclipsia.Gameplay;
using Eclipsia.Gameplay.Streaming;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Build;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Eclipsia.Editor
{
    /// <summary>
    /// Generates Addressable additive cell scenes for the West map from
    /// the same authored partition the runtime streams
    /// (WestMapLevel + CellPartition + GreyboxLevelBuilder.BuildCellVisuals),
    /// so a cell scene contains exactly the visuals WestCellLoader would
    /// build for that cell — placeholder greybox, not production art.
    ///
    /// Persistent base scene = Assets/Scenes/GreyboxGate1A.unity (Elyra,
    /// camera, HUD, managers, global collision); it is the only scene in
    /// Build Settings. Cell scenes are Addressables-only (group
    /// "WestCells", label "west-cells", address "west/cell/x,y") and are
    /// loaded additively by AddressablesCellSceneBackend. Cells without
    /// a generated scene keep working through the fallback activation
    /// loader, so a proof subset is safe to ship in the tree.
    ///
    /// Batchmode (headless proof):
    ///   Unity -batchmode -quit -projectPath . -executeMethod
    ///     Eclipsia.Editor.AddressablesWestCells.BatchGenerateProofSubsetAndBuild
    /// Exit code 0 only if generation + Addressables content build pass.
    /// </summary>
    public static class AddressablesWestCells
    {
        public const string BaseScenePath = "Assets/Scenes/GreyboxGate1A.unity";

        /// <summary>Proof subset: 2x2 cells covering the Chapter 1 spine
        /// (spawn crater (-1,-1), sanctuary (0,0), remnant clearing
        /// row 0). The other 12 West cells stay on the fallback loader
        /// until GenerateAllWestCellScenes is run; full-16 generation is
        /// scripted the same way but commits 16 large placeholder scene
        /// files, so it is an explicit menu action, not the default.</summary>
        public static readonly CellCoord[] ProofSubset =
        {
            new CellCoord(-1, -1), new CellCoord(0, -1),
            new CellCoord(-1, 0), new CellCoord(0, 0),
        };

        [MenuItem("Eclipsia/Addressables/Generate West Cell Scenes (Proof Subset)")]
        public static void GenerateProofSubset()
        {
            GenerateCellScenes(ProofSubset);
        }

        [MenuItem("Eclipsia/Addressables/Generate West Cell Scenes (All 16)")]
        public static void GenerateAll()
        {
            IList<ZoneDef> zones;
            Dictionary<CellCoord, LevelDef> cells = PartitionWest(out zones);
            var all = new List<CellCoord>(cells.Keys);
            all.Sort();
            GenerateCellScenes(all.ToArray());
        }

        [MenuItem("Eclipsia/Addressables/Build Addressables Content")]
        public static void BuildContentMenu()
        {
            string error = BuildContent();
            if (error != null) Debug.LogError("[Addressables] " + error);
            else Debug.Log("[Addressables] Content build OK.");
        }

        /// <summary>Batchmode entry: generate proof subset, build
        /// Addressables content, exit 0/1 honestly.</summary>
        public static void BatchGenerateProofSubsetAndBuild()
        {
            try
            {
                GenerateCellScenes(ProofSubset);
                string error = BuildContent();
                if (error != null)
                {
                    Debug.LogError("[Addressables] BATCH FAIL: " + error);
                    EditorApplication.Exit(1);
                    return;
                }
                Debug.Log("[Addressables] BATCH OK: proof subset scenes "
                          + "generated and content built.");
                EditorApplication.Exit(0);
            }
            catch (Exception ex)
            {
                Debug.LogError("[Addressables] BATCH EXCEPTION: " + ex);
                EditorApplication.Exit(1);
            }
        }


        /// <summary>Batchmode runtime-load verify (editor only, NOT a
        /// POCO result): switches PlayMode script to Use Existing Build
        /// so loads come from the built bundle, then catalog-checks the
        /// label, loads/activates/unloads one cell scene through the
        /// same Addressables calls the backend makes, restores the
        /// PlayMode script, and exits 0/1. Run WITHOUT -quit; the
        /// editor update loop pumps the async operations.</summary>
        public static void BatchVerifyRuntimeLoad()
        {
            AddressableAssetSettings settings =
                AddressableAssetSettingsDefaultObject.GetSettings(false);
            if (settings == null)
            {
                Debug.LogError("[Addressables] VERIFY FAIL: no settings");
                EditorApplication.Exit(1);
                return;
            }
            int originalBuilder = settings.ActivePlayModeDataBuilderIndex;
            int packedIndex = -1;
            for (int i = 0; i < settings.DataBuilders.Count; i++)
            {
                if (settings.DataBuilders[i] != null
                    && settings.DataBuilders[i].name.Contains("PackedPlayMode"))
                    packedIndex = i;
            }
            if (packedIndex < 0)
            {
                Debug.LogError("[Addressables] VERIFY FAIL: no Use "
                               + "Existing Build playmode script");
                EditorApplication.Exit(1);
                return;
            }
            settings.ActivePlayModeDataBuilderIndex = packedIndex;

            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            int stage = 0;
            AsyncOperationHandle<System.Collections.Generic.IList<
                IResourceLocation>> catalogHandle = default;
            AsyncOperationHandle<SceneInstance> loadHandle = default;
            long loadStartMs = 0, unloadStartMs = 0;
            EditorApplication.CallbackFunction tick = null;
            tick = delegate
            {
                try
                {
                    if (stopwatch.ElapsedMilliseconds > 120000)
                    {
                        Debug.LogError("[Addressables] VERIFY FAIL: timeout"
                                       + " at stage " + stage);
                        FinishVerify(settings, originalBuilder, tick, 1);
                        return;
                    }
                    if (stage == 0)
                    {
                        catalogHandle = Addressables
                            .LoadResourceLocationsAsync(
                                WestCellAddressing.Label);
                        stage = 1;
                    }
                    else if (stage == 1 && catalogHandle.IsDone)
                    {
                        if (catalogHandle.Status
                                != AsyncOperationStatus.Succeeded
                            || catalogHandle.Result.Count == 0)
                        {
                            Debug.LogError("[Addressables] VERIFY FAIL: "
                                           + "catalog empty/failed");
                            FinishVerify(settings, originalBuilder, tick, 1);
                            return;
                        }
                        Debug.Log("[Addressables] VERIFY catalog: "
                                  + catalogHandle.Result.Count
                                  + " locations under '"
                                  + WestCellAddressing.Label + "'");
                        Addressables.Release(catalogHandle);
                        loadStartMs = stopwatch.ElapsedMilliseconds;
                        loadHandle = Addressables.LoadSceneAsync(
                            WestCellAddressing.Address(new CellCoord(-1, -1)),
                            LoadSceneMode.Additive, false);
                        stage = 2;
                    }
                    else if (stage == 2 && loadHandle.IsDone)
                    {
                        if (loadHandle.Status
                                != AsyncOperationStatus.Succeeded)
                        {
                            Debug.LogError("[Addressables] VERIFY FAIL: "
                                           + "scene load failed");
                            FinishVerify(settings, originalBuilder, tick, 1);
                            return;
                        }
                        Debug.Log("[Addressables] VERIFY load ms="
                                  + (stopwatch.ElapsedMilliseconds
                                     - loadStartMs)
                                  + " scene="
                                  + loadHandle.Result.Scene.name);
                        AsyncOperation activation =
                            loadHandle.Result.ActivateAsync();
                        if (activation == null) stage = 3;
                        else
                        {
                            activation.completed += delegate { stage = 3; };
                            stage = 25;
                        }
                    }
                    else if (stage == 3)
                    {
                        GameObject[] roots = loadHandle.Result.Scene
                            .GetRootGameObjects();
                        int nodes = 0;
                        for (int i = 0; i < roots.Length; i++)
                        {
                            roots[i].SetActive(true);
                            nodes += roots[i]
                                .GetComponentsInChildren<Transform>(true)
                                .Length;
                        }
                        Debug.Log("[Addressables] VERIFY activated roots="
                                  + roots.Length + " nodes=" + nodes);
                        unloadStartMs = stopwatch.ElapsedMilliseconds;
                        AsyncOperationHandle<SceneInstance> unload =
                            Addressables.UnloadSceneAsync(loadHandle, true);
                        unload.Completed += delegate(
                            AsyncOperationHandle<SceneInstance> op)
                        {
                            Debug.Log("[Addressables] VERIFY unload ms="
                                      + (stopwatch.ElapsedMilliseconds
                                         - unloadStartMs)
                                      + " status=" + op.Status);
                            FinishVerify(settings, originalBuilder, tick,
                                op.Status == AsyncOperationStatus.Succeeded
                                    ? 0 : 1);
                        };
                        stage = 4;
                    }
                }
                catch (Exception ex)
                {
                    Debug.LogError("[Addressables] VERIFY EXCEPTION: " + ex);
                    FinishVerify(settings, originalBuilder, tick, 1);
                }
            };
            EditorApplication.update += tick;
        }

        private static void FinishVerify(AddressableAssetSettings settings,
                                         int originalBuilder,
                                         EditorApplication.CallbackFunction tick,
                                         int exitCode)
        {
            EditorApplication.update -= tick;
            settings.ActivePlayModeDataBuilderIndex = originalBuilder;
            AssetDatabase.SaveAssets();
            Debug.Log("[Addressables] VERIFY "
                      + (exitCode == 0 ? "OK" : "FAIL"));
            EditorApplication.Exit(exitCode);
        }

        private static Dictionary<CellCoord, LevelDef> PartitionWest(
            out IList<ZoneDef> sourceZones)
        {
            LevelDef level = WestMapLevel.Build();
            // Zones drive placeholder tile/prop choice in baked cell
            // scenes (cells themselves carry no zones).
            sourceZones = level.Zones;
            Dictionary<CellCoord, LevelDef> cells =
                CellPartition.Partition(level, 32f);
            List<string> errors = CellPartition.Validate(level, cells);
            if (errors.Count > 0)
                throw new InvalidOperationException(
                    "West cell partition invalid: "
                    + string.Join("; ", errors.ToArray()));
            return cells;
        }

        public static void GenerateCellScenes(CellCoord[] wanted)
        {
            IList<ZoneDef> sourceZones;
            Dictionary<CellCoord, LevelDef> cells =
                PartitionWest(out sourceZones);
            Directory.CreateDirectory("Assets/Scenes/WestCells");

            AddressableAssetSettings settings =
                AddressableAssetSettingsDefaultObject.GetSettings(true);
            AddressableAssetGroup group =
                settings.FindGroup(WestCellAddressing.GroupName);
            if (group == null)
            {
                group = settings.CreateGroup(
                    WestCellAddressing.GroupName, false, false, false, null,
                    typeof(BundledAssetGroupSchema));
            }

            for (int i = 0; i < wanted.Length; i++)
            {
                CellCoord cell = wanted[i];
                LevelDef cellLevel;
                if (!cells.TryGetValue(cell, out cellLevel))
                    throw new InvalidOperationException(
                        "Cell " + cell + " not in West partition.");

                Scene scene = EditorSceneManager.NewScene(
                    NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var root = new GameObject(
                    "cell_" + cell.ToId(WestCellAddressing.RegionId));
                SceneManager.MoveGameObjectToScene(root, scene);
                GreyboxLevelBuilder.BuildCellVisuals(cellLevel, root.transform,
                    sourceZones);
                // Built inactive like WestCellLoader roots; the backend
                // activates the scene, then toggles roots per residency.
                root.SetActive(false);

                string path = WestCellAddressing.ScenePath(cell);
                if (!EditorSceneManager.SaveScene(scene, path))
                    throw new InvalidOperationException(
                        "Failed to save cell scene " + path);
                Debug.Log("[Addressables] Generated " + path + " ("
                          + cellLevel.Props.Count + " props, placeholder).");
            }

            AssetDatabase.Refresh();
            for (int i = 0; i < wanted.Length; i++)
            {
                CellCoord cell = wanted[i];
                string path = WestCellAddressing.ScenePath(cell);
                string guid = AssetDatabase.AssetPathToGUID(path);
                if (string.IsNullOrEmpty(guid))
                    throw new InvalidOperationException(
                        "No GUID for generated scene " + path);
                AddressableAssetEntry entry =
                    settings.CreateOrMoveEntry(guid, group, false, false);
                entry.address = WestCellAddressing.Address(cell);
                entry.SetLabel(WestCellAddressing.Label, true, true, false);
            }
            settings.SetDirty(
                AddressableAssetSettings.ModificationEvent.EntryMoved,
                null, true);
            AssetDatabase.SaveAssets();

            EnsureBaseSceneInBuildSettings();
        }

        /// <summary>Persistent base scene is the only Build Settings
        /// scene; cell scenes must not also ship in the player scene
        /// list or their content would be duplicated outside bundles.</summary>
        private static void EnsureBaseSceneInBuildSettings()
        {
            var scenes = new List<EditorBuildSettingsScene>(
                EditorBuildSettings.scenes);
            bool hasBase = false;
            for (int i = scenes.Count - 1; i >= 0; i--)
            {
                if (scenes[i].path == BaseScenePath)
                {
                    scenes[i].enabled = true;
                    hasBase = true;
                }
                else if (scenes[i].path.StartsWith(
                             "Assets/Scenes/WestCells/",
                             StringComparison.Ordinal))
                {
                    scenes.RemoveAt(i);
                }
            }
            if (!hasBase)
                scenes.Insert(0, new EditorBuildSettingsScene(
                    BaseScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }

        /// <returns>null on success, error text on failure.</returns>
        public static string BuildContent()
        {
            AddressableAssetSettings settings =
                AddressableAssetSettingsDefaultObject.GetSettings(false);
            if (settings == null)
                return "No AddressableAssetSettings; generate cell scenes first.";
            AddressableAssetSettings.BuildPlayerContent(
                out AddressablesPlayerBuildResult result);
            if (result == null) return "BuildPlayerContent returned no result.";
            if (!string.IsNullOrEmpty(result.Error)) return result.Error;
            Debug.Log("[Addressables] Content build OK: "
                      + result.Duration + "s, output "
                      + result.OutputPath);
            return null;
        }
    }
}
