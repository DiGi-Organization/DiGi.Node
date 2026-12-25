using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Records one event for the creator of each job, with the script, the reason and the machine. It is called inside the transaction of the change it records, after the change.
        /// <para>Only an owner of the machine is told its Windows name; anybody else gets the name it was given, if any (07 §7).</para>
        /// <para>A job of a workflow gets none: a workflow is told about as a whole (17 §3.5).</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="jobIds">The jobs.</param>
        /// <param name="nodeEventType">What happened.</param>
        /// <param name="nodeEventSeverity">How loudly it is told.</param>
        /// <param name="nodeEventActor">Who caused it.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of events written, or -1 without a connection.</returns>
        public static async Task<int> InsertNodeJobEventAsync(this NpgsqlConnection? npgsqlConnection, IEnumerable<Guid>? jobIds, NodeEventType nodeEventType, NodeEventSeverity nodeEventSeverity, NodeEventActor nodeEventActor, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return -1;
            }

            Guid[] ids = jobIds?.ToArray() ?? [];
            if (ids.Length == 0)
            {
                return 0;
            }

            string commandText = $@"
                INSERT INTO {Constants.TableName.Event} (id, recipient_user_id, recipient_email, type, severity, actor, node_id, job_id, data)
                SELECT gen_random_uuid(), j.user_id, j.email, @type, @severity, @actor, CASE WHEN @type = {(int)NodeEventType.ApprovalRequested} THEN j.node_id ELSE j.claimed_node_id END, j.id,
                    jsonb_build_object('packageName', p.name, 'packageVersion', p.version, 'reason', j.reason, 'tokenName', j.permission ->> 'TokenName', 'allowedBy', j.permission ->> 'AllowedBy', 'machineName', CASE WHEN EXISTS (SELECT 1 FROM {Constants.TableName.NodeAccess} a WHERE a.node_id = n.id AND a.user_id = j.user_id AND a.role = {((int)NodeAccessRole.Owner).ToString(CultureInfo.InvariantCulture)} AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL) THEN COALESCE(n.display_name, n.machine_name) ELSE n.display_name END)
                FROM {Constants.TableName.Job} j
                JOIN {Constants.TableName.Package} p ON p.id = j.package_id
                LEFT JOIN {Constants.TableName.Node} n ON n.id = CASE WHEN @type = {(int)NodeEventType.ApprovalRequested} THEN j.node_id ELSE j.claimed_node_id END
                WHERE j.id = ANY(@ids) AND j.workflow_id IS NULL;";

            int result = 0;
            foreach (Guid[] ids_Batch in ids.Chunk(1000))
            {
                await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("ids", NpgsqlDbType.Array | NpgsqlDbType.Uuid) { Value = ids_Batch });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("type", NpgsqlDbType.Smallint) { Value = (short)nodeEventType });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("severity", NpgsqlDbType.Smallint) { Value = (short)nodeEventSeverity });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("actor", NpgsqlDbType.Smallint) { Value = (short)nodeEventActor });
                result += await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            return result;
        }
    }
}
