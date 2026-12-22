using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Writes the events that only time causes for a machine (17 §7.2): it went offline while it held a job, it has been offline for 24 hours, it came back after that, and it has been unused for 83 days.
        /// <para>Each is told once per silence of the machine, and a short flap of less than ten minutes is one event. One event per machine, not one per job it held: the owners are told, and for a job that is interrupted also its creator, never the creator of a workflow's job. The caller skips this in the startup grace.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of events written, or -1 without a connection.</returns>
        public static async Task<int> InsertNodeMachineTimelyEventsAsync(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return -1;
            }

            string role_Owner = ((int)NodeAccessRole.Owner).ToString(CultureInfo.InvariantCulture);
            string status_Interrupted = ((int)NodeJobStatus.Interrupted).ToString(CultureInfo.InvariantCulture);
            string actor = ((int)NodeEventActor.System).ToString(CultureInfo.InvariantCulture);

            string owners = $@"SELECT a.user_id, a.email FROM {Constants.TableName.NodeAccess} a
                    WHERE a.node_id = n.id AND a.role = {role_Owner} AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL";

            string Insert(NodeEventType nodeEventType, NodeEventSeverity nodeEventSeverity, string recipients, string condition, string data) => $@"
                INSERT INTO {Constants.TableName.Event} (id, recipient_user_id, recipient_email, type, severity, actor, node_id, data)
                SELECT gen_random_uuid(), r.user_id, r.email, {((int)nodeEventType).ToString(CultureInfo.InvariantCulture)}, {((int)nodeEventSeverity).ToString(CultureInfo.InvariantCulture)}, {actor}, n.id, {data}
                FROM {Constants.TableName.Node} n
                CROSS JOIN LATERAL (SELECT DISTINCT ON (x.user_id) x.user_id, x.email FROM ({recipients}) x ORDER BY x.user_id) r
                WHERE n.revoked_at IS NULL AND {condition};";

            string data_Machine = "jsonb_build_object('machineName', COALESCE(n.display_name, n.machine_name))";
            string Told(NodeEventType nodeEventType, string since) => $"SELECT 1 FROM {Constants.TableName.Event} e WHERE e.node_id = n.id AND e.type = {((int)nodeEventType).ToString(CultureInfo.InvariantCulture)} AND e.created_at > {since}";

            string commandText_OfflineWithJob = Insert(
                NodeEventType.NodeOfflineWithJob,
                NodeEventSeverity.Warning,
                $@"{owners} UNION ALL SELECT j.user_id, j.email FROM {Constants.TableName.Job} j WHERE j.claimed_node_id = n.id AND j.status = {status_Interrupted} AND j.workflow_id IS NULL",
                $@"n.last_seen_at < now() - @lease
                  AND EXISTS (SELECT 1 FROM {Constants.TableName.Job} j WHERE j.claimed_node_id = n.id AND j.status = {status_Interrupted})
                  AND NOT EXISTS ({Told(NodeEventType.NodeOfflineWithJob, "LEAST(n.last_seen_at, now() - interval '10 minutes')")})",
                // The creator of a job may be a member of the machine, who is not told its Windows name (07 §7).
                $"jsonb_build_object('machineName', CASE WHEN EXISTS (SELECT 1 FROM ({owners}) o WHERE o.user_id = r.user_id) THEN COALESCE(n.display_name, n.machine_name) ELSE n.display_name END)");

            string commandText_Offline = Insert(
                NodeEventType.NodeOffline,
                NodeEventSeverity.Notice,
                owners,
                $@"n.last_seen_at < now() - interval '24 hours' AND n.last_seen_at >= now() - @unused_soon
                  AND NOT EXISTS ({Told(NodeEventType.NodeOffline, "n.last_seen_at")})",
                data_Machine);

            // Told as back when the machine was heard from after it was reported offline, and not yet told so.
            string reported = $"(SELECT max(e.created_at) FROM {Constants.TableName.Event} e WHERE e.node_id = n.id AND e.type = {((int)NodeEventType.NodeOffline).ToString(CultureInfo.InvariantCulture)})";
            string commandText_Returned = Insert(
                NodeEventType.NodeReturned,
                NodeEventSeverity.Notice,
                owners,
                $@"n.last_seen_at > {reported} AND NOT EXISTS ({Told(NodeEventType.NodeReturned, reported)})",
                data_Machine);

            string commandText_UnusedSoon = Insert(
                NodeEventType.NodeUnusedSoon,
                NodeEventSeverity.Warning,
                owners,
                $@"COALESCE(n.last_seen_at, n.created_at) < now() - @unused_soon AND COALESCE(n.last_seen_at, n.created_at) > now() - @unused
                  AND NOT EXISTS ({Told(NodeEventType.NodeUnusedSoon, "COALESCE(n.last_seen_at, n.created_at)")})",
                "jsonb_build_object('machineName', COALESCE(n.display_name, n.machine_name), 'days', 7)");

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            await using NpgsqlCommand npgsqlCommand = new(commandText_Returned + commandText_OfflineWithJob + commandText_Offline + commandText_UnusedSoon, npgsqlConnection, npgsqlTransaction);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("lease", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.Lease });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("unused", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.UnusedKey });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("unused_soon", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.UnusedKey - TimeSpan.FromDays(7) });

            int result = await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);

            return result;
        }
    }
}
