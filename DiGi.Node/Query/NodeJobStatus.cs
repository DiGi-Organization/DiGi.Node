using DiGi.Node.Classes;
using System;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Derives the status of a job that counts now, as the sweep of the server will store it: a job whose lease ran out is interrupted, and one that was being cancelled is cancelled, or queued again when it was handed back.
        /// </summary>
        /// <param name="nodeJob">The job.</param>
        /// <param name="now">The current time.</param>
        /// <param name="leaseSeconds">The number of seconds a lease lasts without a renewal.</param>
        /// <param name="graceEndsAt">The end of the time after a server start in which no lease runs out, or null when there is none.</param>
        /// <returns>The status, or <see cref="Enums.NodeJobStatus.Undefined"/> when there is no job.</returns>
        public static Enums.NodeJobStatus NodeJobStatus(this NodeJob? nodeJob, DateTimeOffset now, int leaseSeconds, DateTimeOffset? graceEndsAt = null)
        {
            if (nodeJob is null)
            {
                return Enums.NodeJobStatus.Undefined;
            }

            bool hasLease = nodeJob.Status is Enums.NodeJobStatus.Claimed or Enums.NodeJobStatus.Running or Enums.NodeJobStatus.CancelRequested;
            if (!hasLease || now < graceEndsAt || nodeJob.ClaimedAt is not DateTimeOffset claimedAt || claimedAt >= now.AddSeconds(-leaseSeconds))
            {
                return nodeJob.Status;
            }

            if (nodeJob.Status != Enums.NodeJobStatus.CancelRequested)
            {
                return Enums.NodeJobStatus.Interrupted;
            }

            return nodeJob.Reason == Enums.NodeJobReason.HandedBack ? Enums.NodeJobStatus.Queued : Enums.NodeJobStatus.Canceled;
        }
    }
}
