using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One file of a package.
    /// </summary>
    public class PackageFile : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Path))]
        private readonly string? path;

        [JsonInclude, JsonPropertyName(nameof(Sha256))]
        private readonly string? sha256;

        [JsonInclude, JsonPropertyName(nameof(Size))]
        private readonly long size;

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageFile"/> class.
        /// </summary>
        /// <param name="path">The relative path inside the package, with forward slashes.</param>
        /// <param name="sha256">The SHA-256 of the file as 64 lowercase hexadecimal digits.</param>
        /// <param name="size">The size of the file in bytes.</param>
        public PackageFile(string? path, string? sha256, long size)
            : base()
        {
            this.path = path;
            this.sha256 = sha256;
            this.size = size;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageFile"/> class as a copy of another instance.
        /// </summary>
        /// <param name="packageFile">The instance to copy, or null for an empty instance.</param>
        public PackageFile(PackageFile? packageFile)
            : base(packageFile)
        {
            if (packageFile is not null)
            {
                path = packageFile.path;
                sha256 = packageFile.sha256;
                size = packageFile.size;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageFile"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public PackageFile(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the relative path inside the package, with forward slashes.
        /// </summary>
        [JsonIgnore]
        public string? Path => path;

        /// <summary>
        /// Gets the SHA-256 of the file as 64 lowercase hexadecimal digits.
        /// </summary>
        [JsonIgnore]
        public string? Sha256 => sha256;

        /// <summary>
        /// Gets the size of the file in bytes.
        /// </summary>
        [JsonIgnore]
        public long Size => size;
    }
}
