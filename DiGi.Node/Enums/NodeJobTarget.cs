using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// Which machines a job may go to. Values are added, never renumbered.
    /// </summary>
    [Description("Node Job Target")]
    public enum NodeJobTarget
    {
        /// <summary>
        /// Never stored; the server refuses it.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// One named machine.
        /// </summary>
        [Description("Node")] Node = 1,

        /// <summary>
        /// Any of the creator's own machines.
        /// </summary>
        [Description("Own nodes")] OwnNodes = 2,

        /// <summary>
        /// Own machines and those shared with the creator.
        /// </summary>
        [Description("Any accessible node")] AnyAccessibleNode = 3,
    }
}
