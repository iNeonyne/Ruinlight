// Material texture languages (bible-gap ticket 3/5): the measurable
// palette/texture rules every environment sprite is authored and
// checked against. Pure C# (no UnityEngine) so Tools/run_self_tests.sh
// and Tools/validate_material_env.py enforce the same numbers.
// Prose spec: Docs/MATERIAL-ENV-ANIMATION.md. Authority: handoff
// doc 04 section 4 (palette semantics) + QC-RUBRIC section 3.1
// (quantified HD-prop limits). This file never reassigns a signal
// colour: white = crystal only, vivid purple = corruption only
// (Elyra lining is character art, never environment), bright red =
// telegraph/heraldic only, vivid navy = church banner/sign only.
// Status: candidate system, independent QC decides final.
using System;
using System.Collections.Generic;

namespace Eclipsia.Gameplay.Environment
{
    public enum MaterialKind
    {
        Stone,       // marble ruins, terrace, rubble, graves
        Wood,        // fences, stalls, wagons, signposts, doors
        Vegetation,  // grass, bush, vines, trees (living green)
        Metal,       // helmets, shields, blades, fittings (not gold trim)
        Crystal,     // white crystal clusters / sanctuary crystal ONLY
        Corruption,  // guarded non-material: the one purple language
    }

    /// <summary>One material's authoring contract. Percentages are of
    /// opaque pixels, HSV thresholds exactly as QC-RUBRIC 3.1.</summary>
    public sealed class MaterialSpec
    {
        public MaterialKind Kind;
        public string[] RampHex;        // shadow -> base -> light -> highlight
        public float HueMinDeg, HueMaxDeg;   // dominant hue window (wrap if min>max)
        public float MaxMeanSaturation;      // backgrounds stay muted vs cast
        public float MinValueSpan;           // highlight-shadow value, volume
        public int MinClusterPx;             // smallest texture mark (HD px)
        public float MaxIsolatedPct;         // single-pixel noise ceiling
        public float MaxDitherPct;           // checker dither ceiling
        public float MaxVividPurplePct;      // QC 3.1: 0.1 non-corruption
        public float MaxBrightRedPct;        // QC 3.1: 2 heraldic only
        public float MaxVividNavyPct;        // QC 3.1: 10 banner/sign only
        public float MinWhitePct;            // crystal identity floor
        public string TextureRule;
        public string Forbidden;
    }

    /// <summary>Measured pixel statistics for one sprite (validator
    /// and editor tools fill this; rules below judge it).</summary>
    public struct MaterialSample
    {
        public int OpaquePixels;
        public int SemiTransparentPixels;  // sprites: binary alpha, must be 0
        public float VividPurplePct, BrightRedPct, VividNavyPct, WhitePct;
        public float IsolatedPct, MeanSaturation, ValueSpan;
    }

    public static class MaterialLanguage
    {
        // QC-RUBRIC 3.1 signal definitions (HSV). One definition,
        // shared by C# checks and the Python validator mirror.
        public static bool IsVividPurple(float hDeg, float s, float v)
        { return hDeg >= 255f && hDeg <= 330f && s >= 0.45f && v > 0.25f; }
        public static bool IsBrightRed(float hDeg, float s, float v)
        { return (hDeg >= 345f || hDeg <= 12f) && s > 0.55f && v > 0.40f; }
        public static bool IsVividNavy(float hDeg, float s, float v)
        { return hDeg >= 210f && hDeg <= 255f && s >= 0.45f && v <= 0.55f; }
        public static bool IsCrystalWhite(float hDeg, float s, float v)
        { return s <= 0.18f && v >= 0.82f; }

        private static MaterialSpec Spec(MaterialKind k, string[] ramp,
            float h0, float h1, float maxSat, float minSpan, int cluster,
            float iso, float dither, string texture, string forbidden)
        {
            return new MaterialSpec
            {
                Kind = k, RampHex = ramp, HueMinDeg = h0, HueMaxDeg = h1,
                MaxMeanSaturation = maxSat, MinValueSpan = minSpan,
                MinClusterPx = cluster, MaxIsolatedPct = iso,
                MaxDitherPct = dither,
                MaxVividPurplePct = k == MaterialKind.Corruption ? 60f : 0.1f,
                MaxBrightRedPct = 2f,
                MaxVividNavyPct = k == MaterialKind.Corruption ? 60f : 10f,
                MinWhitePct = k == MaterialKind.Crystal ? 55f : 0f,
                TextureRule = texture, Forbidden = forbidden,
            };
        }

        public static readonly MaterialSpec[] All =
        {
            Spec(MaterialKind.Stone,
                new[]{"#3A3348","#7A7268","#C9BFA9","#EFE6D2"},
                20f, 60f, 0.32f, 0.45f, 6, 0.5f, 4f,
                "Large planar facets; cracks are 2px+ dark polylines with a "
                + "1px light lip on the lit side; moss only in shadow seams; "
                + "top face lightest, front mid, side darkest (locked light "
                + "above/front-left). No per-pixel grain.",
                "Blue/teal stone masses (navy signal), purple tint beyond "
                + "desaturated plum shadow, pillow shading."),
            Spec(MaterialKind.Wood,
                new[]{"#2E1F18","#6B4630","#9A6B45","#C49A68"},
                15f, 45f, 0.55f, 0.40f, 4, 0.5f, 3f,
                "Long grain strokes along the plank axis, knots as 3-5px "
                + "concentric clusters, plank seams 2px shadow + 1px lip; "
                + "weathered grey-brown on battlefield pieces, warmer in "
                + "villages. End grain shows rings, never flat fill.",
                "Saturated red-brown reading as telegraph red, purple-brown "
                + "masses, navy paint except church signage."),
            Spec(MaterialKind.Vegetation,
                new[]{"#1E331F","#3E6B35","#6FA34C","#A8C96A"},
                70f, 150f, 0.60f, 0.45f, 3, 1.5f, 6f,
                "Leaf clusters of 3-9px teardrops, darkest at the base/"
                + "contact shadow, highlight tips toward light; grass blades "
                + "2px wide tapering, grouped in tufts with a dark root "
                + "wedge. Reclaiming green, never neon.",
                "Purple flowers/foliage (corruption read), red berries "
                + "beyond the 2% heraldic budget, teal leaves."),
            Spec(MaterialKind.Metal,
                new[]{"#23262E","#565D6B","#9AA3B2","#E8EDF4"},
                200f, 260f, 0.28f, 0.55f, 4, 0.3f, 2f,
                "Hard value steps, one near-white specular streak per face, "
                + "rust as desaturated orange-brown pitting clusters on war "
                + "remains; edges catch a 1-2px bright rim. Gunmetal/silver "
                + "family matches Elyra trim; gold is shrine/Elyra only.",
                "Gold masses on ordinary props, saturated blue steel "
                + "(navy signal), mirror gradients/blur."),
            Spec(MaterialKind.Crystal,
                new[]{"#8E93B8","#C9CCE4","#EFF0FA","#FFFFFF"},
                230f, 290f, 0.20f, 0.35f, 5, 0.2f, 0f,
                "White/pale-lavender facets only, flat facet planes with a "
                + "bright top facet and pale grey-lavender shade steps; "
                + "internal fracture lines 1px pale, never coloured. Pulse "
                + "is alpha/scale only (EnvAnimation), never hue.",
                "Red/coral/purple/gold crystal masses anywhere; saturated "
                + "coloured crystal pixels = 0 (QC 3.1)."),
            Spec(MaterialKind.Corruption,
                new[]{"#0B0614","#2A1140","#5B21B6","#9D4EDD"},
                255f, 330f, 0.85f, 0.50f, 5, 0.5f, 2f,
                "Near-black core, black-violet cracks/pool/glow, organic "
                + "non-crystal silhouette; visibly wrong against every "
                + "material above. The ONLY vivid-purple environment "
                + "language; never cloth-flat, never faceted like crystal.",
                "Crystal facets, white core, red telegraph fill, use as "
                + "decoration/accent on any other material."),
        };

        public static MaterialSpec For(MaterialKind kind)
        {
            for (int i = 0; i < All.Length; i++)
                if (All[i].Kind == kind) return All[i];
            throw new ArgumentOutOfRangeException("kind");
        }

        /// <summary>Judge one measured sprite. Empty = pass. This is
        /// the measurable gate; visual read still applies (QC 3.1).</summary>
        public static List<string> Check(MaterialKind kind, MaterialSample s)
        {
            var errors = new List<string>();
            MaterialSpec spec = For(kind);
            if (s.OpaquePixels <= 0) { errors.Add("no opaque pixels"); return errors; }
            if (s.SemiTransparentPixels > 0)
                errors.Add("binary alpha violated: " + s.SemiTransparentPixels
                    + " semi-transparent px (doc04 s7)");
            if (s.VividPurplePct > spec.MaxVividPurplePct)
                errors.Add("vivid purple " + s.VividPurplePct.ToString("0.###")
                    + "% > " + spec.MaxVividPurplePct + "% cap for " + kind
                    + " (purple = corruption only)");
            if (s.BrightRedPct > spec.MaxBrightRedPct)
                errors.Add("bright red " + s.BrightRedPct.ToString("0.###")
                    + "% > 2% heraldic cap (red = danger/heraldic only)");
            if (s.VividNavyPct > spec.MaxVividNavyPct)
                errors.Add("vivid navy " + s.VividNavyPct.ToString("0.###")
                    + "% > " + spec.MaxVividNavyPct + "% cap for " + kind
                    + " (navy = church banner/sign only)");
            if (s.WhitePct < spec.MinWhitePct)
                errors.Add("crystal white " + s.WhitePct.ToString("0.0")
                    + "% < " + spec.MinWhitePct + "% floor (crystals are white)");
            if (s.IsolatedPct > spec.MaxIsolatedPct)
                errors.Add("isolated-pixel noise " + s.IsolatedPct.ToString("0.###")
                    + "% > " + spec.MaxIsolatedPct + "% for " + kind
                    + " (cluster texture, no salt noise)");
            if (s.MeanSaturation > spec.MaxMeanSaturation)
                errors.Add("mean saturation " + s.MeanSaturation.ToString("0.00")
                    + " > " + spec.MaxMeanSaturation + " for " + kind
                    + " (backgrounds stay muted vs cast)");
            if (s.ValueSpan < spec.MinValueSpan)
                errors.Add("value span " + s.ValueSpan.ToString("0.00")
                    + " < " + spec.MinValueSpan + " for " + kind
                    + " (flat: needs top/side/contact value steps)");
            return errors;
        }

        /// <summary>Invariants over the table itself: ramps darken->
        /// lighten monotonically, only corruption may spend purple,
        /// only crystal demands white, signal caps match QC 3.1.</summary>
        public static List<string> Validate()
        {
            var errors = new List<string>();
            if (All.Length != 6) errors.Add("expected 5 materials + corruption");
            for (int i = 0; i < All.Length; i++)
            {
                MaterialSpec s = All[i];
                if (s.RampHex == null || s.RampHex.Length != 4)
                    errors.Add(s.Kind + ": ramp must be 4 steps");
                else
                {
                    float prev = -1f;
                    for (int j = 0; j < 4; j++)
                    {
                        float v = HexValue(s.RampHex[j]);
                        if (v <= prev)
                            errors.Add(s.Kind + ": ramp not monotonic at step " + j);
                        prev = v;
                    }
                }
                if (s.Kind != MaterialKind.Corruption
                    && s.MaxVividPurplePct > 0.1f)
                    errors.Add(s.Kind + ": purple cap above QC 3.1 0.1%");
                if (s.Kind != MaterialKind.Crystal && s.MinWhitePct > 0f)
                    errors.Add(s.Kind + ": only crystal demands white");
                if (s.MaxBrightRedPct > 2f)
                    errors.Add(s.Kind + ": red cap above QC 3.1 2%");
                if (s.MinClusterPx < 3)
                    errors.Add(s.Kind + ": cluster below 3px reads as noise");
            }
            // Crystal ramp itself must classify as crystal-white/pale.
            MaterialSpec crystal = For(MaterialKind.Crystal);
            float h, sat, val;
            HexHsv(crystal.RampHex[3], out h, out sat, out val);
            if (!IsCrystalWhite(h, sat, val))
                errors.Add("crystal highlight is not crystal-white");
            MaterialSpec corr = For(MaterialKind.Corruption);
            HexHsv(corr.RampHex[2], out h, out sat, out val);
            if (!IsVividPurple(h, sat, val))
                errors.Add("corruption base is not vivid purple");
            return errors;
        }

        public static float HexValue(string hex)
        { float h, s, v; HexHsv(hex, out h, out s, out v); return v; }

        public static void HexHsv(string hex, out float hDeg,
            out float s, out float v)
        {
            int r = Convert.ToInt32(hex.Substring(1, 2), 16);
            int g = Convert.ToInt32(hex.Substring(3, 2), 16);
            int b = Convert.ToInt32(hex.Substring(5, 2), 16);
            float rf = r / 255f, gf = g / 255f, bf = b / 255f;
            float max = Math.Max(rf, Math.Max(gf, bf));
            float min = Math.Min(rf, Math.Min(gf, bf));
            v = max;
            s = max <= 0f ? 0f : (max - min) / max;
            float d = max - min;
            if (d <= 0f) hDeg = 0f;
            else if (max == rf) hDeg = 60f * (((gf - bf) / d) % 6f);
            else if (max == gf) hDeg = 60f * ((bf - rf) / d + 2f);
            else hDeg = 60f * ((rf - gf) / d + 4f);
            if (hDeg < 0f) hDeg += 360f;
        }
    }
}
