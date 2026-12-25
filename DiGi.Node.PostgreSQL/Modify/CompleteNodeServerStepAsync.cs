using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Stores how a step ended that the server ran (18 §7). A step that failed fails its workflow in the same transaction.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="stepId">The step.</param>
        /// <param name="nodeJobReason">Why it failed, or Undefined when it succeeded.</param>
        /// <param name="outputs">The ids of the artifacts of each output; the account must hold all of them. Null without a reason means that the step was stopped and waits again.</param>
        /// <param name="nodeServerStepReport">What the step did with what the machines sent, or null; kept only for a step that succeeded.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The status of the workflow, or Undefined when the workflow or the step had ended already and nothing was stored.</returns>
        public static async Task<NodeWorkflowAdvanceResult> CompleteNodeServerStepAsync(
            this NpgsqlConnection? npgsqlConnection,
            Guid workflowId,
            string stepId,
            NodeJobReason nodeJobReason,
            IReadOnlyDictionary<string, List<string>>? outputs,
            NodeServerStepReport? nodeServerStepReport = null,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return new NodeWorkflowAdvanceResult(NodeWorkflowStatus.Undefined);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
            if (await npgsqlConnection.NodeWorkflowOwnerUserIdAsync(workflowId, commandTimeout, cancellationToken) is not int userId)
            {
                return new NodeWorkflowAdvanceResult(NodeWorkflowStatus.Undefined);
            }

            await npgsqlConnection.LockNodeAccountAsync(userId, commandTimeout, cancellationToken);

            (NodeWorkflowRun? nodeWorkflowRun, NodeWorkflowStatus nodeWorkflowStatus, _, _) = await npgsqlConnection.NodeWorkflowRunForUpdateAsync(workflowId, commandTimeout, cancellationToken);
            if (nodeWorkflowRun is null || nodeWorkflowStatus != NodeWorkflowStatus.Running)
            {
                return new NodeWorkflowAdvanceResult(NodeWorkflowStatus.Undefined);
            }

            bool isStopped = nodeJobReason == NodeJobReason.Undefined && outputs is null;
            string[] sha256s = [.. (outputs?.Values ?? []).SelectMany(x => x).Distinct(StringComparer.Ordinal)];
            if (nodeJobReason == NodeJobReason.Undefined && (await npgsqlConnection.NodeArtifactItemsAsync(userId, sha256s, commandTimeout, cancellationToken))?.Count != sha256s.Length)
            {
                nodeJobReason = NodeJobReason.OutputMismatch;
            }

            NodeWorkflowStepStatus nodeWorkflowStepStatus = isStopped ? NodeWorkflowStepStatus.Waiting : nodeJobReason == NodeJobReason.Undefined ? NodeWorkflowStepStatus.Succeeded : NodeWorkflowStepStatus.Failed;
            string commandText = $@"
                UPDATE {Constants.TableName.WorkflowStep} SET status = @status, outputs = @outputs, report = @report, total_count = CASE WHEN @outputs IS NULL THEN total_count ELSE 1 END
                WHERE workflow_id = @workflow_id AND step_id = @step_id AND status < 10;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = workflowId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("step_id", NpgsqlDbType.Text) { Value = stepId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Smallint) { Value = (short)nodeWorkflowStepStatus });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("outputs", NpgsqlDbType.Jsonb) { Value = nodeWorkflowStepStatus == NodeWorkflowStepStatus.Succeeded ? JsonSerializer.Serialize(outputs) : DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("report", NpgsqlDbType.Jsonb) { Value = nodeWorkflowStepStatus == NodeWorkflowStepStatus.Succeeded && nodeServerStepReport is not null ? Core.Convert.ToSystem_String(nodeServerStepReport) : DBNull.Value });
                if (await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 0)
                {
                    return new NodeWorkflowAdvanceResult(NodeWorkflowStatus.Undefined);
                }
            }

            NodeWorkflowAdvanceResult result = new(NodeWorkflowStatus.Running);
            if (nodeWorkflowStepStatus == NodeWorkflowStepStatus.Succeeded)
            {
                // What a running workflow uses has no date.
                await using NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.ArtifactReference} SET expires_at = NULL WHERE owner_user_id = @user_id AND sha256 = ANY (@sha256s);", npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256s", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = sha256s });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }
            else if (nodeWorkflowStepStatus == NodeWorkflowStepStatus.Failed)
            {
                List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(userId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
                result = await npgsqlConnection.EndNodeWorkflowAsync(nodeWorkflowRun, NodeWorkflowStatus.Failed, nodeJobReason, nodeSettingResults, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
                if (result.Status == NodeWorkflowStatus.Undefined)
                {
                    return result;
                }
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);
            return result;
        }
    }
}
