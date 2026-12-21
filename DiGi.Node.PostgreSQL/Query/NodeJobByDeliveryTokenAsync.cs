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
        /// <para>The rule is deliberately simple: the hash matches the row, the claim the token was issued under is still the job's current claim, and the token has not expired. A claim that ends (a new claim, a resume) leaves <c>delivery_token_claim_id</c> behind, so the token dies with its claim, and a job without a claim matches no token. The expiry column exists on the row; a stored null expiry counts as no expiry.</para>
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
                SELECT * FROM {Constants.TableName.Job}
                WHERE delivery_token_hash = @hash AND delivery_token_claim_id = claim_id
                  AND (delivery_token_expires_at IS NULL OR delivery_token_expires_at > now());";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("hash", NpgsqlDbType.Text) { Value = deliveryTokenHash });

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
