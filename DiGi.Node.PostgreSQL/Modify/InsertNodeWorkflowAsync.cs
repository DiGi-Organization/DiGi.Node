using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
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
        /// Stores a new workflow with its steps, all waiting. <c>AdvanceNodeWorkflowAsync</c> makes the jobs.
        /// <para>The definition and the parameters must be checked before. Here only what other requests of the account can change at the same time is checked again: the request id, the limits, the artifacts and the storage.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="nodeWorkflowRun">The run.</param>
        /// <param name="reservedBytes">The storage to reserve for its outputs.</param>
        /// <param name="nodeAiRun">The run as the AI permissions need it, required when a model asks and refused when the user does, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What happened, and the workflow.</returns>
        public static async Task<NodeWorkflowInsertResult> InsertNodeWorkflowAsync(this NpgsqlConnection? npgsqlConnection, NodeWorkflowRun? nodeWorkflowRun, long reservedBytes, NodeAiRun? nodeAiRun = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return new NodeWorkflowInsertResult(NodeInsertOutcome.Undefined);
            }

            if (nodeWorkflowRun is null || nodeWorkflowRun.NodeUser.UserId <= 0 || string.IsNullOrWhiteSpace(nodeWorkflowRun.NodeUser.Email) || nodeWorkflowRun.Target == NodeJobTarget.Undefined || (nodeWorkflowRun.Target == NodeJobTarget.Node) != (nodeWorkflowRun.NodeId is not null)
                || nodeWorkflowRun.CreatedBy == NodeJobCreator.Undefined
                || (nodeWorkflowRun.CreatedBy == NodeJobCreator.User) != (nodeAiRun is null) || (nodeAiRun is not null && nodeAiRun.CreatedBy != nodeWorkflowRun.CreatedBy) || nodeWorkflowRun.NodeWorkflow.Steps is not { Count: > 0 } nodeWorkflowSteps || !nodeWorkflowSteps.TrueForAll(x => x.Id is not null && nodeWorkflowRun.PackageSha256s.ContainsKey(x.Id)))
            {
                return new NodeWorkflowInsertResult(NodeInsertOutcome.Invalid);
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return new NodeWorkflowInsertResult(NodeInsertOutcome.Undefined);
            }

            int userId = nodeWorkflowRun.NodeUser.UserId;

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
            await npgsqlConnection.LockNodeAccountAsync(userId, commandTimeout, cancellationToken);

            if (nodeWorkflowRun.RequestId is Guid requestId
                && await npgsqlConnection.NodeWorkflowIdByRequestIdAsync(userId, requestId, nodeWorkflowRun.NodeWorkflow.Name, nodeWorkflowRun.NodeWorkflow.Version, nodeWorkflowRun.ParametersJson, nodeWorkflowRun.Target, nodeWorkflowRun.NodeId, nodeWorkflowRun.IsTrial, commandTimeout, cancellationToken) is NodeWorkflowInsertResult nodeWorkflowInsertResult)
            {
                return nodeWorkflowInsertResult;
            }

            List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(userId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            if (nodeSettingResults is null || await npgsqlConnection.IsNodeServiceStoppedAsync(commandTimeout, cancellationToken) != false)
            {
                return new NodeWorkflowInsertResult(NodeInsertOutcome.Unavailable);
            }

            List<string> sha256s = nodeWorkflowRun.NodeWorkflow.NodeWorkflowInputArtifactIds(nodeWorkflowRun.ParametersJson);
            if ((await npgsqlConnection.NodeArtifactItemsAsync(userId, sha256s, commandTimeout, cancellationToken))?.Count != sha256s.Count)
            {
                return new NodeWorkflowInsertResult(NodeInsertOutcome.NotFound);
            }

            NodeAiDecision? nodeAiDecision = null;
            if (nodeAiRun is not null)
            {
                nodeAiDecision = await npgsqlConnection.NodeAiDecisionAsync(userId, nodeAiRun, commandTimeout, cancellationToken);
                if (nodeAiDecision.IsPaused)
                {
                    return new NodeWorkflowInsertResult(NodeInsertOutcome.AiPaused);
                }

                if (nodeAiDecision.Permission == NodePermission.Deny)
                {
                    return new NodeWorkflowInsertResult(NodeInsertOutcome.AiDenied);
                }
            }

            bool isWaiting = nodeAiDecision?.Permission == NodePermission.Ask;

            string commandText_Check = $@"
                SELECT
                    (SELECT count(*) FROM {Constants.TableName.Workflow} WHERE owner_user_id = @user_id AND status < 10 AND status <> 6),
                    {DiGi.Node.PostgreSQL.Query.NodeActiveCountCondition()},
                    {DiGi.Node.PostgreSQL.Query.NodeHourCountCondition()};";

            await using (NpgsqlCommand npgsqlCommand = new(commandText_Check, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                await npgsqlDataReader.ReadAsync(cancellationToken);

                if ((!isWaiting && npgsqlDataReader.GetInt64(0) >= nodeSettingResults.First(x => x.Key == "workflows.maxRunning").Value)
                    || (!isWaiting && npgsqlDataReader.GetInt64(1) >= nodeSettingResults.First(x => x.Key == "jobs.maxActive").Value)
                    || npgsqlDataReader.GetInt64(2) >= nodeSettingResults.First(x => x.Key == "jobs.maxPerHour").Value)
                {
                    return new NodeWorkflowInsertResult(NodeInsertOutcome.LimitReached);
                }
            }

            NodeArtifactUsage? nodeArtifactUsage = await npgsqlConnection.NodeArtifactUsageAsync(userId, commandTimeout, cancellationToken);
            if (nodeArtifactUsage is null || nodeArtifactUsage.ReferenceBytes + nodeArtifactUsage.UploadBytes + nodeArtifactUsage.ReservedBytes + reservedBytes > nodeSettingResults.First(x => x.Key == "artifacts.quotaGB").Value * DiGi.Node.Constants.Limit.GigabyteBytes)
            {
                return new NodeWorkflowInsertResult(NodeInsertOutcome.QuotaExceeded);
            }

            NodeJobPermission? nodeJobPermission = null;
            if (nodeAiRun is not null && nodeAiDecision is not null)
            {
                if (await npgsqlConnection.IsNodeAiLimitReachedAsync(userId, nodeAiRun, nodeAiDecision.Settings, isWaiting, true, commandTimeout: commandTimeout, cancellationToken: cancellationToken))
                {
                    return new NodeWorkflowInsertResult(NodeInsertOutcome.LimitReached);
                }

                nodeJobPermission = await npgsqlConnection.NodeJobPermissionAsync(nodeAiRun, nodeAiDecision, commandTimeout, cancellationToken);
            }

            // The artifacts it is started with stay until it ends, however long that takes.
            string commandText = $@"
                INSERT INTO {Constants.TableName.Workflow} (id, owner_user_id, owner_email, request_id, definition_hash, definition, parameters, input_artifacts, target, node_id, status, reserved_bytes, created_by, access_token_id, permission, allowed_node_ids, trial, estimate)
                VALUES (@id, @user_id, @email, @request_id, @definition_hash, @definition, @parameters, @input_artifacts, @target, @node_id, @status, @reserved_bytes, @created_by, @access_token_id, @permission, @allowed_node_ids, @trial, @estimate);

                INSERT INTO {Constants.TableName.WorkflowStep} (workflow_id, step_id, package_hash, status)
                SELECT @id, s.step_id, s.package_hash, @step_status FROM unnest(@step_ids, @package_hashes) AS s(step_id, package_hash);

                UPDATE {Constants.TableName.ArtifactReference} SET expires_at = NULL WHERE owner_user_id = @user_id AND sha256 = ANY (@input_artifacts);";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeWorkflowRun.Id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = nodeWorkflowRun.NodeUser.Email });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("request_id", NpgsqlDbType.Uuid) { Value = (object?)nodeWorkflowRun.RequestId ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("trial", NpgsqlDbType.Boolean) { Value = nodeWorkflowRun.IsTrial });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("estimate", NpgsqlDbType.Jsonb) { Value = (object?)(nodeWorkflowRun.Estimate is null ? null : Core.Convert.ToSystem_String(nodeWorkflowRun.Estimate)) ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("definition_hash", NpgsqlDbType.Text) { Value = nodeWorkflowRun.DefinitionSha256 });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("definition", NpgsqlDbType.Jsonb) { Value = nodeWorkflowRun.NodeWorkflow.ToJsonObject()!.ToJsonString() });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("parameters", NpgsqlDbType.Jsonb) { Value = nodeWorkflowRun.ParametersJson });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("input_artifacts", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = sha256s.ToArray() });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("target", NpgsqlDbType.Smallint) { Value = (short)nodeWorkflowRun.Target });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = (object?)nodeWorkflowRun.NodeId ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Smallint) { Value = (short)(isWaiting ? NodeWorkflowStatus.AwaitingApproval : NodeWorkflowStatus.Running) });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("access_token_id", NpgsqlDbType.Uuid) { Value = (object?)nodeAiRun?.AccessTokenId ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("permission", NpgsqlDbType.Jsonb) { Value = (object?)(nodeJobPermission is null ? null : Core.Convert.ToSystem_String(nodeJobPermission)) ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("allowed_node_ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = nodeAiRun is null || nodeWorkflowRun.Target == NodeJobTarget.Node ? DBNull.Value : nodeAiRun.NodeIds.ToArray() });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("reserved_bytes", NpgsqlDbType.Bigint) { Value = reservedBytes });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("created_by", NpgsqlDbType.Smallint) { Value = (short)nodeWorkflowRun.CreatedBy });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("step_status", NpgsqlDbType.Smallint) { Value = (short)NodeWorkflowStepStatus.Waiting });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("step_ids", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = nodeWorkflowSteps.Select(x => x.Id!).ToArray() });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("package_hashes", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = nodeWorkflowSteps.Select(x => nodeWorkflowRun.PackageSha256s[x.Id!]).ToArray() });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            NodeEventActor nodeEventActor = nodeWorkflowRun.CreatedBy switch
            {
                NodeJobCreator.Assistant => NodeEventActor.Assistant,
                NodeJobCreator.AccessToken => NodeEventActor.AccessToken,
                _ => NodeEventActor.User,
            };

            NodeEventType nodeEventType = isWaiting ? NodeEventType.ApprovalRequested : NodeEventType.WorkflowStarted;
            NodeEventSeverity nodeEventSeverity = isWaiting ? NodeEventSeverity.Decision : nodeWorkflowRun.CreatedBy == NodeJobCreator.AccessToken ? NodeEventSeverity.Notice : NodeEventSeverity.Info;
            await npgsqlConnection.InsertNodeWorkflowEventAsync([nodeWorkflowRun.Id], nodeEventType, nodeEventSeverity, nodeEventActor, null, commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);

            return new NodeWorkflowInsertResult(NodeInsertOutcome.Inserted, nodeWorkflowRun.Id);
        }
    }
}
