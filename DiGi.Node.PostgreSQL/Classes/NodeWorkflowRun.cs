using DiGi.Node.Classes;
using DiGi.Node.Enums;
using System;
using System.Collections.Generic;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// A run of a workflow, as it is stored: who started it, its definition and its parameters.
    /// </summary>
    public class NodeWorkflowRun
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowRun"/> class.
        /// </summary>
        /// <param name="id">The id of the workflow.</param>
        /// <param name="nodeUser">The account that started it.</param>
        /// <param name="requestId">The id of the request, or null.</param>
        /// <param name="nodeWorkflow">The definition.</param>
        /// <param name="definitionSha256">The SHA-256 of the signed definition.</param>
        /// <param name="parametersJson">The values of the parameters as a JSON object.</param>
        /// <param name="nodeJobTarget">Which machines may run its jobs.</param>
        /// <param name="nodeId">The machine, when the target is one machine.</param>
        /// <param name="nodeJobCreator">Who started it.</param>
        /// <param name="packageSha256s">The package of each step, by the id of the step.</param>
        /// <param name="isTrial">True for a trial run.</param>
        /// <param name="nodeRunEstimate">What was estimated before the start, or null.</param>
        public NodeWorkflowRun(
            Guid id,
            NodeUser nodeUser,
            Guid? requestId,
            NodeWorkflow nodeWorkflow,
            string definitionSha256,
            string parametersJson,
            NodeJobTarget nodeJobTarget,
            Guid? nodeId,
            NodeJobCreator nodeJobCreator,
            IReadOnlyDictionary<string, string>? packageSha256s = null,
            bool isTrial = false,
            NodeRunEstimate? nodeRunEstimate = null)
        {
            Id = id;
            NodeUser = nodeUser;
            RequestId = requestId;
            NodeWorkflow = nodeWorkflow;
            DefinitionSha256 = definitionSha256;
            ParametersJson = parametersJson;
            Target = nodeJobTarget;
            NodeId = nodeId;
            CreatedBy = nodeJobCreator;
            PackageSha256s = packageSha256s ?? new Dictionary<string, string>();
            IsTrial = isTrial;
            Estimate = nodeRunEstimate;
        }

        /// <summary>
        /// Gets the id of the workflow.
        /// </summary>
        public Guid Id { get; }

        /// <summary>
        /// Gets the account that started it.
        /// </summary>
        public NodeUser NodeUser { get; }

        /// <summary>
        /// Gets the id of the request, or null.
        /// </summary>
        public Guid? RequestId { get; }

        /// <summary>
        /// Gets the definition.
        /// </summary>
        public NodeWorkflow NodeWorkflow { get; }

        /// <summary>
        /// Gets the SHA-256 of the signed definition.
        /// </summary>
        public string DefinitionSha256 { get; }

        /// <summary>
        /// Gets the values of the parameters as a JSON object.
        /// </summary>
        public string ParametersJson { get; }

        /// <summary>
        /// Gets which machines may run its jobs.
        /// </summary>
        public NodeJobTarget Target { get; }

        /// <summary>
        /// Gets the machine, when the target is one machine.
        /// </summary>
        public Guid? NodeId { get; }

        /// <summary>
        /// Gets who started it.
        /// </summary>
        public NodeJobCreator CreatedBy { get; }

        /// <summary>
        /// Gets the package of each step, by the id of the step.
        /// </summary>
        public IReadOnlyDictionary<string, string> PackageSha256s { get; }

        public bool IsTrial { get; }

        public NodeRunEstimate? Estimate { get; }
    }
}
