using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// What a step that the server ran did with what the machines sent: how many results it stored, how many it refused, and why it kept results private (18 §7).
    /// </summary>
    public class NodeServerStepReport : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(StoredCount))]
        private readonly long storedCount;

        [JsonInclude, JsonPropertyName(nameof(RefusedCount))]
        private readonly long refusedCount;

        [JsonInclude, JsonPropertyName(nameof(KeptPrivateReason))]
        private readonly string? keptPrivateReason;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeServerStepReport"/> class.
        /// </summary>
        /// <param name="storedCount">The number of results written to the shared data.</param>
        /// <param name="refusedCount">The number of results that did not pass the checks and were not written.</param>
        /// <param name="keptPrivateReason">Why the other results were not written and stay with the account, or null when none was held back: <c>SolverVersion</c> or <c>SharedDataWriter</c>.</param>
        public NodeServerStepReport(long storedCount, long refusedCount, string? keptPrivateReason = null)
            : base()
        {
            this.storedCount = storedCount;
            this.refusedCount = refusedCount;
            this.keptPrivateReason = keptPrivateReason;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeServerStepReport"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeServerStepReport">The instance to copy, or null for an empty instance.</param>
        public NodeServerStepReport(NodeServerStepReport? nodeServerStepReport)
            : base(nodeServerStepReport)
        {
            if (nodeServerStepReport is not null)
            {
                storedCount = nodeServerStepReport.storedCount;
                refusedCount = nodeServerStepReport.refusedCount;
                keptPrivateReason = nodeServerStepReport.keptPrivateReason;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeServerStepReport"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeServerStepReport(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the number of results written to the shared data.
        /// </summary>
        [JsonIgnore]
        public long StoredCount => storedCount;

        /// <summary>
        /// Gets the number of results that did not pass the checks and were not written.
        /// </summary>
        [JsonIgnore]
        public long RefusedCount => refusedCount;

        /// <summary>
        /// Gets why results were not written and stay with the account, or null when none was held back.
        /// </summary>
        [JsonIgnore]
        public string? KeptPrivateReason => keptPrivateReason;
    }
}
