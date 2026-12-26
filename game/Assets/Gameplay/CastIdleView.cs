using UnityEngine;

namespace Eclipsia.Gameplay
{
    /// <summary>
    /// HD cast marker idle: breathes between ProductionArt character
    /// frames 0/1 (candidate art, south-facing pose set). Attached by
    /// GreyboxLevelBuilder to cast_* props; no placeholder fallback.
    /// </summary>
    public sealed class CastIdleView : MonoBehaviour
    {
        public string CharacterKey;
        private SpriteRenderer _sr;
        private float _phase;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _phase = (GetInstanceID() & 0xff) / 255f * 6.28f;
        }

        private void Update()
        {
            if (_sr == null || string.IsNullOrEmpty(CharacterKey)) return;
            int frame = Mathf.Sin(Time.time * 1.6f + _phase) > 0f ? 1 : 0;
            Sprite s = ProductionArt.Character(CharacterKey, frame);
            if (s != null && _sr.sprite != s) _sr.sprite = s;
        }
    }
}
