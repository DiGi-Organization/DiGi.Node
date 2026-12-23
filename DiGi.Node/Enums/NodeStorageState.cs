using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// How much room the server has left for artifacts (18 §4.6).
    /// </summary>
    [Description("Node Storage State")]
    public enum NodeStorageState
    {
        /// <summary>
        /// It could not be measured; nothing is taken.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// There is room.
        /// </summary>
        [Description("Available")] Available = 1,

        /// <summary>
        /// Over the limit for all accounts or below the free space that always stays: no new workflow and no upload of a user; running workflows go on.
        /// </summary>
        [Description("Limited")] Limited = 2,

        /// <summary>
        /// Below half of the free space that always stays: outputs of jobs are refused, too.
        /// </summary>
        [Description("Full")] Full = 3,
    }
}
