// Restrained environmental animation (bible-gap ticket 3/5): foliage
// sway, water shimmer, torch/hearth flicker, white-crystal pulse,
// dust/leaves/steam motes. Pure C# profiles + deterministic sampling;
// Assets/Presentation/Environment/EnvAnimationView.cs renders them
// over the EXISTING ambient VFX sprites (CandidateIntegration V-04
// frame sets stay owned by CandidateIntegrationView; this system
// only adds governed transform/alpha motion, spawns no particles).
//
// Restraint rules (the point of the ticket):
//  - Motion is pixel-snapped and stepped at profile Hz, never smooth
//    sub-pixel drift (HD detailed pixel, doc04 s6).
//  - Amplitudes are tiny: sway <=0.6deg about the FOOT pivot (base
//    stays planted, contact shadow stays valid), crystal scale
//    <=1.2%, alpha swings <=0.18. Nothing competes with telegraphs.
//  - Sorting is never touched: drivers keep the renderer's foot-Y
//    sortingOrder exactly (level_design sorting contract).
//  - Colour semantics: crystal pulse is white alpha/scale only,
//    torch is warm amber (never telegraph red), water is desaturated
//    blue-grey (never vivid navy church signal), corruption pulse
//    is slower/dimmer than crystal so the two never read alike.
//  - Perf: env particles are a sub-budget of PerformanceBudgets
//    (300 normal); cosmetic env is refused before gameplay feedback
//    and shrinks with QualityLadder.CosmeticParticleCap.
// Status: candidate system, independent QC decides final.
using System;
using System.Collections.Generic;
using Eclipsia.Gameplay.Performance;

namespace Eclipsia.Gameplay.Environment
{
    public enum EnvAnimKind
    {
        FoliageSway, WaterShimmer, TorchFlicker, CrystalPulse,
        CorruptionPulse, DustMotes, FallingLeaves, Steam,
    }

    public sealed class EnvAnimProfile
    {
        public EnvAnimKind Kind;
        public float PeriodSec;        // one full cycle
        public float UpdateHz;         // stepped sampling rate (perf)
        public float MaxRotationDeg;   // about foot pivot (foliage)
        public float MaxOffsetUnits;   // world units, pixel-snapped
        public float MaxScaleDelta;    // 0.012 = +-1.2%
        public float AlphaMin, AlphaMax;
        public int ParticlesPerEmitter; // 0 = transform/alpha only
        public int MaxEmittersOnScreen;
        public string ColourRule;
    }

    /// <summary>One sampled pose. Quantised by Sample().</summary>
    public struct EnvPose
    {
        public float RotationDeg, OffsetX, OffsetY, ScaleMul, Alpha;
    }

    public static class EnvAnimation
    {
        /// <summary>Env share of the 300-particle normal cap. Combat
        /// feedback keeps the rest; peak (500) is never env's.</summary>
        public const int MaxEnvParticles = 120;
        public const int MaxDrivers = 96;       // animated renderers
        public const float PixelSnapUnits = 1f / 128f; // HD tier px

        public static readonly EnvAnimProfile[] All =
        {
            P(EnvAnimKind.FoliageSway, 3.2f, 12f, 0.6f, 0f, 0f, 1f, 1f, 0, 48,
              "Living green only; sway frames (grass_tuft_hd_sway) remain "
              + "the authored alternative, never both on one prop."),
            P(EnvAnimKind.WaterShimmer, 2.4f, 8f, 0f, 0f, 0f, 0.82f, 1f, 0, 12,
              "Desaturated blue-grey sparkle; vivid navy stays church-only."),
            P(EnvAnimKind.TorchFlicker, 0.9f, 12f, 0f, 0f, 0.03f, 0.85f, 1f, 0, 16,
              "Warm amber flame (hearth/torch), hue 25-45deg; never "
              + "telegraph coral/red, never a danger read."),
            P(EnvAnimKind.CrystalPulse, 2.8f, 10f, 0f, 0f, 0.012f, 0.92f, 1f, 0, 24,
              "White only: alpha/scale breathing, hue never shifts."),
            P(EnvAnimKind.CorruptionPulse, 4.6f, 6f, 0f, 0f, 0.008f, 0.78f, 0.92f, 0, 12,
              "Black-violet, slower and dimmer than crystal pulse; the "
              + "two rhythms must never synchronise into one read."),
            P(EnvAnimKind.DustMotes, 6f, 10f, 0f, 0.03f, 0f, 0.55f, 0.9f, 12, 4,
              "Warm pale dust in light shafts; existing ambient_dust_hd "
              + "frames, governed drift only."),
            P(EnvAnimKind.FallingLeaves, 5f, 10f, 0f, 0.05f, 0f, 0.7f, 1f, 10, 4,
              "Green/amber leaves; existing ambient_leaves_hd frames."),
            P(EnvAnimKind.Steam, 3.6f, 8f, 0f, 0.02f, 0.02f, 0.6f, 0.95f, 8, 4,
              "Pale neutral steam; existing ambient_steam_hd frames."),
        };

        private static EnvAnimProfile P(EnvAnimKind k, float period,
            float hz, float rot, float off, float scale, float a0,
            float a1, int particles, int emitters, string colour)
        {
            return new EnvAnimProfile
            {
                Kind = k, PeriodSec = period, UpdateHz = hz,
                MaxRotationDeg = rot, MaxOffsetUnits = off,
                MaxScaleDelta = scale, AlphaMin = a0, AlphaMax = a1,
                ParticlesPerEmitter = particles,
                MaxEmittersOnScreen = emitters, ColourRule = colour,
            };
        }

        public static EnvAnimProfile For(EnvAnimKind kind)
        {
            for (int i = 0; i < All.Length; i++)
                if (All[i].Kind == kind) return All[i];
            throw new ArgumentOutOfRangeException("kind");
        }

        /// <summary>Stable per-prop phase from its id (FNV-1a): same
        /// prop, same phase every session; neighbours desynchronise
        /// without Random or allocation.</summary>
        public static float PhaseFor(string stableId)
        {
            uint hash = 2166136261u;
            if (stableId != null)
                for (int i = 0; i < stableId.Length; i++)
                { hash ^= stableId[i]; hash *= 16777619u; }
            return (hash % 10000u) / 10000f;
        }

        /// <summary>Deterministic stepped pose. Time is quantised to
        /// the profile's UpdateHz and offsets to HD pixels, so a
        /// 120 FPS render holds each pose for whole frames instead
        /// of shimmering. Torch uses a second harmonic so flicker
        /// never looks like a sine metronome.</summary>
        public static EnvPose Sample(EnvAnimKind kind, float timeSec,
            float phase01)
        {
            EnvAnimProfile p = For(kind);
            float stepped = (float)Math.Floor(timeSec * p.UpdateHz)
                / p.UpdateHz;
            float t = (stepped / p.PeriodSec + phase01) % 1f;
            if (t < 0f) t += 1f;
            double wave = Math.Sin(t * Math.PI * 2.0);
            if (kind == EnvAnimKind.TorchFlicker)
                wave = 0.65 * wave
                    + 0.35 * Math.Sin(t * Math.PI * 2.0 * 2.7 + 1.3);
            float w = (float)wave;                    // -1..1
            float lift = 0.5f + 0.5f * w;            // 0..1
            EnvPose pose;
            pose.RotationDeg = p.MaxRotationDeg * w;
            pose.OffsetX = Snap(p.MaxOffsetUnits * w);
            pose.OffsetY = Snap(p.MaxOffsetUnits * 0.5f * lift);
            pose.ScaleMul = 1f + p.MaxScaleDelta * w;
            pose.Alpha = p.AlphaMin + (p.AlphaMax - p.AlphaMin) * lift;
            return pose;
        }

        private static float Snap(float units)
        {
            // Truncate toward zero: snapping must never push a pose
            // past its profile amplitude bound.
            return (float)Math.Truncate(units / PixelSnapUnits)
                * PixelSnapUnits;
        }

        /// <summary>Worst-case env particles if every emitter kind is
        /// maxed on screen. Must fit MaxEnvParticles (Validate).</summary>
        public static int WorstCaseEnvParticles()
        {
            int total = 0;
            for (int i = 0; i < All.Length; i++)
                total += All[i].ParticlesPerEmitter
                    * All[i].MaxEmittersOnScreen;
            return total;
        }

        /// <summary>Env budget at a quality-ladder cosmetic cap:
        /// env keeps at most 40% of whatever cosmetics may spend, so
        /// stepping down quality starves ambience before feedback.</summary>
        public static int EnvParticleBudget(int cosmeticParticleCap)
        {
            int share = cosmeticParticleCap * 2 / 5;
            return Math.Min(MaxEnvParticles, Math.Max(0, share));
        }

        /// <summary>Admission for a new env emitter: refused when it
        /// would breach the env sub-budget OR the global normal cap
        /// (cosmetic never touches the 500 peak allowance).</summary>
        public static bool AdmitEnvEmitter(EnvAnimKind kind,
            int liveEnvParticles, int liveTotalParticles,
            int cosmeticParticleCap)
        {
            int want = For(kind).ParticlesPerEmitter;
            if (want == 0) return true;   // transform/alpha only
            if (liveEnvParticles + want
                > EnvParticleBudget(cosmeticParticleCap)) return false;
            return PerformanceBudgets.AdmitParticles(
                liveTotalParticles, want, true, false);
        }

        /// <summary>Classify an existing sprite/renderer name into an
        /// env kind, or null. Strict allow-list: cast, enemies, UI
        /// and telegraphs never match, so the view can scan safely.
        /// Corruption crystal is corruption, never crystal pulse.</summary>
        public static EnvAnimKind? Classify(string spriteName)
        {
            if (string.IsNullOrEmpty(spriteName)) return null;
            string n = spriteName.ToLowerInvariant();
            if (n.Contains("corruption")) return EnvAnimKind.CorruptionPulse;
            if (n.Contains("ambient_dust")) return EnvAnimKind.DustMotes;
            if (n.Contains("ambient_leaves")) return EnvAnimKind.FallingLeaves;
            if (n.Contains("ambient_steam")) return EnvAnimKind.Steam;
            if (n.Contains("ambient_hearth") || n.Contains("torch")
                || n.Contains("brazier")) return EnvAnimKind.TorchFlicker;
            if (n.Contains("ambient_splash") || n.Contains("ford_shimmer")
                || n.Contains("water") || n.Contains("puddle"))
                return EnvAnimKind.WaterShimmer;
            if (n.Contains("white_crystal") || n.Contains("sanctuary_crystal"))
                return EnvAnimKind.CrystalPulse;
            if (n.Contains("grass_tuft") || n.Contains("briar_bush")
                || n.Contains("orchard_tree") || n.Contains("ancient_tree")
                || n.Contains("prop_bush") || n.Contains("prop_tree"))
                return EnvAnimKind.FoliageSway;
            return null;
        }

        public static List<string> Validate()
        {
            var errors = new List<string>();
            if (WorstCaseEnvParticles() > MaxEnvParticles)
                errors.Add("worst-case env particles "
                    + WorstCaseEnvParticles() + " > sub-budget "
                    + MaxEnvParticles);
            int envCap = MaxEnvParticles;
            if (envCap > PerformanceBudgets.MaxLiveParticlesNormal)
                errors.Add("env sub-budget above global normal cap");
            for (int i = 0; i < All.Length; i++)
            {
                EnvAnimProfile p = All[i];
                if (p.PeriodSec < 0.8f)
                    errors.Add(p.Kind + ": period under 0.8s strobes");
                if (p.UpdateHz > 15f || p.UpdateHz <= 0f)
                    errors.Add(p.Kind + ": update Hz outside 1..15 (perf)");
                if (p.MaxRotationDeg > 0.8f)
                    errors.Add(p.Kind + ": rotation over 0.8deg is noise");
                if (p.MaxScaleDelta > 0.03f)
                    errors.Add(p.Kind + ": scale delta over 3% is noise");
                if (p.AlphaMax - p.AlphaMin > 0.45f)
                    errors.Add(p.Kind + ": alpha swing over 0.45 pulses "
                        + "like a telegraph");
                if (p.ParticlesPerEmitter
                    > PerformanceBudgets.MaxParticlesPerEmitter)
                    errors.Add(p.Kind + ": per-emitter cap breached");
                if (p.MaxEmittersOnScreen <= 0)
                    errors.Add(p.Kind + ": no emitter cap");
            }
            // Crystal vs corruption rhythms must stay distinct.
            if (For(EnvAnimKind.CorruptionPulse).PeriodSec
                <= For(EnvAnimKind.CrystalPulse).PeriodSec)
                errors.Add("corruption pulse must be slower than crystal");
            if (EnvParticleBudget(PerformanceBudgets
                    .MaxLiveParticlesNormal) != MaxEnvParticles)
                errors.Add("full-quality env budget must be the sub-budget");
            if (EnvParticleBudget(75) >= EnvParticleBudget(150))
                errors.Add("env budget must shrink with quality ladder");
            return errors;
        }
    }
}
