using DiGi.Node.WebAPI.Classes;
using System;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether the timer of the sweeps has not finished a pass for <see cref="DiGi.Node.Constants.Duration.SweepStall"/> (17 §3.6).
        /// </summary>
        /// <param name="nodeSweepState">The times of the passes, or null.</param>
        /// <param name="now">The time now.</param>
        /// <returns>True when the timer stands.</returns>
        public static bool IsNodeSweepStalled(this NodeSweepState? nodeSweepState, DateTimeOffset now)
        {
            return nodeSweepState is not null && now - (nodeSweepState.LastCompletedAt ?? nodeSweepState.StartedAt) > DiGi.Node.Constants.Duration.SweepStall;
        }
    }
}
