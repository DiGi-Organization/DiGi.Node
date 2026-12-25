using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Runs an ended job again.
    /// </summary>
    public class NodeJobRerunRequest : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(PackageId))]
        private readonly Guid? packageId;

        [JsonInclude, JsonPropertyName(nameof(RequestId))]
        private readonly Guid? requestId;

        [JsonInclude, JsonPropertyName(nameof(MemoryLimitMiB))]
        private readonly int? memoryLimitMiB;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobRerunRequest"/> class.
        /// </summary>
        /// <param name="packageId">Another package version to run, or null for the same one.</param>
        /// <param name="requestId">An id of the request; a repeat answers the job it already created.</param>
        /// <param name="memoryLimitMiB">A raised memory limit in MiB, within what the signed manifest of the script allows, or null.</param>
        public NodeJobRerunRequest(Guid? packageId, Guid? requestId, int? memoryLimitMiB = null)
            : base()
        {
            this.packageId = packageId;
            this.requestId = requestId;
            this.memoryLimitMiB = memoryLimitMiB;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobRerunRequest"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodeJobRerunRequest">The instance to copy, or null for an empty instance.</param>
        public NodeJobRerunRequest(NodeJobRerunRequest? nodeJobRerunRequest)
            : base(nodeJobRerunRequest)
        {
            if (nodeJobRerunRequest is not null)
            {
                packageId = nodeJobRerunRequest.packageId;
                requestId = nodeJobRerunRequest.requestId;
                memoryLimitMiB = nodeJobRerunRequest.memoryLimitMiB;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobRerunRequest"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodeJobRerunRequest(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets another package version to run, or null for the same one.
        /// </summary>
        [JsonIgnore]
        public Guid? PackageId => packageId;

        /// <summary>
        /// Gets an id of the request; a repeat answers the job it already created.
        /// </summary>
        [JsonIgnore]
        public Guid? RequestId => requestId;

        /// <summary>
        /// Gets a raised memory limit in MiB, or null for the limit the job had.
        /// </summary>
        [JsonIgnore]
        public int? MemoryLimitMiB => memoryLimitMiB;
    }
}