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
        /// Gets an artifact an account may download: one it has a reference of its own for (18 §4.3).
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The artifact, or null when the account has no reference for it or its time is over, whether or not the artifact exists; null without a connection.</returns>
        public static async Task<NodeArtifactFile?> NodeArtifactFileAsync(this NpgsqlConnection? npgsqlConnection, string? sha256, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !DiGi.Node.Query.IsSha256(sha256))
            {
                return null;
            }

            string commandText = $@"
                SELECT a.sha256, a.stored_sha256, r.file_name
                FROM {Constants.TableName.ArtifactReference} r JOIN {Constants.TableName.Artifact} a ON a.sha256 = r.sha256
                WHERE r.owner_user_id = @user_id AND r.sha256 = @sha256 AND (r.pinned OR r.expires_at IS NULL OR r.expires_at > now());";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256", NpgsqlDbType.Text) { Value = sha256 });

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            return await npgsqlDataReader.ReadAsync(cancellationToken) ? new NodeArtifactFile((string)npgsqlDataReader["sha256"], (string)npgsqlDataReader["stored_sha256"], npgsqlDataReader["file_name"] as string) : null;
        }
    }
}
