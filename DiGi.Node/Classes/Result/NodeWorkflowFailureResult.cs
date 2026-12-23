using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// A job of a mapped step that did not succeed.
    /// </summary>
    public class NodeWorkflowFailureResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(JobId))]
        private readonly Guid jobId;

        [JsonInclude, JsonPropertyName(nameof(ElementIndex))]
        private readonly int? elementIndex;

        [JsonInclude, JsonPropertyName(nameof(ElementCount))]
        private readonly int elementCount;

        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly NodeJobReason reason;

        [JsonInclude, JsonPropertyName(nameof(Message))]
        private readonly string? message;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowFailureResult"/> class.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="elementIndex">The place of its first element in the collection of the map, counted from zero, or null for a step without a map.</param>
        /// <param name="elementCount">The number of its elements.</param>
        /// <param name="nodeJobReason">Why it ended.</param>
        /// <param name="message">The message of the error, or null.</param>
        public NodeWorkflowFailureResult(Guid jobId, int? elementIndex, int elementCount, NodeJobReason nodeJobReason, string? message)
            : base()
        {
            this.jobId = jobId;
            this.elementIndex = elementIndex;
            this.elementCount = elementCount;
            reason = nodeJobReason;
            this.message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowFailureResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeWorkflowFailureResult">The instance to copy, or null for an empty instance.</param>
        public NodeWorkflowFailureResult(NodeWorkflowFailureResult? nodeWorkflowFailureResult)
            : base(nodeWorkflowFailureResult)
        {
            if (nodeWorkflowFailureResult is not null)
            {
                jobId = nodeWorkflowFailureResult.jobId;
                elementIndex = nodeWorkflowFailureResult.elementIndex;
                elementCount = nodeWorkflowFailureResult.elementCount;
                reason = nodeWorkflowFailureResult.reason;
                message = nodeWorkflowFailureResult.message;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowFailureResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeWorkflowFailureResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the job.
        /// </summary>
        [JsonIgnore]
        public Guid JobId => jobId;

        /// <summary>
        /// Gets the place of its first element in the collection of the map, counted from zero, or null for a step without a map.
        /// </summary>
        [JsonIgnore]
        public int? ElementIndex => elementIndex;

        /// <summary>
        /// Gets the number of its elements.
        /// </summary>
        [JsonIgnore]
        public int ElementCount => elementCount;

        /// <summary>
        /// Gets why it ended.
        /// </summary>
        [JsonIgnore]
        public NodeJobReason Reason => reason;

        /// <summary>
        /// Gets the message of the error, or null.
        /// </summary>
        [JsonIgnore]
        public string? Message => message;
    }
}
