using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// What an artifact is to the account that holds a reference to it. It decides how long the reference is kept. Values are added, never renumbered.
    /// </summary>
    [Description("Node Artifact Role")]
    public enum NodeArtifactRole
    {
        /// <summary>
        /// Never stored.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// Uploaded by the account.
        /// </summary>
        [Description("Input")] Input = 1,

        /// <summary>
        /// Made by a step for another step.
        /// </summary>
        [Description("Intermediate")] Intermediate = 2,

        /// <summary>
        /// A result of the workflow.
        /// </summary>
        [Description("Output")] Output = 3,
    }
}
