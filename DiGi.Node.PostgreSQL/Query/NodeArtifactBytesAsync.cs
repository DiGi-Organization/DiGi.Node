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
        /// Gets the size of all stored artifacts and unfinished uploads of all accounts together (18 §4.6).
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The size in bytes, or null without a connection.</returns>
        public static async Task<long?> NodeArtifactBytesAsync(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT COALESCE((SELECT sum(stored_bytes) FROM {Constants.TableName.Artifact}), 0)::bigint
                     + COALESCE((SELECT sum((p->>'storedBytes')::bigint) FROM {Constants.TableName.ArtifactUpload} u, jsonb_array_elements(u.parts) p WHERE  u.committed_at IS NULL), 0)::bigint;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            return await npgsqlCommand.ExecuteScalarAsync(cancellationToken) as long?;
        }
    }
}
