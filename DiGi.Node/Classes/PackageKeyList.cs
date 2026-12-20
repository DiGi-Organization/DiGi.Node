using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// The server keys a tray trusts for user packages. The list itself is signed with the release key; the tray checks that signature and the serial before it uses the list.
    /// </summary>
    public class PackageKeyList : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Serial))]
        private readonly int serial;

        [JsonInclude, JsonPropertyName(nameof(IssuedAt))]
        private readonly DateTimeOffset? issuedAt;

        [JsonInclude, JsonPropertyName(nameof(ValidUntil))]
        private readonly DateTimeOffset? validUntil;

        [JsonInclude, JsonPropertyName(nameof(ServerKeys))]
        private readonly List<PackageKey>? serverKeys;

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageKeyList"/> class.
        /// </summary>
        /// <param name="serial">The serial number; a lower one never replaces a higher one.</param>
        /// <param name="issuedAt">The time the list was issued.</param>
        /// <param name="validUntil">The end of the validity; null means not valid.</param>
        /// <param name="packageKeys">The trusted server keys.</param>
        public PackageKeyList(int serial, DateTimeOffset? issuedAt, DateTimeOffset? validUntil, IEnumerable<PackageKey>? packageKeys)
            : base()
        {
            this.serial = serial;
            this.issuedAt = issuedAt;
            this.validUntil = validUntil;
            serverKeys = Core.Query.CloneAndFilterNulls(packageKeys);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageKeyList"/> class as a copy of another instance.
        /// </summary>
        /// <param name="packageKeyList">The instance to copy, or null for an empty instance.</param>
        public PackageKeyList(PackageKeyList? packageKeyList)
            : base(packageKeyList)
        {
            if (packageKeyList is not null)
            {
                serial = packageKeyList.serial;
                issuedAt = packageKeyList.issuedAt;
                validUntil = packageKeyList.validUntil;
                serverKeys = Core.Query.CloneAndFilterNulls(packageKeyList.serverKeys);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PackageKeyList"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public PackageKeyList(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the serial number; a lower one never replaces a higher one.
        /// </summary>
        [JsonIgnore]
        public int Serial => serial;

        /// <summary>
        /// Gets the time the list was issued.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? IssuedAt => issuedAt;

        /// <summary>
        /// Gets the end of the validity; null means not valid.
        /// </summary>
        [JsonIgnore]
        public DateTimeOffset? ValidUntil => validUntil;

        /// <summary>
        /// Gets the trusted server keys.
        /// </summary>
        [JsonIgnore]
        public List<PackageKey>? ServerKeys => Core.Query.CloneAndFilterNulls(serverKeys);
    }
}
