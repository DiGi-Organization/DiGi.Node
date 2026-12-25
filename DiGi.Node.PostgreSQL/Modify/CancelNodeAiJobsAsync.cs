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
        /// Cancels jobs and workflows AI models started: those of one subject or of all, only the waiting ones or every unfinished one.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, inside a transaction that holds the lock of the account.</param>
        /// <param name="userId">The account.</param>
        /// <param name="nodeJobCreator">The kind of the subject, or null for every model.</param>
        /// <param name="accessTokenId">The access token of the subject; read only with a kind.</param>
        /// <param name="isWaitingOnly">Whether only the requests that wait for an answer are ended.</param>
        /// <param name="nodeJobReason">Why.</param>
        /// <param name="nodeEventActor">Who did it.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The machines that have to stop a job, or null when a workflow could not be ended.</returns>
        public static async Task<List<Guid>?> CancelNodeAiJobsAsync(
            this NpgsqlConnection npgsqlConnection,
            int userId,
            NodeJobCreator? nodeJobCreator,
            Guid? accessTokenId,
            bool isWaitingOnly,
            NodeJobReason nodeJobReason,
            NodeEventActor nodeEventActor,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            string subject = nodeJobCreator is null
                ? $"created_by IN ({(short)NodeJobCreator.Assistant}, {(short)NodeJobCreator.AccessToken})"
                : "created_by = @created_by AND access_token_id IS NOT DISTINCT FROM @access_token_id";
            string status = isWaitingOnly ? $"status = {(short)NodeJobStatus.AwaitingApproval}" : "status < 10";

            void AddSubject(NpgsqlCommand npgsqlCommand)
            {
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                if (nodeJobCreator is NodeJobCreator nodeJobCreator_Temp)
                {
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("created_by", NpgsqlDbType.Smallint) { Value = (short)nodeJobCreator_Temp });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("access_token_id", NpgsqlDbType.Uuid) { Value = (object?)accessTokenId ?? DBNull.Value });
                }
            }

            HashSet<Guid> nodeIds = [];

            List<Guid> workflowIds = [];
            await using (NpgsqlCommand npgsqlCommand = new($"SELECT id FROM {Constants.TableName.Workflow} WHERE owner_user_id = @user_id AND {subject} AND {status};", npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                AddSubject(npgsqlCommand);

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    workflowIds.Add(npgsqlDataReader.GetGuid(0));
                }
            }

            if (workflowIds.Count != 0)
            {
                List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(userId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
                foreach (Guid workflowId in workflowIds)
                {
                    (NodeWorkflowRun? nodeWorkflowRun, _, _, _) = await npgsqlConnection.NodeWorkflowRunForUpdateAsync(workflowId, commandTimeout, cancellationToken);
                    NodeWorkflowAdvanceResult nodeWorkflowAdvanceResult = await npgsqlConnection.EndNodeWorkflowAsync(nodeWorkflowRun, NodeWorkflowStatus.Canceled, nodeJobReason, nodeSettingResults, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
                    if (nodeWorkflowAdvanceResult.Status == NodeWorkflowStatus.Undefined)
                    {
                        return null;
                    }

                    nodeIds.UnionWith(nodeWorkflowAdvanceResult.NodeIds);
                }
            }

            // A job on a machine is asked to stop; any other ends at once.
            string commandText = $@"
                WITH ended AS (
                    UPDATE {Constants.TableName.Job} SET
                        status = CASE WHEN status IN (2, 3, 4) THEN 4 ELSE 12 END,
                        reason = @reason,
                        finished_at = CASE WHEN status IN (2, 3, 4) THEN finished_at ELSE now() END,
                        interrupted_at = CASE WHEN status IN (2, 3, 4) THEN interrupted_at ELSE NULL END,
                        job_token_hash = CASE WHEN status IN (2, 3, 4) THEN job_token_hash ELSE NULL END
                    WHERE user_id = @user_id AND workflow_id IS NULL AND {subject} AND {status}
                    RETURNING id, status, claim_id, claimed_node_id),
                claims AS (
                    UPDATE {Constants.TableName.JobClaim} c SET ended_at = now(), end_status = 12, reason = @reason
                    FROM ended e WHERE e.status = 12 AND c.id = e.claim_id AND c.ended_at IS NULL)
                SELECT id, status, claimed_node_id FROM ended;";

            List<Guid> jobIds = [];
            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                AddSubject(npgsqlCommand);
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Smallint) { Value = (short)nodeJobReason });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    if (npgsqlDataReader.GetInt16(1) == (short)NodeJobStatus.Canceled)
                    {
                        jobIds.Add(npgsqlDataReader.GetGuid(0));
                    }
                    else if (npgsqlDataReader["claimed_node_id"] is Guid nodeId)
                    {
                        nodeIds.Add(nodeId);
                    }
                }
            }

            await npgsqlConnection.InsertNodeJobEventAsync(jobIds, NodeEventType.JobCanceled, NodeEventSeverity.Notice, nodeEventActor, commandTimeout, cancellationToken);

            return nodeIds.ToList();
        }
    }
}
