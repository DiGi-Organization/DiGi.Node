using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// Where an event also goes, besides the feed, which keeps everything. A stored channel the server does not know is kept.
    /// </summary>
    [Description("Node Notification Channel")]
    public enum NodeNotificationChannel
    {
        /// <summary>
        /// No channel.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The bell of the web page.
        /// </summary>
        [Description("Bell")] Bell = 1,

        /// <summary>
        /// The tray application of a machine.
        /// </summary>
        [Description("Tray")] Tray = 2,

        /// <summary>
        /// E-mail.
        /// </summary>
        [Description("E-mail")] Email = 3,
    }
}
