// Framework-free self-tests for the combat core. Call RunAll() from an
// EditMode test, a debug menu, or any headless harness; empty = pass.
// Covers the canon gates: fixed elements, independent cooldowns, separate
// repair/ultimate pools, ultimate never below 1 HP, dash i-frames,
// never-shorten telegraph, strike-once, caps and TTK bands.
using System;
using System.Collections.Generic;

namespace Eclipsia.Core.Combat
{
    public static class CombatSelfTests
    {
        public static List<string> RunAll()
        {
            var failures = new List<string>();

            // Catalog contract.
            foreach (string error in CombatValidator.ValidateCatalog())
                failures.Add("validator: " + error);

            // Stats and scaling.
            Near(failures, "L1 HP", ElyraStats.MaxHp(1), 1000.0);
            Near(failures, "L1 AP", ElyraStats.AttackPower(1), 100.0);
            Near(failures, "L2 HP", ElyraStats.MaxHp(2), 1050.0);
            Near(failures, "L2 AP", ElyraStats.AttackPower(2), 104.5);
            Near(failures, "level clamps high", ElyraStats.MaxHp(999), ElyraStats.MaxHp(50));
            Near(failures, "level clamps low", ElyraStats.MaxHp(0), 1000.0);

            // Affinity damage at L1 (AP 100).
            Near(failures, "Dawnbrand neutral", ElyraStats.Damage(100, 1.60, Affinity.Neutral, false), 160.0);
            Near(failures, "Dawnbrand weak", ElyraStats.Damage(100, 1.60, Affinity.Weak, false), 216.0);
            Near(failures, "Dawnbrand resisted x0.65", ElyraStats.Damage(100, 1.60, Affinity.Resistant, false), 104.0);
            Near(failures, "immune takes nothing", ElyraStats.Damage(100, 2.60, Affinity.Immune, true), 0.0);
            Near(failures, "Eclipse +35%", ElyraStats.Damage(100, 1.60, Affinity.Neutral, true), 216.0);

            // Ultimate self-damage: 8% of max HP, floor 1, bypasses shield.
            Near(failures, "ult price at full", ElyraStats.UltimateSelfDamage(1000, 1000), 80.0);
            Near(failures, "ult price at 50 HP", ElyraStats.UltimateSelfDamage(50, 1000), 49.0);
            Near(failures, "ult price at 1 HP", ElyraStats.UltimateSelfDamage(1, 1000), 0.0);
            var health = new HealthState(1000);
            health.AddShield(120);
            health.ApplyUltimateSelfDamage();
            Near(failures, "ult bypasses shield (HP)", health.CurrentHp, 920.0);
            Near(failures, "ult bypasses shield (shield)", health.ShieldHp, 120.0);
            Near(failures, "shield absorbs first", health.ApplyDamage(200), 80.0);
            Near(failures, "HP after shielded hit", health.CurrentHp, 840.0);
            Near(failures, "repair heal amount", ElyraStats.RepairHealAmount(1000), 180.0);
            Near(failures, "overheal reported", health.Heal(10000), 160.0);

            // Cooldown independence: Dawnbrand (5 s = 300 ticks) does not touch Umbral.
            var cooldowns = new SkillCooldowns();
            Check(failures, "Dawnbrand casts", cooldowns.TryCast(SkillId.Dawnbrand));
            Check(failures, "Dawnbrand recast refused", !cooldowns.TryCast(SkillId.Dawnbrand));
            Check(failures, "Umbral unaffected", cooldowns.IsReady(SkillId.UmbralLance));
            for (int i = 0; i < 299; i++) cooldowns.Tick();
            Check(failures, "Dawnbrand not ready at 299 ticks", !cooldowns.IsReady(SkillId.Dawnbrand));
            cooldowns.Tick();
            Check(failures, "Dawnbrand ready at 300 ticks", cooldowns.IsReady(SkillId.Dawnbrand));

            // Separate pools.
            var repair = new RepairEnergyPool();
            repair.Add(24);
            Check(failures, "repair refused at 24 energy", !repair.TrySpendRepair());
            repair.Add(1);
            Check(failures, "repair spends at 25 energy", repair.TrySpendRepair());
            Near(failures, "repair pool drained", repair.Current, 0.0);
            var gauge = new UltimateGauge();
            gauge.Add(99);
            Check(failures, "gauge refuses at 99", !gauge.TryConsumeAll());
            gauge.Add(50); // overflow wasted, caps at 100
            Near(failures, "gauge caps", gauge.Current, 100.0);
            Check(failures, "gauge consumes all", gauge.TryConsumeAll());
            Near(failures, "gauge empty after ult", gauge.Current, 0.0);

            // Eclipse timer: 12 s = 720 ticks, refresh never stacks.
            var eclipse = new EclipseState();
            eclipse.Activate();
            Check(failures, "Eclipse active", eclipse.IsActive);
            Near(failures, "Eclipse multiplier", eclipse.DamageMultiplier, 1.35);
            for (int i = 0; i < 720; i++) eclipse.Tick();
            Check(failures, "Eclipse ends after 720 ticks", !eclipse.IsActive);

            // Dash timing and tick quantisation.
            var dash = new DashState();
            Check(failures, "dash starts", dash.TryStart());
            Check(failures, "no i-frames at tick 0", !dash.IsInvulnerable);
            dash.Tick(); dash.Tick();
            Check(failures, "no i-frames at tick 2 (0.033 s)", !dash.IsInvulnerable);
            dash.Tick();
            Check(failures, "i-frames at tick 3 (0.050 s)", dash.IsInvulnerable);
            for (int i = 0; i < 12; i++) dash.Tick(); // tick 15, 0.250 s
            Check(failures, "i-frames at tick 15 (0.250 s)", dash.IsInvulnerable);
            dash.Tick(); // tick 16, 0.267 s
            Check(failures, "i-frames over at tick 16", !dash.IsInvulnerable);
            Check(failures, "dash still moving at tick 16", dash.IsDashing);
            for (int i = 0; i < 4; i++) dash.Tick(); // tick 20, 0.333 s
            Check(failures, "dash movement over at tick 20", !dash.IsDashing);
            Check(failures, "dash not ready before 0.55 s", !dash.IsReady);
            for (int i = 0; i < 13; i++) dash.Tick(); // tick 33, 0.550 s
            Check(failures, "dash ready at tick 33", dash.IsReady);
            Near(failures, "dash distance total", DashRules.DistanceAt(1.0), 3.6);
            Near(failures, "dash distance half", DashRules.DistanceAt(0.16), 1.8);
            Check(failures, "perfect dodge window", DashRules.IsPerfectDodgeTiming(0.09)
                && !DashRules.IsPerfectDodgeTiming(0.10) && !DashRules.IsPerfectDodgeTiming(0.0));

            // Telegraph: legal windups, never shorten, resolve only after windup.
            Check(failures, "light windup legal", TelegraphRules.IsWindupLegal(TelegraphTier.Light, 0.45));
            Check(failures, "short windup illegal", !TelegraphRules.IsWindupLegal(TelegraphTier.Heavy, 0.60));
            string specError;
            Check(failures, "proposal spec validates",
                TelegraphSpec.Proposal(TelegraphTier.Signature, TelegraphShape.Ring, 300).Validate(out specError));
            Check(failures, "zero-damage telegraph invalid",
                !new TelegraphSpec(TelegraphTier.Light, TelegraphShape.Circle, 0.45, 0).Validate(out specError));
            var telegraph = new TelegraphInstance(
                TelegraphSpec.Proposal(TelegraphTier.Light, TelegraphShape.Cone, 80));
            Check(failures, "telegraph cannot be shortened", !telegraph.TryShorten(0.10));
            Near(failures, "windup unchanged after shorten attempt", telegraph.WindupSeconds, 0.45);
            Check(failures, "cannot resolve during telegraph", !telegraph.TryResolve());
            for (int i = 0; i < 27; i++) telegraph.Tick(); // 0.45 s
            Check(failures, "resolves at full windup", telegraph.TryResolve());
            Check(failures, "resolves only once", !telegraph.TryResolve());

            // Strike-once, including dash pass-through and wall clip.
            var strike = new Strike();
            Check(failures, "no overlap, not consumed",
                strike.TryConsume(false, false, false) == StrikeOutcome.NoOverlap && !strike.IsConsumed);
            Check(failures, "dash pass-through consumes",
                strike.TryConsume(true, true, false) == StrikeOutcome.DashConsumed);
            Check(failures, "no lingering hit after i-frames",
                strike.TryConsume(true, false, false) == StrikeOutcome.AlreadyConsumed);
            Check(failures, "wall-stopped strike",
                new Strike().TryConsume(true, false, true) == StrikeOutcome.WallStopped);
            Check(failures, "clean hit",
                new Strike().TryConsume(true, false, false) == StrikeOutcome.CleanHit);

            // Encounter caps: 6 enemies / 3 telegraphs / threat 8-12 std,
            // 14-18 peak / attack tokens 1 Ch.1, 2 standard, 3 late.
            var budget = new EncounterBudget(1, false);
            for (int i = 0; i < 6; i++)
                Check(failures, "enemy " + (i + 1) + " admitted", budget.TryAddEnemy(1));
            Check(failures, "7th enemy refused (count cap)", !budget.TryAddEnemy(0));
            var threatBudget = new EncounterBudget(1, false);
            Check(failures, "threat 12 fits standard pack", threatBudget.TryAddEnemy(12));
            Check(failures, "threat over standard cap refused", !threatBudget.TryAddEnemy(1));
            Check(failures, "threat 13 fits peak pack", new EncounterBudget(1, true).TryAddEnemy(13));
            Check(failures, "threat over peak cap refused",
                !new EncounterBudget(1, true).TryAddEnemy(19));
            int tMin, tMax;
            TelegraphRules.ThreatRange(false, out tMin, out tMax);
            Check(failures, "standard threat range 8-12", tMin == 8 && tMax == 12);
            TelegraphRules.ThreatRange(true, out tMin, out tMax);
            Check(failures, "peak threat range 14-18", tMin == 14 && tMax == 18);
            for (int i = 0; i < 3; i++)
                Check(failures, "telegraph " + (i + 1) + " admitted", budget.TryBeginTelegraph());
            Check(failures, "4th telegraph refused", !budget.TryBeginTelegraph());
            Check(failures, "Ch.1 token 1", budget.TryAcquireAttackToken());
            Check(failures, "Ch.1 2nd token refused", !budget.TryAcquireAttackToken());
            var standardBudget = new EncounterBudget(2, false);
            Check(failures, "standard tokens 1+2",
                standardBudget.TryAcquireAttackToken() && standardBudget.TryAcquireAttackToken());
            Check(failures, "standard 3rd token refused", !standardBudget.TryAcquireAttackToken());
            var lateBudget = new EncounterBudget(TelegraphRules.LateTokenChapterStart, true);
            Check(failures, "late tokens 1+2+3",
                lateBudget.TryAcquireAttackToken() && lateBudget.TryAcquireAttackToken()
                && lateBudget.TryAcquireAttackToken());
            Check(failures, "late 4th token refused", !lateBudget.TryAcquireAttackToken());

            // TTK maths at L1.
            Near(failures, "basic dps L1", TtkBalance.NominalBasicDps(100), 139.655, 0.01);
            Near(failures, "rotation dps upper L1", TtkBalance.RotationDpsUpperBound(100), 203.879, 0.01);
            Near(failures, "Dawnbrand AP/s", TtkBalance.SkillApPerSecond(SkillId.Dawnbrand), 0.32);
            Near(failures, "Umbral AP/s", TtkBalance.SkillApPerSecond(SkillId.UmbralLance), 0.20);
            double minHp, maxHp;
            TtkBalance.EnemyHpRangeForBand(EnemyTier.Standard, TtkBalance.NominalBasicDps(100), out minHp, out maxHp);
            Near(failures, "standard HP min (basic dps)", minHp, 558.6, 0.5);
            Near(failures, "standard HP max (basic dps)", maxHp, 837.9, 0.5);
            Check(failures, "700 HP standard in band at basic dps",
                TtkBalance.IsTtkInBand(EnemyTier.Standard, 700, TtkBalance.NominalBasicDps(100)));
            Check(failures, "realised dps discounts",
                Math.Abs(TtkBalance.RealisedDps(200, 0.9, 0.7, 1.0) - 126.0) < 1e-9);
            Check(failures, "survival failing at margin 1",
                TtkBalance.ClassifySurvival(1.0) == SurvivalVerdict.Failing);
            Check(failures, "dominance P0 over 80%",
                TtkBalance.ClassifyDamageShare(0.85) == DominanceSeverity.P0);

            return failures;
        }

        private static void Check(List<string> failures, string name, bool condition)
        {
            if (!condition) failures.Add(name);
        }

        private static void Near(List<string> failures, string name, double actual, double expected)
        {
            Near(failures, name, actual, expected, 1e-9);
        }

        private static void Near(List<string> failures, string name, double actual, double expected, double tolerance)
        {
            if (Math.Abs(actual - expected) > tolerance)
                failures.Add(name + ": expected " + expected + ", got " + actual);
        }
    }
}
