using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The state of a workflow after a change.
    /// </summary>
    public class NodeWorkflowStateResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Id))]
        private readonly Guid id;

        [JsonInclude, JsonPropertyName(nameof(Status))]
        private readonly NodeWorkflowStatus status;

        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly NodeJobReason reason;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowStateResult"/> class.
        /// </summary>
        /// <param name="id">The id of the workflow.</param>
        /// <param name="nodeWorkflowStatus">The status of the workflow.</param>
        /// <param name="nodeJobReason">Why it ended.</param>
        public NodeWorkflowStateResult(Guid id, NodeWorkflowStatus nodeWorkflowStatus, NodeJobReason nodeJobReason)
            : base()
        {
            this.id = id;
            status = nodeWorkflowStatus;
            reason = nodeJobReason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowStateResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeWorkflowStateResult">The instance to copy, or null for an empty instance.</param>
        public NodeWorkflowStateResult(NodeWorkflowStateResult? nodeWorkflowStateResult)
            : base(nodeWorkflowStateResult)
        {
            if (nodeWorkflowStateResult is not null)
            {
                id = nodeWorkflowStateResult.id;
                status = nodeWorkflowStateResult.status;
                reason = nodeWorkflowStateResult.reason;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowStateResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeWorkflowStateResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the id of the workflow.
        /// </summary>
        [JsonIgnore]
        public Guid Id => id;

        /// <summary>
        /// Gets the status of the workflow.
        /// </summary>
        [JsonIgnore]
        public NodeWorkflowStatus Status => status;

        /// <summary>
        /// Gets why it ended.
        /// </summary>
        [JsonIgnore]
        public NodeJobReason Reason => reason;
    }
}
