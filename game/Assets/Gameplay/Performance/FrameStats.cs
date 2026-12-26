// Frame-time statistics for device evidence (pure C#, headless-tested).
// Reading rules (device-evidence merge): p50/p95/worst, never a single
// average FPS; count missed-refresh frames beside percentiles (a
// missed 120 Hz refresh presents at 60); hitch census = frames over
// 2x budget. Capture runs perturb thermals and are never the FPS
// verdict run. The ring buffer allocates once; percentile analysis
// allocates a sorted copy only when a capture is read out.
using System;

namespace Eclipsia.Gameplay.Performance
{
    public sealed class FrameStats
    {
        private readonly float[] _ring;
        private int _head;      // next write slot
        private int _count;     // valid samples, <= ring length

        public FrameStats(int capacity)
        {
            if (capacity < 16) capacity = 16;
            _ring = new float[capacity];
        }

        public int Count { get { return _count; } }
        public int Capacity { get { return _ring.Length; } }

        /// <summary>Record one frame's work/presentation time in ms.
        /// No allocation, safe per rendered frame.</summary>
        public void Record(float frameMs)
        {
            if (frameMs < 0f || float.IsNaN(frameMs)) return;
            _ring[_head] = frameMs;
            _head = (_head + 1) % _ring.Length;
            if (_count < _ring.Length) _count++;
        }

        public void Clear()
        {
            _head = 0;
            _count = 0;
        }

        /// <summary>Percentile (0..100) of recorded frames. Empty = -1
        /// (unproven, never reported as zero).</summary>
        public float Percentile(float p)
        {
            if (_count == 0) return -1f;
            float[] sorted = SortedCopy();
            return PercentileOf(sorted, p);
        }

        public float Worst
        {
            get
            {
                if (_count == 0) return -1f;
                float worst = 0f;
                for (int i = 0; i < _count; i++)
                    if (_ring[i] > worst) worst = _ring[i];
                return worst;
            }
        }

        /// <summary>Frames that missed the refresh budget (presented
        /// late / dropped to the next divisor step).</summary>
        public int MissedRefreshCount(float budgetMs)
        {
            int n = 0;
            for (int i = 0; i < _count; i++)
                if (_ring[i] > budgetMs) n++;
            return n;
        }

        /// <summary>Hitch census: frames over 2x budget.</summary>
        public int HitchCount(float budgetMs)
        {
            return MissedRefreshCount(budgetMs * 2f);
        }

        private float[] SortedCopy()
        {
            var copy = new float[_count];
            Array.Copy(_ring, copy, _count);
            Array.Sort(copy);
            return copy;
        }

        internal static float PercentileOf(float[] sorted, float p)
        {
            if (sorted.Length == 0) return -1f;
            if (p <= 0f) return sorted[0];
            if (p >= 100f) return sorted[sorted.Length - 1];
            // Nearest-rank: index = ceil(p/100 * n) - 1.
            int rank = (int)Math.Ceiling(p / 100.0 * sorted.Length) - 1;
            if (rank < 0) rank = 0;
            if (rank >= sorted.Length) rank = sorted.Length - 1;
            return sorted[rank];
        }
    }
}
