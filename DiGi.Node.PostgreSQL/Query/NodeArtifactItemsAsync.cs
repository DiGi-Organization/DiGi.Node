using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads what a workflow must know of artifacts. Only those the account has a reference for are found; an id of another account looks like no artifact.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userId">The account.</param>
        /// <param name="sha256s">The ids of the artifacts.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The artifacts found, by their ids, or null without a connection.</returns>
        public static async Task<Dictionary<string, NodeArtifactItem>?> NodeArtifactItemsAsync(this NpgsqlConnection? npgsqlConnection, int userId, IEnumerable<string>? sha256s, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            Dictionary<string, NodeArtifactItem> result = new(StringComparer.Ordinal);

            string[] sha256s_Distinct = [.. (sha256s ?? []).Distinct(StringComparer.Ordinal)];
            if (sha256s_Distinct.Length == 0)
            {
                return result;
            }

            string commandText = $@"
                SELECT a.sha256, a.kind, a.type_names, a.element_count, r.media_type, r.file_name
                FROM {Constants.TableName.ArtifactReference} r JOIN {Constants.TableName.Artifact} a ON a.sha256 = r.sha256
                WHERE r.owner_user_id = @user_id AND r.sha256 = ANY (@sha256s) AND (r.pinned OR r.expires_at IS NULL OR r.expires_at > now());";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256s", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = sha256s_Distinct });

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            while (await npgsqlDataReader.ReadAsync(cancellationToken))
            {
                string sha256 = (string)npgsqlDataReader["sha256"];
                result[sha256] = new NodeArtifactItem(sha256, (NodeArtifactKind)(short)npgsqlDataReader["kind"], npgsqlDataReader["type_names"] as string[], npgsqlDataReader["element_count"] as int?, npgsqlDataReader["media_type"] as string, npgsqlDataReader["file_name"] as string);
            }

            return result;
        }
    }
}
