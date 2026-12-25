using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// What the server has said about the values on a map (25 §5.2). It holds for all of them: the server checks a sample of the whole batch. Values are added, never renumbered.
    /// </summary>
    [Description("Node Map Check")]
    public enum NodeMapCheck
    {
        /// <summary>
        /// Never sent.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The server has not checked them: the workflow still runs, it has no step that checks, or that step could not.
        /// </summary>
        [Description("Not checked yet")] NotChecked = 1,

        /// <summary>
        /// The batch passed the server's check.
        /// </summary>
        [Description("Checked")] Accepted = 2,

        /// <summary>
        /// The batch failed the server's check. Its values stay readable, because that is where one wants to look.
        /// </summary>
        [Description("Rejected by the check")] Rejected = 3
    }
}
