using DiGi.Node.Enums;
using System.Collections.Generic;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// A step of a workflow that the server runs now, with what it works on.
    /// </summary>
    public class NodeServerStepStartResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeServerStepStartResult"/> class.
        /// </summary>
        /// <param name="userId">The account that owns the workflow.</param>
        /// <param name="nodeJobReason">Why the step cannot run, or Undefined.</param>
        /// <param name="parametersJson">The parameters of the step.</param>
        /// <param name="inputs">The ids of the artifacts of each input, in their order.</param>
        /// <param name="isTrial">True when the workflow is a trial run.</param>
        public NodeServerStepStartResult(int userId, NodeJobReason nodeJobReason, string parametersJson, IReadOnlyDictionary<string, List<string>> inputs, bool isTrial = false)
        {
            UserId = userId;
            Reason = nodeJobReason;
            ParametersJson = parametersJson;
            Inputs = inputs;
            IsTrial = isTrial;
        }

        /// <summary>
        /// Gets the account that owns the workflow.
        /// </summary>
        public int UserId { get; }

        /// <summary>
        /// Gets why the step cannot run, or Undefined.
        /// </summary>
        public NodeJobReason Reason { get; }

        /// <summary>
        /// Gets the parameters of the step.
        /// </summary>
        public string ParametersJson { get; }

        /// <summary>
        /// Gets the ids of the artifacts of each input, in their order.
        /// </summary>
        public IReadOnlyDictionary<string, List<string>> Inputs { get; }

        public bool IsTrial { get; }
    }
}
