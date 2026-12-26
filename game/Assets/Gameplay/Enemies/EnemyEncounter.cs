// Encounter owner: composition gate + token pool + ticking every brain
// and actor (burn/mark status, death, leash-reset restore). Spawn
// refusal = re-author/stagger, never breach caps (proposal S5/S10
// fixtures: tokens, leash, reset, telegraph floor - see EnemySelfTests).
// Attack tokens live here and only here: brains must hold one before
// telegraphing, so the Ch.1 single-attacker rule is structural.
using System;
using System.Collections.Generic;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Core.Difficulty;

namespace Eclipsia.Gameplay.Enemies
{
    public sealed class EnemyEncounter
    {
        private readonly List<EnemyBrain> _enemies = new List<EnemyBrain>();
        private readonly List<EnemyActor> _actors = new List<EnemyActor>();
        private int _nextId = 1;
        private readonly int _chapter;
        private readonly DifficultySelection _difficulty; // null = Standard

        public AttackTokenPool Tokens { get; private set; }
        public IReadOnlyList<EnemyBrain> Enemies { get { return _enemies; } }
        /// <summary>Brain+vitals pairs, same order as Enemies. Combat targets.</summary>
        public IReadOnlyList<EnemyActor> Actors { get { return _actors; } }
        public int LiveCount
        {
            get
            {
                int n = 0;
                for (int i = 0; i < _enemies.Count; i++)
                    if (_enemies[i].State != EnemyState.Dead) n++;
                return n;
            }
        }
        public bool Cleared { get { return LiveCount == 0; } }

        /// <param name="idBase">Actor ids start at idBase+1. Multi-pack
        /// levels pass a cumulative base so ids stay unique across packs
        /// (CombatLoop resolves targets by Id).</param>
        public EnemyEncounter(int chapter, DifficultySelection difficulty = null,
                              int idBase = 0)
        {
            _nextId = idBase + 1;
            _chapter = chapter;
            _difficulty = difficulty;
            Tokens = new AttackTokenPool(AttackTokenPool.PhaseForChapter(chapter));
            ApplyTokenCap();
        }

        private void ApplyTokenCap()
        {
            if (_difficulty != null)
                Tokens.SetTokenCap(DifficultyRules.AttackTokenCap(
                    _chapter, _difficulty.Active));
        }

        /// <summary>
        /// Encounter boundary (encounter cleared / sanctuary rest /
        /// respawn): apply any pending difficulty change and re-derive
        /// the token cap. Never call mid-telegraph. Returns true if the
        /// active sliders changed. Living enemies keep their priced HP
        /// until their next reset; new telegraphs read the new windup.
        /// </summary>
        public bool ApplyDifficultyAtEncounterBoundary()
        {
            if (_difficulty == null) return false;
            bool changed = _difficulty.ApplyAtEncounterBoundary();
            ApplyTokenCap();
            return changed;
        }

        /// <summary>Validate the whole pack before spawning any of it (atomic).</summary>
        public bool TrySpawnPack(IList<EnemyRole> roles, IList<EnemyModifier> modifiers,
            IList<Vec2> homes, bool peak, out string error)
        {
            return TrySpawnPack(roles, modifiers, homes, peak, 1,
                ElyraStats.MaxHp(1), out error);
        }

        /// <param name="elyraLevel">Prices enemy HP (TTK bands) at this level.</param>
        /// <param name="elyraMaxHp">Prices strike damage as % of this.</param>
        public bool TrySpawnPack(IList<EnemyRole> roles, IList<EnemyModifier> modifiers,
            IList<Vec2> homes, bool peak, int elyraLevel, double elyraMaxHp,
            out string error)
        {
            if (homes == null || homes.Count != roles.Count)
            { error = "homes must match roles"; return false; }
            if (!EncounterComposer.Validate(roles, modifiers, peak, out error)) return false;
            if (LiveCount + roles.Count > EncounterComposer.MaxLiveEnemies)
            { error = "live-enemy cap"; return false; }
            for (int i = 0; i < roles.Count; i++)
            {
                EnemyModifier mod = modifiers != null && i < modifiers.Count
                    ? modifiers[i] : EnemyModifier.None;
                var brain = new EnemyBrain(_nextId++, roles[i], mod, homes[i], Tokens,
                    elyraMaxHp, 0.0, _difficulty);
                _enemies.Add(brain);
                _actors.Add(new EnemyActor(brain, elyraLevel, _difficulty));
            }
            error = null;
            return true;
        }

        /// <summary>
        /// Tick all brains. <paramref name="onStrike"/> fires once per resolved
        /// telegraph; the handler consumes brain.PendingStrike (hit/dash/cover).
        /// </summary>
        public void Tick(EnemyPerception perception, Action<EnemyBrain> onStrike)
        {
            Tick(perception, onStrike, null);
        }

        /// <summary>
        /// One 60 Hz tick: burn/mark status first (a burn kill retires the
        /// telegraph before it can strike), then brains (tokens gate every
        /// telegraph), then leash-reset restore. onDeath fires exactly
        /// once per enemy, however it died; claim the reward there.
        /// </summary>
        public void Tick(EnemyPerception perception, Action<EnemyBrain> onStrike,
            Action<EnemyActor> onDeath)
        {
            Tick(brain => perception, onStrike, onDeath);
        }

        /// <summary>
        /// Per-brain perception: line of sight differs per enemy (one
        /// behind a wall must not aggro because a packmate can see
        /// Elyra), so the integrator resolves perception per brain -
        /// PlayerVisible = LOS clear from that brain's position. The
        /// shared-perception overload above stays for fixtures.
        /// </summary>
        public void Tick(Func<EnemyBrain, EnemyPerception> perceptionFor,
            Action<EnemyBrain> onStrike, Action<EnemyActor> onDeath)
        {
            if (perceptionFor == null) throw new ArgumentNullException("perceptionFor");
            for (int i = 0; i < _actors.Count; i++)
            {
                if (_actors[i].TickStatus() && onDeath != null)
                    onDeath(_actors[i]);
            }
            for (int i = 0; i < _enemies.Count; i++)
            {
                bool wasDead = _actors[i].IsDead;
                if (_enemies[i].Tick(perceptionFor(_enemies[i])) && onStrike != null)
                    onStrike(_enemies[i]);
                _actors[i].AfterBrainTick();
                if (!wasDead && _actors[i].IsDead && onDeath != null)
                    onDeath(_actors[i]);
            }
        }

        /// <summary>Deaths caused outside Tick (Elyra's hits): notify once each.</summary>
        public void NotifyExternalDeaths(Action<EnemyActor> onDeath)
        {
            if (onDeath == null) return;
            for (int i = 0; i < _actors.Count; i++)
                if (_actors[i].IsDead) onDeath(_actors[i]);
        }

        /// <summary>Sanctuary rest / death return: living enemies home +
        /// full HP; the dead stay dead (rewards idempotent, no farming).</summary>
        public void ResetAll()
        {
            for (int i = 0; i < _enemies.Count; i++)
            {
                if (_enemies[i].State == EnemyState.Dead) continue;
                _enemies[i].ResetToIdle();
                _actors[i].RestoreFull();
            }
            Tokens.Reset();
        }
    }
}
