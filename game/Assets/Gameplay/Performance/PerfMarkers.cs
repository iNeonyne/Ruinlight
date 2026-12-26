// Profiling markers + FrameTimingManager evidence capture
// (open-world performance ticket). Marker names are stable IDs:
// renaming one breaks cross-build comparison, so treat them as API.
// FrameTimingManager separates CPU main/render, GPU and present-
// wait (present-wait high = vsync/thermal, not code). Absent
// timings are reported unproven, never as zero. Capture runs
// perturb thermals: never double as the FPS/thermal verdict run
// (Docs/PERFORMANCE-BUDGETS.md, measurement section).
using Unity.Profiling;
using UnityEngine;

namespace Eclipsia.Gameplay.Performance
{
    public static class PerfMarkers
    {
        public static readonly ProfilerMarker SimTick =
            new ProfilerMarker("Eclipsia.SimTick");
        public static readonly ProfilerMarker EnemyLoop =
            new ProfilerMarker("Eclipsia.EnemyLoop");
        public static readonly ProfilerMarker StreamingResidency =
            new ProfilerMarker("Eclipsia.StreamingResidency");
        public static readonly ProfilerMarker CellBuildSlice =
            new ProfilerMarker("Eclipsia.CellBuildSlice");
        public static readonly ProfilerMarker HudUpdate =
            new ProfilerMarker("Eclipsia.HudUpdate");
        public static readonly ProfilerMarker PoolGetRelease =
            new ProfilerMarker("Eclipsia.PoolGetRelease");
    }

    /// <summary>
    /// Per-frame FrameTimingManager sampler. Wired in
    /// GreyboxBootstrap beside the pool host: CaptureFrame() once
    /// per rendered frame; ladder observes LastCpuMainMs on mobile,
    /// Summarise() logs on ladder steps. Read p50/p95/worst +
    /// missed-refresh + hitch census at route end for soak evidence. Not a verdict by itself: pair
    /// with gfxinfo (presenting evenly?) and Perfetto (why?) per
    /// the device-evidence table.
    /// </summary>
    public sealed class FrameTimingCapture : MonoBehaviour
    {
        private readonly FrameTiming[] _timings = new FrameTiming[1];
        public readonly FrameStats CpuMainMs = new FrameStats(7200);   // 60 s @120
        public readonly FrameStats CpuRenderMs = new FrameStats(7200);
        public readonly FrameStats GpuMs = new FrameStats(7200);
        /// <summary>False when the platform returned no timings:
        /// every number from this capture is then unproven.</summary>
        public bool HasTimings { get; private set; }
        /// <summary>Most recent CPU main-thread frame time (ms),
        /// -1 when unproven. Quality-ladder input on device: work
        /// time, not the vsync presentation interval.</summary>
        public float LastCpuMainMs { get; private set; } = -1f;

        public void CaptureFrame()
        {
            FrameTimingManager.CaptureFrameTimings();
            uint count = FrameTimingManager.GetLatestTimings(1, _timings);
            if (count == 0)
            {
                HasTimings = false;
                LastCpuMainMs = -1f;
                return;
            }
            HasTimings = true;
            LastCpuMainMs = (float)_timings[0].cpuMainThreadFrameTime;
            CpuMainMs.Record((float)_timings[0].cpuMainThreadFrameTime);
            CpuRenderMs.Record((float)_timings[0].cpuRenderThreadFrameTime);
            GpuMs.Record((float)_timings[0].gpuFrameTime);
        }

        public void Clear()
        {
            CpuMainMs.Clear();
            CpuRenderMs.Clear();
            GpuMs.Clear();
            HasTimings = false;
            LastCpuMainMs = -1f;
        }

        /// <summary>One-line route summary for the soak log. Header
        /// (package, build, device, refresh, thermal/battery, route)
        /// is the caller's job; without it traces are not comparable.</summary>
        public string Summarise(float budgetMs)
        {
            if (!HasTimings || CpuMainMs.Count == 0)
                return "frame timings unproven (no FrameTimingManager data)";
            return "cpuMain p50/p95/worst "
                + CpuMainMs.Percentile(50f).ToString("0.00") + "/"
                + CpuMainMs.Percentile(95f).ToString("0.00") + "/"
                + CpuMainMs.Worst.ToString("0.00") + " ms"
                + " cpuRender p95 " + CpuRenderMs.Percentile(95f).ToString("0.00")
                + " gpu p95 " + GpuMs.Percentile(95f).ToString("0.00")
                + " missedRefresh " + CpuMainMs.MissedRefreshCount(budgetMs)
                + "/" + CpuMainMs.Count
                + " hitches>2x " + CpuMainMs.HitchCount(budgetMs);
        }
    }
}
