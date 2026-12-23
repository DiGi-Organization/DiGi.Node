using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Reads an upload from a row of <c>node.artifact_upload</c>.
        /// </summary>
        /// <param name="npgsqlDataReader">The reader positioned on the row.</param>
        /// <returns>The upload, or null when there is no reader.</returns>
        public static NodeArtifactUpload? NodeArtifactUpload(this NpgsqlDataReader? npgsqlDataReader)
        {
            if (npgsqlDataReader is null)
            {
                return null;
            }

            List<NodeArtifactPart> nodeArtifactParts = [];
            foreach (JsonNode? jsonNode in JsonNode.Parse((string)npgsqlDataReader["parts"]) as JsonArray ?? [])
            {
                if (jsonNode is JsonObject jsonObject)
                {
                    nodeArtifactParts.Add(new NodeArtifactPart((int)jsonObject["number"]!, (long)jsonObject["storedBytes"]!, (long)jsonObject["contentBytes"]!, (string?)jsonObject["sha256"]));
                }
            }

            return new NodeArtifactUpload(
                (Guid)npgsqlDataReader["id"],
                (int)npgsqlDataReader["user_id"],
                npgsqlDataReader["job_id"] as Guid?,
                npgsqlDataReader["claim_id"] as Guid?,
                npgsqlDataReader["output_name"] as string,
                npgsqlDataReader["media_type"] as string,
                npgsqlDataReader["file_name"] as string,
                (DiGi.Node.Enums.NodeArtifactKind)(short)npgsqlDataReader["kind"],
                (string)npgsqlDataReader["sha256"],
                [.. nodeArtifactParts.OrderBy(x => x.Number)],
                npgsqlDataReader["committed_at"] is DateTime);
        }
    }
}
