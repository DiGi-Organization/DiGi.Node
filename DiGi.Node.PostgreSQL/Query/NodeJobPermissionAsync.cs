using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Makes the record stored with a job or a workflow of an AI model, with the words on what allowed it (19 §6).
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="nodeAiRun">The run.</param>
        /// <param name="nodeAiDecision">The decision on it.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The record.</returns>
        public static async Task<NodeJobPermission> NodeJobPermissionAsync(this NpgsqlConnection npgsqlConnection, NodeAiRun nodeAiRun, NodeAiDecision nodeAiDecision, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            string? allowedBy = null;
            if (nodeAiDecision.Permission == NodePermission.Allow)
            {
                if (nodeAiDecision.Rule is NodePermissionRule nodePermissionRule)
                {
                    string? machineName = null;
                    if (nodePermissionRule.NodeId is Guid nodeId)
                    {
                        await using NpgsqlCommand npgsqlCommand = new($"SELECT COALESCE(display_name, machine_name) FROM {Constants.TableName.Node} WHERE id = @id;", npgsqlConnection);
                        npgsqlCommand.CommandTimeout = commandTimeout;
                        npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });
                        machineName = await npgsqlCommand.ExecuteScalarAsync(cancellationToken) as string;
                    }

                    allowedBy = $"your rule: {nodePermissionRule.PackageName ?? "any script"} on {machineName ?? "any machine"}";
                }
                else
                {
                    allowedBy = "the mode of the AI permissions";
                }
            }

            return new NodeJobPermission(nodeAiDecision.Permission, nodeAiDecision.Rule, nodeAiDecision.SharedData, nodeAiRun.Reason, nodeAiRun.TokenName, allowedBy, false);
        }
    }
}
