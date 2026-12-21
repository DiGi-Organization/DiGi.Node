using Npgsql;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the pairing request with the given device code from <c>SELECT * FROM node.pairing</c>: the SHA-256 (hexadecimal) of the secret device code identifies it.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="deviceCodeHash">The SHA-256 (hexadecimal) of the secret device code; the identifier of the pairing row.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The pairing request, or null when there is none, when the code is blank, when the table is missing, or without a connection; a caller that cannot read it gives out nothing.</returns>
        public static async Task<DiGi.Node.Classes.NodePairing?> NodePairingByDeviceCodeAsync(this NpgsqlConnection? npgsqlConnection, string? deviceCodeHash, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(deviceCodeHash))
            {
                return null;
            }

            await using NpgsqlCommand npgsqlCommand = new($"SELECT * FROM {Constants.TableName.Pairing} WHERE device_code_hash = @device_code_hash;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("@device_code_hash", deviceCodeHash));

            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);

                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return Create.NodePairing(npgsqlDataReader);
                }

                return null;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }
    }
}
