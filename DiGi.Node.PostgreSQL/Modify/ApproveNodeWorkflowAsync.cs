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
        /// The user's Run for a workflow of an AI model that waits (19 §5). As for a job, everything is checked again. A step that
        /// writes shared data may do so afterwards when the permissions ask about it, which this answers.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="nodeUser">The account.</param>
        /// <param name="nodeJobTarget">The target to run it with.</param>
        /// <param name="nodeId">The machine, with the target Node.</param>
        /// <param name="packageManifests">The scripts its steps run on machines.</param>
        /// <param name="nodeIds">The machines its jobs may go to.</param>
        /// <param name="isSharedData">Whether it has a step that writes shared data and the account may write it.</param>
        /// <param name="isAlways">Whether to allow the same from now on; the caller has checked that the session is fresh.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What happened.</returns>
        public static async Task<NodeAiOutcome> ApproveNodeWorkflowAsync(
            this NpgsqlConnection? npgsqlConnection,
            Guid workflowId,
            NodeUser? nodeUser,
            NodeJobTarget nodeJobTarget,
            Guid? nodeId,
            IReadOnlyList<PackageManifest>? packageManifests,
            IReadOnlyList<Guid>? nodeIds,
            bool isSharedData,
            bool isAlways,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || nodeUser is null || packageManifests is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return NodeAiOutcome.Undefined;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
            await npgsqlConnection.LockNodeAccountAsync(nodeUser.UserId, commandTimeout, cancellationToken);

            NodeWorkflowStatus nodeWorkflowStatus;
            NodeJobCreator nodeJobCreator;
            Guid? accessTokenId;
            NodeJobPermission? nodeJobPermission;
            long reservedBytes;
            await using (NpgsqlCommand npgsqlCommand = new($"SELECT status, created_by, access_token_id, permission::text AS permission, reserved_bytes FROM {Constants.TableName.Workflow} WHERE id = @id AND owner_user_id = @user_id FOR UPDATE;", npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = workflowId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeUser.UserId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return NodeAiOutcome.NotFound;
                }

                nodeWorkflowStatus = (NodeWorkflowStatus)npgsqlDataReader.GetInt16(0);
                nodeJobCreator = (NodeJobCreator)npgsqlDataReader.GetInt16(1);
                accessTokenId = npgsqlDataReader["access_token_id"] as Guid?;
                nodeJobPermission = DiGi.Node.PostgreSQL.Create.NodeJobPermission(npgsqlDataReader["permission"] as string);
                reservedBytes = npgsqlDataReader.GetInt64(4);
            }

            if (nodeWorkflowStatus != NodeWorkflowStatus.AwaitingApproval)
            {
                return nodeJobPermission?.Approved == true && (int)nodeWorkflowStatus < 10 ? NodeAiOutcome.Repeated : NodeAiOutcome.Conflict;
            }

            List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(nodeUser.UserId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            if (nodeSettingResults is null || await npgsqlConnection.IsNodeServiceStoppedAsync(commandTimeout, cancellationToken) != false)
            {
                return NodeAiOutcome.Unavailable;
            }

            NodePermissionAction nodePermissionAction = await npgsqlConnection.NodeRunPermissionActionAsync(nodeUser.UserId, nodeJobTarget, nodeId, commandTimeout, cancellationToken);
            NodeAiRun nodeAiRun = new(nodeJobCreator, accessTokenId, nodeJobPermission?.TokenName, nodeJobPermission?.Reason, nodePermissionAction, packageManifests, nodeIds, isSharedData);

            NodeAiDecision nodeAiDecision = await npgsqlConnection.NodeAiDecisionAsync(nodeUser.UserId, nodeAiRun, commandTimeout, cancellationToken);
            if (nodeAiDecision.IsPaused)
            {
                return NodeAiOutcome.AiPaused;
            }

            if (nodeAiDecision.Permission == NodePermission.Deny)
            {
                return NodeAiOutcome.AiDenied;
            }

            string commandText_Check = $@"
                SELECT
                    (SELECT count(*) FROM {Constants.TableName.Workflow} WHERE owner_user_id = @user_id AND status = 3),
                    {DiGi.Node.PostgreSQL.Query.NodeActiveCountCondition()};";

            await using (NpgsqlCommand npgsqlCommand = new(commandText_Check, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeUser.UserId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                await npgsqlDataReader.ReadAsync(cancellationToken);
                if (npgsqlDataReader.GetInt64(0) >= nodeSettingResults.First(x => x.Key == "workflows.maxRunning").Value
                    || npgsqlDataReader.GetInt64(1) >= nodeSettingResults.First(x => x.Key == "jobs.maxActive").Value)
                {
                    return NodeAiOutcome.LimitReached;
                }
            }

            if (await npgsqlConnection.IsNodeAiLimitReachedAsync(nodeUser.UserId, nodeAiRun, nodeAiDecision.Settings, false, true, false, commandTimeout, cancellationToken))
            {
                return NodeAiOutcome.LimitReached;
            }

            // Its storage was not counted while it waited.
            NodeArtifactUsage? nodeArtifactUsage = await npgsqlConnection.NodeArtifactUsageAsync(nodeUser.UserId, commandTimeout, cancellationToken);
            if (nodeArtifactUsage is null || nodeArtifactUsage.ReferenceBytes + nodeArtifactUsage.UploadBytes + nodeArtifactUsage.ReservedBytes + reservedBytes > nodeSettingResults.First(x => x.Key == "artifacts.quotaGB").Value * DiGi.Node.Constants.Limit.GigabyteBytes)
            {
                return NodeAiOutcome.LimitReached;
            }

            if (isAlways)
            {
                if (packageManifests.Any(x => x.Trust != PackageTrust.System || x.Name is null))
                {
                    return NodeAiOutcome.Invalid;
                }

                List<NodePermissionRule> nodePermissionRules = [.. packageManifests.Select(x => x.Name).Distinct().Select(x => new NodePermissionRule(nodePermissionAction, x, PackageTrust.System, nodeJobTarget == NodeJobTarget.Node ? nodeId : null, NodePermission.Allow, DateTimeOffset.UtcNow, null, null))];
                if (!await npgsqlConnection.AddNodeAiRulesAsync(nodeUser, nodeAiRun.Subject, accessTokenId, nodeAiRun.TokenName, nodePermissionRules, commandTimeout, cancellationToken))
                {
                    return NodeAiOutcome.Invalid;
                }
            }

            NodeJobPermission nodeJobPermission_Approved = new(nodeJobPermission?.Permission ?? NodePermission.Ask, nodeJobPermission?.Rule, nodeAiDecision.SharedData, nodeJobPermission?.Reason, nodeJobPermission?.TokenName, null, true);
            string commandText = $@"
                UPDATE {Constants.TableName.Workflow} SET status = @status, target = @target, node_id = @node_id, permission = @permission, allowed_node_ids = @allowed_node_ids
                WHERE id = @id;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = workflowId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Smallint) { Value = (short)NodeWorkflowStatus.Running });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("target", NpgsqlDbType.Smallint) { Value = (short)nodeJobTarget });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = (object?)nodeId ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("permission", NpgsqlDbType.Jsonb) { Value = Core.Convert.ToSystem_String(nodeJobPermission_Approved) });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("allowed_node_ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = nodeJobTarget == NodeJobTarget.Node ? DBNull.Value : nodeAiRun.NodeIds.ToArray() });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await npgsqlConnection.InsertNodeWorkflowEventAsync([workflowId], NodeEventType.WorkflowStarted, NodeEventSeverity.Info, nodeJobCreator == NodeJobCreator.AccessToken ? NodeEventActor.AccessToken : NodeEventActor.Assistant, null, commandTimeout, cancellationToken);
            await npgsqlConnection.ResolveNodeDecisionsAsync([nodeUser.UserId], commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);

            return NodeAiOutcome.Done;
        }
    }
}
