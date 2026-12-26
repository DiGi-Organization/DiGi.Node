using System;
using System.Collections.Generic;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// What a server step works on.
    /// </summary>
    public class NodeServerStepContext
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeServerStepContext"/> class.
        /// </summary>
        /// <param name="userId">The account that owns the workflow. A step reads and writes only what this account may.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="parametersJson">The parameters of the step.</param>
        /// <param name="inputs">The ids of the artifacts of each input, in their order.</param>
        /// <param name="isTrial">True for a trial run (25 §3.3): a source gives a few elements and nothing is written to shared data.</param>
        /// <param name="stepId">The id of the step in its workflow, or null when it is not known.</param>
        public NodeServerStepContext(int userId, Guid workflowId, string parametersJson, IReadOnlyDictionary<string, List<string>> inputs, bool isTrial = false, string? stepId = null)
        {
            UserId = userId;
            WorkflowId = workflowId;
            ParametersJson = parametersJson;
            Inputs = inputs;
            IsTrial = isTrial;
            StepId = stepId;
        }

        /// <summary>
        /// Gets the account that owns the workflow. A step reads and writes only what this account may.
        /// </summary>
        public int UserId { get; }

        /// <summary>
        /// Gets the workflow.
        /// </summary>
        public Guid WorkflowId { get; }

        /// <summary>
        /// Gets the parameters of the step.
        /// </summary>
        public string ParametersJson { get; }

        /// <summary>
        /// Gets the ids of the artifacts of each input, in their order.
        /// </summary>
        public IReadOnlyDictionary<string, List<string>> Inputs { get; }

        /// <summary>
        /// Gets whether the run is a trial: a source gives a few elements and nothing is written to shared data.
        /// </summary>
        public bool IsTrial { get; }

        /// <summary>
        /// Gets the id of the step in its workflow, or null when it is not known.
        /// </summary>
        public string? StepId { get; }
    }
}
