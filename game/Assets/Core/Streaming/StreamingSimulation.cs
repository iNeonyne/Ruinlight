using System;
using System.Collections.Generic;

namespace Eclipsia.Core.Streaming
{
    /// <summary>Outcome of one seam-walk simulation run. StallTicks and
    /// ViewGapTicks are the proof numbers: both must be zero after warmup
    /// for the seamless claim to hold at the simulated load latency.</summary>
    public struct SeamWalkReport
    {
        public int Ticks;
        public int LoadCommands;
        public int UnloadCommands;
        public int CancelCommands;
        public int MaxResident;
        public int MaxActivationsInTick;
        public int StallTicks;    // current cell not Active after warmup
        public int ViewGapTicks;  // a cell intersecting the camera view not CollisionReady+
        public int TeleportRecoveryTicks; // ticks from teleport to current cell Active
    }

    /// <summary>
    /// Headless seam-walk proof: a deterministic fake loader (fixed data
    /// and collision latency, small per-cell jitter) driven by the real
    /// StreamingManager at 60 Hz while a walker crosses cell seams east
    /// at run speed with dash bursts, diagonally north-east, back west,
    /// paces a border, then teleports (epoch bump) ten cells away.
    /// This is the greybox streaming proof from level_design, runnable
    /// without Unity; on-device POCO traces replace the assumed latency.
    /// </summary>
    public static class StreamingSimulation
    {
        public const float DataLatencySeconds = 0.40f;
        public const float CollisionLatencySeconds = 0.25f;

        private struct Pending
        {
            public float DueAt;
            public CellCoord Cell;
            public int Epoch;
            public bool IsCollision;
        }

        public static SeamWalkReport RunSeamWalk(StreamingConfig config)
        {
            var deltas = new WorldDeltaStore();
            var manager = new StreamingManager(config, deltas);
            var pending = new List<Pending>();
            var report = new SeamWalkReport();

            float dt = ElyraMetrics.SimStep;
            float now = 0f;
            var pos = new Vec2(16f, 16f); // centre of cell (0,0)
            var velocity = Vec2.Zero;
            bool warmedUp = false;
            int teleportTick = -1;
            int tick = 0;

            // Walker script: (durationSeconds, velocity). Dash bursts are
            // modelled as brief velocity spikes on the east leg.
            var legs = new List<KeyValuePair<float, Vec2>>();
            legs.Add(Leg(1.5f, Vec2.Zero));                                  // warmup: initial ring loads
            legs.Add(Leg(40f, new Vec2(ElyraMetrics.RunSpeed, 0f)));         // east ~6.5 cells
            legs.Add(Leg(25f, new Vec2(3.68f, 3.68f)));                      // diagonal NE at run speed
            legs.Add(Leg(40f, new Vec2(-ElyraMetrics.RunSpeed, 0f)));        // back west
            legs.Add(Leg(20f, Vec2.Zero));                                   // border pacing, driven below
            legs.Add(Leg(4f, Vec2.Zero));                                    // teleport recovery, driven below

            for (int legIndex = 0; legIndex < legs.Count; legIndex++)
            {
                float legTime = 0f;
                float legDuration = legs[legIndex].Key;
                Vec2 legVelocity = legs[legIndex].Value;

                if (legIndex == 4)
                {
                    // Snap to just west of a vertical seam for pacing.
                    float seamX = (float)Math.Ceiling(pos.X / config.CellSize) * config.CellSize;
                    pos = new Vec2(seamX - 1f, pos.Y);
                }
                if (legIndex == 5)
                {
                    // Fast travel: epoch bump cancels in-flight requests,
                    // destination ten cells east must become ready from
                    // scratch. Source cells evict by normal rules.
                    foreach (StreamingCommand cmd in manager.BumpEpoch())
                        if (cmd.Kind == StreamingCommandKind.CancelLoad)
                            report.CancelCommands++;
                    pos = pos + new Vec2(config.CellSize * 10f, 0f);
                    velocity = Vec2.Zero;
                    teleportTick = tick;
                    warmedUp = false; // recovery measured separately
                }

                while (legTime < legDuration)
                {
                    if (legIndex == 4)
                    {
                        // Pace across the seam: 1 u each side, run speed.
                        float seamX = (float)Math.Round(pos.X / config.CellSize) * config.CellSize;
                        float phase = legTime % 0.77f;
                        float offset = phase < 0.385f
                            ? -1f + ElyraMetrics.RunSpeed * phase
                            : 1f - ElyraMetrics.RunSpeed * (phase - 0.385f);
                        velocity = new Vec2(
                            phase < 0.385f ? ElyraMetrics.RunSpeed : -ElyraMetrics.RunSpeed, 0f);
                        pos = new Vec2(seamX + offset, pos.Y);
                    }
                    else
                    {
                        velocity = legVelocity;
                        // Dash burst every ~2 s on the east leg: peak
                        // velocity for DashDuration, then back to run.
                        if (legIndex == 1 && (legTime % 2f) < ElyraMetrics.DashDuration)
                            velocity = new Vec2(
                                ElyraMetrics.DashDistance / ElyraMetrics.DashDuration, 0f);
                        pos = pos + velocity * dt;
                    }

                    // Deliver due loader completions before the tick, as
                    // an async adapter would between frames.
                    for (int i = pending.Count - 1; i >= 0; i--)
                    {
                        if (pending[i].DueAt > now) continue;
                        Pending p = pending[i];
                        pending.RemoveAt(i);
                        if (p.IsCollision)
                        {
                            manager.MarkCollisionReady(p.Cell);
                        }
                        else if (manager.MarkDataReady(p.Cell, p.Epoch))
                        {
                            pending.Add(new Pending
                            {
                                DueAt = now + CollisionLatencySeconds,
                                Cell = p.Cell,
                                Epoch = p.Epoch,
                                IsCollision = true,
                            });
                        }
                        // Rejected (stale epoch) completions schedule
                        // nothing: cancelled work stays cancelled.
                    }

                    List<StreamingCommand> commands = manager.Tick(now, pos, velocity);
                    int activations = 0;
                    foreach (StreamingCommand cmd in commands)
                    {
                        switch (cmd.Kind)
                        {
                            case StreamingCommandKind.Load:
                                report.LoadCommands++;
                                pending.Add(new Pending
                                {
                                    DueAt = now + DataLatencySeconds + Jitter(cmd.Cell),
                                    Cell = cmd.Cell,
                                    Epoch = cmd.Epoch,
                                    IsCollision = false,
                                });
                                break;
                            case StreamingCommandKind.Unload:
                                report.UnloadCommands++;
                                break;
                            case StreamingCommandKind.Activate:
                                activations++;
                                break;
                        }
                    }
                    if (activations > report.MaxActivationsInTick)
                        report.MaxActivationsInTick = activations;
                    if (manager.ResidentCount > report.MaxResident)
                        report.MaxResident = manager.ResidentCount;

                    if (legIndex == 0 && legTime >= 1.0f) warmedUp = true;
                    if (legIndex == 5 && teleportTick >= 0 && manager.CurrentCellReady
                        && report.TeleportRecoveryTicks == 0)
                    {
                        report.TeleportRecoveryTicks = tick - teleportTick;
                        warmedUp = true;
                    }

                    if (warmedUp)
                    {
                        if (!manager.CurrentCellReady) report.StallTicks++;
                        if (HasViewGap(manager, config, pos)) report.ViewGapTicks++;
                    }

                    now += dt;
                    legTime += dt;
                    tick++;
                }
            }

            report.Ticks = tick;
            return report;
        }

        private static KeyValuePair<float, Vec2> Leg(float seconds, Vec2 velocity)
        {
            return new KeyValuePair<float, Vec2>(seconds, velocity);
        }

        /// <summary>Deterministic 0..0.1 s per-cell latency jitter, so the
        /// proof does not depend on perfectly uniform load times.</summary>
        private static float Jitter(CellCoord cell)
        {
            unchecked
            {
                int h = cell.X * 73856093 ^ cell.Y * 19349663;
                return (Math.Abs(h) % 100) / 1000f;
            }
        }

        /// <summary>Every cell intersecting the camera ground view must be
        /// at least CollisionReady: visible ground always exists and is
        /// solid. This is the no-missing-floor seam invariant.</summary>
        private static bool HasViewGap(StreamingManager manager, StreamingConfig config, Vec2 pos)
        {
            var view = new Rect2(
                pos.X - config.CameraHalfWidth, pos.Y - config.CameraHalfHeight,
                config.CameraHalfWidth * 2f, config.CameraHalfHeight * 2f);
            CellCoord min = CellCoord.FromWorld(new Vec2(view.X, view.Y), config.CellSize);
            CellCoord max = CellCoord.FromWorld(new Vec2(view.MaxX, view.MaxY), config.CellSize);
            for (int y = min.Y; y <= max.Y; y++)
                for (int x = min.X; x <= max.X; x++)
                {
                    CellState state = manager.StateOf(new CellCoord(x, y));
                    if (state != CellState.CollisionReady && state != CellState.Active)
                        return true;
                }
            return false;
        }
    }
}
