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
        /// The user's Run for a job of an AI model that waits (19 §5): the pause switch, the permissions and the limits are checked
        /// again, so an action that is now denied stays denied. The caller has checked access to the machines and fit.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="nodeUser">The account.</param>
        /// <param name="nodeJobTarget">The target to run it with.</param>
        /// <param name="nodeId">The machine, with the target Node.</param>
        /// <param name="packageManifest">The script of the job.</param>
        /// <param name="nodeIds">The machines it may go to.</param>
        /// <param name="preferredNodeIds">The machines that get a head start.</param>
        /// <param name="isAlways">Whether to allow the same from now on; the caller has checked that the session is fresh.</param>
        /// <param name="minimumWindowsBuild">The oldest Windows build that gets jobs, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What happened, and the machine with a head start.</returns>
        public static async Task<(NodeAiOutcome Outcome, Guid? PreferredNodeId)> ApproveNodeJobAsync(
            this NpgsqlConnection? npgsqlConnection,
            Guid jobId,
            NodeUser? nodeUser,
            NodeJobTarget nodeJobTarget,
            Guid? nodeId,
            PackageManifest? packageManifest,
            IReadOnlyList<Guid>? nodeIds,
            IReadOnlyList<Guid>? preferredNodeIds,
            bool isAlways,
            int? minimumWindowsBuild = null,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || nodeUser is null || packageManifest?.Name is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return (NodeAiOutcome.Undefined, null);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
            await npgsqlConnection.LockNodeAccountAsync(nodeUser.UserId, commandTimeout, cancellationToken);

            NodeJobStatus nodeJobStatus;
            NodeJobCreator nodeJobCreator;
            Guid? accessTokenId;
            NodeJobPermission? nodeJobPermission;
            string? createdByModel;
            Guid? createdByModelId;
            string commandText_Job = $@"
                SELECT j.status, j.created_by, j.access_token_id, j.permission::text AS permission, p.disabled_at IS NOT NULL AS is_disabled, j.created_by_model, j.created_by_model_id
                FROM {Constants.TableName.Job} j JOIN {Constants.TableName.Package} p ON p.id = j.package_id
                WHERE j.id = @id AND j.user_id = @user_id AND j.workflow_id IS NULL FOR UPDATE OF j;";

            bool isDisabled;
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Job, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeUser.UserId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return (NodeAiOutcome.NotFound, null);
                }

                nodeJobStatus = (NodeJobStatus)npgsqlDataReader.GetInt16(0);
                nodeJobCreator = (NodeJobCreator)npgsqlDataReader.GetInt16(1);
                accessTokenId = npgsqlDataReader["access_token_id"] as Guid?;
                nodeJobPermission = DiGi.Node.PostgreSQL.Create.NodeJobPermission(npgsqlDataReader["permission"] as string);
                isDisabled = npgsqlDataReader.GetBoolean(4);
                createdByModel = npgsqlDataReader["created_by_model"] as string;
                createdByModelId = npgsqlDataReader["created_by_model_id"] as Guid?;
            }

            if (nodeJobStatus != NodeJobStatus.AwaitingApproval)
            {
                return (nodeJobPermission?.Approved == true && (int)nodeJobStatus < 10 ? NodeAiOutcome.Repeated : NodeAiOutcome.Conflict, null);
            }

            if (isDisabled)
            {
                return (NodeAiOutcome.Conflict, null);
            }

            List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(nodeUser.UserId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            if (nodeSettingResults is null || await npgsqlConnection.IsNodeServiceStoppedAsync(commandTimeout, cancellationToken) != false)
            {
                return (NodeAiOutcome.Unavailable, null);
            }

            NodePermissionAction nodePermissionAction = await npgsqlConnection.NodeRunPermissionActionAsync(nodeUser.UserId, nodeJobTarget, nodeId, commandTimeout, cancellationToken);
            NodeAiRun nodeAiRun = new(nodeJobCreator, accessTokenId, nodeJobPermission?.TokenName, nodeJobPermission?.Reason, nodePermissionAction, [packageManifest], nodeIds);

            NodeAiDecision nodeAiDecision = await npgsqlConnection.NodeAiDecisionAsync(nodeUser.UserId, nodeAiRun, commandTimeout, cancellationToken);
            if (nodeAiDecision.IsPaused)
            {
                return (NodeAiOutcome.AiPaused, null);
            }

            if (nodeAiDecision.Permission == NodePermission.Deny)
            {
                return (NodeAiOutcome.AiDenied, null);
            }

            await using (NpgsqlCommand npgsqlCommand = new($"SELECT {DiGi.Node.PostgreSQL.Query.NodeActiveCountCondition()};", npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeUser.UserId });
                if (await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is long count && count >= nodeSettingResults.First(x => x.Key == "jobs.maxActive").Value)
                {
                    return (NodeAiOutcome.LimitReached, null);
                }
            }

            if (await npgsqlConnection.IsNodeAiLimitReachedAsync(nodeUser.UserId, nodeAiRun, nodeAiDecision.Settings, false, false, false, commandTimeout, cancellationToken))
            {
                return (NodeAiOutcome.LimitReached, null);
            }

            if (isAlways)
            {
                if (packageManifest.Trust != PackageTrust.System)
                {
                    return (NodeAiOutcome.Invalid, null);
                }

                // The narrowest rule: this script on this machine, or on own machines for "any of my machines".
                NodePermissionRule nodePermissionRule = new(nodePermissionAction, packageManifest.Name, packageManifest.Trust, nodeJobTarget == NodeJobTarget.Node ? nodeId : null, NodePermission.Allow, DateTimeOffset.UtcNow, createdByModel, createdByModelId);
                if (!await npgsqlConnection.AddNodeAiRulesAsync(nodeUser, nodeAiRun.Subject, accessTokenId, nodeAiRun.TokenName, [nodePermissionRule], commandTimeout, cancellationToken))
                {
                    return (NodeAiOutcome.Invalid, null);
                }
            }

            NodeJobPermission nodeJobPermission_Approved = new(nodeJobPermission?.Permission ?? NodePermission.Ask, nodeJobPermission?.Rule, nodeAiDecision.SharedData, nodeJobPermission?.Reason, nodeJobPermission?.TokenName, null, true);
            string commandText = $@"
                UPDATE {Constants.TableName.Job} SET status = 1, target = @target, node_id = @node_id, permission = @permission, allowed_node_ids = @allowed_node_ids
                WHERE id = @id;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("target", NpgsqlDbType.Smallint) { Value = (short)nodeJobTarget });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = (object?)nodeId ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("permission", NpgsqlDbType.Jsonb) { Value = Core.Convert.ToSystem_String(nodeJobPermission_Approved) });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("allowed_node_ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = nodeJobTarget == NodeJobTarget.Node ? DBNull.Value : nodeAiRun.NodeIds.ToArray() });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            Guid? preferredNodeId = await npgsqlConnection.SetNodeJobPreferredNodeAsync(jobId, preferredNodeIds, minimumWindowsBuild, commandTimeout, cancellationToken);
            await npgsqlConnection.InsertNodeJobEventAsync([jobId], NodeEventType.JobCreated, NodeEventSeverity.Info, nodeJobCreator == NodeJobCreator.AccessToken ? NodeEventActor.AccessToken : NodeEventActor.Assistant, commandTimeout, cancellationToken);

            await npgsqlConnection.ResolveNodeDecisionsAsync([nodeUser.UserId], commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);

            return (NodeAiOutcome.Done, preferredNodeId);
        }
    }
}
