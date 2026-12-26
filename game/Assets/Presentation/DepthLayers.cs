using UnityEngine;

namespace Eclipsia.Presentation
{
    /// <summary>
    /// Depth layers so the greybox never reads flat (Neonyne
    /// 2026-12-26: "make sure the game doesn't feel very flat").
    /// Placeholder silhouettes only, replaced by production art later:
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
            _background = BuildLayer("DepthBackground", -2000,
                new Color(0.16f, 0.15f, 0.22f, 0.85f),
                new Color(0.55f, 0.58f, 0.68f, 0.10f), true);
            _foreground = BuildLayer("DepthForeground", 9000,
                new Color(0.05f, 0.04f, 0.08f, 0.35f),
                new Color(0.05f, 0.04f, 0.08f, 0.0f), false);
        }

        private Transform BuildLayer(string name, int sortingOrder,
            Color silhouette, Color mist, bool isBackground)
        {
            var root = new GameObject(name).transform;
            root.SetParent(transform, false);
            // Deterministic skyline: towers/roofs of varied height.
            float[] xs = { -14f, -10.5f, -7f, -3.5f, 0f, 3.5f, 7f, 10.5f, 14f };
            float[] hs = { 5.5f, 8f, 4.5f, 7f, 5f, 8.5f, 4.8f, 7.4f, 5.8f };
            for (int i = 0; i < xs.Length; i++)
            {
                if (!isBackground && i > 0 && i < xs.Length - 1)
                    continue; // foreground: edges only, centre stays clear
                float h = isBackground ? hs[i] : hs[i] * 0.55f;
                Quad(root, name + "_silhouette_" + i,
                    new Vector3(xs[i], h * 0.5f - 2.5f, 0f),
                    new Vector3(2.6f, h, 1f), silhouette, sortingOrder);
                Quad(root, name + "_roof_" + i,
                    new Vector3(xs[i], h - 2.5f + 0.35f, 0f),
                    new Vector3(1.7f, 0.7f, 1f), silhouette, sortingOrder);
            }
            if (isBackground)
                for (int i = 0; i < 3; i++)
                    Quad(root, name + "_mist_" + i,
                        new Vector3(0f, -1.5f + i * 1.6f, 0f),
                        new Vector3(34f, 1.1f, 1f), mist, sortingOrder + 1);
            return root;
        }

        private static void Quad(Transform parent, string name,
            Vector3 position, Vector3 scale, Color colour, int order)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            go.transform.localScale = scale;
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = Gameplay.GreyboxLevelBuilder.UnitSprite;
            sr.color = colour;
            sr.sortingOrder = order;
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

        private void Snap()
        {
            Vector3 cam = _camera.transform.position;
            _background.position = new Vector3(cam.x, cam.y + 1.5f, 0f);
            _foreground.position = new Vector3(cam.x, cam.y - 1f, 0f);
        }
    }
}
