using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets what an account has stored: its artifacts, its unfinished uploads and what its running workflows reserved (18 §4.3). An artifact whose time is over does not count, although the sweep may not have deleted it yet.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The usage, or null without a connection.</returns>
        public static async Task<NodeArtifactUsage?> NodeArtifactUsageAsync(this NpgsqlConnection? npgsqlConnection, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT
                    COALESCE((SELECT sum(a.stored_bytes) FROM {Constants.TableName.ArtifactReference} r JOIN {Constants.TableName.Artifact} a ON a.sha256 = r.sha256
                              WHERE r.owner_user_id = @user_id AND (r.pinned OR r.expires_at IS NULL OR r.expires_at > now())), 0)::bigint AS reference_bytes,
                    COALESCE((SELECT sum((p->>'storedBytes')::bigint) FROM {Constants.TableName.ArtifactUpload} u, jsonb_array_elements(u.parts) p WHERE u.user_id = @user_id AND u.committed_at IS NULL), 0)::bigint AS upload_bytes,
                    COALESCE((SELECT sum(w.reserved_bytes) FROM {Constants.TableName.Workflow} w WHERE w.owner_user_id = @user_id AND w.status < 10 AND w.status <> 6), 0)::bigint AS reserved_bytes,
                    (SELECT count(*) FROM {Constants.TableName.ArtifactUpload} u WHERE u.user_id = @user_id AND u.committed_at IS NULL)::integer AS upload_count;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            await npgsqlDataReader.ReadAsync(cancellationToken);
            return new NodeArtifactUsage((long)npgsqlDataReader["reference_bytes"], (long)npgsqlDataReader["upload_bytes"], (long)npgsqlDataReader["reserved_bytes"], (int)npgsqlDataReader["upload_count"]);
        }
    }
}
