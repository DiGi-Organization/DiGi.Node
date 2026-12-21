using System;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The failed answer to running a job whose package version is disabled.
    /// </summary>
    public class NodePackageDisabledResult : NodeErrorResult
    {
        [JsonInclude, JsonPropertyName(nameof(PackageId))]
        private readonly Guid? packageId;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackageDisabledResult"/> class.
        /// </summary>
        /// <param name="code">The stable error code.</param>
        /// <param name="message">The text for a person, or null.</param>
        /// <param name="packageId">The newest package version, or null when there is none.</param>
        public NodePackageDisabledResult(string? code, string? message, Guid? packageId)
            : base(code, message)
        {
            this.packageId = packageId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackageDisabledResult"/> class as a copy of another instance.
        /// </summary>
        /// <param name="nodePackageDisabledResult">The instance to copy, or null for an empty instance.</param>
        public NodePackageDisabledResult(NodePackageDisabledResult? nodePackageDisabledResult)
            : base(nodePackageDisabledResult)
        {
            if (nodePackageDisabledResult is not null)
            {
                packageId = nodePackageDisabledResult.packageId;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="NodePackageDisabledResult"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public NodePackageDisabledResult(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the newest package version, or null when there is none.
        /// </summary>
        [JsonIgnore]
        public Guid? PackageId => packageId;
    }
}