// Eclipsia Framework V2 - combat core (pure rules, no UnityEngine).
// Source numbers: ruinlight-design/framework-v2/PROPOSAL.md (proposal tune,
// playtest to confirm). Rules context: eclipsia_game_dev encounters-balance.
using System;

namespace Eclipsia.Core.Combat
{
    /// <summary>
    /// Fixed skill elements. Corruption is deliberately NOT an element and
    /// must never be added here; it is visually/mechanically distinct.
    /// </summary>
    public enum Element
    {
        None = 0,     // basic chain and the Eclipse Requiem buff
        Radiance = 1, // Dawnbrand, fixed forever
        Ember = 2,    // Cinder Halo, fixed forever
        Void = 3,     // Umbral Lance, fixed forever
    }

    public enum SkillId
    {
        BasicChain = 0,
        Dawnbrand = 1,
        CinderHalo = 2,
        UmbralLance = 3,
        EclipseRequiem = 4, // ultimate, gauge-gated (not cooldown-gated)
    }

    /// <summary>How a target answers one element. Multipliers in ElyraStats.</summary>
    public enum Affinity
    {
        Neutral = 0,
        Weak = 1,
        Resistant = 2,
        Immune = 3,
    }

    public enum EnemyTier
    {
        Fodder = 0,
        Standard = 1,
        Bruiser = 2,
        Elite = 3,
        Boss = 4,
    }

    public enum TelegraphTier
    {
        Light = 0,
        Standard = 1,
        Heavy = 2,
        Signature = 3,
    }

    /// <summary>Telegraph footprint vocabulary (shape carries meaning, not colour alone).</summary>
    public enum TelegraphShape
    {
        Circle = 0,
        Cone = 1,
        Line = 2,
        Ring = 3,
    }

    /// <summary>
    /// The one combat clock: 60 Hz simulation, render interpolates elsewhere.
    /// All timers in this folder advance in whole ticks; seconds are derived
    /// by multiplication (never accumulated) so replays cannot drift.
    /// </summary>
    public static class CombatClock
    {
        public const int TicksPerSecond = 60;
        public const double TickSeconds = 1.0 / TicksPerSecond;

        public static double TicksToSeconds(int ticks)
        {
            return ticks * TickSeconds;
        }

        /// <summary>First whole tick at or after <paramref name="seconds"/>.</summary>
        public static int SecondsToTicksCeil(double seconds)
        {
            if (seconds <= 0.0) return 0;
            return (int)Math.Ceiling(seconds * TicksPerSecond - 1e-9);
        }
    }
}
