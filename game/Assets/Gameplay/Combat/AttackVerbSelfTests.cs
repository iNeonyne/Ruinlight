// Framework-free self-tests for ElyraAttackVerb (ticket A integration:
// chain + swept arc + one-hit-per-swing + skill pricing/weakness +
// cooldown refusal + ultimate price + death hook). RunAll() empty = pass.
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Combat;

namespace Eclipsia.Gameplay.Combat
{
    public static class AttackVerbSelfTests
    {
        private sealed class FakeTarget : IAttackTarget
        {
            public int Id { get; private set; }
            public Vec2 Position { get; set; }
            public float Radius { get; private set; }
            public EnemyVitals Vitals { get; private set; }
            public int HitHooks;
            public int DeathHooks;

            public FakeTarget(int id, Vec2 position, double hp, AffinityProfile profile)
            {
                Id = id;
                Position = position;
                Radius = 0.3f;
                Vitals = new EnemyVitals(hp, EnemyTier.Standard, profile);
            }

            public void OnHit(HitOutcome outcome, DamageQuote quote)
            {
                HitHooks++;
                if (outcome.Died) DeathHooks++;
            }
        }

        public static List<string> RunAll()
        {
            var failures = new List<string>();
            var origin = new Vec2(0f, 0f);
            var east = new Vec2(1f, 0f);
            var results = new ResolvedHit[8];

            // Basic swing: swept every active tick, one hit per target.
            var verb = new ElyraAttackVerb();
            var front = new FakeTarget(1, new Vec2(1.5f, 0f), 1000, AffinityProfile.Neutral);
            var behind = new FakeTarget(2, new Vec2(-1.5f, 0f), 1000, AffinityProfile.Neutral);
            var targets = new List<IAttackTarget> { front, behind };
            Check(failures, "no resolve before press",
                verb.ResolveBasicSwing(origin, east, 100, targets, results) == 0);
            verb.PressAttack();
            Check(failures, "no resolve during startup",
                verb.ResolveBasicSwing(origin, east, 100, targets, results) == 0);
            Tick(verb, 4); // active
            int hits = verb.ResolveBasicSwing(origin, east, 100, targets, results);
            Check(failures, "only front target hit", hits == 1 && results[0].TargetId == 1);
            Near(failures, "hit 1 damage", results[0].Outcome.DamageDealt, 42.0);
            Tick(verb, 2); // still active, sweep again
            Check(failures, "sweep cannot multi-hit same swing",
                verb.ResolveBasicSwing(origin, east, 100, targets, results) == 0);
            // Target steps into the arc late in the window: still hits.
            behind.Position = new Vec2(1.2f, 0.5f);
            Check(failures, "late entry into arc hits",
                verb.ResolveBasicSwing(origin, east, 100, targets, results) == 1
                && results[0].TargetId == 2);

            // Skill: weakness pricing, cooldown refusal deals no damage,
            // Cinder shield reported, basic/ultimate refused as skills.
            var skillVerb = new ElyraAttackVerb();
            var weak = new FakeTarget(3, new Vec2(2f, 0f), 300, AffinityProfile.WeakTo(Element.Radiance));
            var skillTargets = new List<IAttackTarget> { weak };
            int hitCount;
            double shield;
            Check(failures, "Dawnbrand casts",
                skillVerb.TryCastSkill(SkillId.Dawnbrand, 100, 1000, skillTargets, results,
                    out hitCount, out shield) && hitCount == 1);
            Near(failures, "Dawnbrand weakness damage", results[0].Outcome.DamageDealt, 216.0);
            Check(failures, "weakness in quote", results[0].Quote.IsWeakness);
            double hpAfter = weak.Vitals.CurrentHp;
            Check(failures, "Dawnbrand on cooldown refused",
                !skillVerb.TryCastSkill(SkillId.Dawnbrand, 100, 1000, skillTargets, results,
                    out hitCount, out shield) && hitCount == 0);
            Near(failures, "refused cast deals no damage", weak.Vitals.CurrentHp, hpAfter);
            Check(failures, "Cinder casts while Dawnbrand cools (independent)",
                skillVerb.TryCastSkill(SkillId.CinderHalo, 100, 1000, skillTargets, results,
                    out hitCount, out shield));
            Near(failures, "Cinder shield 12% max HP", shield, 120.0);
            Check(failures, "basic is not a skill cast",
                !skillVerb.TryCastSkill(SkillId.BasicChain, 100, 1000, skillTargets, results,
                    out hitCount, out shield));
            Check(failures, "ultimate is not a skill cast",
                !skillVerb.TryCastSkill(SkillId.EclipseRequiem, 100, 1000, skillTargets, results,
                    out hitCount, out shield));

            // Death through the verb: hook fires once, corpse skipped.
            var killVerb = new ElyraAttackVerb();
            var dying = new FakeTarget(4, new Vec2(1f, 0f), 100, AffinityProfile.Neutral);
            var killTargets = new List<IAttackTarget> { dying };
            killVerb.TryCastSkill(SkillId.UmbralLance, 100, 1000, killTargets, results,
                out hitCount, out shield);
            Check(failures, "Umbral kills, death hook once",
                dying.Vitals.IsDead && dying.DeathHooks == 1 && results[0].Outcome.Died);
            Near(failures, "overkill through verb", results[0].Outcome.Overkill, 160.0);
            Tick(killVerb, 13 * 60); // cooldown back
            killVerb.TryCastSkill(SkillId.UmbralLance, 100, 1000, killTargets, results,
                out hitCount, out shield);
            Check(failures, "corpse skipped, no second death",
                hitCount == 0 && dying.DeathHooks == 1);

            // Ultimate: gauge gate, 8% price, 1 HP floor, +35% live.
            var ultVerb = new ElyraAttackVerb();
            var gauge = new UltimateGauge();
            var health = new HealthState(1000);
            Check(failures, "ult refused at empty gauge",
                !ultVerb.TryActivateUltimate(gauge, health) && health.CurrentHp == 1000.0);
            gauge.Add(100);
            health.ApplyDamage(990); // 10 HP left
            Check(failures, "ult activates at full gauge",
                ultVerb.TryActivateUltimate(gauge, health));
            Near(failures, "ult never below 1 HP", health.CurrentHp, 1.0);
            Check(failures, "Eclipse live, gauge spent",
                ultVerb.Eclipse.IsActive && gauge.Current == 0.0);
            Near(failures, "Eclipse multiplier", ultVerb.Eclipse.DamageMultiplier, 1.35);

            // Sanctuary reset clears chain/cooldowns/Eclipse.
            ultVerb.PressAttack();
            ultVerb.ResetForSanctuary();
            Check(failures, "sanctuary reset",
                ultVerb.Chain.Phase == SwingPhase.Idle && !ultVerb.Eclipse.IsActive
                && ultVerb.Cooldowns.IsReady(SkillId.Dawnbrand));

            return failures;
        }

        private static void Tick(ElyraAttackVerb verb, int ticks)
        {
            for (int i = 0; i < ticks; i++) verb.Tick();
        }

        private static void Check(List<string> failures, string name, bool condition)
        {
            if (!condition) failures.Add(name);
        }

        private static void Near(List<string> failures, string name, double actual, double expected)
        {
            if (System.Math.Abs(actual - expected) > 1e-9)
                failures.Add(name + ": expected " + expected + ", got " + actual);
        }
    }
}
