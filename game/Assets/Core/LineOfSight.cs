// Line of sight + wall-clipped strikes (ticket A: save wiring + LOS).
//
// Pure ground-plane geometry, no UnityEngine (Core is
// noEngineReferences) so every fairness rule below is headless-tested.
//
// Model: an occluder is a ground footprint with a base height and a top
// height, both in world units (height band * ElyraMetrics.HeightBandLift
// + authored prop height; the conversion lives in Gameplay's
// LevelLineOfSight). A sight/strike line runs from an origin point at a
// given height to a target point at a given height; it is blocked only
// when it passes through the occluder's footprint interior while below
// its top (and above its base). Consequences, all deliberate fairness
// rules (level_design: what looks blocking must behave blocking, and
// the telegraph read must stay true):
//   - grazing a corner/edge exactly does NOT block (a visible sliver
//     is a real sliver; tangent contact has zero interior length);
//   - low cover (rubble) can block a strike line while the taller eye
//     line passes over it - heights, not kind flags, decide;
//   - an occluder containing the origin or the target point never
//     blocks that line (the boss strikes from inside its own prop
//     footprint; an enemy shoved into a column must not gain a
//     permanently unblockable - or permanently blocked - attack);
//   - disabled occluders (the resonance gate once opened) are inert,
//     mirroring Blocker.Enabled in CollisionWorld.
//
// ClipFraction is the nearest blocking entry point as a fraction of
// the origin->target segment, so presentation can shorten a telegraph
// to the wall that will stop the strike (TelegraphRules.WallStopped:
// "telegraph/VFX must shorten to match").
using System;
using System.Collections.Generic;

namespace Eclipsia.Core
{
    /// <summary>One sight/strike occluder: footprint + vertical span.</summary>
    public sealed class Occluder
    {
        public string Id;
        public Rect2 Footprint;
        /// <summary>Bottom of the occluding volume, world units.</summary>
        public float BaseHeight;
        /// <summary>Top of the occluding volume, world units.</summary>
        public float TopHeight;
        public bool Enabled = true;

        public Occluder(string id, Rect2 footprint, float baseHeight, float topHeight)
        {
            Id = id;
            Footprint = footprint;
            BaseHeight = baseHeight;
            TopHeight = topHeight;
        }
    }

    /// <summary>Result of one LOS query. Fraction is 1 when clear.</summary>
    public struct LineOfSightResult
    {
        public bool Blocked;
        /// <summary>Nearest blocking entry, 0..1 along origin->target; 1 if clear.</summary>
        public float ClipFraction;
        /// <summary>Id of the nearest blocking occluder; null if clear.</summary>
        public string BlockerId;

        public bool Clear { get { return !Blocked; } }
    }

    public sealed class LineOfSightWorld
    {
        // Interior length below this is a graze, not a block. ~0.1 mm at
        // world scale; only exact tangents/edge rides fall under it.
        private const float GrazeEpsilon = 1e-4f;
        private const float HeightEpsilon = 1e-4f;

        private readonly List<Occluder> _occluders = new List<Occluder>();
        private readonly Dictionary<string, Occluder> _byId =
            new Dictionary<string, Occluder>();
        // Spatial-hash broadphase: the occluder set stays global
        // across streaming seams, but a sight/strike query only
        // narrowphases footprints overlapping the segment AABB
        // instead of scanning every occluder per enemy per tick.
        // Exact fairness rules below are unchanged (graze, heights,
        // endpoint-inside exemption, Enabled); nearest-hit ties
        // break on insertion index so bucket order can never change
        // which blocker is reported. Not thread-safe (main thread).
        private readonly RectBroadphase _broadphase = new RectBroadphase();
        private readonly List<int> _candidates = new List<int>();
        public IReadOnlyList<Occluder> Occluders { get { return _occluders; } }
        /// <summary>Diagnostics: candidates narrowphased by the last
        /// query vs Occluders.Count (pruning evidence).</summary>
        public int LastQueryCandidateCount
        {
            get { return _broadphase.LastQueryCandidateCount; }
        }

        public void Add(Occluder occluder)
        {
            if (occluder == null) throw new ArgumentNullException("occluder");
            _broadphase.Add(occluder.Footprint); // index == _occluders index
            _occluders.Add(occluder);
            if (occluder.Id != null && !_byId.ContainsKey(occluder.Id))
                _byId[occluder.Id] = occluder;
        }

        public void Clear()
        {
            _occluders.Clear();
            _byId.Clear();
            _broadphase.Clear();
            _candidates.Clear();
        }

        public Occluder Find(string id)
        {
            Occluder occluder;
            return id != null && _byId.TryGetValue(id, out occluder)
                ? occluder : null;
        }

        /// <summary>Gate opened/closed: keep in sync with the matching
        /// CollisionWorld Blocker.Enabled. False if the id is unknown.</summary>
        public bool SetEnabled(string id, bool enabled)
        {
            Occluder occluder = Find(id);
            if (occluder == null) return false;
            occluder.Enabled = enabled;
            return true;
        }

        /// <summary>
        /// Cast origin->target with linearly interpolated height.
        /// No allocations; safe to call per enemy per 60 Hz tick.
        /// </summary>
        public LineOfSightResult Query(Vec2 origin, float originHeight,
                                       Vec2 target, float targetHeight)
        {
            var result = new LineOfSightResult
            {
                Blocked = false,
                ClipFraction = 1f,
                BlockerId = null,
            };
            Vec2 delta = target - origin;
            if (delta.LengthSquared < 1e-12f) return result; // same point

            // Broadphase over the segment AABB: any footprint the
            // segment can enter (or that contains an endpoint, for
            // the exemption below) overlaps this rect.
            var segmentBounds = new Rect2(
                Math.Min(origin.X, target.X), Math.Min(origin.Y, target.Y),
                Math.Abs(delta.X), Math.Abs(delta.Y));
            _broadphase.Query(segmentBounds, _candidates);
            int bestIndex = -1;
            for (int i = 0; i < _candidates.Count; i++)
            {
                int index = _candidates[i];
                Occluder occluder = _occluders[index];
                if (!occluder.Enabled) continue;
                // Endpoint-inside exemption (see header): the volume an
                // actor stands in never blocks its own line either way.
                if (occluder.Footprint.Contains(origin)
                    || occluder.Footprint.Contains(target))
                    continue;

                float tEnter, tExit;
                if (!SegmentRectInterval(origin, delta, occluder.Footprint,
                        out tEnter, out tExit))
                    continue;
                if (tExit - tEnter <= GrazeEpsilon) continue; // tangent/edge ride

                float heightEnter = originHeight + (targetHeight - originHeight) * tEnter;
                float heightExit = originHeight + (targetHeight - originHeight) * tExit;
                float lineMin = Math.Min(heightEnter, heightExit);
                float lineMax = Math.Max(heightEnter, heightExit);
                // Blocked only while the line is inside the vertical span:
                // over the top is clear, under the base (looking beneath a
                // raised volume) is clear too.
                if (lineMin >= occluder.TopHeight - HeightEpsilon) continue;
                if (lineMax <= occluder.BaseHeight + HeightEpsilon) continue;

                if (!result.Blocked || tEnter < result.ClipFraction
                    || (tEnter == result.ClipFraction && index < bestIndex))
                {
                    result.Blocked = true;
                    result.ClipFraction = tEnter;
                    result.BlockerId = occluder.Id;
                    bestIndex = index;
                }
            }
            return result;
        }

        public bool HasLineOfSight(Vec2 origin, float originHeight,
                                   Vec2 target, float targetHeight)
        {
            return Query(origin, originHeight, target, targetHeight).Clear;
        }

        /// <summary>
        /// Slab clip of the segment against an AABB. On success the
        /// [tEnter, tExit] interval (clamped to [0,1]) is the part of
        /// the segment inside the rect; a tangent yields tEnter == tExit.
        /// </summary>
        private static bool SegmentRectInterval(Vec2 origin, Vec2 delta, Rect2 rect,
                                                out float tEnter, out float tExit)
        {
            tEnter = 0f;
            tExit = 1f;
            return ClipAxis(origin.X, delta.X, rect.X, rect.MaxX, ref tEnter, ref tExit)
                && ClipAxis(origin.Y, delta.Y, rect.Y, rect.MaxY, ref tEnter, ref tExit);
        }

        private static bool ClipAxis(float start, float direction, float min, float max,
                                     ref float tEnter, ref float tExit)
        {
            if (Math.Abs(direction) < 1e-9f)
                return start > min && start < max; // parallel: inside slab or never
            float t1 = (min - start) / direction;
            float t2 = (max - start) / direction;
            if (t1 > t2) { float swap = t1; t1 = t2; t2 = swap; }
            if (t1 > tEnter) tEnter = t1;
            if (t2 < tExit) tExit = t2;
            return tEnter <= tExit;
        }
    }
}
