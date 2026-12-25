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

        /// <summary>
        /// A new machine took the place of an old one, with its name, history and grants.
        /// </summary>
        [Description("Machine replaced")] NodeReplaced = 18,

        /// <summary>
        /// A pairing was approved for the account from a country not seen before.
        /// </summary>
        [Description("Pairing from a new country")] PairingFromNewCountry = 19,

        /// <summary>
        /// A machine was renamed in its tray.
        /// </summary>
        [Description("Machine renamed")] NodeRenamed = 20,

        /// <summary>
        /// A machine went offline while it held a job.
        /// </summary>
        [Description("Machine offline with a job")] NodeOfflineWithJob = 21,

        /// <summary>
        /// A machine has been offline for more than a day.
        /// </summary>
        [Description("Machine offline")] NodeOffline = 22,

        /// <summary>
        /// A machine came back after more than a day offline.
        /// </summary>
        [Description("Machine back online")] NodeReturned = 23,

        /// <summary>
        /// A machine has been unused and will be disconnected in seven days.
        /// </summary>
        [Description("Machine about to be disconnected")] NodeUnusedSoon = 24,

        /// <summary>
        /// A machine was disconnected because it was unused.
        /// </summary>
        [Description("Machine disconnected as unused")] NodeUnused = 25,

        /// <summary>
        /// The key of a machine moved from the TPM to software storage at a rotation.
        /// </summary>
        [Description("Machine key moved to software")] NodeKeyDowngraded = 26,

        /// <summary>
        /// Sessions of a machine failed repeatedly on a wrong signature.
        /// </summary>
        [Description("Repeated session failures")] NodeSessionFailures = 27,

        /// <summary>
        /// The key of a machine was renewed.
        /// </summary>
        [Description("Machine key renewed")] NodeKeyRenewed = 28,

        /// <summary>
        /// An update is available for a machine.
        /// </summary>
        [Description("Update available")] NodeUpdateAvailable = 29,

        /// <summary>
        /// A machine must be updated before it takes jobs.
        /// </summary>
        [Description("Update required")] NodeUpdateRequired = 30,

        /// <summary>
        /// A machine was updated to a new version.
        /// </summary>
        [Description("Machine updated")] NodeUpdated = 31,

        /// <summary>
        /// The sandbox check failed on a machine, so it takes no jobs.
        /// </summary>
        [Description("Sandbox check failed")] NodeSandboxFailed = 32,

        /// <summary>
        /// The specification of a machine crossed a requirement of a recently used script.
        /// </summary>
        [Description("Machine specification changed")] NodeSpecificationChanged = 33,

        /// <summary>
        /// A machine could not refresh the list of trusted keys.
        /// </summary>
        [Description("Key list not refreshed")] NodeKeyListStale = 34,

        /// <summary>
        /// No machine can start a queued job.
        /// </summary>
        [Description("Job cannot start")] JobCannotStart = 35,

        /// <summary>
        /// A job has waited for a machine for six days and ends tomorrow.
        /// </summary>
        [Description("Job waiting too long")] JobWaitingLong = 36,

        /// <summary>
        /// A pairing code was locked after repeated failures.
        /// </summary>
        [Description("Pairing locked")] PairingLocked = 37,

        /// <summary>
        /// The operator disconnected every machine of the account.
        /// </summary>
        [Description("Account disconnected")] AccountDisconnected = 38,

        /// <summary>
        /// Something is wrong with the service; told to the operator only.
        /// </summary>
        [Description("Operator alarm")] OperatorAlarm = 39,

        /// <summary>
        /// A workflow was started.
        /// </summary>
        [Description("Workflow started")] WorkflowStarted = 40,

        /// <summary>
        /// A workflow finished; the elements that failed within its limit are counted.
        /// </summary>
        [Description("Workflow finished")] WorkflowSucceeded = 41,

        /// <summary>
        /// A workflow failed.
        /// </summary>
        [Description("Workflow failed")] WorkflowFailed = 42,

        /// <summary>
        /// A workflow was cancelled, not by its owner.
        /// </summary>
        [Description("Workflow cancelled")] WorkflowCanceled = 43,

        /// <summary>
        /// For ten minutes no job of a workflow has been on a machine, and no machine could start one.
        /// </summary>
        [Description("Workflow stuck")] WorkflowStuck = 44,

        /// <summary>
        /// An owner or the operator cleared the dispute mark of a machine; the actor of the event says which.
        /// </summary>
        [Description("Dispute mark cleared")] NodeDisputeCleared = 45,

        /// <summary>
        /// The server's own solve disagreed with the results of a machine, which is now marked as disputed (D38).
        /// </summary>
        [Description("Machine results disputed")] NodeResultsDisputed = 46,

        /// <summary>
        /// The results of a workflow were not written to the shared table; they are kept as its private output (D38, D102).
        /// </summary>
        [Description("Results kept private")] ResultsKeptPrivate = 47,

        /// <summary>
        /// An AI model asks to run a job or a workflow and waits for the answer (19 §5).
        /// </summary>
        [Description("Approval requested")] ApprovalRequested = 48,

        /// <summary>
        /// An access token wanted to cancel what it may not cancel without asking (19 §5).
        /// </summary>
        [Description("Cancel requested")] CancelRequested = 49,

        /// <summary>
        /// The permissions of an AI subject were loosened, or a rule that allows was added (19 §6).
        /// </summary>
        [Description("AI permissions loosened")] PermissionsLoosened = 50,

        /// <summary>
        /// A personal access token with a node scope was created (17 §3.4).
        /// </summary>
        [Description("Access token created")] AccessTokenCreated = 51,
    }
}
