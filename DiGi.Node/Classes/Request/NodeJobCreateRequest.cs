using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Creates a job.
    /// </summary>
    public class NodeJobCreateRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(PackageId))]
        private readonly Guid packageId;

        [JsonInclude, JsonPropertyName(nameof(Target))]
        private readonly NodeJobTarget target;

        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid? nodeId;

        [JsonInclude, JsonPropertyName(nameof(InputJson))]
        private readonly string? inputJson;

        [JsonInclude, JsonPropertyName(nameof(RequestId))]
        private readonly Guid requestId;

        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly string? reason;

        [JsonInclude, JsonPropertyName(nameof(SetupId))]
        private readonly Guid? setupId;

        [JsonInclude, JsonPropertyName(nameof(SetupConfirmed))]
        private readonly bool setupConfirmed;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobCreateRequest"/> class.
        /// </summary>
        /// <param name="packageId">The id of the package.</param>
        /// <param name="target">Which machines may run the job.</param>
        /// <param name="nodeId">The machine, when the target is one machine.</param>
        /// <param name="inputJson">The input of the job.</param>
        /// <param name="requestId">An id of the request; a repeat answers the job it already created.</param>
        /// <param name="reason">The model's own words on why it asks, or null; only an AI model sends it.</param>
        /// <param name="setupId">The saved setup the run is of, or null.</param>
        /// <param name="setupConfirmed">True when the user saw what differs and starts the run anyway; only the user's own session can say so.</param>
        public NodeJobCreateRequest(
            Guid packageId,
            NodeJobTarget target,
            Guid? nodeId,
            string? inputJson,
            Guid requestId,
            string? reason = null,
            Guid? setupId = null,
            bool setupConfirmed = false)
            : base()
        {
            this.packageId = packageId;
            this.target = target;
            this.nodeId = nodeId;
            this.inputJson = inputJson;
            this.requestId = requestId;
            this.reason = reason;
            this.setupId = setupId;
            this.setupConfirmed = setupConfirmed;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobCreateRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobCreateRequest">The instance to copy, or null for an empty instance.</param>
        public NodeJobCreateRequest(NodeJobCreateRequest? nodeJobCreateRequest)
            : base(nodeJobCreateRequest)
        {
            if (nodeJobCreateRequest is not null)
            {
                packageId = nodeJobCreateRequest.packageId;
                target = nodeJobCreateRequest.target;
                nodeId = nodeJobCreateRequest.nodeId;
                inputJson = nodeJobCreateRequest.inputJson;
                requestId = nodeJobCreateRequest.requestId;
                reason = nodeJobCreateRequest.reason;
                setupId = nodeJobCreateRequest.setupId;
                setupConfirmed = nodeJobCreateRequest.setupConfirmed;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobCreateRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobCreateRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the package.
        /// </summary>
        [JsonIgnore]
        public Guid PackageId => packageId;

        /// <summary>
        /// Gets which machines may run the job.
        /// </summary>
        [JsonIgnore]
        public NodeJobTarget Target => target;

        /// <summary>
        /// Gets the machine, when the target is one machine.
        /// </summary>
        [JsonIgnore]
        public Guid? NodeId => nodeId;

        /// <summary>
        /// Gets the input of the job.
        /// </summary>
        [JsonIgnore]
        public string? InputJson => inputJson;

        /// <summary>
        /// Gets an id of the request; a repeat answers the job it already created.
        /// </summary>
        [JsonIgnore]
        public Guid RequestId => requestId;

        /// <summary>
        /// Gets the model's own words on why it asks, or null.
        /// </summary>
        [JsonIgnore]
        public string? Reason => reason;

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
