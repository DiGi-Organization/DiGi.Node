using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// What one job of a package reserves.
    /// </summary>
    public class PackageResources : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(MinThreads))]
        private readonly int? minThreads;

        [JsonInclude, JsonPropertyName(nameof(PreferredThreads))]
        private readonly int? preferredThreads;

        [JsonInclude, JsonPropertyName(nameof(Processes))]
        private readonly int? processes;

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageResources"/> class.
        /// </summary>
        /// <param name="minThreads">The lowest number of threads; null means 1.</param>
        /// <param name="preferredThreads">The preferred number of threads; null or 0 means as many as are free.</param>
        /// <param name="processes">The highest number of processes; null means 1.</param>
        public PackageResources(int? minThreads, int? preferredThreads, int? processes)
            : base()
        {
            this.minThreads = minThreads;
            this.preferredThreads = preferredThreads;
            this.processes = processes;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageResources"/> class as a copy of another instance.
        /// </summary>
        /// <param name="packageResources">The instance to copy, or null for an empty instance.</param>
        public PackageResources(PackageResources? packageResources)
            : base(packageResources)
        {
            if (packageResources is not null)
            {
                minThreads = packageResources.minThreads;
                preferredThreads = packageResources.preferredThreads;
                processes = packageResources.processes;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageResources"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public PackageResources(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the lowest number of threads; null means 1.
        /// </summary>
        [JsonIgnore]
        public int? MinThreads => minThreads;

        /// <summary>
        /// Gets the preferred number of threads; null or 0 means as many as are free.
        /// </summary>
        [JsonIgnore]
        public int? PreferredThreads => preferredThreads;

        /// <summary>
        /// Gets the highest number of processes; null means 1.
        /// </summary>
        [JsonIgnore]
        public int? Processes => processes;
    }
}
