using DiGi.Node.Enums;
using System;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// A finished job of a map, as the map route answers it.
    /// </summary>
    public class NodeMapJob
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMapJob"/> class.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="nodeJobStatus">Its terminal status.</param>
        /// <param name="nodeJobMap">What is needed to read its map file or its inputs.</param>
        public NodeMapJob(Guid jobId, NodeJobStatus nodeJobStatus, NodeJobMap nodeJobMap)
        {
            JobId = jobId;
            Status = nodeJobStatus;
            NodeJobMap = nodeJobMap;
        }

        /// <summary>
        /// Gets the job.
        /// </summary>
        public Guid JobId { get; }

        /// <summary>
        /// Gets its terminal status.
        /// </summary>
        public NodeJobStatus Status { get; }

        /// <summary>
        /// Gets what is needed to read its map file or its inputs.
        /// </summary>
        public NodeJobMap NodeJobMap { get; }
    }
}
