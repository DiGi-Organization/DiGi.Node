using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One job with its last log lines.
    /// </summary>
    public class NodeJobDetailsResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(NodeJob))]
        private readonly NodeJob? nodeJob;

        [JsonInclude, JsonPropertyName(nameof(LogLines))]
        private readonly List<string>? logLines;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobDetailsResult"/> class.
        /// </summary>
        /// <param name="nodeJob">The job.</param>
        /// <param name="logLines">The last log lines.</param>
        public NodeJobDetailsResult(NodeJob? nodeJob, IEnumerable<string>? logLines)
            : base()
        {
            this.nodeJob = Core.Query.Clone(nodeJob);
            this.logLines = logLines is null ? null : [.. logLines];
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobDetailsResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobDetailsResult">The instance to copy, or null for an empty instance.</param>
        public NodeJobDetailsResult(NodeJobDetailsResult? nodeJobDetailsResult)
            : base(nodeJobDetailsResult)
        {
            if (nodeJobDetailsResult is not null)
            {
                nodeJob = Core.Query.Clone(nodeJobDetailsResult.nodeJob);
                logLines = nodeJobDetailsResult.logLines is null ? null : [.. nodeJobDetailsResult.logLines];
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobDetailsResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobDetailsResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the job.
        /// </summary>
        [JsonIgnore]
        public NodeJob? NodeJob => Core.Query.Clone(nodeJob);

        /// <summary>
        /// Gets the last log lines.
        /// </summary>
        [JsonIgnore]
        public List<string>? LogLines => logLines is null ? null : [.. logLines];
    }
}