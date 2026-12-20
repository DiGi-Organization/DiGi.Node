using DiGi.Core.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The answer whether a package may be loaded.
    /// <para>Only <see cref="Verified"/> opens anything: an empty or unreadable result is a refusal.</para>
    /// </summary>
    public class PackageVerificationResult : SerializableResult, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Verified))]
        private readonly bool verified;

        [JsonInclude, JsonPropertyName(nameof(Reason))]
        private readonly NodeJobReason reason;

        [JsonInclude, JsonPropertyName(nameof(Message))]
        private readonly string? message;

        [JsonInclude, JsonPropertyName(nameof(PackageManifest))]
        private readonly PackageManifest? packageManifest;

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageVerificationResult"/> class.
        /// </summary>
        /// <param name="verified">The answer whether every check passed.</param>
        /// <param name="nodeJobReason">The reason the job fails with: <see cref="NodeJobReason.PackageRejected"/>, or <see cref="NodeJobReason.Undefined"/> when verified.</param>
        /// <param name="message">The failed check, or null when verified.</param>
        /// <param name="packageManifest">The verified manifest, or null when rejected.</param>
        public PackageVerificationResult(bool verified, NodeJobReason nodeJobReason, string? message, PackageManifest? packageManifest)
            : base()
        {
            this.verified = verified;
            reason = nodeJobReason;
            this.message = message;
            this.packageManifest = Core.Query.Clone(packageManifest);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageVerificationResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="packageVerificationResult">The instance to copy, or null for an empty instance.</param>
        public PackageVerificationResult(PackageVerificationResult? packageVerificationResult)
            : base(packageVerificationResult)
        {
            if (packageVerificationResult is not null)
            {
                verified = packageVerificationResult.verified;
                reason = packageVerificationResult.reason;
                message = packageVerificationResult.message;
                packageManifest = Core.Query.Clone(packageVerificationResult.packageManifest);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageVerificationResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public PackageVerificationResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the answer whether every check passed.
        /// </summary>
        [JsonIgnore]
        public bool Verified => verified;

        /// <summary>
        /// Gets the reason the job fails with: <see cref="NodeJobReason.PackageRejected"/>, or <see cref="NodeJobReason.Undefined"/> when verified.
        /// </summary>
        [JsonIgnore]
        public NodeJobReason Reason => reason;

        /// <summary>
        /// Gets the failed check, or null when verified.
        /// </summary>
        [JsonIgnore]
        public string? Message => message;

        /// <summary>
        /// Gets the verified manifest, or null when rejected.
        /// </summary>
        [JsonIgnore]
        public PackageManifest? PackageManifest => Core.Query.Clone(packageManifest);
    }
}
