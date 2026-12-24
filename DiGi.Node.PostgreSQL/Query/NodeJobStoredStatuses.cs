using DiGi.Node.Enums;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gives the stored statuses whose jobs can read as the one asked for. A claim whose lease ran out reads as Interrupted, and a cancel request as Canceled or Queued, before the sweep stores it, so a filter reads these and keeps only the jobs that do read so.
        /// </summary>
        /// <param name="nodeJobStatus">The status asked for, or null for any.</param>
        /// <returns>The stored status numbers, or null for any.</returns>
        public static short[]? NodeJobStoredStatuses(this NodeJobStatus? nodeJobStatus)
        {
            return nodeJobStatus switch
            {
                null => null,
                NodeJobStatus.Interrupted => [(short)NodeJobStatus.Interrupted, (short)NodeJobStatus.Claimed, (short)NodeJobStatus.Running],
                NodeJobStatus.Queued => [(short)NodeJobStatus.Queued, (short)NodeJobStatus.CancelRequested],
                NodeJobStatus.Canceled => [(short)NodeJobStatus.Canceled, (short)NodeJobStatus.CancelRequested],
                NodeJobStatus nodeJobStatus_Temp => [(short)nodeJobStatus_Temp],
            };
        }
    }
}
