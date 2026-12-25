using DiGi.Node.Enums;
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
        /// Says which action a run with this target is: on own machines, or on shared ones. "Any machine I can use" is always the
        /// shared action (19 §4).
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userId">The account.</param>
        /// <param name="nodeJobTarget">The target.</param>
        /// <param name="nodeId">The machine, with the target Node.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The action.</returns>
        public static async Task<NodePermissionAction> NodeRunPermissionActionAsync(this NpgsqlConnection npgsqlConnection, int userId, NodeJobTarget nodeJobTarget, Guid? nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (nodeJobTarget == NodeJobTarget.OwnNodes)
            {
                return NodePermissionAction.RunOnOwnMachines;
            }

            if (nodeJobTarget != NodeJobTarget.Node || nodeId is not Guid nodeId_Temp)
            {
                return NodePermissionAction.RunOnSharedMachines;
            }

            await using NpgsqlCommand npgsqlCommand = new($"SELECT EXISTS (SELECT 1 FROM {Constants.TableName.NodeAccess} WHERE node_id = @node_id AND user_id = @user_id AND role = 1 AND accepted_at IS NOT NULL AND revoked_at IS NULL);", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId_Temp });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

            return await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is true ? NodePermissionAction.RunOnOwnMachines : NodePermissionAction.RunOnSharedMachines;
        }
    }
}
