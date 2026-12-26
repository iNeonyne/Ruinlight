using Eclipsia.Core;
using Eclipsia.Gameplay;
using UnityEngine;

namespace Eclipsia.Presentation
{
    /// <summary>
    /// PRODUCTION Elyra sprite v2 — improved uploaded design approved by Neonyne 2026-12-26 ("Yes like this"): short white bob, gold halo circlet, red forehead/chest gems, round gold ear units, black/gold segmented armour dress, purple lining, white floating crystal shards (separate layer). Supersedes A3 Cloak Wanderer.
    /// Sheet: rows S,SE,E,NE,N,NW,W,SW; cols idle0,idle1,walk0-3.
    /// Cell 96x128 at 48 PPU, foot pivot (48,112) from top = (0.5, 0.125).
    /// </summary>
    public sealed class ElyraPlaceholderSprite : MonoBehaviour
    {
        private SpriteRenderer _sr;
        private ElyraController _controller;
        private Sprite[,] _frames;
        private Vector3 _lastPos;
        private float _timer;
        private int _frame;

        // 16-facing index (E,ESE,SE,SSE,S,SSW,SW,WSW,W,WNW,NW,NNW,N,NNE,NE,ENE)
        // -> sheet row (S,SE,E,NE,N,NW,W,SW)
        private static readonly int[] RowForFacing =
            { 2, 2, 1, 0, 0, 0, 7, 6, 6, 6, 5, 4, 4, 4, 3, 2 };

        private void Awake() { EnsureInitialized(); }

        public void EnsureInitialized()
        {
            if (_frames != null) return;
            _sr = GetComponent<SpriteRenderer>();
            _controller = GetComponentInParent<ElyraController>();
            var tex = Resources.Load<Texture2D>("Production/elyra_production_sheet");
            if (tex == null) { Debug.LogError("[Elyra] production sheet missing"); return; }
            tex.filterMode = FilterMode.Point;
            _frames = new Sprite[8, 6];
            for (int row = 0; row < 8; row++)
                for (int col = 0; col < 6; col++)
                    _frames[row, col] = Sprite.Create(tex,
                        new Rect(col * 96, tex.height - (row + 1) * 128, 96, 128),
                        new Vector2(0.5f, 0.125f), 48f);
            _lastPos = transform.position;
            _sr.sprite = _frames[0, 0]; // S idle, visible before first Update
            if (_controller != null)
                _sr.sortingOrder = IsoMath.SortingOrder(_controller.GroundPosition,
                    _controller.HeightUnits) + 2;
        }

        private void Update()
        {
            if (_frames == null || _controller == null) return;
            Vector3 pos = transform.position;
            bool moving = (pos - _lastPos).sqrMagnitude > 0.000001f;
            _lastPos = pos;
            _timer += Time.deltaTime;
            float step = moving ? 0.14f : 0.45f;
            if (_timer >= step) { _timer = 0f; _frame++; }
            int row = RowForFacing[Mathf.Clamp(_controller.FacingIndex, 0, 15)];
            int col = moving ? 2 + (_frame % 4) : _frame % 2;
            _sr.sprite = _frames[row, col];
            _sr.sortingOrder = IsoMath.SortingOrder(_controller.GroundPosition,
                    _controller.HeightUnits) + 2;
        }
    }
}
