using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// How often a package may run. The server caps the attempts by trust level.
    /// </summary>
    public class PackageExecution : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Idempotent))]
        private readonly bool idempotent;

        [JsonInclude, JsonPropertyName(nameof(Deterministic))]
        private readonly bool deterministic;

        [JsonInclude, JsonPropertyName(nameof(MaxAttempts))]
        private readonly int maxAttempts;

        [JsonInclude, JsonPropertyName(nameof(Checkpoints))]
        private readonly bool checkpoints;

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageExecution"/> class.
        /// </summary>
        /// <param name="idempotent">The promise that running the job twice gives the same stored state.</param>
        /// <param name="deterministic">The promise that the same input gives the same output.</param>
        /// <param name="maxAttempts">The number of claims the package asks for.</param>
        /// <param name="checkpoints">The answer whether the package saves checkpoints.</param>
        public PackageExecution(bool idempotent, bool deterministic, int maxAttempts, bool checkpoints)
            : base()
        {
            this.idempotent = idempotent;
            this.deterministic = deterministic;
            this.maxAttempts = maxAttempts;
            this.checkpoints = checkpoints;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageExecution"/> class as a copy of another instance.
        /// </summary>
        /// <param name="packageExecution">The instance to copy, or null for an empty instance.</param>
        public PackageExecution(PackageExecution? packageExecution)
            : base(packageExecution)
        {
            if (packageExecution is not null)
            {
                idempotent = packageExecution.idempotent;
                deterministic = packageExecution.deterministic;
                maxAttempts = packageExecution.maxAttempts;
                checkpoints = packageExecution.checkpoints;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageExecution"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public PackageExecution(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the promise that running the job twice gives the same stored state.
        /// </summary>
        [JsonIgnore]
        public bool Idempotent => idempotent;

        /// <summary>
        /// Gets the promise that the same input gives the same output.
        /// </summary>
        [JsonIgnore]
        public bool Deterministic => deterministic;

        /// <summary>
        /// Gets the number of claims the package asks for.
        /// </summary>
        [JsonIgnore]
        public int MaxAttempts => maxAttempts;

        /// <summary>
        /// Gets the answer whether the package saves checkpoints.
        /// </summary>
        [JsonIgnore]
        public bool Checkpoints => checkpoints;
    }
}
