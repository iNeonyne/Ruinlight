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

    public sealed class CollisionWorld
    {
        private readonly List<Blocker> _blockers = new List<Blocker>();
        public IReadOnlyList<Blocker> Blockers { get { return _blockers; } }

        public void Add(Blocker b) { _blockers.Add(b); }
        public void Clear() { _blockers.Clear(); }

        public Blocker Find(string id)
        {
            for (int i = 0; i < _blockers.Count; i++)
                if (_blockers[i].Id == id) return _blockers[i];
            return null;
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
            for (int i = 0; i < _blockers.Count; i++)
            {
                Blocker b = _blockers[i];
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
            for (int i = 0; i < _blockers.Count; i++)
            {
                Blocker b = _blockers[i];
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
    /// highest terrace under the foot centre, else band 0 ground.</summary>
    public sealed class HeightField
    {
        private readonly List<Stair> _stairs = new List<Stair>();
        private readonly List<Terrace> _terraces = new List<Terrace>();

        public void AddStair(Stair s) { _stairs.Add(s); }
        public void AddTerrace(Terrace t) { _terraces.Add(t); }
        public void Clear() { _stairs.Clear(); _terraces.Clear(); }

        public float HeightAt(Vec2 p)
        {
            for (int i = 0; i < _stairs.Count; i++)
                if (_stairs[i].Rect.Contains(p)) return _stairs[i].HeightAt(p);
            int band = 0;
            for (int i = 0; i < _terraces.Count; i++)
                if (_terraces[i].Rect.Contains(p) && _terraces[i].Band > band)
                    band = _terraces[i].Band;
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
            for (int i = 0; i < _stairs.Count; i++)
                if (_stairs[i].Rect.Contains(p)) return true;
            return false;
        }
    }
}
