using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// The level of the live processor load of a machine. Display only: it decides neither a claim nor the ranking. Values are added, never renumbered.
    /// </summary>
    [Description("Node Load Level")]
    public enum NodeLoadLevel
    {
        /// <summary>
        /// No current value.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// Below 60 %.
        /// </summary>
        [Description("Low")] Low = 1,

        /// <summary>
        /// From 60 % to below 85 %.
        /// </summary>
        [Description("Elevated")] Elevated = 2,

        /// <summary>
        /// 85 % and more.
        /// </summary>
        [Description("High")] High = 3,
    }
}
