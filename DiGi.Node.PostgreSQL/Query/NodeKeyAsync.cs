using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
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
        /// Gets the key material of the machine with the given identifier: the key that signs its requests now, and the one that waits for its confirmation.
        /// <para>The contract <see cref="DiGi.Node.Classes.Node"/> deliberately carries no part of it.</para>
        /// <para>A pending key that has waited longer than <see cref="DiGi.Node.Constants.Duration.PendingKey"/> is not answered, so it opens no session and signs nothing although its columns are still set (04 §2.1 rule 6).</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="nodeId">The identifier of the machine.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The key material of the machine, or null when there is no such machine, when the table is missing, or without a connection; a caller that cannot read it gives out nothing.</returns>
        public static async Task<NodeKeyResult?> NodeKeyAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT public_key, key_kind, key_created_at,
                    CASE WHEN pending_since > now() - @max_age THEN pending_public_key END AS pending_public_key,
                    CASE WHEN pending_since > now() - @max_age THEN pending_key_kind END AS pending_key_kind,
                    CASE WHEN pending_since > now() - @max_age THEN pending_since END AS pending_since
                FROM {Constants.TableName.Node} WHERE id = @id;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("max_age", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.PendingKey });

            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);

                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    DateTimeOffset? keyCreatedAt = npgsqlDataReader["key_created_at"] is DateTime keyCreatedAt_DateTime ? new DateTimeOffset(keyCreatedAt_DateTime) : null;
                    NodeKeyKind pendingKeyKind = npgsqlDataReader["pending_key_kind"] is short pendingKeyKind_Short ? (NodeKeyKind)pendingKeyKind_Short : NodeKeyKind.Undefined;
                    DateTimeOffset? pendingSince = npgsqlDataReader["pending_since"] is DateTime pendingSince_DateTime ? new DateTimeOffset(pendingSince_DateTime) : null;

                    return new NodeKeyResult(
                        npgsqlDataReader["public_key"] as string,
                        (NodeKeyKind)(short)npgsqlDataReader["key_kind"],
                        keyCreatedAt,
                        npgsqlDataReader["pending_public_key"] as string,
                        pendingKeyKind,
                        pendingSince);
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
