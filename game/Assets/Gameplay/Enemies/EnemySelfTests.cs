// Headless fixtures for ticket C (proposal S10: AI tokens/leash/reset,
// telegraph floor, composition). Same pattern as Core CombatSelfTests:
// RunAll returns failure strings; empty = pass. No NUnit/Unity dependency.
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Combat;

namespace Eclipsia.Gameplay.Enemies
{
    public static class EnemySelfTests
    {
        private static void Check(List<string> failures, bool condition, string name)
        {
            if (!condition) failures.Add(name);
        }

        private static EnemyPerception Seeing(Vec2 player)
        {
            return new EnemyPerception
            {
                PlayerPosition = player,
                PlayerVisible = true,
                PlayerInSanctuary = false,
                PlayerDead = false,
            };
        }

        public static List<string> RunAll()
        {
            var failures = new List<string>();

            // Composition: standard pack in budget, caps enforced.
            string error;
            var pack = new List<EnemyRole>
                { EnemyRole.FrontLine, EnemyRole.FrontLine, EnemyRole.Caster, EnemyRole.Swarm, EnemyRole.Swarm };
            Check(failures, EncounterComposer.Validate(pack, null, false, out error),
                "standard pack 2+2+3+1+1=9 validates: " + error);
            var threeSame = new List<EnemyRole>
                { EnemyRole.Swarm, EnemyRole.Swarm, EnemyRole.Swarm, EnemyRole.Bruiser, EnemyRole.Caster };
            Check(failures, !EncounterComposer.Validate(threeSame, null, false, out error),
                "3 same-answer roles refused");
            var twoSupport = new List<EnemyRole>
                { EnemyRole.Support, EnemyRole.Summoner, EnemyRole.FrontLine, EnemyRole.Swarm };
            Check(failures, !EncounterComposer.Validate(twoSupport, null, false, out error),
                "support+summoner refused");
            var overThreat = new List<EnemyRole>
                { EnemyRole.Bruiser, EnemyRole.Bruiser, EnemyRole.Caster, EnemyRole.Shield };
            Check(failures, !EncounterComposer.Validate(overThreat, null, false, out error),
                "over-budget standard pack refused");

            // Tokens by chapter: 1 / 2 / 3, telegraph cap 3, floor 27 ticks.
            Check(failures, new AttackTokenPool(TokenPhase.Chapter1).TokenCap == 1, "Ch1 token cap 1");
            Check(failures, new AttackTokenPool(TokenPhase.Standard).TokenCap == 2, "standard token cap 2");
            Check(failures, new AttackTokenPool(TokenPhase.Late).TokenCap == 3, "late token cap 3");
            var pool = new AttackTokenPool(TokenPhase.Chapter1);
            Check(failures, pool.TryAcquireToken(1) && !pool.TryAcquireToken(2),
                "Ch1 second attacker denied token");
            var shortSpec = new TelegraphSpec(TelegraphTier.Light, TelegraphShape.Circle, 0.30, 10.0);
            Check(failures, !pool.TryBeginTelegraph(1, shortSpec, out error),
                "sub-27-tick telegraph refused");
            var legal = TelegraphSpec.Proposal(TelegraphTier.Light, TelegraphShape.Circle, 10.0);
            Check(failures, pool.TryBeginTelegraph(1, legal, out error),
                "legal telegraph begins: " + error);
            pool.ReleaseAll(1);
            Check(failures, pool.TokensHeld == 0 && pool.ActiveTelegraphs == 0,
                "release frees token and telegraph slot");

            // Brain: aggro -> alert -> combat -> telegraph -> strike once.
            var encounter = new EnemyEncounter(2);
            var roles = new List<EnemyRole>
                { EnemyRole.FrontLine, EnemyRole.FrontLine, EnemyRole.Caster, EnemyRole.Swarm, EnemyRole.Swarm };
            var homes = new List<Vec2>
                { new Vec2(1.5f, 0f), new Vec2(9f, 0f), new Vec2(9f, 2f), new Vec2(9f, -2f), new Vec2(10f, 0f) };
            Check(failures, encounter.TrySpawnPack(roles, null, homes, false, out error),
                "encounter spawns: " + error);
            EnemyBrain front = encounter.Enemies[0];
            int strikes = 0;
            for (int t = 0; t < 240 && strikes == 0; t++)
                encounter.Tick(Seeing(Vec2.Zero), delegate(EnemyBrain b) { strikes++; });
            Check(failures, front.State == EnemyState.Combat, "front-line reaches combat");
            Check(failures, strikes == 1, "exactly one strike fired in window, got " + strikes);

            // Sanctuary no-aggro + leash reset.
            var sanctuary = Seeing(new Vec2(1f, 0f));
            sanctuary.PlayerInSanctuary = true;
            var lone = new EnemyBrain(99, EnemyRole.Rusher, EnemyModifier.None,
                Vec2.Zero, new AttackTokenPool(TokenPhase.Standard));
            for (int t = 0; t < 60; t++) lone.Tick(sanctuary);
            Check(failures, lone.State == EnemyState.Idle, "sanctuary never aggros");
            for (int t = 0; t < 40; t++) lone.Tick(Seeing(new Vec2(1f, 0f)));
            Check(failures, lone.State == EnemyState.Combat, "rusher aggros outside sanctuary");
            for (int t = 0; t < 600 && lone.State != EnemyState.Idle; t++)
                lone.Tick(Seeing(new Vec2(40f, 0f))); // beyond 16u leash
            Check(failures, lone.State == EnemyState.Idle && lone.Position.Equals(Vec2.Zero),
                "leash returns and resets home");

            // Interrupt points: caster channel breaks on 2nd hit, not 1st.
            var casterPool = new AttackTokenPool(TokenPhase.Standard);
            var caster = new EnemyBrain(7, EnemyRole.Caster, EnemyModifier.None,
                new Vec2(6f, 0f), casterPool);
            for (int t = 0; t < 120 && !caster.IsTelegraphing; t++) caster.Tick(Seeing(Vec2.Zero));
            Check(failures, caster.IsTelegraphing, "caster telegraphs channel");
            Check(failures, !caster.OnHit() && caster.IsTelegraphing, "1st hit does not interrupt");
            Check(failures, caster.OnHit() && !caster.IsTelegraphing, "2nd hit interrupts channel");
            Check(failures, casterPool.TokensHeld == 0, "interrupt frees token");

            // Death frees token/slot so the pack can keep attacking.
            var bruiserPool = new AttackTokenPool(TokenPhase.Chapter1);
            var bruiser = new EnemyBrain(8, EnemyRole.Bruiser, EnemyModifier.Elite,
                new Vec2(2f, 0f), bruiserPool);
            for (int t = 0; t < 120 && !bruiser.IsTelegraphing; t++) bruiser.Tick(Seeing(Vec2.Zero));
            bruiser.Kill();
            Check(failures, bruiser.State == EnemyState.Dead
                && bruiserPool.TokensHeld == 0 && bruiserPool.ActiveTelegraphs == 0,
                "death frees token and telegraph");

            return failures;
        }
    }
}
