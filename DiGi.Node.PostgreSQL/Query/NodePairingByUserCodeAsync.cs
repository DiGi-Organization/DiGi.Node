using Npgsql;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the pairing request with the given user code from <c>SELECT * FROM node.pairing</c>: the eight characters the user typed identify it.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="userCode">The eight characters shown in the tray and typed by the user.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The pairing request, or null when there is none, when the code is blank, when the table is missing, or without a connection; a caller that cannot read it gives out nothing.</returns>
        public static async Task<DiGi.Node.Classes.NodePairing?> NodePairingByUserCodeAsync(this NpgsqlConnection? npgsqlConnection, string? userCode, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(userCode))
            {
                return null;
            }

            await using NpgsqlCommand npgsqlCommand = new($"SELECT * FROM {Constants.TableName.Pairing} WHERE user_code = @user_code;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("@user_code", userCode));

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
