using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// The view a node has of itself, as it reports it in the heartbeat. Values are added, never renumbered.
    /// </summary>
    [Description("Node State")]
    public enum NodeState
    {
        /// <summary>
        /// Never reported, never sent.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The node has room for another job.
        /// </summary>
        [Description("Idle")] Idle = 1,

        /// <summary>
        /// The node claims nothing more right now; <see cref="NodeBusyReason"/> says why.
        /// </summary>
        [Description("Busy")] Busy = 2,

        /// <summary>
        /// The user paused the node in the tray.
        /// </summary>
        [Description("Paused")] Paused = 3,

        /// <summary>
        /// The node is installing an update.
        /// </summary>
        [Description("Updating")] Updating = 4,
    }
}
