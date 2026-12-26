using System;

namespace Eclipsia.Core
{
    /// <summary>
    /// Camera contract (level_design): deadzone overflow only, eased lookahead
    /// in the move direction, clamp the VIEW (not the centre) to level bounds,
    /// frame-rate-independent smoothing, hard-cut on teleport/respawn.
    /// Pure math so headless tests can assert trail distance at two frame rates.
    /// Render-space in, render-space out.
    /// </summary>
    public sealed class CameraRigMath
    {
        public Vec2 Position;          // camera centre, render space
        public Vec2 DeadzoneHalf = new Vec2(
            ElyraMetrics.CameraDeadzoneHalfWidth, ElyraMetrics.CameraDeadzoneHalfHeight);
        public float LookaheadDistance = ElyraMetrics.CameraLookahead;
        public float SmoothRate = 6f;  // 1-exp(-rate*dt)
        public Rect2 ViewBounds;       // level bounds in render space
        public Vec2 ViewHalfSize;      // half view size at current aspect

        private Vec2 _lookahead;

        public void SnapTo(Vec2 targetRender)
        {
            _lookahead = Vec2.Zero;
            Position = ClampView(targetRender);
        }

        /// <summary>Advance one render frame. targetRender = Elyra foot render pos,
        /// moveDirRender = normalised movement direction in render space (or zero).</summary>
        public Vec2 Update(Vec2 targetRender, Vec2 moveDirRender, float dt)
        {
            if (dt <= 0f) return Position;

            // Eased lookahead: builds while moving, decays when still.
            Vec2 wantLook = moveDirRender.LengthSquared > 1e-6f
                ? moveDirRender.Normalized * LookaheadDistance
                : Vec2.Zero;
            float lookK = 1f - (float)Math.Exp(-3.5f * dt);
            _lookahead += (wantLook - _lookahead) * lookK;

            Vec2 focus = targetRender + _lookahead;

            // Deadzone: camera goal moves only by the overflow beyond the box.
            Vec2 goal = Position;
            float dx = focus.X - Position.X;
            float dy = focus.Y - Position.Y;
            if (dx > DeadzoneHalf.X) goal.X = focus.X - DeadzoneHalf.X;
            else if (dx < -DeadzoneHalf.X) goal.X = focus.X + DeadzoneHalf.X;
            if (dy > DeadzoneHalf.Y) goal.Y = focus.Y - DeadzoneHalf.Y;
            else if (dy < -DeadzoneHalf.Y) goal.Y = focus.Y + DeadzoneHalf.Y;

            float k = 1f - (float)Math.Exp(-SmoothRate * dt);
            Position += (goal - Position) * k;
            Position = ClampView(Position);
            return Position;
        }

        /// <summary>Clamp so the whole view stays inside bounds; if the view is
        /// larger than the bounds on an axis, centre on that axis.</summary>
        public Vec2 ClampView(Vec2 centre)
        {
            float x = ClampAxis(centre.X, ViewBounds.X + ViewHalfSize.X, ViewBounds.MaxX - ViewHalfSize.X,
                                ViewBounds.Center.X);
            float y = ClampAxis(centre.Y, ViewBounds.Y + ViewHalfSize.Y, ViewBounds.MaxY - ViewHalfSize.Y,
                                ViewBounds.Center.Y);
            return new Vec2(x, y);
        }

        private static float ClampAxis(float v, float min, float max, float centre)
        {
            if (min > max) return centre;
            if (v < min) return min;
            if (v > max) return max;
            return v;
        }
    }
}
