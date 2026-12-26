using System.Collections.Generic;
using UnityEngine;

namespace Eclipsia.Gameplay
{
    /// <summary>
    /// Sanctuary shrine state view (E-04; HD sprite - ProductionArt loads sanctuary_shrine_hd_{state} when present, else the canonical HD sprite, never v3). States:
    /// idle (2/6 candles) before resonance/rest, resonance (6/6 +
    /// bright crystal) while Elyra is in the sanctuary that just
    /// resonated, secured (6/6 + gold halo ring) after rest/secure.
    /// 3-frame candle flicker at ~6 fps: state-file swap plus a
    /// subtle scale/alpha pulse around the builder-authored base
    /// scale (pivot/footprint never change). No placeholder fallback:
    /// a missing frame logs an error and leaves the last candidate frame.
    /// GreyboxLevelBuilder attaches this to every shrine prop;
    /// GreyboxBootstrap drives SetAllState from sanctuary gameplay.
    /// </summary>
    public sealed class ShrineStateView : MonoBehaviour
    {
        private static readonly List<ShrineStateView> All =
            new List<ShrineStateView>();
        private SpriteRenderer _sr;
        private string _state = "idle";
        private float _timer;
        private Vector3 _baseScale;
        private bool _baseScaleCaptured;
        private bool _missingLogged;

        public string State { get { return _state; } }

        public static void SetAllState(string state)
        {
            for (int i = All.Count - 1; i >= 0; i--)
                if (All[i] != null) All[i].SetState(state);
                else All.RemoveAt(i);
        }

        public void SetState(string state)
        {
            if (state != "idle" && state != "resonance"
                && state != "secured") state = "idle";
            if (_state == state) return;
            _state = state;
            Apply(1);
        }

        private void OnEnable()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (!All.Contains(this)) All.Add(this);
            Apply(2);
        }

        private void OnDisable() { All.Remove(this); }

        private void Update()
        {
            _timer += Time.unscaledDeltaTime;
            if (_timer < 0.16f) return;
            _timer = 0f;
            int frame = 1 + (Mathf.FloorToInt(
                Time.unscaledTime / 0.16f) % 3);
            Apply(frame);
        }

        private void Apply(int frame)
        {
            if (_sr == null) _sr = GetComponent<SpriteRenderer>();
            if (_sr == null) return;
            if (!_baseScaleCaptured)
            {
                // Builder sets ShrineScale(HeightUnits) before
                // attaching this view; pulse around that base.
                _baseScale = transform.localScale;
                _baseScaleCaptured = true;
            }
            Sprite sprite = ProductionArt.SanctuaryShrine(_state, frame);
            if (sprite != null) _sr.sprite = sprite;
            else if (!_missingLogged)
            {
                // Apply runs ~6x/s per shrine: log a missing frame once,
                // not as per-frame spam that buries real errors.
                _missingLogged = true;
                Debug.LogError("[CANDIDATE] shrine state frame missing: "
                    + _state + "_f" + frame);
            }
            // Candle flicker: +-1% scale, alpha 0.97..1.0 by frame.
            float pulse = frame == 2 ? 1.01f : frame == 3 ? 0.995f : 1f;
            transform.localScale = new Vector3(
                _baseScale.x * pulse, _baseScale.y * pulse,
                _baseScale.z);
            Color c = _sr.color;
            c.a = frame == 2 ? 1f : frame == 3 ? 0.98f : 0.97f;
            _sr.color = c;
        }
    }
}
