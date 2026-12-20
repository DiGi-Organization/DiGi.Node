using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// Where the worker starts a package.
    /// </summary>
    public class PackageEntryPoint : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Assembly))]
        private readonly string? assembly;

        [JsonInclude, JsonPropertyName(nameof(Type))]
        private readonly string? type;

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageEntryPoint"/> class.
        /// </summary>
        /// <param name="assembly">The file name of the assembly in the lib folder of the package.</param>
        /// <param name="type">The full name of the type.</param>
        public PackageEntryPoint(string? assembly, string? type)
            : base()
        {
            this.assembly = assembly;
            this.type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageEntryPoint"/> class as a copy of another instance.
        /// </summary>
        /// <param name="packageEntryPoint">The instance to copy, or null for an empty instance.</param>
        public PackageEntryPoint(PackageEntryPoint? packageEntryPoint)
            : base(packageEntryPoint)
        {
            if (packageEntryPoint is not null)
            {
                assembly = packageEntryPoint.assembly;
                type = packageEntryPoint.type;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageEntryPoint"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public PackageEntryPoint(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the file name of the assembly in the lib folder of the package.
        /// </summary>
        [JsonIgnore]
        public string? Assembly => assembly;

        /// <summary>
        /// Gets the full name of the type.
        /// </summary>
        [JsonIgnore]
        public string? Type => type;
    }
}
