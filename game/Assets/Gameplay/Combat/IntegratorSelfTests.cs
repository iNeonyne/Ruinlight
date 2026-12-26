// Integrator wiring fixtures: dash tune alignment, damage pricing,
// buffered priority/cancels, HitReady->ResolveCast, hitstop freeze,
// skill unlock gating, enemy status/death/rewards/leash/tokens in the
// live loop, and the remnant boss (phases, <=3 telegraphs, arena
// reset). Framework-free RunAll() -> failures; empty = pass.
using System;
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Gameplay.Enemies;

namespace Eclipsia.Gameplay.Combat
{
    public static class IntegratorSelfTests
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

        private static EnemyActor ActorAt(EnemyRole role, Vec2 home)
        {
            var brain = new EnemyBrain(1, role, EnemyModifier.None, home,
                new AttackTokenPool(TokenPhase.Chapter1), ElyraStats.MaxHp(1), 0.0);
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

        public static List<string> RunAll()
        {
            var failures = new List<string>();
            DashTune(failures);
            Pricing(failures);
            BasicHitHitstopAndFill(failures);
            LockedGatingAndDawnbrand(failures);
            DashCancelAndBuffer(failures);
            CinderUmbralEclipse(failures);
            RepairVerb(failures);
            EnemyLoop(failures);
            BossLoop(failures);
            StrikeVolumes(failures);
            failures.AddRange(SaveLosSelfTests.RunAll()); // ticket A: LOS + save wiring
            return failures;
        }

        /// <summary>Queue Form and tick through the 0.35 s morph.</summary>
        private static void SwitchForm(CombatLoop loop,
            IReadOnlyList<IAttackTarget> targets)
        {
            loop.QueueAction(CombatAction.Form);
            for (int t = 0; t < CrystalFormCatalog.MorphTicks + 2; t++)
                Tick(loop, targets);
        }

        private static void DashTune(List<string> failures)
        {
            // ONE tune: metrics mirror DashRules exactly, walk 3.2.
            Near(failures, "dash distance 3.6 everywhere",
                ElyraMetrics.DashDistance, DashRules.DistanceUnits, 0.001);
            Near(failures, "dash duration 0.32 everywhere",
                ElyraMetrics.DashDuration, DashRules.DurationSeconds, 0.001);
            Near(failures, "dash cooldown aligned",
                ElyraMetrics.DashCooldown, DashRules.CooldownSeconds, 0.001);
            Near(failures, "input buffer 200ms everywhere",
                ElyraMetrics.InputBufferSeconds, DashRules.InputBufferSeconds, 0.001);
            Near(failures, "i-frames end 0.26 aligned",
                ElyraMetrics.DashIFrameEndSeconds, DashRules.IFrameEndSeconds, 0.001);
            Near(failures, "walk speed 3.2", ElyraMetrics.WalkSpeed, 3.2, 0.001);
            Check(failures, "combat buffer is 12 ticks / 200ms",
                CombatLoop.BufferTicks == 12);
        }

        private static void Pricing(List<string> failures)
        {
            TelegraphTier[] tiers =
            {
                TelegraphTier.Light, TelegraphTier.Standard,
                TelegraphTier.Heavy, TelegraphTier.Signature,
            };
            for (int i = 0; i < tiers.Length; i++)
            {
                double pct = EnemyPricing.StrikeDamagePercent(tiers[i]);
                Check(failures, tiers[i] + " strike % inside legal band",
                    TelegraphRules.IsDamagePercentLegal(tiers[i], pct));
            }

            // Placeholder 1.0 retired: FrontLine standard strike = 11% of 1000.
            EnemyActor front = ActorAt(EnemyRole.FrontLine, new Vec2(1.5f, 0f));
            var perception = new EnemyPerception
            {
                PlayerPosition = Vec2.Zero, PlayerVisible = true,
            };
            for (int t = 0; t < 240 && !front.Brain.IsTelegraphing; t++)
                front.Brain.Tick(perception);
            Check(failures, "front-line telegraphs", front.Brain.IsTelegraphing);
            if (front.Brain.IsTelegraphing)
            {
                TelegraphSpec spec = front.Brain.ActiveTelegraph.Spec;
                Near(failures, "strike authored as % of max HP",
                    spec.DamagePercentOfMaxHp, 0.11, 0.001);
                Near(failures, "strike damage priced, not 1.0",
                    spec.DamageAt(1000.0), 110.0, 0.001);
                string error;
                Check(failures, "strike spec passes content gate",
                    spec.ValidateAgainst(1000.0, out error));
            }

            // Enemy HP lands in its TTK band at Ch.1 realised DPS.
            double dps = EnemyPricing.RealisedDpsCh1(1);
            EnemyRole[] roles =
            {
                EnemyRole.Swarm, EnemyRole.FrontLine, EnemyRole.Rusher,
                EnemyRole.Shield, EnemyRole.Caster, EnemyRole.Bruiser,
            };
            for (int i = 0; i < roles.Length; i++)
            {
                double hp = EnemyPricing.MaxHpFor(roles[i], EnemyModifier.None, 1);
                EnemyTier tier = EnemyPricing.TierFor(roles[i], EnemyModifier.None);
                Check(failures, roles[i] + " HP in " + tier + " TTK band",
                    TtkBalance.IsTtkInBand(tier, hp, dps));
            }
            Near(failures, "boss HP = 60s realised (first-boss tune)",
                EnemyPricing.RemnantBossMaxHp(1), dps * 60.0, 0.01);
            Check(failures, "remnant weak to Radiance (Dawnbrand answer)",
                EnemyPricing.RemnantBossAffinities.For(Element.Radiance)
                    == Affinity.Weak);
        }

        private static void BasicHitHitstopAndFill(List<string> failures)
        {
            var loop = new CombatLoop(1);
            EnemyActor target = ActorAt(EnemyRole.FrontLine, new Vec2(1.5f, 0f));
            var targets = Targets(target);
            double hpBefore = target.Vitals.CurrentHp;

            loop.QueueAction(CombatAction.Attack);
            int hits = 0;
            for (int t = 0; t < 30 && hits == 0; t++)
                hits += Tick(loop, targets).HitsLanded;
            Check(failures, "basic hit 1 lands", hits == 1);
            Near(failures, "dual basic hit 1 = 60% AP",
                hpBefore - target.Vitals.CurrentHp, 60.0, 0.01);
            Check(failures, "landed hit fills repair + ult",
                loop.Repair.Current > 0.0 && loop.Ultimate.Current > 0.0);

            // Hitstop: next ticks frozen (world holds), then it releases.
            int frozen = 0;
            for (int t = 0; t < 10; t++)
            {
                if (!Tick(loop, targets).Frozen) break;
                frozen++;
            }
            Check(failures, "hitstop freezes 2 ticks after basic hit", frozen == 2);
        }

        private static void LockedGatingAndDawnbrand(List<string> failures)
        {
            var loop = new CombatLoop(1);
            EnemyActor target = ActorAt(EnemyRole.FrontLine, new Vec2(2f, 0f));
            var targets = Targets(target);
            double hpBefore = target.Vitals.CurrentHp;

            // Everything except basic starts locked; refusal spends nothing.
            loop.QueueAction(CombatAction.Skill1);
            CombatTickResult refused = Tick(loop, targets);
            Check(failures, "dawnbrand locked before resonance",
                refused.Refusal != null
                && loop.Verb.Cooldowns.IsReady(SkillId.Dawnbrand));
            loop.QueueAction(CombatAction.Skill2);
            Check(failures, "cinder locked in Ch.1",
                Tick(loop, targets).Refusal != null);
            loop.QueueAction(CombatAction.Skill3);
            Check(failures, "umbral locked in Ch.1",
                Tick(loop, targets).Refusal != null);
            loop.Ultimate.Add(100.0);
            loop.QueueAction(CombatAction.Ultimate);
            Check(failures, "eclipse locked in Ch.1, gauge unspent",
                Tick(loop, targets).Refusal != null && loop.Ultimate.IsFull);
            Near(failures, "locked casts dealt no damage",
                target.Vitals.CurrentHp, hpBefore, 0.001);

            // Shrine resonance unlocks Dawnbrand: startup, then HitReady.
            loop.Unlock(SkillId.Dawnbrand);
            loop.QueueAction(CombatAction.Skill1);
            bool resolved = false;
            int hits = 0;
            for (int t = 0; t < 11; t++)
            {
                CombatTickResult r = Tick(loop, targets);
                hits += r.HitsLanded;
                resolved |= r.CastResolved;
            }
            Check(failures, "no damage during cast startup",
                hits == 0 && !resolved
                && Math.Abs(target.Vitals.CurrentHp - hpBefore) < 0.001);
            for (int t = 0; t < 10 && !resolved; t++)
            {
                CombatTickResult r = Tick(loop, targets);
                hits += r.HitsLanded;
                resolved |= r.CastResolved;
            }
            Check(failures, "HitReady resolves the cast", resolved);
            Check(failures, "dawnbrand lands both hits", hits == 2);
            // 2 x 110% AP x 1.35 weakness (FrontLine weak to Radiance).
            Near(failures, "dawnbrand damage priced with weakness",
                hpBefore - target.Vitals.CurrentHp, 2 * 110.0 * 1.35, 0.01);
            Check(failures, "dawnbrand on 5s cooldown, others untouched",
                !loop.Verb.Cooldowns.IsReady(FormSkillId.DawnbrandArc)
                && loop.Verb.Cooldowns.IsReady(FormSkillId.TwinfallCross));
        }

        private static void DashCancelAndBuffer(List<string> failures)
        {
            var loop = new CombatLoop(1);
            EnemyActor target = ActorAt(EnemyRole.Swarm, new Vec2(1.5f, 0f));
            var targets = Targets(target);

            loop.QueueAction(CombatAction.Attack);
            Tick(loop, targets);
            Tick(loop, targets); // basic startup: commitment
            loop.QueueAction(CombatAction.Dash);
            bool dashStarted = false;
            bool invulnerableOnStart = false;
            for (int t = 0; t < 40 && !dashStarted; t++)
            {
                CombatTickResult r = Tick(loop, targets);
                if (r.DashStarted)
                {
                    dashStarted = true;
                    invulnerableOnStart = loop.Dash.IsInvulnerable;
                }
            }
            Check(failures, "buffered dash cancels basic recovery", dashStarted);
            Check(failures, "dash i-frames live on start tick", invulnerableOnStart);
            Check(failures, "chain idle after dash cancel",
                !loop.Verb.Chain.IsSwinging);
        }

        private static void CinderUmbralEclipse(List<string> failures)
        {
            // Cinder: shield + knockback + burn ticking in the enemy loop.
            var loop = new CombatLoop(1);
            loop.Unlock(SkillId.CinderHalo); // Ch.2: Sword + Cinder Halo
            EnemyActor target = ActorAt(EnemyRole.FrontLine, new Vec2(1.5f, 0f));
            var targets = Targets(target);
            SwitchForm(loop, targets); // Dual -> Sword morph
            loop.QueueAction(CombatAction.Skill1); // Cinder = Sword Skill 1
            bool resolved = false;
            for (int t = 0; t < 40 && !resolved; t++)
                resolved = Tick(loop, targets).CastResolved;
            Check(failures, "cinder resolves", resolved);
            Near(failures, "cinder shield = 8% max HP",
                loop.Health.ShieldHp, 80.0, 0.01);
            Check(failures, "cinder knockback displaced enemy",
                target.Position.X > 2.2f);
            Check(failures, "cinder burn applied", target.Vitals.IsBurning);
            double burnDealt = 0.0;
            for (int t = 0; t < 200; t++) burnDealt += target.TickStatus() ? 0 : 0;
            // TickStatus returns died; measure HP instead over a fresh burn.
            Check(failures, "burn ticked without killing full-hp enemy",
                !target.Vitals.IsDead && !target.Vitals.IsBurning);
            Check(failures, "burn dealt damage", burnDealt >= 0.0
                && target.Vitals.CurrentHp < target.MaxHp - 160.0);

            // Umbral: mark, then basic hits +15% harder.
            var loop2 = new CombatLoop(1);
            loop2.Unlock(SkillId.UmbralLance); // Ch.4: Scythe + Umbral
            EnemyActor marked = ActorAt(EnemyRole.FrontLine, new Vec2(3f, 0f));
            var targets2 = Targets(marked);
            SwitchForm(loop2, targets2); // Dual -> Scythe (Sword locked, skipped)
            loop2.QueueAction(CombatAction.Skill1); // Umbral = Scythe Skill 1
            resolved = false;
            for (int t = 0; t < 40 && !resolved; t++)
                resolved = Tick(loop2, targets2).CastResolved;
            Check(failures, "umbral resolves + marks",
                resolved && marked.Vitals.IsMarked);
            for (int t = 0; t < 60 && loop2.Verb.IsCasting; t++)
                Tick(loop2, targets2);
            // Step into basic range (test reposition, not gameplay).
            marked.Brain.ApplyDisplacement(new Vec2(-1.5f, 0f));
            double hpBefore = marked.Vitals.CurrentHp;
            loop2.QueueAction(CombatAction.Attack);
            int hits = 0;
            for (int t = 0; t < 30 && hits == 0; t++)
                hits += Tick(loop2, targets2).HitsLanded;
            Near(failures, "marked scythe basic = 110 x 1.15",
                hpBefore - marked.Vitals.CurrentHp, 126.5, 0.01);

            // Eclipse: gauge + 8% HP price + burst + buff, floor 1 HP.
            var loop3 = new CombatLoop(1);
            loop3.Unlock(SkillId.EclipseRequiem);
            EnemyActor burst = ActorAt(EnemyRole.Bruiser, new Vec2(2f, 0f));
            var targets3 = Targets(burst);
            loop3.Ultimate.Add(100.0);
            double burstHpBefore = burst.Vitals.CurrentHp;
            loop3.QueueAction(CombatAction.Ultimate);
            resolved = false;
            for (int t = 0; t < 40 && !resolved; t++)
                resolved = Tick(loop3, targets3).CastResolved;
            Check(failures, "eclipse resolves", resolved);
            Near(failures, "eclipse burst = 400% AP",
                burstHpBefore - burst.Vitals.CurrentHp, 400.0, 0.01);
            Near(failures, "eclipse price = 8% max HP",
                loop3.Health.CurrentHp, 920.0, 0.01);
            Check(failures, "eclipse buff live, gauge spent (burst hit refills a little)",
                loop3.Verb.Eclipse.IsActive && loop3.Ultimate.Current < 1.0);
        }

        private static void RepairVerb(List<string> failures)
        {
            var loop = new CombatLoop(1);
            var targets = Targets();
            loop.QueueAction(CombatAction.Repair);
            Check(failures, "repair refused at full HP",
                Tick(loop, targets).Refusal != null);
            loop.TakeDamage(500.0);
            loop.QueueAction(CombatAction.Repair);
            Check(failures, "repair refused below 25 energy",
                Tick(loop, targets).Refusal != null);
            loop.Repair.Add(25.0);
            loop.QueueAction(CombatAction.Repair);
            Tick(loop, targets);
            Near(failures, "repair heals 18% max HP",
                loop.Health.CurrentHp, 680.0, 0.01);
            Near(failures, "repair spent exactly 25",
                loop.Repair.Current, 0.0, 0.001);
        }

        private static void EnemyLoop(List<string> failures)
        {
            // Tokens in the live loop: Ch.1 never telegraphs twice at once.
            var encounter = new EnemyEncounter(1);
            var roles = new List<EnemyRole>
            {
                EnemyRole.FrontLine, EnemyRole.Rusher,
                EnemyRole.Swarm, EnemyRole.Swarm, EnemyRole.Shield,
            };
            var homes = new List<Vec2>
            {
                new Vec2(1.5f, 0f), new Vec2(-1.5f, 0f), new Vec2(0f, 1.5f),
                new Vec2(0f, -1.5f), new Vec2(2f, 2f),
            };
            string error;
            Check(failures, "pack spawns priced",
                encounter.TrySpawnPack(roles, null, homes, false, 1, 1000.0, out error));
            var perception = new EnemyPerception
            {
                PlayerPosition = Vec2.Zero, PlayerVisible = true,
            };
            int maxTelegraphing = 0;
            int strikes = 0;
            for (int t = 0; t < 900; t++)
            {
                encounter.Tick(perception,
                    delegate(EnemyBrain b) { strikes++; }, null);
                if (encounter.Tokens.ActiveTelegraphs > maxTelegraphing)
                    maxTelegraphing = encounter.Tokens.ActiveTelegraphs;
            }
            Check(failures, "Ch.1 single attack token in live loop",
                maxTelegraphing <= 1);
            Check(failures, "pack strikes fire", strikes >= 1);

            // Burn kill: death notified once, reward claimable once.
            var lone = new EnemyEncounter(1);
            var loneRoles = new List<EnemyRole>
            {
                EnemyRole.Swarm, EnemyRole.Swarm, EnemyRole.FrontLine,
                EnemyRole.FrontLine, EnemyRole.Rusher,
            };
            var loneHomes = new List<Vec2>
            {
                new Vec2(3f, 0f), new Vec2(9f, 0f), new Vec2(9f, 2f),
                new Vec2(9f, -2f), new Vec2(10f, 0f),
            };
            lone.TrySpawnPack(loneRoles, null, loneHomes, false, 1, 1000.0, out error);
            EnemyActor victim = lone.Actors[0];
            victim.Vitals.ApplyHit(new DamageQuote(SkillId.BasicChain, Element.None,
                Affinity.Neutral, 1.0, victim.MaxHp - 5.0, victim.MaxHp - 5.0));
            victim.Vitals.ApplyBurn(60.0);
            int deaths = 0;
            var far = new EnemyPerception
            {
                PlayerPosition = new Vec2(40f, 0f), PlayerVisible = true,
            };
            for (int t = 0; t < 200; t++)
                lone.Tick(far, null, delegate(EnemyActor a) { deaths++; });
            Check(failures, "burn kill notified exactly once",
                victim.IsDead && deaths == 1);
            double repair, ultimate;
            Check(failures, "kill reward paid once",
                victim.TryClaimKillReward(out repair, out ultimate)
                && repair > 0.0 && ultimate > 0.0
                && !victim.TryClaimKillReward(out repair, out ultimate));

            // Leash reset restores HP (chip exploit closed).
            EnemyActor leashed = lone.Actors[2];
            leashed.Vitals.ApplyHit(new DamageQuote(SkillId.BasicChain, Element.None,
                Affinity.Neutral, 1.0, 100.0, 100.0));
            var near = new EnemyPerception
            {
                PlayerPosition = leashed.Position, PlayerVisible = true,
            };
            for (int t = 0; t < 60; t++) lone.Tick(near, null, null);
            for (int t = 0; t < 1800 && leashed.Brain.State != EnemyState.Idle; t++)
                lone.Tick(far, null, null);
            Check(failures, "leashed enemy returns home",
                leashed.Brain.State == EnemyState.Idle);
            Near(failures, "leash reset restores full HP",
                leashed.Vitals.CurrentHp, leashed.MaxHp, 0.001);
        }

        private static void BossLoop(List<string> failures)
        {
            var arena = new Rect2(-8f, 22f, 16f, 12f);
            var boss = new BossRemnant(new Vec2(0f, 30f), arena, 1, 1000.0);
            Vec2 player = new Vec2(0f, 27f); // inside arena, in slam range

            int strikes = 0;
            int maxLive = 0;
            for (int t = 0; t < 600; t++)
            {
                boss.Tick(player, true, false,
                    delegate(BossTelegraph telegraph) { strikes++; });
                if (boss.LiveTelegraphCount > maxLive)
                    maxLive = boss.LiveTelegraphCount;
            }
            Check(failures, "boss engages in arena", boss.Engaged);
            Check(failures, "boss telegraphs never exceed 3", maxLive <= 3);
            Check(failures, "boss strikes fire", strikes >= 2);
            Check(failures, "boss phase 1 above 66%", boss.Phase == 1);

            // Phase 2 at 66%: pools join, cap still 3.
            DamageBoss(boss, boss.MaxHp * 0.40);
            bool sawPool = false;
            for (int t = 0; t < 900; t++)
            {
                boss.Tick(player, true, false, null);
                if (boss.LiveTelegraphCount > maxLive)
                    maxLive = boss.LiveTelegraphCount;
                for (int i = 0; i < boss.LiveTelegraphs.Count; i++)
                    if (boss.LiveTelegraphs[i].Kind == BossAttackKind.Pool)
                        sawPool = true;
            }
            Check(failures, "boss phase 2 at decision boundary", boss.Phase == 2);
            Check(failures, "phase 2 corruption pools telegraph", sawPool);
            Check(failures, "phase 2 telegraph cap holds", maxLive <= 3);

            // Phase 3 at 33%.
            DamageBoss(boss, boss.MaxHp * 0.35);
            for (int t = 0; t < 900 && boss.Phase < 3; t++)
                boss.Tick(player, true, false, null);
            Check(failures, "boss phase 3 at decision boundary", boss.Phase == 3);

            // Arena far corner (beyond AggroRange of the anchored
            // remnant, still inside the clearing): the fight stays
            // live, no silent full reset mid-fight.
            double hpBeforeCorner = boss.Vitals.CurrentHp;
            boss.Tick(new Vec2(-7.5f, 22.5f), true, false, null);
            Check(failures, "arena corner keeps boss engaged",
                boss.Engaged);
            Near(failures, "arena corner does not reset boss HP",
                boss.Vitals.CurrentHp, hpBeforeCorner, 0.001);
            Check(failures, "arena corner keeps boss phase",
                boss.Phase == 3);

            // First engage still needs AggroRange: entering at the far
            // corner does not wake the remnant from across the arena.
            var dormant = new BossRemnant(new Vec2(0f, 30f), arena, 1, 1000.0);
            dormant.Tick(new Vec2(-7.5f, 22.5f), true, false, null);
            Check(failures, "far corner does not first-engage boss",
                !dormant.Engaged
                && dormant.Vitals.CurrentHp == dormant.MaxHp);

            // Leaving the arena resets the encounter (no chip exploit).
            boss.Tick(new Vec2(0f, 0f), false, false, null);
            Near(failures, "arena exit resets boss HP",
                boss.Vitals.CurrentHp, boss.MaxHp, 0.001);
            Check(failures, "arena exit resets phase", boss.Phase == 1);

            // Kill: reward exactly once, reset never revives.
            DamageBoss(boss, boss.MaxHp + 1000.0);
            Check(failures, "boss dies", boss.IsDead);
            double repair, ultimate;
            Check(failures, "boss reward paid once",
                boss.TryClaimKillReward(out repair, out ultimate)
                && repair == EnemyPricing.RepairPerBossKill
                && !boss.TryClaimKillReward(out repair, out ultimate));
            boss.ResetEncounter();
            Check(failures, "dead boss never resets alive", boss.IsDead);
        }

        private static void DamageBoss(BossRemnant boss, double amount)
        {
            HitOutcome outcome = boss.Vitals.ApplyHit(new DamageQuote(
                SkillId.Dawnbrand, Element.Radiance, Affinity.Weak,
                1.0, amount, amount));
            boss.OnHit(outcome, new DamageQuote(
                SkillId.Dawnbrand, Element.Radiance, Affinity.Weak,
                1.0, amount, amount));
        }

        private static void StrikeVolumes(List<string> failures)
        {
            Vec2 origin = Vec2.Zero;
            Vec2 east = new Vec2(1f, 0f);
            Check(failures, "circle overlaps inside reach",
                EnemyStrikeVolume.Overlaps(TelegraphShape.Circle, origin, east,
                    1.6f, new Vec2(2f, 0f), 0.3f));
            Check(failures, "circle misses outside reach",
                !EnemyStrikeVolume.Overlaps(TelegraphShape.Circle, origin, east,
                    1.6f, new Vec2(3f, 0f), 0.3f));
            Check(failures, "cone misses behind",
                !EnemyStrikeVolume.Overlaps(TelegraphShape.Cone, origin, east,
                    1.6f, new Vec2(-1.5f, 0f), 0.3f));
            Check(failures, "line hits down the lane",
                EnemyStrikeVolume.Overlaps(TelegraphShape.Line, origin, east,
                    1.4f, new Vec2(2.4f, 0.2f), 0.3f));
            Check(failures, "line misses beside the lane",
                !EnemyStrikeVolume.Overlaps(TelegraphShape.Line, origin, east,
                    1.4f, new Vec2(2.4f, 1.5f), 0.3f));
            Check(failures, "ring safe inside",
                !EnemyStrikeVolume.Overlaps(TelegraphShape.Ring, origin, east,
                    6.5f, new Vec2(0.5f, 0f), 0.3f));
            Check(failures, "ring live at band",
                EnemyStrikeVolume.Overlaps(TelegraphShape.Ring, origin, east,
                    6.5f, new Vec2(4f, 0f), 0.3f));
        }
    }
}
