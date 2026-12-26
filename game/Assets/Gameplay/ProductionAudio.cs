using System.Collections.Generic;
using UnityEngine;

namespace Eclipsia.Gameplay
{
    /// <summary>
    /// Ch1 audio hooks (production CANDIDATE, not final: Neonyne
    /// listening verdict + POCO mix test still pending, see
    /// Docs/CH1-AUDIO-AUDIT.md). No voice acting; dialogue is text.
    ///
    /// - Pooled one-shots: 12 voices, round-robin. Non-priority cues
    ///   use voices 0..8; priority cues (telegraphs, player hurt,
    ///   death, resonance) may also use reserved voices 9..11, so a
    ///   footstep/UI flood can never steal a telegraph voice.
    /// - Music: two looping sources crossfaded over one bar
    ///   (72 BPM = 3.333 s, registry crossfade rule); same-key
    ///   PlayMusic is a no-op, never a restart.
    /// - Ambience: one looping source, 2 s crossfade on change.
    /// - Ducking: priority SFX duck music+ambience to 35% for the
    ///   cue length (max 2.5 s); open dialogue ducks to 55%
    ///   (SetDialogueDuck). Combined duck is the minimum.
    /// - Limiter note: Unity has no built-in master limiter here, so
    ///   the mix is protected by construction - voice cap, per-voice
    ///   volume cap 0.9, music base 0.45, priority ducking. A true
    ///   DSP limiter (AudioMixer compressor) is a later mix-pass
    ///   item, not claimed here.
    /// - Volumes are perceptual (squared) 0..1 sliders for a future
    ///   settings screen; no settings UI exists yet.
    /// Clips load from Resources/Production/Audio (byte copies of
    /// Assets/Audio candidates, checked by Tools/validate_audio.py).
    /// Missing clip = LogError once, no placeholder beep. Created by
    /// GreyboxBootstrap; Play() before creation drops the cue.
    /// </summary>
    public sealed class ProductionAudio : MonoBehaviour
    {
        private const int Voices = 12;
        private const int ReservedVoices = 3; // priority-only tail
        private const float MusicBase = 0.45f;
        private const float AmbienceBase = 0.5f;
        private const float PriorityDuck = 0.35f;
        private const float DialogueDuck = 0.55f;
        private const float BarSeconds = 240f / 72f; // 1 bar, 72 BPM

        private static ProductionAudio _instance;
        private readonly AudioSource[] _pool = new AudioSource[Voices];
        private readonly Dictionary<string, AudioClip> _clips =
            new Dictionary<string, AudioClip>();
        private AudioSource _musicA, _musicB, _ambienceA, _ambienceB;
        private bool _ambienceOnA = true;
        private bool _musicOnA = true;
        private float _musicFade;          // 0..1 progress to active
        private float _musicFadeSeconds = BarSeconds;
        private float _ambienceFade = 1f;
        private string _ambienceFromKey = "";
        private int _next, _nextPriority;
        private float _duckUntil;
        private bool _dialogueDuck;
        private string _musicKey = "";
        private string _ambienceKey = "";

        public static float MusicVolume = 1f;
        public static float SfxVolume = 1f;
        public static float AmbienceVolume = 1f;
        public static string CurrentMusicKey
        {
            get { return _instance != null ? _instance._musicKey : ""; }
        }
        public static string CurrentAmbienceKey
        {
            get { return _instance != null ? _instance._ambienceKey : ""; }
        }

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
                _pool[i] = MakeSource(false);
            _musicA = MakeSource(true);
            _musicB = MakeSource(true);
            _ambienceA = MakeSource(true);
            _ambienceB = MakeSource(true);
        }

        private AudioSource MakeSource(bool loop)
        {
            var s = gameObject.AddComponent<AudioSource>();
            s.playOnAwake = false;
            s.loop = loop;
            s.spatialBlend = 0f;
            s.volume = 0f;
            return s;
        }

        private AudioClip Clip(string key)
        {
            AudioClip clip;
            if (_clips.TryGetValue(key, out clip)) return clip;
            clip = Resources.Load<AudioClip>("Production/Audio/" + key);
            if (clip == null)
                Debug.LogError("[audio-candidate] clip MISSING: " + key
                    + " - no placeholder sound");
            _clips[key] = clip;
            return clip;
        }

        /// <summary>Pooled one-shot. priority=true ducks music and
        /// may use reserved voices. pitchJitter is +/- fraction.</summary>
        public static void Play(string key, float volume = 0.8f,
                                bool priority = false,
                                float pitchJitter = 0f)
        {
            if (_instance == null) return; // edit-mode capture: silent
            AudioClip clip = _instance.Clip(key);
            if (clip == null) return;
            AudioSource voice;
            if (priority)
            {
                voice = _instance._pool[_instance._nextPriority];
                _instance._nextPriority =
                    (_instance._nextPriority + 1) % Voices;
            }
            else
            {
                voice = _instance._pool[_instance._next];
                _instance._next =
                    (_instance._next + 1) % (Voices - ReservedVoices);
            }
            voice.Stop();
            voice.clip = clip;
            voice.pitch = pitchJitter > 0f
                ? 1f + Random.Range(-pitchJitter, pitchJitter) : 1f;
            voice.volume = Mathf.Clamp(volume, 0f, 0.9f)
                * Perceptual(SfxVolume);
            voice.Play();
            if (priority)
                _instance._duckUntil = Time.unscaledTime
                    + Mathf.Min(clip.length, 2.5f);
        }

        /// <summary>Play baseKey_1..baseKey_count, rotating takes so
        /// repeats do not fatigue (footsteps, swings, hits, dash).</summary>
        public static void PlayVariant(string baseKey, int count,
                                       float volume = 0.8f,
                                       bool priority = false)
        {
            if (_instance == null || count < 1) return;
            int take = _instance._variantCursor % count + 1;
            _instance._variantCursor++;
            Play(baseKey + "_" + take, volume, priority, 0.03f);
        }
        private int _variantCursor;

        public static void PlayMusic(string key)
        {
            PlayMusic(key, BarSeconds);
        }

        public static void PlayMusic(string key, float fadeSeconds)
        {
            if (_instance == null || _instance._musicKey == key) return;
            AudioClip clip = _instance.Clip(key);
            if (clip == null) return;
            _instance._musicKey = key;
            _instance._musicOnA = !_instance._musicOnA;
            AudioSource next = _instance._musicOnA
                ? _instance._musicA : _instance._musicB;
            next.clip = clip;
            next.volume = 0f;
            next.Play();
            _instance._musicFade = 0f;
            _instance._musicFadeSeconds = Mathf.Max(0.05f, fadeSeconds);
        }

        public static void StopMusic()
        {
            if (_instance == null) return;
            _instance._musicKey = "";
            _instance._musicA.Stop();
            _instance._musicB.Stop();
        }

        public static void PlayAmbience(string key)
        {
            if (_instance == null || _instance._ambienceKey == key)
                return;
            AudioClip clip = _instance.Clip(key);
            if (clip == null) return;
            _instance._ambienceFromKey = _instance._ambienceKey;
            _instance._ambienceKey = key;
            _instance._ambienceOnA = !_instance._ambienceOnA;
            AudioSource next = _instance._ambienceOnA
                ? _instance._ambienceA : _instance._ambienceB;
            next.clip = clip;
            next.volume = 0f;
            next.Play();
            _instance._ambienceFade = 0f;
        }

        public static void StopAmbience()
        {
            if (_instance == null) return;
            _instance._ambienceKey = "";
            _instance._ambienceA.Stop();
            _instance._ambienceB.Stop();
        }

        /// <summary>Text dialogue open: music/ambience to 55%.</summary>
        public static void SetDialogueDuck(bool open)
        {
            if (_instance != null) _instance._dialogueDuck = open;
        }

        private static float Perceptual(float v)
        {
            v = Mathf.Clamp01(v);
            return v * v;
        }

        private void Update()
        {
            if (_musicA == null) return;
            float dt = Time.unscaledDeltaTime;
            float duck = 1f;
            if (Time.unscaledTime < _duckUntil)
                duck = Mathf.Min(duck, PriorityDuck);
            if (_dialogueDuck) duck = Mathf.Min(duck, DialogueDuck);

            // Music crossfade (equal-power-ish via sqrt curves).
            if (_musicFade < 1f)
                _musicFade = Mathf.Min(1f,
                    _musicFade + dt / _musicFadeSeconds);
            float musicLevel = MusicBase * Perceptual(MusicVolume) * duck;
            AudioSource active = _musicOnA ? _musicA : _musicB;
            AudioSource fading = _musicOnA ? _musicB : _musicA;
            float targetActive = musicLevel * Mathf.Sqrt(_musicFade);
            float targetFading =
                musicLevel * Mathf.Sqrt(1f - _musicFade);
            // Fast attack on duck, slower release: MoveTowards rates.
            active.volume = Move(active.volume, targetActive, dt);
            fading.volume = Move(fading.volume, targetFading, dt);
            if (_musicFade >= 1f && fading.isPlaying
                && fading.volume <= 0.001f)
                fading.Stop();

            if (_ambienceFade < 1f)
                _ambienceFade = Mathf.Min(1f, _ambienceFade + dt / 2f);
            float ambLevel = _ambienceKey == "" ? 0f
                : AmbienceBase * Perceptual(AmbienceVolume) * duck;
            AudioSource ambActive = _ambienceOnA ? _ambienceA : _ambienceB;
            AudioSource ambFading = _ambienceOnA ? _ambienceB : _ambienceA;
            ambActive.volume = Move(ambActive.volume,
                ambLevel * Mathf.Sqrt(_ambienceFade), dt);
            ambFading.volume = Move(ambFading.volume,
                ambLevel * Mathf.Sqrt(1f - _ambienceFade), dt);
            if (_ambienceFade >= 1f && ambFading.isPlaying
                && ambFading.volume <= 0.001f)
                ambFading.Stop();
        }

        private static float Move(float current, float target, float dt)
        {
            float rate = target < current ? 2.5f : 0.8f; // duck fast
            return Mathf.MoveTowards(current, target, dt * rate);
        }

        private void OnApplicationPause(bool paused)
        {
            AudioListener.pause = paused;
        }

        private void OnDestroy()
        {
            if (_instance == this) _instance = null;
        }
    }
}
