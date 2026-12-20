using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// What a task package returns.
    /// </summary>
    public class NodeTaskResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Succeeded))]
        private readonly bool succeeded;

        [JsonInclude, JsonPropertyName(nameof(ResultJson))]
        private readonly string? resultJson;

        [JsonInclude, JsonPropertyName(nameof(Message))]
        private readonly string? message;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeTaskResult"/> class.
        /// </summary>
        /// <param name="succeeded">The answer whether the task succeeded.</param>
        /// <param name="resultJson">The result as JSON text.</param>
        /// <param name="message">The message for the user, for example why the task failed.</param>
        public NodeTaskResult(bool succeeded, string? resultJson, string? message)
            : base()
        {
            this.succeeded = succeeded;
            this.resultJson = resultJson;
            this.message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeTaskResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeTaskResult">The instance to copy, or null for an empty instance.</param>
        public NodeTaskResult(NodeTaskResult? nodeTaskResult)
            : base(nodeTaskResult)
        {
            if (nodeTaskResult is not null)
            {
                succeeded = nodeTaskResult.succeeded;
                resultJson = nodeTaskResult.resultJson;
                message = nodeTaskResult.message;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeTaskResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeTaskResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the answer whether the task succeeded.
        /// </summary>
        [JsonIgnore]
        public bool Succeeded => succeeded;

        /// <summary>
        /// Gets the result as JSON text.
        /// </summary>
        [JsonIgnore]
        public string? ResultJson => resultJson;

        /// <summary>
        /// Gets the message for the user, for example why the task failed.
        /// </summary>
        [JsonIgnore]
        public string? Message => message;
    }
}
