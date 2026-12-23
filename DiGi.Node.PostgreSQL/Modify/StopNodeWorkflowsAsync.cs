using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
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
        /// Cancels each running workflow that a stop of the operator hit (04 §5.1, §5.2): one of its jobs was stopped, it still needs the stopped script, or it belongs to the disconnected account.
        /// <para>Call it after the stop is committed. Each workflow has a transaction of its own, which takes the locks in the usual order; <see cref="AdvanceNodeWorkflowAsync"/> cancels one that a failure in between left.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="packageId">The stopped script, or null.</param>
        /// <param name="userId">The disconnected account, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of workflows cancelled, or -1 without a connection.</returns>
        public static async Task<int> StopNodeWorkflowsAsync(this NpgsqlConnection? npgsqlConnection, Guid? packageId = null, int? userId = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return -1;
            }

            string commandText = $@"
                SELECT w.id, w.owner_user_id FROM {Constants.TableName.Workflow} w
                WHERE w.status < 10 AND (
                    w.owner_user_id = @user_id
                    OR EXISTS (SELECT 1 FROM {Constants.TableName.Job} j WHERE j.workflow_id = w.id AND j.status = 12 AND j.reason = {(int)NodeJobReason.StoppedByOperator})
                    OR EXISTS (SELECT 1 FROM {Constants.TableName.WorkflowStep} s JOIN {Constants.TableName.Package} p ON p.sha256 = s.package_hash WHERE s.workflow_id = w.id AND s.status < 10 AND p.id = @package_id))
                ORDER BY w.created_at;";

            List<(Guid Id, int UserId)> workflows = [];
            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = (object?)userId ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("package_id", NpgsqlDbType.Uuid) { Value = (object?)packageId ?? DBNull.Value });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    workflows.Add((npgsqlDataReader.GetGuid(0), npgsqlDataReader.GetInt32(1)));
                }
            }

            int result = 0;
            foreach ((Guid workflowId, int userId_Owner) in workflows)
            {
                await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
                await npgsqlConnection.LockNodeAccountAsync(userId_Owner, commandTimeout, cancellationToken);

                (NodeWorkflowRun? nodeWorkflowRun, NodeWorkflowStatus nodeWorkflowStatus, _, _) = await npgsqlConnection.NodeWorkflowRunForUpdateAsync(workflowId, commandTimeout, cancellationToken);
                if (nodeWorkflowRun is null || (int)nodeWorkflowStatus >= 10)
                {
                    continue;
                }

                List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(userId_Owner, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
                NodeWorkflowAdvanceResult nodeWorkflowAdvanceResult = await npgsqlConnection.EndNodeWorkflowAsync(nodeWorkflowRun, NodeWorkflowStatus.Canceled, NodeJobReason.StoppedByOperator, nodeSettingResults, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
                if (nodeWorkflowAdvanceResult.Status == NodeWorkflowStatus.Canceled)
                {
                    await npgsqlTransaction.CommitAsync(cancellationToken);
                    result++;
                }
            }

            return result;
        }
    }
}
