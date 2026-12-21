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
        /// <para>The token is bound to the claim that asked: the row is changed only while the given claim is still the job's current claim, and a new token replaces the old one with a plain UPDATE. The row carries the expiry of the token (<c>delivery_token_expires_at</c>) and the claim it was issued under (<c>delivery_token_claim_id</c>) beside its hash, and both are stored here; the current claim column of the row is <c>claim_id</c>.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim that asked for the token; the job must still be on this claim.</param>
        /// <param name="deliveryTokenHash">The SHA-256 of the delivery token.</param>
        /// <param name="expiresAt">The time the token expires, or null when no expiry is stored.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the token was stored; false when the claim is not the current claim of the job, or the job is gone; null when the input is invalid, without a connection, or when the tables are missing.</returns>
        public static async Task<bool?> SetNodeJobDeliveryTokenAsync(this NpgsqlConnection? npgsqlConnection, Guid jobId, Guid claimId, string? deliveryTokenHash, DateTimeOffset? expiresAt, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || jobId == Guid.Empty || claimId == Guid.Empty || string.IsNullOrWhiteSpace(deliveryTokenHash))
            {
                return null;
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return null;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.Job}
                SET delivery_token_hash = @hash, delivery_token_claim_id = @claim_id, delivery_token_expires_at = @expires_at
                WHERE id = @id AND claimed_node_id IS NOT NULL AND claim_id = @claim_id;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("hash", NpgsqlDbType.Text) { Value = deliveryTokenHash });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("claim_id", NpgsqlDbType.Uuid) { Value = claimId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("expires_at", NpgsqlDbType.TimestampTz) { Value = (object?)expiresAt?.ToUniversalTime() ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
    }
}
