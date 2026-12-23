using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// The status of one step of a workflow. A value has the number of the same status in <see cref="NodeJobStatus"/>, so terminal values are 10 and above there too. Values are added, never renumbered.
    /// </summary>
    [Description("Node Workflow Step Status")]
    public enum NodeWorkflowStepStatus
    {
        /// <summary>
        /// Never stored.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// Not all of its inputs exist yet.
        /// </summary>
        [Description("Waiting")] Waiting = 1,

        /// <summary>
        /// Its jobs were created, or the server runs it.
        /// </summary>
        [Description("Running")] Running = 3,

        /// <summary>
        /// Finished, also with failed elements within the limit of its failure policy.
        /// </summary>
        [Description("Succeeded")] Succeeded = 10,

        /// <summary>
        /// More elements failed than its failure policy allows, or it could not be started.
        /// </summary>
        [Description("Failed")] Failed = 11,

        /// <summary>
        /// Never finished, because the workflow ended before it.
        /// </summary>
        [Description("Canceled")] Canceled = 12,
    }
}
