using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Whether a job that needed more memory than it had can be run again with more (25 §2, D126).
    /// </summary>
    public class NodeMemoryRerun : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(MemoryMiB))]
        private readonly int memoryMiB;

        [JsonInclude, JsonPropertyName(nameof(IsPossible))]
        private readonly bool isPossible;

        [JsonInclude, JsonPropertyName(nameof(Message))]
        private readonly string? message;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMemoryRerun"/> class.
        /// </summary>
        /// <param name="memoryMiB">The memory limit of the next run in MiB, or the limit it had when it cannot have more.</param>
        /// <param name="isPossible">True when one of the account's machines can give that much.</param>
        /// <param name="message">What is missing, or null when it is possible.</param>
        public NodeMemoryRerun(int memoryMiB, bool isPossible, string? message)
            : base()
        {
            this.memoryMiB = memoryMiB;
            this.isPossible = isPossible;
            this.message = message;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMemoryRerun"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeMemoryRerun">The instance to copy, or null for an empty instance.</param>
        public NodeMemoryRerun(NodeMemoryRerun? nodeMemoryRerun)
            : base(nodeMemoryRerun)
        {
            if (nodeMemoryRerun is not null)
            {
                memoryMiB = nodeMemoryRerun.memoryMiB;
                isPossible = nodeMemoryRerun.isPossible;
                message = nodeMemoryRerun.message;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMemoryRerun"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeMemoryRerun(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the memory limit of the next run in MiB, or the limit it had when it cannot have more.
        /// </summary>
        [JsonIgnore]
        public int MemoryMiB => memoryMiB;

        /// <summary>
        /// Gets whether one of the account's machines can give that much.
        /// </summary>
        [JsonIgnore]
        public bool IsPossible => isPossible;

        /// <summary>
        /// Gets what is missing, or null when it is possible.
        /// </summary>
        [JsonIgnore]
        public string? Message => message;
    }
}
