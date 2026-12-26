using System;

namespace Eclipsia.Core
{
    /// <summary>
    /// One derived isometric-dimetric transform for the whole game (2:1 ground
    /// diamond). Gameplay lives on the ground plane (x east, y north); render
    /// space is where sprites/cameras live. No magic offsets anywhere else:
    /// every ground/render conversion goes through here, round-trip tested.
    /// </summary>
    public static class IsoMath
    {
        /// <summary>Ground point + height-band lift -> render position (foot pivot).</summary>
        public static Vec2 GroundToRender(Vec2 ground, float heightUnits)
        {
            return new Vec2(
                ground.X - ground.Y,
                (ground.X + ground.Y) * 0.5f + heightUnits * ElyraMetrics.HeightBandLift);
        }

        /// <summary>Inverse of GroundToRender at a known height.</summary>
        public static Vec2 RenderToGround(Vec2 render, float heightUnits)
        {
            float ry = render.Y - heightUnits * ElyraMetrics.HeightBandLift;
            float sum = ry * 2f;          // x + y
            float diff = render.X;        // x - y
            return new Vec2((sum + diff) * 0.5f, (sum - diff) * 0.5f);
        }

        /// <summary>
        /// Foot-Y sorting key: larger = drawn later (in front). Screen Y grows
        /// with (x+y), so front (south-west, small x+y, low on screen) sorts
        /// later; height lifts a sprite up/back, so it sorts earlier at the
        /// same ground point. Props pass their footprint CENTRE (the sprite
        /// card's foot anchor): front-corner sorting drew every tall prop in
        /// front of an actor standing against its front face. Actors pass
        /// their ground position AND their height band — omitting the band
        /// draws them in front of same-band props they stand behind.
        /// </summary>
        public static int SortingOrder(Vec2 footGround, float heightUnits)
        {
            float depth = -(footGround.X + footGround.Y) - heightUnits * ElyraMetrics.HeightBandLift * 1.8f;
            return 1000 + (int)Math.Round(depth * 50f);
        }

        /// <summary>16-direction facing index, fixed order
        /// E,ESE,SE,SSE,S,SSW,SW,WSW,W,WNW,NW,NNW,N,NNE,NE,ENE.
        /// Art facing is separate from the continuous movement vector.</summary>
        public static int Facing16(Vec2 dir)
        {
            if (dir.LengthSquared < 1e-8f) return 4; // S, spawn default
            double angle = Math.Atan2(dir.Y, dir.X); // 0 = east, CCW positive (north)
            // Convert to clockwise-from-east screen order used by the sprite set:
            // index 0=E, 4=S (ground -y), 8=W, 12=N (ground +y).
            double steps = -angle / (Math.PI / 8.0);
            int idx = (int)Math.Round(steps);
            idx %= 16;
            if (idx < 0) idx += 16;
            return idx;
        }

        public static readonly string[] FacingNames =
        {
            "E", "ESE", "SE", "SSE", "S", "SSW", "SW", "WSW",
            "W", "WNW", "NW", "NNW", "N", "NNE", "NE", "ENE"
        };
    }
}
