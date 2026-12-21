using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Adds a paired machine with the accepted owner row of the account that paired it, and tells that account.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="node">The machine: its id, account, kind of key and name.</param>
        /// <param name="publicKey">The public part of its key, SPKI Base64.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request: added, the key or the id already known, the account at its machine limit, or the settings unreadable.</returns>
        public static async Task<NodeInsertOutcome> InsertNodeAsync(this NpgsqlConnection? npgsqlConnection, DiGi.Node.Classes.Node? node, string? publicKey, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return NodeInsertOutcome.Undefined;
            }

            if (node is null || node.Id == Guid.Empty || node.UserId <= 0 || string.IsNullOrWhiteSpace(node.Email) || string.IsNullOrWhiteSpace(node.MachineName) || node.KeyKind == NodeKeyKind.Undefined || string.IsNullOrWhiteSpace(publicKey))
            {
                return NodeInsertOutcome.Invalid;
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return NodeInsertOutcome.Undefined;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            await using (NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock(hashtext(@name), @user_id);", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Account });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = node.UserId });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(node.UserId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            if (nodeSettingResults is null)
            {
                return NodeInsertOutcome.Unavailable;
            }

            string commandText_Count = $@"
                SELECT count(*)
                FROM {Constants.TableName.NodeAccess} a
                JOIN {Constants.TableName.Node} n ON n.id = a.node_id
                WHERE a.user_id = @user_id AND a.role = 1 AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL AND n.revoked_at IS NULL;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText_Count, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = node.UserId });

                if (await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is long count && count >= nodeSettingResults.First(x => x.Key == "nodes.maxPerAccount").Value)
                {
                    return NodeInsertOutcome.LimitReached;
                }
            }

            string commandText = $@"
                WITH inserted AS (
                    INSERT INTO {Constants.TableName.Node} (id, user_id, email, public_key, key_kind, key_created_at, machine_name, display_name)
                    VALUES (@id, @user_id, @email, @public_key, @key_kind, now(), @machine_name, @display_name)
                    ON CONFLICT DO NOTHING
                    RETURNING id)
                INSERT INTO {Constants.TableName.NodeAccess} (id, node_id, user_id, email, role, allow_write, accepted_at)
                SELECT gen_random_uuid(), id, @user_id, @email, 1, true, now() FROM inserted;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = node.Id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = node.UserId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = node.Email });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("public_key", NpgsqlDbType.Text) { Value = publicKey });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("key_kind", NpgsqlDbType.Smallint) { Value = (short)node.KeyKind });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("machine_name", NpgsqlDbType.Text) { Value = node.MachineName });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("display_name", NpgsqlDbType.Text) { Value = (object?)node.DisplayName ?? DBNull.Value });

                if (await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) != 1)
                {
                    return NodeInsertOutcome.Conflict;
                }
            }

            await npgsqlConnection.InsertNodeOwnerEventAsync(node.Id, NodeEventType.NodePaired, NodeEventSeverity.Security, NodeEventActor.User, commandTimeout, cancellationToken);

            await npgsqlTransaction.CommitAsync(cancellationToken);
            return NodeInsertOutcome.Inserted;
        }
    }
}
