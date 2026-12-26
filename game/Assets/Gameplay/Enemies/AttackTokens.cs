// Attack tokens + telegraph gate (proposal S5: tokens 1 Ch.1 / 2 standard /
// 3 late; at most 3 simultaneous telegraphs; telegraph floor 27 ticks).
// One owner per encounter; enemies must hold a token BEFORE telegraphing,
// so an untelegraphed or over-cap attack is impossible by construction.
using System.Collections.Generic;
using Eclipsia.Core.Combat;

namespace Eclipsia.Gameplay.Enemies
{
    public enum TokenPhase
    {
        Chapter1 = 0, // 1 simultaneous attacker: teach reading one telegraph
        Standard = 1, // 2
        Late = 2,     // 3 (never above the 3-telegraph cap)
    }

    public sealed class AttackTokenPool
    {
        public const int MaxConcurrentTelegraphs = TelegraphRules.MaxConcurrentTelegraphs;
        public const int MinTelegraphTicks = 27;      // 0.45 s at 60 Hz floor
        public const int BigHitMinTicks = 39;         // heavy/signature 39-60 ticks
        public const int BigHitMaxTicks = 60;

        private readonly HashSet<int> _tokenHolders = new HashSet<int>();
        private readonly HashSet<int> _telegraphing = new HashSet<int>();

        public TokenPhase Phase { get; private set; }
        public int TokenCap { get { return Phase == TokenPhase.Chapter1 ? TelegraphRules.AttackTokensChapter1 : Phase == TokenPhase.Standard ? TelegraphRules.AttackTokensStandard : TelegraphRules.AttackTokensLate; } }
        public int TokensHeld { get { return _tokenHolders.Count; } }
        public int ActiveTelegraphs { get { return _telegraphing.Count; } }

        public AttackTokenPool(TokenPhase phase) { Phase = phase; }

        public static TokenPhase PhaseForChapter(int chapter)
        {
            if (chapter <= 1) return TokenPhase.Chapter1;
            if (chapter >= TelegraphRules.LateTokenChapterStart) return TokenPhase.Late;
            return TokenPhase.Standard;
        }

        public bool TryAcquireToken(int enemyId)
        {
            if (_tokenHolders.Contains(enemyId)) return true;
            if (_tokenHolders.Count >= TokenCap) return false;
            _tokenHolders.Add(enemyId);
            return true;
        }

        public bool HoldsToken(int enemyId) { return _tokenHolders.Contains(enemyId); }

        /// <summary>Begin a telegraph: needs a token, a free telegraph slot, and a legal windup.</summary>
        public bool TryBeginTelegraph(int enemyId, TelegraphSpec spec, out string error)
        {
            if (!_tokenHolders.Contains(enemyId)) { error = "no attack token"; return false; }
            if (_telegraphing.Contains(enemyId)) { error = "already telegraphing"; return false; }
            if (_telegraphing.Count >= MaxConcurrentTelegraphs) { error = "telegraph cap"; return false; }
            int ticks = CombatClock.SecondsToTicksCeil(spec.WindupSeconds);
            if (ticks < MinTelegraphTicks) { error = "windup below 27-tick floor"; return false; }
            if ((spec.Tier == TelegraphTier.Heavy || spec.Tier == TelegraphTier.Signature)
                && ticks < BigHitMinTicks) { error = "big hit below 39-tick floor"; return false; }
            string specError;
            if (!spec.Validate(out specError)) { error = specError; return false; }
            _telegraphing.Add(enemyId);
            error = null;
            return true;
        }

        /// <summary>Telegraph resolved/retired: frees the slot; brain releases the token at strike so it rotates during recovery.</summary>
        public void EndTelegraph(int enemyId) { _telegraphing.Remove(enemyId); }

        /// <summary>Death, leash-reset, stagger or unload: frees token and telegraph slot at once.</summary>
        public void ReleaseAll(int enemyId)
        {
            _telegraphing.Remove(enemyId);
            _tokenHolders.Remove(enemyId);
        }

        public void Reset() { _tokenHolders.Clear(); _telegraphing.Clear(); }
    }
}
