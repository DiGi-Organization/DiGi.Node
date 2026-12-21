using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Makes a machine the default machine of the caller, or stops.
    /// </summary>
    public class NodeDefaultRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(IsDefault))]
        private readonly bool isDefault;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeDefaultRequest"/> class.
        /// </summary>
        /// <param name="isDefault">The answer whether the machine is the default machine.</param>
        public NodeDefaultRequest(bool isDefault)
            : base()
        {
            this.isDefault = isDefault;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeDefaultRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeDefaultRequest">The instance to copy, or null for an empty instance.</param>
        public NodeDefaultRequest(NodeDefaultRequest? nodeDefaultRequest)
            : base(nodeDefaultRequest)
        {
            if (nodeDefaultRequest is not null)
            {
                isDefault = nodeDefaultRequest.isDefault;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeDefaultRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeDefaultRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the answer whether the machine is the default machine.
        /// </summary>
        [JsonIgnore]
        public bool IsDefault => isDefault;
    }
}