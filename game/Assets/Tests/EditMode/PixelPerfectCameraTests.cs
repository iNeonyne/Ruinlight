using System.Collections.Generic;
using Eclipsia.Core;
using NUnit.Framework;

namespace Eclipsia.Tests
{
    /// <summary>Pixel-perfect camera contract: integer texel scaling where
    /// safe at phone resolutions, snapped fallback elsewhere, grid-stable
    /// presentation inside the clamp bounds. Pure maths; device shimmer
    /// still needs a POCO capture (see Docs/PIXEL-PERFECT-AND-ASSET-NAMING.md).</summary>
    public sealed class PixelPerfectCameraTests
    {
        [Test]
        public void SelfTests_AllPass()
        {
            List<string> failures = PixelPerfectCameraSelfTests.RunAll();
            Assert.IsEmpty(failures, string.Join("\n", failures.ToArray()));
        }

        [Test]
        public void PocoAnd1080_AreIntegerScale2()
        {
            Assert.AreEqual(2, PixelPerfectCameraMath.Solve(1220).IntegerScale);
            Assert.AreEqual(2, PixelPerfectCameraMath.Solve(1080).IntegerScale);
            Assert.IsTrue(PixelPerfectCameraMath.Solve(1220).IsIntegerScale);
        }

        [Test]
        public void Fallback_KeepsDesignedOrtho()
        {
            PixelPerfectSolution s = PixelPerfectCameraMath.Solve(720);
            Assert.IsFalse(s.IsIntegerScale);
            Assert.AreEqual(ElyraMetrics.CameraOrthoHalfHeight, s.OrthoHalfHeight, 1e-6f);
        }
    }
}
