using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The AI permissions of an account.
    /// </summary>
    public class NodeAiPermissionsResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Paused))]
        private readonly bool paused;

        [JsonInclude, JsonPropertyName(nameof(QueuedCount))]
        private readonly int queuedCount;

        [JsonInclude, JsonPropertyName(nameof(RunningCount))]
        private readonly int runningCount;

        [JsonInclude, JsonPropertyName(nameof(Subjects))]
        private readonly List<NodeAiSubject>? subjects;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAiPermissionsResult"/> class.
        /// </summary>
        /// <param name="paused">Whether all AI models are paused.</param>
        /// <param name="queuedCount">The number of queued jobs and workflows started by AI models.</param>
        /// <param name="runningCount">The number of running jobs and workflows started by AI models.</param>
        /// <param name="subjects">The subjects: the AI Assistant and each token that can start runs.</param>
        public NodeAiPermissionsResult(bool paused, int queuedCount, int runningCount, IEnumerable<NodeAiSubject>? subjects)
            : base()
        {
            this.paused = paused;
            this.queuedCount = queuedCount;
            this.runningCount = runningCount;
            this.subjects = Core.Query.CloneAndFilterNulls(subjects);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAiPermissionsResult"/> class as a copy of another one.
        /// </summary>
        /// <param name="nodeAiPermissionsResult">The instance to copy.</param>
        public NodeAiPermissionsResult(NodeAiPermissionsResult? nodeAiPermissionsResult)
            : base(nodeAiPermissionsResult)
        {
            if (nodeAiPermissionsResult is not null)
            {
                paused = nodeAiPermissionsResult.paused;
                queuedCount = nodeAiPermissionsResult.queuedCount;
                runningCount = nodeAiPermissionsResult.runningCount;
                subjects = Core.Query.CloneAndFilterNulls(nodeAiPermissionsResult.subjects);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAiPermissionsResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAiPermissionsResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets whether all AI models are paused.
        /// </summary>
        [JsonIgnore]
        public bool Paused => paused;

        /// <summary>
        /// Gets the number of queued jobs and workflows started by AI models.
        /// </summary>
        [JsonIgnore]
        public int QueuedCount => queuedCount;

        /// <summary>
        /// Gets the number of running jobs and workflows started by AI models.
        /// </summary>
        [JsonIgnore]
        public int RunningCount => runningCount;

        /// <summary>
        /// Gets the subjects: the AI Assistant and each token that can start runs.
        /// </summary>
        [JsonIgnore]
        public List<NodeAiSubject>? Subjects => Core.Query.CloneAndFilterNulls(subjects);
    }
}
