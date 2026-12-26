// Scene adapter for one sanctuary (ticket B). Deliberately thin: it
// only carries authored identity/placement and answers "is Elyra in
// range"; all rules live in SanctuaryService. Greybox movement is
// custom foot-box collision (no physics triggers), so the integrator
// polls Contains() on the sim tick or keys off ElyraController's
// CurrentZoneId — no trigger colliders to author or miss.
using Eclipsia.Core;
using UnityEngine;

namespace Eclipsia.Gameplay.Sanctuary
{
    public sealed class SanctuaryZone : MonoBehaviour
    {
        [Tooltip("Stable sanctuary id (lowercase snake_case). Gate 1A: 'sanctuary'.")]
        public string SanctuaryId = SanctuaryService.Gate1ASanctuaryId;
        [Tooltip("Stable region id this sanctuary belongs to.")]
        public string RegionId = "western_battlefield";
        [Tooltip("Ground-plane respawn/arrival point (foot pivot), world units.")]
        public Vector2 RespawnGroundPoint;
        [Tooltip("Rest / fast-travel interaction radius, world units.")]
        public float Radius = 2.5f;
        [Tooltip("Off for story sanctuaries that are not travel targets yet.")]
        public bool FastTravelEnabled = true;

        public SanctuaryDef BuildDef()
        {
            return new SanctuaryDef(
                SanctuaryId,
                RegionId,
                new Vec2(RespawnGroundPoint.x, RespawnGroundPoint.y))
            {
                Radius = Radius,
                FastTravelEnabled = FastTravelEnabled,
            };
        }

        /// <summary>Ground-plane range check against Elyra's foot position.</summary>
        public bool Contains(Vec2 groundPosition)
        {
            float dx = groundPosition.X - RespawnGroundPoint.x;
            float dy = groundPosition.Y - RespawnGroundPoint.y;
            return dx * dx + dy * dy <= Radius * Radius;
        }
    }
}
