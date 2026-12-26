// Self-tests for material languages + env animation (pure, run by
// Tools/run_self_tests.sh). Includes a mutation-style check: a
// deliberately purple stone / red crystal sample MUST fail Check(),
// proving the gate can go red.
using System;
using System.Collections.Generic;
using Eclipsia.Gameplay.Performance;

namespace Eclipsia.Gameplay.Environment
{
    public static class MaterialEnvSelfTests
    {
        public static List<string> RunAll()
        {
            var f = new List<string>();
            Tables(f); SignalDefinitions(f); SampleGate(f);
            Profiles(f); Sampling(f); Admission(f); ClassifyNames(f);
            return f;
        }

        private static void Check(List<string> f, string name, bool ok)
        { if (!ok) f.Add(name); }

        private static void Tables(List<string> f)
        {
            Check(f, "material table validates",
                MaterialLanguage.Validate().Count == 0);
            Check(f, "env table validates",
                EnvAnimation.Validate().Count == 0);
            Check(f, "five materials + corruption",
                MaterialLanguage.All.Length == 6);
            Check(f, "eight env kinds", EnvAnimation.All.Length == 8);
        }

        private static void SignalDefinitions(List<string> f)
        {
            // QC-RUBRIC 3.1 thresholds, boundary-exact.
            Check(f, "vivid purple definition",
                MaterialLanguage.IsVividPurple(280f, 0.6f, 0.5f)
                && !MaterialLanguage.IsVividPurple(280f, 0.6f, 0.2f)
                && !MaterialLanguage.IsVividPurple(200f, 0.6f, 0.5f));
            Check(f, "bright red definition excludes brown wood",
                MaterialLanguage.IsBrightRed(355f, 0.8f, 0.7f)
                && !MaterialLanguage.IsBrightRed(20f, 0.5f, 0.35f));
            Check(f, "vivid navy definition excludes blue-grey stone",
                MaterialLanguage.IsVividNavy(230f, 0.6f, 0.4f)
                && !MaterialLanguage.IsVividNavy(230f, 0.2f, 0.4f));
            Check(f, "crystal white definition",
                MaterialLanguage.IsCrystalWhite(260f, 0.05f, 0.95f)
                && !MaterialLanguage.IsCrystalWhite(280f, 0.7f, 0.8f));
        }

        private static MaterialSample GoodSample()
        {
            return new MaterialSample
            {
                OpaquePixels = 10000, SemiTransparentPixels = 0,
                VividPurplePct = 0f, BrightRedPct = 0f, VividNavyPct = 0f,
                WhitePct = 80f, IsolatedPct = 0.1f,
                MeanSaturation = 0.2f, ValueSpan = 0.6f,
            };
        }

        private static void SampleGate(List<string> f)
        {
            Check(f, "clean stone passes",
                MaterialLanguage.Check(MaterialKind.Stone,
                    GoodSample()).Count == 0);
            Check(f, "white crystal passes",
                MaterialLanguage.Check(MaterialKind.Crystal,
                    GoodSample()).Count == 0);
            // Mutation checks: the gate must be able to fail.
            MaterialSample s = GoodSample(); s.VividPurplePct = 5f;
            Check(f, "purple stone fails (mutation)",
                MaterialLanguage.Check(MaterialKind.Stone, s).Count > 0);
            s = GoodSample(); s.WhitePct = 10f; s.BrightRedPct = 30f;
            Check(f, "red non-white crystal fails (mutation)",
                MaterialLanguage.Check(MaterialKind.Crystal, s).Count >= 2);
            s = GoodSample(); s.VividNavyPct = 40f;
            Check(f, "navy wood mass fails (mutation)",
                MaterialLanguage.Check(MaterialKind.Wood, s).Count > 0);
            s = GoodSample(); s.SemiTransparentPixels = 12;
            Check(f, "semi-transparent fringe fails (mutation)",
                MaterialLanguage.Check(MaterialKind.Metal, s).Count > 0);
            s = GoodSample(); s.IsolatedPct = 4f; s.ValueSpan = 0.1f;
            Check(f, "noisy flat vegetation fails (mutation)",
                MaterialLanguage.Check(MaterialKind.Vegetation, s).Count >= 2);
            s = GoodSample(); s.VividPurplePct = 25f; s.VividNavyPct = 20f;
            Check(f, "corruption may spend purple",
                MaterialLanguage.Check(MaterialKind.Corruption, s).Count == 0);
        }

        private static void Profiles(List<string> f)
        {
            Check(f, "worst-case env particles fit sub-budget",
                EnvAnimation.WorstCaseEnvParticles()
                    <= EnvAnimation.MaxEnvParticles);
            Check(f, "env sub-budget inside global cap",
                EnvAnimation.MaxEnvParticles
                    < PerformanceBudgets.MaxLiveParticlesNormal);
            Check(f, "foliage rotates about foot, never offsets base",
                EnvAnimation.For(EnvAnimKind.FoliageSway)
                    .MaxOffsetUnits == 0f);
            Check(f, "crystal pulse is subtle",
                EnvAnimation.For(EnvAnimKind.CrystalPulse)
                    .MaxScaleDelta <= 0.012f);
        }

        private static void Sampling(List<string> f)
        {
            // Deterministic + stepped: same inputs, same pose; poses
            // hold inside one update step (no sub-pixel shimmer).
            EnvPose a = EnvAnimation.Sample(
                EnvAnimKind.FoliageSway, 1.0f, 0.25f);
            EnvPose b = EnvAnimation.Sample(
                EnvAnimKind.FoliageSway, 1.0f, 0.25f);
            EnvPose c = EnvAnimation.Sample(
                EnvAnimKind.FoliageSway, 1.01f, 0.25f);
            Check(f, "sample deterministic",
                a.RotationDeg == b.RotationDeg && a.Alpha == b.Alpha);
            Check(f, "sample stepped at profile Hz",
                a.RotationDeg == c.RotationDeg);
            Check(f, "sway within amplitude",
                Math.Abs(a.RotationDeg) <= 0.6f);
            // Bounds over a full cycle for every kind.
            bool bounded = true;
            for (int i = 0; i < EnvAnimation.All.Length; i++)
            {
                EnvAnimProfile p = EnvAnimation.All[i];
                for (float t = 0f; t < p.PeriodSec; t += 0.05f)
                {
                    EnvPose pose = EnvAnimation.Sample(p.Kind, t, 0.37f);
                    if (pose.Alpha < p.AlphaMin - 0.001f
                        || pose.Alpha > p.AlphaMax + 0.001f
                        || Math.Abs(pose.ScaleMul - 1f)
                            > p.MaxScaleDelta + 0.001f
                        || Math.Abs(pose.OffsetX)
                            > p.MaxOffsetUnits + 0.001f)
                        bounded = false;
                }
            }
            Check(f, "all poses bounded by profile", bounded);
            Check(f, "phase stable and in range",
                EnvAnimation.PhaseFor("cand_amb_dust_crater")
                    == EnvAnimation.PhaseFor("cand_amb_dust_crater")
                && EnvAnimation.PhaseFor("x") >= 0f
                && EnvAnimation.PhaseFor("x") < 1f);
            Check(f, "neighbours desynchronise",
                EnvAnimation.PhaseFor("grass_a")
                    != EnvAnimation.PhaseFor("grass_b"));
        }

        private static void Admission(List<string> f)
        {
            Check(f, "transform-only kind always admitted",
                EnvAnimation.AdmitEnvEmitter(EnvAnimKind.FoliageSway,
                    120, 300, 300));
            Check(f, "dust admitted under budget",
                EnvAnimation.AdmitEnvEmitter(EnvAnimKind.DustMotes,
                    0, 0, 300));
            Check(f, "dust refused at env sub-budget (mutation)",
                !EnvAnimation.AdmitEnvEmitter(EnvAnimKind.DustMotes,
                    115, 115, 300));
            Check(f, "env refused when combat fills global cap",
                !EnvAnimation.AdmitEnvEmitter(EnvAnimKind.DustMotes,
                    0, 295, 300));
            Check(f, "quality step-down shrinks env budget",
                EnvAnimation.EnvParticleBudget(75)
                    < EnvAnimation.EnvParticleBudget(150)
                && EnvAnimation.EnvParticleBudget(150)
                    < EnvAnimation.EnvParticleBudget(300));
        }

        private static void ClassifyNames(List<string> f)
        {
            Check(f, "ambient dust classified",
                EnvAnimation.Classify("ambient_dust_hd")
                    == EnvAnimKind.DustMotes);
            Check(f, "hearth flame is torch flicker",
                EnvAnimation.Classify("ambient_hearth_flame_hd")
                    == EnvAnimKind.TorchFlicker);
            Check(f, "white crystal pulses",
                EnvAnimation.Classify("white_crystal_cluster_hd")
                    == EnvAnimKind.CrystalPulse);
            Check(f, "corruption crystal is corruption, never crystal",
                EnvAnimation.Classify("prop_crystal_corruption")
                    == EnvAnimKind.CorruptionPulse);
            Check(f, "grass sways",
                EnvAnimation.Classify("grass_tuft_hd")
                    == EnvAnimKind.FoliageSway);
            Check(f, "cast/telegraph/UI never classified",
                EnvAnimation.Classify("elyra_walk_s_01") == null
                && EnvAnimation.Classify("vfx_enemy_telegraph") == null
                && EnvAnimation.Classify("ui_health_bar") == null
                && EnvAnimation.Classify(null) == null);
        }
    }
}
