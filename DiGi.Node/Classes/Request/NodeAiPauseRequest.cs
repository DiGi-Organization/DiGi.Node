using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Switches all AI models of an account off or on.
    /// </summary>
    public class NodeAiPauseRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Paused))]
        private readonly bool? paused;

        [JsonInclude, JsonPropertyName(nameof(CancelJobs))]
        private readonly bool cancelJobs;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAiPauseRequest"/> class.
        /// </summary>
        /// <param name="paused">Whether the models are paused. Required.</param>
        /// <param name="cancelJobs">Whether to also cancel the queued and running jobs the models started.</param>
        public NodeAiPauseRequest(bool? paused, bool cancelJobs)
            : base()
        {
            this.paused = paused;
            this.cancelJobs = cancelJobs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAiPauseRequest"/> class as a copy of another one.
        /// </summary>
        /// <param name="nodeAiPauseRequest">The instance to copy.</param>
        public NodeAiPauseRequest(NodeAiPauseRequest? nodeAiPauseRequest)
            : base(nodeAiPauseRequest)
        {
            if (nodeAiPauseRequest is not null)
            {
                paused = nodeAiPauseRequest.paused;
                cancelJobs = nodeAiPauseRequest.cancelJobs;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAiPauseRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAiPauseRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets whether the models are paused. Required.
        /// </summary>
        [JsonIgnore]
        public bool? Paused => paused;

        /// <summary>
        /// Gets whether to also cancel the queued and running jobs the models started.
        /// </summary>
        [JsonIgnore]
        public bool CancelJobs => cancelJobs;
    }
}
