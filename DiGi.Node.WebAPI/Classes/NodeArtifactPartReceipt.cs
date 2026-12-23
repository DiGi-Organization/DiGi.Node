using DiGi.Node.PostgreSQL.Classes;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// What became of the body of a part.
    /// </summary>
    public class NodeArtifactPartReceipt
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactPartReceipt"/> class.
        /// </summary>
        /// <param name="nodeArtifactPart">The part, or null when it was refused.</param>
        /// <param name="message">Why it was refused, or null.</param>
        /// <param name="isTooLarge">The answer whether it was refused for its size.</param>
        public NodeArtifactPartReceipt(NodeArtifactPart? nodeArtifactPart, string? message = null, bool isTooLarge = false)
        {
            NodeArtifactPart = nodeArtifactPart;
            Message = message;
            IsTooLarge = isTooLarge;
        }

        /// <summary>
        /// Gets the part, or null when it was refused.
        /// </summary>
        public NodeArtifactPart? NodeArtifactPart { get; }

        /// <summary>
        /// Gets why it was refused, or null.
        /// </summary>
        public string? Message { get; }

        /// <summary>
        /// Gets the answer whether it was refused for its size.
        /// </summary>
        public bool IsTooLarge { get; }
    }
}
