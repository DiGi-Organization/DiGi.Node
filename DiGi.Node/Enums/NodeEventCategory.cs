using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// The group an event belongs to in the feed and in the notification preferences. Values are added, never renumbered.
    /// </summary>
    [Description("Node Event Category")]
    public enum NodeEventCategory
    {
        /// <summary>
        /// No category.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// Events about the safety of the account or a machine; they cannot be muted.
        /// </summary>
        [Description("Security")] Security = 1,

        /// <summary>
        /// Events that need the user to act.
        /// </summary>
        [Description("Decisions")] Decisions = 2,

        /// <summary>
        /// A job or a workflow finished, failed, expired or is stuck.
        /// </summary>
        [Description("Jobs finished or failed")] Jobs = 3,

        /// <summary>
        /// A job was interrupted, resumed or moved.
        /// </summary>
        [Description("Jobs interrupted or moved")] Interruptions = 4,

        /// <summary>
        /// A machine went offline or needs an update.
        /// </summary>
        [Description("Machines and updates")] Machines = 5,

        /// <summary>
        /// Events about shared machines.
        /// </summary>
        [Description("Sharing")] Sharing = 6,

        /// <summary>
        /// Events that only inform.
        /// </summary>
        [Description("Information")] Info = 7,

        /// <summary>
        /// Alarms of the service, for the operator only.
        /// </summary>
        [Description("Operator")] Operator = 8,
    }
}
