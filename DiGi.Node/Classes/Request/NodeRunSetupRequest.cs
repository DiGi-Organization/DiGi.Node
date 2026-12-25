using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// What a saved setup is made of (<c>node/user/setups</c>, 25 §6): a finished run to copy, or a script or workflow with its parameters and its machine choice.
    /// <para>A change sends only what changes: the name, the content, or both.</para>
    /// </summary>
    public class NodeRunSetupRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(JobId))]
        private readonly Guid? jobId;

        [JsonInclude, JsonPropertyName(nameof(WorkflowId))]
        private readonly Guid? workflowId;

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
        /// Initializes a new instance of the <see cref="NodeRunSetupRequest"/> class.
        /// </summary>
        /// <param name="name">The name, at most 60 characters.</param>
        /// <param name="jobId">The job to copy, or null.</param>
        /// <param name="workflowId">The workflow run to copy, or null.</param>
        /// <param name="packageId">The script, or null.</param>
        /// <param name="workflow">The name of the workflow, or null.</param>
        /// <param name="version">The version of the workflow.</param>
        /// <param name="parametersJson">The parameters, as JSON text.</param>
        /// <param name="target">The machine selection.</param>
        /// <param name="nodeId">The machine, for the selection of one.</param>
        public NodeRunSetupRequest(
            string? name,
            Guid? jobId,
            Guid? workflowId,
            Guid? packageId,
            string? workflow,
            string? version,
            string? parametersJson,
            NodeJobTarget target,
            Guid? nodeId)
            : base()
        {
            this.name = name;
            this.jobId = jobId;
            this.workflowId = workflowId;
            this.packageId = packageId;
            this.workflow = workflow;
            this.version = version;
            this.parametersJson = parametersJson;
            this.target = target;
            this.nodeId = nodeId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunSetupRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeRunSetupRequest">The instance to copy, or null for an empty instance.</param>
        public NodeRunSetupRequest(NodeRunSetupRequest? nodeRunSetupRequest)
            : base(nodeRunSetupRequest)
        {
            if (nodeRunSetupRequest is not null)
            {
                name = nodeRunSetupRequest.name;
                jobId = nodeRunSetupRequest.jobId;
                workflowId = nodeRunSetupRequest.workflowId;
                packageId = nodeRunSetupRequest.packageId;
                workflow = nodeRunSetupRequest.workflow;
                version = nodeRunSetupRequest.version;
                parametersJson = nodeRunSetupRequest.parametersJson;
                target = nodeRunSetupRequest.target;
                nodeId = nodeRunSetupRequest.nodeId;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunSetupRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeRunSetupRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the name, at most 60 characters.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets the job to copy, or null.
        /// </summary>
        [JsonIgnore]
        public Guid? JobId => jobId;

        /// <summary>
        /// Gets the workflow run to copy, or null.
        /// </summary>
        [JsonIgnore]
        public Guid? WorkflowId => workflowId;

        /// <summary>
        /// Gets the script, or null.
        /// </summary>
        [JsonIgnore]
        public Guid? PackageId => packageId;

        /// <summary>
        /// Gets the name of the workflow, or null.
        /// </summary>
        [JsonIgnore]
        public string? Workflow => workflow;

        /// <summary>
        /// Gets the version of the workflow.
        /// </summary>
        [JsonIgnore]
        public string? Version => version;

        /// <summary>
        /// Gets the parameters, as JSON text.
        /// </summary>
        [JsonIgnore]
        public string? ParametersJson => parametersJson;

        /// <summary>
        /// Gets the machine selection.
        /// </summary>
        [JsonIgnore]
        public NodeJobTarget Target => target;

        /// <summary>
        /// Gets the machine, for the selection of one.
        /// </summary>
        [JsonIgnore]
        public Guid? NodeId => nodeId;
    }
}
