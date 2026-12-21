using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Records one event about a machine for each of its active owners, with the name of the machine. It is called inside the transaction of the change it records.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="nodeId">The machine.</param>
        /// <param name="nodeEventType">What happened.</param>
        /// <param name="nodeEventSeverity">How loudly it is told.</param>
        /// <param name="nodeEventActor">Who caused it.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of events written, or -1 without a connection.</returns>
        public static async Task<int> InsertNodeOwnerEventAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, NodeEventType nodeEventType, NodeEventSeverity nodeEventSeverity, NodeEventActor nodeEventActor, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return -1;
            }

            string commandText = $@"
                INSERT INTO {Constants.TableName.Event} (id, recipient_user_id, recipient_email, type, severity, actor, node_id, data)
                SELECT gen_random_uuid(), a.user_id, a.email, @type, @severity, @actor, n.id, jsonb_build_object('machineName', COALESCE(n.display_name, n.machine_name))
                FROM {Constants.TableName.NodeAccess} a
                JOIN {Constants.TableName.Node} n ON n.id = a.node_id
                WHERE a.node_id = @node_id AND a.role = 1 AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("type", NpgsqlDbType.Smallint) { Value = (short)nodeEventType });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("severity", NpgsqlDbType.Smallint) { Value = (short)nodeEventSeverity });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("actor", NpgsqlDbType.Smallint) { Value = (short)nodeEventActor });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
