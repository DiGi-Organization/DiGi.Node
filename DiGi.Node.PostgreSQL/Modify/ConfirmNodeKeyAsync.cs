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
        /// Confirms the pending key of a machine: the new key takes over, and the sessions of the old one end at once (05 §2).
        /// <para>Only the pending key of this machine that has not lapsed confirms. A rotation down from a TPM to a software key is told to the owners.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="nodeId">The machine that rotates its key.</param>
        /// <param name="pendingPublicKey">The public part of the pending key, SPKI Base64; the one the machine signed its confirmation with.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the pending key was confirmed, false when nothing matched (the machine is gone, or the key is not its waiting one or its waiting has lapsed), or null without a connection or tables, or on invalid input.</returns>
        public static async Task<bool?> ConfirmNodeKeyAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, string? pendingPublicKey, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string? keyPublicHash = DiGi.Node.Query.KeyPublicHash(pendingPublicKey);
            if (nodeId == Guid.Empty || keyPublicHash is null)
            {
                return null;
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return null;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            NodeKeyKind nodeKeyKind_Old = NodeKeyKind.Undefined;
            NodeKeyKind nodeKeyKind_New = NodeKeyKind.Undefined;
            await using (NpgsqlCommand npgsqlCommand = new($"SELECT key_kind, pending_key_kind FROM {Constants.TableName.Node} WHERE id = @id FOR UPDATE;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return false;
                }

                nodeKeyKind_Old = (NodeKeyKind)npgsqlDataReader.GetInt16(0);
                nodeKeyKind_New = npgsqlDataReader["pending_key_kind"] is short pendingKeyKind_Short ? (NodeKeyKind)pendingKeyKind_Short : NodeKeyKind.Undefined;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.Node}
                SET public_key = pending_public_key, key_kind = pending_key_kind, key_created_at = now(), pending_public_key = NULL, pending_key_kind = NULL, pending_since = NULL
                WHERE id = @id AND revoked_at IS NULL AND pending_public_key = @pending_public_key AND pending_since IS NOT NULL AND pending_since > now() - @max_age;";

            int count;
            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("pending_public_key", NpgsqlDbType.Text) { Value = pendingPublicKey });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("max_age", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.PendingKey });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });

                try
                {
                    count = await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }
                catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
                {
                    // Another machine took the pending key as its own since it was registered.
                    return false;
                }
            }

            if (count != 1)
            {
                return false;
            }

            await using (NpgsqlCommand npgsqlCommand = new($"DELETE FROM {Constants.TableName.NodeSession} WHERE node_id = @id AND key_public_hash <> @key_public_hash;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("key_public_hash", NpgsqlDbType.Text) { Value = keyPublicHash });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await npgsqlConnection.InsertNodeOwnerEventAsync(nodeId, NodeEventType.NodeKeyRenewed, NodeEventSeverity.Notice, NodeEventActor.Node, commandTimeout, cancellationToken);

            if (nodeKeyKind_Old == NodeKeyKind.Tpm && nodeKeyKind_New == NodeKeyKind.Software)
            {
                await npgsqlConnection.InsertNodeOwnerEventAsync(nodeId, NodeEventType.NodeKeyDowngraded, NodeEventSeverity.Warning, NodeEventActor.Node, commandTimeout, cancellationToken);
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);
            return true;
        }
    }
}
