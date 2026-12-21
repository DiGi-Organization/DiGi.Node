using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The approval of a pairing by a signed-in user.
    /// </summary>
    public class NodePairingApproveRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(UserCode))]
        private readonly string? userCode;

        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(ReplaceNodeId))]
        private readonly Guid? replaceNodeId;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingApproveRequest"/> class.
        /// </summary>
        /// <param name="userCode">The code shown in the tray.</param>
        /// <param name="name">The name the user gives the machine, or null.</param>
        /// <param name="replaceNodeId">The machine of the user that the new one takes the place of, or null.</param>
        public NodePairingApproveRequest(string? userCode, string? name, Guid? replaceNodeId)
            : base()
        {
            this.userCode = userCode;
            this.name = name;
            this.replaceNodeId = replaceNodeId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingApproveRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodePairingApproveRequest">The instance to copy, or null for an empty instance.</param>
        public NodePairingApproveRequest(NodePairingApproveRequest? nodePairingApproveRequest)
            : base(nodePairingApproveRequest)
        {
            if (nodePairingApproveRequest is not null)
            {
                userCode = nodePairingApproveRequest.userCode;
                name = nodePairingApproveRequest.name;
                replaceNodeId = nodePairingApproveRequest.replaceNodeId;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePairingApproveRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePairingApproveRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the code shown in the tray.
        /// </summary>
        [JsonIgnore]
        public string? UserCode => userCode;

        /// <summary>
        /// Gets the name the user gives the machine, or null.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets the machine of the user that the new one takes the place of, or null.
        /// </summary>
        [JsonIgnore]
        public Guid? ReplaceNodeId => replaceNodeId;
    }
}