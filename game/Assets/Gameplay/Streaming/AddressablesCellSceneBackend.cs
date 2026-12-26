using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;

namespace Eclipsia.Gameplay.Streaming
{
    /// <summary>
    /// Production ICellSceneBackend over Unity Addressables
    /// (com.unity.addressables 2.7.4, official free package, pinned in
    /// Packages/manifest.json): additive cell scenes loaded async with
    /// activateOnLoad:false, activated on the residency Activate
    /// command, hidden/shown by root toggle while resident-inactive,
    /// and unloaded with the handle released on eviction so bundle
    /// memory actually leaves — the part WestCellLoader activation
    /// cannot do.
    ///
    /// The persistent base scene (GreyboxGate1A: Elyra, camera, HUD,
    /// managers, global collision/height) is never loaded or unloaded
    /// here; only cell scenes come and go additively on top of it.
    ///
    /// Unproven until run in Unity/a player: real bundle build, scene
    /// integration hitch, and POCO memory. Headless proof covers the
    /// core state machine against a fake backend
    /// (AddressableCellLoaderSelfTests); see Docs/ADDRESSABLES-PROOF.md.
    /// </summary>
    public sealed class AddressablesCellSceneBackend : ICellSceneBackend
    {
        private sealed class SceneToken
        {
            public AsyncOperationHandle<SceneInstance> Handle;
            public bool Activated;
            public bool DesiredActive;
            public GameObject[] Roots;
        }

        public void BeginCatalogCheck(string label,
                                      Action<HashSet<string>> onDone)
        {
            AsyncOperationHandle<IList<UnityEngine.ResourceManagement
                .ResourceLocations.IResourceLocation>> handle;
            try
            {
                handle = Addressables.LoadResourceLocationsAsync(label);
            }
            catch (Exception ex)
            {
                Debug.LogWarning("[Streaming] Addressables catalog check "
                                 + "threw (" + ex.Message + "); fallback.");
                onDone(null);
                return;
            }
            handle.Completed += delegate(
                AsyncOperationHandle<IList<UnityEngine.ResourceManagement
                    .ResourceLocations.IResourceLocation>> op)
            {
                HashSet<string> addresses = null;
                if (op.Status == AsyncOperationStatus.Succeeded
                    && op.Result != null)
                {
                    addresses = new HashSet<string>();
                    for (int i = 0; i < op.Result.Count; i++)
                        addresses.Add(op.Result[i].PrimaryKey);
                }
                Addressables.Release(op);
                onDone(addresses);
            };
        }

        public void BeginLoad(string address, Action<object> onLoaded,
                              Action<string> onFailed)
        {
            AsyncOperationHandle<SceneInstance> handle;
            try
            {
                // activateOnLoad:false separates DataReady (scene data
                // resident) from Activate (scene live), matching the
                // manager's separate gates; no synchronous scene work
                // happens on the command tick.
                handle = Addressables.LoadSceneAsync(
                    address, LoadSceneMode.Additive, false);
            }
            catch (Exception ex)
            {
                onFailed(ex.Message);
                return;
            }
            handle.Completed += delegate(
                AsyncOperationHandle<SceneInstance> op)
            {
                if (op.Status == AsyncOperationStatus.Succeeded)
                {
                    onLoaded(new SceneToken { Handle = op });
                }
                else
                {
                    string error = op.OperationException != null
                        ? op.OperationException.Message
                        : "unknown Addressables failure";
                    Addressables.Release(op);
                    onFailed(error);
                }
            };
        }

        public void SetSceneActive(object token, bool active)
        {
            var scene = (SceneToken)token;
            scene.DesiredActive = active;
            if (!scene.Activated)
            {
                if (!active) return; // stays loaded-inactive until Activate
                scene.Activated = true;
                AsyncOperation activation = scene.Handle.Result.ActivateAsync();
                if (activation == null)
                {
                    CaptureRootsAndApply(scene);
                    return;
                }
                activation.completed += delegate(AsyncOperation op)
                {
                    CaptureRootsAndApply(scene);
                };
                return;
            }
            ApplyRoots(scene);
        }

        private static void CaptureRootsAndApply(SceneToken scene)
        {
            Scene unityScene = scene.Handle.Result.Scene;
            scene.Roots = unityScene.IsValid()
                ? unityScene.GetRootGameObjects()
                : new GameObject[0];
            ApplyRoots(scene);
        }

        private static void ApplyRoots(SceneToken scene)
        {
            if (scene.Roots == null) return;
            for (int i = 0; i < scene.Roots.Length; i++)
                if (scene.Roots[i] != null)
                    scene.Roots[i].SetActive(scene.DesiredActive);
        }

        public void BeginUnload(object token, Action onDone)
        {
            var scene = (SceneToken)token;
            // UnloadSceneAsync releases the scene and (autoReleaseHandle)
            // the Addressables handle, dropping the bundle reference so
            // evicted cell memory can actually be reclaimed. Works for
            // loaded-but-never-activated scenes too (epoch cancel path).
            AsyncOperationHandle<SceneInstance> unload =
                Addressables.UnloadSceneAsync(scene.Handle, true);
            unload.Completed += delegate(
                AsyncOperationHandle<SceneInstance> op)
            {
                if (op.Status != AsyncOperationStatus.Succeeded)
                    Debug.LogWarning("[Streaming] Addressables scene "
                                     + "unload did not succeed; bundle "
                                     + "memory may linger until release.");
                onDone();
            };
        }
    }
}
