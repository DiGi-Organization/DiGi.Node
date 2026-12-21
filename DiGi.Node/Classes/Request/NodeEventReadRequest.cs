using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Marks events of the caller as read.
    /// </summary>
    public class NodeEventReadRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Ids))]
        private readonly List<Guid>? ids;

        [JsonInclude, JsonPropertyName(nameof(UpTo))]
        private readonly DateTimeOffset? upTo;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEventReadRequest"/> class.
        /// </summary>
        /// <param name="ids">The ids of the events, or null.</param>
        /// <param name="upTo">Marks every event created up to this time, or null.</param>
        public NodeEventReadRequest(IEnumerable<Guid>? ids, DateTimeOffset? upTo)
            : base()
        {
            this.ids = ids is null ? null : [.. ids];
            this.upTo = upTo;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEventReadRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeEventReadRequest">The instance to copy, or null for an empty instance.</param>
        public NodeEventReadRequest(NodeEventReadRequest? nodeEventReadRequest)
            : base(nodeEventReadRequest)
        {
            if (nodeEventReadRequest is not null)
            {
                ids = nodeEventReadRequest.ids is null ? null : [.. nodeEventReadRequest.ids];
                upTo = nodeEventReadRequest.upTo;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEventReadRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeEventReadRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the ids of the events, or null.
        /// </summary>
        [JsonIgnore]
        public List<Guid>? Ids => ids is null ? null : [.. ids];

        /// <summary>
        /// Gets the time up to which every event is marked as read, or null.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? UpTo => upTo;
    }
}