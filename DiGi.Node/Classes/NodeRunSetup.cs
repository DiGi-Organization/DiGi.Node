using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// A saved setup: a script or a workflow with its parameters and its machine choice under a name (25 §6, D130).
    /// <para>Exactly one of <see cref="PackageName"/> and <see cref="WorkflowName"/> is set.</para>
    /// </summary>
    public class NodeRunSetup : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Id))]
        private readonly Guid id;

        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(PackageName))]
        private readonly string? packageName;

        [JsonInclude, JsonPropertyName(nameof(WorkflowName))]
        private readonly string? workflowName;

        [JsonInclude, JsonPropertyName(nameof(Trust))]
        private readonly PackageTrust trust;

        [JsonInclude, JsonPropertyName(nameof(Version))]
        private readonly string? version;

        [JsonInclude, JsonPropertyName(nameof(ParametersJson))]
        private readonly string? parametersJson;

        [JsonInclude, JsonPropertyName(nameof(Target))]
        private readonly NodeJobTarget target;

        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid? nodeId;

        [JsonInclude, JsonPropertyName(nameof(SharedDataWriter))]
        private readonly bool sharedDataWriter;

        [JsonInclude, JsonPropertyName(nameof(LastJobId))]
        private readonly Guid? lastJobId;

        [JsonInclude, JsonPropertyName(nameof(LastWorkflowId))]
        private readonly Guid? lastWorkflowId;

        [JsonInclude, JsonPropertyName(nameof(CreatedAt))]
        private readonly DateTimeOffset createdAt;

        [JsonInclude, JsonPropertyName(nameof(UpdatedAt))]
        private readonly DateTimeOffset updatedAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunSetup"/> class.
        /// </summary>
        /// <param name="id">The setup.</param>
        /// <param name="name">The name the user gave it.</param>
        /// <param name="packageName">The name of the script, or null for a workflow.</param>
        /// <param name="workflowName">The name of the workflow, or null for a script.</param>
        /// <param name="trust">Whose script it is: a system one or the account's own.</param>
        /// <param name="version">The version of the last time: saved with, or run by the user since.</param>
        /// <param name="parametersJson">The parameters, as JSON text.</param>
        /// <param name="target">The machine selection.</param>
        /// <param name="nodeId">The machine, for the selection of one.</param>
        /// <param name="sharedDataWriter">Whether the account could write shared data the last time.</param>
        /// <param name="lastJobId">The last job the user started from it, or null.</param>
        /// <param name="lastWorkflowId">The last workflow the user started from it, or null.</param>
        /// <param name="createdAt">The time it was saved.</param>
        /// <param name="updatedAt">The time it last changed.</param>
        public NodeRunSetup(
            Guid id,
            string? name,
            string? packageName,
            string? workflowName,
            PackageTrust trust,
            string? version,
            string? parametersJson,
            NodeJobTarget target,
            Guid? nodeId,
            bool sharedDataWriter,
            Guid? lastJobId,
            Guid? lastWorkflowId,
            DateTimeOffset createdAt,
            DateTimeOffset updatedAt)
            : base()
        {
            this.id = id;
            this.name = name;
            this.packageName = packageName;
            this.workflowName = workflowName;
            this.trust = trust;
            this.version = version;
            this.parametersJson = parametersJson;
            this.target = target;
            this.nodeId = nodeId;
            this.sharedDataWriter = sharedDataWriter;
            this.lastJobId = lastJobId;
            this.lastWorkflowId = lastWorkflowId;
            this.createdAt = createdAt;
            this.updatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunSetup"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeRunSetup">The instance to copy, or null for an empty instance.</param>
        public NodeRunSetup(NodeRunSetup? nodeRunSetup)
            : base(nodeRunSetup)
        {
            if (nodeRunSetup is not null)
            {
                id = nodeRunSetup.id;
                name = nodeRunSetup.name;
                packageName = nodeRunSetup.packageName;
                workflowName = nodeRunSetup.workflowName;
                trust = nodeRunSetup.trust;
                version = nodeRunSetup.version;
                parametersJson = nodeRunSetup.parametersJson;
                target = nodeRunSetup.target;
                nodeId = nodeRunSetup.nodeId;
                sharedDataWriter = nodeRunSetup.sharedDataWriter;
                lastJobId = nodeRunSetup.lastJobId;
                lastWorkflowId = nodeRunSetup.lastWorkflowId;
                createdAt = nodeRunSetup.createdAt;
                updatedAt = nodeRunSetup.updatedAt;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunSetup"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeRunSetup(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the setup.
        /// </summary>
        [JsonIgnore]
        public Guid Id => id;

        /// <summary>
        /// Gets the name the user gave it.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets the name of the script, or null for a workflow.
        /// </summary>
        [JsonIgnore]
        public string? PackageName => packageName;

        /// <summary>
        /// Gets the name of the workflow, or null for a script.
        /// </summary>
        [JsonIgnore]
        public string? WorkflowName => workflowName;

        /// <summary>
        /// Gets whose script it is: a system one or the account's own.
        /// </summary>
        [JsonIgnore]
        public PackageTrust Trust => trust;

        /// <summary>
        /// Gets the version of the last time: saved with, or run by the user since. A run always takes the newest enabled one.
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

        /// <summary>
        /// Gets whether the account could write shared data the last time.
        /// </summary>
        [JsonIgnore]
        public bool SharedDataWriter => sharedDataWriter;

        /// <summary>
        /// Gets the last job the user started from it, or null.
        /// </summary>
        [JsonIgnore]
        public Guid? LastJobId => lastJobId;

        /// <summary>
        /// Gets the last workflow the user started from it, or null.
        /// </summary>
        [JsonIgnore]
        public Guid? LastWorkflowId => lastWorkflowId;

        /// <summary>
        /// Gets the time it was saved.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset CreatedAt => createdAt;

        /// <summary>
        /// Gets the time it last changed.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset UpdatedAt => updatedAt;
    }
}
