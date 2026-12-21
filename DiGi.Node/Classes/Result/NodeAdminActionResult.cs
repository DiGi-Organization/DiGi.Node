using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// How much an operator action stopped or removed.
    /// </summary>
    public class NodeAdminActionResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeCount))]
        private readonly int nodeCount;

        [JsonInclude, JsonPropertyName(nameof(JobCount))]
        private readonly int jobCount;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminActionResult"/> class.
        /// </summary>
        /// <param name="nodeCount">The number of machines removed.</param>
        /// <param name="jobCount">The number of jobs ended.</param>
        public NodeAdminActionResult(int nodeCount, int jobCount)
            : base()
        {
            this.nodeCount = nodeCount;
            this.jobCount = jobCount;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminActionResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeAdminActionResult">The instance to copy, or null for an empty instance.</param>
        public NodeAdminActionResult(NodeAdminActionResult? nodeAdminActionResult)
            : base(nodeAdminActionResult)
        {
            if (nodeAdminActionResult is not null)
            {
                nodeCount = nodeAdminActionResult.nodeCount;
                jobCount = nodeAdminActionResult.jobCount;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminActionResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAdminActionResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the number of machines removed.
        /// </summary>
        [JsonIgnore]
        public int NodeCount => nodeCount;

        /// <summary>
        /// Gets the number of jobs ended.
        /// </summary>
        [JsonIgnore]
        public int JobCount => jobCount;
    }
}