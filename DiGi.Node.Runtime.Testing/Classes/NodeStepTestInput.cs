using DiGi.Node.Runtime.Interfaces;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.Runtime.Testing.Classes
{
    /// <summary>
    /// One input of a step under test.
    /// </summary>
    public class NodeStepTestInput : INodeStepInput
    {
        private readonly List<NodeStepTestArtifact> nodeStepTestArtifacts;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepTestInput"/> class with a count of one element per artifact.
        /// </summary>
        /// <param name="nodeStepTestArtifacts">The artifacts, in order.</param>
        public NodeStepTestInput(params IEnumerable<NodeStepTestArtifact> nodeStepTestArtifacts)
        {
            this.nodeStepTestArtifacts = [.. nodeStepTestArtifacts];
            ExpectedCount = this.nodeStepTestArtifacts.Count;
            ActualCount = this.nodeStepTestArtifacts.Count;
        }

        /// <summary>
        /// Gets or sets the number of elements there are.
        /// </summary>
        public int ActualCount { get; set; }

        /// <inheritdoc/>
        public IReadOnlyList<INodeStepArtifact> Artifacts => nodeStepTestArtifacts.AsReadOnly();

        /// <summary>
        /// Gets or sets the number of elements there should be. Set it above <see cref="ActualCount"/> to test a step that collects the outputs of a map of which elements failed.
        /// </summary>
        public int ExpectedCount { get; set; }

        /// <inheritdoc/>
        public async Task<T?> SingleAsync<T>(CancellationToken cancellationToken = default) where T : class
        {
            return nodeStepTestArtifacts.Count == 1 && await nodeStepTestArtifacts[0].ObjectsAsync<T>(cancellationToken).ConfigureAwait(false) is { Count: 1 } values ? values[0] : null;
        }

        /// <inheritdoc/>
        public Task<string?> SingleFileAsync(CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(nodeStepTestArtifacts.Count == 1 ? nodeStepTestArtifacts[0].Path : null);
        }
    }
}
