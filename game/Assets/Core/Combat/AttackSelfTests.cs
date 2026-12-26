// Framework-free self-tests for ticket A (attack chain, hit resolution,
// damage pricing, weakness, enemy HP/death). RunAll() empty = pass.
// Headless: Assets/Gameplay/Combat/run-headless-tests.sh, or wire into
// EditMode tests. Numbers at L1 (AP 100) unless stated.
using System;
using System.Collections.Generic;

namespace Eclipsia.Core.Combat
{
    public static class AttackSelfTests
    {
        public static List<string> RunAll()
        {
            var failures = new List<string>();
            ChainTiming(failures);
            ChainBufferAndCancels(failures);
            PricingAndWeakness(failures);
            ArcAndRegistry(failures);
            EnemyHpAndDeath(failures);
            return failures;
        }

        private static void ChainTiming(List<string> failures)
        {
            // Priced duration: 70 ticks = 1.167 s for 1.62 AP.
            Check(failures, "chain total 70 ticks", AttackChainRules.TotalChainTicks == 70);
            Near(failures, "chain seconds match catalog",
                CombatClock.TicksToSeconds(AttackChainRules.TotalChainTicks),
                SkillCatalog.BasicChainDurationSeconds, 0.01);
            Near(failures, "chain ratios sum to catalog total",
                AttackChainRules.SpecFor(0).ApRatio + AttackChainRules.SpecFor(1).ApRatio
                    + AttackChainRules.SpecFor(2).ApRatio,
                SkillCatalog.BasicChainTotalApRatio);
            Check(failures, "finisher wider/longer",
                AttackChainRules.SpecFor(2).RangeUnits > AttackChainRules.SpecFor(0).RangeUnits
                && AttackChainRules.SpecFor(2).ArcDegrees > AttackChainRules.SpecFor(0).ArcDegrees);

            var chain = new AttackChainState();
            Check(failures, "idle before press",
                chain.Phase == SwingPhase.Idle && chain.HitIndex == -1 && !chain.IsHitWindowOpen);
            Check(failures, "press starts hit 1",
                chain.Press() == AttackPressResult.Started
                && chain.Phase == SwingPhase.Startup && chain.HitIndex == 0);
            for (int i = 0; i < 3; i++) chain.Tick();
            Check(failures, "still startup at tick 3", chain.Phase == SwingPhase.Startup);
            AttackTickEvents events = chain.Tick(); // tick 4: startup 70 ms done
            Check(failures, "hit window opens at tick 4",
                chain.IsHitWindowOpen && (events & AttackTickEvents.HitWindowOpened) != 0);
            for (int i = 0; i < 4; i++) chain.Tick();
            Check(failures, "still active at +4", chain.IsHitWindowOpen);
            events = chain.Tick(); // active 5 ticks done
            Check(failures, "hit window closes into recovery",
                chain.Phase == SwingPhase.Recovery
                && (events & AttackTickEvents.HitWindowClosed) != 0);
            for (int i = 0; i < 8; i++) chain.Tick();
            Check(failures, "still recovery at +8 (no early chain)",
                chain.Phase == SwingPhase.Recovery);
            events = chain.Tick(); // recovery 9 ticks, no buffered press
            Check(failures, "unbuffered swing resets to idle",
                chain.Phase == SwingPhase.Idle
                && (events & AttackTickEvents.ChainReset) != 0);
        }

        private static void ChainBufferAndCancels(List<string> failures)
        {
            // Buffered press inside the 120 ms window chains at recovery
            // end - never earlier, so mash cannot beat the priced DPS.
            var chain = new AttackChainState();
            chain.Press();
            Tick(chain, 4 + 5); // into recovery of hit 1 (9 ticks)
            Tick(chain, 2);     // 7 recovery ticks remain = buffer window
            Check(failures, "press in window buffers",
                chain.Press() == AttackPressResult.Buffered && chain.HasBufferedPress);
            Tick(chain, 6);
            Check(failures, "buffer does not shorten recovery",
                chain.Phase == SwingPhase.Recovery && chain.HitIndex == 0);
            AttackTickEvents events = chain.Tick();
            Check(failures, "chain advances to hit 2 at recovery end",
                chain.HitIndex == 1 && chain.Phase == SwingPhase.Startup
                && (events & AttackTickEvents.ChainAdvanced) != 0);

            // Press too early expires: timing is the chain's skill.
            var early = new AttackChainState();
            early.Press();
            early.Press(); // buffered during startup, 18 ticks from chain point
            bool expired = false;
            for (int i = 0; i < 18; i++)
                if ((early.Tick() & AttackTickEvents.BufferedPressExpired) != 0) expired = true;
            Check(failures, "early press expires", expired);
            Check(failures, "expired press does not chain", early.Phase == SwingPhase.Idle);

            // Full chain to finisher, then buffered press restarts at hit 1.
            var full = new AttackChainState();
            full.Press();
            ChainNext(failures, full, 1);
            ChainNext(failures, full, 2);
            Check(failures, "finisher spec", full.CurrentSpec.IsFinisher);
            Tick(full, 7 + 8 + 9); // finisher recovery has 7 ticks left
            full.Press();
            Tick(full, 7);
            Check(failures, "buffered finisher restarts chain at hit 1",
                full.HitIndex == 0 && full.Phase == SwingPhase.Startup);

            // Cancels: recovery only, dash/skill only, never ultimate.
            var cancel = new AttackChainState();
            cancel.Press();
            Check(failures, "no dash cancel in startup",
                !cancel.TryCancel(AttackCancelKind.Dash) && cancel.IsSwinging);
            Tick(cancel, 4);
            Check(failures, "no skill cancel in active",
                !cancel.TryCancel(AttackCancelKind.Skill) && cancel.IsHitWindowOpen);
            Tick(cancel, 5);
            Check(failures, "ultimate never cancels basic",
                !cancel.TryCancel(AttackCancelKind.Ultimate) && cancel.IsSwinging);
            Check(failures, "dash cancels recovery",
                cancel.TryCancel(AttackCancelKind.Dash) && cancel.Phase == SwingPhase.Idle);
            cancel.Press();
            Tick(cancel, 4 + 5);
            cancel.Press(); // buffered, then cancelled: buffer must drop
            Check(failures, "skill cancels recovery",
                cancel.TryCancel(AttackCancelKind.Skill) && !cancel.HasBufferedPress);
        }

        // Advance one full swing, pressing inside the buffer window.
        private static void ChainNext(List<string> failures, AttackChainState chain, int expectHit)
        {
            SwingSpec spec = chain.CurrentSpec;
            Tick(chain, spec.StartupTicks + spec.ActiveTicks
                + spec.RecoveryTicks - AttackChainRules.BufferTicks);
            chain.Press();
            Tick(chain, AttackChainRules.BufferTicks);
            Check(failures, "chained to hit " + (expectHit + 1), chain.HitIndex == expectHit);
        }

        private static void PricingAndWeakness(List<string> failures)
        {
            // Basic chain at AP 100: 42 + 48 + 72 = 162, always neutral.
            Near(failures, "basic hit 1", DamagePricing.PriceBasicHit(100, 0, false).FinalDamage, 42.0);
            Near(failures, "basic hit 2", DamagePricing.PriceBasicHit(100, 1, false).FinalDamage, 48.0);
            Near(failures, "basic finisher", DamagePricing.PriceBasicHit(100, 2, false).FinalDamage, 72.0);
            DamageQuote basic = DamagePricing.PriceBasicHit(100, 2, false);
            Check(failures, "basic has no element/weakness",
                basic.Element == Element.None && basic.Affinity == Affinity.Neutral
                && !basic.IsWeakness);
            // Even vs a Radiance-weak profile the basic quote stays neutral
            // (PriceBasicHit takes no profile by construction); Eclipse
            // still multiplies it.
            Near(failures, "basic under Eclipse", DamagePricing.PriceBasicHit(100, 0, true).FinalDamage, 56.7);

            // Weakness x1.35 / resistant x0.65 / immune x0, fixed elements.
            var weakRadiance = AffinityProfile.WeakTo(Element.Radiance);
            DamageQuote dawn = DamagePricing.PriceSkill(100, SkillId.Dawnbrand, weakRadiance, false);
            Near(failures, "Dawnbrand vs weak", dawn.FinalDamage, 216.0);
            Check(failures, "weakness flagged", dawn.IsWeakness && dawn.Element == Element.Radiance);
            Near(failures, "Dawnbrand vs neutral profile",
                DamagePricing.PriceSkill(100, SkillId.Dawnbrand, AffinityProfile.Neutral, false).FinalDamage, 160.0);
            var resistEmber = new AffinityProfile(Affinity.Neutral, Affinity.Resistant, Affinity.Immune);
            DamageQuote cinder = DamagePricing.PriceSkill(100, SkillId.CinderHalo, resistEmber, false);
            Near(failures, "Cinder vs resistant", cinder.FinalDamage, 71.5);
            Check(failures, "resisted flagged", cinder.IsResisted);
            DamageQuote umbral = DamagePricing.PriceSkill(100, SkillId.UmbralLance, resistEmber, false);
            Near(failures, "Umbral vs immune", umbral.FinalDamage, 0.0);
            Check(failures, "immune flagged", umbral.IsImmune && umbral.TotalMultiplier == 0.0);
            // Weakness and Eclipse stack multiplicatively, named in quote.
            DamageQuote stacked = DamagePricing.PriceSkill(100, SkillId.Dawnbrand, weakRadiance, true);
            Near(failures, "weak + Eclipse stacks", stacked.FinalDamage, 291.6);
            Near(failures, "stacked multiplier named", stacked.TotalMultiplier, 1.35 * 1.35);
            // Eclipse Requiem itself is a buff, never a damage verb.
            Near(failures, "ultimate prices to zero",
                DamagePricing.PriceSkill(100, SkillId.EclipseRequiem, weakRadiance, true).FinalDamage, 0.0);
            // Scaling: AP at L10 flows through unchanged (everything scales).
            Near(failures, "Dawnbrand weak at L10 AP",
                DamagePricing.PriceSkill(ElyraStats.AttackPower(10), SkillId.Dawnbrand, weakRadiance, false).FinalDamage,
                ElyraStats.AttackPower(10) * 1.60 * 1.35);
        }

        private static void ArcAndRegistry(List<string> failures)
        {
            var origin = new Vec2(0f, 0f);
            var east = new Vec2(1f, 0f);
            float range = AttackChainRules.RangeUnits;
            float arc = AttackChainRules.ArcDegrees;
            Check(failures, "target ahead in arc",
                ArcHitTest.IsInArc(origin, east, new Vec2(2f, 0f), 0.3f, range, arc));
            Check(failures, "target behind misses",
                !ArcHitTest.IsInArc(origin, east, new Vec2(-2f, 0f), 0.3f, range, arc));
            Check(failures, "target out of range misses",
                !ArcHitTest.IsInArc(origin, east, new Vec2(3f, 0f), 0.3f, range, arc));
            Check(failures, "radius edge reaches",
                ArcHitTest.IsInArc(origin, east, new Vec2(range + 0.3f, 0f), 0.3f, range, arc));
            Check(failures, "point-blank behind always hits",
                ArcHitTest.IsInArc(origin, east, new Vec2(-0.4f, 0f), 0.3f, range, arc));
            Check(failures, "90 deg off-axis outside 120 arc",
                !ArcHitTest.IsInArc(origin, east, new Vec2(0f, 2f), 0.3f, range, arc));
            Check(failures, "finisher arc catches 70 deg",
                ArcHitTest.IsInArc(origin, east,
                    new Vec2(0.68f, 1.88f), 0.3f,
                    AttackChainRules.FinisherRangeUnits, AttackChainRules.FinisherArcDegrees));
            Check(failures, "zero facing only point-blank",
                !ArcHitTest.IsInArc(origin, Vec2.Zero, new Vec2(2f, 0f), 0.3f, range, arc));

            var registry = new SwingHitRegistry(2);
            Check(failures, "no swing, no register", !registry.TryRegister(1));
            registry.BeginSwing(1);
            Check(failures, "first register", registry.TryRegister(1));
            Check(failures, "same target same swing refused", !registry.TryRegister(1));
            registry.BeginSwing(1); // re-enter same swing: hits persist
            Check(failures, "re-entering swing keeps hits", !registry.TryRegister(1));
            Check(failures, "second target registers", registry.TryRegister(2));
            Check(failures, "capacity cap refuses", !registry.TryRegister(3));
            registry.BeginSwing(2);
            Check(failures, "next swing can hit again", registry.TryRegister(1));
        }

        private static void EnemyHpAndDeath(List<string> failures)
        {
            // Fodder 300 HP at L1: one full chain (162) + Dawnbrand weak
            // (216) kills with overkill reported; death fires once.
            var fodder = new EnemyVitals(300, EnemyTier.Fodder, AffinityProfile.WeakTo(Element.Radiance));
            double dealt = 0.0;
            for (int hit = 0; hit < 3; hit++)
                dealt += fodder.ApplyHit(DamagePricing.PriceBasicHit(100, hit, false)).DamageDealt;
            Near(failures, "full chain dealt", dealt, 162.0);
            Near(failures, "fodder HP after chain", fodder.CurrentHp, 138.0);
            Check(failures, "fodder alive after one chain", !fodder.IsDead && fodder.DeathCount == 0);
            HitOutcome kill = fodder.ApplyHit(
                DamagePricing.PriceSkill(100, SkillId.Dawnbrand, fodder.Affinities, false));
            Check(failures, "weakness skill kills", kill.Died && fodder.IsDead && fodder.DeathCount == 1);
            Near(failures, "kill damage clamped", kill.DamageDealt, 138.0);
            Near(failures, "overkill reported", kill.Overkill, 78.0);
            HitOutcome corpse = fodder.ApplyHit(DamagePricing.PriceBasicHit(100, 0, false));
            Check(failures, "corpse takes nothing, death once",
                corpse.Kind == HitOutcomeKind.AlreadyDead && !corpse.Died && fodder.DeathCount == 1);
            Near(failures, "heal never revives", fodder.Heal(100), 0.0);
            Check(failures, "still dead after heal", fodder.IsDead);

            // Immune: landed hit, zero damage, no death; heal caps.
            var immune = new EnemyVitals(500, EnemyTier.Standard,
                new AffinityProfile(Affinity.Neutral, Affinity.Neutral, Affinity.Immune));
            HitOutcome immuneHit = immune.ApplyHit(
                DamagePricing.PriceSkill(100, SkillId.UmbralLance, immune.Affinities, false));
            Check(failures, "immune outcome",
                immuneHit.Kind == HitOutcomeKind.Immune && immune.CurrentHp == 500.0);
            immune.ApplyHit(DamagePricing.PriceBasicHit(100, 2, false)); // -72
            Near(failures, "heal caps at max", immune.Heal(1000), 72.0);
            Near(failures, "HP fraction full", immune.HpFraction, 1.0);

            // TTK sanity: standard 700 HP is in band at basic DPS and
            // takes between 4 and 5 full chains of pure basics.
            Check(failures, "700 HP standard in TTK band",
                TtkBalance.IsTtkInBand(EnemyTier.Standard, 700, TtkBalance.NominalBasicDps(100)));
            var standard = new EnemyVitals(700, EnemyTier.Standard, AffinityProfile.Neutral);
            int chains = 0;
            while (!standard.IsDead && chains < 10)
            {
                for (int hit = 0; hit < 3; hit++)
                    standard.ApplyHit(DamagePricing.PriceBasicHit(100, hit, false));
                chains++;
            }
            Check(failures, "standard dies on 5th basic chain", chains == 5 && standard.DeathCount == 1);
        }

        private static void Tick(AttackChainState chain, int ticks)
        {
            for (int i = 0; i < ticks; i++) chain.Tick();
        }

        private static void Check(List<string> failures, string name, bool condition)
        {
            if (!condition) failures.Add(name);
        }

        private static void Near(List<string> failures, string name, double actual, double expected)
        {
            Near(failures, name, actual, expected, 1e-9);
        }

        private static void Near(List<string> failures, string name,
            double actual, double expected, double tolerance)
        {
            if (Math.Abs(actual - expected) > tolerance)
                failures.Add(name + ": expected " + expected + ", got " + actual);
        }
    }
}
