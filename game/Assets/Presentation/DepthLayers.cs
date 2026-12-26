using UnityEngine;

namespace Eclipsia.Presentation
{
    /// <summary>
    /// Depth layers so the greybox never reads flat (Neonyne
    /// 2026-12-26: "make sure the game doesn't feel very flat").
    /// HD candidate sprites (skyline + corner occluders):
    ///  - Background (sorting -2000, parallax 0.35): distant ruined
    ///    towers/roofs + mist bands, low contrast, behind everything.
    ///  - Foreground (sorting 9000, parallax 1.12): sparse dark
    ///    occluders pinned to screen corners/edges only, low alpha,
    ///    never covering centre gameplay, telegraphs or HUD.
    /// Parallax is camera-relative: layers follow the camera at a
    /// fraction/multiple of its travel, so walking gives real depth
    /// separation between background, playfield and foreground.
    /// </summary>
    public sealed class DepthLayers : MonoBehaviour
    {
        private Transform _background;
        private Transform _foreground;
        private Camera _camera;
        private Vector3 _lastCameraPos;

        private void Awake()
        {
            _background = BuildLayer("DepthBackground", -950, true);
            _foreground = BuildLayer("DepthForeground", 9000, false);
            _camera = Camera.main;
            if (_camera != null)
            {
                _lastCameraPos = _camera.transform.position;
                Snap();
            }
        }

        private Transform BuildLayer(string name, int sortingOrder,
                                     bool isBackground)
        {
            var root = new GameObject(name).transform;
            root.SetParent(transform, false);
            // HD candidate sprites (NO-PLACEHOLDERS pass): ruined
            // skyline behind, corner occluders in front. Scaled to
            // cover the camera width; never centre gameplay.
            var go = new GameObject(name + "_sprite");
            go.transform.SetParent(root, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = isBackground
                ? Gameplay.ProductionArt.DepthSkyline()
                : Gameplay.ProductionArt.DepthForeground();
            if (sr.sprite == null)
                Debug.LogError("[CANDIDATE] depth sprite MISSING: "
                    + name + " - no placeholder fallback");
            sr.sortingOrder = sortingOrder;
            sr.color = isBackground
                ? new Color(0.62f, 0.68f, 0.95f, 0.55f)
                : new Color(0.55f, 0.58f, 0.80f, 1f);
            go.transform.localScale = isBackground
                ? new Vector3(4.4f, 2.2f, 1f)
                : new Vector3(4.4f, 2.6f, 1f);
            // Skyline base in the upper third (distant ruins over
            // the far ground, mist at its foot); foreground corner
            // occluders anchored to the bottom corners only.
            go.transform.localPosition = isBackground
                ? new Vector3(0f, 3.9f, 0f)
                : new Vector3(0f, -2.6f, 0f);
            if (isBackground)
            {
                // Mist band over the skyline base.
                var mist = new GameObject(name + "_mist");
                mist.transform.SetParent(root, false);
                mist.transform.localPosition = new Vector3(0f, 4.1f, 0f);
                mist.transform.localScale = new Vector3(36f, 1.4f, 1f);
                var msr = mist.AddComponent<SpriteRenderer>();
                msr.sprite = Gameplay.GreyboxLevelBuilder.UnitSprite;
                msr.color = new Color(0.55f, 0.58f, 0.68f, 0.10f);
                msr.sortingOrder = sortingOrder + 1;
            }
            return root;
        }

        private void LateUpdate()
        {
            if (_camera == null)
            {
                _camera = Camera.main;
                if (_camera == null) return;
                _lastCameraPos = _camera.transform.position;
                Snap();
                return;
            }
            Vector3 cam = _camera.transform.position;
            Vector3 delta = cam - _lastCameraPos;
            _lastCameraPos = cam;
            if (delta.sqrMagnitude < 0.000001f) return;
            // Background lags (moves less than camera travel is
            // cancelled), foreground leads. Snap on big jumps
            // (respawn/fast travel) instead of smearing layers.
            if (delta.sqrMagnitude > 25f) { Snap(); return; }
            _background.position += new Vector3(
                delta.x * 0.65f, delta.y * 0.65f, 0f);
            _foreground.position += new Vector3(
                delta.x * -0.12f, delta.y * -0.12f, 0f);
        }

        /// <summary>Re-anchor both layers to the current camera
        /// (teleport/respawn/capture framing).</summary>
        public void SnapToCamera()
        {
            // Edit-mode capture adds this component without Awake.
            if (_background == null)
                _background = BuildLayer("DepthBackground", -950, true);
            if (_foreground == null)
                _foreground = BuildLayer("DepthForeground", 9000, false);
            if (_camera == null) _camera = Camera.main;
            if (_camera == null) return;
            _lastCameraPos = _camera.transform.position;
            Snap();
        }

        private void Snap()
        {
            Vector3 cam = _camera.transform.position;
            _background.position = new Vector3(cam.x, cam.y + 1.5f, 0f);
            _foreground.position = new Vector3(cam.x, cam.y - 1f, 0f);
        }
    }
}
