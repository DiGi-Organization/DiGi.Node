using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Answers one run an AI model asks for: the pause switch first, then the permissions of its subject for every script and
        /// machine of the run (19 §4). A run that would write shared data with the choice Ask waits for the user even when the run
        /// alone is allowed.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection; the caller holds the lock of the account.</param>
        /// <param name="userId">The account.</param>
        /// <param name="nodeAiRun">The run.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The decision.</returns>
        public static async Task<NodeAiDecision> NodeAiDecisionAsync(this NpgsqlConnection npgsqlConnection, int userId, NodeAiRun nodeAiRun, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (await npgsqlConnection.IsNodeAiPausedAsync(userId, commandTimeout, cancellationToken))
            {
                return new NodeAiDecision(true, NodePermission.Deny, null, false, null);
            }

            (NodePermissionSettings? nodePermissionSettings, _) = await npgsqlConnection.NodeAiPermissionAsync(userId, nodeAiRun.Subject, nodeAiRun.AccessTokenId, commandTimeout, cancellationToken);

            List<(string? Name, PackageTrust Trust)> packages = [];
            foreach ((string name, PackageTrust packageTrust) in nodeAiRun.Packages)
            {
                packages.Add((name, packageTrust));
            }

            if (packages.Count == 0)
            {
                packages.Add((null, PackageTrust.Undefined));
            }

            NodePermission nodePermission = NodePermission.Allow;
            NodePermissionRule? nodePermissionRule = null;
            foreach ((string? name, PackageTrust packageTrust) in packages)
            {
                DiGi.Node.Classes.NodePermissionResult nodePermissionResult = nodePermissionSettings.NodePermissionResult(nodeAiRun.Action, name, packageTrust, nodeAiRun.NodeIds);
                if (nodePermissionResult.Permission < nodePermission || (nodePermissionResult.Permission == nodePermission && nodePermissionRule is null))
                {
                    nodePermission = nodePermissionResult.Permission;
                    nodePermissionRule = nodePermissionResult.Rule;
                }
            }

            bool sharedData = false;
            if (nodeAiRun.ChangesSharedData && nodePermission != NodePermission.Deny)
            {
                // A rule can name one script, so each is asked for; the strictest answer wins, as above.
                sharedData = packages.TrueForAll(x => nodePermissionSettings.NodePermissionResult(NodePermissionAction.ChangeSharedData, x.Name, x.Trust, nodeAiRun.NodeIds).Permission == NodePermission.Ask);
                if (sharedData && nodePermission == NodePermission.Allow)
                {
                    nodePermission = NodePermission.Ask;
                    nodePermissionRule = null;
                }
            }

            return new NodeAiDecision(false, nodePermission, nodePermissionRule, sharedData, nodePermissionSettings);
        }
    }
}
