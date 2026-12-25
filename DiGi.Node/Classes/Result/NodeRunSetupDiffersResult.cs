using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The answer to a run of a saved setup that may not start at once: nothing was started, and these are the things that differ (409, 25 §6).
    /// </summary>
    public class NodeRunSetupDiffersResult : NodeErrorResult
    {
        [JsonInclude, JsonPropertyName(nameof(Differences))]
        private readonly List<NodeRunSetupDifference>? differences;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunSetupDiffersResult"/> class.
        /// </summary>
        /// <param name="code">The stable error code.</param>
        /// <param name="message">The sentence for the user.</param>
        /// <param name="differences">What differs from the last time.</param>
        public NodeRunSetupDiffersResult(string? code, string? message, IEnumerable<NodeRunSetupDifference>? differences)
            : base(code, message)
        {
            this.differences = Core.Query.CloneAndFilterNulls(differences);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunSetupDiffersResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeRunSetupDiffersResult">The instance to copy, or null for an empty instance.</param>
        public NodeRunSetupDiffersResult(NodeRunSetupDiffersResult? nodeRunSetupDiffersResult)
            : base(nodeRunSetupDiffersResult)
        {
            if (nodeRunSetupDiffersResult is not null)
            {
                differences = Core.Query.CloneAndFilterNulls(nodeRunSetupDiffersResult.differences);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunSetupDiffersResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeRunSetupDiffersResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets what differs from the last time.
        /// </summary>
        [JsonIgnore]
        public List<NodeRunSetupDifference>? Differences => Core.Query.CloneAndFilterNulls(differences);
    }
}
