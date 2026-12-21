using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// Who caused an event. Values are added, never renumbered.
    /// </summary>
    [Description("Node Event Actor")]
    public enum NodeEventActor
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
        /// The AI Assistant, after the user's confirmation.
        /// </summary>
        [Description("AI Assistant")] Assistant = 2,

        /// <summary>
        /// A personal access token.
        /// </summary>
        [Description("Access token")] AccessToken = 3,

        /// <summary>
        /// An owner of the machine.
        /// </summary>
        [Description("Machine owner")] NodeOwner = 4,

        /// <summary>
        /// An invited account.
        /// </summary>
        [Description("Member")] Member = 5,

        /// <summary>
        /// The machine itself.
        /// </summary>
        [Description("Machine")] Node = 6,

        /// <summary>
        /// The server.
        /// </summary>
        [Description("System")] System = 7,

        /// <summary>
        /// The operator of the service.
        /// </summary>
        [Description("Operator")] Operator = 8,
    }
}
