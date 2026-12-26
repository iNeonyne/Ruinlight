// Framework-free self-tests for ElyraAttackVerb (chain + swept arc +
// one-hit-per-swing + cast startup/recovery/cancel + unlock refusal +
// per-cast dedup + skill effects + ultimate burst/buff + death hook).
// RunAll() empty = pass.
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
            var results = new ResolvedHit[16];
            int hitCount;
            double shield;
            SkillEffectFlags effects;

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
            Near(failures, "dual hit 1 damage 60%", results[0].Outcome.DamageDealt, 60.0);
            Check(failures, "basic hitstop 2 ticks", verb.LastHitstopTicks == 2);
            Tick(verb, 2); // still active, sweep again
            Check(failures, "sweep cannot multi-hit same swing",
                verb.ResolveBasicSwing(origin, east, 100, targets, results) == 0);
            behind.Position = new Vec2(1.2f, 0.5f);
            Check(failures, "late entry into arc hits",
                verb.ResolveBasicSwing(origin, east, 100, targets, results) == 1
                && results[0].TargetId == 2);

            // Locked skills refuse and spend nothing.
            var lockedVerb = new ElyraAttackVerb();
            Check(failures, "locked Dawnbrand refused",
                !lockedVerb.TryBeginCast(SkillId.Dawnbrand)
                && lockedVerb.LastRefusal == CastRefusal.Locked
                && lockedVerb.Cooldowns.IsReady(SkillId.Dawnbrand)
                && !lockedVerb.IsCasting);

            // Cast model: startup (no damage), hit-ready tick, recovery.
            var skillVerb = new ElyraAttackVerb();
            UnlockAllForms(skillVerb);
            var weak = new FakeTarget(3, new Vec2(2f, 0f), 1000, AffinityProfile.WeakTo(Element.Radiance));
            var skillTargets = new List<IAttackTarget> { weak };
            Check(failures, "basic is not a skill cast",
                !skillVerb.TryBeginCast(SkillId.BasicChain)
                && skillVerb.LastRefusal == CastRefusal.NotASkill);
            Check(failures, "ultimate is not a skill cast",
                !skillVerb.TryBeginCast(SkillId.EclipseRequiem));
            Check(failures, "Dawnbrand cast begins",
                skillVerb.TryBeginCast(SkillId.Dawnbrand)
                && skillVerb.CastPhase == CastPhase.Startup);
            Check(failures, "no resolve during cast startup",
                !skillVerb.ResolveCast(100, 1000, skillTargets, results,
                    out hitCount, out shield, out effects) && hitCount == 0);
            Near(failures, "startup deals no damage", weak.Vitals.CurrentHp, 1000.0);
            Check(failures, "second cast refused while casting",
                !skillVerb.TryBeginCast(SkillId.CinderHalo)
                && skillVerb.LastRefusal == CastRefusal.AlreadyCasting);
            Check(failures, "basic press refused while casting",
                skillVerb.PressAttack() == AttackPressResult.Refused);
            Check(failures, "dash cannot cancel cast startup",
                !skillVerb.TryCancelCast(AttackCancelKind.Dash));
            Tick(skillVerb, SkillCatalog.Get(SkillId.Dawnbrand).StartupTicks);
            Check(failures, "hit-ready after startup",
                skillVerb.IsCastHitReady && skillVerb.CastPhase == CastPhase.Recovery);
            Check(failures, "Dawnbrand resolves two hits",
                skillVerb.ResolveCast(100, 1000, skillTargets, results,
                    out hitCount, out shield, out effects) && hitCount == 2);
            Near(failures, "Dawnbrand hit 110% weak", results[0].Outcome.DamageDealt, 148.5);
            Near(failures, "Dawnbrand second hit", results[1].Outcome.DamageDealt, 148.5);
            Check(failures, "weakness in quote", results[0].Quote.IsWeakness);
            Check(failures, "skill hitstop weakness 4 ticks", skillVerb.LastHitstopTicks == 4);
            // Dedup: resolving again in recovery deals nothing.
            double hpAfter = weak.Vitals.CurrentHp;
            Check(failures, "cast dedup: second resolve refused",
                !skillVerb.ResolveCast(100, 1000, skillTargets, results,
                    out hitCount, out shield, out effects) && hitCount == 0);
            Near(failures, "dedup deals no damage", weak.Vitals.CurrentHp, hpAfter);
            // Dash cancels cast recovery; cooldown still runs.
            Check(failures, "dash cancels cast recovery",
                skillVerb.TryCancelCast(AttackCancelKind.Dash) && !skillVerb.IsCasting);
            Check(failures, "Dawnbrand on cooldown refused",
                !skillVerb.TryBeginCast(SkillId.Dawnbrand)
                && skillVerb.LastRefusal == CastRefusal.OnCooldown);

            // Cinder Halo is Sword Skill 1: morph first (CF-2). Dawnbrand
            // cooldown persists across the switch and keeps ticking.
            SwitchTo(skillVerb, FormId.Sword);
            Check(failures, "dawnbrand cooldown persists across forms",
                !skillVerb.Cooldowns.IsReady(FormSkillId.DawnbrandArc));
            Check(failures, "Cinder casts while Dawnbrand cools (independent)",
                skillVerb.TryBeginCast(SkillId.CinderHalo));
            Tick(skillVerb, SkillCatalog.Get(SkillId.CinderHalo).StartupTicks);
            Check(failures, "Cinder resolves",
                skillVerb.ResolveCast(100, 1000, skillTargets, results,
                    out hitCount, out shield, out effects) && hitCount == 1);
            Near(failures, "Cinder damage 160%", results[0].Outcome.DamageDealt, 160.0);
            Near(failures, "Cinder ally shield 8% max HP", shield, 80.0);
            Check(failures, "Cinder effects flags",
                (effects & SkillEffectFlags.ClearsProjectiles) != 0
                && (effects & SkillEffectFlags.AllyShield) != 0
                && (results[0].Effects & SkillEffectFlags.Burn) != 0);
            Near(failures, "Cinder knockback", results[0].KnockbackUnits,
                SkillCatalog.CinderKnockbackUnits);
            Check(failures, "burn applied", weak.Vitals.IsBurning);
            Tick(skillVerb, SkillCatalog.Get(SkillId.CinderHalo).RecoveryTicks);
            Check(failures, "cast ends after recovery", !skillVerb.IsCasting);

            // Fizzle: hit-ready tick passes unresolved, no late damage.
            var fizzleVerb = new ElyraAttackVerb();
            UnlockAllForms(fizzleVerb);
            SwitchTo(fizzleVerb, FormId.Scythe);
            var fizzleTarget = new FakeTarget(5, new Vec2(2f, 0f), 1000, AffinityProfile.Neutral);
            var fizzleTargets = new List<IAttackTarget> { fizzleTarget };
            fizzleVerb.TryBeginCast(SkillId.UmbralLance);
            Tick(fizzleVerb, SkillCatalog.Get(SkillId.UmbralLance).StartupTicks);
            CastTickEvents castEvents;
            fizzleVerb.Tick(out castEvents);
            Check(failures, "unresolved cast fizzles",
                (castEvents & CastTickEvents.CastFizzled) != 0);
            Check(failures, "fizzled cast cannot resolve late",
                !fizzleVerb.ResolveCast(100, 1000, fizzleTargets, results,
                    out hitCount, out shield, out effects));
            Near(failures, "fizzle deals no damage", fizzleTarget.Vitals.CurrentHp, 1000.0);

            // Umbral: 300% pierce (all supplied targets) + mark (+15% after).
            var umbralVerb = new ElyraAttackVerb();
            UnlockAllForms(umbralVerb);
            SwitchTo(umbralVerb, FormId.Scythe);
            var first = new FakeTarget(6, new Vec2(2f, 0f), 2000, AffinityProfile.Neutral);
            var second = new FakeTarget(7, new Vec2(3f, 0f), 2000, AffinityProfile.Neutral);
            var lane = new List<IAttackTarget> { first, second, first };
            umbralVerb.TryBeginCast(SkillId.UmbralLance);
            Tick(umbralVerb, SkillCatalog.Get(SkillId.UmbralLance).StartupTicks);
            Check(failures, "Umbral pierces, dedups duplicate target",
                umbralVerb.ResolveCast(100, 1000, lane, results,
                    out hitCount, out shield, out effects) && hitCount == 2);
            Near(failures, "Umbral damage 300%", results[0].Outcome.DamageDealt, 300.0);
            Check(failures, "mark applied", first.Vitals.IsMarked && second.Vitals.IsMarked);
            Check(failures, "pierce+mark flags",
                (effects & SkillEffectFlags.Pierce) != 0
                && (effects & SkillEffectFlags.Mark) != 0);
            Tick(umbralVerb, SkillCatalog.Get(SkillId.UmbralLance).RecoveryTicks);
            umbralVerb.PressAttack();
            Tick(umbralVerb, AttackChainRules.SpecFor(FormId.Scythe, 0).StartupTicks);
            var markedTargets = new List<IAttackTarget> { first };
            umbralVerb.ResolveBasicSwing(origin, east, 100, markedTargets, results);
            Near(failures, "marked scythe basic 110 x 1.15",
                results[0].Outcome.DamageDealt, 126.5);

            // Skill cancels basic recovery, not startup.
            var cancelVerb = new ElyraAttackVerb();
            cancelVerb.Unlocks.UnlockAll();
            cancelVerb.PressAttack();
            Check(failures, "skill refused during basic startup",
                !cancelVerb.TryBeginCast(SkillId.Dawnbrand)
                && cancelVerb.LastRefusal == CastRefusal.BasicSwinging
                && cancelVerb.Cooldowns.IsReady(SkillId.Dawnbrand));
            Tick(cancelVerb, 4 + 5); // basic recovery
            Check(failures, "skill cancels basic recovery",
                cancelVerb.TryBeginCast(SkillId.Dawnbrand)
                && cancelVerb.Chain.Phase == SwingPhase.Idle);

            // Death through the verb: hook fires once, corpse skipped.
            var killVerb = new ElyraAttackVerb();
            UnlockAllForms(killVerb);
            SwitchTo(killVerb, FormId.Scythe);
            var dying = new FakeTarget(4, new Vec2(1f, 0f), 100, AffinityProfile.Neutral);
            var killTargets = new List<IAttackTarget> { dying };
            killVerb.TryBeginCast(SkillId.UmbralLance);
            Tick(killVerb, SkillCatalog.Get(SkillId.UmbralLance).StartupTicks);
            killVerb.ResolveCast(100, 1000, killTargets, results,
                out hitCount, out shield, out effects);
            Check(failures, "Umbral kills, death hook once",
                dying.Vitals.IsDead && dying.DeathHooks == 1 && results[0].Outcome.Died);
            Near(failures, "overkill through verb", results[0].Outcome.Overkill, 200.0);
            Tick(killVerb, 12 * 60); // cooldown + recovery long done
            killVerb.TryBeginCast(SkillId.UmbralLance);
            Tick(killVerb, SkillCatalog.Get(SkillId.UmbralLance).StartupTicks);
            killVerb.ResolveCast(100, 1000, killTargets, results,
                out hitCount, out shield, out effects);
            Check(failures, "corpse skipped, no second death",
                hitCount == 0 && dying.DeathHooks == 1);

            // Ultimate: locked/gauge gates, startup, 400% burst, then
            // +35% damage and 2x cooldown speed for 12 s, 1 HP floor.
            var ultVerb = new ElyraAttackVerb();
            var gauge = new UltimateGauge();
            var health = new HealthState(1000);
            gauge.Add(100);
            Check(failures, "locked ultimate refused, gauge kept",
                !ultVerb.TryBeginUltimate(gauge, health) && gauge.Current == 100.0
                && ultVerb.LastRefusal == CastRefusal.Locked);
            ultVerb.Unlocks.UnlockAll();
            health.ApplyDamage(990); // 10 HP left
            Check(failures, "ult cast begins at full gauge",
                ultVerb.TryBeginUltimate(gauge, health)
                && ultVerb.CastPhase == CastPhase.Startup);
            Near(failures, "ult never below 1 HP", health.CurrentHp, 1.0);
            Check(failures, "gauge spent, buff not yet live",
                gauge.Current == 0.0 && !ultVerb.Eclipse.IsActive);
            var burstTarget = new FakeTarget(8, new Vec2(2f, 0f), 2000, AffinityProfile.Neutral);
            var burstTargets = new List<IAttackTarget> { burstTarget };
            Tick(ultVerb, SkillCatalog.Get(SkillId.EclipseRequiem).StartupTicks);
            Check(failures, "Eclipse burst resolves",
                ultVerb.ResolveCast(100, 1000, burstTargets, results,
                    out hitCount, out shield, out effects) && hitCount == 1);
            Near(failures, "burst 400% unboosted by own buff",
                results[0].Outcome.DamageDealt, 400.0);
            Check(failures, "Eclipse live after burst", ultVerb.Eclipse.IsActive);
            Near(failures, "Eclipse multiplier", ultVerb.Eclipse.DamageMultiplier, 1.35);
            Check(failures, "ult hitstop 6 ticks", ultVerb.LastHitstopTicks == 6);
            // 2x cooldown speed through the verb tick.
            Tick(ultVerb, SkillCatalog.Get(SkillId.EclipseRequiem).RecoveryTicks);
            ultVerb.TryBeginCast(SkillId.Dawnbrand);
            Tick(ultVerb, SkillCatalog.Get(SkillId.Dawnbrand).StartupTicks);
            ultVerb.ResolveCast(100, 1000, burstTargets, results,
                out hitCount, out shield, out effects);
            int ticksToReady = 0;
            while (!ultVerb.Cooldowns.IsReady(SkillId.Dawnbrand) && ticksToReady < 400)
            {
                ultVerb.Tick();
                ticksToReady++;
            }
            Check(failures, "Dawnbrand ready in ~half time under Eclipse",
                ticksToReady > 100 && ticksToReady < 200);

            // Ultimate cancels skill recovery, never a basic swing.
            var ultCancelVerb = new ElyraAttackVerb();
            ultCancelVerb.Unlocks.UnlockAll();
            var gauge2 = new UltimateGauge();
            gauge2.Add(100);
            var health2 = new HealthState(1000);
            ultCancelVerb.PressAttack();
            Check(failures, "ult refused during basic swing, gauge kept",
                !ultCancelVerb.TryBeginUltimate(gauge2, health2)
                && gauge2.Current == 100.0);
            Tick(ultCancelVerb, 18); // swing done (buffered press? none)
            ultCancelVerb.TryBeginCast(SkillId.Dawnbrand);
            Tick(ultCancelVerb, SkillCatalog.Get(SkillId.Dawnbrand).StartupTicks);
            ultCancelVerb.ResolveCast(100, 1000, burstTargets, results,
                out hitCount, out shield, out effects);
            Check(failures, "ult cancels skill recovery",
                ultCancelVerb.TryBeginUltimate(gauge2, health2)
                && ultCancelVerb.CurrentCast == SkillId.EclipseRequiem);

            // Sanctuary reset clears chain/cast/cooldowns/Eclipse, keeps unlocks.
            ultVerb.PressAttack();
            ultVerb.ResetForSanctuary();
            Check(failures, "sanctuary reset",
                ultVerb.Chain.Phase == SwingPhase.Idle && !ultVerb.Eclipse.IsActive
                && !ultVerb.IsCasting
                && ultVerb.Cooldowns.IsReady(SkillId.Dawnbrand)
                && ultVerb.Unlocks.IsUnlocked(SkillId.Dawnbrand));

            return failures;
        }

        private static void UnlockAllForms(ElyraAttackVerb verb)
        {
            verb.Forms.UnlockAll();
            verb.Unlocks.UnlockAll();
        }

        private static void SwitchTo(ElyraAttackVerb verb, FormId form)
        {
            FormSwitchDenial denial;
            verb.TrySwitchForm(form, out denial);
            Tick(verb, CrystalFormCatalog.MorphTicks);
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
