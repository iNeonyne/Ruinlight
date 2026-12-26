// Eclipsia Framework V2 ticket B - touch HUD layout (pure math, no UnityEngine).
// Landscape action RPG: left-thumb stick, right-thumb action arc, centre
// third kept clear of controls, everything critical inside the safe area.
// One scaling policy game-wide (ui-systems-specs): reference 1920x1080,
// match 0.5 (log interpolation, same as CanvasScaler ScaleWithScreenSize),
// so this layout survives the later uGUI migration unchanged.
// All rects are screen pixels, top-left origin (IMGUI convention).
// Sizes are authored in reference pixels and multiplied by Scale; at the
// POCO X6 Pro (2712x1220, ~446 dpi) Scale ~= 1.26, so a 144 ref-px button
// is ~182 device px ~= 65 dp - inside the 64-84 dp touch-target floor.
using System;
using Eclipsia.Core;

namespace Eclipsia.Presentation.Hud
{
    /// <summary>One circular touch target: centre + radius, screen px.</summary>
    public struct HudCircle
    {
        public Vec2 Center;
        public float Radius;

        public HudCircle(Vec2 center, float radius) { Center = center; Radius = radius; }

        public bool Contains(Vec2 p)
        {
            float dx = p.X - Center.X, dy = p.Y - Center.Y;
            return dx * dx + dy * dy <= Radius * Radius;
        }

        public Rect2 Bounds
        {
            get { return new Rect2(Center.X - Radius, Center.Y - Radius, Radius * 2f, Radius * 2f); }
        }

        public float DistanceTo(HudCircle other)
        {
            float dx = Center.X - other.Center.X, dy = Center.Y - other.Center.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }
    }

    /// <summary>
    /// Fully resolved HUD geometry for one screen size + safe area.
    /// Recompute on size/orientation/safe-area change only, never per frame.
    /// Mirrored = left-handed option: same layout flipped horizontally,
    /// not a second HUD.
    /// </summary>
    public struct HudLayout
    {
        public float ScreenWidth;
        public float ScreenHeight;
        public float Scale;
        public bool Mirrored;
        public Rect2 Safe;          // safe area, top-left origin, px

        public Rect2 HpBar;
        public Rect2 RepairBar;
        public Rect2 UltBar;
        public Rect2 ObjectiveLine; // under the bar stack, top-left
        public Rect2 BossBar;       // top-centre, segmented by phase

        public HudCircle StickBase; // home position; floating origin clamps near it
        public float StickKnobRadius;
        public Rect2 StickZone;     // where a touch may claim the stick

        public HudCircle Attack;
        public HudCircle Dash;
        public HudCircle Skill1;    // current form Skill 1
        public HudCircle Skill2;    // current form Skill 2
        public HudCircle Skill3;    // current form Skill 3
        public HudCircle Ultimate;  // current form Eclipse variant
        public HudCircle Repair;    // crystal repair (spends repair energy)
        public HudCircle Form;      // cycle crystal form (CF-2; hidden
                                    // until a 2nd form unlocks, geometry
                                    // always reserved so nothing shifts)

        public const float ReferenceWidth = 1920f;
        public const float ReferenceHeight = 1080f;

        /// <summary>CanvasScaler match-0.5 scale, clamped so tiny/huge screens stay usable.</summary>
        public static float ComputeScale(float screenWidth, float screenHeight)
        {
            if (screenWidth <= 0f || screenHeight <= 0f) return 1f;
            double logW = Math.Log(screenWidth / ReferenceWidth);
            double logH = Math.Log(screenHeight / ReferenceHeight);
            double scale = Math.Exp(0.5 * logW + 0.5 * logH);
            if (scale < 0.45) scale = 0.45;
            if (scale > 2.0) scale = 2.0;
            return (float)scale;
        }

        /// <summary>
        /// Unity Screen.safeArea is bottom-left origin; convert to top-left.
        /// Empty/invalid reports (mid-rotation) fall back to the full screen;
        /// the view additionally keeps its last good layout (see TouchHud).
        /// </summary>
        public static Rect2 SafeRectTopLeft(
            float screenWidth, float screenHeight,
            float safeX, float safeY, float safeW, float safeH)
        {
            if (screenWidth <= 0f || screenHeight <= 0f)
                return new Rect2(0f, 0f, Math.Max(0f, screenWidth), Math.Max(0f, screenHeight));
            if (safeW <= 0f || safeH <= 0f)
                return new Rect2(0f, 0f, screenWidth, screenHeight);
            float x = Clamp(safeX, 0f, screenWidth);
            float yTop = Clamp(screenHeight - (safeY + safeH), 0f, screenHeight);
            float w = Clamp(safeW, 0f, screenWidth - x);
            float h = Clamp(safeH, 0f, screenHeight - yTop);
            if (w <= 0f || h <= 0f) return new Rect2(0f, 0f, screenWidth, screenHeight);
            return new Rect2(x, yTop, w, h);
        }

        public static HudLayout Compute(
            float screenWidth, float screenHeight, Rect2 safeTopLeft, bool mirrored)
        {
            float s = ComputeScale(screenWidth, screenHeight);
            Rect2 safe = safeTopLeft;
            // Inset critical HUD from the safe edge; decor may bleed, controls may not.
            float margin = 24f * s;
            Rect2 inner = new Rect2(
                safe.X + margin, safe.Y + margin,
                Math.Max(0f, safe.W - margin * 2f), Math.Max(0f, safe.H - margin * 2f));

            var layout = new HudLayout();
            layout.ScreenWidth = screenWidth;
            layout.ScreenHeight = screenHeight;
            layout.Scale = s;
            layout.Mirrored = mirrored;
            layout.Safe = safe;

            // Bars: top-left stack, survival first (HP > repair > ult).
            float barX = inner.X;
            float barY = inner.Y;
            layout.HpBar = new Rect2(barX, barY, 440f * s, 36f * s);
            layout.RepairBar = new Rect2(barX, barY + 46f * s, 360f * s, 24f * s);
            layout.UltBar = new Rect2(barX, barY + 80f * s, 360f * s, 24f * s);
            layout.ObjectiveLine = new Rect2(barX, barY + 112f * s, 640f * s, 34f * s);
            // Boss bar: top-centre, clear of the left bar stack and the
            // top-right repair button at every supported aspect.
            float bossW = Math.Min(760f * s, inner.W * 0.44f);
            layout.BossBar = new Rect2(
                inner.X + (inner.W - bossW) * 0.5f, inner.Y, bossW, 30f * s);

            // Stick: bottom-left home, generous claim zone on the left side only.
            Vec2 stickCenter = new Vec2(inner.X + 170f * s, inner.MaxY - 170f * s);
            layout.StickBase = new HudCircle(stickCenter, 115f * s);
            layout.StickKnobRadius = 52f * s;
            float zoneW = Math.Min(inner.W * 0.42f, 640f * s);
            layout.StickZone = new Rect2(
                inner.X, inner.Y + inner.H * 0.35f, zoneW, inner.H * 0.65f);

            // Right-thumb arc around Attack. Offsets/radii in reference px;
            // every pair keeps a clear gap (asserted in HudSelfTests).
            Vec2 atk = new Vec2(inner.MaxX - 165f * s, inner.MaxY - 175f * s);
            layout.Attack = Circle(atk, 0f, 0f, 92f, s);
            layout.Dash = Circle(atk, -225f, 70f, 72f, s);
            layout.Skill1 = Circle(atk, -185f, -205f, 72f, s);
            layout.Skill2 = Circle(atk, -355f, -120f, 72f, s);
            layout.Skill3 = Circle(atk, -415f, 55f, 72f, s);
            layout.Ultimate = Circle(atk, -30f, -320f, 76f, s);
            // Form sits atop the skill arc, clear of Skill1/Ultimate and
            // outside the centre third at every supported aspect
            // (asserted in HudSelfTests). ASSUMPTION placement - thumb
            // reach is a POCO verdict, not a headless claim.
            layout.Form = Circle(atk, -205f, -380f, 72f, s);
            // Repair sits top-right: reachable without leaving the action
            // side, clear of the arc and of the centre dead zone. (A future
            // minimap/pause ticket must not also claim this corner.)
            layout.Repair = new HudCircle(
                new Vec2(inner.MaxX - 105f * s, inner.Y + 105f * s), 72f * s);

            if (mirrored) layout = layout.MirroredCopy();
            return layout;
        }

        private static HudCircle Circle(Vec2 anchor, float dx, float dy, float radius, float s)
        {
            return new HudCircle(new Vec2(anchor.X + dx * s, anchor.Y + dy * s), radius * s);
        }

        private HudLayout MirroredCopy()
        {
            HudLayout m = this;
            m.HpBar = Mirror(HpBar);
            m.RepairBar = Mirror(RepairBar);
            m.UltBar = Mirror(UltBar);
            m.ObjectiveLine = Mirror(ObjectiveLine);
            m.BossBar = Mirror(BossBar);
            m.StickBase = Mirror(StickBase);
            m.StickZone = Mirror(StickZone);
            m.Attack = Mirror(Attack);
            m.Dash = Mirror(Dash);
            m.Skill1 = Mirror(Skill1);
            m.Skill2 = Mirror(Skill2);
            m.Skill3 = Mirror(Skill3);
            m.Ultimate = Mirror(Ultimate);
            m.Repair = Mirror(Repair);
            m.Form = Mirror(Form);
            return m;
        }

        private Rect2 Mirror(Rect2 r)
        {
            return new Rect2(ScreenWidth - r.X - r.W, r.Y, r.W, r.H);
        }

        private HudCircle Mirror(HudCircle c)
        {
            return new HudCircle(new Vec2(ScreenWidth - c.Center.X, c.Center.Y), c.Radius);
        }

        /// <summary>Button for an action (stick/bars are not actions).</summary>
        public HudCircle ButtonFor(HudAction action)
        {
            switch (action)
            {
                case HudAction.Attack: return Attack;
                case HudAction.Dash: return Dash;
                case HudAction.Skill1: return Skill1;
                case HudAction.Skill2: return Skill2;
                case HudAction.Skill3: return Skill3;
                case HudAction.Ultimate: return Ultimate;
                case HudAction.Repair: return Repair;
                case HudAction.Form: return Form;
                default: return Attack;
            }
        }

        /// <summary>
        /// Clamp a floating stick origin so the whole base stays inside the
        /// safe area (thumb may land anywhere in the zone; base follows).
        /// </summary>
        public Vec2 ClampStickOrigin(Vec2 desired)
        {
            float r = StickBase.Radius;
            float x = Clamp(desired.X, Safe.X + r, Safe.MaxX - r);
            float y = Clamp(desired.Y, Safe.Y + r, Safe.MaxY - r);
            return new Vec2(x, y);
        }

        internal static float Clamp(float v, float lo, float hi)
        {
            if (hi < lo) return lo;
            return v < lo ? lo : (v > hi ? hi : v);
        }
    }

    /// <summary>
    /// Stick response: radial deadzone with rescaling (fine control near
    /// centre), magnitude capped at 1, full tilt = run. Screen space,
    /// y-up (touch positions are converted by the view before calling).
    /// Curve vs sensitivity stay separate settings later; this is the
    /// greybox linear-after-deadzone response.
    /// </summary>
    public static class HudStick
    {
        public const float Deadzone = 0.18f;
        public const float RunThreshold = 0.92f;

        /// <summary>Returns screen-space move vector, magnitude 0..1.</summary>
        public static Vec2 Evaluate(Vec2 origin, Vec2 currentYUp, float baseRadius)
        {
            if (baseRadius <= 0f) return Vec2.Zero;
            Vec2 delta = new Vec2(currentYUp.X - origin.X, currentYUp.Y - origin.Y);
            float mag = delta.Length / baseRadius;
            if (mag <= Deadzone) return Vec2.Zero;
            float scaled = (mag - Deadzone) / (1f - Deadzone);
            if (scaled > 1f) scaled = 1f;
            return delta.Normalized * scaled;
        }

        public static bool IsRun(Vec2 move)
        {
            return move.Length >= RunThreshold;
        }

        /// <summary>
        /// Screen -> ground for the dimetric camera. MUST match
        /// InputSystemAdapter (W moves up-screen, D right-screen); kept as a
        /// copy because that file is outside this ticket's disjoint scope.
        /// Integrator: fold both into one shared helper when merging.
        /// </summary>
        public static Vec2 ScreenToGround(Vec2 screen)
        {
            Vec2 ground = new Vec2(screen.X * 0.5f + screen.Y, screen.Y - screen.X * 0.5f);
            if (ground.Length > 1f) ground = ground.Normalized;
            return ground;
        }
    }
}
