// Spatial-hash broadphase for the global ground-plane rule sets
// (collision blockers, LOS occluders, height terraces/stairs).
//
// Why: those sets stay global/persistent across streaming seams
// (correctness: no collision/LOS hole at a cell border), but the
// West map already carries ~275 blockers / ~127 occluders and every
// region would grow a per-tick linear scan. This index keeps the
// exact same narrowphase rules and only prunes candidates whose
// footprint cannot touch the query rect/point.
//
// Contract:
//  - Add() returns the insertion index; the caller keeps its items
//    in a parallel list in the same order. Indices are stable until
//    Clear().
//  - Query() fills a caller-owned, reused list (no allocation in
//    steady state) with deduped candidate indices. Candidates are a
//    superset of true hits: the caller still runs its exact test,
//    including Enabled/band/height checks, so toggling a gate never
//    needs a re-index.
//  - Candidate order is bucket order, NOT insertion order. Callers
//    whose result depends on order (LOS nearest-hit ties, first
//    stair) must tie-break on the insertion index explicitly.
//  - Very large rects (spanning > MaxBucketsPerItem buckets) go to
//    an always-scanned large list instead of exploding bucket
//    memory; there are only ever a handful (region-edge walls,
//    big terraces).
//  - Not thread-safe: main-thread sim/presentation queries only,
//    same as the worlds that own it.
using System;
using System.Collections.Generic;

namespace Eclipsia.Core
{
    public sealed class RectBroadphase
    {
        /// <summary>Bucket edge in ground units. 8 u: a foot-box /
        /// short sight query touches 1-4 buckets; a 32 u streaming
        /// cell is 4x4 buckets. Smaller buckets prune more but cost
        /// more inserts for long walls; re-tune only with counts.</summary>
        public const float DefaultBucketSize = 8f;
        public const int MaxBucketsPerItem = 64;

        private readonly float _bucketSize;
        private readonly Dictionary<long, List<int>> _buckets =
            new Dictionary<long, List<int>>();
        private readonly List<int> _large = new List<int>();
        private int[] _stamps = new int[64];
        private int _queryStamp;
        private int _count;

        public RectBroadphase() : this(DefaultBucketSize) { }

        public RectBroadphase(float bucketSize)
        {
            _bucketSize = bucketSize > 0.01f ? bucketSize : DefaultBucketSize;
        }

        public int Count { get { return _count; } }
        public int LargeCount { get { return _large.Count; } }
        public int BucketCount { get { return _buckets.Count; } }
        /// <summary>Candidates returned by the most recent query.
        /// Diagnostics/evidence only (candidate-pruning proof).</summary>
        public int LastQueryCandidateCount { get; private set; }

        private int BucketOf(float v)
        {
            return (int)Math.Floor(v / _bucketSize);
        }

        private static long Key(int bx, int by)
        {
            return ((long)bx << 32) | (uint)by;
        }

        /// <summary>Index one footprint. Returns its insertion index.</summary>
        public int Add(Rect2 rect)
        {
            int index = _count++;
            if (index >= _stamps.Length)
                Array.Resize(ref _stamps, Math.Max(index + 1, _stamps.Length * 2));

            float minX = Math.Min(rect.X, rect.MaxX);
            float maxX = Math.Max(rect.X, rect.MaxX);
            float minY = Math.Min(rect.Y, rect.MaxY);
            float maxY = Math.Max(rect.Y, rect.MaxY);
            // Inclusive max bucket: a rect ending exactly on a bucket
            // boundary must still be found by a point query on that
            // edge (Rect2.Contains is inclusive).
            int bx0 = BucketOf(minX), bx1 = BucketOf(maxX);
            int by0 = BucketOf(minY), by1 = BucketOf(maxY);
            long span = (long)(bx1 - bx0 + 1) * (by1 - by0 + 1);
            if (span > MaxBucketsPerItem)
            {
                _large.Add(index);
                return index;
            }
            for (int by = by0; by <= by1; by++)
            for (int bx = bx0; bx <= bx1; bx++)
            {
                long key = Key(bx, by);
                List<int> bucket;
                if (!_buckets.TryGetValue(key, out bucket))
                {
                    bucket = new List<int>();
                    _buckets[key] = bucket;
                }
                bucket.Add(index);
            }
            return index;
        }

        public void Clear()
        {
            _buckets.Clear();
            _large.Clear();
            _count = 0;
            _queryStamp = 0;
            Array.Clear(_stamps, 0, _stamps.Length);
            LastQueryCandidateCount = 0;
        }

        private int NextStamp()
        {
            _queryStamp++;
            if (_queryStamp == int.MaxValue)
            {
                Array.Clear(_stamps, 0, _stamps.Length);
                _queryStamp = 1;
            }
            return _queryStamp;
        }

        private void AddCandidate(int index, int stamp, List<int> results)
        {
            if (_stamps[index] == stamp) return;
            _stamps[index] = stamp;
            results.Add(index);
        }

        /// <summary>All candidates whose footprint may overlap the
        /// query rect (superset of true overlaps). results is cleared
        /// first; reuse the same list every tick for 0 B steady state.</summary>
        public void Query(Rect2 rect, List<int> results)
        {
            if (results == null) throw new ArgumentNullException("results");
            results.Clear();
            int stamp = NextStamp();
            float minX = Math.Min(rect.X, rect.MaxX);
            float maxX = Math.Max(rect.X, rect.MaxX);
            float minY = Math.Min(rect.Y, rect.MaxY);
            float maxY = Math.Max(rect.Y, rect.MaxY);
            int bx0 = BucketOf(minX), bx1 = BucketOf(maxX);
            int by0 = BucketOf(minY), by1 = BucketOf(maxY);
            // A query spanning more buckets than exist (whole-map
            // sight line) is cheaper as a plain index sweep; the
            // candidate set is identical either way.
            long span = (long)(bx1 - bx0 + 1) * (by1 - by0 + 1);
            if (span > _buckets.Count + MaxBucketsPerItem)
            {
                for (int i = 0; i < _count; i++) results.Add(i);
                LastQueryCandidateCount = results.Count;
                return;
            }
            for (int by = by0; by <= by1; by++)
            for (int bx = bx0; bx <= bx1; bx++)
            {
                List<int> bucket;
                if (!_buckets.TryGetValue(Key(bx, by), out bucket)) continue;
                for (int i = 0; i < bucket.Count; i++)
                    AddCandidate(bucket[i], stamp, results);
            }
            for (int i = 0; i < _large.Count; i++)
                AddCandidate(_large[i], stamp, results);
            LastQueryCandidateCount = results.Count;
        }

        /// <summary>Candidates whose footprint may contain the point:
        /// the point's one bucket plus the large list.</summary>
        public void QueryPoint(Vec2 p, List<int> results)
        {
            if (results == null) throw new ArgumentNullException("results");
            results.Clear();
            int stamp = NextStamp();
            List<int> bucket;
            if (_buckets.TryGetValue(Key(BucketOf(p.X), BucketOf(p.Y)), out bucket))
                for (int i = 0; i < bucket.Count; i++)
                    AddCandidate(bucket[i], stamp, results);
            for (int i = 0; i < _large.Count; i++)
                AddCandidate(_large[i], stamp, results);
            LastQueryCandidateCount = results.Count;
        }
    }
}
