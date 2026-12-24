using DiGi.Node.Classes;
using System.Collections.Generic;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// One machine with what the operator list is made of: the machine, its owners, the jobs it holds and the evidence of its dispute mark (04, operator routes, D92).
    /// </summary>
    public class NodeAdminMachineResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminMachineResult"/> class.
        /// </summary>
        /// <param name="node">The machine as the server holds it.</param>
        /// <param name="owners">The accounts that own the machine.</param>
        /// <param name="nodeJobs">The jobs the machine holds, interrupted ones included, without their input, result and messages.</param>
        /// <param name="disputedJobId">The job whose result was disputed, or null.</param>
        /// <param name="disputeEvidenceJson">The evidence of the dispute as JSON, or null.</param>
        public NodeAdminMachineResult(DiGi.Node.Classes.Node node, List<NodeUser>? owners, List<NodeJob>? nodeJobs, System.Guid? disputedJobId, string? disputeEvidenceJson)
        {
            Node = node;
            Owners = owners ?? [];
            NodeJobs = nodeJobs ?? [];
            DisputedJobId = disputedJobId;
            DisputeEvidenceJson = disputeEvidenceJson;
        }

        /// <summary>
        /// Gets the machine as the server holds it.
        /// </summary>
        public DiGi.Node.Classes.Node Node { get; }

        /// <summary>
        /// Gets the accounts that own the machine.
        /// </summary>
        public List<NodeUser> Owners { get; }

        /// <summary>
        /// Gets the jobs the machine holds, interrupted ones included.
        /// </summary>
        public List<NodeJob> NodeJobs { get; }

        /// <summary>
        /// Gets the job whose result was disputed, or null.
        /// </summary>
        public System.Guid? DisputedJobId { get; }

        /// <summary>
        /// Gets the evidence of the dispute as JSON, or null.
        /// </summary>
        public string? DisputeEvidenceJson { get; }
    }
}
