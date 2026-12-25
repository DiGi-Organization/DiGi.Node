using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Npgsql;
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
        /// Adds the rules "Always allow" makes to the permissions of a subject, replacing a rule about the same, and leaves a
        /// Security event (19 §5).
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, inside a transaction that holds the lock of the account.</param>
        /// <param name="nodeUser">The account.</param>
        /// <param name="nodePermissionSubject">The kind of the subject.</param>
        /// <param name="accessTokenId">The access token, or null for the AI Assistant.</param>
        /// <param name="tokenName">The name of the token, for the event.</param>
        /// <param name="nodePermissionRules">The new rules.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>False when the saved permissions cannot be read or would hold too many rules.</returns>
        public static async Task<bool> AddNodeAiRulesAsync(this NpgsqlConnection npgsqlConnection, NodeUser nodeUser, NodePermissionSubject nodePermissionSubject, Guid? accessTokenId, string? tokenName, IEnumerable<NodePermissionRule> nodePermissionRules, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            (NodePermissionSettings? nodePermissionSettings, _) = await npgsqlConnection.NodeAiPermissionAsync(nodeUser.UserId, nodePermissionSubject, accessTokenId, commandTimeout, cancellationToken);
            if (nodePermissionSettings is null)
            {
                return false;
            }

            List<NodePermissionRule> nodePermissionRules_All = nodePermissionSettings.Rules ?? [];
            foreach (NodePermissionRule nodePermissionRule in nodePermissionRules)
            {
                nodePermissionRules_All.RemoveAll(x => x.Action == nodePermissionRule.Action && x.PackageName == nodePermissionRule.PackageName && x.PackageTrust == nodePermissionRule.PackageTrust && x.NodeId == nodePermissionRule.NodeId);
                nodePermissionRules_All.Add(nodePermissionRule);
            }

            if (nodePermissionRules_All.Count > DiGi.Node.Constants.Limit.AiRules
                || !await npgsqlConnection.SaveNodeAiPermissionAsync(nodeUser, nodePermissionSubject, accessTokenId, new NodePermissionSettings(nodePermissionSettings.Mode, nodePermissionSettings.Choices, nodePermissionRules_All, nodePermissionSettings.Limits), commandTimeout, cancellationToken))
            {
                return false;
            }

            JsonObject data = new()
            {
                ["tokenName"] = tokenName,
                ["subject"] = (int)nodePermissionSubject,
                ["packageName"] = nodePermissionRules.FirstOrDefault()?.PackageName,
            };
            return await npgsqlConnection.InsertNodeEventAsync(nodeUser, NodeEventType.PermissionsLoosened, NodeEventSeverity.Security, NodeEventActor.User, data, commandTimeout, cancellationToken);
        }
    }
}
