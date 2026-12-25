using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The limits of one AI subject the user changed; a null value keeps the default.
    /// </summary>
    public class NodePermissionLimits : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(MaxActiveJobs))]
        private readonly int? maxActiveJobs;

        [JsonInclude, JsonPropertyName(nameof(MaxJobsPerHour))]
        private readonly int? maxJobsPerHour;

        [JsonInclude, JsonPropertyName(nameof(MaxRunningWorkflows))]
        private readonly int? maxRunningWorkflows;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePermissionLimits"/> class.
        /// </summary>
        /// <param name="maxActiveJobs">The most jobs and workflows of the subject queued or running.</param>
        /// <param name="maxJobsPerHour">The most jobs and workflows the subject creates in an hour.</param>
        /// <param name="maxRunningWorkflows">The most workflows of the subject running.</param>
        public NodePermissionLimits(int? maxActiveJobs, int? maxJobsPerHour, int? maxRunningWorkflows)
            : base()
        {
            this.maxActiveJobs = maxActiveJobs;
            this.maxJobsPerHour = maxJobsPerHour;
            this.maxRunningWorkflows = maxRunningWorkflows;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePermissionLimits"/> class as a copy of another one.
        /// </summary>
        /// <param name="nodePermissionLimits">The instance to copy.</param>
        public NodePermissionLimits(NodePermissionLimits? nodePermissionLimits)
            : base(nodePermissionLimits)
        {
            if (nodePermissionLimits is not null)
            {
                maxActiveJobs = nodePermissionLimits.maxActiveJobs;
                maxJobsPerHour = nodePermissionLimits.maxJobsPerHour;
                maxRunningWorkflows = nodePermissionLimits.maxRunningWorkflows;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePermissionLimits"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePermissionLimits(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the most jobs and workflows of the subject queued or running.
        /// </summary>
        [JsonIgnore]
        public int? MaxActiveJobs => maxActiveJobs;

        /// <summary>
        /// Gets the most jobs and workflows the subject creates in an hour.
        /// </summary>
        [JsonIgnore]
        public int? MaxJobsPerHour => maxJobsPerHour;

        /// <summary>
        /// Gets the most workflows of the subject running.
        /// </summary>
        [JsonIgnore]
        public int? MaxRunningWorkflows => maxRunningWorkflows;
    }
}
