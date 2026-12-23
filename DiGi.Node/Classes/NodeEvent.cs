using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One event told to a user or a machine.
    /// </summary>
    public class NodeEvent : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Id))]
        private readonly Guid id;

        [JsonInclude, JsonPropertyName(nameof(Type))]
        private readonly NodeEventType type;

        [JsonInclude, JsonPropertyName(nameof(Severity))]
        private readonly NodeEventSeverity severity;

        [JsonInclude, JsonPropertyName(nameof(Actor))]
        private readonly NodeEventActor actor;

        [JsonInclude, JsonPropertyName(nameof(NodeId))]
        private readonly Guid? nodeId;

        [JsonInclude, JsonPropertyName(nameof(JobId))]
        private readonly Guid? jobId;

        [JsonInclude, JsonPropertyName(nameof(DataJson))]
        private readonly string? dataJson;

        [JsonInclude, JsonPropertyName(nameof(CreatedAt))]
        private readonly DateTimeOffset? createdAt;

        [JsonInclude, JsonPropertyName(nameof(ReadAt))]
        private readonly DateTimeOffset? readAt;

        [JsonInclude, JsonPropertyName(nameof(ResolvedAt))]
        private readonly DateTimeOffset? resolvedAt;

        [JsonInclude, JsonPropertyName(nameof(Text))]
        private readonly string? text;

        [JsonInclude, JsonPropertyName(nameof(WorkflowId))]
        private readonly Guid? workflowId;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEvent"/> class.
        /// </summary>
        /// <param name="id">The id of the event.</param>
        /// <param name="type">What happened.</param>
        /// <param name="severity">How important it is.</param>
        /// <param name="actor">Who did it.</param>
        /// <param name="nodeId">The machine concerned, or null when it is unknown.</param>
        /// <param name="jobId">The job concerned, or null when it is unknown.</param>
        /// <param name="dataJson">The values of the event, or null when there are none.</param>
        /// <param name="createdAt">The time it happened, or null when it is unknown.</param>
        /// <param name="readAt">The time it was read, or null when it is unknown.</param>
        /// <param name="resolvedAt">The time a decision was resolved, or null when it is unknown.</param>
        /// <param name="text">The sentence about the event, or null when there is none.</param>
        /// <param name="workflowId">The workflow concerned, or null when there is none.</param>
        public NodeEvent(
            Guid id,
            NodeEventType type,
            NodeEventSeverity severity,
            NodeEventActor actor,
            Guid? nodeId,
            Guid? jobId,
            string? dataJson,
            DateTimeOffset? createdAt,
            DateTimeOffset? readAt,
            DateTimeOffset? resolvedAt,
            string? text,
            Guid? workflowId = null)
            : base()
        {
            this.id = id;
            this.type = type;
            this.severity = severity;
            this.actor = actor;
            this.nodeId = nodeId;
            this.jobId = jobId;
            this.dataJson = dataJson;
            this.createdAt = createdAt;
            this.readAt = readAt;
            this.resolvedAt = resolvedAt;
            this.text = text;
            this.workflowId = workflowId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEvent"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeEvent">The instance to copy, or null for an empty instance.</param>
        public NodeEvent(NodeEvent? nodeEvent)
            : base(nodeEvent)
        {
            if (nodeEvent is not null)
            {
                id = nodeEvent.id;
                type = nodeEvent.type;
                severity = nodeEvent.severity;
                actor = nodeEvent.actor;
                nodeId = nodeEvent.nodeId;
                jobId = nodeEvent.jobId;
                dataJson = nodeEvent.dataJson;
                createdAt = nodeEvent.createdAt;
                readAt = nodeEvent.readAt;
                resolvedAt = nodeEvent.resolvedAt;
                text = nodeEvent.text;
                workflowId = nodeEvent.workflowId;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEvent"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeEvent(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the event.
        /// </summary>
        [JsonIgnore]
        public Guid Id => id;

        /// <summary>
        /// Gets what happened.
        /// </summary>
        [JsonIgnore]
        public NodeEventType Type => type;

        /// <summary>
        /// Gets how important the event is.
        /// </summary>
        [JsonIgnore]
        public NodeEventSeverity Severity => severity;

        /// <summary>
        /// Gets who did it.
        /// </summary>
        [JsonIgnore]
        public NodeEventActor Actor => actor;

        /// <summary>
        /// Gets the machine concerned, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public Guid? NodeId => nodeId;

        /// <summary>
        /// Gets the job concerned, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public Guid? JobId => jobId;

        /// <summary>
        /// Gets the values of the event, or null when there are none.
        /// </summary>
        [JsonIgnore]
        public string? DataJson => dataJson;

        /// <summary>
        /// Gets the time it happened, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? CreatedAt => createdAt;

        /// <summary>
        /// Gets the time it was read, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? ReadAt => readAt;

        /// <summary>
        /// Gets the time a decision was resolved, or null when it is unknown.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? ResolvedAt => resolvedAt;

        /// <summary>
        /// Gets the sentence about the event, or null when there is none.
        /// </summary>
        [JsonIgnore]
        public string? Text => text;

        /// <summary>
        /// Gets the workflow concerned, or null when there is none.
        /// </summary>
        [JsonIgnore]
        public Guid? WorkflowId => workflowId;
    }
}