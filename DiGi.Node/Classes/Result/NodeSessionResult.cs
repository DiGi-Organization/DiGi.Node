using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// A session of a machine.
    /// </summary>
    public class NodeSessionResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(SessionToken))]
        private readonly string? sessionToken;

        [JsonInclude, JsonPropertyName(nameof(ExpiresIn))]
        private readonly int expiresIn;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSessionResult"/> class.
        /// </summary>
        /// <param name="sessionToken">The token of the session.</param>
        /// <param name="expiresIn">The number of seconds it stays valid.</param>
        public NodeSessionResult(string? sessionToken, int expiresIn)
            : base()
        {
            this.sessionToken = sessionToken;
            this.expiresIn = expiresIn;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSessionResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeSessionResult">The instance to copy, or null for an empty instance.</param>
        public NodeSessionResult(NodeSessionResult? nodeSessionResult)
            : base(nodeSessionResult)
        {
            if (nodeSessionResult is not null)
            {
                sessionToken = nodeSessionResult.sessionToken;
                expiresIn = nodeSessionResult.expiresIn;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSessionResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeSessionResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the token of the session.
        /// </summary>
        [JsonIgnore]
        public string? SessionToken => sessionToken;

        /// <summary>
        /// Gets the number of seconds it stays valid.
        /// </summary>
        [JsonIgnore]
        public int ExpiresIn => expiresIn;
    }
}