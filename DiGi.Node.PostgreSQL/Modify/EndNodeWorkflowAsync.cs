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
        /// Ends a running workflow (18 §5.5): its unfinished jobs and steps are cancelled, its result is marked, its artifacts get the date they are kept until, and its reserved storage is free again.
        /// <para>Call it inside a transaction that holds the lock of the account and the row of the workflow.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, inside a transaction.</param>
        /// <param name="nodeWorkflowRun">The run.</param>
        /// <param name="nodeWorkflowStatus">How it ended.</param>
        /// <param name="nodeJobReason">Why it ended.</param>
        /// <param name="nodeSettingResults">The settings, for the time artifacts are kept.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The status, the reason and the machines that run a cancelled job.</returns>
        public static async Task<NodeWorkflowAdvanceResult> EndNodeWorkflowAsync(this NpgsqlConnection? npgsqlConnection, NodeWorkflowRun? nodeWorkflowRun, NodeWorkflowStatus nodeWorkflowStatus, NodeJobReason nodeJobReason, List<NodeSettingResult>? nodeSettingResults, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || nodeWorkflowRun is null || nodeSettingResults is null || (int)nodeWorkflowStatus < 10
                || await npgsqlConnection.NodeWorkflowStepStatesAsync(nodeWorkflowRun.Id, commandTimeout, cancellationToken) is not Dictionary<string, NodeWorkflowStepState> nodeWorkflowStepStates)
            {
                return new NodeWorkflowAdvanceResult(NodeWorkflowStatus.Undefined);
            }

            // The finished work of a workflow that failed is kept like a result; one the user cancelled is not wanted any more.
            IEnumerable<string> stepIds_Unfinished = nodeWorkflowStatus == NodeWorkflowStatus.Failed ? nodeWorkflowStepStates.Values.Where(x => x.Status != NodeWorkflowStepStatus.Succeeded).Select(x => x.StepId) : [];
            string[] stepIds_Final = [.. nodeWorkflowRun.NodeWorkflow.NodeWorkflowFinalStepIds(stepIds_Unfinished)];

            // A machine that holds a job is asked to stop; every other job ends here.
            string commandText_Jobs = $@"
                WITH ended AS (
                    UPDATE {Constants.TableName.Job} SET
                        status = CASE WHEN status IN (2, 3, 4) THEN 4 ELSE 12 END,
                        reason = @reason,
                        finished_at = CASE WHEN status IN (2, 3, 4) THEN NULL ELSE now() END,
                        interrupted_at = NULL,
                        job_token_hash = CASE WHEN status IN (2, 3, 4) THEN job_token_hash ELSE NULL END
                    WHERE workflow_id = @id AND status < 10
                    RETURNING status, claim_id, claimed_node_id),
                claims AS (
                    UPDATE {Constants.TableName.JobClaim} c SET ended_at = now(), end_status = 12, reason = @reason
                    FROM ended e WHERE e.status = 12 AND c.id = e.claim_id AND c.ended_at IS NULL)
                SELECT DISTINCT claimed_node_id FROM ended WHERE status = 4 AND claimed_node_id IS NOT NULL;";

            List<Guid> nodeIds = [];
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Jobs, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeWorkflowRun.Id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Smallint) { Value = (short)nodeJobReason });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    nodeIds.Add(npgsqlDataReader.GetGuid(0));
                }
            }

            string commandText = $@"
                UPDATE {Constants.TableName.WorkflowStep} SET status = 12 WHERE workflow_id = @id AND status < 10;
                UPDATE {Constants.TableName.Workflow} SET status = @status, reason = @reason, finished_at = now(), reserved_bytes = 0 WHERE id = @id;

                UPDATE {Constants.TableName.ArtifactReference} r SET role = {(int)NodeArtifactRole.Output}
                WHERE r.owner_user_id = @user_id AND r.sha256 IN (
                    SELECT unnest(output_artifacts) FROM {Constants.TableName.Job} WHERE workflow_id = @id AND step_id = ANY (@step_ids) AND status = 10);";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeWorkflowRun.Id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeWorkflowRun.NodeUser.UserId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Smallint) { Value = (short)nodeWorkflowStatus });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Smallint) { Value = (short)nodeJobReason });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("step_ids", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = stepIds_Final });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await npgsqlConnection.ReleaseNodeWorkflowArtifactsAsync(nodeSettingResults, nodeWorkflowRun.NodeUser.UserId, commandTimeout, cancellationToken);

            return new NodeWorkflowAdvanceResult(nodeWorkflowStatus, nodeJobReason, nodeIds: nodeIds);
        }
    }
}
