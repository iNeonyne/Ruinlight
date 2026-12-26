// Bounded cell-build work queue (pure C#, headless-tested).
// Streaming safeguard from level_design: spread instantiation over
// frames inside a ms/node budget, never one synchronous spike;
// stale requests (fast travel, death, direction reversal) are
// cancelled by epoch, never built late. This scheduler owns only
// the pacing arithmetic: the loader (Addressables ticket) supplies
// jobs with node estimates and executes the slices it is granted.
// It deliberately does not touch Assets/Gameplay/Streaming/* or
// CellPartition.cs; the integrator wires it between the manager's
// Load commands and the loader's build step.
using System.Collections.Generic;

namespace Eclipsia.Gameplay.Performance
{
    public struct CellBuildJob
    {
        public int CellX;
        public int CellY;
        public int Epoch;
        public int NodesTotal;
        public int NodesDone;
        /// <summary>Chebyshev distance to the player cell at enqueue;
        /// nearest builds first so the floor under the player wins.</summary>
        public int Priority;

        public int NodesLeft { get { return NodesTotal - NodesDone; } }
        public bool Complete { get { return NodesDone >= NodesTotal; } }
    }

    public sealed class CellBuildScheduler
    {
        private readonly List<CellBuildJob> _queue = new List<CellBuildJob>();
        private int _epoch;

        public int Epoch { get { return _epoch; } }
        public int QueuedJobs { get { return _queue.Count; } }

        public int QueuedNodes
        {
            get
            {
                int n = 0;
                for (int i = 0; i < _queue.Count; i++) n += _queue[i].NodesLeft;
                return n;
            }
        }

        /// <summary>Queue a cell build. Duplicate cell+epoch is a
        /// no-op (dedupe: one owner, never built twice). Jobs from a
        /// stale epoch are refused outright.</summary>
        public bool Enqueue(int cellX, int cellY, int epoch,
            int nodesTotal, int priority)
        {
            if (epoch != _epoch) return false;
            if (nodesTotal <= 0) return false;
            for (int i = 0; i < _queue.Count; i++)
                if (_queue[i].CellX == cellX && _queue[i].CellY == cellY
                    && _queue[i].Epoch == epoch)
                    return false;
            _queue.Add(new CellBuildJob
            {
                CellX = cellX,
                CellY = cellY,
                Epoch = epoch,
                NodesTotal = nodesTotal,
                NodesDone = 0,
                Priority = priority,
            });
            return true;
        }

        /// <summary>Epoch bump (teleport/death): every queued job is
        /// stale and dropped, never built late. Returns jobs dropped.</summary>
        public int BumpEpoch()
        {
            _epoch++;
            int dropped = _queue.Count;
            _queue.Clear();
            return dropped;
        }

        /// <summary>Cancel one cell's queued build (direction reversal
        /// before it started/finished). False if not queued.</summary>
        public bool Cancel(int cellX, int cellY)
        {
            for (int i = 0; i < _queue.Count; i++)
            {
                if (_queue[i].CellX == cellX && _queue[i].CellY == cellY)
                {
                    _queue.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Grant up to nodeBudget nodes of build work this frame,
        /// nearest job first. Completed jobs are appended to
        /// completedOut (caller-owned, reused: no allocation here in
        /// steady state beyond the queue's own growth at enqueue).
        /// Returns nodes granted (<= nodeBudget, always).
        /// </summary>
        public int RunSlice(int nodeBudget, List<CellBuildJob> completedOut)
        {
            if (nodeBudget <= 0 || _queue.Count == 0) return 0;
            int granted = 0;
            while (granted < nodeBudget && _queue.Count > 0)
            {
                int best = 0;
                for (int i = 1; i < _queue.Count; i++)
                    if (_queue[i].Priority < _queue[best].Priority) best = i;
                CellBuildJob job = _queue[best];
                int take = job.NodesLeft;
                if (take > nodeBudget - granted) take = nodeBudget - granted;
                job.NodesDone += take;
                granted += take;
                if (job.Complete)
                {
                    _queue.RemoveAt(best);
                    if (completedOut != null) completedOut.Add(job);
                }
                else
                {
                    _queue[best] = job;
                }
            }
            return granted;
        }
    }
}
