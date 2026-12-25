using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// Whose AI permissions.
    /// </summary>
    public enum NodePermissionSubject
    {
        /// <summary>
        /// No subject.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The AI Assistant of the site.
        /// </summary>
        [Description("AI Assistant")] Assistant = 1,

        /// <summary>
        /// One access token that can start runs.
        /// </summary>
        [Description("Access token")] AccessToken = 2,
    }
}
