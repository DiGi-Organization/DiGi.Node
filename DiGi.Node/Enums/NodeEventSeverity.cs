using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// How loudly an event is told. A higher value is louder. Values are added, never renumbered.
    /// </summary>
    [Description("Node Event Severity")]
    public enum NodeEventSeverity
    {
        /// <summary>
        /// No severity.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// Shown in the feed only.
        /// </summary>
        [Description("Info")] Info = 1,

        /// <summary>
        /// Also sent to the tray and by e-mail when chosen.
        /// </summary>
        [Description("Notice")] Notice = 2,

        /// <summary>
        /// Raises the bell and the tray.
        /// </summary>
        [Description("Warning")] Warning = 3,

        /// <summary>
        /// The user must act.
        /// </summary>
        [Description("Decision")] Decision = 4,

        /// <summary>
        /// Stays in the bell until read and cannot be muted.
        /// </summary>
        [Description("Security")] Security = 5,
    }
}
