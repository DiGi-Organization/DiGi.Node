using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Starts a workflow.
    /// </summary>
    public class NodeWorkflowCreateRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(Version))]
        private readonly string? version;

        [JsonInclude, JsonPropertyName(nameof(ParametersJson))]
        private readonly string? parametersJson;

        [JsonInclude, JsonPropertyName(nameof(Target))]
        private readonly NodeJobTarget target;

        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid? nodeId;

        [JsonInclude, JsonPropertyName(nameof(RequestId))]
        private readonly Guid requestId;

        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly string? reason;

        [JsonInclude, JsonPropertyName(nameof(Trial))]
        private readonly bool trial;

        [JsonInclude, JsonPropertyName(nameof(SetupId))]
        private readonly Guid? setupId;

        [JsonInclude, JsonPropertyName(nameof(SetupConfirmed))]
        private readonly bool setupConfirmed;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowCreateRequest"/> class.
        /// </summary>
        /// <param name="name">The name of the workflow.</param>
        /// <param name="version">The version of the workflow.</param>
        /// <param name="parametersJson">The values of its parameters as a JSON object. An artifact is given by its id, several as an array of ids.</param>
        /// <param name="nodeJobTarget">Which machines may run its jobs.</param>
        /// <param name="nodeId">The machine, when the target is one machine.</param>
        /// <param name="requestId">An id of the request; a repeat answers the workflow it already created.</param>
        /// <param name="reason">The model's own words on why it asks, or null; only an AI model sends it.</param>
        /// <param name="trial">True to run only a trial.</param>
        /// <param name="setupId">The saved setup the run is of, or null.</param>
        /// <param name="setupConfirmed">True when the user saw what differs and starts the run anyway; only the user's own session can say so.</param>
        public NodeWorkflowCreateRequest(
            string? name,
            string? version,
            string? parametersJson,
            NodeJobTarget nodeJobTarget,
            Guid? nodeId,
            Guid requestId,
            string? reason = null,
            bool trial = false,
            Guid? setupId = null,
            bool setupConfirmed = false)
            : base()
        {
            this.name = name;
            this.version = version;
            this.parametersJson = parametersJson;
            target = nodeJobTarget;
            this.nodeId = nodeId;
            this.requestId = requestId;
            this.reason = reason;
            this.trial = trial;
            this.setupId = setupId;
            this.setupConfirmed = setupConfirmed;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowCreateRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeWorkflowCreateRequest">The instance to copy, or null for an empty instance.</param>
        public NodeWorkflowCreateRequest(NodeWorkflowCreateRequest? nodeWorkflowCreateRequest)
            : base(nodeWorkflowCreateRequest)
        {
            if (nodeWorkflowCreateRequest is not null)
            {
                name = nodeWorkflowCreateRequest.name;
                version = nodeWorkflowCreateRequest.version;
                parametersJson = nodeWorkflowCreateRequest.parametersJson;
                target = nodeWorkflowCreateRequest.target;
                nodeId = nodeWorkflowCreateRequest.nodeId;
                requestId = nodeWorkflowCreateRequest.requestId;
                reason = nodeWorkflowCreateRequest.reason;
                trial = nodeWorkflowCreateRequest.trial;
                setupId = nodeWorkflowCreateRequest.setupId;
                setupConfirmed = nodeWorkflowCreateRequest.setupConfirmed;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowCreateRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeWorkflowCreateRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the name of the workflow.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets the version of the workflow.
        /// </summary>
        [JsonIgnore]
        public string? Version => version;

        /// <summary>
        /// Gets the values of its parameters as a JSON object. An artifact is given by its id, several as an array of ids.
        /// </summary>
        [JsonIgnore]
        public string? ParametersJson => parametersJson;

        /// <summary>
        /// Gets which machines may run its jobs.
        /// </summary>
        [JsonIgnore]
        public NodeJobTarget Target => target;

        /// <summary>
        /// Gets the machine, when the target is one machine.
        /// </summary>
        [JsonIgnore]
        public Guid? NodeId => nodeId;

        /// <summary>
        /// Gets an id of the request; a repeat answers the workflow it already created.
        /// </summary>
        [JsonIgnore]
        public Guid RequestId => requestId;

        /// <summary>
        /// Gets the model's own words on why it asks, or null.
        /// </summary>
        [JsonIgnore]
        public string? Reason => reason;

        /// <summary>
        /// Gets whether only a trial is asked for: a few elements of the first mapped step, and nothing written to shared data (25 §3.3).
        /// </summary>
        [JsonIgnore]
        public bool Trial => trial;

        /// <summary>
        /// Gets the saved setup the run is of, or null.
        /// </summary>
        [JsonIgnore]
        public Guid? SetupId => setupId;

        /// <summary>
        /// Gets whether the user saw what differs and starts the run anyway.
        /// </summary>
        [JsonIgnore]
        public bool SetupConfirmed => setupConfirmed;
    }
}
