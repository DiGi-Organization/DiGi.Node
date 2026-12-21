using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The consent given at a machine to jobs of other accounts; its JSON text is what the machine signs.
    /// </summary>
    public class NodeConsent : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(AcceptSharedJobs))]
        private readonly bool acceptSharedJobs;

        [JsonInclude, JsonPropertyName(nameof(NodeAccessApprovals))]
        private readonly List<NodeAccessApproval>? nodeAccessApprovals;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeConsent"/> class.
        /// </summary>
        /// <param name="acceptSharedJobs">The answer whether the machine takes jobs of other accounts.</param>
        /// <param name="nodeAccessApprovals">The accounts approved at the machine.</param>
        public NodeConsent(bool acceptSharedJobs, IEnumerable<NodeAccessApproval>? nodeAccessApprovals)
            : base()
        {
            this.acceptSharedJobs = acceptSharedJobs;
            this.nodeAccessApprovals = Core.Query.CloneAndFilterNulls(nodeAccessApprovals);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeConsent"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeConsent">The instance to copy, or null for an empty instance.</param>
        public NodeConsent(NodeConsent? nodeConsent)
            : base(nodeConsent)
        {
            if (nodeConsent is not null)
            {
                acceptSharedJobs = nodeConsent.acceptSharedJobs;
                nodeAccessApprovals = Core.Query.CloneAndFilterNulls(nodeConsent.nodeAccessApprovals);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeConsent"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeConsent(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the answer whether the machine takes jobs of other accounts.
        /// </summary>
        [JsonIgnore]
        public bool AcceptSharedJobs => acceptSharedJobs;

        /// <summary>
        /// Gets the accounts approved at the machine.
        /// </summary>
        [JsonIgnore]
        public List<NodeAccessApproval>? NodeAccessApprovals => Core.Query.CloneAndFilterNulls(nodeAccessApprovals);
    }
}