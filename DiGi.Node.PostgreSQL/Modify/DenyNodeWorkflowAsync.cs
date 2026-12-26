using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// The user's Deny for a workflow of an AI model that waits (19 §5).
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What happened.</returns>
        public static async Task<NodeAiOutcome> DenyNodeWorkflowAsync(this NpgsqlConnection? npgsqlConnection, Guid workflowId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return NodeAiOutcome.Undefined;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
            await npgsqlConnection.LockNodeAccountAsync(userId, commandTimeout, cancellationToken);

            if (await npgsqlConnection.NodeWorkflowOwnerUserIdAsync(workflowId, commandTimeout, cancellationToken) != userId)
            {
                return NodeAiOutcome.NotFound;
            }

            (NodeWorkflowRun? nodeWorkflowRun, NodeWorkflowStatus nodeWorkflowStatus, NodeJobReason nodeJobReason, _) = await npgsqlConnection.NodeWorkflowRunForUpdateAsync(workflowId, commandTimeout, cancellationToken);
            if (nodeWorkflowStatus != NodeWorkflowStatus.AwaitingApproval)
            {
                return nodeJobReason == NodeJobReason.ApprovalDenied ? NodeAiOutcome.Repeated : NodeAiOutcome.Conflict;
            }

            List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(userId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            NodeWorkflowAdvanceResult nodeWorkflowAdvanceResult = await npgsqlConnection.EndNodeWorkflowAsync(nodeWorkflowRun, NodeWorkflowStatus.Canceled, NodeJobReason.ApprovalDenied, nodeSettingResults, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            if (nodeWorkflowAdvanceResult.Status == NodeWorkflowStatus.Undefined)
            {
                return NodeAiOutcome.Undefined;
            }

            await npgsqlConnection.ResolveNodeDecisionsAsync([userId], commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);

            return NodeAiOutcome.Done;
        }
    }
}
