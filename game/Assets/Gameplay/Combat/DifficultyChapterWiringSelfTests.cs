// Integrator wiring fixtures for Ticket B hooks: difficulty pricing /
// windup / tokens / boundary application in the live systems, and
// Chapter1 step + difficulty persistence through GameSaveSession.
// Framework-free RunAll() -> failures; empty = pass.
using System;
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Core.Difficulty;
using Eclipsia.Core.Save;
using Eclipsia.Gameplay.Content;
using Eclipsia.Gameplay.Enemies;
using Eclipsia.Gameplay.Sanctuary;

namespace Eclipsia.Gameplay.Combat
{
    public static class DifficultyChapterWiringSelfTests
    {
        private static void Check(List<string> failures, string name, bool condition)
        {
            if (!condition) failures.Add(name);
        }

        private static void Near(List<string> failures, string name,
            double actual, double expected, double tolerance)
        {
            if (Math.Abs(actual - expected) > tolerance)
                failures.Add(name + ": expected " + expected + ", got " + actual);
        }

        public static List<string> RunAll()
        {
            var failures = new List<string>();
            StrikePricingAtResolve(failures);
            WindupAndRecoveryWiring(failures);
            TokenCapsAndBoundary(failures);
            EnemyAndBossHpPricing(failures);
            PlayerSidePricing(failures);
            StepAndDifficultyPersistence(failures);
            RestoreReconciliation(failures);
            return failures;
        }

        private static DifficultySelection Selection(DifficultyPreset preset)
        {
            return new DifficultySelection(DifficultyPresets.For(preset));
        }

        /// <summary>The bootstrap's resolve-time formula, exercised directly:
        /// authored percent stays in-band on the spec, difficulty prices
        /// the landed strike, same-tick cap bounds the sum.</summary>
        private static void StrikePricingAtResolve(List<string> failures)
        {
            double maxHp = ElyraStats.MaxHp(1);
            // Standard = authored exactly.
            Near(failures, "standard strike = authored",
                DifficultyRules.StrikeDamage(TelegraphTier.Heavy, 0.18, maxHp,
                    DifficultyPresets.For(DifficultyPreset.Standard)),
                maxHp * 0.18, 0.001);
            // Story goes below the heavy band floor (0.14) at resolve -
            // which is why the spec itself must keep the authored value.
            double story = DifficultyRules.StrikeDamagePercent(
                TelegraphTier.Heavy, 0.18,
                DifficultyPresets.For(DifficultyPreset.Story));
            Check(failures, "story strike below band floor at resolve",
                story < 0.14 && story > 0.0);
            var spec = new TelegraphSpec(TelegraphTier.Heavy,
                TelegraphShape.Circle, TelegraphRules.WindupSeconds(TelegraphTier.Heavy),
                0.18, maxHp);
            string error;
            Check(failures, "authored spec still band-legal",
                spec.ValidateAgainst(maxHp, out error));
            // Hard pushes toward, never past, the band ceiling.
            double hard = DifficultyRules.StrikeDamagePercent(
                TelegraphTier.Signature, 0.28,
                DifficultyPresets.For(DifficultyPreset.Hard));
            Check(failures, "hard signature capped at 35% ceiling",
                hard <= 0.35 + 1e-9 && hard > 0.28);
            // Same-tick melt guard: two signature strikes in one tick.
            double first = DifficultyRules.CapSameTickDamagePercent(hard);
            double secondAllowed = DifficultyRules.CapSameTickDamagePercent(
                first + hard) - first;
            Check(failures, "same-tick combined cap holds",
                first + secondAllowed
                    <= DifficultyRules.MaxSameTickDamagePercent + 1e-9);
        }

        private static void WindupAndRecoveryWiring(List<string> failures)
        {
            // Brain telegraph windup: Story longer, Hard never below floor.
            foreach (DifficultyPreset preset in new[]
                     { DifficultyPreset.Story, DifficultyPreset.Hard })
            {
                var pool = new AttackTokenPool(TokenPhase.Chapter1);
                var brain = new EnemyBrain(1, EnemyRole.FrontLine,
                    EnemyModifier.None, Vec2.Zero, pool,
                    ElyraStats.MaxHp(1), 0.0, Selection(preset));
                var perception = new EnemyPerception
                {
                    PlayerPosition = new Vec2(1f, 0f),
                    PlayerVisible = true,
                };
                for (int i = 0; i < 600 && !brain.IsTelegraphing; i++)
                    brain.Tick(perception);
                Check(failures, preset + " brain telegraphs",
                    brain.IsTelegraphing);
                if (!brain.IsTelegraphing) continue;
                double floor = TelegraphRules.WindupSeconds(
                    brain.Profile.DefaultTier);
                double windup = brain.ActiveTelegraph.Spec.WindupSeconds;
                Check(failures, preset + " windup at/above tier floor",
                    windup >= floor - 1e-9);
                if (preset == DifficultyPreset.Story)
                    Check(failures, "story windup lengthened", windup > floor);
            }
            // Boss windups obey the same floor on Hard.
            var boss = new BossRemnant(Vec2.Zero,
                new Rect2(-8f, -6f, 16f, 12f), 1, ElyraStats.MaxHp(1),
                Selection(DifficultyPreset.Hard));
            for (int i = 0; i < 600 && boss.LiveTelegraphCount == 0; i++)
                boss.Tick(new Vec2(2f, 0f), true, false, null);
            Check(failures, "hard boss telegraphs", boss.LiveTelegraphCount > 0);
            for (int i = 0; i < boss.LiveTelegraphs.Count; i++)
            {
                TelegraphSpec spec = boss.LiveTelegraphs[i].Telegraph.Spec;
                Check(failures, "hard boss windup legal " + spec.Tier,
                    TelegraphRules.IsWindupLegal(spec.Tier, spec.WindupSeconds));
            }
        }

        private static void TokenCapsAndBoundary(List<string> failures)
        {
            // Chapter 1: exactly 1 token on every preset, Hard included.
            var ch1 = new EnemyEncounter(1, Selection(DifficultyPreset.Hard));
            Check(failures, "ch1 hard token cap stays 1", ch1.Tokens.TokenCap == 1);
            // Chapter 2 Hard: +1, capped at 3. Pending change applies
            // only at the boundary call.
            var selection = Selection(DifficultyPreset.Standard);
            var ch2 = new EnemyEncounter(2, selection);
            Check(failures, "ch2 standard token cap 2", ch2.Tokens.TokenCap == 2);
            selection.RequestPreset(DifficultyPreset.Hard);
            Check(failures, "pending difficulty does not move tokens yet",
                ch2.Tokens.TokenCap == 2
                && selection.ActiveLabel == DifficultyPreset.Standard);
            Check(failures, "boundary applies pending difficulty",
                ch2.ApplyDifficultyAtEncounterBoundary()
                && selection.ActiveLabel == DifficultyPreset.Hard);
            Check(failures, "ch2 hard token cap 3", ch2.Tokens.TokenCap == 3);
            Check(failures, "second boundary is a no-op",
                !ch2.ApplyDifficultyAtEncounterBoundary());
        }

        private static void EnemyAndBossHpPricing(List<string> failures)
        {
            double authored = EnemyPricing.MaxHpFor(
                EnemyRole.FrontLine, EnemyModifier.None, 1);
            var storyBrain = new EnemyBrain(1, EnemyRole.FrontLine,
                EnemyModifier.None, Vec2.Zero,
                new AttackTokenPool(TokenPhase.Chapter1),
                ElyraStats.MaxHp(1), 0.0, Selection(DifficultyPreset.Story));
            var storyActor = new EnemyActor(storyBrain, 1,
                Selection(DifficultyPreset.Story));
            Near(failures, "story enemy HP scaled",
                storyActor.MaxHp, authored * 0.85, 0.001);
            var hardBoss = new BossRemnant(Vec2.Zero,
                new Rect2(-8f, -6f, 16f, 12f), 1, ElyraStats.MaxHp(1),
                Selection(DifficultyPreset.Hard));
            Near(failures, "hard boss HP is pressure not sponge",
                hardBoss.MaxHp, EnemyPricing.RemnantBossMaxHp(1) * 1.15, 0.001);
        }

        private static void PlayerSidePricing(List<string> failures)
        {
            var storyLoop = new CombatLoop(1, Selection(DifficultyPreset.Story));
            Near(failures, "story damage dealt scaled",
                storyLoop.AttackPower, ElyraStats.AttackPower(1) * 1.15, 0.001);
            Check(failures, "story soft-aim widened",
                storyLoop.PricedSoftAimRange > CombatLoop.SoftAimRange);
            var standardLoop = new CombatLoop(1);
            Near(failures, "no selection = standard AP",
                standardLoop.AttackPower, ElyraStats.AttackPower(1), 0.001);
        }

        private sealed class MemoryFileSystem : ISaveFileSystem
        {
            public readonly Dictionary<string, string> Files =
                new Dictionary<string, string>();
            private int _tempCounter;
            public bool Exists(string path) { return Files.ContainsKey(path); }
            public string ReadAllText(string path) { return Files[path]; }
            public string WriteTemp(string destPath, string contents)
            {
                string temp = destPath + ".tmp-" + (++_tempCounter);
                Files[temp] = contents;
                return temp;
            }
            public void Replace(string tempPath, string destPath)
            {
                Files[destPath] = Files[tempPath];
                Files.Remove(tempPath);
            }
            public void Move(string sourcePath, string destPath)
            {
                Files[destPath] = Files[sourcePath];
                Files.Remove(sourcePath);
            }
            public void Delete(string path) { Files.Remove(path); }
        }

        private static void StepAndDifficultyPersistence(List<string> failures)
        {
            var fs = new MemoryFileSystem();
            var store = new SaveStore("saves", fs);
            GameSaveSession session = GameSaveSession.Load(store);
            var slice = new Chapter1Slice();
            slice.OnZoneEntered("sanctuary");
            slice.NotifyDawnbrandResonated();
            Check(failures, "chain at causeway before save",
                slice.CurrentStepId == "ch1_causeway");
            DifficultySliders custom = DifficultyPresets.For(
                DifficultyPreset.Story);
            custom.DamageTaken = 0.70; // hand-moved -> Custom label
            var selection = new DifficultySelection(custom);
            var loop = new CombatLoop(1, selection);
            loop.Unlock(SkillId.Dawnbrand);
            session.CaptureProgress(slice, selection);
            session.CaptureSafeBoundary("western_awakening_battlefield",
                new Vec2(16f, 11f), new SanctuaryService(), loop,
                new[] { "dawnbrand_resonance" }, false, 60);
            string detail;
            Check(failures, "autosave written",
                session.Autosave(true, out detail) == SaveWriteResult.Written);

            GameSaveSession reloaded = GameSaveSession.Load(store);
            Check(failures, "reload has save", reloaded.HasLoadedSave);
            var restoredSlice = new Chapter1Slice();
            Check(failures, "step id round-trips",
                reloaded.RestoreChapter1(restoredSlice) == "ch1_causeway"
                && restoredSlice.DawnbrandUnlocked);
            DifficultySelection restored = reloaded.RestoreDifficulty();
            Check(failures, "custom difficulty round-trips",
                restored.ActiveLabel == DifficultyPreset.Custom
                && Math.Abs(restored.Active.DamageTaken - 0.70) < 1e-9
                && Math.Abs(restored.Active.Windup - 1.30) < 1e-9);
            // A stale chain capture never regresses the stored step.
            reloaded.CaptureProgress(new Chapter1Slice(), restored);
            Check(failures, "step capture never regresses",
                reloaded.Data.CurrentStepId == "ch1_causeway");
        }

        private static void RestoreReconciliation(List<string> failures)
        {
            // Legacy save: boss cleared + Dawnbrand unlocked, no step id.
            var fs = new MemoryFileSystem();
            var store = new SaveStore("saves", fs);
            var legacy = SaveData.NewGame();
            legacy.UnlockedSkillIds.Add("dawnbrand_arc");
            legacy.ClearedEncounterIds.Add(GameSaveSession.Gate1ABossClearedId);
            store.SaveManual(GameSaveSession.ContinueManualSlot, legacy);
            GameSaveSession session = GameSaveSession.Load(store);
            var slice = new Chapter1Slice();
            Check(failures, "boss-cleared legacy save restores complete",
                session.RestoreChapter1(slice) == "ch1_slice_complete"
                && slice.IsComplete);
            Check(failures, "legacy save difficulty defaults standard",
                session.RestoreDifficulty().ActiveLabel
                    == DifficultyPreset.Standard);

            // Dawnbrand-only legacy save restores past the resonance step.
            var fs2 = new MemoryFileSystem();
            var store2 = new SaveStore("saves", fs2);
            var legacy2 = SaveData.NewGame();
            legacy2.UnlockedSkillIds.Add("dawnbrand_arc");
            store2.SaveManual(GameSaveSession.ContinueManualSlot, legacy2);
            var slice2 = new Chapter1Slice();
            Check(failures, "dawnbrand legacy save restores to causeway",
                GameSaveSession.Load(store2).RestoreChapter1(slice2)
                    == "ch1_causeway");
        }
    }
}
