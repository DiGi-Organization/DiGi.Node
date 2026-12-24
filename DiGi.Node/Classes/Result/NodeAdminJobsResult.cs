using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The jobs and the workflows of the service as the operator sees them.
    /// </summary>
    public class NodeAdminJobsResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeAdminJobs))]
        private readonly List<NodeAdminJob>? nodeAdminJobs;

        [JsonInclude, JsonPropertyName(nameof(NodeAdminWorkflows))]
        private readonly List<NodeAdminWorkflow>? nodeAdminWorkflows;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminJobsResult"/> class.
        /// </summary>
        /// <param name="nodeAdminJobs">The jobs, newest first.</param>
        /// <param name="nodeAdminWorkflows">The workflows, newest first.</param>
        public NodeAdminJobsResult(IEnumerable<NodeAdminJob>? nodeAdminJobs, IEnumerable<NodeAdminWorkflow>? nodeAdminWorkflows)
            : base()
        {
            this.nodeAdminJobs = Core.Query.CloneAndFilterNulls(nodeAdminJobs);
            this.nodeAdminWorkflows = Core.Query.CloneAndFilterNulls(nodeAdminWorkflows);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminJobsResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeAdminJobsResult">The instance to copy, or null for an empty instance.</param>
        public NodeAdminJobsResult(NodeAdminJobsResult? nodeAdminJobsResult)
            : base(nodeAdminJobsResult)
        {
            if (nodeAdminJobsResult is not null)
            {
                nodeAdminJobs = Core.Query.CloneAndFilterNulls(nodeAdminJobsResult.nodeAdminJobs);
                nodeAdminWorkflows = Core.Query.CloneAndFilterNulls(nodeAdminJobsResult.nodeAdminWorkflows);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminJobsResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAdminJobsResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the jobs, newest first.
        /// </summary>
        [JsonIgnore]
        public List<NodeAdminJob>? NodeAdminJobs => nodeAdminJobs;

        /// <summary>
        /// Gets the workflows, newest first.
        /// </summary>
        [JsonIgnore]
        public List<NodeAdminWorkflow>? NodeAdminWorkflows => nodeAdminWorkflows;
    }
}
