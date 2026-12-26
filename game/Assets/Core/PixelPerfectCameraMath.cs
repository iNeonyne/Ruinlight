using System;

namespace Eclipsia.Core
{
    /// <summary>
    /// Pixel-perfect orthographic camera maths (bible-gap ticket 4/5).
    /// Pure C# (no UnityEngine) so every phone resolution is headless-testable.
    ///
    /// Contract kept from the existing rig: follow/deadzone/lookahead/view
    /// clamp live in CameraRigMath and are untouched; 60 Hz sim / 120 FPS
    /// render untouched; two PPU tiers kept (48 base, HD 128 props).
    /// This layer only (a) chooses an orthographic half-height that makes
    /// one 48-PPU texel an exact integer number of screen pixels when that
    /// can be done without materially changing the designed view, and
    /// (b) snaps the final camera centre to the screen-pixel grid so the
    /// world does not shimmer/crawl under a slowly moving camera.
    ///
    /// Measured conflict, flagged not silently resolved: integer texels for
    /// BOTH tiers need screen-pixels-per-unit to be a multiple of
    /// lcm(48, 128) = 384, i.e. a 4608 px tall render for the designed
    /// 12-unit view height. No phone does that. The camera therefore grids
    /// to the 48 tier (characters/tiles/UI/VFX/CRY, everything that moves
    /// or is read for fairness); HD 128 props resample non-integer
    /// (0.75 screen px per HD texel at scale 2) and rely on point
    /// filtering + their painterly density. Changing either tier to fix
    /// this is a Neonyne/QC decision (doc 04 section 6 open gap), not a
    /// camera-ticket change.
    ///
    /// Exact view height + integer scale + full-screen fill: pick two.
    /// We pick integer + full-screen and bound the view-height deviation:
    /// shrink at most 10% (never hide much more than designed: telegraphs,
    /// landmarks), grow at most 15% (hero readability / streaming load).
    /// Outside that band (720p, 1440p at the current 6.0 half-height) we
    /// keep the exact designed ortho and snap only: IsIntegerScale=false
    /// is reported, never disguised.
    /// </summary>
    public struct PixelPerfectSolution
    {
        public int ScreenHeightPx;          // base (pre dynamic-resolution) height solved for
        public bool IsIntegerScale;         // false = snapped fallback, exact target ortho
        public int IntegerScale;            // screen px per 48-PPU texel; 0 in fallback
        public float OrthoHalfHeight;       // to assign to Camera.orthographicSize
        public float ScreenPixelsPerUnit;   // screenHeight / (2 * ortho)
        public float TexelScreenPixels;     // 48-tier: integer when IsIntegerScale
        public float HdTexelScreenPixels;   // HD 128 tier: never integer on a phone (see above)
        public float OrthoDeviationFraction;// ortho / targetOrtho - 1
        public float SnapGridUnits;         // world units per screen pixel = 1 / S
    }

    public static class PixelPerfectCameraMath
    {
        public const int BasePpu = 48;              // ElyraMetrics.PixelsPerUnit tier
        public const int HdPpu = 128;               // declared HD props only (doc 04 section 6)
        public const int CommonIntegerPixelsPerUnit = 384; // lcm(48,128): both tiers integer
        public const float MaxShrinkFraction = 0.10f;
        public const float MaxGrowFraction = 0.15f;

        /// <summary>Solve for a landscape phone height (the short axis in
        /// landscape; pass the render height in px at render scale 1).</summary>
        public static PixelPerfectSolution Solve(int screenHeightPx)
        {
            return Solve(screenHeightPx, ElyraMetrics.CameraOrthoHalfHeight, BasePpu);
        }

        public static PixelPerfectSolution Solve(int screenHeightPx, float targetOrthoHalfHeight, int basePpu)
        {
            if (targetOrthoHalfHeight <= 0f) targetOrthoHalfHeight = ElyraMetrics.CameraOrthoHalfHeight;
            if (basePpu <= 0) basePpu = BasePpu;
            if (screenHeightPx <= 0)
            {
                // No display yet (headless/editor boot): exact designed view,
                // grid at 1 texel so snapping is still well-defined.
                return Build(0, false, 0, targetOrthoHalfHeight, targetOrthoHalfHeight, basePpu,
                             basePpu);
            }

            int bestScale = 0;
            float bestOrtho = targetOrthoHalfHeight;
            float bestAbsDeviation = float.MaxValue;
            // k = screen px per texel. ortho(k) = H / (2 * basePpu * k).
            for (int k = 1; k <= 8; k++)
            {
                float ortho = screenHeightPx / (2f * basePpu * k);
                float deviation = ortho / targetOrthoHalfHeight - 1f;
                if (deviation < -MaxShrinkFraction || deviation > MaxGrowFraction) continue;
                float abs = Math.Abs(deviation);
                // Tie: prefer the smaller k (larger view, fairness first).
                if (abs < bestAbsDeviation - 1e-6f)
                {
                    bestAbsDeviation = abs;
                    bestScale = k;
                    bestOrtho = ortho;
                }
            }

            if (bestScale == 0)
            {
                float s = screenHeightPx / (2f * targetOrthoHalfHeight);
                return Build(screenHeightPx, false, 0, targetOrthoHalfHeight,
                             targetOrthoHalfHeight, basePpu, s);
            }
            return Build(screenHeightPx, true, bestScale, bestOrtho,
                         targetOrthoHalfHeight, basePpu, basePpu * (float)bestScale);
        }

        private static PixelPerfectSolution Build(int screenHeightPx, bool integer, int scale,
            float ortho, float targetOrtho, int basePpu, float screenPixelsPerUnit)
        {
            return new PixelPerfectSolution
            {
                ScreenHeightPx = screenHeightPx,
                IsIntegerScale = integer,
                IntegerScale = scale,
                OrthoHalfHeight = ortho,
                ScreenPixelsPerUnit = screenPixelsPerUnit,
                TexelScreenPixels = screenPixelsPerUnit / basePpu,
                HdTexelScreenPixels = screenPixelsPerUnit / HdPpu,
                OrthoDeviationFraction = ortho / targetOrtho - 1f,
                SnapGridUnits = screenPixelsPerUnit > 0f ? 1f / screenPixelsPerUnit : 1f / basePpu,
            };
        }

        /// <summary>Snap grid for the actually-rendered height. Dynamic
        /// resolution (quality ladder render scale &lt; 1) changes the
        /// effective height and therefore breaks integer texels; the ortho
        /// is deliberately NOT re-solved then (that would pop the view
        /// size mid-combat), only the snap grid follows the real pixels.
        /// Callers must report integer-ness as degraded while scale != 1.</summary>
        public static float EffectiveSnapGridUnits(int effectivePixelHeight, float orthoHalfHeight)
        {
            if (effectivePixelHeight <= 0 || orthoHalfHeight <= 0f) return 1f / BasePpu;
            return 2f * orthoHalfHeight / effectivePixelHeight;
        }

        /// <summary>Round to the nearest grid point, halves away from the
        /// floor side deterministically for negative coordinates too.</summary>
        public static float SnapAxis(float value, float gridUnits)
        {
            if (gridUnits <= 0f) return value;
            return (float)(Math.Floor(value / gridUnits + 0.5) * gridUnits);
        }

        public static Vec2 Snap(Vec2 position, float gridUnits)
        {
            return new Vec2(SnapAxis(position.X, gridUnits), SnapAxis(position.Y, gridUnits));
        }

        /// <summary>
        /// Snap the final camera centre (rig + shake, shake still last)
        /// to the screen-pixel grid without ever letting the view leave
        /// the authored bounds: the snapped point is pulled to the nearest
        /// grid point inside the clamp range. Clamp wins over snap when
        /// the range holds no grid point or the level is smaller than the
        /// view on an axis (centre, matching CameraRigMath.ClampView).
        /// Interior movement is therefore grid-stable (no subpixel
        /// shimmer); only the last half screen-pixel at a bound can be
        /// off-grid, which is invisible next to showing outside the level.
        /// </summary>
        public static Vec2 SnapWithinBounds(Vec2 position, float gridUnits, Rect2 viewBounds, Vec2 viewHalfSize)
        {
            return new Vec2(
                SnapAxisWithin(position.X, gridUnits, viewBounds.X + viewHalfSize.X,
                               viewBounds.MaxX - viewHalfSize.X, viewBounds.Center.X),
                SnapAxisWithin(position.Y, gridUnits, viewBounds.Y + viewHalfSize.Y,
                               viewBounds.MaxY - viewHalfSize.Y, viewBounds.Center.Y));
        }

        private static float SnapAxisWithin(float value, float grid, float min, float max, float centre)
        {
            if (min > max) return centre;              // level smaller than view: centre
            float clamped = value < min ? min : (value > max ? max : value);
            if (grid <= 0f) return clamped;
            float snapped = SnapAxis(clamped, grid);
            if (snapped < min) snapped = (float)(Math.Ceiling(min / grid) * grid);
            else if (snapped > max) snapped = (float)(Math.Floor(max / grid) * grid);
            // Range narrower than one grid step with no grid point inside:
            // keep the exact clamp rather than showing outside the level.
            if (snapped < min || snapped > max) return clamped;
            return snapped;
        }
    }
}
