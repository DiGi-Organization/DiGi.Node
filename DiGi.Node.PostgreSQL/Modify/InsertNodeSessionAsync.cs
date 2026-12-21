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
        /// Adds a session of a machine: the hash of the session token, the machine, and the hash of the public key that signs its requests.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="tokenHash">The hash of the session token the machine will carry.</param>
        /// <param name="nodeId">The machine the session belongs to.</param>
        /// <param name="keyPublicHash">The hash of the public key that signed the session.</param>
        /// <param name="expiresAt">When the session stops being valid.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the session was added, false when the token is already known, or null when the input is invalid, without a connection, or when the tables are missing.</returns>
        public static async Task<bool?> InsertNodeSessionAsync(this NpgsqlConnection? npgsqlConnection, string? tokenHash, Guid nodeId, string? keyPublicHash, DateTimeOffset? expiresAt, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(tokenHash) || nodeId == Guid.Empty || string.IsNullOrWhiteSpace(keyPublicHash) || expiresAt is null)
            {
                return null;
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return null;
            }

            string commandText = $@"
                INSERT INTO {Constants.TableName.NodeSession} (token_hash, node_id, key_public_hash, expires_at)
                VALUES (@token_hash, @node_id, @key_public_hash, @expires_at)
                ON CONFLICT DO NOTHING;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("token_hash", NpgsqlDbType.Text) { Value = tokenHash });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("key_public_hash", NpgsqlDbType.Text) { Value = keyPublicHash });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("expires_at", NpgsqlDbType.TimestampTz) { Value = expiresAt.Value.ToUniversalTime() });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
    }
}
