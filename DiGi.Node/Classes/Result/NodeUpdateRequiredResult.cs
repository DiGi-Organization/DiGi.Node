using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The failed answer to a tray below the minimum version.
    /// </summary>
    public class NodeUpdateRequiredResult : NodeErrorResult
    {
        [JsonInclude, JsonPropertyName(nameof(MinimumVersion))]
        private readonly string? minimumVersion;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUpdateRequiredResult"/> class.
        /// </summary>
        /// <param name="code">The stable error code.</param>
        /// <param name="message">The text for a person, or null.</param>
        /// <param name="minimumVersion">The lowest tray version that gets jobs.</param>
        public NodeUpdateRequiredResult(string? code, string? message, string? minimumVersion)
            : base(code, message)
        {
            this.minimumVersion = minimumVersion;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUpdateRequiredResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeUpdateRequiredResult">The instance to copy, or null for an empty instance.</param>
        public NodeUpdateRequiredResult(NodeUpdateRequiredResult? nodeUpdateRequiredResult)
            : base(nodeUpdateRequiredResult)
        {
            if (nodeUpdateRequiredResult is not null)
            {
                minimumVersion = nodeUpdateRequiredResult.minimumVersion;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUpdateRequiredResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeUpdateRequiredResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the lowest tray version that gets jobs.
        /// </summary>
        [JsonIgnore]
        public string? MinimumVersion => minimumVersion;
    }
}