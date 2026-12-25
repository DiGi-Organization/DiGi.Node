using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// The mode of an AI subject (DiGi.Node documentation 19 §3).
    /// </summary>
    public enum NodePermissionMode
    {
        /// <summary>
        /// No mode; everything is denied.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The model sees and recommends, and runs nothing, whatever the rules say.
        /// </summary>
        [Description("Read only")] ReadOnly = 1,

        /// <summary>
        /// Every run waits for the answer of the user. The default.
        /// </summary>
        [Description("Ask me")] AskMe = 2,

        /// <summary>
        /// Signed scripts run on the own machines without asking.
        /// </summary>
        [Description("Automatic on my machines")] AutomaticOwnMachines = 3,

        /// <summary>
        /// The choice of the user for each action.
        /// </summary>
        [Description("Custom")] Custom = 4,
    }
}
