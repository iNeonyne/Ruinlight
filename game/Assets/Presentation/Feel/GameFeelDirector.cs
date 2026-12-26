// Game-feel director: one presentation bundle per real state event
// (trauma shake + edge flash + synced cue from GameFeelRules), pooled
// damage numbers, moment banners (sanctuary / boss / resonance) and
// fade transitions. Presentation only: never touches the 60 Hz sim,
// input buffer, telegraph fairness or collision bodies; shake is an
// additive camera offset applied last (GreyboxCamera.ShakeOffset),
// flash/banner/numbers draw under the touch HUD, fades draw over all.
// Everything runs on unscaled time so hitstop freezes and slow-mo
// never stall the settle, and ResetFeel restores rest state on
// respawn/scene change/disable (design-specs overlap/restore rule).
// IMGUI like TouchHud: no new dependencies, zero steady-state alloc
// (fixed pools, cached styles/texture, text only on spawn).
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Gameplay;
using UnityEngine;

namespace Eclipsia.Presentation.Feel
{
    public enum DamageNumberKind { Enemy = 0, Boss = 1, Player = 2 }

    public sealed class GameFeelDirector : MonoBehaviour
    {
        // Accessibility hooks (settings UI is a later ticket; defaults
        // are full feel). ShakeScale 0..1, ReduceFlash tints instead.
        public float ShakeScale = 1f;
        public bool ReduceFlash;

        private GreyboxCamera _camera;
        private double _trauma;
        private float _shakeSeed;

        private Color _flashColour = Color.white;
        private float _flashAlpha;
        private float _flashUntil;
        private float _lastLargeFlashAt = -10f;

        private string _bannerTitle = "";
        private string _bannerSub = "";
        private Color _bannerColour = Color.white;
        private float _bannerStart;
        private float _bannerSeconds;

        private float _fadeAlpha = 1f;   // boot starts black, fades in
        private float _fadeTarget = 1f;
        private float _fadeRate = 10f;   // alpha per second

        private struct Number
        {
            public bool Active;
            public Vector3 World;
            public string Text;
            public float BornAt;
            public float Emphasis;
            public DamageNumberKind Kind;
        }
        private readonly Number[] _numbers =
            new Number[GameFeelRules.MaxDamageNumbers];
        private int _numberCursor;

        private Texture2D _white;
        private GUIStyle _bannerStyle;
        private GUIStyle _bannerSubStyle;
        private GUIStyle _numberStyle;
        private float _styledHeight = -1f;

        public void Initialise(GreyboxCamera camera)
        {
            _camera = camera;
            _shakeSeed = Random.value * 100f;
            FadeIn((float)GameFeelRules.BootFadeInSeconds);
        }

        /// <summary>Fire the whole bundle for one event on this frame:
        /// trauma + flash + the synced cue (if this table owns it).
        /// Contact-point cues (blade hit, player hurt, sanctuary heal)
        /// stay with the integrator caller so nothing double-fires.</summary>
        public void PlayEvent(FeelEvent e)
        {
            float now = Time.unscaledTime;
            _trauma = GameFeelRules.AddTrauma(_trauma, e);
            double alpha = GameFeelRules.FlashAlpha(
                e, now - _lastLargeFlashAt, ReduceFlash);
            if (alpha > 0.0)
            {
                if (GameFeelRules.IsLargeFlash(e)) _lastLargeFlashAt = now;
                _flashColour = FlashColourFor(e);
                _flashAlpha = Mathf.Max(_flashAlpha, (float)alpha);
                _flashUntil = now + (float)GameFeelRules.FlashSeconds;
            }
            string cue = GameFeelRules.AudioCueFor(e);
            if (cue.Length > 0)
                ProductionAudio.Play(cue, GameFeelRules.AudioCueVolume(e),
                                     GameFeelRules.AudioCuePriority(e));
        }

        private static Color FlashColourFor(FeelEvent e)
        {
            switch (e)
            {
                case FeelEvent.PlayerHurt:
                case FeelEvent.PlayerHeavyHurt:
                case FeelEvent.Death:
                    return new Color(0.85f, 0.10f, 0.16f); // core red
                case FeelEvent.SanctuaryRest:
                case FeelEvent.Resonance:
                    return new Color(1f, 0.85f, 0.45f);    // soft gold
                case FeelEvent.BossIntro:
                case FeelEvent.BossPhase:
                    return new Color(0.42f, 0.16f, 0.72f); // corruption
                default:
                    return new Color(1f, 0.96f, 0.90f);    // white/hot
            }
        }

        /// <summary>Moment banner (boss intro/defeat, sanctuary,
        /// resonance): ease-out in, hold, fade out. Text, not colour
        /// alone; sits in the top third, never over touch buttons.</summary>
        public void ShowBanner(string title, string subtitle,
                               float seconds, Color colour)
        {
            _bannerTitle = title ?? "";
            _bannerSub = subtitle ?? "";
            _bannerColour = colour;
            _bannerStart = Time.unscaledTime;
            _bannerSeconds = Mathf.Max(0.5f, seconds);
        }

        public void FadeToBlack(float seconds)
        {
            _fadeTarget = 1f;
            _fadeRate = 1f / Mathf.Max(0.05f, seconds);
        }

        public void FadeIn(float seconds)
        {
            _fadeTarget = 0f;
            _fadeRate = 1f / Mathf.Max(0.05f, seconds);
        }

        /// <summary>Pooled damage number at a world position. Called
        /// when HP actually drops (same frame as the body flash), so
        /// number/flash/hitstop/SFX land together at the contact.</summary>
        public void SpawnDamageNumber(Vector3 world, double amount,
                                      double maxHp, DamageNumberKind kind)
        {
            if (amount < 0.5) return;
            int slot = _numberCursor;
            _numberCursor = (_numberCursor + 1) % _numbers.Length;
            _numbers[slot] = new Number
            {
                Active = true,
                World = world,
                Text = (kind == DamageNumberKind.Player ? "-" : "")
                    + Mathf.RoundToInt((float)amount),
                BornAt = Time.unscaledTime,
                Emphasis = (float)GameFeelRules.DamageEmphasis(amount, maxHp),
                Kind = kind,
            };
        }

        /// <summary>Telegraph tint: alpha densifies + edge pulse
        /// brightens toward lock. Footprint/scale untouched, so the
        /// drawn area stays the true hit area at every progress.</summary>
        public static Color TelegraphTint(float progress)
        {
            double pulse = GameFeelRules.TelegraphEdgePulse(
                progress, Time.unscaledTime);
            float bright = GameFeelRules.TelegraphLocked(progress)
                ? 1f : 0.82f + 0.18f * (float)pulse;
            float alpha = (float)GameFeelRules.TelegraphAlpha(progress);
            return new Color(bright, bright, bright, alpha);
        }

        /// <summary>Restore rest state: trauma/flash/banner cleared,
        /// camera recentred. Fade is the caller's transition.</summary>
        public void ResetFeel()
        {
            _trauma = 0.0;
            _flashAlpha = 0f;
            _bannerTitle = "";
            for (int i = 0; i < _numbers.Length; i++)
                _numbers[i].Active = false;
            if (_camera != null) _camera.ShakeOffset = Vec2.Zero;
        }

        private void OnDisable() { ResetFeel(); }

        private void Update()
        {
            float dt = Time.unscaledDeltaTime;
            float now = Time.unscaledTime;
            _trauma = GameFeelRules.DecayTrauma(_trauma, dt);
            if (_camera != null)
            {
                double amp = GameFeelRules.ShakeAmplitude(_trauma, ShakeScale);
                if (amp <= 0.0001)
                {
                    _camera.ShakeOffset = Vec2.Zero;
                }
                else
                {
                    // Smooth high-frequency wander, not white noise:
                    // readable telegraphs, no strobing at 120 FPS.
                    float t = now * 55f + _shakeSeed;
                    _camera.ShakeOffset = new Vec2(
                        (float)(amp * (Mathf.Sin(t * 1.13f)
                                       + 0.5f * Mathf.Sin(t * 2.71f)) / 1.5),
                        (float)(amp * (Mathf.Cos(t * 0.97f)
                                       + 0.5f * Mathf.Sin(t * 2.33f)) / 1.5));
                }
            }
            if (now >= _flashUntil) _flashAlpha = 0f;
            _fadeAlpha = Mathf.MoveTowards(_fadeAlpha, _fadeTarget,
                                           _fadeRate * dt);
        }

        private void OnGUI()
        {
            EnsureResources();
            float now = Time.unscaledTime;
            float w = Screen.width, h = Screen.height;

            // Edge flash under the HUD (depth > 0 draws behind).
            if (_flashAlpha > 0.003f)
            {
                GUI.depth = 20;
                float remain = Mathf.Clamp01(
                    (_flashUntil - now) / (float)GameFeelRules.FlashSeconds);
                float a = _flashAlpha * remain;
                float band = h * 0.10f;
                DrawRect(new Rect(0, 0, w, band), WithAlpha(_flashColour, a));
                DrawRect(new Rect(0, h - band, w, band), WithAlpha(_flashColour, a));
                DrawRect(new Rect(0, 0, band, h), WithAlpha(_flashColour, a * 0.8f));
                DrawRect(new Rect(w - band, 0, band, h), WithAlpha(_flashColour, a * 0.8f));
                // Faint centre wash only for the biggest moments.
                if (_flashAlpha > 0.6f)
                    DrawRect(new Rect(0, 0, w, h),
                             WithAlpha(_flashColour, a * 0.18f));
            }

            DrawNumbers(now, h);
            DrawBanner(now, w, h);

            // Transition fade over everything, HUD included.
            if (_fadeAlpha > 0.003f)
            {
                GUI.depth = -20;
                DrawRect(new Rect(0, 0, w, h),
                         new Color(0.02f, 0.015f, 0.04f, _fadeAlpha));
            }
            GUI.depth = 0;
            GUI.color = Color.white;
        }

        private void DrawNumbers(float now, float screenH)
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            GUI.depth = 10;
            for (int i = 0; i < _numbers.Length; i++)
            {
                Number n = _numbers[i];
                if (!n.Active) continue;
                float age = now - n.BornAt;
                float life = (float)GameFeelRules.DamageNumberLifeSeconds;
                if (age >= life) { _numbers[i].Active = false; continue; }
                float t = age / life;
                Vector3 world = n.World + Vector3.up
                    * (float)(GameFeelRules.DamageNumberRiseUnits
                              * (1f - (1f - t) * (1f - t))); // ease-out rise
                Vector3 sp = cam.WorldToScreenPoint(world);
                if (sp.z < 0f) continue;
                float pop = t < 0.15f ? 0.7f + 2f * t : 1f; // overshoot in
                int size = Mathf.RoundToInt(screenH
                    * (0.028f + 0.020f * n.Emphasis) * pop);
                _numberStyle.fontSize = Mathf.Max(12, size);
                Color c = n.Kind == DamageNumberKind.Player
                    ? new Color(1f, 0.42f, 0.42f)
                    : n.Kind == DamageNumberKind.Boss
                        ? new Color(1f, 0.85f, 0.45f)
                        : new Color(0.96f, 0.94f, 1f);
                c.a = t < 0.6f ? 1f : 1f - (t - 0.6f) / 0.4f;
                var rect = new Rect(sp.x - 60f, Screen.height - sp.y - 20f,
                                    120f, 40f);
                GUI.color = new Color(0.05f, 0.03f, 0.09f, c.a * 0.9f);
                GUI.Label(new Rect(rect.x + 2f, rect.y + 2f, rect.width,
                                   rect.height), n.Text, _numberStyle);
                GUI.color = c;
                GUI.Label(rect, n.Text, _numberStyle);
            }
        }

        private void DrawBanner(float now, float w, float h)
        {
            if (_bannerTitle.Length == 0) return;
            float age = now - _bannerStart;
            if (age >= _bannerSeconds) { _bannerTitle = ""; return; }
            float fadeIn = (float)GameFeelRules.BannerFadeInSeconds;
            float fadeOut = (float)GameFeelRules.BannerFadeOutSeconds;
            float alpha = age < fadeIn ? age / fadeIn
                : age > _bannerSeconds - fadeOut
                    ? (_bannerSeconds - age) / fadeOut : 1f;
            alpha = Mathf.Clamp01(alpha);
            float slide = (1f - alpha) * h * 0.02f; // ease-out settle
            GUI.depth = 10;
            // Dim band behind the title so it reads on bright marble
            // and dark battlefield alike.
            DrawRect(new Rect(0, h * 0.16f + slide, w, h * 0.16f),
                     new Color(0.04f, 0.03f, 0.08f, 0.55f * alpha));
            DrawRect(new Rect(w * 0.5f - w * 0.16f, h * 0.16f + slide,
                              w * 0.32f, 3f),
                     WithAlpha(_bannerColour, alpha));
            var title = new Rect(0, h * 0.175f + slide, w, h * 0.09f);
            GUI.color = new Color(0f, 0f, 0f, 0.85f * alpha);
            GUI.Label(new Rect(title.x + 3f, title.y + 3f, title.width,
                               title.height), _bannerTitle, _bannerStyle);
            GUI.color = WithAlpha(_bannerColour, alpha);
            GUI.Label(title, _bannerTitle, _bannerStyle);
            if (_bannerSub.Length > 0)
            {
                GUI.color = new Color(0.92f, 0.90f, 0.96f, alpha);
                GUI.Label(new Rect(0, h * 0.262f + slide, w, h * 0.05f),
                          _bannerSub, _bannerSubStyle);
            }
        }

        private static Color WithAlpha(Color c, float a)
        {
            c.a = Mathf.Clamp01(a);
            return c;
        }

        private void DrawRect(Rect rect, Color colour)
        {
            GUI.color = colour;
            GUI.DrawTexture(rect, _white);
        }

        private void EnsureResources()
        {
            if (_white == null)
            {
                _white = new Texture2D(1, 1);
                _white.SetPixel(0, 0, Color.white);
                _white.Apply();
            }
            float h = Screen.height;
            if (_bannerStyle != null && Mathf.Abs(h - _styledHeight) < 1f)
                return;
            _styledHeight = h;
            _bannerStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
                fontSize = Mathf.Max(22, Mathf.RoundToInt(h * 0.055f)),
            };
            _bannerSubStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontSize = Mathf.Max(13, Mathf.RoundToInt(h * 0.026f)),
            };
            _numberStyle = new GUIStyle(GUI.skin.label)
            {
                alignment = TextAnchor.MiddleCenter,
                fontStyle = FontStyle.Bold,
            };
        }
    }
}
