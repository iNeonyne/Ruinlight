// Environmental animation view (bible-gap ticket 3/5): renders the
// pure EnvAnimation profiles over existing environment/ambient
// sprites. Self-installs after scene load when the Ch1 candidate
// integration is present, so no bootstrap/scene wiring is touched
// (disjoint-files rule); Register() is the explicit API for future
// authored placement.
//
// Sorting-safe by construction: this component NEVER writes
// sortingOrder/sortingLayer, never moves a prop's foot anchor
// (foliage rotates about the foot pivot, crystal/torch scale about
// it, mote drift is <=0.05u and alpha-led), and restores the exact
// base transform/alpha on disable. Frame-swap ambient VFX stays
// owned by CandidateIntegrationView; authored *_sway frames are
// skipped so a prop never gets two sway systems. No particles are
// spawned: dust/leaves/steam reuse the existing ambient sprites
// under the EnvAnimation particle sub-budget. Candidate, not final.
using System.Collections.Generic;
using Eclipsia.Gameplay.Environment;
using UnityEngine;

namespace Eclipsia.Presentation.Environment
{
    public sealed class EnvAnimationView : MonoBehaviour
    {
        private sealed class Driver
        {
            public SpriteRenderer Renderer;
            public EnvAnimKind Kind;
            public float Phase;
            public Vector3 BasePos;
            public Quaternion BaseRot;
            public Vector3 BaseScale;
            public float BaseAlpha;
            public float LastWrittenAlpha;
            public float NextUpdate;
        }

        private readonly List<Driver> _drivers = new List<Driver>();
        private readonly HashSet<int> _registered = new HashSet<int>();
        private float _nextScan;
        private bool _logged;

        [RuntimeInitializeOnLoadMethod(
            RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoInstall()
        {
            if (FindFirstObjectByType<EnvAnimationView>() != null) return;
            if (FindFirstObjectByType<CandidateIntegrationView>() == null)
                return;   // menus/capture scenes: nothing to animate
            new GameObject("EnvAnimation")
                .AddComponent<EnvAnimationView>();
        }

        /// <summary>Explicit registration for authored placement.
        /// Returns false when the driver cap is full (restraint:
        /// extra ambience is dropped, never queued).</summary>
        public bool Register(SpriteRenderer renderer, EnvAnimKind kind,
            string stableId)
        {
            if (renderer == null || _drivers.Count >= EnvAnimation.MaxDrivers)
                return false;
            if (!_registered.Add(renderer.GetInstanceID())) return false;
            Transform t = renderer.transform;
            _drivers.Add(new Driver
            {
                Renderer = renderer,
                Kind = kind,
                Phase = EnvAnimation.PhaseFor(
                    stableId ?? renderer.gameObject.name),
                BasePos = t.localPosition,
                BaseRot = t.localRotation,
                BaseScale = t.localScale,
                BaseAlpha = renderer.color.a,
                LastWrittenAlpha = renderer.color.a,
                NextUpdate = 0f,
            });
            return true;
        }

        public int DriverCount { get { return _drivers.Count; } }

        private void Scan()
        {
            SpriteRenderer[] all =
                FindObjectsByType<SpriteRenderer>(
                    FindObjectsSortMode.None);
            int added = 0;
            for (int i = 0; i < all.Length; i++)
            {
                SpriteRenderer sr = all[i];
                if (sr == null || sr.sprite == null) continue;
                string name = sr.sprite.name;
                // Authored sway frames own their motion already.
                if (name.Contains("_sway")) continue;
                EnvAnimKind? kind = EnvAnimation.Classify(name);
                if (kind == null) continue;
                if (Register(sr, kind.Value, sr.gameObject.name))
                    added++;
                if (_drivers.Count >= EnvAnimation.MaxDrivers) break;
            }
            if (!_logged && _drivers.Count > 0)
            {
                _logged = true;
                Debug.Log("[EnvAnimation] " + _drivers.Count
                    + " restrained env drivers (candidate; sorting "
                    + "untouched, particle sub-budget "
                    + EnvAnimation.MaxEnvParticles + ")");
            }
            else if (added > 0)
            {
                Debug.Log("[EnvAnimation] +" + added + " drivers ("
                    + _drivers.Count + " total)");
            }
        }

        private void Update()
        {
            float now = Time.unscaledTime;
            if (now >= _nextScan)
            {
                _nextScan = now + 2f;   // streamed cells bring new props
                Scan();
            }
            for (int i = _drivers.Count - 1; i >= 0; i--)
            {
                Driver d = _drivers[i];
                if (d.Renderer == null)
                {
                    _drivers.RemoveAt(i);
                    continue;
                }
                if (now < d.NextUpdate) continue;
                EnvAnimProfile p = EnvAnimation.For(d.Kind);
                d.NextUpdate = now + 1f / p.UpdateHz;
                if (!d.Renderer.gameObject.activeInHierarchy) continue;
                Apply(d, EnvAnimation.Sample(d.Kind, now, d.Phase));
            }
        }

        private static void Apply(Driver d, EnvPose pose)
        {
            Transform t = d.Renderer.transform;
            t.localPosition = d.BasePos
                + new Vector3(pose.OffsetX, pose.OffsetY, 0f);
            t.localRotation = d.BaseRot
                * Quaternion.Euler(0f, 0f, pose.RotationDeg);
            t.localScale = d.BaseScale * pose.ScaleMul;
            Color c = d.Renderer.color;
            // Adopt external alpha changes (e.g. night pool grade)
            // instead of fighting them: if alpha moved and it was
            // not our last write, that is the new base.
            if (Mathf.Abs(c.a - d.LastWrittenAlpha) > 0.01f)
                d.BaseAlpha = c.a;
            c.a = d.BaseAlpha * pose.Alpha;
            d.LastWrittenAlpha = c.a;
            d.Renderer.color = c;
            // sortingOrder/sortingLayer deliberately never written.
        }

        private void OnDisable()
        {
            for (int i = 0; i < _drivers.Count; i++)
            {
                Driver d = _drivers[i];
                if (d.Renderer == null) continue;
                Transform t = d.Renderer.transform;
                t.localPosition = d.BasePos;
                t.localRotation = d.BaseRot;
                t.localScale = d.BaseScale;
                Color c = d.Renderer.color;
                c.a = d.BaseAlpha;
                d.Renderer.color = c;
            }
        }
    }
}
