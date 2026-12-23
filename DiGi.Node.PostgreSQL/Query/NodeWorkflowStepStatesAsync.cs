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
    public static partial class Query
    {
        /// <summary>
        /// Reads the steps of a workflow with the counts over their jobs.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The steps by their ids, or null without a connection.</returns>
        public static async Task<Dictionary<string, NodeWorkflowStepState>?> NodeWorkflowStepStatesAsync(this NpgsqlConnection? npgsqlConnection, Guid workflowId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT s.step_id, s.package_hash, s.status, s.total_count,
                    count(j.id) FILTER (WHERE j.status < 10)::integer AS active_jobs,
                    COALESCE(sum(j.element_count) FILTER (WHERE j.status IN (1, 5, 6)), 0)::integer AS waiting_count,
                    COALESCE(sum(j.element_count) FILTER (WHERE j.status IN (2, 3, 4)), 0)::integer AS running_count,
                    (COALESCE(sum(j.element_count) FILTER (WHERE j.status = 10), 0) + CASE WHEN s.outputs IS NULL THEN 0 ELSE 1 END)::integer AS succeeded_count,
                    COALESCE(sum(j.element_count) FILTER (WHERE j.status > 10), 0)::integer AS failed_count,
                    COALESCE(sum(j.element_count) FILTER (WHERE j.reused_at IS NOT NULL), 0)::integer AS reused_count,
                    min(j.reused_at) AS reused_from
                FROM {Constants.TableName.WorkflowStep} s LEFT JOIN {Constants.TableName.Job} j ON j.workflow_id = s.workflow_id AND j.step_id = s.step_id
                WHERE s.workflow_id = @workflow_id
                GROUP BY s.step_id, s.package_hash, s.status, s.total_count, s.outputs;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = workflowId });

            Dictionary<string, NodeWorkflowStepState> result = new(StringComparer.Ordinal);

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            while (await npgsqlDataReader.ReadAsync(cancellationToken))
            {
                NodeWorkflowStepState nodeWorkflowStepState = new(
                    (string)npgsqlDataReader["step_id"],
                    npgsqlDataReader["package_hash"] as string,
                    (NodeWorkflowStepStatus)(short)npgsqlDataReader["status"],
                    npgsqlDataReader["total_count"] as int?,
                    (int)npgsqlDataReader["active_jobs"],
                    (int)npgsqlDataReader["waiting_count"],
                    (int)npgsqlDataReader["running_count"],
                    (int)npgsqlDataReader["succeeded_count"],
                    (int)npgsqlDataReader["failed_count"],
                    (int)npgsqlDataReader["reused_count"],
                    npgsqlDataReader["reused_from"] is DateTime reusedFrom ? new DateTimeOffset(reusedFrom) : null);

                result[nodeWorkflowStepState.StepId] = nodeWorkflowStepState;
            }

            return result;
        }
    }
}
