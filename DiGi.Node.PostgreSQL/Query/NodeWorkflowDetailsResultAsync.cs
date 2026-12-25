using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads one workflow of an account with its steps, the elements that failed and, once it ended, its result.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="userId">The account. A workflow of another account looks like no workflow.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The workflow, or null when there is none.</returns>
        public static async Task<NodeWorkflowDetailsResult?> NodeWorkflowDetailsResultAsync(this NpgsqlConnection? npgsqlConnection, Guid workflowId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            const int count_Failure = 200;
            const int count_Output = 2000;

            if (npgsqlConnection is null || (await npgsqlConnection.NodeWorkflowResultsAsync(userId, 1, null, workflowId, commandTimeout, cancellationToken))?.FirstOrDefault() is not NodeWorkflowResult nodeWorkflowResult)
            {
                return null;
            }

            NodeWorkflow nodeWorkflow;
            string? parametersJson;
            await using (NpgsqlCommand npgsqlCommand = new($"SELECT definition::text, parameters::text FROM {Constants.TableName.Workflow} WHERE id = @id;", npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = workflowId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return null;
                }

                nodeWorkflow = new NodeWorkflow(JsonNode.Parse(npgsqlDataReader.GetString(0)) as JsonObject);
                parametersJson = npgsqlDataReader.IsDBNull(1) ? null : npgsqlDataReader.GetString(1);
            }

            // The canceled jobs come last: they follow from a failure, and in a large step they would leave no room for it.
            string commandText_Failure = $@"
                SELECT f.step_id, f.id, f.element_index, f.element_count, f.reason, f.error_message
                FROM (SELECT *, row_number() OVER (PARTITION BY step_id ORDER BY (status = {(int)NodeJobStatus.Canceled}), element_index NULLS FIRST, id) AS number FROM {Constants.TableName.Job} WHERE workflow_id = @id AND status > 10) f
                WHERE f.number <= {count_Failure}
                ORDER BY f.step_id, f.number;";

            List<(string StepId, NodeWorkflowFailureResult NodeWorkflowFailureResult)> failures = [];
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Failure, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = workflowId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    failures.Add(((string)npgsqlDataReader["step_id"], new NodeWorkflowFailureResult((Guid)npgsqlDataReader["id"], npgsqlDataReader["element_index"] as int?, (int)npgsqlDataReader["element_count"], (NodeJobReason)(short)npgsqlDataReader["reason"], npgsqlDataReader["error_message"] as string)));
                }
            }

            Dictionary<string, NodeServerStepReport> nodeServerStepReports = new(StringComparer.Ordinal);
            await using (NpgsqlCommand npgsqlCommand = new($"SELECT step_id, report::text FROM {Constants.TableName.WorkflowStep} WHERE workflow_id = @id AND report IS NOT NULL;", npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = workflowId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    nodeServerStepReports[npgsqlDataReader.GetString(0)] = new NodeServerStepReport(JsonNode.Parse(npgsqlDataReader.GetString(1)) as JsonObject);
                }
            }

            Dictionary<string, NodeWorkflowStepState> nodeWorkflowStepStates = await npgsqlConnection.NodeWorkflowStepStatesAsync(workflowId, commandTimeout, cancellationToken) ?? [];
            List<NodeWorkflowStepResult> nodeWorkflowStepResults = [];
            foreach (NodeWorkflowStep nodeWorkflowStep in nodeWorkflow.Steps ?? [])
            {
                if (nodeWorkflowStep.Id is null || !nodeWorkflowStepStates.TryGetValue(nodeWorkflowStep.Id, out NodeWorkflowStepState? nodeWorkflowStepState))
                {
                    continue;
                }

                nodeWorkflowStepResults.Add(new NodeWorkflowStepResult(
                    nodeWorkflowStep.Id,
                    nodeWorkflowStep.PackageName,
                    nodeWorkflowStep.PackageVersion,
                    nodeWorkflowStepState.Status,
                    nodeWorkflowStepState.TotalCount,
                    nodeWorkflowStepState.WaitingCount,
                    nodeWorkflowStepState.RunningCount,
                    nodeWorkflowStepState.SucceededCount,
                    nodeWorkflowStepState.FailedCount,
                    nodeWorkflowStepState.ReusedCount,
                    nodeWorkflowStepState.ReusedFrom,
                    failures.Where(x => x.StepId == nodeWorkflowStep.Id).Select(x => x.NodeWorkflowFailureResult),
                    nodeServerStepReports.GetValueOrDefault(nodeWorkflowStep.Id)));
            }

            // The same rule as at the end of the workflow, so what is shown is what is kept.
            List<NodeWorkflowOutputResult> nodeWorkflowOutputResults = [];
            if ((int)nodeWorkflowResult.Status >= 10)
            {
                IEnumerable<string> stepIds_Unfinished = nodeWorkflowResult.Status == NodeWorkflowStatus.Failed ? nodeWorkflowStepStates.Values.Where(x => x.Status != NodeWorkflowStepStatus.Succeeded).Select(x => x.StepId) : [];
                nodeWorkflowOutputResults = await npgsqlConnection.NodeWorkflowOutputResultsAsync(workflowId, nodeWorkflow.NodeWorkflowFinalStepIds(stepIds_Unfinished), count_Output, commandTimeout, cancellationToken) ?? [];
            }

            return new NodeWorkflowDetailsResult(nodeWorkflowResult, parametersJson, nodeWorkflowStepResults, nodeWorkflowOutputResults);
        }
    }
}
