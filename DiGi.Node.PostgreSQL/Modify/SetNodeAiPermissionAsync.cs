using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Enums;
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
    public static partial class Modify
    {
        /// <summary>
        /// Saves the permissions of one AI subject (19 §6). The moment a rule was made and the model that asked for it are the
        /// server's: they are kept from the saved rule, never taken from the request. A change that loosens needs a fresh session
        /// and leaves a Security event.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="nodeUser">The account.</param>
        /// <param name="nodePermissionSubject">The kind of the subject.</param>
        /// <param name="accessTokenId">The access token, or null for the AI Assistant.</param>
        /// <param name="tokenName">The name of the token, for the event.</param>
        /// <param name="nodePermissionSettings">The new permissions.</param>
        /// <param name="isSessionFresh">Whether the user signed in within the last hour.</param>
        /// <param name="isCancelJobs">Whether to also cancel the queued and running jobs of the subject.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What happened, why it cannot be saved when it is invalid, and the machines that have to stop a job.</returns>
        public static async Task<(NodeAiOutcome Outcome, string? Error, List<Guid> NodeIds)> SetNodeAiPermissionAsync(
            this NpgsqlConnection? npgsqlConnection,
            NodeUser? nodeUser,
            NodePermissionSubject nodePermissionSubject,
            Guid? accessTokenId,
            string? tokenName,
            NodePermissionSettings? nodePermissionSettings,
            bool isSessionFresh,
            bool isCancelJobs,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || nodeUser is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return (NodeAiOutcome.Undefined, null, []);
            }

            if (nodePermissionSubject != NodePermissionSubject.Assistant && nodePermissionSubject != NodePermissionSubject.AccessToken
                || (nodePermissionSubject == NodePermissionSubject.AccessToken) != (accessTokenId is not null))
            {
                return (NodeAiOutcome.Invalid, "subject names the AI Assistant, or an access token with its id.", []);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);
            await npgsqlConnection.LockNodeAccountAsync(nodeUser.UserId, commandTimeout, cancellationToken);

            List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(nodeUser.UserId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            if (nodeSettingResults is null)
            {
                return (NodeAiOutcome.Undefined, null, []);
            }

            string? error = nodePermissionSettings.NodePermissionSettingsError(
                nodeSettingResults.First(x => x.Key == "jobs.maxActive").Value,
                nodeSettingResults.First(x => x.Key == "jobs.maxPerHour").Value,
                nodeSettingResults.First(x => x.Key == "workflows.maxRunning").Value);
            if (error is not null || nodePermissionSettings is null)
            {
                return (NodeAiOutcome.Invalid, error, []);
            }

            (NodePermissionSettings? nodePermissionSettings_Old, _) = await npgsqlConnection.NodeAiPermissionAsync(nodeUser.UserId, nodePermissionSubject, accessTokenId, commandTimeout, cancellationToken);
            List<NodePermissionRule> nodePermissionRules_Old = nodePermissionSettings_Old?.Rules ?? [];

            Guid[] nodeIds_Named = nodePermissionSettings.Rules?.Where(x => x.NodeId is not null && !nodePermissionRules_Old.Any(y => y.NodeId == x.NodeId)).Select(x => x.NodeId!.Value).Distinct().ToArray() ?? [];
            if (nodeIds_Named.Length != 0)
            {
                string commandText = $@"
                    SELECT count(*) FROM {Constants.TableName.NodeAccess} a JOIN {Constants.TableName.Node} n ON n.id = a.node_id
                    WHERE a.node_id = ANY (@node_ids) AND a.user_id = @user_id AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL AND n.revoked_at IS NULL;";

                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeUser.UserId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = nodeIds_Named });
                if (await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is not long count || count != nodeIds_Named.Length)
                {
                    return (NodeAiOutcome.NotFound, "A rule names a machine you cannot use.", []);
                }
            }

            static bool IsSame(NodePermissionRule nodePermissionRule_1, NodePermissionRule nodePermissionRule_2)
            {
                return nodePermissionRule_1.Action == nodePermissionRule_2.Action && nodePermissionRule_1.PackageName == nodePermissionRule_2.PackageName
                    && nodePermissionRule_1.PackageTrust == nodePermissionRule_2.PackageTrust && nodePermissionRule_1.NodeId == nodePermissionRule_2.NodeId
                    && nodePermissionRule_1.Permission == nodePermissionRule_2.Permission;
            }

            List<NodePermissionRule> nodePermissionRules = [];
            foreach (NodePermissionRule nodePermissionRule in nodePermissionSettings.Rules ?? [])
            {
                NodePermissionRule? nodePermissionRule_Old = nodePermissionRules_Old.FirstOrDefault(x => IsSame(x, nodePermissionRule));
                nodePermissionRules.Add(new NodePermissionRule(nodePermissionRule.Action, nodePermissionRule.PackageName, nodePermissionRule.PackageTrust, nodePermissionRule.NodeId, nodePermissionRule.Permission,
                    nodePermissionRule_Old?.CreatedAt ?? DateTimeOffset.UtcNow, nodePermissionRule_Old?.CreatedByModel, nodePermissionRule_Old?.CreatedByModelId));
            }

            NodePermissionSettings nodePermissionSettings_New = new(nodePermissionSettings.Mode, nodePermissionSettings.Choices, nodePermissionRules, nodePermissionSettings.Limits);

            bool isLoosened = nodePermissionSettings_Old.IsNodePermissionLoosened(nodePermissionSettings_New);
            if (isLoosened && !isSessionFresh)
            {
                return (NodeAiOutcome.SessionNotFresh, null, []);
            }

            if (!await npgsqlConnection.SaveNodeAiPermissionAsync(nodeUser, nodePermissionSubject, accessTokenId, nodePermissionSettings_New, commandTimeout, cancellationToken))
            {
                return (NodeAiOutcome.Invalid, "The permissions are too large.", []);
            }

            if (isLoosened)
            {
                JsonObject data = new()
                {
                    ["tokenName"] = tokenName,
                    ["subject"] = (int)nodePermissionSubject,
                };
                await npgsqlConnection.InsertNodeEventAsync(nodeUser, NodeEventType.PermissionsLoosened, NodeEventSeverity.Security, NodeEventActor.User, data, commandTimeout, cancellationToken);
            }

            List<Guid> nodeIds = [];
            if (isCancelJobs)
            {
                NodeJobCreator nodeJobCreator = nodePermissionSubject == NodePermissionSubject.AccessToken ? NodeJobCreator.AccessToken : NodeJobCreator.Assistant;
                List<Guid>? nodeIds_Cancel = await npgsqlConnection.CancelNodeAiJobsAsync(nodeUser.UserId, nodeJobCreator, accessTokenId, false, NodeJobReason.User, NodeEventActor.User, commandTimeout, cancellationToken);
                if (nodeIds_Cancel is null)
                {
                    return (NodeAiOutcome.Undefined, null, []);
                }

                nodeIds = nodeIds_Cancel;
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);

            return (NodeAiOutcome.Done, null, nodeIds);
        }
    }
}
