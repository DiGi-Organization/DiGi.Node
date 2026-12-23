using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The answer of a read of one account that was made: the account, or none when there is no such account. A read that could not be made has no result at all.
    /// </summary>
    public class NodeUserResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeUser))]
        private readonly NodeUser? nodeUser;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserResult"/> class.
        /// </summary>
        /// <param name="nodeUser">The account that was found, or null when there is no such account.</param>
        public NodeUserResult(NodeUser? nodeUser)
            : base()
        {
            this.nodeUser = nodeUser is null ? null : new NodeUser(nodeUser);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeUserResult">The instance to copy, or null for an empty instance.</param>
        public NodeUserResult(NodeUserResult? nodeUserResult)
            : base(nodeUserResult)
        {
            if (nodeUserResult?.nodeUser is NodeUser nodeUser_Source)
            {
                nodeUser = new NodeUser(nodeUser_Source);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeUserResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the account, or null when there is no such account.
        /// </summary>
        [JsonIgnore]
        public NodeUser? NodeUser => nodeUser;
    }
}
