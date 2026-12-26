using System.Collections.Generic;
using Eclipsia.Core.Terrain;
using NUnit.Framework;

namespace Eclipsia.Tests
{
    /// <summary>2:1 iso tile geometry + terrain transition/corner
    /// contract (bible-gap ticket 1/5). The assertions live in the
    /// framework-free TerrainTransitionSelfTests so the headless
    /// harness (Tools/run_self_tests.sh) runs the identical checks
    /// without the Unity editor.</summary>
    public sealed class IsoTileTransitionTests
    {
        [Test]
        public void IsoTileAndTransitionSelfTestsPass()
        {
            List<string> failures = TerrainTransitionSelfTests.RunAll();
            Assert.IsEmpty(failures, string.Join("\n", failures.ToArray()));
        }

        [Test]
        public void BlobSetIs47Pieces20AuthoredUnderFlips()
        {
            Assert.AreEqual(47, TerrainTransition.BlobPieceCount);
            Assert.AreEqual(20, TerrainTransition.AuthoredPieceCount);
        }
    }
}
