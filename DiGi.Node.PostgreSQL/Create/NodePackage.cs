using Npgsql;
using System;
using System.Text.Json.Nodes;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Reads a package from a row that holds the columns <c>id</c>, <c>sha256</c>, <c>manifest</c>, <c>created_at</c> and <c>disabled_at</c> of the package table.
        /// <para>The manifest comes from the <c>jsonb</c> column, which is for reading only: the signed bytes are those of <c>manifest_bytes</c>.</para>
        /// </summary>
        /// <param name="npgsqlDataReader">The reader positioned on the row.</param>
        /// <returns>The package, or null when there is no reader.</returns>
        public static DiGi.Node.Classes.NodePackage? NodePackage(this NpgsqlDataReader? npgsqlDataReader)
        {
            if (npgsqlDataReader is null)
            {
                return null;
            }

            string? manifestText = npgsqlDataReader["manifest"] as string;
            DiGi.Node.Classes.PackageManifest? packageManifest = manifestText is null ? null : new DiGi.Node.Classes.PackageManifest(JsonNode.Parse(manifestText) as JsonObject);

            return new DiGi.Node.Classes.NodePackage(
                (Guid)npgsqlDataReader["id"],
                npgsqlDataReader["sha256"] as string,
                packageManifest,
                npgsqlDataReader["created_at"] is DateTime createdAt ? new DateTimeOffset(createdAt) : null,
                npgsqlDataReader["disabled_at"] is DateTime disabledAt ? new DateTimeOffset(disabledAt) : null);
        }
    }
}
