using Npgsql;
using System;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Builds the contract <see cref="DiGi.Node.Classes.NodePairing"/> from the current row of <c>SELECT * FROM node.pairing</c>.
        /// </summary>
        /// <param name="npgsqlDataReader">The reader positioned on the row, or null.</param>
        /// <returns>The contract of the current row, or null without a reader.</returns>
        public static DiGi.Node.Classes.NodePairing? NodePairing(this NpgsqlDataReader? npgsqlDataReader)
        {
            if (npgsqlDataReader is null)
            {
                return null;
            }

            string? hardwareText = npgsqlDataReader["hardware"] as string;

            DiGi.Node.Classes.NodeSpecification? nodeSpecification = hardwareText is not null
                ? new DiGi.Node.Classes.NodeSpecification(System.Text.Json.Nodes.JsonNode.Parse(hardwareText) as System.Text.Json.Nodes.JsonObject)
                : null;

            return new DiGi.Node.Classes.NodePairing(
                (string)npgsqlDataReader["device_code_hash"],
                (string)npgsqlDataReader["user_code"],
                (string)npgsqlDataReader["machine_name"],
                npgsqlDataReader["os_version"] as string,
                npgsqlDataReader["app_version"] as string,
                nodeSpecification,
                npgsqlDataReader["request_ip_country"] as string,
                (string)npgsqlDataReader["public_key"],
                (DiGi.Node.Enums.NodeKeyKind)(short)npgsqlDataReader["key_kind"],
                new DateTimeOffset((DateTime)npgsqlDataReader["expires_at"]),
                npgsqlDataReader["approved_user_id"] as int?,
                npgsqlDataReader["approved_email"] as string,
                npgsqlDataReader["approved_name"] as string,
                npgsqlDataReader["node_id"] as Guid?,
                npgsqlDataReader["token_issued_at"] is DateTime tokenIssuedAtDateTime ? new DateTimeOffset(tokenIssuedAtDateTime) : null);
        }
    }
}
