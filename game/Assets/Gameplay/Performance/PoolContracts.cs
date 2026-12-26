// Pool reset contract (pure C#, headless-tested with a fake; the
// Unity pools in ComponentPool.cs/PooledNodes.cs enforce the same
// contract on real GameObjects).
// Skill rule: reset on release — clear status/timers/target refs/
// event subscriptions/velocity/scale/alpha — so a re-spawned item
// is indistinguishable from fresh. Proven by the spawn -> dirty ->
// release -> spawn state-equality fixture, never by eyeballing.
namespace Eclipsia.Gameplay.Performance
{
    /// <summary>Anything pooled must implement this. ResetForPool is
    /// called on RELEASE (not only on get), so idle pooled items hold
    /// no live references, timers, subscriptions or physics state.</summary>
    public interface IPoolResettable
    {
        void ResetForPool();
    }

    /// <summary>Test/diagnostic state fingerprint. Allocation is
    /// acceptable here: it runs in fixtures and debug views, never
    /// in the 60 Hz tick steady state.</summary>
    public interface IPoolStateSnapshot
    {
        string DescribePoolState();
    }

    public static class PoolContract
    {
        /// <summary>State-equality check: after release+respawn the
        /// item's fingerprint must equal a fresh item's fingerprint.
        /// Returns null when equal, else a named mismatch.</summary>
        public static string CheckStateEquality(
            IPoolStateSnapshot fresh, IPoolStateSnapshot respawned)
        {
            if (fresh == null) return "fresh snapshot is null";
            if (respawned == null) return "respawned snapshot is null";
            string a = fresh.DescribePoolState();
            string b = respawned.DescribePoolState();
            if (a == b) return null;
            return "pool state drift: fresh [" + a + "] != respawned [" + b + "]";
        }
    }
}
