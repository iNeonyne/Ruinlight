// Spawn -> dirty -> release -> spawn state-equality fixture for
// the real Unity pools. Runs in EditMode/debug (needs GameObjects);
// headless Mono phase 2 covers the same contract with a fake in
// PerformanceSelfTests. Compile-checked by run_self_tests.sh
// phase 1; NOT executed headless — report it as such until an
// EditMode/device run exists.
using System.Collections.Generic;
using UnityEngine;

namespace Eclipsia.Gameplay.Performance
{
    public static class PoolStateEqualitySelfTest
    {
        public static List<string> RunAll()
        {
            var failures = new List<string>();
            var host = new GameObject("pool_selftest_host");
            try
            {
                SpriteNodeEquality(host.transform, failures);
                MeshNodeEquality(host.transform, failures);
                DoubleReleaseRefused(host.transform, failures);
                OverflowDestroys(host.transform, failures);
            }
            finally
            {
                Object.DestroyImmediate(host);
            }
            return failures;
        }

        private static void SpriteNodeEquality(Transform parent,
            List<string> failures)
        {
            var pool = new ComponentPool<PooledSpriteNode>(
                "selftest_sprite", parent,
                () => new GameObject("pooled_sprite_node")
                    .AddComponent<PooledSpriteNode>(),
                2, 4);
            pool.Prewarm(2);
            PooledSpriteNode fresh = pool.Get();
            string freshState = fresh.DescribePoolState();
            // Dirty every field a builder/spawn may set.
            fresh.gameObject.name = "dirty_prop";
            fresh.transform.localPosition = new Vector3(3f, -2f, 0f);
            fresh.transform.localScale = new Vector3(2f, 0.5f, 1f);
            fresh.Renderer.color = new Color(1f, 0f, 0f, 0.5f);
            fresh.Renderer.flipX = true;
            fresh.Renderer.sortingOrder = 4242;
            fresh.gameObject.SetActive(true);
            if (!pool.Release(fresh))
                failures.Add("sprite node release refused");
            PooledSpriteNode respawned = pool.Get();
            string drift = PoolContract.CheckStateEquality(
                new Snapshot(freshState), respawned);
            if (drift != null) failures.Add("sprite node " + drift);
            pool.Release(respawned);
        }

        private static void MeshNodeEquality(Transform parent,
            List<string> failures)
        {
            var pool = new ComponentPool<PooledMeshNode>(
                "selftest_mesh", parent,
                () => new GameObject("pooled_mesh_node")
                    .AddComponent<PooledMeshNode>(),
                2, 4);
            pool.Prewarm(2);
            PooledMeshNode fresh = pool.Get();
            string freshState = fresh.DescribePoolState();
            var mesh = new Mesh { name = "selftest_mesh" };
            fresh.gameObject.name = "dirty_shadow";
            fresh.Filter.sharedMesh = mesh;
            fresh.Renderer.sortingOrder = -777;
            fresh.transform.localPosition = new Vector3(-1f, 5f, 0f);
            fresh.gameObject.SetActive(true);
            if (!pool.Release(fresh))
                failures.Add("mesh node release refused");
            PooledMeshNode respawned = pool.Get();
            string drift = PoolContract.CheckStateEquality(
                new Snapshot(freshState), respawned);
            if (drift != null) failures.Add("mesh node " + drift);
            pool.Release(respawned);
            Object.DestroyImmediate(mesh);
        }

        private static void DoubleReleaseRefused(Transform parent,
            List<string> failures)
        {
            var pool = new ComponentPool<PooledSpriteNode>(
                "selftest_double", parent,
                () => new GameObject("pooled_sprite_node")
                    .AddComponent<PooledSpriteNode>(),
                1, 2);
            PooledSpriteNode node = pool.Get();
            if (!pool.Release(node))
                failures.Add("first release refused");
            if (pool.Release(node))
                failures.Add("double release was not refused");
            if (pool.RefusedReleases != 1)
                failures.Add("double release not counted");
        }

        private static void OverflowDestroys(Transform parent,
            List<string> failures)
        {
            var pool = new ComponentPool<PooledSpriteNode>(
                "selftest_overflow", parent,
                () => new GameObject("pooled_sprite_node")
                    .AddComponent<PooledSpriteNode>(),
                1, 1);
            PooledSpriteNode a = pool.Get();
            PooledSpriteNode b = pool.Get();
            pool.Release(a);
            pool.Release(b); // idle already at max: destroyed
            if (pool.CountInactive != 1)
                failures.Add("overflow pool retained " + pool.CountInactive
                             + " idle, max is 1");
            if (pool.OverflowDestroyed != 1)
                failures.Add("overflow destroy not counted");
        }

        private sealed class Snapshot : IPoolStateSnapshot
        {
            private readonly string _state;
            public Snapshot(string state) { _state = state; }
            public string DescribePoolState() { return _state; }
        }
    }
}
