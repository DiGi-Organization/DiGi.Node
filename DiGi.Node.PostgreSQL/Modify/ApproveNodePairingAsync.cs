using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Approves a pairing and creates the machine it names, in one transaction: the owner row of the account that approved, the optional replacement of one of its machines, and the marking of the pairing row that the tray's poll reads (04 §2).
        /// <para>A replacement (D118) hands the old machine's name, its recorded history and every active grant over to the new machine, revokes the old machine and cancels the jobs that name it, as a deletion would. The approver's own grant is renewed rather than moved, and keeps the account's default machine. Nothing is handed over without <paramref name="replaceNodeId"/>, and no approval given at the old machine travels: the new machine takes no other account's jobs until somebody at it approves them again (15 §3.1).</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="nodePairing">The pairing row as it was read: its device code hash, machine name, key and reported hardware.</param>
        /// <param name="nodeUser">The account that approves.</param>
        /// <param name="name">The name the user gives the machine, or null for the machine name; at a replacement without a name the old machine's name is kept.</param>
        /// <param name="replaceNodeId">The machine of the caller that the new one takes the place of, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the approval, with the id of the new machine when there is one.</returns>
        public static async Task<NodeApproveResult> ApproveNodePairingAsync(this NpgsqlConnection? npgsqlConnection, NodePairing? nodePairing, NodeUser? nodeUser, string? name, Guid? replaceNodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return new NodeApproveResult(NodeApproveOutcome.Undefined);
            }

            if (nodePairing is null || nodeUser is null || nodeUser.UserId <= 0 || string.IsNullOrWhiteSpace(nodeUser.Email) || string.IsNullOrWhiteSpace(nodePairing.DeviceCodeHash) || string.IsNullOrWhiteSpace(nodePairing.PublicKey) || nodePairing.KeyKind == NodeKeyKind.Undefined || string.IsNullOrWhiteSpace(nodePairing.MachineName) || (name is not null && (name.Length == 0 || name.Length > 100)))
            {
                return new NodeApproveResult(NodeApproveOutcome.Invalid);
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return new NodeApproveResult(NodeApproveOutcome.Unavailable);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            await using (NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock(hashtext(@name), @user_id);", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Account });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeUser.UserId });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            // The pairing is re-read under the lock and used once: unknown, expired or already approved, it answers
            // 404 at the route like any code that is not there (04 §2.1 rule 1).
            NodePairing? nodePairing_Row;
            await using (NpgsqlCommand npgsqlCommand = new($"SELECT * FROM {Constants.TableName.Pairing} WHERE device_code_hash = @device_code_hash FOR UPDATE;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("device_code_hash", NpgsqlDbType.Text) { Value = nodePairing.DeviceCodeHash });
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                nodePairing_Row = await npgsqlDataReader.ReadAsync(cancellationToken) ? Create.NodePairing(npgsqlDataReader) : null;
            }

            if (nodePairing_Row is null || nodePairing_Row.NodeId is not null || nodePairing_Row.ExpiresAt is not DateTimeOffset expiresAt || expiresAt <= DateTimeOffset.UtcNow)
            {
                return new NodeApproveResult(NodeApproveOutcome.NotFound);
            }

            // The machine to replace is one of the caller's own, active and not revoked - a machine of another
            // account looks like no machine at all (04 §2.2).
            string? replacedDisplayName = null;
            string? replacedMachineName = null;
            if (replaceNodeId is Guid replaceNodeId_Value)
            {
                await using (NpgsqlCommand npgsqlCommand = new($@"
                    SELECT n.display_name, n.machine_name
                    FROM {Constants.TableName.Node} n
                    JOIN {Constants.TableName.NodeAccess} a ON a.node_id = n.id
                    WHERE n.id = @replace_node_id AND a.user_id = @user_id AND a.role = 1 AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL AND n.revoked_at IS NULL
                    FOR UPDATE OF n;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("replace_node_id", NpgsqlDbType.Uuid) { Value = replaceNodeId_Value });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeUser.UserId });

                    await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                    if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                    {
                        return new NodeApproveResult(NodeApproveOutcome.NotFound);
                    }

                    replacedDisplayName = npgsqlDataReader["display_name"] as string;
                    replacedMachineName = npgsqlDataReader["machine_name"] as string;
                }
            }

            // The machine limit of the account (nodes.maxPerAccount, 04 §2.1 rule 7): a replacement adds one and
            // revokes one in the same transaction, so the count does not move and the limit is not asked.
            if (replaceNodeId is null)
            {
                List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(nodeUser.UserId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
                if (nodeSettingResults is null || nodeSettingResults.Find(x => x.Key == "nodes.maxPerAccount") is not NodeSettingResult nodeSettingResult_MaxPerAccount)
                {
                    return new NodeApproveResult(NodeApproveOutcome.Unavailable);
                }

                string commandText_Count = $@"
                    SELECT count(*)
                    FROM {Constants.TableName.NodeAccess} a
                    JOIN {Constants.TableName.Node} n ON n.id = a.node_id
                    WHERE a.user_id = @user_id AND a.role = 1 AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL AND n.revoked_at IS NULL;";

                await using (NpgsqlCommand npgsqlCommand = new(commandText_Count, npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeUser.UserId });

                    if (await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is long count && count >= nodeSettingResult_MaxPerAccount.Value)
                    {
                        return new NodeApproveResult(NodeApproveOutcome.LimitReached);
                    }
                }
            }

            DateTimeOffset dateTimeOffset = DateTimeOffset.UtcNow;
            string? displayName = name ?? (replaceNodeId is null ? null : replacedDisplayName ?? replacedMachineName);

            DiGi.Node.Classes.Node node = new(
                Guid.NewGuid(),
                nodeUser.UserId,
                nodeUser.Email,
                nodePairing.KeyKind,
                dateTimeOffset,
                nodePairing.MachineName,
                displayName,
                nodePairing.AppVersion,
                null,
                null,
                nodePairing.Hardware,
                nodePairing.Hardware is null ? null : dateTimeOffset,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                null,
                NodeState.Undefined,
                NodeBusyReason.Undefined,
                false,
                true,
                null,
                null,
                dateTimeOffset,
                null);

            if (!await npgsqlConnection.InsertNodeRowAsync(node, nodePairing.PublicKey, commandTimeout, cancellationToken))
            {
                return new NodeApproveResult(NodeApproveOutcome.KeyTaken);
            }

            if (replaceNodeId is Guid replaceNodeId_Replaced)
            {
                // The event first, while the old machine's grants are still active and its owners can be found.
                await npgsqlConnection.InsertNodeOwnerEventAsync(replaceNodeId_Replaced, NodeEventType.NodeReplaced, NodeEventSeverity.Security, NodeEventActor.User, commandTimeout, cancellationToken);

                await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Node} SET revoked_at = now() WHERE id = @old_node_id;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("old_node_id", NpgsqlDbType.Uuid) { Value = replaceNodeId_Replaced });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                // The approver already holds a fresh owner grant on the new machine, written at the insert, so
                // their grant on the old machine is ended rather than moved - UNIQUE (node_id, user_id) would
                // refuse the second row. Whether the old grant carried the account's default machine is read
                // first and put on the fresh grant below (D58).
                bool isDefault_Replaced = false;
                await using (NpgsqlCommand npgsqlCommand = new($@"
                    SELECT a_old.is_default
                    FROM {Constants.TableName.NodeAccess} a_old
                    JOIN {Constants.TableName.NodeAccess} a_new ON a_new.user_id = a_old.user_id
                    WHERE a_old.node_id = @old_node_id AND a_new.node_id = @new_node_id AND a_old.revoked_at IS NULL;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("old_node_id", NpgsqlDbType.Uuid) { Value = replaceNodeId_Replaced });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("new_node_id", NpgsqlDbType.Uuid) { Value = node.Id });
                    isDefault_Replaced = await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is true;
                }

                await using (NpgsqlCommand npgsqlCommand = new($@"
                    UPDATE {Constants.TableName.NodeAccess} SET revoked_at = now(), is_default = false
                    WHERE node_id = @old_node_id AND revoked_at IS NULL
                      AND user_id IN (SELECT user_id FROM {Constants.TableName.NodeAccess} WHERE node_id = @new_node_id AND revoked_at IS NULL);", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("old_node_id", NpgsqlDbType.Uuid) { Value = replaceNodeId_Replaced });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("new_node_id", NpgsqlDbType.Uuid) { Value = node.Id });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                // Every other grant travels to the new machine, but no approval given at the old one (15 §3.1):
                // an account whose job is to run on this machine is asked again, at the new machine.
                await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.NodeAccess} SET node_id = @new_node_id, approved_at_node = NULL WHERE node_id = @old_node_id AND revoked_at IS NULL;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("new_node_id", NpgsqlDbType.Uuid) { Value = node.Id });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("old_node_id", NpgsqlDbType.Uuid) { Value = replaceNodeId_Replaced });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                if (isDefault_Replaced)
                {
                    await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.NodeAccess} SET is_default = true WHERE node_id = @new_node_id AND user_id = @user_id AND revoked_at IS NULL;", npgsqlConnection, npgsqlTransaction))
                    {
                        npgsqlCommand.CommandTimeout = commandTimeout;
                        npgsqlCommand.Parameters.Add(new NpgsqlParameter("new_node_id", NpgsqlDbType.Uuid) { Value = node.Id });
                        npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeUser.UserId });
                        await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                    }
                }

                // The recorded history (the activity feed) travels with the name and the grants (04 §2.2). What a
                // job records about the machine that ran it is fact and stays where it is.
                await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Event} SET node_id = @new_node_id WHERE node_id = @old_node_id;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("new_node_id", NpgsqlDbType.Uuid) { Value = node.Id });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("old_node_id", NpgsqlDbType.Uuid) { Value = replaceNodeId_Replaced });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                await npgsqlConnection.CancelNodeJobsForNodeAsync(replaceNodeId_Replaced, NodeJobReason.NodeDeleted, commandTimeout, cancellationToken);
            }
            else
            {
                await npgsqlConnection.InsertNodeOwnerEventAsync(node.Id, NodeEventType.NodePaired, NodeEventSeverity.Security, NodeEventActor.User, commandTimeout, cancellationToken);
            }

            await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Pairing} SET approved_user_id = @user_id, approved_email = @email, approved_name = @name, node_id = @node_id WHERE device_code_hash = @device_code_hash;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeUser.UserId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = nodeUser.Email ?? string.Empty });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = (object?)name ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = node.Id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("device_code_hash", NpgsqlDbType.Text) { Value = nodePairing.DeviceCodeHash });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);
            return new NodeApproveResult(NodeApproveOutcome.Approved, node.Id);
        }
    }
}
