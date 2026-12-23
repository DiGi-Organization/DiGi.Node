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
        /// Cancels a workflow for its owner: its unfinished jobs are cancelled and no new ones are made (18 §5.5).
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="userId">The account. A workflow of another account looks like no workflow.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request, and the workflow after it with the machines that must stop.</returns>
        public static async Task<(NodeTransitionOutcome Outcome, NodeWorkflowAdvanceResult? NodeWorkflowAdvanceResult)> CancelNodeWorkflowAsync(this NpgsqlConnection? npgsqlConnection, Guid workflowId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return (NodeTransitionOutcome.Undefined, null);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
            await npgsqlConnection.LockNodeAccountAsync(userId, commandTimeout, cancellationToken);

            if (await npgsqlConnection.NodeWorkflowOwnerUserIdAsync(workflowId, commandTimeout, cancellationToken) != userId)
            {
                return (NodeTransitionOutcome.NotFound, null);
            }

            (NodeWorkflowRun? nodeWorkflowRun, NodeWorkflowStatus nodeWorkflowStatus, NodeJobReason nodeJobReason, _) = await npgsqlConnection.NodeWorkflowRunForUpdateAsync(workflowId, commandTimeout, cancellationToken);
            if ((int)nodeWorkflowStatus >= 10)
            {
                return (nodeWorkflowStatus == NodeWorkflowStatus.Canceled ? NodeTransitionOutcome.Repeated : NodeTransitionOutcome.Conflict, new NodeWorkflowAdvanceResult(nodeWorkflowStatus, nodeJobReason));
            }

            List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(userId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            NodeWorkflowAdvanceResult nodeWorkflowAdvanceResult = await npgsqlConnection.EndNodeWorkflowAsync(nodeWorkflowRun, NodeWorkflowStatus.Canceled, NodeJobReason.User, nodeSettingResults, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            if (nodeWorkflowAdvanceResult.Status == NodeWorkflowStatus.Undefined)
            {
                return (NodeTransitionOutcome.Undefined, null);
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);

            return (NodeTransitionOutcome.Done, nodeWorkflowAdvanceResult);
        }
    }
}
