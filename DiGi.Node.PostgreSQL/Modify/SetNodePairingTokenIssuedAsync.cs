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
        /// Marks a pairing as answered: the tray received its answer for the first time. Only the first answer counts.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="deviceCodeHash">The SHA-256 (hexadecimal) of the secret device code; the identifier of the pairing row.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the first answer was marked, false when the row is missing or was already marked, or null without a connection or when the tables are missing.</returns>
        public static async Task<bool?> SetNodePairingTokenIssuedAsync(this NpgsqlConnection? npgsqlConnection, string? deviceCodeHash, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(deviceCodeHash))
            {
                return false;
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return null;
            }

            await using NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Pairing} SET token_issued_at = now() WHERE device_code_hash = @device_code_hash AND token_issued_at IS NULL;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("device_code_hash", NpgsqlDbType.Text) { Value = deviceCodeHash });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
    }
}
