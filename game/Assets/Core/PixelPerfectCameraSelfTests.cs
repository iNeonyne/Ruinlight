// Framework-free self-tests for pixel-perfect camera maths. Call RunAll()
// from an EditMode test or a headless harness; empty list = pass.
// Phone heights are landscape render heights at render scale 1.
using System;
using System.Collections.Generic;

namespace Eclipsia.Core
{
    public static class PixelPerfectCameraSelfTests
    {
        public static List<string> RunAll()
        {
            var failures = new List<string>();
            TestPhoneResolutions(failures);
            TestDeviationBand(failures);
            TestSnapGrid(failures);
            TestSnapWithinBounds(failures);
            TestTwoTierConflictIsMeasured(failures);
            TestDegenerateInputs(failures);
            return failures;
        }

        private static void Check(List<string> failures, string name, bool condition)
        {
            if (!condition) failures.Add(name);
        }

        private static bool Near(float a, float b, float eps) { return Math.Abs(a - b) <= eps; }

        private static void TestPhoneResolutions(List<string> failures)
        {
            // POCO X6 Pro class: 2712x1220 landscape -> k=2, ortho 6.354 (+5.9%).
            PixelPerfectSolution poco = PixelPerfectCameraMath.Solve(1220);
            Check(failures, "POCO 1220 integer scale 2", poco.IsIntegerScale && poco.IntegerScale == 2);
            Check(failures, "POCO 1220 ortho 6.354", Near(poco.OrthoHalfHeight, 6.3542f, 0.001f));
            Check(failures, "POCO 1220 texel exactly 2 screen px", Near(poco.TexelScreenPixels, 2f, 1e-6f));
            Check(failures, "POCO 1220 deviation within band",
                poco.OrthoDeviationFraction > 0f &&
                poco.OrthoDeviationFraction <= PixelPerfectCameraMath.MaxGrowFraction);

            // Mainstream 2400x1080 / 1920x1080 -> k=2, ortho 5.625 (-6.25%).
            PixelPerfectSolution fhd = PixelPerfectCameraMath.Solve(1080);
            Check(failures, "1080 integer scale 2", fhd.IsIntegerScale && fhd.IntegerScale == 2);
            Check(failures, "1080 ortho 5.625", Near(fhd.OrthoHalfHeight, 5.625f, 1e-6f));
            Check(failures, "1080 shrink within band",
                fhd.OrthoDeviationFraction >= -PixelPerfectCameraMath.MaxShrinkFraction);

            // Exact reference height: 12 units * 48 PPU * 2 = 1152 -> no deviation.
            PixelPerfectSolution exact = PixelPerfectCameraMath.Solve(1152);
            Check(failures, "1152 exact ortho 6.0 scale 2",
                exact.IsIntegerScale && exact.IntegerScale == 2 &&
                Near(exact.OrthoHalfHeight, ElyraMetrics.CameraOrthoHalfHeight, 1e-6f));

            // 1200 / 1260 class panels stay integer at k=2.
            Check(failures, "1200 integer", PixelPerfectCameraMath.Solve(1200).IsIntegerScale);
            Check(failures, "1260 integer", PixelPerfectCameraMath.Solve(1260).IsIntegerScale);

            // 720p: k=1 would grow the view +25% (hero 72px, streaming
            // half-width blown); k=2 would shrink -37.5%. Neither is safe:
            // snapped fallback at the exact designed ortho, reported as such.
            PixelPerfectSolution hd = PixelPerfectCameraMath.Solve(720);
            Check(failures, "720 snapped fallback, not integer", !hd.IsIntegerScale && hd.IntegerScale == 0);
            Check(failures, "720 fallback keeps designed ortho",
                Near(hd.OrthoHalfHeight, ElyraMetrics.CameraOrthoHalfHeight, 1e-6f));
            Check(failures, "720 fallback texel 1.25 (non-integer, honest)",
                Near(hd.TexelScreenPixels, 1.25f, 1e-6f));

            // 1440p: k=2 grows +25%, k=3 shrinks -16.7% (hides telegraphs).
            // Both outside the band -> snapped fallback.
            PixelPerfectSolution qhd = PixelPerfectCameraMath.Solve(1440);
            Check(failures, "1440 snapped fallback, not integer", !qhd.IsIntegerScale);
            Check(failures, "1440 fallback keeps designed ortho",
                Near(qhd.OrthoHalfHeight, ElyraMetrics.CameraOrthoHalfHeight, 1e-6f));
        }

        private static void TestDeviationBand(List<string> failures)
        {
            // No solved integer solution may ever leave the deviation band,
            // across every plausible phone height.
            for (int h = 480; h <= 1800; h += 8)
            {
                PixelPerfectSolution s = PixelPerfectCameraMath.Solve(h);
                if (s.IsIntegerScale)
                {
                    Check(failures, "band respected at h=" + h,
                        s.OrthoDeviationFraction >= -PixelPerfectCameraMath.MaxShrinkFraction - 1e-6f &&
                        s.OrthoDeviationFraction <= PixelPerfectCameraMath.MaxGrowFraction + 1e-6f &&
                        Near(s.TexelScreenPixels, s.IntegerScale, 1e-5f));
                }
                else
                {
                    Check(failures, "fallback keeps ortho at h=" + h,
                        Near(s.OrthoHalfHeight, ElyraMetrics.CameraOrthoHalfHeight, 1e-6f));
                }
                Check(failures, "snap grid positive at h=" + h, s.SnapGridUnits > 0f);
            }
        }

        private static void TestSnapGrid(List<string> failures)
        {
            float grid = PixelPerfectCameraMath.Solve(1220).SnapGridUnits; // 1/96 unit
            Check(failures, "POCO grid is 1/96 unit", Near(grid, 1f / 96f, 1e-7f));
            // Snapped values land on grid multiples, incl. negatives; the
            // error is at most half a screen pixel (no visible jump).
            float[] samples = { 0f, 0.001f, -0.001f, 3.14159f, -7.77f, 100.004f };
            for (int i = 0; i < samples.Length; i++)
            {
                float snapped = PixelPerfectCameraMath.SnapAxis(samples[i], grid);
                float multiple = snapped / grid;
                Check(failures, "snap on grid " + samples[i],
                    Near(multiple, (float)Math.Round(multiple), 1e-3f) &&
                    Math.Abs(snapped - samples[i]) <= grid * 0.5f + 1e-7f);
            }
            // A camera creeping sub-pixel per frame holds still, then steps
            // by exactly one screen pixel: no fractional shimmer states.
            float a = PixelPerfectCameraMath.SnapAxis(grid * 0.2f, grid);
            float b = PixelPerfectCameraMath.SnapAxis(grid * 0.4f, grid);
            float c = PixelPerfectCameraMath.SnapAxis(grid * 0.6f, grid);
            Check(failures, "subpixel creep holds then steps one screen px",
                Near(a, b, 1e-7f) && Near(c - b, grid, 1e-7f));
            // Dynamic resolution: grid follows effective pixels, ortho fixed.
            float dynGrid = PixelPerfectCameraMath.EffectiveSnapGridUnits(1037, 6.3542f);
            Check(failures, "dynamic-res grid = 2*ortho/effectiveHeight",
                Near(dynGrid, 2f * 6.3542f / 1037f, 1e-7f));
        }

        private static void TestSnapWithinBounds(List<string> failures)
        {
            var bounds = new Rect2(-20f, -10f, 40f, 30f);
            var halfView = new Vec2(13.5f, 6.3542f);
            float grid = 1f / 96f;
            // Interior: snapped onto grid.
            Vec2 inside = PixelPerfectCameraMath.SnapWithinBounds(
                new Vec2(1.234f, 5.678f), grid, bounds, halfView);
            Check(failures, "interior snap on grid",
                Near(inside.X / grid, (float)Math.Round(inside.X / grid), 1e-3f) &&
                Near(inside.Y / grid, (float)Math.Round(inside.Y / grid), 1e-3f));
            // At/over the corner: view never leaves bounds (clamp wins),
            // even with shake pushing past the edge.
            Vec2 corner = PixelPerfectCameraMath.SnapWithinBounds(
                new Vec2(999f, -999f), grid, bounds, halfView);
            Check(failures, "corner snap keeps view inside bounds",
                corner.X + halfView.X <= bounds.MaxX + 1e-6f &&
                corner.Y - halfView.Y >= bounds.Y - 1e-6f);
            // Level smaller than view: centre on that axis (existing contract).
            var small = new Rect2(0f, 0f, 10f, 6f);
            Vec2 centred = PixelPerfectCameraMath.SnapWithinBounds(
                new Vec2(0f, 0f), grid, small, new Vec2(9f, 6f));
            Check(failures, "small level centres", Near(centred.X, 5f, 1e-6f) && Near(centred.Y, 3f, 1e-6f));
        }

        private static void TestTwoTierConflictIsMeasured(List<string> failures)
        {
            // lcm(48,128)=384 screen px/unit is the only grid where both
            // tiers are integer; at scale 2 the HD texel is 0.75 screen px.
            Check(failures, "common integer grid is 384 px/unit",
                PixelPerfectCameraMath.CommonIntegerPixelsPerUnit % PixelPerfectCameraMath.BasePpu == 0 &&
                PixelPerfectCameraMath.CommonIntegerPixelsPerUnit % PixelPerfectCameraMath.HdPpu == 0);
            PixelPerfectSolution poco = PixelPerfectCameraMath.Solve(1220);
            Check(failures, "HD texel 0.75 screen px at scale 2 (flagged conflict)",
                Near(poco.HdTexelScreenPixels, 0.75f, 1e-6f));
            Check(failures, "base PPU matches ElyraMetrics",
                Near(PixelPerfectCameraMath.BasePpu, ElyraMetrics.PixelsPerUnit, 1e-6f));
        }

        private static void TestDegenerateInputs(List<string> failures)
        {
            PixelPerfectSolution none = PixelPerfectCameraMath.Solve(0);
            Check(failures, "zero height -> designed ortho, no crash",
                Near(none.OrthoHalfHeight, ElyraMetrics.CameraOrthoHalfHeight, 1e-6f) &&
                none.SnapGridUnits > 0f);
            Check(failures, "zero grid is identity",
                Near(PixelPerfectCameraMath.SnapAxis(1.5f, 0f), 1.5f, 1e-7f));
        }
    }
}
