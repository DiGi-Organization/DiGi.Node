using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// Who created a job. Values are added, never renumbered.
    /// </summary>
    [Description("Node Job Creator")]
    public enum NodeJobCreator
    {
        /// <summary>
        /// Not known.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The user on a page.
        /// </summary>
        [Description("User")] User = 1,

        /// <summary>
        /// The AI Assistant, confirmed by the user in the chat.
        /// </summary>
        [Description("AI Assistant")] Assistant = 2,

        /// <summary>
        /// A personal access token of the scope <c>node.run</c>.
        /// </summary>
        [Description("Access token")] AccessToken = 3,
    }
}
