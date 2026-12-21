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
        /// Gets the job a live delivery token belongs to (the token of D20, 04 §4.2), read from the row of <c>node.job</c> the hash matches.
        /// <para>The hash matches the row, the claim the token was issued under is a claim of this job whose result would still be taken, the creator has active access to the machine of that claim, and the token has not expired. The claim need not be the current one: a job that moved on still takes the result of an earlier claim (04 §4.2). A stored null expiry counts as no expiry.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="deliveryTokenHash">The SHA-256 of the delivery token.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The job the token belongs to, or null when the token is unknown, expired or no longer bound to the claim of the job, when the hash is blank, when the table is missing, or without a connection.</returns>
        public static async Task<DiGi.Node.Classes.NodeJob?> NodeJobByDeliveryTokenAsync(this NpgsqlConnection? npgsqlConnection, string? deliveryTokenHash, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(deliveryTokenHash))
            {
                return null;
            }

            string commandText = $@"
                SELECT j.* FROM {Constants.TableName.Job} j
                JOIN {Constants.TableName.JobClaim} c ON c.id = j.delivery_token_claim_id AND c.job_id = j.id
                WHERE j.delivery_token_hash = @hash
                  AND (j.delivery_token_expires_at IS NULL OR j.delivery_token_expires_at > now())
                  AND (j.status IN ({(int)DiGi.Node.Enums.NodeJobStatus.Queued}, {(int)DiGi.Node.Enums.NodeJobStatus.Claimed}, {(int)DiGi.Node.Enums.NodeJobStatus.Running}, {(int)DiGi.Node.Enums.NodeJobStatus.CancelRequested}, {(int)DiGi.Node.Enums.NodeJobStatus.Interrupted})
                       OR (j.status = {(int)DiGi.Node.Enums.NodeJobStatus.Expired} AND j.finished_at >= now() - @late_result))
                  AND EXISTS (SELECT 1 FROM {Constants.TableName.NodeAccess} a WHERE a.node_id = c.node_id AND a.user_id = j.user_id AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL);";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("hash", NpgsqlDbType.Text) { Value = deliveryTokenHash });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("late_result", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.LateResult });

            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                return await npgsqlDataReader.ReadAsync(cancellationToken) ? npgsqlDataReader.NodeJob() : null;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }
    }
}
