using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The body of a failed answer of the DiGi Node web API.
    /// </summary>
    public class NodeErrorResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Code))]
        private readonly string? code;

        [JsonInclude, JsonPropertyName(nameof(Message))]
        private readonly string? message;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeErrorResult"/> class.
        /// </summary>
        /// <param name="code">The stable error code.</param>
        /// <param name="message">The text for a person, or null.</param>
        public NodeErrorResult(string? code, string? message)
            : base()
        {
            this.code = code;
            this.message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeErrorResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeErrorResult">The instance to copy, or null for an empty instance.</param>
        public NodeErrorResult(NodeErrorResult? nodeErrorResult)
            : base(nodeErrorResult)
        {
            if (nodeErrorResult is not null)
            {
                code = nodeErrorResult.code;
                message = nodeErrorResult.message;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeErrorResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeErrorResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the stable error code.
        /// </summary>
        [JsonIgnore]
        public string? Code => code;

        /// <summary>
        /// Gets the text for a person, or null.
        /// </summary>
        [JsonIgnore]
        public string? Message => message;
    }
}