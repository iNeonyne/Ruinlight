// Unity object pooling over UnityEngine.Pool.ObjectPool<T>
// (open-world performance ticket). Worst churn sources today are
// cell-visual build/destroy (WestCellLoader destroys a ~1100-node
// root on unload/cancel and rebuilds it on re-entry) and, next,
// combat-frequency spawns (telegraphs, damage numbers, VFX, enemy
// shells) that do not exist yet. This pool is the shared mechanism
// for both: prewarm at load/sanctuary to the encounter/cell budget,
// reset contract on release, hard max with overflow destroyed,
// collectionCheck on in editor/dev builds so double-release throws
// in testing instead of corrupting the pool silently.
//
// Integrator wiring (deliberately not done here — bootstrap, HUD/
// combat and prop-rendering files belong to parallel tickets):
// create pools under a persistent pool host at region load, call
// Prewarm(budget) behind the loading/sanctuary boundary, Get/Release
// instead of new GameObject/Destroy, ShedIdle() on low memory.
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace Eclipsia.Gameplay.Performance
{
    /// <summary>
    /// Pool of components on pooled GameObjects. Items are created
    /// inactive under the pool parent, returned inactive from Get
    /// (caller configures, then activates), and reset + deactivated
    /// on Release. T must implement IPoolResettable; its reset must
    /// clear status/timers/target refs/subscriptions/velocity/
    /// scale/alpha so respawned == fresh (PoolContracts).
    /// </summary>
    public sealed class ComponentPool<T> where T : Component, IPoolResettable
    {
        private readonly ObjectPool<T> _pool;
        private readonly Transform _parent;
        private readonly Func<T> _create;
        // InstanceID -> item, for double-release/foreign-release
        // detection beyond ObjectPool's collectionCheck. Pre-sized;
        // steady-state Get/Release does not grow it past maxSize.
        private readonly Dictionary<int, T> _active;
        private bool _shedding;

        public string Name { get; private set; }
        public int MaxSize { get; private set; }
        public int CountActive { get { return _pool.CountActive; } }
        public int CountInactive { get { return _pool.CountInactive; } }
        public int CountAll { get { return _pool.CountAll; } }
        /// <summary>Items destroyed because Release exceeded MaxSize,
        /// plus foreign/double releases refused. Non-zero in a soak
        /// trace means the budget or a release site is wrong.</summary>
        public int OverflowDestroyed { get; private set; }
        public int RefusedReleases { get; private set; }

        /// <param name="create">Factory building one item (inactive,
        /// parented). Called only on Get when idle is empty and
        /// during Prewarm — never in tick steady state once warm.</param>
        public ComponentPool(string name, Transform parent,
            Func<T> create, int defaultCapacity, int maxSize)
        {
            if (create == null) throw new ArgumentNullException("create");
            Name = name;
            _parent = parent;
            _create = create;
            MaxSize = Math.Max(1, maxSize);
            _active = new Dictionary<int, T>(MaxSize);
            bool collectionCheck = Application.isEditor || Debug.isDebugBuild;
            _pool = new ObjectPool<T>(
                CreateItem,
                OnGet,
                OnRelease,
                OnDestroyItem,
                collectionCheck,
                Math.Max(0, defaultCapacity),
                MaxSize);
        }

        private T CreateItem()
        {
            T item = _create();
            if (item == null)
                throw new InvalidOperationException(
                    "pool " + Name + " factory returned null");
            if (_parent != null)
                item.transform.SetParent(_parent, false);
            item.gameObject.SetActive(false);
            return item;
        }

        private void OnGet(T item)
        {
            // Returned inactive on purpose: caller configures sprite/
            // transform/sorting, then activates. No half-configured
            // frame is ever visible.
            _active[item.GetInstanceID()] = item;
        }

        private void OnRelease(T item)
        {
            // Reset contract on release: idle items hold no live
            // state, references, timers or subscriptions.
            item.ResetForPool();
            item.gameObject.SetActive(false);
            if (_parent != null)
                item.transform.SetParent(_parent, false);
        }

        private void OnDestroyItem(T item)
        {
            if (!_shedding) OverflowDestroyed++;
            if (item != null) UnityEngine.Object.Destroy(item.gameObject);
        }

        /// <summary>Build count idle items now (load/sanctuary
        /// boundary), capped at MaxSize. Returns items prewarmed.</summary>
        public int Prewarm(int count)
        {
            if (count > MaxSize) count = MaxSize;
            // Get+Release through the real path so prewarmed items
            // have passed the reset contract exactly once.
            var held = new List<T>(count);
            for (int i = 0; i < count; i++) held.Add(_pool.Get());
            for (int i = 0; i < held.Count; i++) Release(held[i]);
            return held.Count;
        }

        public T Get()
        {
            return _pool.Get();
        }

        /// <summary>Release an item obtained from this pool. Double
        /// or foreign releases are refused (counted, logged in dev)
        /// instead of corrupting the pool.</summary>
        public bool Release(T item)
        {
            if (item == null) { RefusedReleases++; return false; }
            int id = item.GetInstanceID();
            T known;
            if (!_active.TryGetValue(id, out known) || known != item)
            {
                RefusedReleases++;
                if (Application.isEditor || Debug.isDebugBuild)
                    Debug.LogError("[Pool] " + Name
                        + ": double/foreign release refused");
                return false;
            }
            _active.Remove(id);
            _pool.Release(item);
            return true;
        }

        /// <summary>Low-memory shed: destroy idle items, keep active
        /// ones (telegraphs/gameplay feedback are never shed).
        /// Returns idle items destroyed. Call from the low-memory
        /// shed order at a safe boundary, never mid-combat-tick.</summary>
        public int ShedIdle()
        {
            int idle = _pool.CountInactive;
            _shedding = true;
            _pool.Clear(); // destroys inactive via OnDestroyItem
            _shedding = false;
            return idle;
        }
    }
}
