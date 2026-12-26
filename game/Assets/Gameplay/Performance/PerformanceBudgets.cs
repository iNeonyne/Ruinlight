// Performance budgets as code (open-world performance ticket).
// Pure C# (no UnityEngine) so every number is headless-testable in
// Tools/run_self_tests.sh phase 2. Canonical prose + measurement method:
// Docs/PERFORMANCE-BUDGETS.md. Skill source of the numbers:
// eclipsia_game_dev/performance-and-packages.md (120 FPS render +
// 60 Hz sim, POCO X6 Pro 5G). These are budgets to prove on device,
// not measured results; nothing here claims POCO FPS/thermal.
using System.Collections.Generic;

namespace Eclipsia.Gameplay.Performance
{
    public static class PerformanceBudgets
    {
        // ---- Frame (120 Hz panel divisor ladder 120 -> 60 -> 40) ----
        public const float FrameMs120 = 1000f / 120f;        // 8.33 ms
        public const float FrameMs60 = 1000f / 60f;          // 16.67 ms
        public const float FrameMs40 = 1000f / 40f;          // 25.00 ms
        /// <summary>Sustained work target: ~65% of the 8.33 ms refresh so
        /// the frame still fits after thermal clock drop. Cold/peak
        /// allowance is 6-7 ms; 8.33 ms is the hard presentation budget.</summary>
        public const float SustainedWorkMs120 = 5.4f;
        public const float ColdWorkMsMax = 7.0f;

        // Typical split of the sustained 5.4 ms on a sim-tick frame.
        // Subsystem ceilings below are NOT simultaneously additive: if
        // the tick runs at its ceiling, another slice must shrink or
        // the quality ladder steps (never sim/input/telegraphs).
        public const float SliceSimMs = 1.8f;
        public const float SliceStreamingMs = 0.5f;
        public const float SliceHudUiMs = 0.5f;
        public const float SliceRenderSubmitMs = 1.6f;
        public const float SlicePresentOtherMs = 1.0f;

        public const float SimTickMsTypical = 2.5f;   // 60 Hz tick ceiling
        public const float SimTickMsP95 = 3.5f;
        public const float MainThreadRenderUiMsTypical = 4.0f;

        // ---- Draw / renderer counts ----
        public const int DrawCallsPreferred = 100;
        public const int DrawCallsHard = 120;
        /// <summary>Active (enabled, in an active cell) renderers the
        /// camera pipeline must cull/sort per frame. Ground merge landed
        /// 2026-12-26: tiles combine into <=2 meshes per cell (one per
        /// placeholder sheet texture; grey fallback = 1), so a 3x3 ring
        /// is ~827 prop renderers + <=18 ground = well under budget
        /// (was ~10,043 with one SpriteRenderer per tile). Device
        /// cull/sort cost still unmeasured until the mobile soak.</summary>
        public const int MaxActiveRenderers = 2000;
        public const int MaxActiveProps = 220;        // greybox worst 9-cell ~213
        public const int MaxPropsPerCell = 48;        // authored worst 43 (C2,2)

        // ---- Streaming residency (32 u cells, West 128x128 = 16) ----
        public const int CellSizeUnits = 32;
        public const int GroundTilesPerCell = CellSizeUnits * CellSizeUnits; // 1024
        public const int MaxActiveCells = 9;          // LoadRadius 1 ring (3x3)
        /// <summary>Built-but-inactive hysteresis cells on top of the
        /// active ring. StreamingConfig UnloadRadius 2 permits up to
        /// 25 resident in an unbounded region; the budget caps built
        /// residency at 13 (active ring + one hysteresis row) and the
        /// loader ticket must enforce or re-justify it with POCO data.</summary>
        public const int MaxResidentBuiltCells = 13;
        /// <summary>Cell build work spread per slice. Wired:
        /// WestCellLoader grants this many weighted work units per
        /// 60 Hz Pump tick (1 unit ~= 1 renderer node created or
        /// ~8 ground-tile merge iterations; typical West cell
        /// 233-331 units, worst observed 527, so 2-5 slices/cell).
        /// Whether a slice fits CellBuildSliceMs on the POCO is
        /// unproven until the device soak.</summary>
        public const int CellBuildNodesPerFrame = 128;
        public const float CellBuildSliceMs = 0.5f;
        public const float CellLoadActivateMsTarget = 500f;
        public const float CellLoadActivateMsAssumedWorst = 1500f;
        public const float CellActivateToggleMs = 1.0f; // SetActive subtree

        // ---- Combat population (fairness caps; ladder never cuts) ----
        public const int MaxLiveEnemies = 6;          // + boss/adds per encounter card
        public const int MaxConcurrentTelegraphs = 3;
        public const int MaxDamageNumbers = 24;
        public const int MaxAfterimages = 5;
        public const int MaxAdditiveGlows = 12;
        public const float MaxTelegraphScreenCoverage = 0.25f;

        // ---- Particles (ambient/weather inside the same cap) ----
        public const int MaxLiveParticlesNormal = 300;
        public const int MaxLiveParticlesPeak = 500;  // ult/boss absolute worst
        public const int MaxParticlesPerEmitter = 100;

        // ---- Allocation ----
        /// <summary>Steady-state combat/streaming tick allocation.
        /// Spikes are bugs; capture/loading boundaries are exempt and
        /// must be labelled as such in traces.</summary>
        public const int AllocBytesPerFrameSteady = 0;
        public const int AllocBytesPerSimTickSteady = 0;

        // ---- Pool prewarm = encounter/cell budget, capped ----
        public const int PoolPrewarmTelegraphNodes = MaxConcurrentTelegraphs;
        public const int PoolPrewarmEnemyViewNodes = MaxLiveEnemies;
        public const int PoolPrewarmDamageNumbers = MaxDamageNumbers;
        public const int PoolPrewarmAfterimages = MaxAfterimages;
        /// <summary>Sprite/mesh node pools for cell visuals: one cell's
        /// prop/shadow nodes (~160 worst authored), NOT its 1024 ground
        /// tiles — ground must merge, not pool (see MaxActiveRenderers).</summary>
        public const int PoolPrewarmCellPropNodes = 160;
        public const int PoolMaxCellPropNodes = 512;
        public const int PoolMaxSpriteNodes = 1024;
        public const int PoolMaxMeshNodes = 512;

        // ---- Textures ----
        public const int MaxAtlasPagePx = 2048;
        public const int MinAtlasPaddingPx = 4;
        public const int PixelsPerUnit = 48;

        /// <summary>Merged ground renderers per 32x32 chunk/cell: one
        /// combined mesh per placeholder sheet texture present
        /// (environment + west = 2; a missing sheet falls back to one
        /// grey mesh, so 2 is also the mixed worst case). Terrace-top
        /// tiles merge into the same groups by sorting order and are
        /// counted by the caller in terraceStairNodes if a new band
        /// adds a group.</summary>
        public const int MaxGroundRenderersPerCell = 2;

        /// <summary>Estimated renderer nodes to build one cell after
        /// the ground merge: merged ground + prop renderers +
        /// terrace/stair extras. propRenderers: pool=2,
        /// placeholder-sprite prop=3 (2 fake shadows + body),
        /// grey-volume prop=5 (2 shadows + 2 faces + top).</summary>
        public static int EstimateCellNodes(int propRenderers, int terraceStairNodes)
        {
            return MaxGroundRenderersPerCell + propRenderers + terraceStairNodes;
        }

        /// <summary>Worst-case active renderers in the 3x3 ring if
        /// every cell matched the worst authored prop count. Real
        /// West ring is lower (~827 prop renderers counted).</summary>
        public static int EstimateActiveRenderersWorstCase(int propRenderersPerCell)
        {
            return MaxActiveCells
                * EstimateCellNodes(propRenderersPerCell, 0);
        }

        /// <summary>Frames a cell build spreads over at the per-frame
        /// node slice. 0 nodes = 0 frames.</summary>
        public static int CellBuildFrames(int nodes)
        {
            if (nodes <= 0) return 0;
            return (nodes + CellBuildNodesPerFrame - 1) / CellBuildNodesPerFrame;
        }

        /// <summary>Particle admission under the canonical cap.
        /// Cosmetic/ambient requests are refused first; gameplay
        /// feedback may use the peak allowance only when peakAllowed
        /// (ult/boss moment), never as the steady state.</summary>
        public static bool AdmitParticles(int liveNow, int requested,
            bool cosmetic, bool peakAllowed)
        {
            if (requested < 0 || requested > MaxParticlesPerEmitter) return false;
            int cap = (!cosmetic && peakAllowed)
                ? MaxLiveParticlesPeak : MaxLiveParticlesNormal;
            return liveNow + requested <= cap;
        }

        /// <summary>Invariant checks over the budget table itself.
        /// Empty = consistent. Run in self-tests; a budget edit that
        /// breaks the split or the fairness caps fails here first.</summary>
        public static List<string> Validate()
        {
            var errors = new List<string>();
            // Locals, not direct consts: keeps this a runtime check
            // if budgets ever become data-driven, no CS0162 noise.
            float sustained = SustainedWorkMs120, frame = FrameMs120;
            float cold = ColdWorkMsMax, tickTyp = SimTickMsTypical;
            float tickP95 = SimTickMsP95;
            int enemies = MaxLiveEnemies, telegraphs = MaxConcurrentTelegraphs;
            int particles = MaxLiveParticlesNormal;
            int particlesPeak = MaxLiveParticlesPeak;
            int perEmitter = MaxParticlesPerEmitter;
            int resident = MaxResidentBuiltCells, active = MaxActiveCells;
            int sliceNodes = CellBuildNodesPerFrame;
            float loadTarget = CellLoadActivateMsTarget;
            float loadWorst = CellLoadActivateMsAssumedWorst;
            int drawPref = DrawCallsPreferred, drawHard = DrawCallsHard;
            int prewarm = PoolPrewarmCellPropNodes;
            int poolMax = PoolMaxCellPropNodes;
            int groundTiles = GroundTilesPerCell;
            float split = SliceSimMs + SliceStreamingMs + SliceHudUiMs
                        + SliceRenderSubmitMs + SlicePresentOtherMs;
            if (split > sustained + 0.001f)
                errors.Add("frame split " + split + " ms exceeds sustained "
                           + sustained + " ms");
            if (sustained >= frame)
                errors.Add("sustained work must leave thermal headroom in 8.33 ms");
            if (cold >= frame)
                errors.Add("cold allowance must stay inside the 8.33 ms frame");
            if (tickTyp > tickP95)
                errors.Add("sim tick typical above its p95 ceiling");
            if (enemies != 6)
                errors.Add("live-enemy cap must stay 6 (fairness)");
            if (telegraphs != 3)
                errors.Add("telegraph cap must stay 3 (fairness)");
            if (particles > particlesPeak)
                errors.Add("particle normal cap above peak cap");
            if (perEmitter > particles)
                errors.Add("per-emitter particle cap above normal cap");
            if (resident < active)
                errors.Add("resident cap below active ring: hysteresis impossible");
            if (sliceNodes <= 0)
                errors.Add("cell build slice must be positive");
            if (loadTarget > loadWorst)
                errors.Add("cell load target above assumed worst latency");
            if (drawPref > drawHard)
                errors.Add("draw-call preferred above hard cap");
            if (prewarm > poolMax)
                errors.Add("cell prop prewarm above pool max");
            if (groundTiles != 1024)
                errors.Add("32 u cell must be 1024 ground tiles");
            return errors;
        }
    }
}
