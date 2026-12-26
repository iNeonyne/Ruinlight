using System.Collections.Generic;
using Eclipsia.Core.Combat;
using Eclipsia.Data;
using Eclipsia.Core.Difficulty;
using Eclipsia.Core.Save;
using Eclipsia.Core.Streaming;
using Eclipsia.Gameplay.Combat;
using Eclipsia.Gameplay.Content;
using Eclipsia.Gameplay.Dialogue;
using Eclipsia.Gameplay.Enemies;
using Eclipsia.Gameplay.Sanctuary;
using Eclipsia.Gameplay.Streaming;
using Eclipsia.Presentation.Hud;
using NUnit.Framework;

namespace Eclipsia.Tests
{
    /// <summary>EditMode wrappers over the framework-free self-test suites.
    /// Each suite's RunAll() returns failure strings; empty = pass. The same
    /// suites run headless without Unity via Tools/run_self_tests.sh, so a
    /// failure here reproduces there (and vice versa).</summary>
    public sealed class SelfTestWrappers
    {
        [Test] public void CombatCore() { AssertPass(CombatSelfTests.RunAll()); }
        [Test] public void AttackChainAndPricing() { AssertPass(AttackSelfTests.RunAll()); }
        [Test] public void CrystalForms() { AssertPass(CrystalFormsSelfTests.RunAll()); }
        [Test] public void CrystalFormWiring() { AssertPass(CrystalFormWiringSelfTests.RunAll()); }
        [Test] public void SaveIntegrity() { AssertPass(SaveSelfTests.RunAll()); }
        [Test] public void StreamingResidency() { AssertPass(StreamingSelfTests.RunAll()); }
        [Test] public void AddressableCellLoader() { AssertPass(AddressableCellLoaderSelfTests.RunAll()); }
        [Test] public void AttackVerb() { AssertPass(AttackVerbSelfTests.RunAll()); }
        [Test] public void Enemies() { AssertPass(EnemySelfTests.RunAll()); }
        [Test] public void Sanctuary() { AssertPass(SanctuarySelfTests.RunAll()); }
        [Test] public void Hud() { AssertPass(HudSelfTests.RunAll()); }
        [Test] public void IntegratorWiring() { AssertPass(IntegratorSelfTests.RunAll()); }
        [Test] public void DifficultyPresets() { AssertPass(DifficultySelfTests.RunAll()); }
        [Test] public void Chapter1Slice() { AssertPass(Chapter1SelfTests.RunAll()); }
        [Test] public void Dialogue() { AssertPass(DialogueSelfTests.RunAll()); }
        [Test] public void DifficultyChapterWiring() { AssertPass(DifficultyChapterWiringSelfTests.RunAll()); }
        [Test] public void WestMap() { AssertPass(WestMapSelfTests.RunAll()); }
        [Test] public void PlaceholderVisuals() { AssertPass(PlaceholderVisualSelfTests.RunAll()); }

        private static void AssertPass(List<string> failures)
        {
            Assert.IsEmpty(failures, string.Join("\n", failures.ToArray()));
        }
    }
}
