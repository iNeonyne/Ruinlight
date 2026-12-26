using System.Collections;
using System.Collections.Generic;
using Eclipsia.Core.Streaming;
using Eclipsia.Gameplay.Streaming;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.ResourceManagement.ResourceLocations;
using UnityEngine.ResourceManagement.ResourceProviders;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Eclipsia.Tests.PlayMode
{
    /// <summary>
    /// Runtime proof that an Addressable West cell scene loads,
    /// activates and unloads through the same calls
    /// AddressablesCellSceneBackend makes. Runs in the editor player
    /// loop (PlayMode test, batchmode); depending on the Addressables
    /// PlayMode script this reads from the asset database or the built
    /// bundle — either way it is NOT a POCO/device result and proves
    /// nothing about frame hitch or memory on device.
    /// Requires the proof-subset scenes generated
    /// (Eclipsia > Addressables menu / BatchGenerateProofSubsetAndBuild).
    /// </summary>
    public sealed class AddressablesRuntimeTests
    {
        [UnityTest]
        public IEnumerator WestCellSceneLoadsActivatesUnloads()
        {
            AsyncOperationHandle<IList<IResourceLocation>> catalog =
                Addressables.LoadResourceLocationsAsync(
                    WestCellAddressing.Label);
            yield return catalog;
            Assert.AreEqual(AsyncOperationStatus.Succeeded, catalog.Status,
                            "west-cells catalog check");
            Assert.Greater(catalog.Result.Count, 0,
                           "west-cells label has cell scenes");
            Addressables.Release(catalog);

            string address = WestCellAddressing.Address(new CellCoord(-1, -1));
            float loadStart = Time.realtimeSinceStartup;
            AsyncOperationHandle<SceneInstance> load =
                Addressables.LoadSceneAsync(
                    address, LoadSceneMode.Additive, false);
            yield return load;
            Assert.AreEqual(AsyncOperationStatus.Succeeded, load.Status,
                            "cell scene load " + address);
            float loadMs = (Time.realtimeSinceStartup - loadStart) * 1000f;

            AsyncOperation activation = load.Result.ActivateAsync();
            if (activation != null) yield return activation;
            GameObject[] roots = load.Result.Scene.GetRootGameObjects();
            Assert.Greater(roots.Length, 0, "cell scene has roots");
            int nodes = 0;
            for (int i = 0; i < roots.Length; i++)
            {
                roots[i].SetActive(true);
                nodes += roots[i]
                    .GetComponentsInChildren<Transform>(true).Length;
            }
            Assert.Greater(nodes, 1000,
                           "cell scene carries ground-tile nodes");
            Debug.Log("[Addressables] PlayMode load ms=" + loadMs
                      + " roots=" + roots.Length + " nodes=" + nodes
                      + " (editor, not POCO)");

            float unloadStart = Time.realtimeSinceStartup;
            bool unloadDone = false;
            AsyncOperationStatus unloadStatus = AsyncOperationStatus.None;
            Addressables.UnloadSceneAsync(load, true).Completed +=
                delegate(AsyncOperationHandle<SceneInstance> op)
                {
                    unloadStatus = op.Status;
                    unloadDone = true;
                };
            yield return new WaitUntil(delegate { return unloadDone; });
            Assert.AreEqual(AsyncOperationStatus.Succeeded, unloadStatus,
                            "cell scene unload releases handle");
            Debug.Log("[Addressables] PlayMode unload ms="
                      + (Time.realtimeSinceStartup - unloadStart) * 1000f
                      + " (editor, not POCO)");
        }
    }
}
