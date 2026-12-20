using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One graphics adapter of a machine. A value the tray could not read is null and never passes a requirement.
    /// </summary>
    public class GpuSpecification : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Name))]
        private readonly string? name;

        [JsonInclude, JsonPropertyName(nameof(Vendor))]
        private readonly string? vendor;

        [JsonInclude, JsonPropertyName(nameof(DedicatedMemoryMiB))]
        private readonly int? dedicatedMemoryMiB;

        [JsonInclude, JsonPropertyName(nameof(Direct3D12))]
        private readonly bool? direct3D12;

        /// <summary>
        /// Initializes a new instance of the <see cref="GpuSpecification"/> class.
        /// </summary>
        /// <param name="name">The name of the adapter.</param>
        /// <param name="vendor">The vendor of the adapter.</param>
        /// <param name="dedicatedMemoryMiB">The dedicated memory in MiB.</param>
        /// <param name="direct3D12">The answer whether a Direct3D 12 device can be created on the adapter.</param>
        public GpuSpecification(string? name, string? vendor, int? dedicatedMemoryMiB, bool? direct3D12)
            : base()
        {
            this.name = name;
            this.vendor = vendor;
            this.dedicatedMemoryMiB = dedicatedMemoryMiB;
            this.direct3D12 = direct3D12;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GpuSpecification"/> class as a copy of another instance.
        /// </summary>
        /// <param name="gpuSpecification">The instance to copy, or null for an empty instance.</param>
        public GpuSpecification(GpuSpecification? gpuSpecification)
            : base(gpuSpecification)
        {
            if (gpuSpecification is not null)
            {
                name = gpuSpecification.name;
                vendor = gpuSpecification.vendor;
                dedicatedMemoryMiB = gpuSpecification.dedicatedMemoryMiB;
                direct3D12 = gpuSpecification.direct3D12;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GpuSpecification"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public GpuSpecification(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the name of the adapter.
        /// </summary>
        [JsonIgnore]
        public string? Name => name;

        /// <summary>
        /// Gets the vendor of the adapter.
        /// </summary>
        [JsonIgnore]
        public string? Vendor => vendor;

        /// <summary>
        /// Gets the dedicated memory in MiB.
        /// </summary>
        [JsonIgnore]
        public int? DedicatedMemoryMiB => dedicatedMemoryMiB;

        /// <summary>
        /// Gets the answer whether a Direct3D 12 device can be created on the adapter.
        /// </summary>
        [JsonIgnore]
        public bool? Direct3D12 => direct3D12;
    }
}
