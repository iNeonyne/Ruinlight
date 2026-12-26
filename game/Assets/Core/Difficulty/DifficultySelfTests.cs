// Framework-free self-tests for difficulty presets + fairness clamps.
// Call RunAll() from an EditMode test or headless harness; empty = pass.
using System;
using System.Collections.Generic;
using Eclipsia.Core.Combat;

namespace Eclipsia.Core.Difficulty
{
    public static class DifficultySelfTests
    {
        public static List<string> RunAll()
        {
            var failures = new List<string>();
            PresetOrdering(failures);
            NoOneShotOnAnyPreset(failures);
            CustomExtremesStayFair(failures);
            WindupsNeverBelowFloor(failures);
            CapsNeverMove(failures);
            RecoveryFloorHolds(failures);
            BoundaryApplication(failures);
            CustomLabelling(failures);
            return failures;
        }

        private static DifficultySliders[] AllPresets()
        {
            return new[]
            {
                DifficultyPresets.For(DifficultyPreset.Story),
                DifficultyPresets.For(DifficultyPreset.Standard),
                DifficultyPresets.For(DifficultyPreset.Hard),
            };
        }

        private static void PresetOrdering(List<string> f)
        {
            DifficultySliders story = DifficultyPresets.For(DifficultyPreset.Story);
            DifficultySliders standard = DifficultyPresets.For(DifficultyPreset.Standard);
            DifficultySliders hard = DifficultyPresets.For(DifficultyPreset.Hard);
            Check(f, "standard is authored balance",
                standard.DamageTaken == 1.0 && standard.DamageDealt == 1.0
                && standard.EnemyHp == 1.0 && standard.Windup == 1.0
                && standard.AttackTokenDelta == 0);
            Check(f, "default preset is Standard",
                DifficultyPresets.Default == DifficultyPreset.Standard);
            Check(f, "damage taken story < standard < hard",
                story.DamageTaken < standard.DamageTaken
                && standard.DamageTaken < hard.DamageTaken);
            Check(f, "windup story > standard > hard",
                story.Windup > standard.Windup && standard.Windup > hard.Windup);
            Check(f, "hard windup multiplier inside spec floor",
                hard.Windup >= DifficultyRules.MinWindupMultiplier);
            Check(f, "enemy hp hard is pressure not sponge",
                hard.EnemyHp > 1.0 && hard.EnemyHp <= 1.25);
            Check(f, "story aim help above standard above hard",
                story.SoftAim > standard.SoftAim && standard.SoftAim > hard.SoftAim);
        }

        private static void NoOneShotOnAnyPreset(List<string> f)
        {
            // Authored strike percents (EnemyPricing): 6/11/18/28%.
            var authored = new Dictionary<TelegraphTier, double>
            {
                { TelegraphTier.Light, 0.06 },
                { TelegraphTier.Standard, 0.11 },
                { TelegraphTier.Heavy, 0.18 },
                { TelegraphTier.Signature, 0.28 },
            };
            foreach (DifficultySliders sliders in AllPresets())
            {
                foreach (KeyValuePair<TelegraphTier, double> kv in authored)
                {
                    double pct = DifficultyRules.StrikeDamagePercent(
                        kv.Key, kv.Value, sliders);
                    double bandMin, bandMax;
                    TelegraphRules.DamagePercentBand(kv.Key, out bandMin, out bandMax);
                    Check(f, "strike within band ceiling " + kv.Key,
                        pct <= bandMax + 1e-9 && pct > 0.0);
                    Check(f, "no one-shot from full HP " + kv.Key,
                        pct < 1.0 && pct <= DifficultyRules.MaxSingleStrikePercent);
                }
            }
            DifficultySliders hard = DifficultyPresets.For(DifficultyPreset.Hard);
            Near(f, "hard signature capped at 35% ceiling",
                DifficultyRules.StrikeDamagePercent(
                    TelegraphTier.Signature, 0.28, hard), 0.35);
            Near(f, "hard heavy capped at 22% ceiling",
                DifficultyRules.StrikeDamagePercent(
                    TelegraphTier.Heavy, 0.18, hard), 0.22);
            Near(f, "standard signature is authored 28%",
                DifficultyRules.StrikeDamagePercent(TelegraphTier.Signature, 0.28,
                    DifficultyPresets.For(DifficultyPreset.Standard)), 0.28);
            Near(f, "story signature gentler",
                DifficultyRules.StrikeDamagePercent(TelegraphTier.Signature, 0.28,
                    DifficultyPresets.For(DifficultyPreset.Story)), 0.28 * 0.55);
            // Same-tick melt guard: three capped signatures in one tick.
            Near(f, "same-tick melt capped",
                DifficultyRules.CapSameTickDamagePercent(0.35 * 3),
                DifficultyRules.MaxSameTickDamagePercent);
            Check(f, "same-tick cap cannot one-shot",
                DifficultyRules.MaxSameTickDamagePercent < 1.0);
            // Absolute damage scales with max HP, percent does not move.
            Near(f, "strike damage scales with max HP",
                DifficultyRules.StrikeDamage(
                    TelegraphTier.Signature, 0.28, 2000.0, hard), 700.0);
        }

        private static void CustomExtremesStayFair(List<string> f)
        {
            var extreme = new DifficultySliders
            {
                DamageTaken = 99.0,
                DamageDealt = 0.01,
                EnemyHp = 99.0,
                Windup = 0.01,
                EnemyRecovery = 0.01,
                SoftAim = 99.0,
                AttackTokenDelta = 99,
            };
            DifficultySliders clamped = DifficultyRules.ClampSliders(extreme);
            Check(f, "custom sliders clamp to legal ranges",
                clamped.DamageTaken == DifficultyRules.MaxDamageTaken
                && clamped.Windup == DifficultyRules.MinWindupMultiplier
                && clamped.AttackTokenDelta == 1);
            foreach (TelegraphTier tier in Enum.GetValues(typeof(TelegraphTier)))
            {
                double pct = DifficultyRules.StrikeDamagePercent(tier, 0.35, extreme);
                Check(f, "custom extreme still no one-shot " + tier,
                    pct <= DifficultyRules.MaxSingleStrikePercent);
                double windup = DifficultyRules.WindupSeconds(tier, 2.0, extreme);
                Check(f, "custom extreme windup legal " + tier,
                    TelegraphRules.IsWindupLegal(tier, windup));
            }
            var nan = DifficultyPresets.For(DifficultyPreset.Standard);
            nan.DamageTaken = double.NaN;
            Check(f, "NaN slider falls back safe",
                DifficultyRules.StrikeDamagePercent(
                    TelegraphTier.Signature, 0.28, nan) <= 0.35);
        }

        private static void WindupsNeverBelowFloor(List<string> f)
        {
            DifficultySliders hard = DifficultyPresets.For(DifficultyPreset.Hard);
            DifficultySliders story = DifficultyPresets.For(DifficultyPreset.Story);
            foreach (TelegraphTier tier in Enum.GetValues(typeof(TelegraphTier)))
            {
                double floor = TelegraphRules.WindupSeconds(tier);
                // Authored exactly at floor: Hard cannot shorten it.
                Near(f, "hard cannot shorten floor windup " + tier,
                    DifficultyRules.WindupSeconds(tier, floor, hard), floor);
                // Authored slack above floor: Hard trims, floor still holds.
                double trimmed = DifficultyRules.WindupSeconds(tier, floor + 0.4, hard);
                Check(f, "hard trims slack only " + tier,
                    trimmed < floor + 0.4 && trimmed >= floor
                    && TelegraphRules.IsWindupLegal(tier, trimmed));
                Check(f, "story lengthens windup " + tier,
                    DifficultyRules.WindupSeconds(tier, floor, story) > floor);
            }
            // Boss authored windups (BossRemnant): sweep .85 heavy, slam
            // .95 heavy, pools 1.0/1.15 standard.
            Near(f, "boss sweep windup holds on hard",
                DifficultyRules.WindupSeconds(TelegraphTier.Heavy, 0.85, hard), 0.85);
            Near(f, "boss pool windup trims slack on hard",
                DifficultyRules.WindupSeconds(TelegraphTier.Standard, 1.0, hard), 0.90);
        }

        private static void CapsNeverMove(List<string> f)
        {
            foreach (DifficultySliders sliders in AllPresets())
            {
                Check(f, "live cap stays 6",
                    DifficultyRules.MaxLiveEnemies(sliders) == 6);
                Check(f, "telegraph cap stays 3",
                    DifficultyRules.MaxConcurrentTelegraphs(sliders) == 3);
                Check(f, "chapter 1 always 1 token",
                    DifficultyRules.AttackTokenCap(1, sliders) == 1);
                for (int chapter = 1; chapter <= 12; chapter++)
                {
                    int cap = DifficultyRules.AttackTokenCap(chapter, sliders);
                    Check(f, "token cap legal ch" + chapter, cap >= 1 && cap <= 3);
                }
            }
            DifficultySliders hard = DifficultyPresets.For(DifficultyPreset.Hard);
            Check(f, "hard adds token from chapter 2",
                DifficultyRules.AttackTokenCap(2, hard)
                    == TelegraphRules.AttackTokenCapForChapter(2) + 1);
            Check(f, "hard late tokens capped at 3",
                DifficultyRules.AttackTokenCap(12, hard) == 3);
        }

        private static void RecoveryFloorHolds(List<string> f)
        {
            DifficultySliders hard = DifficultyPresets.For(DifficultyPreset.Hard);
            Check(f, "recovery floor holds on hard",
                DifficultyRules.EnemyRecoverySeconds(0.45, hard)
                    >= DifficultyRules.MinEnemyRecoverySeconds);
            Near(f, "recovery trims above floor",
                DifficultyRules.EnemyRecoverySeconds(0.90, hard), 0.90 * 0.85);
        }

        private static void BoundaryApplication(List<string> f)
        {
            var selection = new DifficultySelection();
            Check(f, "starts Standard",
                selection.ActiveLabel == DifficultyPreset.Standard
                && !selection.HasPending);
            selection.RequestPreset(DifficultyPreset.Hard);
            Check(f, "change pending, active untouched mid-encounter",
                selection.HasPending
                && selection.ActiveLabel == DifficultyPreset.Standard);
            Check(f, "boundary applies change",
                selection.ApplyAtEncounterBoundary()
                && selection.ActiveLabel == DifficultyPreset.Hard
                && !selection.HasPending);
            Check(f, "second boundary is a no-op",
                !selection.ApplyAtEncounterBoundary());
            selection.RequestResetToDefault();
            selection.ApplyAtEncounterBoundary();
            Check(f, "reset returns to Standard",
                selection.ActiveLabel == DifficultyPreset.Standard);
        }

        private static void CustomLabelling(List<string> f)
        {
            DifficultySliders sliders = DifficultyPresets.For(DifficultyPreset.Story);
            Check(f, "exact bundle labels Story",
                DifficultyPresets.LabelFor(sliders) == DifficultyPreset.Story);
            sliders.DamageTaken += 0.05;
            Check(f, "hand-moved slider labels Custom",
                DifficultyPresets.LabelFor(sliders) == DifficultyPreset.Custom);
            var selection = new DifficultySelection();
            selection.RequestSliders(sliders);
            selection.ApplyAtEncounterBoundary();
            Check(f, "custom selection labels Custom",
                selection.ActiveLabel == DifficultyPreset.Custom);
        }

        private static void Check(List<string> f, string name, bool ok)
        {
            if (!ok) f.Add(name);
        }

        private static void Near(List<string> f, string name, double actual, double expected)
        {
            if (Math.Abs(actual - expected) > 1e-9)
                f.Add(name + " (got " + actual + ", want " + expected + ")");
        }
    }
}
