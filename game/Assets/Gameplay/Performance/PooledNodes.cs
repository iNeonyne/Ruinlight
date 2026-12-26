// Pooled render nodes for cell visuals + combat feedback
// (open-world performance ticket). One pooled node replaces one
// `new GameObject + AddComponent<SpriteRenderer/MeshRenderer>` in
// GreyboxLevelBuilder-style building, and Release replaces Destroy
// on cell unload/cancel — the current worst churn (a cell root is
// ~1050-1184 nodes, destroyed and rebuilt on every re-entry).
//
// Ground tiles are deliberately NOT pooled here at 1024/cell:
// pooling them would keep ~10k active renderers in a 3x3 ring and
// still fail MaxActiveRenderers. Ground must merge (Tilemap /
// combined mesh) in the prop-rendering ticket; these pools cover
// prop/shadow/telegraph/damage-number nodes (<=160/cell authored).
//
// Integrator wiring left for the owning tickets (not done here to
// avoid parallel-file conflicts): GreyboxLevelBuilder/WestCellLoader
// obtain nodes from PerformancePoolHost instead of new/Destroy, and
// return a cell's nodes on unload/cancel instead of Destroy(root).
using UnityEngine;
using UnityEngine.Rendering;

namespace Eclipsia.Gameplay.Performance
{
    /// <summary>Pooled GameObject + SpriteRenderer. Reset restores
    /// every field a builder/combat spawn may set, so a respawned
    /// node is indistinguishable from a fresh one.</summary>
    public sealed class PooledSpriteNode : MonoBehaviour,
        IPoolResettable, IPoolStateSnapshot
    {
        public SpriteRenderer Renderer { get; private set; }

        private void Awake()
        {
            Renderer = GetComponent<SpriteRenderer>();
            if (Renderer == null) Renderer = gameObject.AddComponent<SpriteRenderer>();
            ResetForPool();
        }

        public void ResetForPool()
        {
            if (Renderer == null) Renderer = GetComponent<SpriteRenderer>();
            if (Renderer != null)
            {
                Renderer.sprite = null;
                Renderer.color = Color.white;
                Renderer.flipX = false;
                Renderer.flipY = false;
                Renderer.sortingLayerID = 0;
                Renderer.sortingOrder = 0;
                Renderer.sharedMaterial = null;
                Renderer.shadowCastingMode = ShadowCastingMode.Off;
                Renderer.receiveShadows = false;
                Renderer.enabled = true;
            }
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;
            gameObject.name = "pooled_sprite_node";
        }

        public string DescribePoolState()
        {
            SpriteRenderer r = Renderer;
            return "sprite=" + (r != null && r.sprite != null ? r.sprite.name : "null")
                + " color=" + (r != null ? r.color.ToString() : "null")
                + " flip=" + (r != null && r.flipX) + "/" + (r != null && r.flipY)
                + " sort=" + (r != null ? r.sortingLayerID : 0)
                + "/" + (r != null ? r.sortingOrder : 0)
                + " mat=" + (r != null && r.sharedMaterial != null
                    ? r.sharedMaterial.name : "null")
                + " pos=" + transform.localPosition
                + " scale=" + transform.localScale
                + " active=" + gameObject.activeSelf;
        }
    }

    /// <summary>Pooled GameObject + MeshFilter/MeshRenderer for
    /// diamond footprints, fake shadows and cliff faces. The mesh
    /// itself stays owned by the caller's cache (shared, vertex-
    /// coloured); reset only drops the reference, never destroys a
    /// shared mesh. Per-face unique meshes (cliff faces today) must
    /// be destroyed by their owner or moved into the cache — pooling
    /// the node does not fix that leak, it only stops node churn.</summary>
    public sealed class PooledMeshNode : MonoBehaviour,
        IPoolResettable, IPoolStateSnapshot
    {
        public MeshFilter Filter { get; private set; }
        public MeshRenderer Renderer { get; private set; }

        private void Awake()
        {
            Filter = GetComponent<MeshFilter>();
            if (Filter == null) Filter = gameObject.AddComponent<MeshFilter>();
            Renderer = GetComponent<MeshRenderer>();
            if (Renderer == null) Renderer = gameObject.AddComponent<MeshRenderer>();
            ResetForPool();
        }

        public void ResetForPool()
        {
            if (Filter == null) Filter = GetComponent<MeshFilter>();
            if (Renderer == null) Renderer = GetComponent<MeshRenderer>();
            if (Filter != null) Filter.sharedMesh = null;
            if (Renderer != null)
            {
                Renderer.sharedMaterial = null;
                Renderer.sortingLayerID = 0;
                Renderer.sortingOrder = 0;
                Renderer.shadowCastingMode = ShadowCastingMode.Off;
                Renderer.receiveShadows = false;
                Renderer.enabled = true;
            }
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.identity;
            transform.localScale = Vector3.one;
            gameObject.name = "pooled_mesh_node";
        }

        public string DescribePoolState()
        {
            return "mesh=" + (Filter != null && Filter.sharedMesh != null
                    ? Filter.sharedMesh.name : "null")
                + " mat=" + (Renderer != null && Renderer.sharedMaterial != null
                    ? Renderer.sharedMaterial.name : "null")
                + " sort=" + (Renderer != null ? Renderer.sortingLayerID : 0)
                + "/" + (Renderer != null ? Renderer.sortingOrder : 0)
                + " pos=" + transform.localPosition
                + " scale=" + transform.localScale
                + " active=" + gameObject.activeSelf;
        }
    }

    /// <summary>
    /// Persistent pool host: owns the shared node pools, prewarms to
    /// budget at a load/sanctuary boundary, sheds idle cosmetic/cell
    /// nodes on Application.lowMemory (subscribed once). Integrator:
    /// add to the persistent base scene beside StreamingDirector and
    /// call PrewarmAll() behind the loading/sanctuary boundary.
    /// </summary>
    public sealed class PerformancePoolHost : MonoBehaviour
    {
        public ComponentPool<PooledSpriteNode> SpriteNodes { get; private set; }
        public ComponentPool<PooledMeshNode> MeshNodes { get; private set; }
        private bool _lowMemorySubscribed;

        private void Awake()
        {
            SpriteNodes = new ComponentPool<PooledSpriteNode>(
                "sprite_nodes", transform,
                () => new GameObject("pooled_sprite_node")
                    .AddComponent<PooledSpriteNode>(),
                PerformanceBudgets.PoolPrewarmCellPropNodes,
                PerformanceBudgets.PoolMaxSpriteNodes);
            MeshNodes = new ComponentPool<PooledMeshNode>(
                "mesh_nodes", transform,
                () => new GameObject("pooled_mesh_node")
                    .AddComponent<PooledMeshNode>(),
                PerformanceBudgets.PoolPrewarmCellPropNodes,
                PerformanceBudgets.PoolMaxMeshNodes);
            if (!_lowMemorySubscribed)
            {
                Application.lowMemory += OnLowMemory;
                _lowMemorySubscribed = true;
            }
        }

        private void OnDestroy()
        {
            if (_lowMemorySubscribed)
            {
                Application.lowMemory -= OnLowMemory;
                _lowMemorySubscribed = false;
            }
        }

        /// <summary>Prewarm to the cell/encounter budget. Call at
        /// region load / sanctuary, never mid-combat.</summary>
        public void PrewarmAll()
        {
            SpriteNodes.Prewarm(PerformanceBudgets.PoolPrewarmCellPropNodes);
            MeshNodes.Prewarm(PerformanceBudgets.PoolPrewarmCellPropNodes);
        }

        /// <summary>Low-memory shed order (skill): distant-cell
        /// decoration / pooled cosmetic nodes first; active nodes
        /// (telegraphs, hero/enemy feedback) are never shed. No
        /// synchronous unload here — idle-node destroy only; any
        /// Resources.UnloadUnusedAssets belongs at the next
        /// sanctuary/loading boundary, queued by the integrator.</summary>
        private void OnLowMemory()
        {
            int shed = 0;
            if (SpriteNodes != null) shed += SpriteNodes.ShedIdle();
            if (MeshNodes != null) shed += MeshNodes.ShedIdle();
            Debug.Log("[Pool] lowMemory: shed " + shed + " idle nodes");
        }
    }
}
