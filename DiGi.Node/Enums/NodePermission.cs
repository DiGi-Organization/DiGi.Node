using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// The answer of the AI permissions.
    /// </summary>
    public enum NodePermission
    {
        /// <summary>
        /// No answer; it counts as Deny.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// It is not done.
        /// </summary>
        [Description("Deny")] Deny = 1,

        /// <summary>
        /// The user is asked first.
        /// </summary>
        [Description("Ask")] Ask = 2,

        /// <summary>
        /// It is done without asking.
        /// </summary>
        [Description("Allow")] Allow = 3,
    }
}
