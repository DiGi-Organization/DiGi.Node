using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// What an artifact holds. It is a part of the id of the artifact. Values are added, never renumbered.
    /// </summary>
    [Description("Node Artifact Kind")]
    public enum NodeArtifactKind
    {
        /// <summary>
        /// Not declared; refused.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// A JSON array of DiGi objects.
        /// </summary>
        [Description("Object")] Object = 1,

        /// <summary>
        /// Any bytes, with a media type and a file name.
        /// </summary>
        [Description("File")] File = 2,
    }
}
