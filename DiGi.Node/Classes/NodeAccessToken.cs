using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// An active personal access token with a node scope, as the user directory tells it. It holds no secret.
    /// </summary>
    public class NodeAccessToken : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Id))]
        private readonly Guid id;

        [JsonInclude, JsonPropertyName(nameof(UserId))]
        private readonly int userId;

        [JsonInclude, JsonPropertyName(nameof(Email))]
        private readonly string? email;

        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(Scope))]
        private readonly string? scope;

        [JsonInclude, JsonPropertyName(nameof(CreatedAt))]
        private readonly DateTimeOffset createdAt;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAccessToken"/> class.
        /// </summary>
        /// <param name="id">The identifier of the token.</param>
        /// <param name="userId">The identifier of its owner.</param>
        /// <param name="email">The email of its owner.</param>
        /// <param name="name">The name its owner gave it.</param>
        /// <param name="scope">Its scope.</param>
        /// <param name="createdAt">The moment it was created.</param>
        public NodeAccessToken(Guid id, int userId, string? email, string? name, string? scope, DateTimeOffset createdAt)
            : base()
        {
            this.id = id;
            this.userId = userId;
            this.email = email;
            this.name = name;
            this.scope = scope;
            this.createdAt = createdAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAccessToken"/> class as a copy of another one.
        /// </summary>
        /// <param name="nodeAccessToken">The instance to copy.</param>
        public NodeAccessToken(NodeAccessToken? nodeAccessToken)
            : base(nodeAccessToken)
        {
            if (nodeAccessToken is not null)
            {
                id = nodeAccessToken.id;
                userId = nodeAccessToken.userId;
                email = nodeAccessToken.email;
                name = nodeAccessToken.name;
                scope = nodeAccessToken.scope;
                createdAt = nodeAccessToken.createdAt;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAccessToken"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeAccessToken(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the identifier of the token.
        /// </summary>
        [JsonIgnore]
        public Guid Id => id;

        /// <summary>
        /// Gets the identifier of its owner.
        /// </summary>
        [JsonIgnore]
        public int UserId => userId;

        /// <summary>
        /// Gets the email of its owner.
        /// </summary>
        [JsonIgnore]
        public string? Email => email;

        /// <summary>
        /// Gets the name its owner gave it.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets its scope.
        /// </summary>
        [JsonIgnore]
        public string? Scope => scope;

        /// <summary>
        /// Gets the moment it was created.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset CreatedAt => createdAt;
    }
}
