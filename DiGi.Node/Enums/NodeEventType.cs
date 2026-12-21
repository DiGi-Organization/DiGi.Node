using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// What happened, as recorded in <c>node.event</c> and told to a user. Values are added, never renumbered.
    /// </summary>
    [Description("Node Event Type")]
    public enum NodeEventType
    {
        /// <summary>
        /// No type.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// A machine was added to an account.
        /// </summary>
        [Description("Machine paired")] NodePaired = 1,

        /// <summary>
        /// A machine was removed.
        /// </summary>
        [Description("Machine removed")] NodeRemoved = 2,

        /// <summary>
        /// A job was created.
        /// </summary>
        [Description("Job created")] JobCreated = 3,

        /// <summary>
        /// A job started on a machine.
        /// </summary>
        [Description("Job started")] JobStarted = 4,

        /// <summary>
        /// A job waits for its machine to come back.
        /// </summary>
        [Description("Job interrupted")] JobInterrupted = 5,

        /// <summary>
        /// A job resumed on the same machine.
        /// </summary>
        [Description("Job resumed")] JobResumed = 6,

        /// <summary>
        /// A job continued on another machine.
        /// </summary>
        [Description("Job moved")] JobMoved = 7,

        /// <summary>
        /// A job was given back to the queue by its machine.
        /// </summary>
        [Description("Job handed back")] JobHandedBack = 8,

        /// <summary>
        /// A job finished.
        /// </summary>
        [Description("Job finished")] JobSucceeded = 9,

        /// <summary>
        /// A job failed.
        /// </summary>
        [Description("Job failed")] JobFailed = 10,

        /// <summary>
        /// A job was cancelled.
        /// </summary>
        [Description("Job cancelled")] JobCanceled = 11,

        /// <summary>
        /// A job ran out of time.
        /// </summary>
        [Description("Job expired")] JobExpired = 12,

        /// <summary>
        /// The result of an expired job arrived in time to be kept.
        /// </summary>
        [Description("Job finished late")] JobFinishedLate = 13,

        /// <summary>
        /// A result arrived after the job had ended another way.
        /// </summary>
        [Description("Job result not used")] JobResultUnused = 14,

        /// <summary>
        /// The results and log of a job are about to be deleted.
        /// </summary>
        [Description("Job deletion upcoming")] JobDeletionUpcoming = 15,

        /// <summary>
        /// The operator changed a limit of the account.
        /// </summary>
        [Description("Limit changed")] SettingChanged = 16,

        /// <summary>
        /// Data is kept for a shorter time from a later date on.
        /// </summary>
        [Description("Retention shortened")] RetentionShortened = 17,
    }
}
