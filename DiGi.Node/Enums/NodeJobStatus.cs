using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// The status of a job. Terminal values are 10 and above, so "active" is a comparison with 10. Values are added, never renumbered.
    /// </summary>
    [Description("Node Job Status")]
    public enum NodeJobStatus
    {
        /// <summary>
        /// Never stored.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// Waiting for a machine.
        /// </summary>
        [Description("Queued")] Queued = 1,

        /// <summary>
        /// A machine holds the lease; the worker has not started.
        /// </summary>
        [Description("Claimed")] Claimed = 2,

        /// <summary>
        /// The worker runs.
        /// </summary>
        [Description("Running")] Running = 3,

        /// <summary>
        /// A cancellation or a hand-back waits for the acknowledgement of the machine.
        /// </summary>
        [Description("Cancel requested")] CancelRequested = 4,

        /// <summary>
        /// The machine went silent or gave the job up; it may take it back.
        /// </summary>
        [Description("Interrupted")] Interrupted = 5,

        /// <summary>
        /// The request of an AI model waits for the answer of the user; never claimable.
        /// </summary>
        [Description("Awaiting approval")] AwaitingApproval = 6,

        /// <summary>
        /// Finished with a result.
        /// </summary>
        [Description("Succeeded")] Succeeded = 10,

        /// <summary>
        /// Finished with an error.
        /// </summary>
        [Description("Failed")] Failed = 11,

        /// <summary>
        /// Ended by a requested cancellation.
        /// </summary>
        [Description("Canceled")] Canceled = 12,

        /// <summary>
        /// No machine finished the job in time.
        /// </summary>
        [Description("Expired")] Expired = 13,
    }
}
