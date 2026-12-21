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
        /// Removes one pairing request, once it is answered or no longer wanted.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="deviceCodeHash">The SHA-256 (hexadecimal) of the secret device code; the identifier of the pairing row.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the row was removed, false when there was none, or null without a connection or when the tables are missing.</returns>
        public static async Task<bool?> DeleteNodePairingAsync(this NpgsqlConnection? npgsqlConnection, string? deviceCodeHash, int commandTimeout = 30, CancellationToken cancellationToken = default)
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

            await using NpgsqlCommand npgsqlCommand = new($"DELETE FROM {Constants.TableName.Pairing} WHERE device_code_hash = @device_code_hash;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("device_code_hash", NpgsqlDbType.Text) { Value = deviceCodeHash });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
    }
}
