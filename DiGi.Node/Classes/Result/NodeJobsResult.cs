using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The jobs of the caller.
    /// </summary>
    public class NodeJobsResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeJobs))]
        private readonly List<NodeJob>? nodeJobs;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobsResult"/> class.
        /// </summary>
        /// <param name="nodeJobs">The jobs.</param>
        public NodeJobsResult(IEnumerable<NodeJob>? nodeJobs)
            : base()
        {
            this.nodeJobs = Core.Query.CloneAndFilterNulls(nodeJobs);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobsResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobsResult">The instance to copy, or null for an empty instance.</param>
        public NodeJobsResult(NodeJobsResult? nodeJobsResult)
            : base(nodeJobsResult)
        {
            if (nodeJobsResult is not null)
            {
                nodeJobs = Core.Query.CloneAndFilterNulls(nodeJobsResult.nodeJobs);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobsResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobsResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the jobs.
        /// </summary>
        [JsonIgnore]
        public List<NodeJob>? NodeJobs => Core.Query.CloneAndFilterNulls(nodeJobs);
    }
}