using DiGi.Node.Classes;
using DiGi.Node.PostgreSQL.Enums;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The answer to the commit of an upload.
    /// </summary>
    public class NodeArtifactCommitResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeArtifactCommitResult"/> class.
        /// </summary>
        /// <param name="nodeArtifactOutcome">What became of it.</param>
        /// <param name="nodeArtifactResult">The artifact, or null.</param>
        public NodeArtifactCommitResult(NodeArtifactOutcome nodeArtifactOutcome, NodeArtifactResult? nodeArtifactResult)
        {
            Outcome = nodeArtifactOutcome;
            NodeArtifact = nodeArtifactResult;
        }

        /// <summary>
        /// Gets what became of it.
        /// </summary>
        public NodeArtifactOutcome Outcome { get; }

        /// <summary>
        /// Gets the artifact, or null.
        /// </summary>
        public NodeArtifactResult? NodeArtifact { get; }
    }
}
