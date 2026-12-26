using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Data;
using NUnit.Framework;

namespace Eclipsia.Tests
{
    /// <summary>Headless contract tests: iso round-trip, foot-box collision,
    /// height bands, camera deadzone/lookahead/clamp, level-graph soft-locks.</summary>
    public sealed class GreyboxMathTests
    {
        [Test]
        public void IsoRoundTrip_IncludingNegativeAndHeight()
        {
            Vec2[] points = { new Vec2(0, 0), new Vec2(-7.5f, 3.25f), new Vec2(14, 30), new Vec2(-8, -8) };
            for (int i = 0; i < points.Length; i++)
            for (int h = 0; h <= 2; h++)
            {
                Vec2 back = IsoMath.RenderToGround(IsoMath.GroundToRender(points[i], h), h);
                Assert.AreEqual(points[i].X, back.X, 0.001f);
                Assert.AreEqual(points[i].Y, back.Y, 0.001f);
            }
        }

        [Test]
        public void Sorting_SouthInFrontOfNorth_HeightSortsBack()
        {
            int south = IsoMath.SortingOrder(new Vec2(0, -2), 0);
            int north = IsoMath.SortingOrder(new Vec2(0, 2), 0);
            // Front = low on screen = small (x+y) = drawn later = larger order.
            Assert.Greater(south, north);
            int raised = IsoMath.SortingOrder(new Vec2(0, 0), 1);
            int ground = IsoMath.SortingOrder(new Vec2(0, 0), 0);
            Assert.Less(raised, ground);
        }

        [Test]
        public void Facing16_Cardinals()
        {
            Assert.AreEqual(0, IsoMath.Facing16(new Vec2(1, 0)));    // E
            Assert.AreEqual(4, IsoMath.Facing16(new Vec2(0, -1)));   // S
            Assert.AreEqual(8, IsoMath.Facing16(new Vec2(-1, 0)));   // W
            Assert.AreEqual(12, IsoMath.Facing16(new Vec2(0, 1)));   // N
        }

        [Test]
        public void FootBox_SlidesAlongWall_AndRespectsBand()
        {
            var world = new CollisionWorld();
            world.Add(new Blocker("wall", new Rect2(1f, -2f, 0.6f, 4f), 0, false));
            Vec2 moved = world.Move(new Vec2(0, 0), new Vec2(2f, 0.5f), 0);
            Assert.AreEqual(0f, moved.X, 0.001f);   // blocked on X
            Assert.AreEqual(0.5f, moved.Y, 0.001f); // slides on Y
            Vec2 otherBand = world.Move(new Vec2(0, 0), new Vec2(2f, 0f), 1);
            Assert.AreEqual(2f, otherBand.X, 0.001f); // non-tall wall, other band
        }

        [Test]
        public void Stairs_InterpolateHeight_TerraceSetsBand()
        {
            var field = new HeightField();
            field.AddTerrace(new Terrace("t", new Rect2(10, 8, 12, 10), 1));
            field.AddStair(new Stair("s", new Rect2(14, 4, 2, 4), 0, 1, false));
            Assert.AreEqual(0f, field.HeightAt(new Vec2(15, 4)), 0.001f);
            Assert.AreEqual(0.5f, field.HeightAt(new Vec2(15, 6)), 0.001f);
            Assert.AreEqual(1f, field.HeightAt(new Vec2(15, 8)), 0.001f);
            Assert.AreEqual(1, field.BandAt(new Vec2(16, 12)));
            Assert.AreEqual(0, field.BandAt(new Vec2(0, 0)));
        }

        [Test]
        public void Camera_DeadzoneHolds_LookaheadLeads_ClampKeepsViewInside()
        {
            var rig = new CameraRigMath
            {
                ViewBounds = new Rect2(-20, -10, 40, 30),
                ViewHalfSize = new Vec2(10, 6)
            };
            rig.SnapTo(new Vec2(0, 5));
            Vec2 start = rig.Position;
            for (int i = 0; i < 60; i++) rig.Update(new Vec2(0.5f, 5.2f), Vec2.Zero, 1f / 60f);
            Assert.AreEqual(start.X, rig.Position.X, 0.05f); // inside deadzone

            for (int i = 0; i < 180; i++)
                rig.Update(new Vec2(100, 100), new Vec2(1, 0), 1f / 60f);
            Assert.LessOrEqual(rig.Position.X + rig.ViewHalfSize.X, rig.ViewBounds.MaxX + 0.001f);
            Assert.LessOrEqual(rig.Position.Y + rig.ViewHalfSize.Y, rig.ViewBounds.MaxY + 0.001f);
        }

        [Test]
        public void Camera_FrameRateIndependentTrail()
        {
            float Trail(float dt, int steps)
            {
                var rig = new CameraRigMath
                {
                    ViewBounds = new Rect2(-100, -100, 200, 200),
                    ViewHalfSize = new Vec2(10, 6)
                };
                rig.SnapTo(Vec2.Zero);
                for (int i = 0; i < steps; i++)
                    rig.Update(new Vec2(5, 0), new Vec2(1, 0), dt);
                return rig.Position.X;
            }
            float at60 = Trail(1f / 60f, 60);
            float at120 = Trail(1f / 120f, 120);
            Assert.AreEqual(at60, at120, 0.15f);
        }

        [Test]
        public void Gate1A_GraphValid_NoSoftLock()
        {
            List<string> errors = LevelGraphValidator.Validate(Gate1ALevel.Build());
            Assert.IsEmpty(errors, string.Join("\n", errors.ToArray()));
        }
    }
}
