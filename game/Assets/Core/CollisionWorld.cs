using System;
using System.Collections.Generic;

namespace Eclipsia.Core
{
    /// <summary>
    /// Foot-box collision contract: a prop blocks only through its ground
    /// footprint, only on its height band (tall props block every band).
    /// Movement resolves axis-separated (X then Y) so Elyra slides along
    /// walls instead of sticking. No physics engine owns gameplay collision.
    /// </summary>
    public sealed class Blocker
    {
        public string Id;
        public Rect2 Footprint;
        public int Band;
        public bool Tall;      // spans all bands (columns, stairwell sides, shrine)
        public bool Enabled = true;

        public Blocker(string id, Rect2 footprint, int band, bool tall)
        {
            Id = id; Footprint = footprint; Band = band; Tall = tall;
        }

        public bool BlocksBand(int band) { return Enabled && (Tall || Band == band); }
    }

    /// <summary>Global foot-box blockers behind a spatial-hash
    /// broadphase (RectBroadphase): the set stays global across
    /// streaming seams, but a move/is-free query only narrowphases
    /// footprints near the foot box instead of scanning every
    /// blocker in the region per tick. Exact rules unchanged;
    /// Enabled/band are still checked per candidate, so gate
    /// toggles need no re-index. Not thread-safe (main thread).</summary>
    public sealed class CollisionWorld
    {
        private readonly List<Blocker> _blockers = new List<Blocker>();
        private readonly Dictionary<string, Blocker> _byId =
            new Dictionary<string, Blocker>();
        private readonly RectBroadphase _broadphase = new RectBroadphase();
        private readonly List<int> _candidates = new List<int>();
        public IReadOnlyList<Blocker> Blockers { get { return _blockers; } }
        /// <summary>Diagnostics: candidates narrowphased by the last
        /// query vs Blockers.Count (pruning evidence, not gameplay).</summary>
        public int LastQueryCandidateCount
        {
            get { return _broadphase.LastQueryCandidateCount; }
        }

        public void Add(Blocker b)
        {
            if (b == null) throw new ArgumentNullException("b");
            _broadphase.Add(b.Footprint); // index == _blockers index
            _blockers.Add(b);
            if (b.Id != null && !_byId.ContainsKey(b.Id)) _byId[b.Id] = b;
        }

        public void Clear()
        {
            _blockers.Clear();
            _byId.Clear();
            _broadphase.Clear();
            _candidates.Clear();
        }

        public Blocker Find(string id)
        {
            Blocker b;
            return id != null && _byId.TryGetValue(id, out b) ? b : null;
        }

        private static Rect2 FootBoxAt(Vec2 footCentre)
        {
            return new Rect2(
                footCentre.X - ElyraMetrics.FootWidth * 0.5f,
                footCentre.Y - ElyraMetrics.FootDepth * 0.5f,
                ElyraMetrics.FootWidth, ElyraMetrics.FootDepth);
        }

        public bool IsFree(Vec2 footCentre, int band)
        {
            Rect2 box = FootBoxAt(footCentre);
            _broadphase.Query(box, _candidates);
            for (int i = 0; i < _candidates.Count; i++)
            {
                Blocker b = _blockers[_candidates[i]];
                if (b.BlocksBand(band) && box.Overlaps(b.Footprint)) return false;
            }
            return true;
        }

        /// <summary>Move foot centre by delta, sliding along blockers. Returns new position.
        /// Each axis is swept, not just destination-checked: a fast step
        /// (dash, knockback) cannot tunnel through a thin footprint and land
        /// free on the far side. A blocked axis is rejected whole, the other
        /// axis still slides.</summary>
        public Vec2 Move(Vec2 from, Vec2 delta, int band)
        {
            Vec2 pos = from;
            Vec2 tryX = new Vec2(pos.X + delta.X, pos.Y);
            if (AxisMoveFree(pos, tryX, band)) pos = tryX;
            Vec2 tryY = new Vec2(pos.X, pos.Y + delta.Y);
            if (AxisMoveFree(pos, tryY, band)) pos = tryY;
            return pos;
        }

        private bool AxisMoveFree(Vec2 from, Vec2 to, int band)
        {
            Rect2 startBox = FootBoxAt(from);
            Rect2 endBox = FootBoxAt(to);
            var swept = new Rect2(
                Math.Min(startBox.X, endBox.X), Math.Min(startBox.Y, endBox.Y),
                Math.Max(startBox.MaxX, endBox.MaxX) - Math.Min(startBox.X, endBox.X),
                Math.Max(startBox.MaxY, endBox.MaxY) - Math.Min(startBox.Y, endBox.Y));
            _broadphase.Query(swept, _candidates);
            for (int i = 0; i < _candidates.Count; i++)
            {
                Blocker b = _blockers[_candidates[i]];
                if (!b.BlocksBand(band)) continue;
                // Already overlapping this blocker (spawned/placed inside):
                // let the move escape instead of trapping the foot forever.
                if (startBox.Overlaps(b.Footprint)) continue;
                if (swept.Overlaps(b.Footprint)) return false;
            }
            return true;
        }
    }

    /// <summary>A stair/ramp rect: height interpolates FromBand -> ToBand along
    /// one ground axis. Standing on stairs is the only legal way to change band;
    /// terrace retaining walls block every other edge.</summary>
    public sealed class Stair
    {
        public string Id;
        public Rect2 Rect;
        public int FromBand;
        public int ToBand;
        public bool AlongX; // true: ascent runs along +x if ToBand>FromBand at MaxX end

        public Stair(string id, Rect2 rect, int fromBand, int toBand, bool alongX)
        {
            Id = id; Rect = rect; FromBand = fromBand; ToBand = toBand; AlongX = alongX;
        }

        /// <summary>Fraction 0 at the FromBand end, 1 at the ToBand end.
        /// Ascent direction is authored: From end is Min side, To end is Max side
        /// on the chosen axis (author stairs so this holds; validator checks).</summary>
        public float FractionAt(Vec2 p)
        {
            float t = AlongX
                ? (p.X - Rect.X) / Math.Max(Rect.W, 1e-6f)
                : (p.Y - Rect.Y) / Math.Max(Rect.H, 1e-6f);
            if (t < 0f) t = 0f;
            if (t > 1f) t = 1f;
            return t;
        }

        public float HeightAt(Vec2 p)
        {
            return FromBand + (ToBand - FromBand) * FractionAt(p);
        }
    }

    public sealed class Terrace
    {
        public string Id;
        public Rect2 Rect;
        public int Band;
        public Terrace(string id, Rect2 rect, int band) { Id = id; Rect = rect; Band = band; }
    }

    /// <summary>Samples Elyra's height: stairs interpolate, otherwise the
    /// highest terrace under the foot centre, else band 0 ground.
    /// Point queries go through spatial-hash broadphases (one per
    /// set) instead of scanning every stair/terrace per call —
    /// HeightAt runs per sim tick and per rendered frame. Semantics
    /// preserved exactly, including first-stair-wins on overlap
    /// (tie-break on insertion index, bucket order is not authored
    /// order). Not thread-safe (main thread).</summary>
    public sealed class HeightField
    {
        private readonly List<Stair> _stairs = new List<Stair>();
        private readonly List<Terrace> _terraces = new List<Terrace>();
        private readonly RectBroadphase _stairIndex = new RectBroadphase();
        private readonly RectBroadphase _terraceIndex = new RectBroadphase();
        private readonly List<int> _candidates = new List<int>();

        public int StairCount { get { return _stairs.Count; } }
        public int TerraceCount { get { return _terraces.Count; } }
        /// <summary>Diagnostics: candidates checked by the last
        /// HeightAt/IsOnStair point query (pruning evidence).</summary>
        public int LastQueryCandidateCount { get; private set; }

        public void AddStair(Stair s)
        {
            if (s == null) throw new ArgumentNullException("s");
            _stairIndex.Add(s.Rect);
            _stairs.Add(s);
        }

        public void AddTerrace(Terrace t)
        {
            if (t == null) throw new ArgumentNullException("t");
            _terraceIndex.Add(t.Rect);
            _terraces.Add(t);
        }

        public void Clear()
        {
            _stairs.Clear();
            _terraces.Clear();
            _stairIndex.Clear();
            _terraceIndex.Clear();
            _candidates.Clear();
        }

        public float HeightAt(Vec2 p)
        {
            _stairIndex.QueryPoint(p, _candidates);
            int checkedCount = _candidates.Count;
            int bestStair = -1;
            for (int i = 0; i < _candidates.Count; i++)
            {
                int index = _candidates[i];
                if (_stairs[index].Rect.Contains(p)
                    && (bestStair < 0 || index < bestStair))
                    bestStair = index;
            }
            if (bestStair >= 0)
            {
                LastQueryCandidateCount = checkedCount;
                return _stairs[bestStair].HeightAt(p);
            }
            _terraceIndex.QueryPoint(p, _candidates);
            LastQueryCandidateCount = checkedCount + _candidates.Count;
            int band = 0;
            for (int i = 0; i < _candidates.Count; i++)
            {
                Terrace t = _terraces[_candidates[i]];
                if (t.Rect.Contains(p) && t.Band > band) band = t.Band;
            }
            return band;
        }

        /// <summary>Discrete band used for collision: rounds on stairs, so the
        /// retaining wall of the band being left stops blocking past halfway.
        /// Stairwell side walls are authored Tall so this cannot clip through.</summary>
        public int BandAt(Vec2 p)
        {
            return (int)Math.Round(HeightAt(p));
        }

        /// <summary>True inside any authored stair rect: the only legal
        /// way to gain height. Drops off a terrace edge are legal;
        /// climbing one is not (West map clearing north gap is a
        /// one-way drop, validator-proved).</summary>
        public bool IsOnStair(Vec2 p)
        {
            _stairIndex.QueryPoint(p, _candidates);
            LastQueryCandidateCount = _candidates.Count;
            for (int i = 0; i < _candidates.Count; i++)
                if (_stairs[_candidates[i]].Rect.Contains(p)) return true;
            return false;
        }
    }
}
