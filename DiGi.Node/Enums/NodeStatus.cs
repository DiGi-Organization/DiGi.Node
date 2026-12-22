using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// The status of a machine as the web shows it. Derived by <see cref="DiGi.Node.Query.NodeStatus"/>, never stored, so a dead node cannot stay "green". Values are added, never renumbered.
    /// </summary>
    [Description("Node Status")]
    public enum NodeStatus
    {
        /// <summary>
        /// No node to derive a status from.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The machine was removed from its account.
        /// </summary>
        [Description("Removed")] Removed = 1,

        /// <summary>
        /// Paired, never seen.
        /// </summary>
        [Description("Pending")] Pending = 2,

        /// <summary>
        /// The application is older than the minimum version, or its version cannot be read.
        /// </summary>
        [Description("Update required")] UpdateRequired = 3,

        /// <summary>
        /// The Windows build is below the minimum or unknown.
        /// </summary>
        [Description("Windows too old")] WindowsTooOld = 4,

        /// <summary>
        /// The machine did not report a passed sandbox check, so it gets no jobs.
        /// </summary>
        [Description("Sandbox check failed")] SandboxCheckFailed = 5,

        /// <summary>
        /// The server started a short time ago and has not heard from the machine since.
        /// </summary>
        [Description("Checking connection")] CheckingConnection = 6,

        /// <summary>
        /// Unavailable, and the machine holds an interrupted job.
        /// </summary>
        [Description("Unavailable, job waiting")] UnavailableJobWaiting = 7,

        /// <summary>
        /// The machine has been silent for longer than a heartbeat allows.
        /// </summary>
        [Description("Unavailable")] Unavailable = 8,

        /// <summary>
        /// The user paused the machine in the tray.
        /// </summary>
        [Description("Paused")] Paused = 9,

        /// <summary>
        /// The machine holds a job with a live lease, but its last request is late.
        /// </summary>
        [Description("Busy, connection delayed")] BusyConnectionDelayed = 10,

        /// <summary>
        /// The machine claims nothing more right now: it says it is busy, or it installs an update.
        /// </summary>
        [Description("Busy")] Busy = 11,

        /// <summary>
        /// The machine can take a job, also while it runs others with room left.
        /// </summary>
        [Description("Available")] Available = 12,
    }
}
