// Level -> line-of-sight wiring (ticket A): which authored props
// occlude sight/strikes, at what heights, and how a wall-clipped
// strike resolves. Pure C# (no UnityEngine); GreyboxBootstrap feeds
// positions and draws the clipped telegraphs.
//
// Occluder classification (level_design collision contract: every prop
// declares walkable/blocking/occluder, and what looks blocking must
// behave blocking): solid masses occlude - wall, column, shrine,
// crystal, gate, boss, rubble, and the HD solid props house, tree,
// wagon, well, stall (level audit 2026-12-26: these were missing, so
// enemies saw/struck through Briarford houses and ancient trees).
// Thin/soft dressing does not: a banner/signpost is a 0.3u pole the
// player can plainly see and strike past, bush is soft, pools and
// markers are flat/non-blocking. Rubble is included on purpose: at
// 0.9u it sits below the eye line (sight passes over) but above the
// strike line (strikes stop) - low cover, decided by height in
// Core.LineOfSightWorld, not by a special case here.
//
// ASSUMPTION heights (tuning; change here only): eye 1.1u and strike
// 0.75u above the ground band, against Elyra's 1.5u body. Ground
// height is band * HeightBandLift, the same lift the renderer uses,
// so a terrace edge occludes exactly as tall as it looks.
using System;
using Eclipsia.Core;
using Eclipsia.Core.Combat;
using Eclipsia.Data;

namespace Eclipsia.Gameplay
{
    public static class LevelLineOfSight
    {
        public const float EyeHeightAboveGround = 1.1f;
        public const float StrikeHeightAboveGround = 0.75f;

        /// <summary>True for prop kinds that are solid occluding masses.</summary>
        public static bool IsOccluderKind(string kind)
        {
            switch (kind)
            {
                case "wall":
                case "column":
                case "shrine":
                case "crystal":
                case "gate":
                case "boss":
                case "rubble":
                case "house":
                case "tree":
                case "wagon":
                case "well":
                case "stall":
                    return true;
                default:
                    return false; // banner pole, pool, marker, unknown dressing
            }
        }

        /// <summary>
        /// Build the occluder set from authored level data. Only
        /// blocking props of occluding kinds enter; ids match the
        /// CollisionWorld blockers so gates toggle both together.
        /// </summary>
        public static LineOfSightWorld Build(LevelDef level)
        {
            if (level == null) throw new ArgumentNullException("level");
            var world = new LineOfSightWorld();
            for (int i = 0; i < level.Props.Count; i++)
            {
                PropDef prop = level.Props[i];
                if (!prop.Blocking || !IsOccluderKind(prop.Kind)) continue;
                float baseHeight = prop.Band * ElyraMetrics.HeightBandLift;
                world.Add(new Occluder(prop.Id, prop.Footprint,
                    baseHeight, baseHeight + prop.HeightUnits));
            }
            return world;
        }

        /// <summary>Ground height in world units at a foot position.</summary>
        public static float GroundHeightAt(HeightField heightField, Vec2 position)
        {
            float band = heightField != null ? heightField.HeightAt(position) : 0f;
            return band * ElyraMetrics.HeightBandLift;
        }

        /// <summary>Can the actor at <paramref name="from"/> see Elyra at
        /// <paramref name="to"/>? Eye-to-eye line; range/aggro stay with
        /// the brain's profile, sanctuary no-aggro stays with perception.</summary>
        public static LineOfSightResult Sight(LineOfSightWorld world,
            HeightField heightField, Vec2 from, Vec2 to)
        {
            return world.Query(from,
                GroundHeightAt(heightField, from) + EyeHeightAboveGround,
                to,
                GroundHeightAt(heightField, to) + EyeHeightAboveGround);
        }

        /// <summary>Strike line from a telegraph origin to Elyra. Lower
        /// than the eye line, so low cover stops strikes it lets sight
        /// pass over.</summary>
        public static LineOfSightResult StrikeLine(LineOfSightWorld world,
            HeightField heightField, Vec2 origin, Vec2 target)
        {
            return world.Query(origin,
                GroundHeightAt(heightField, origin) + StrikeHeightAboveGround,
                target,
                GroundHeightAt(heightField, target) + StrikeHeightAboveGround);
        }

        /// <summary>
        /// Resolve one enemy/boss strike against cover. The wall only
        /// consumes the strike when the volume actually overlaps Elyra:
        /// a strike that whiffs wide behind a wall is a plain NoOverlap,
        /// never a WallStopped - the outcome log stays truthful and the
        /// strike-once contract (dash pass-through included) is the
        /// Strike's own. Blocked + overlapping = WallStopped, no damage,
        /// however the dash state reads: cover already answered it.
        /// </summary>
        public static StrikeOutcome ResolveWallClippedStrike(Strike strike,
            bool overlapsTarget, bool targetInvulnerable, bool strikeLineClear)
        {
            if (strike == null) throw new ArgumentNullException("strike");
            return strike.TryConsume(overlapsTarget, targetInvulnerable,
                overlapsTarget && !strikeLineClear);
        }
    }
}
