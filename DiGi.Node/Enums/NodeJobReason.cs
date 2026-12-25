using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// Why a job was last interrupted, or why it ended. Values are added, never renumbered.
    /// </summary>
    [Description("Node Job Reason")]
    public enum NodeJobReason
    {
        /// <summary>
        /// No reason recorded.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The user cancelled the job.
        /// </summary>
        [Description("User")] User = 1,

        /// <summary>
        /// An owner of the machine cancelled the job.
        /// </summary>
        [Description("Node owner")] NodeOwner = 2,

        /// <summary>
        /// The creator lost access to the machine.
        /// </summary>
        [Description("Access revoked")] AccessRevoked = 3,

        /// <summary>
        /// The machine was removed.
        /// </summary>
        [Description("Node deleted")] NodeDeleted = 4,

        /// <summary>
        /// The machine went silent until its lease ended.
        /// </summary>
        [Description("Lease expired")] LeaseExpired = 5,

        /// <summary>
        /// Windows was shut down.
        /// </summary>
        [Description("Shutdown")] Shutdown = 6,

        /// <summary>
        /// The PC went to sleep.
        /// </summary>
        [Description("Sleep")] Sleep = 7,

        /// <summary>
        /// The tray application was closed.
        /// </summary>
        [Description("Node exit")] NodeExit = 8,

        /// <summary>
        /// The tray application was updated.
        /// </summary>
        [Description("Update")] Update = 9,

        /// <summary>
        /// Another machine finished the job.
        /// </summary>
        [Description("Completed elsewhere")] CompletedElsewhere = 10,

        /// <summary>
        /// The job exceeded its wall-clock limit.
        /// </summary>
        [Description("Timeout")] Timeout = 11,

        /// <summary>
        /// The worker process ended unexpectedly.
        /// </summary>
        [Description("Crash")] Crash = 12,

        /// <summary>
        /// The package failed a check, and nothing of it was loaded.
        /// </summary>
        [Description("Package rejected")] PackageRejected = 13,

        /// <summary>
        /// The tray freed memory for the user's own work.
        /// </summary>
        [Description("Low memory")] LowMemory = 14,

        /// <summary>
        /// A GPU job was interrupted because somebody uses the PC.
        /// </summary>
        [Description("User active")] UserActive = 15,

        /// <summary>
        /// The job was returned to the queue.
        /// </summary>
        [Description("Handed back")] HandedBack = 16,

        /// <summary>
        /// The user denied the request of a model.
        /// </summary>
        [Description("Approval denied")] ApprovalDenied = 17,

        /// <summary>
        /// Nobody answered the request of a model in time.
        /// </summary>
        [Description("Approval expired")] ApprovalExpired = 18,

        /// <summary>
        /// The user paused AI requests.
        /// </summary>
        [Description("Ai paused")] AiPaused = 19,

        /// <summary>
        /// The account of the creator was deleted.
        /// </summary>
        [Description("Account deleted")] AccountDeleted = 20,

        /// <summary>
        /// The package was disabled while the job was queued.
        /// </summary>
        [Description("Package disabled")] PackageDisabled = 21,

        /// <summary>
        /// The person at the machine cancelled the job.
        /// </summary>
        [Description("At machine")] AtMachine = 22,

        /// <summary>
        /// The required GPU could not be used.
        /// </summary>
        [Description("Gpu unavailable")] GpuUnavailable = 23,

        /// <summary>
        /// The outputs do not match the manifest.
        /// </summary>
        [Description("Output mismatch")] OutputMismatch = 24,

        /// <summary>
        /// The outputs exceed the limit of the manifest.
        /// </summary>
        [Description("Output limit exceeded")] OutputLimitExceeded = 25,

        /// <summary>
        /// The storage quota of the account is used up.
        /// </summary>
        [Description("Quota exceeded")] QuotaExceeded = 26,

        /// <summary>
        /// The operator stopped the job.
        /// </summary>
        [Description("Stopped by operator")] StoppedByOperator = 27,

        /// <summary>
        /// The battery fell to the limit set in the tray.
        /// </summary>
        [Description("On battery")] OnBattery = 28,

        /// <summary>
        /// The job waited too long for a machine.
        /// </summary>
        [Description("Never started")] NeverStarted = 29,

        /// <summary>
        /// The job needed more than its own memory limit.
        /// </summary>
        [Description("Memory limit")] MemoryLimit = 30,

        /// <summary>
        /// The step of the workflow would make more jobs than allowed.
        /// </summary>
        [Description("Fan-out limit exceeded")] FanOutLimitExceeded = 31,

        /// <summary>
        /// The workflow did not end before its deadline.
        /// </summary>
        [Description("Deadline exceeded")] DeadlineExceeded = 32,

        /// <summary>
        /// More elements of a step failed than the workflow allows.
        /// </summary>
        [Description("Step failed")] StepFailed = 33,

        /// <summary>
        /// The collection a step runs over was empty.
        /// </summary>
        [Description("Empty collection")] EmptyCollection = 34,

        /// <summary>
        /// The file of an artifact is gone from the server.
        /// </summary>
        [Description("Artifact missing")] ArtifactMissing = 35,

        /// <summary>
        /// A step of the server cannot run with the parameters it was given.
        /// </summary>
        [Description("Parameters refused")] ParametersRefused = 36,

        /// <summary>
        /// The server solved a sample of the results again and got other values, so none of them was stored (D38).
        /// </summary>
        [Description("Result mismatch")] ResultMismatch = 37,
    }
}
