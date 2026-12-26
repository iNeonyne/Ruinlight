// Eclipsia Framework V2 ticket C - enemy roles as distinct answers.
// Source: ruinlight-design/mechanics-plan/PROPOSAL.md S5, applied to
// gdd-canon S5.7 / handoff doc 03 (2026-12-26). Numbers are tuning data.
// Pure rules: no UnityEngine, 60 Hz tick inputs only (see EnemyBrain).
using System;
using System.Collections.Generic;
using Eclipsia.Core.Combat;

namespace Eclipsia.Gameplay.Enemies
{
    /// <summary>Each role demands a different player answer; elite is a modifier, not a role.</summary>
    public enum EnemyRole
    {
        Swarm = 0,     // answer: area / Cinder Halo, do not tunnel one target
        FrontLine = 1, // answer: steady chain, watch the telegraphed swing
        Rusher = 2,    // answer: dash sideways, punish the committed lunge
        Kiter = 3,     // answer: corner it / Umbral Lance, it flees melee
        Caster = 4,    // answer: interrupt the channel (interrupt points, no poise)
        Shield = 5,    // answer: flank / mark, frontal hits are blunted
        Bruiser = 6,   // answer: bait the heavy telegraph, punish recovery
        Support = 7,   // answer: kill first, it sustains the pack
        Summoner = 8,  // answer: kill first / interrupt, caps pack growth
        Sniper = 9,    // answer: break line of sight, close during reload
    }

    [Flags]
    public enum EnemyModifier
    {
        None = 0,
        Elite = 1, // stronger stats + one extra telegraphed attack; never a rare-variant marker
        Rare = 2,  // Q192-200: ~5% replacement, appearance only, no icon/sting; bosses never rare
    }

    public readonly struct EnemyRoleProfile
    {
        public readonly EnemyRole Role;
        public readonly int ThreatPoints;
        public readonly float PreferredRange;   // ground units it tries to hold
        public readonly float AggroRange;
        public readonly float MoveSpeed;        // units/second at 60 Hz sim
        public readonly int InterruptPoints;    // hits to break a channel; 0 = not channelled
        public readonly TelegraphTier DefaultTier;
        public readonly TelegraphShape DefaultShape;
        public readonly bool IsRanged;

        public EnemyRoleProfile(EnemyRole role, int threat, float preferredRange, float aggroRange,
            float moveSpeed, int interruptPoints, TelegraphTier tier, TelegraphShape shape, bool isRanged)
        {
            Role = role; ThreatPoints = threat; PreferredRange = preferredRange;
            AggroRange = aggroRange; MoveSpeed = moveSpeed; InterruptPoints = interruptPoints;
            DefaultTier = tier; DefaultShape = shape; IsRanged = isRanged;
        }
    }

    public static class EnemyRoles
    {
        // Threat: standard pack 8-12 pts, peak 14-18 (proposal S5).
        private static readonly EnemyRoleProfile[] Profiles =
        {
            new EnemyRoleProfile(EnemyRole.Swarm,     1, 1.2f, 7f,  3.4f, 0, TelegraphTier.Light,    TelegraphShape.Circle, false),
            new EnemyRoleProfile(EnemyRole.FrontLine, 2, 1.6f, 8f,  2.6f, 0, TelegraphTier.Standard, TelegraphShape.Cone,   false),
            new EnemyRoleProfile(EnemyRole.Rusher,    2, 1.4f, 10f, 4.2f, 0, TelegraphTier.Standard, TelegraphShape.Line,   false),
            new EnemyRoleProfile(EnemyRole.Kiter,     2, 5.5f, 9f,  3.2f, 0, TelegraphTier.Standard, TelegraphShape.Line,   true),
            new EnemyRoleProfile(EnemyRole.Caster,    3, 6.0f, 9f,  2.2f, 2, TelegraphTier.Heavy,    TelegraphShape.Circle, true),
            new EnemyRoleProfile(EnemyRole.Shield,    3, 1.8f, 8f,  2.0f, 0, TelegraphTier.Standard, TelegraphShape.Cone,   false),
            new EnemyRoleProfile(EnemyRole.Bruiser,   4, 2.0f, 8f,  2.1f, 0, TelegraphTier.Heavy,    TelegraphShape.Circle, false),
            new EnemyRoleProfile(EnemyRole.Support,   3, 6.5f, 9f,  2.6f, 2, TelegraphTier.Heavy,    TelegraphShape.Ring,   true),
            new EnemyRoleProfile(EnemyRole.Summoner,  4, 7.0f, 10f, 2.0f, 3, TelegraphTier.Heavy,    TelegraphShape.Ring,   true),
            new EnemyRoleProfile(EnemyRole.Sniper,    3, 9.0f, 12f, 2.4f, 1, TelegraphTier.Heavy,    TelegraphShape.Line,   true),
        };

        public static EnemyRoleProfile Profile(EnemyRole role)
        {
            int i = (int)role;
            if (i < 0 || i >= Profiles.Length) throw new ArgumentOutOfRangeException("role");
            return Profiles[i];
        }

        public static int ThreatOf(EnemyRole role, EnemyModifier modifier)
        {
            int t = Profile(role).ThreatPoints;
            if ((modifier & EnemyModifier.Elite) != 0) t += 2;
            return t;
        }

        public static bool IsSupportOrSummoner(EnemyRole role)
        {
            return role == EnemyRole.Support || role == EnemyRole.Summoner;
        }
    }

    /// <summary>
    /// Encounter composition gate (proposal S5): budget by threat, not count.
    /// Refusal means re-author the pack, never breach a cap at spawn time.
    /// </summary>
    public static class EncounterComposer
    {
        // Single source: Core TelegraphRules (applied mechanics). Do not fork.
        public const int MaxLiveEnemies = TelegraphRules.MaxLiveEnemies;
        public const int MaxSameAnswerRoles = 2;
        public const int MaxSupportOrSummoner = 1;
        public const int StandardThreatMin = TelegraphRules.StandardThreatMin;
        public const int StandardThreatMax = TelegraphRules.StandardThreatMax;
        public const int PeakThreatMin = TelegraphRules.PeakThreatMin;
        public const int PeakThreatMax = TelegraphRules.PeakThreatMax;

        public static int ThreatTotal(IList<EnemyRole> roles, IList<EnemyModifier> modifiers)
        {
            int total = 0;
            for (int i = 0; i < roles.Count; i++)
                total += EnemyRoles.ThreatOf(roles[i],
                    modifiers != null && i < modifiers.Count ? modifiers[i] : EnemyModifier.None);
            return total;
        }

        /// <param name="peak">Authored peak/elite pack (14-18) vs standard pack (8-12).</param>
        public static bool Validate(IList<EnemyRole> roles, IList<EnemyModifier> modifiers,
            bool peak, out string error)
        {
            if (roles == null || roles.Count == 0) { error = "empty pack"; return false; }
            if (roles.Count > MaxLiveEnemies) { error = "more than 6 live enemies"; return false; }
            var counts = new Dictionary<EnemyRole, int>();
            int support = 0;
            for (int i = 0; i < roles.Count; i++)
            {
                int c;
                counts.TryGetValue(roles[i], out c);
                counts[roles[i]] = c + 1;
                if (counts[roles[i]] > MaxSameAnswerRoles)
                { error = "more than 2 same-answer role: " + roles[i]; return false; }
                if (EnemyRoles.IsSupportOrSummoner(roles[i])) support++;
            }
            if (support > MaxSupportOrSummoner)
            { error = "more than 1 support/summoner"; return false; }
            int threat = ThreatTotal(roles, modifiers);
            int lo = peak ? PeakThreatMin : StandardThreatMin;
            int hi = peak ? PeakThreatMax : StandardThreatMax;
            if (threat < lo || threat > hi)
            { error = "threat " + threat + " outside " + lo + "-" + hi; return false; }
            error = null;
            return true;
        }
    }
}
