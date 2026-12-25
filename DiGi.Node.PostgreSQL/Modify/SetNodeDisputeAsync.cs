using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Marks a machine as disputed after the server's own check disagreed with its results (07 §6, D38). The first mark tells the account that started the workflow and the owner of the machine; a further disagreement only adds to the evidence.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="nodeId">The machine.</param>
        /// <param name="jobId">The job whose results disagreed.</param>
        /// <param name="workflowId">The workflow of that job.</param>
        /// <param name="jsonObject_Evidence">What differed: added to the items of the stored evidence, of which the latest twenty are kept.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What was done.</returns>
        public static async Task<NodeDisputeResult> SetNodeDisputeAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, Guid jobId, Guid workflowId, JsonObject? jsonObject_Evidence, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || jsonObject_Evidence is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return new NodeDisputeResult(NodeTransitionOutcome.Undefined);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            bool isDisputed;
            int count_Earlier;
            string? evidenceJson;
            string? machineName;
            string commandText_Read = $@"
                SELECT n.disputed_at IS NOT NULL AS disputed, n.disputed_evidence::text AS evidence, COALESCE(n.display_name, n.machine_name) AS machine_name,
                       (SELECT count(*) FROM unnest(n.disputed_history) AS t WHERE t >= now() - @window) AS earlier
                FROM {Constants.TableName.Node} n WHERE n.id = @id AND n.revoked_at IS NULL FOR UPDATE;";
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Read, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("window", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.DisputeWindow });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return new NodeDisputeResult(NodeTransitionOutcome.NotFound);
                }

                isDisputed = npgsqlDataReader.GetBoolean(0);
                evidenceJson = npgsqlDataReader["evidence"] as string;
                machineName = npgsqlDataReader["machine_name"] as string;
                count_Earlier = (int)npgsqlDataReader.GetInt64(3);
            }

            JsonObject jsonObject = (isDisputed && evidenceJson is not null ? JsonNode.Parse(evidenceJson) as JsonObject : null) ?? [];
            if (jsonObject["Items"] is not JsonArray jsonArray)
            {
                jsonArray = [];
                jsonObject["Items"] = jsonArray;
            }

            jsonArray.Add(jsonObject_Evidence.DeepClone());
            while (jsonArray.Count > 20)
            {
                jsonArray.RemoveAt(0);
            }

            string commandText_Mark = $@"
                UPDATE {Constants.TableName.Node} SET disputed_at = COALESCE(disputed_at, now()), disputed_job_id = COALESCE(disputed_job_id, @job_id), disputed_evidence = @evidence
                WHERE id = @id;";
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Mark, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_id", NpgsqlDbType.Uuid) { Value = jobId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("evidence", NpgsqlDbType.Jsonb) { Value = jsonObject.ToJsonString() });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            if (!isDisputed)
            {
                // The account that started the workflow is told which workflow stored nothing; another owner of the machine only that it is marked.
                string commandText_Event = $@"
                    INSERT INTO {Constants.TableName.Event} (id, recipient_user_id, recipient_email, type, severity, actor, node_id, workflow_id, data)
                    SELECT gen_random_uuid(), w.owner_user_id, w.owner_email, @type, @severity, @actor, n.id, w.id,
                        jsonb_build_object('machineName', COALESCE(n.display_name, n.machine_name), 'workflowName', w.definition ->> 'Name', 'workflowVersion', w.definition ->> 'Version')
                    FROM {Constants.TableName.Workflow} w CROSS JOIN {Constants.TableName.Node} n
                    WHERE w.id = @workflow_id AND n.id = @node_id;
                    INSERT INTO {Constants.TableName.Event} (id, recipient_user_id, recipient_email, type, severity, actor, node_id, data)
                    SELECT gen_random_uuid(), a.user_id, a.email, @type, @severity, @actor, n.id, jsonb_build_object('machineName', COALESCE(n.display_name, n.machine_name))
                    FROM {Constants.TableName.NodeAccess} a
                    JOIN {Constants.TableName.Node} n ON n.id = a.node_id
                    WHERE a.node_id = @node_id AND a.role = 1 AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL
                      AND a.user_id NOT IN (SELECT owner_user_id FROM {Constants.TableName.Workflow} WHERE id = @workflow_id);";
                await using NpgsqlCommand npgsqlCommand = new(commandText_Event, npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = workflowId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("type", NpgsqlDbType.Smallint) { Value = (short)NodeEventType.NodeResultsDisputed });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("severity", NpgsqlDbType.Smallint) { Value = (short)NodeEventSeverity.Warning });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("actor", NpgsqlDbType.Smallint) { Value = (short)NodeEventActor.System });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Method}: the check of job {JobId} disagreed with machine {NodeId}, marked before {Marked}", nameof(SetNodeDisputeAsync), jobId, nodeId, isDisputed);
            return new NodeDisputeResult(isDisputed ? NodeTransitionOutcome.Repeated : NodeTransitionOutcome.Done, count_Earlier >= DiGi.Node.Constants.Limit.OwnerClearableDisputes, machineName);
        }
    }
}
