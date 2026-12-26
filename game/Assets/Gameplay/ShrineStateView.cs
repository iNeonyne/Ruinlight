using System.Collections.Generic;
using UnityEngine;

namespace Eclipsia.Gameplay
{
    /// <summary>
    /// Tracks the gameplay state of every sanctuary shrine (E-04).
    /// The current HD shrine is one static 354x512 sprite; it has no
    /// authored idle/resonance/secured variants or candle-flicker frames.
    /// State changes are retained for gameplay/UI consumers, but this
    /// component deliberately does not pretend to animate an identical
    /// sprite. Add state-specific visuals only with a complete, validated
    /// HD variant set. The shrine never falls back to placeholder art.
    /// </summary>
    public sealed class ShrineStateView : MonoBehaviour
    {
        private static readonly List<ShrineStateView> All =
            new List<ShrineStateView>();
        private SpriteRenderer _sr;
        private string _state = "idle";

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
            Apply();
        }

        private void OnEnable()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (!All.Contains(this)) All.Add(this);
            Apply();
        }

        private void OnDisable() { All.Remove(this); }

        private void Apply()
        {
            if (_sr == null) _sr = GetComponent<SpriteRenderer>();
            if (_sr == null) return;
            Sprite sprite = ProductionArt.SanctuaryShrine();
            if (sprite != null) _sr.sprite = sprite;
            else Debug.LogError("[FINAL] HD shrine sprite missing; "
                + "retaining the current renderer sprite.");
        }
    }
}