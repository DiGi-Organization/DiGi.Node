using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// A challenge a machine signs to get a session.
    /// </summary>
    public class NodeSessionChallengeResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Challenge))]
        private readonly string? challenge;

        [JsonInclude, JsonPropertyName(nameof(ExpiresIn))]
        private readonly int expiresIn;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSessionChallengeResult"/> class.
        /// </summary>
        /// <param name="challenge">The challenge, usable once.</param>
        /// <param name="expiresIn">The number of seconds it stays valid.</param>
        public NodeSessionChallengeResult(string? challenge, int expiresIn)
            : base()
        {
            this.challenge = challenge;
            this.expiresIn = expiresIn;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSessionChallengeResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeSessionChallengeResult">The instance to copy, or null for an empty instance.</param>
        public NodeSessionChallengeResult(NodeSessionChallengeResult? nodeSessionChallengeResult)
            : base(nodeSessionChallengeResult)
        {
            if (nodeSessionChallengeResult is not null)
            {
                challenge = nodeSessionChallengeResult.challenge;
                expiresIn = nodeSessionChallengeResult.expiresIn;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSessionChallengeResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeSessionChallengeResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the challenge, usable once.
        /// </summary>
        [JsonIgnore]
        public string? Challenge => challenge;

        /// <summary>
        /// Gets the number of seconds it stays valid.
        /// </summary>
        [JsonIgnore]
        public int ExpiresIn => expiresIn;
    }
}