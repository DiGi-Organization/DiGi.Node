using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// The role of an account on a machine. Values are added, never renumbered.
    /// </summary>
    [Description("Node Access Role")]
    public enum NodeAccessRole
    {
        /// <summary>
        /// No role; grants nothing.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// One of the equal owners of the machine.
        /// </summary>
        [Description("Owner")] Owner = 1,

        /// <summary>
        /// An invited account that may run its own jobs on the machine.
        /// </summary>
        [Description("Member")] Member = 2,
    }
}
