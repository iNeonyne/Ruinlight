using System.Collections.Generic;

namespace Eclipsia.Core.Streaming
{
    /// <summary>
    /// Tunables for cell residency, sized from measured Elyra metrics
    /// (ElyraMetrics), not eyeballed. Defaults are a starting point for the
    /// greybox streaming proof; every number that depends on the POCO
    /// (load latency, activation cost) must be re-measured on device
    /// before it is trusted (level_design: residency trace on POCO).
    /// </summary>
    public sealed class StreamingConfig
    {
        /// <summary>Cell edge in world units. At RunSpeed 5.2 u/s a crossing
        /// takes ~6.2 s, clearly longer than the assumed load+activate
        /// latency, with margin. Authored layout ignores these borders.</summary>
        public float CellSize = 32f;

        /// <summary>Desired ring around the current cell (Chebyshev).
        /// 1 = 3x3 = 9 cells, covering the camera view (half-width ~13 u
        /// at landscape aspect) plus lookahead from any point in the cell.</summary>
        public int LoadRadius = 1;

        /// <summary>Eviction ring. MUST exceed LoadRadius: the gap is the
        /// hysteresis band that stops border pacing from thrashing
        /// load/unload. Cells inside it stay resident (inactive) when they
        /// leave the desired set.</summary>
        public int UnloadRadius = 2;

        /// <summary>Predictive horizon: cells the player will enter within
        /// this many seconds at current velocity are desired now.</summary>
        public float PredictSeconds = 2.0f;

        /// <summary>Velocity cap for prediction. A dash peaks at
        /// 2.6/0.16 = 16.25 u/s for 0.16 s; predicting 2 s at peak would
        /// request cells ~32 u away that the player will not reach.
        /// RunSpeed * 1.6 approximates run + averaged dash bursts.</summary>
        public float MaxPredictSpeed = ElyraMetrics.RunSpeed * 1.6f;

        /// <summary>A cell may not be evicted until it has been resident
        /// this long, even if the player sprints away and back.</summary>
        public float MinResidencySeconds = 5.0f;

        /// <summary>Bounded activation queue: at most this many cells flip
        /// to Active per sim tick, so instantiation spreads over frames
        /// instead of one synchronous spike. Raise only with POCO frame
        /// data; the current cell always activates first.</summary>
        public int ActivationBudgetPerTick = 2;

        /// <summary>Authored content overlap across each cell border, so
        /// ground/props/occluders exist on both sides of a seam before it
        /// is crossed. Must cover camera half-view + lookahead. Shared
        /// border props keep one owner cell and stable IDs (authoring
        /// rule; the overlap is content, not duplicate residency).</summary>
        public float OverlapMargin = 14.5f;

        /// <summary>Assumed worst load+activate latency on the POCO, used
        /// only by Validate() to check the cell is big enough. Replace
        /// with the measured number from the residency trace.</summary>
        public float AssumedLoadLatencySeconds = 1.5f;

        /// <summary>Camera half-extents on the ground plane at target
        /// aspect, for overlap validation. Half-height is ElyraMetrics'
        /// ortho half-height; half-width assumes ~19.5:9 landscape.
        /// Recompute if the camera or aspect policy changes.</summary>
        public float CameraHalfWidth = ElyraMetrics.CameraOrthoHalfHeight * 2.17f;
        public float CameraHalfHeight = ElyraMetrics.CameraOrthoHalfHeight;

        /// <summary>Invariant checks. Empty = valid. Run at startup and in
        /// self-tests; a config that fails here will pop in or thrash.</summary>
        public List<string> Validate()
        {
            var errors = new List<string>();
            if (CellSize <= 0f) errors.Add("CellSize must be positive");
            if (LoadRadius < 0) errors.Add("LoadRadius must be >= 0");
            if (UnloadRadius <= LoadRadius)
                errors.Add("UnloadRadius must exceed LoadRadius (hysteresis band)");
            if (PredictSeconds <= 0f) errors.Add("PredictSeconds must be positive");
            if (MaxPredictSpeed < ElyraMetrics.RunSpeed)
                errors.Add("MaxPredictSpeed below RunSpeed: prediction cannot keep up with running");
            if (MinResidencySeconds < 0f) errors.Add("MinResidencySeconds must be >= 0");
            if (ActivationBudgetPerTick < 1)
                errors.Add("ActivationBudgetPerTick must be >= 1 or nothing ever activates");
            if (LoadRadius * CellSize < CameraHalfWidth + ElyraMetrics.CameraLookahead)
                errors.Add("Load ring does not cover camera half-width + lookahead from a cell edge: visible cells would be undesired");
            if (OverlapMargin < CameraHalfWidth + ElyraMetrics.CameraLookahead)
                errors.Add("OverlapMargin must cover camera half-width + lookahead, or seams show missing ground");
            if (OverlapMargin >= CellSize)
                errors.Add("OverlapMargin must stay below CellSize, or border-prop ownership is ambiguous");
            if (CellSize > 0f && CellSize / ElyraMetrics.RunSpeed <= AssumedLoadLatencySeconds)
                errors.Add("Cell crossing at run speed is not longer than assumed load latency: cells too small");
            if (PredictSeconds * MaxPredictSpeed > CellSize * 2f)
                errors.Add("Prediction reach exceeds two cells: path sampling would request implausible cells");
            return errors;
        }
    }
}
