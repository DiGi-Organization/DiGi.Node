using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// The language of a user script. Values are added, never renumbered.
    /// </summary>
    [Description("Script Language")]
    public enum ScriptLanguage
    {
        /// <summary>
        /// Not declared.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// C#, compiled on the server.
        /// </summary>
        [Description("C#")] CSharp = 1,
    }
}
