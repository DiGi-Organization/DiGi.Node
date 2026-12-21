using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Renews the job token of a running job: a new secret replaces the old one (04 §4.2).
        /// <para>Only for the claim that holds the job now, so a token of an interrupted or moved job never renews. The row has no job-token expiry column: the token is valid while the claim and its lease are, and its 15 minutes travel in the answer.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim that holds it.</param>
        /// <param name="jobTokenHash">The SHA-256 of the new token.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when it was renewed, false when the claim is not the job's current one, or null without a connection or tables.</returns>
        public static async Task<bool?> RenewNodeJobTokenAsync(this NpgsqlConnection? npgsqlConnection, Guid jobId, Guid claimId, string? jobTokenHash, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            if (jobId == Guid.Empty || claimId == Guid.Empty || string.IsNullOrWhiteSpace(jobTokenHash))
            {
                return false;
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return null;
            }

            await using NpgsqlCommand npgsqlCommand = new($@"
                UPDATE {Constants.TableName.Job}
                SET job_token_hash = @job_token_hash
                WHERE id = @id AND claim_id = @claim_id;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_token_hash", NpgsqlDbType.Text) { Value = jobTokenHash });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("claim_id", NpgsqlDbType.Uuid) { Value = claimId });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
    }
}
