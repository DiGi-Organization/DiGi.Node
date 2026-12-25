using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// What the user chose for one action in the mode Custom.
    /// </summary>
    public class NodePermissionChoice : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Action))]
        private readonly NodePermissionAction action;

        [JsonInclude, JsonPropertyName(nameof(Permission))]
        private readonly NodePermission permission;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePermissionChoice"/> class.
        /// </summary>
        /// <param name="action">The action.</param>
        /// <param name="permission">The answer for the action.</param>
        public NodePermissionChoice(NodePermissionAction action, NodePermission permission)
            : base()
        {
            this.action = action;
            this.permission = permission;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePermissionChoice"/> class as a copy of another one.
        /// </summary>
        /// <param name="nodePermissionChoice">The instance to copy.</param>
        public NodePermissionChoice(NodePermissionChoice? nodePermissionChoice)
            : base(nodePermissionChoice)
        {
            if (nodePermissionChoice is not null)
            {
                action = nodePermissionChoice.action;
                permission = nodePermissionChoice.permission;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePermissionChoice"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePermissionChoice(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the action.
        /// </summary>
        [JsonIgnore]
        public NodePermissionAction Action => action;

        /// <summary>
        /// Gets the answer for the action.
        /// </summary>
        [JsonIgnore]
        public NodePermission Permission => permission;
    }
}
