using System.Collections.Generic;
using UnityEngine;

namespace Eclipsia.Gameplay
{
    /// <summary>
    /// FINAL Ch1 audio hooks: pooled one-shot AudioSources (8 voices,
    /// round-robin, oldest stolen), one looping music source with
    /// ducking under priority SFX (telegraph/resonance/secured).
    /// Limiter note: Unity has no built-in master limiter here, so
    /// the mix is protected by construction - max 8 concurrent
    /// one-shots, per-voice volume cap 0.9, music ducked to 35%
    /// while a priority cue plays; a true DSP limiter (AudioMixer
    /// compressor) is a later mix-pass item, not claimed here.
    /// Clips load from Resources/Production/Audio (byte copies of
    /// Assets/Audio finals). Missing clip = LogError, no placeholder
    /// beep. Created by GreyboxBootstrap; Play() is safe before
    /// creation (logs once, drops the cue).
    /// </summary>
    public sealed class ProductionAudio : MonoBehaviour
    {
        private const int Voices = 8;
        private static ProductionAudio _instance;
        private readonly AudioSource[] _pool = new AudioSource[Voices];
        private readonly Dictionary<string, AudioClip> _clips =
            new Dictionary<string, AudioClip>();
        private AudioSource _music;
        private int _next;
        private float _duckUntil;
        private string _musicKey = "";

        public static ProductionAudio Ensure(Transform parent)
        {
            if (_instance != null) return _instance;
            var go = new GameObject("ProductionAudio");
            if (parent != null) go.transform.SetParent(parent, false);
            _instance = go.AddComponent<ProductionAudio>();
            _instance.Build();
            return _instance;
        }

        private void Build()
        {
            for (int i = 0; i < Voices; i++)
            {
                _pool[i] = gameObject.AddComponent<AudioSource>();
                _pool[i].playOnAwake = false;
                _pool[i].spatialBlend = 0f;
            }
            _music = gameObject.AddComponent<AudioSource>();
            _music.playOnAwake = false;
            _music.loop = true;
            _music.volume = 0.45f;
            _music.spatialBlend = 0f;
        }

        private AudioClip Clip(string key)
        {
            AudioClip clip;
            if (_clips.TryGetValue(key, out clip)) return clip;
            clip = Resources.Load<AudioClip>("Production/Audio/" + key);
            if (clip == null)
                Debug.LogError("[FINAL] audio clip MISSING: " + key
                    + " - no placeholder sound");
            _clips[key] = clip;
            return clip;
        }

        /// <summary>Pooled one-shot. priority=true ducks music.</summary>
        public static void Play(string key, float volume = 0.8f,
                                bool priority = false)
        {
            if (_instance == null) return; // edit-mode capture: silent
            AudioClip clip = _instance.Clip(key);
            if (clip == null) return;
            AudioSource voice = _instance._pool[_instance._next];
            _instance._next = (_instance._next + 1) % Voices;
            voice.Stop();
            voice.clip = clip;
            voice.volume = Mathf.Clamp(volume, 0f, 0.9f);
            voice.Play();
            if (priority)
                _instance._duckUntil = Time.unscaledTime
                    + Mathf.Min(clip.length, 2.5f);
        }

        public static void PlayMusic(string key)
        {
            if (_instance == null || _instance._musicKey == key) return;
            AudioClip clip = _instance.Clip(key);
            if (clip == null) return;
            _instance._musicKey = key;
            _instance._music.clip = clip;
            _instance._music.Play();
        }

        private void Update()
        {
            if (_music == null) return;
            float target = Time.unscaledTime < _duckUntil ? 0.16f : 0.45f;
            _music.volume = Mathf.MoveTowards(_music.volume, target,
                Time.unscaledDeltaTime * 0.8f);
        }

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }
    }
}
