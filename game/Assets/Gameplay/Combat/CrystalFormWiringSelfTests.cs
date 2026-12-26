// CF-2 wiring fixtures: crystal form switching + HUD kit in the live
// CombatLoop (Gate 1A gating, morph/switch-cooldown rules, cooldown
// persistence, per-form basics/skills, ultimate form lock + variants,
// locked reasons, save-id roundtrip). Framework-free RunAll() ->
// failures; empty = pass. Numbers at L1 (AP 100, HP 1000).
using System;
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Gameplay.Enemies;

namespace Eclipsia.Gameplay.Combat
{
    public static class CrystalFormWiringSelfTests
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

        private static EnemyActor ActorAt(Vec2 home, double hpScale = 1.0)
        {
            var brain = new EnemyBrain(1, EnemyRole.FrontLine, EnemyModifier.None,
                home, new AttackTokenPool(TokenPhase.Chapter1),
                ElyraStats.MaxHp(1), 0.0);
            return new EnemyActor(brain, 1);
        }

        private static List<IAttackTarget> Targets(params IAttackTarget[] targets)
        {
            return new List<IAttackTarget>(targets);
        }

        private static CombatTickResult Tick(CombatLoop loop,
            IReadOnlyList<IAttackTarget> targets)
        {
            return loop.Tick(Vec2.Zero, new Vec2(1f, 0f), targets, false);
        }

        private static void TickN(CombatLoop loop,
            IReadOnlyList<IAttackTarget> targets, int ticks)
        {
            for (int i = 0; i < ticks; i++) Tick(loop, targets);
        }

        /// <summary>Queue Form, tick through morph + switch cooldown.</summary>
        private static void SwitchAndSettle(CombatLoop loop,
            IReadOnlyList<IAttackTarget> targets)
        {
            loop.QueueAction(CombatAction.Form);
            TickN(loop, targets, CrystalFormCatalog.SwitchCooldownTicks + 2);
        }

        private static bool CastAndResolve(CombatLoop loop,
            IReadOnlyList<IAttackTarget> targets, CombatAction action)
        {
            loop.QueueAction(action);
            for (int t = 0; t < 80; t++)
                if (Tick(loop, targets).CastResolved) return true;
            return false;
        }

        public static List<string> RunAll()
        {
            var failures = new List<string>();
            Gate1AGating(failures);
            MorphRules(failures);
            CooldownPersistence(failures);
            DualSkills(failures);
            SwordSkills(failures);
            ScytheSkills(failures);
            UltimateLockAndVariants(failures);
            SaveRoundtrip(failures);
            return failures;
        }

        private static void Gate1AGating(List<string> failures)
        {
            var loop = new CombatLoop(1);
            var targets = Targets(ActorAt(new Vec2(2f, 0f)));
            Check(failures, "gate1a starts Dual Blades",
                loop.CurrentForm == FormId.DualBlades);
            Check(failures, "gate1a form button hidden",
                !loop.Verb.Forms.FormButtonVisible);
            loop.QueueAction(CombatAction.Form);
            CombatTickResult r = Tick(loop, targets);
            Check(failures, "gate1a form press refused with reason",
                r.Refusal != null && r.Refusal.Contains("NO OTHER FORM"));
            loop.QueueAction(CombatAction.Skill1);
            r = Tick(loop, targets);
            Check(failures, "dawnbrand locked resonance reason",
                r.Refusal != null && r.Refusal.Contains("RESONANCE"));
            loop.QueueAction(CombatAction.Skill2);
            r = Tick(loop, targets);
            Check(failures, "twinfall locked crystal upgrade reason",
                r.Refusal != null && r.Refusal.Contains("CRYSTAL UPGRADE"));
            loop.Ultimate.Add(100.0);
            loop.QueueAction(CombatAction.Ultimate);
            r = Tick(loop, targets);
            Check(failures, "ult locked ch8 reason, gauge unspent",
                r.Refusal != null && r.Refusal.Contains("CH.8")
                && loop.Ultimate.IsFull);
            Check(failures, "sword/scythe not unlocked early",
                !loop.Verb.Forms.IsUnlocked(FormId.Sword)
                && !loop.Verb.Forms.IsUnlocked(FormId.Scythe));
        }

        private static void MorphRules(List<string> failures)
        {
            var loop = new CombatLoop(1);
            loop.Unlock(SkillId.Dawnbrand);
            loop.Unlock(SkillId.CinderHalo); // Ch.2 Sword
            EnemyActor target = ActorAt(new Vec2(1.5f, 0f));
            var targets = Targets(target);
            Check(failures, "form button visible after sword",
                loop.Verb.Forms.FormButtonVisible);

            // Morph: old kit live during 21 ticks, no casting/basic,
            // no i-frames, then Sword kit + chain.
            loop.QueueAction(CombatAction.Form);
            CombatTickResult r = Tick(loop, targets);
            Check(failures, "morph starts", r.FormSwitchStarted
                && loop.Verb.IsMorphing
                && loop.CurrentForm == FormId.DualBlades);
            Check(failures, "morph grants no i-frames",
                !loop.Dash.IsInvulnerable);
            loop.QueueAction(CombatAction.Skill1);
            loop.QueueAction(CombatAction.Attack);
            TickN(loop, targets, 5);
            Check(failures, "no cast/basic during morph",
                !loop.Verb.IsCasting && !loop.Verb.Chain.IsSwinging);
            bool completed = false;
            for (int t = 0; t < 30 && !completed; t++)
                completed = Tick(loop, targets).FormSwitchCompleted;
            Check(failures, "morph completes into Sword",
                completed && loop.CurrentForm == FormId.Sword
                && loop.Verb.Chain.Form == FormId.Sword);

            // Switch cooldown: immediate re-switch refused (buffered
            // press expires with reason), succeeds after 1 s total.
            loop.QueueAction(CombatAction.Form);
            string refusal = null;
            for (int t = 0; t < 20 && refusal == null; t++)
                refusal = Tick(loop, targets).Refusal;
            Check(failures, "switch cooldown refusal reason",
                refusal != null && refusal.Contains("FORM COOLDOWN")
                && loop.CurrentForm == FormId.Sword);
            TickN(loop, targets, CrystalFormCatalog.SwitchCooldownTicks);
            SwitchAndSettle(loop, targets);
            Check(failures, "switch back to Dual after cooldown",
                loop.CurrentForm == FormId.DualBlades);

            // Switch cancels basic recovery only: press Form in basic
            // startup, it buffers and fires at recovery, cancelling it.
            loop.QueueAction(CombatAction.Attack);
            Tick(loop, targets); // startup
            loop.QueueAction(CombatAction.Form);
            bool started = false;
            for (int t = 0; t < 20 && !started; t++)
                started = Tick(loop, targets).FormSwitchStarted;
            Check(failures, "form press buffers to basic recovery, cancels it",
                started && !loop.Verb.Chain.IsSwinging);
            TickN(loop, targets, CrystalFormCatalog.SwitchCooldownTicks + 2);
            Check(failures, "recovery-cancel morph lands Sword",
                loop.CurrentForm == FormId.Sword);

            // Switch never cancels a cast: press during Cinder startup
            // expires with CASTING reason, cast still resolves.
            loop.QueueAction(CombatAction.Skill1); // Cinder
            Tick(loop, targets);
            Check(failures, "cinder casting", loop.Verb.IsCasting);
            loop.QueueAction(CombatAction.Form);
            refusal = null;
            bool resolved = false;
            for (int t = 0; t < 40; t++)
            {
                CombatTickResult tr = Tick(loop, targets);
                if (tr.Refusal != null) refusal = tr.Refusal;
                resolved |= tr.CastResolved;
            }
            Check(failures, "switch during cast refused, cast resolves",
                refusal != null && refusal.Contains("CASTING") && resolved
                && loop.CurrentForm == FormId.Sword);
        }

        private static void CooldownPersistence(List<string> failures)
        {
            var loop = new CombatLoop(1);
            loop.Unlock(SkillId.Dawnbrand);
            loop.Unlock(SkillId.CinderHalo);
            var targets = Targets(ActorAt(new Vec2(2f, 0f)));
            Check(failures, "dawnbrand casts",
                CastAndResolve(loop, targets, CombatAction.Skill1));
            double remaining = loop.Verb.Cooldowns
                .RemainingSeconds(FormSkillId.DawnbrandArc);
            Check(failures, "dawnbrand cooling", remaining > 4.0);
            TickN(loop, targets, 30); // cast recovery done
            SwitchAndSettle(loop, targets); // -> Sword, ~1 s passes
            double after = loop.Verb.Cooldowns
                .RemainingSeconds(FormSkillId.DawnbrandArc);
            Check(failures, "cooldown persists + ticks across forms",
                after > 0.0 && after < remaining - 0.8);
            Check(failures, "cinder ready in sword",
                loop.Verb.Cooldowns.IsReady(FormSkillId.CinderHalo));
            SwitchAndSettle(loop, targets); // -> Dual
            loop.QueueAction(CombatAction.Skill1);
            CombatTickResult r = Tick(loop, targets);
            Check(failures, "dawnbrand still cooling back in Dual (no rotation exploit)",
                !r.CastStarted
                && !loop.Verb.Cooldowns.IsReady(FormSkillId.DawnbrandArc));
        }

        private static void DualSkills(List<string> failures)
        {
            var loop = new CombatLoop(1);
            loop.Unlock(SkillId.Dawnbrand);
            loop.UnlockFormSkill(FormSkillId.TwinfallCross);
            loop.UnlockFormSkill(FormSkillId.RadiantWaltz);
            EnemyActor target = ActorAt(new Vec2(2f, 0f));
            var targets = Targets(target);
            double hp = target.Vitals.CurrentHp;
            // Twinfall: 3x80% Radiance (FrontLine weak x1.35) + 3.2u displacement.
            loop.QueueAction(CombatAction.Skill2);
            bool resolved = false;
            Vec2 displacement = Vec2.Zero;
            for (int t = 0; t < 60 && !resolved; t++)
            {
                CombatTickResult r = Tick(loop, targets);
                resolved = r.CastResolved;
                if (r.HasDisplacement) displacement = r.Displacement;
            }
            Check(failures, "twinfall resolves", resolved);
            Near(failures, "twinfall damage 3x80 weak",
                hp - target.Vitals.CurrentHp, 3 * 80.0 * 1.35, 0.01);
            Near(failures, "twinfall displacement 3.2u",
                displacement.Length, 3.2, 0.01);
            Check(failures, "twinfall grants no i-frames",
                !loop.Dash.IsInvulnerable);

            // Waltz: radius pull + 5x55%.
            TickN(loop, targets, 40); // recovery done
            EnemyActor near = ActorAt(new Vec2(1.4f, 0f));
            var targets2 = Targets(near);
            double hp2 = near.Vitals.CurrentHp;
            float xBefore = near.Position.X;
            Check(failures, "waltz resolves",
                CastAndResolve(loop, targets2, CombatAction.Skill3));
            Near(failures, "waltz damage 5x55 weak",
                hp2 - near.Vitals.CurrentHp, 5 * 55.0 * 1.35, 0.01);
            Check(failures, "waltz pulls light enemy inward",
                near.Position.X < xBefore);
        }

        private static void SwordSkills(List<string> failures)
        {
            var loop = new CombatLoop(1);
            loop.Unlock(SkillId.CinderHalo);
            loop.UnlockFormSkill(FormSkillId.EmberfallCleave);
            loop.UnlockFormSkill(FormSkillId.ForgeheartAegis);
            SwitchAndSettle(loop, Targets());
            EnemyActor target = ActorAt(new Vec2(2f, 0f));
            var targets = Targets(target);
            double hp = target.Vitals.CurrentHp;
            Check(failures, "emberfall resolves",
                CastAndResolve(loop, targets, CombatAction.Skill2));
            // FrontLine affinity: weak Radiance only, Ember neutral.
            Near(failures, "emberfall cleave 220%",
                hp - target.Vitals.CurrentHp, 220.0, 0.01);
            double hpAfterCleave = target.Vitals.CurrentHp;
            TickN(loop, targets, 240); // burning ground 3 s + recovery
            Check(failures, "burning ground ticks extra damage",
                target.Vitals.CurrentHp < hpAfterCleave - 50.0);

            // Forgeheart: 14% shield, burst 120% on expiry.
            EnemyActor burstTarget = ActorAt(new Vec2(1.5f, 0f));
            var targets2 = Targets(burstTarget);
            double hp2 = burstTarget.Vitals.CurrentHp;
            Check(failures, "forgeheart resolves (shield)",
                CastAndResolve(loop, targets2, CombatAction.Skill3));
            Near(failures, "forgeheart shield 14% max HP",
                loop.Health.ShieldHp, 140.0, 0.01);
            Near(failures, "no burst damage yet",
                burstTarget.Vitals.CurrentHp, hp2, 0.01);
            TickN(loop, targets2,
                CombatClock.SecondsToTicksCeil(
                    CrystalFormCatalog.ForgeheartShieldDurationSeconds) + 5);
            Near(failures, "aegis burst 120% on expiry",
                hp2 - burstTarget.Vitals.CurrentHp, 120.0, 0.01);
            Check(failures, "shield cleared after burst",
                loop.Health.ShieldHp <= 0.0);
        }

        private static void ScytheSkills(List<string> failures)
        {
            var loop = new CombatLoop(1);
            loop.Unlock(SkillId.UmbralLance);
            loop.UnlockFormSkill(FormSkillId.ReapersToll);
            loop.UnlockFormSkill(FormSkillId.GraveOrbit);
            SwitchAndSettle(loop, Targets()); // Dual -> Scythe
            Check(failures, "in Scythe", loop.CurrentForm == FormId.Scythe);
            EnemyActor target = ActorAt(new Vec2(2f, 0f));
            var targets = Targets(target);
            Check(failures, "umbral resolves + marks",
                CastAndResolve(loop, targets, CombatAction.Skill1)
                && target.Vitals.IsMarked);
            TickN(loop, targets, 40);
            double hp = target.Vitals.CurrentHp;
            Check(failures, "reapers toll resolves",
                CastAndResolve(loop, targets, CombatAction.Skill2));
            // 180% Void neutral x mark 1.15 x marked bonus 1.5.
            Near(failures, "toll marked damage",
                hp - target.Vitals.CurrentHp, 180.0 * 1.15 * 1.5, 0.01);
            Check(failures, "toll consumes mark", !target.Vitals.IsMarked);

            // Grave Orbit: blocks basic, caps run at walk, hits passes.
            TickN(loop, targets, 40);
            EnemyActor orbited = ActorAt(new Vec2(2f, 0f));
            var targets2 = Targets(orbited);
            double hp2 = orbited.Vitals.CurrentHp;
            Check(failures, "grave orbit resolves",
                CastAndResolve(loop, targets2, CombatAction.Skill3));
            Check(failures, "orbit active", loop.Verb.GraveOrbitActive);
            Check(failures, "basic blocked during orbit",
                loop.Verb.PressAttack() == AttackPressResult.Refused);
            Near(failures, "orbit run capped at walk",
                loop.MoveSpeedScaleFor(true),
                ElyraMetrics.WalkSpeed / ElyraMetrics.RunSpeed, 0.001);
            TickN(loop, targets2, ElyraAttackVerb.GraveOrbitDurationTicks);
            Check(failures, "orbit dealt pass damage (2 orbits max)",
                orbited.Vitals.CurrentHp < hp2
                && hp2 - orbited.Vitals.CurrentHp <= 4 * 45.0 + 0.01);
        }

        private static void UltimateLockAndVariants(List<string> failures)
        {
            var loop = new CombatLoop(1);
            loop.Unlock(SkillId.Dawnbrand);
            loop.Unlock(SkillId.CinderHalo);
            loop.UnlockUltimates(); // Ch.8
            EnemyActor target = ActorAt(new Vec2(2f, 0f));
            var targets = Targets(target);
            loop.Ultimate.Add(100.0);
            double hp = target.Vitals.CurrentHp;
            Check(failures, "twin seraphim resolves",
                CastAndResolve(loop, targets, CombatAction.Ultimate));
            Near(failures, "ult burst 400%", hp - target.Vitals.CurrentHp,
                400.0, 0.01);
            Check(failures, "eclipse live + form locked",
                loop.Verb.Eclipse.IsActive
                && loop.Verb.Forms.UltimateLockActive);
            loop.QueueAction(CombatAction.Form);
            string ultRefusal = null;
            for (int t = 0; t < 20 && ultRefusal == null; t++)
                ultRefusal = Tick(loop, targets).Refusal; // through hitstop
            Check(failures, "switch denied during ultimate with reason",
                ultRefusal != null && ultRefusal.Contains("FORM LOCKED")
                && loop.CurrentForm == FormId.DualBlades);
            Near(failures, "twin seraphim dash cooldown halved",
                loop.DashCooldownTotalSeconds, DashRules.CooldownSeconds * 0.5,
                0.001);
            // Phantom blades mirror basic hits at 40% (boosted +35%).
            TickN(loop, targets, 40); // ult recovery done
            EnemyActor phantomTarget = ActorAt(new Vec2(1.5f, 0f));
            var targets2 = Targets(phantomTarget);
            double hp2 = phantomTarget.Vitals.CurrentHp;
            loop.QueueAction(CombatAction.Attack);
            int hits = 0;
            for (int t = 0; t < 30 && hits == 0; t++)
                hits += Tick(loop, targets2).HitsLanded;
            Check(failures, "phantom blade adds a hit", hits == 2);
            Near(failures, "basic+phantom under eclipse",
                hp2 - phantomTarget.Vitals.CurrentHp,
                (60.0 + 40.0) * 1.35, 0.01);
            // Form unlocks again after 12 s.
            TickN(loop, targets2, 12 * 60);
            Check(failures, "form lock ends with ultimate",
                !loop.Verb.Forms.UltimateLockActive
                && !loop.Verb.Eclipse.IsActive);
        }

        private static void SaveRoundtrip(List<string> failures)
        {
            GameSaveSession session = GameSaveSession.Disabled("test");
            session.Data.UnlockedSkillIds = new List<string>
            {
                "dawnbrand_arc", "form.sword", "skill.emberfall_cleave",
                "form.scythe", "ult.eclipse_requiem", "future_skill",
            };
            var loop = new CombatLoop(1);
            session.ApplyUnlocks(loop);
            Check(failures, "save ids unlock forms/skills/ults",
                loop.Verb.Forms.IsUnlocked(FormId.Sword)
                && loop.Verb.Forms.IsUnlocked(FormId.Scythe)
                && loop.IsUnlocked(FormSkillId.DawnbrandArc)
                && loop.IsUnlocked(FormSkillId.EmberfallCleave)
                && loop.Verb.Unlocks.UltimatesUnlocked
                && !loop.IsUnlocked(FormSkillId.RadiantWaltz));
        }
    }
}
