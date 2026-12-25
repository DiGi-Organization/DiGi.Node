using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Asks what a run would need, before it is started (25 §3.2). It names a script or a workflow, never both, and creates nothing.
    /// </summary>
    public class NodeEstimateRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(PackageId))]
        private readonly Guid? packageId;

        [JsonInclude, JsonPropertyName(nameof(Workflow))]
        private readonly string? workflow;

        [JsonInclude, JsonPropertyName(nameof(Version))]
        private readonly string? version;

        [JsonInclude, JsonPropertyName(nameof(ParametersJson))]
        private readonly string? parametersJson;

        [JsonInclude, JsonPropertyName(nameof(Target))]
        private readonly NodeJobTarget target;

        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid? nodeId;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEstimateRequest"/> class.
        /// </summary>
        /// <param name="packageId">The script, or null for a workflow.</param>
        /// <param name="workflow">The name of the workflow, or null for a script.</param>
        /// <param name="version">The version of the workflow, or null for a script.</param>
        /// <param name="parametersJson">The parameters of the workflow as JSON text.</param>
        /// <param name="nodeJobTarget">The machines the run may go to.</param>
        /// <param name="nodeId">The named machine, or null for a wider target.</param>
        public NodeEstimateRequest(Guid? packageId, string? workflow, string? version, string? parametersJson, NodeJobTarget nodeJobTarget, Guid? nodeId)
            : base()
        {
            this.packageId = packageId;
            this.workflow = workflow;
            this.version = version;
            this.parametersJson = parametersJson;
            target = nodeJobTarget;
            this.nodeId = nodeId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEstimateRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeEstimateRequest">The instance to copy, or null for an empty instance.</param>
        public NodeEstimateRequest(NodeEstimateRequest? nodeEstimateRequest)
            : base(nodeEstimateRequest)
        {
            if (nodeEstimateRequest is not null)
            {
                packageId = nodeEstimateRequest.packageId;
                workflow = nodeEstimateRequest.workflow;
                version = nodeEstimateRequest.version;
                parametersJson = nodeEstimateRequest.parametersJson;
                target = nodeEstimateRequest.target;
                nodeId = nodeEstimateRequest.nodeId;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEstimateRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeEstimateRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the script, or null for a workflow.
        /// </summary>
        [JsonIgnore]
        public Guid? PackageId => packageId;

        /// <summary>
        /// Gets the name of the workflow, or null for a script.
        /// </summary>
        [JsonIgnore]
        public string? Workflow => workflow;

        /// <summary>
        /// Gets the version of the workflow, or null for a script.
        /// </summary>
        [JsonIgnore]
        public string? Version => version;

        /// <summary>
        /// Gets the parameters of the workflow as JSON text.
        /// </summary>
        [JsonIgnore]
        public string? ParametersJson => parametersJson;

        /// <summary>
        /// Gets the machines the run may go to.
        /// </summary>
        [JsonIgnore]
        public NodeJobTarget Target => target;

        /// <summary>
        /// Gets the named machine, or null for a wider target.
        /// </summary>
        [JsonIgnore]
        public Guid? NodeId => nodeId;
    }
}
