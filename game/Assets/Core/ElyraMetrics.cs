namespace Eclipsia.Core
{
    /// <summary>
    /// Metrics block (level_design gate 1): every corridor, door, stair and
    /// arena in Gate 1A is sized as a multiple of these numbers. Re-measure
    /// from the real controller after any movement change; do not eyeball.
    /// Hero sprite contract: 48x72 px body in a 96x128 cell at 48 PPU
    /// (= 1.0 x 1.5 world units), pivot at foot centre.
    /// </summary>
    public static class ElyraMetrics
    {
        public const float PixelsPerUnit = 48f;
        public const float BodyWidthUnits = 1.0f;    // 48 px
        public const float BodyHeightUnits = 1.5f;   // 72 px

        // Foot box is the ONLY collision footprint (never sprite bounds).
        public const float FootWidth = 0.60f;
        public const float FootDepth = 0.36f;

        public const float WalkSpeed = 3.2f;         // units / second
        public const float RunSpeed = 5.2f;
        // ONE dash tune (mechanics plan, integrator-aligned 2026-12-26):
        // 3.6 u over 0.32 s, i-frames 0.00-0.26 s, cooldown 0.55 s from
        // dash start, 200 ms input buffer. Core.Combat.DashRules is the
        // timing authority; these mirrors exist for movement/streaming
        // code outside Combat and must never drift from it (asserted in
        // IntegratorSelfTests). The old 2.6 u / 0.16 s / 120 ms greybox
        // tune is retired everywhere.
        public const float DashDistance = 3.6f;
        public const float DashDuration = 0.32f;
        public const float DashIFrameEndSeconds = 0.26f;
        public const float DashCooldown = 0.55f;
        public const float InteractRadius = 1.4f;

        // Fixed 60 Hz combat/movement simulation, render interpolates.
        public const float SimStep = 1f / 60f;
        public const float InputBufferSeconds = 0.200f;

        // Height bands: one terrace step lifts the render position this much.
        public const float HeightBandLift = 0.85f;

        // Camera view at target aspect (landscape phone): orthographic half-height.
        public const float CameraOrthoHalfHeight = 6.0f;
        public const float CameraDeadzoneHalfWidth = 1.6f;
        public const float CameraDeadzoneHalfHeight = 1.0f;
        public const float CameraLookahead = 1.2f;

        /// <summary>Required traversal must stay at or below ~0.7x capability;
        /// ~0.95x is reserved for optional challenge (level_design).</summary>
        public const float RequiredTraversalRatio = 0.7f;
    }
}
