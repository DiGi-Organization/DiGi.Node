using DiGi.Node.Enums;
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
        /// Stores the delivery token of one claim of a job (the token of D20, 04 §4.2) on the row of <c>node.job</c>, so the upload of the outputs of that claim can be authenticated after its lease is gone.
        /// <para>The token is stored exactly when a <c>complete</c> of that claim by this machine would be taken (04 §4.2): any claim the machine made of the job, while the job is not terminal or expired within the late-result period, unless the operator stopped it, and only while the creator has active access to the machine. A new token replaces the old one. The expiry of the token (<c>delivery_token_expires_at</c>) and the claim it was issued under (<c>delivery_token_claim_id</c>) are stored beside its hash.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="nodeId">The machine that asks; it must have made the claim.</param>
        /// <param name="claimId">The claim that asked for the token.</param>
        /// <param name="deliveryTokenHash">The SHA-256 of the delivery token.</param>
        /// <param name="expiresAt">The time the token expires, or null when no expiry is stored.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the token was stored; false when a result of that claim would not be taken, the creator has no access, or the job is gone; null when the input is invalid, without a connection, or when the tables are missing.</returns>
        public static async Task<bool?> SetNodeJobDeliveryTokenAsync(
            this NpgsqlConnection? npgsqlConnection,
            Guid jobId,
            Guid nodeId,
            Guid claimId,
            string? deliveryTokenHash,
            DateTimeOffset? expiresAt,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || jobId == Guid.Empty || nodeId == Guid.Empty || claimId == Guid.Empty || string.IsNullOrWhiteSpace(deliveryTokenHash))
            {
                return null;
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return null;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.Job} j
                SET delivery_token_hash = @hash, delivery_token_claim_id = @claim_id, delivery_token_expires_at = @expires_at
                FROM {Constants.TableName.JobClaim} c
                WHERE j.id = @id AND c.id = @claim_id AND c.job_id = j.id AND c.node_id = @node_id
                  AND c.reason IS DISTINCT FROM @stopped_by_operator
                  AND (j.status IN ({(int)NodeJobStatus.Queued}, {(int)NodeJobStatus.Claimed}, {(int)NodeJobStatus.Running}, {(int)NodeJobStatus.CancelRequested}, {(int)NodeJobStatus.Interrupted})
                       OR (j.status = {(int)NodeJobStatus.Expired} AND j.finished_at >= now() - @late_result))
                  AND EXISTS (SELECT 1 FROM {Constants.TableName.NodeAccess} a WHERE a.node_id = @node_id AND a.user_id = j.user_id AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL);";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("hash", NpgsqlDbType.Text) { Value = deliveryTokenHash });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("claim_id", NpgsqlDbType.Uuid) { Value = claimId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("expires_at", NpgsqlDbType.TimestampTz) { Value = (object?)expiresAt?.ToUniversalTime() ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("stopped_by_operator", NpgsqlDbType.Smallint) { Value = (short)NodeJobReason.StoppedByOperator });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("late_result", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.LateResult });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
    }
}
