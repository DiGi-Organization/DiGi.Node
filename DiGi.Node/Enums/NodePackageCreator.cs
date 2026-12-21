using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// Who created a package. Values are added, never renumbered.
    /// </summary>
    [Description("Node Package Creator")]
    public enum NodePackageCreator
    {
        /// <summary>
        /// Not known.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The build pipeline of the operator.
        /// </summary>
        [Description("Pipeline")] Pipeline = 1,

        /// <summary>
        /// A user.
        /// </summary>
        [Description("User")] User = 2,

        /// <summary>
        /// The AI Assistant.
        /// </summary>
        [Description("AI Assistant")] Assistant = 3,
    }
}
