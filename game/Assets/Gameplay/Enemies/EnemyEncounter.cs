// Encounter owner: composition gate + token pool + ticking every brain.
// Spawn refusal = re-author/stagger, never breach caps (proposal S5/S10
// fixtures: tokens, leash, reset, telegraph floor - see EnemySelfTests).
using System;
using System.Collections.Generic;
using Eclipsia.Core;

namespace Eclipsia.Gameplay.Enemies
{
    public sealed class EnemyEncounter
    {
        private readonly List<EnemyBrain> _enemies = new List<EnemyBrain>();
        private int _nextId = 1;

        public AttackTokenPool Tokens { get; private set; }
        public IReadOnlyList<EnemyBrain> Enemies { get { return _enemies; } }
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

        public EnemyEncounter(int chapter)
        {
            Tokens = new AttackTokenPool(AttackTokenPool.PhaseForChapter(chapter));
        }

        /// <summary>Validate the whole pack before spawning any of it (atomic).</summary>
        public bool TrySpawnPack(IList<EnemyRole> roles, IList<EnemyModifier> modifiers,
            IList<Vec2> homes, bool peak, out string error)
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
                _enemies.Add(new EnemyBrain(_nextId++, roles[i], mod, homes[i], Tokens));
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
            for (int i = 0; i < _enemies.Count; i++)
            {
                if (_enemies[i].Tick(perception) && onStrike != null)
                    onStrike(_enemies[i]);
            }
        }

        public void ResetAll()
        {
            for (int i = 0; i < _enemies.Count; i++)
                if (_enemies[i].State != EnemyState.Dead) _enemies[i].ResetToIdle();
            Tokens.Reset();
        }
    }
}
