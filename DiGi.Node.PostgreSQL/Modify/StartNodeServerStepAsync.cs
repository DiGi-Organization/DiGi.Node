using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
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
        /// Marks a step of a workflow that the server runs as running, and reads what it works on (18 §7). A step that was running when the server stopped starts again.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="stepId">The step.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The step, or null when it must not run now: the workflow or the step ended, a producer has not ended, or everything is stopped.</returns>
        public static async Task<NodeServerStepStartResult?> StartNodeServerStepAsync(this NpgsqlConnection? npgsqlConnection, Guid workflowId, string stepId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return null;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
            if (await npgsqlConnection.NodeWorkflowOwnerUserIdAsync(workflowId, commandTimeout, cancellationToken) is not int userId)
            {
                return null;
            }

            await npgsqlConnection.LockNodeAccountAsync(userId, commandTimeout, cancellationToken);

            (NodeWorkflowRun? nodeWorkflowRun, NodeWorkflowStatus nodeWorkflowStatus, _, _) = await npgsqlConnection.NodeWorkflowRunForUpdateAsync(workflowId, commandTimeout, cancellationToken);
            Dictionary<string, NodeWorkflowStepState> nodeWorkflowStepStates = await npgsqlConnection.NodeWorkflowStepStatesAsync(workflowId, commandTimeout, cancellationToken) ?? [];
            if (nodeWorkflowStatus != NodeWorkflowStatus.Running
                || nodeWorkflowRun?.NodeWorkflow.Steps?.Find(x => x.Id == stepId) is not NodeWorkflowStep nodeWorkflowStep
                || !nodeWorkflowStepStates.TryGetValue(stepId, out NodeWorkflowStepState? nodeWorkflowStepState)
                || nodeWorkflowStepState.Status is not (NodeWorkflowStepStatus.Waiting or NodeWorkflowStepStatus.Running)
                || !nodeWorkflowStep.NodeWorkflowProducerIds().TrueForAll(x => nodeWorkflowStepStates.TryGetValue(x, out NodeWorkflowStepState? nodeWorkflowStepState_Producer) && nodeWorkflowStepState_Producer.Status == NodeWorkflowStepStatus.Succeeded)
                || await npgsqlConnection.IsNodeServiceStoppedAsync(commandTimeout, cancellationToken) != false)
            {
                return null;
            }

            List<NodeWorkflowOutputResult> nodeWorkflowOutputResults = await npgsqlConnection.NodeWorkflowOutputResultsAsync(workflowId, nodeWorkflowStep.NodeWorkflowProducerIds(), commandTimeout: commandTimeout, cancellationToken: cancellationToken) ?? [];
            Dictionary<string, List<string>> inputs = new(StringComparer.Ordinal);
            foreach (NodeWorkflowInput nodeWorkflowInput in nodeWorkflowStep.Inputs ?? [])
            {
                NodeWorkflowBinding? nodeWorkflowBinding = DiGi.Node.Create.NodeWorkflowBinding(nodeWorkflowInput.Binding);
                inputs[nodeWorkflowInput.Name!] = nodeWorkflowBinding?.Kind == NodeWorkflowBindingKind.Parameter
                    ? DiGi.Node.Query.NodeWorkflowArtifactIds(nodeWorkflowRun.ParametersJson, nodeWorkflowBinding.Name) ?? []
                    : [.. nodeWorkflowOutputResults.Where(x => x.StepId == nodeWorkflowBinding?.StepId && x.Name == nodeWorkflowBinding?.Name).Select(x => x.Sha256!)];
            }

            string[] sha256s = [.. inputs.Values.SelectMany(x => x).Distinct(StringComparer.Ordinal)];
            bool isComplete = (await npgsqlConnection.NodeArtifactItemsAsync(userId, sha256s, commandTimeout, cancellationToken))?.Count == sha256s.Length;

            await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.WorkflowStep} SET status = {(int)NodeWorkflowStepStatus.Running} WHERE workflow_id = @workflow_id AND step_id = @step_id;", npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = workflowId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("step_id", NpgsqlDbType.Text) { Value = stepId });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);

            return new NodeServerStepStartResult(userId, isComplete ? NodeJobReason.Undefined : NodeJobReason.ArtifactMissing, DiGi.Node.Query.NodeWorkflowStepParametersJson(nodeWorkflowStep.ParametersJson, nodeWorkflowRun.ParametersJson) ?? "{}", inputs, nodeWorkflowRun.IsTrial);
        }
    }
}
