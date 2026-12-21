using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// An account of the DiGi platform as DiGi.Node sees it. The email is a copy for display and mail only, never used to compare accounts.
    /// </summary>
    public class NodeUser : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(UserId))]
        private readonly int userId;

        [JsonInclude, JsonPropertyName(nameof(Email))]
        private readonly string? email;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUser"/> class.
        /// </summary>
        /// <param name="userId">The users.id of the account.</param>
        /// <param name="email">The email of the account, for display and mail only.</param>
        public NodeUser(int userId, string? email)
            : base()
        {
            this.userId = userId;
            this.email = email;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUser"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeUser">The instance to copy, or null for an empty instance.</param>
        public NodeUser(NodeUser? nodeUser)
            : base(nodeUser)
        {
            if (nodeUser is not null)
            {
                userId = nodeUser.userId;
                email = nodeUser.email;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUser"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeUser(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the users.id of the account.
        /// </summary>
        [JsonIgnore]
        public int UserId => userId;

        /// <summary>
        /// Gets the email of the account, a copy for display and mail only.
        /// </summary>
        [JsonIgnore]
        public string? Email => email;
    }
}