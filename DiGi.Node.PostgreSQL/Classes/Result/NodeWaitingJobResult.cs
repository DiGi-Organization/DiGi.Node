using DiGi.Node.Enums;
using System;
using System.Collections.Generic;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// A queued job that has waited long enough to be checked for a machine that can start it.
    /// </summary>
    public class NodeWaitingJobResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWaitingJobResult"/> class.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="userId">The account that created it.</param>
        /// <param name="packageId">The script it runs.</param>
        /// <param name="target">The choice of machine.</param>
        /// <param name="nodeId">The named machine, or null.</param>
        /// <param name="allowedNodeIds">The machines it may run on, or null for any.</param>
        /// <param name="waitingSince">When it last began to wait.</param>
        public NodeWaitingJobResult(Guid jobId, int userId, Guid packageId, NodeJobTarget target, Guid? nodeId, List<Guid>? allowedNodeIds, DateTimeOffset waitingSince)
        {
            JobId = jobId;
            UserId = userId;
            PackageId = packageId;
            Target = target;
            NodeId = nodeId;
            AllowedNodeIds = allowedNodeIds;
            WaitingSince = waitingSince;
        }

        /// <summary>
        /// Gets the job.
        /// </summary>
        public Guid JobId { get; }

        /// <summary>
        /// Gets the account that created the job.
        /// </summary>
        public int UserId { get; }

        /// <summary>
        /// Gets the script the job runs.
        /// </summary>
        public Guid PackageId { get; }

        /// <summary>
        /// Gets the choice of machine.
        /// </summary>
        public NodeJobTarget Target { get; }

        /// <summary>
        /// Gets the named machine, or null.
        /// </summary>
        public Guid? NodeId { get; }

        /// <summary>
        /// Gets the machines the job may run on, or null for any.
        /// </summary>
        public List<Guid>? AllowedNodeIds { get; }

        /// <summary>
        /// Gets the time the job last began to wait.
        /// </summary>
        public DateTimeOffset WaitingSince { get; }
    }
}
