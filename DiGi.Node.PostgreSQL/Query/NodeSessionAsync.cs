using Npgsql;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the machine of a live session and the hash of the public key that signed it.
        /// <para>Deny by default: a session that has expired and a machine that is revoked both resolve to nothing, so the caller answers 401.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="tokenHash">The hash of the session token the request carries.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The machine and the key hash, or null when the session is unknown or expired, the machine is revoked, the table is missing, or without a connection; a caller then refuses the request.</returns>
        public static async Task<DiGi.Node.PostgreSQL.Classes.NodeSessionLookupResult?> NodeSessionAsync(this NpgsqlConnection? npgsqlConnection, string? tokenHash, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(tokenHash))
            {
                return null;
            }

            string commandText = $@"
                SELECT s.key_public_hash, n.*
                FROM {Constants.TableName.NodeSession} s
                JOIN {Constants.TableName.Node} n ON n.id = s.node_id
                WHERE s.token_hash = @token_hash AND s.expires_at > now() AND n.revoked_at IS NULL;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("@token_hash", tokenHash));

            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);

                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    DiGi.Node.Classes.Node? node = Create.Node(npgsqlDataReader);
                    if (node is null)
                    {
                        return null;
                    }

                    return new DiGi.Node.PostgreSQL.Classes.NodeSessionLookupResult(node, npgsqlDataReader["key_public_hash"] as string);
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
