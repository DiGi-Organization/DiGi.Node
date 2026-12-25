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
        /// Removes a machine: it is revoked, its owners are told, every grant on it is revoked, its sessions end and its jobs are cancelled.
        /// <para>The removal is idempotent and a repeat answers 200 (04 §1): an already revoked machine is answered as revoked. The event for the owners is written before their grants are revoked, so it reaches every one of them.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="nodeId">The machine.</param>
        /// <param name="nodeEventType">What happened, for the event of the owners.</param>
        /// <param name="nodeEventSeverity">How loudly it is told.</param>
        /// <param name="nodeEventActor">Who caused it.</param>
        /// <param name="nodeJobReason">Why the jobs of the machine end.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the machine is revoked after this call, false when there is no such machine, or null without a connection or tables.</returns>
        public static async Task<bool?> RevokeNodeAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, DiGi.Node.Enums.NodeEventType nodeEventType, DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity, DiGi.Node.Enums.NodeEventActor nodeEventActor, DiGi.Node.Enums.NodeJobReason nodeJobReason, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return null;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            bool isRevoked;
            await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Node} SET revoked_at = now() WHERE id = @id AND revoked_at IS NULL RETURNING id;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                isRevoked = await npgsqlDataReader.ReadAsync(cancellationToken);
            }

            if (!isRevoked)
            {
                // No row came back: the machine is either already revoked - and the removal is idempotent - or never there.
                bool isKnown;
                await using (NpgsqlCommand npgsqlCommand = new($"SELECT EXISTS (SELECT 1 FROM {Constants.TableName.Node} WHERE id = @id);", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });

                    isKnown = await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is true;
                }

                return isKnown;
            }

            // The event reaches every active owner before the next step revokes their grants.
            await npgsqlConnection.InsertNodeOwnerEventAsync(nodeId, nodeEventType, nodeEventSeverity, nodeEventActor, commandTimeout, cancellationToken);

            await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.NodeAccess} SET revoked_at = now(), is_default = false WHERE node_id = @id AND revoked_at IS NULL;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await npgsqlConnection.DeleteNodeAiRulesAsync(nodeId, commandTimeout, cancellationToken);

            await using (NpgsqlCommand npgsqlCommand = new($"DELETE FROM {Constants.TableName.NodeSession} WHERE node_id = @id;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await npgsqlConnection.CancelNodeJobsForNodeAsync(nodeId, nodeJobReason, commandTimeout, cancellationToken);

            await npgsqlTransaction.CommitAsync(cancellationToken);
            return true;
        }
    }
}
