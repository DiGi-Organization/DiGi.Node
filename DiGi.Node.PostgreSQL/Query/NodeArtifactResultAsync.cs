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
        /// Gets what is known of a stored artifact. It does not ask whose it is, so the caller has checked that before.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="sha256">The id of the artifact.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The artifact, or null when it is not stored or without a connection.</returns>
        public static async Task<DiGi.Node.Classes.NodeArtifactResult?> NodeArtifactResultAsync(this NpgsqlConnection? npgsqlConnection, string? sha256, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !DiGi.Node.Query.IsSha256(sha256))
            {
                return null;
            }

            await using NpgsqlCommand npgsqlCommand = new($"SELECT * FROM {Constants.TableName.Artifact} WHERE sha256 = @sha256;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256", NpgsqlDbType.Text) { Value = sha256 });

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            return await npgsqlDataReader.ReadAsync(cancellationToken)
                ? new DiGi.Node.Classes.NodeArtifactResult((string)npgsqlDataReader["sha256"], (DiGi.Node.Enums.NodeArtifactKind)(short)npgsqlDataReader["kind"], npgsqlDataReader["type_names"] as string[], npgsqlDataReader["element_count"] as int?, (long)npgsqlDataReader["stored_bytes"], (long)npgsqlDataReader["content_bytes"])
                : null;
        }
    }
}
