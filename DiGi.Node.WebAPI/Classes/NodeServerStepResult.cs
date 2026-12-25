using DiGi.Node.Classes;
using DiGi.Node.Enums;
using System.Collections.Generic;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// How a server step ended.
    /// </summary>
    public class NodeServerStepResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeServerStepResult"/> class for a step that succeeded.
        /// </summary>
        /// <param name="outputs">The ids of the artifacts of each output. The account of the workflow must hold all of them.</param>
        /// <param name="nodeServerStepReport">What the step did with what the machines sent, or null when it has nothing to tell.</param>
        public NodeServerStepResult(IReadOnlyDictionary<string, List<string>> outputs, NodeServerStepReport? nodeServerStepReport = null)
        {
            Outputs = outputs;
            Report = nodeServerStepReport;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeServerStepResult"/> class for a step that failed.
        /// </summary>
        /// <param name="nodeJobReason">Why it failed. The workflow fails with this reason.</param>
        public NodeServerStepResult(NodeJobReason nodeJobReason)
        {
            Reason = nodeJobReason;
        }

        /// <summary>
        /// Gets the ids of the artifacts of each output, or null when the step failed.
        /// </summary>
        public IReadOnlyDictionary<string, List<string>>? Outputs { get; }

        /// <summary>
        /// Gets what the step did with what the machines sent, or null.
        /// </summary>
        public NodeServerStepReport? Report { get; }

        /// <summary>
        /// Gets why the step failed, or Undefined.
        /// </summary>
        public NodeJobReason Reason { get; }
    }
}
