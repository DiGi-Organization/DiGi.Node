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
        /// Gets the size of everything one claim of a job uploaded so far, to hold it to <c>limits.outputMiB</c> of its package. An artifact given under two outputs counts once.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="claimId">The claim.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The size in bytes, 0 for no claim or without a connection.</returns>
        public static async Task<long> NodeJobOutputBytesAsync(this NpgsqlConnection? npgsqlConnection, Guid? claimId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || claimId is null)
            {
                return 0;
            }

            string commandText = $@"
                SELECT COALESCE((SELECT sum(a.stored_bytes) FROM {Constants.TableName.Artifact} a
                                 WHERE a.sha256 IN (SELECT u.sha256 FROM {Constants.TableName.ArtifactUpload} u WHERE u.claim_id = @claim_id AND u.committed_at IS NOT NULL)), 0)::bigint
                     + COALESCE((SELECT sum((p->>'storedBytes')::bigint) FROM {Constants.TableName.ArtifactUpload} u, jsonb_array_elements(u.parts) p WHERE u.claim_id = @claim_id AND u.committed_at IS NULL), 0)::bigint;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("claim_id", NpgsqlDbType.Uuid) { Value = claimId });
            return await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is long result ? result : 0;
        }
    }
}
