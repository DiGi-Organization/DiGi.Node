using DiGi.Node.Classes;
using System;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The job a job token or a delivery token acts for at the artifact routes.
    /// </summary>
    public class NodeArtifactJob
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactJob"/> class.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="userId">The account that created it and that its outputs belong to.</param>
        /// <param name="claimId">The claim the token belongs to.</param>
        /// <param name="workflowId">The workflow of the job, or null.</param>
        /// <param name="packageManifest">The manifest of its package, with the declared outputs.</param>
        public NodeArtifactJob(Guid jobId, int userId, Guid claimId, Guid? workflowId, PackageManifest? packageManifest)
        {
            JobId = jobId;
            UserId = userId;
            ClaimId = claimId;
            WorkflowId = workflowId;
            PackageManifest = packageManifest;
        }

        /// <summary>
        /// Gets the job.
        /// </summary>
        public Guid JobId { get; }

        /// <summary>
        /// Gets the account that created it and that its outputs belong to.
        /// </summary>
        public int UserId { get; }

        /// <summary>
        /// Gets the claim the token belongs to.
        /// </summary>
        public Guid ClaimId { get; }

        /// <summary>
        /// Gets the workflow of the job, or null.
        /// </summary>
        public Guid? WorkflowId { get; }

        /// <summary>
        /// Gets the manifest of its package, with the declared outputs.
        /// </summary>
        public PackageManifest? PackageManifest { get; }
    }
}
