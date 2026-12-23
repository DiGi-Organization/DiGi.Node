using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.WebAPI.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The step <c>server.result</c> (18 §7): what it is given becomes the result of the workflow, whatever its type. It writes no shared data.
    /// </summary>
    public class NodeResultServerStep : INodeServerStep
    {
        private const string name = "results";

        /// <summary>
        /// Gets its name, its version and its one input and output, which take every kind and type.
        /// </summary>
        public PackageManifest PackageManifest { get; } = new(
            DiGi.Node.Constants.ServerStep.Result,
            "1.0.0",
            PackageTrust.System,
            PackageKind.Step,
            1,
            null,
            null,
            null,
            null,
            NodeSandboxMode.Undefined,
            null,
            null,
            null,
            null,
            null,
            null,
            packagePorts_Input: [new PackagePort(name, NodeArtifactKind.Undefined, PackagePortCount.Many, null, null)],
            packagePorts_Output: [new PackagePort(name, NodeArtifactKind.Undefined, PackagePortCount.Many, null, null)]);

        /// <summary>
        /// Gets the longest time one run may take.
        /// </summary>
        public TimeSpan Timeout => TimeSpan.FromMinutes(1);

        /// <summary>
        /// Gives back what it is given. The end of the workflow marks the outputs of its last steps as its result.
        /// </summary>
        /// <param name="nodeServerStepContext">What it works on.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The inputs as outputs.</returns>
        public Task<NodeServerStepResult> ExecuteAsync(NodeServerStepContext nodeServerStepContext, CancellationToken cancellationToken)
        {
            return Task.FromResult(new NodeServerStepResult(new Dictionary<string, List<string>>(nodeServerStepContext.Inputs)));
        }
    }
}
