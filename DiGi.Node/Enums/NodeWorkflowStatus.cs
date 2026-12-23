using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// The status of a workflow. A value has the number of the same status in <see cref="NodeJobStatus"/>, so terminal values are 10 and above there too. Values are added, never renumbered.
    /// </summary>
    [Description("Node Workflow Status")]
    public enum NodeWorkflowStatus
    {
        /// <summary>
        /// Never stored.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// Its steps are being worked on, also while its jobs wait for a machine.
        /// </summary>
        [Description("Running")] Running = 3,

        /// <summary>
        /// The request of an AI model waits for the answer of the user; no step has started and no job exists.
        /// </summary>
        [Description("Awaiting approval")] AwaitingApproval = 6,

        /// <summary>
        /// Finished, also with failed elements within the limit of its failure policy.
        /// </summary>
        [Description("Succeeded")] Succeeded = 10,

        /// <summary>
        /// Ended by a failed step, a limit or its deadline.
        /// </summary>
        [Description("Failed")] Failed = 11,

        /// <summary>
        /// Ended by a requested cancellation.
        /// </summary>
        [Description("Canceled")] Canceled = 12,
    }
}
