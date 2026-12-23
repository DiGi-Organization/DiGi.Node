using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the answer whether the machine could claim a job right now: the <c>jobAvailable</c> of the heartbeat (04 §3), an EXISTS form of the job selection of <see cref="Modify.ClaimNodeJobAsync"/> (05 §4).
        /// <para>Copied verbatim from the claim: the conditions of the access rows of the machine (accepted and not revoked, and the consent rule of the pairing account), the 24-hour rule behind a wider target (<c>any_machine</c> and <c>NOT @node_disputed</c>), the head start of another machine (<c>preferred_node_id</c> within <c>preferred_until</c>), an enabled package with <c>attempts</c> below <c>max_attempts</c>, the waiting owner's job that holds member jobs back (<c>owner_waiting</c>), the concurrency gate over the jobs the machine holds, and the fit of <see cref="NodeFitCondition"/> with the free budget — the package's runtime API against <c>node.runtime_api</c> and the other requirements of the row of the machine — beside the gates the claim applies from that row: <c>sandbox_ok</c> is true, <c>os_build</c> is known and not below the given minimum, and the specification, runtime API and budgets the claim reads as not ready when they are unknown.</para>
        /// <para>Not reproduced here, so the answer may say yes where the claim would refuse: the user directory (the claim drops the jobs of an account that no longer exists and needs an owner that still exists), the "the service is stopped" gate, and the locks and the sweep around the claim. The answer is only the hint that decides whether the machine asks for a job (04 §3.3).</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="nodeId">The identifier of the machine.</param>
        /// <param name="minimumWindowsBuild">The oldest Windows build that may run jobs, or null for no minimum.</param>
        /// <param name="jobId">The one job to ask about, for the head start of D57 (04 §3.4); null asks about every queued job.</param>
        /// <param name="isStepAllowed">False while the disk of the artifacts is nearly full: no job of a step is given out then (18 §4.6).</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when a job could be claimed now, false when none could (a machine that is gone or not ready included); null when the answer is unknown: the table is missing or without a connection.</returns>
        public static async Task<bool?> HasClaimableNodeJobAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, int? minimumWindowsBuild, Guid? jobId = null, bool isStepAllowed = true, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string role_Owner = ((int)NodeAccessRole.Owner).ToString(CultureInfo.InvariantCulture);
            string status_Queued = ((int)NodeJobStatus.Queued).ToString(CultureInfo.InvariantCulture);
            string status_Claimed = ((int)NodeJobStatus.Claimed).ToString(CultureInfo.InvariantCulture);
            string status_Running = ((int)NodeJobStatus.Running).ToString(CultureInfo.InvariantCulture);
            string status_CancelRequested = ((int)NodeJobStatus.CancelRequested).ToString(CultureInfo.InvariantCulture);
            string target_OwnNodes = ((int)NodeJobTarget.OwnNodes).ToString(CultureInfo.InvariantCulture);
            string target_AnyAccessibleNode = ((int)NodeJobTarget.AnyAccessibleNode).ToString(CultureInfo.InvariantCulture);

            try
            {
                // Statement 1 of the claim without its lock: the row of the machine (05 §4).
                string commandText_Node = $@"
                    SELECT *, created_at < now() - @any_machine_age AS is_old,
                        EXISTS (SELECT 1 FROM {Constants.TableName.NodeAccess} a WHERE a.node_id = n.id AND a.role = {role_Owner} AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL) AS has_owner
                    FROM {Constants.TableName.Node} n
                    WHERE id = @node_id AND revoked_at IS NULL;";

                Dictionary<string, object> node = new(StringComparer.Ordinal);
                await using (NpgsqlCommand npgsqlCommand = new(commandText_Node, npgsqlConnection))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("any_machine_age", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.AnyMachineAge });

                    await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                    if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                    {
                        return false;
                    }

                    for (int i = 0; i < npgsqlDataReader.FieldCount; i++)
                    {
                        node[npgsqlDataReader.GetName(i)] = npgsqlDataReader.GetValue(i);
                    }
                }

                // The gates of the claim read from the row: an owner that still exists, and the "NotReady" values (ClaimNodeJobAsync). The Windows minimum applies only when one is given.
                if (!(bool)node["has_owner"]
                    || node["sandbox_ok"] is not true
                    || node["os_build"] is not int osBuild
                    || osBuild < minimumWindowsBuild
                    || node["specification"] is DBNull
                    || node["runtime_api"] is not int runtimeApi
                    || node["budget_threads"] is not int budgetThreads
                    || node["budget_memory_mib"] is not int budgetMemoryMiB
                    || node["budget_disk_gib"] is not int budgetDiskGiB)
                {
                    return false;
                }

                // Statement 2 of the claim: what the machine already holds (05 §4).
                string commandText_Held = $@"
                    SELECT count(*), COALESCE(sum(reserved_threads), 0), COALESCE(sum(reserved_memory_mib), 0), COALESCE(sum(reserved_disk_gib), 0)
                    FROM {Constants.TableName.Job}
                    WHERE claimed_node_id = @node_id AND status IN ({status_Claimed}, {status_Running}, {status_CancelRequested});";

                long heldJobs;
                long heldThreads;
                long heldMemoryMiB;
                long heldDiskGiB;
                await using (NpgsqlCommand npgsqlCommand = new(commandText_Held, npgsqlConnection))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });

                    await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                    await npgsqlDataReader.ReadAsync(cancellationToken);
                    heldJobs = npgsqlDataReader.GetInt64(0);
                    heldThreads = npgsqlDataReader.GetInt64(1);
                    heldMemoryMiB = npgsqlDataReader.GetInt64(2);
                    heldDiskGiB = npgsqlDataReader.GetInt64(3);
                }

                // The job selection of the claim as an existence test: no order, no lock, no write.
                string commandText = $@"
                    WITH access AS (
                        SELECT a.user_id, a.role, a.allow_user_packages, a.allow_write, a.last_served_at,
                               @node_is_old AND a.accepted_at < now() - @any_machine_age AS any_machine
                        FROM {Constants.TableName.NodeAccess} a
                        WHERE a.node_id = @node_id
                          AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL
                          AND (a.user_id = @paired_by_user_id OR (@accept_shared_jobs AND a.approved_at_node IS NOT NULL))),
                    owner_waiting AS (
                        SELECT 1
                        FROM {Constants.TableName.Job} j
                        JOIN access a ON a.user_id = j.user_id AND a.role = {role_Owner}
                        JOIN {Constants.TableName.Package} p ON p.id = j.package_id AND p.disabled_at IS NULL
                        WHERE @owner_jobs_first AND j.status = {status_Queued} AND j.node_id = @node_id
                          AND {NodeFitCondition("@budget_threads", "@budget_memory_mib", "@budget_disk_gib")}
                        LIMIT 1)
                    SELECT EXISTS (
                        SELECT 1
                        FROM {Constants.TableName.Job} j
                        JOIN access a ON a.user_id = j.user_id
                        JOIN {Constants.TableName.Package} p ON p.id = j.package_id AND p.disabled_at IS NULL
                        WHERE j.status = {status_Queued}
                          AND (@job_id IS NULL OR j.id = @job_id)
                          AND j.attempts < p.max_attempts
                          AND (j.node_id = @node_id
                               OR (j.target = {target_OwnNodes} AND a.role = {role_Owner} AND a.any_machine AND NOT @node_disputed)
                               OR (j.target = {target_AnyAccessibleNode} AND a.any_machine AND NOT @node_disputed))
                          AND (a.role = {role_Owner} OR NOT EXISTS (SELECT 1 FROM owner_waiting))
                          AND (j.preferred_node_id IS NULL OR j.preferred_node_id = @node_id OR j.preferred_until <= now())
                          AND {NodeFitCondition("@free_threads", "@free_memory_mib", "@free_disk_budget_gib")}
                          AND (@max_concurrent_jobs = 0 OR @held_jobs < @max_concurrent_jobs));";

                await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("paired_by_user_id", NpgsqlDbType.Integer) { Value = (int)node["user_id"] });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("accept_shared_jobs", NpgsqlDbType.Boolean) { Value = (bool)node["accept_shared_jobs"] });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("owner_jobs_first", NpgsqlDbType.Boolean) { Value = (bool)node["owner_jobs_first"] });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_is_old", NpgsqlDbType.Boolean) { Value = (bool)node["is_old"] });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_disputed", NpgsqlDbType.Boolean) { Value = node["disputed_at"] is not DBNull });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("any_machine_age", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.AnyMachineAge });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("hand_back_hold", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.HandBackHold });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("runtime_api", NpgsqlDbType.Integer) { Value = runtimeApi });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("step_allowed", NpgsqlDbType.Boolean) { Value = isStepAllowed });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("usable_processors", NpgsqlDbType.Integer) { Value = node["logical_processors"] is int logicalProcessors && node["max_cpu_percent"] is short maxCpuPercent ? (int)((long)logicalProcessors * maxCpuPercent / 100) : DBNull.Value });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("memory_mib", NpgsqlDbType.Integer) { Value = node["memory_mib"] });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("free_disk_gib", NpgsqlDbType.Integer) { Value = node["free_disk_gib"] });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("gpu_memory_mib", NpgsqlDbType.Integer) { Value = node["gpu_memory_mib"] });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("benchmark_multi_thread", NpgsqlDbType.Integer) { Value = node["benchmark_multi_thread"] });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("on_battery", NpgsqlDbType.Boolean) { Value = node["on_battery"] is true });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("run_on_battery", NpgsqlDbType.Boolean) { Value = node["run_on_battery"] is true });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("budget_threads", NpgsqlDbType.Integer) { Value = budgetThreads });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("budget_memory_mib", NpgsqlDbType.Integer) { Value = budgetMemoryMiB });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("budget_disk_gib", NpgsqlDbType.Integer) { Value = budgetDiskGiB });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("free_threads", NpgsqlDbType.Integer) { Value = (int)Math.Clamp(budgetThreads - heldThreads, int.MinValue, int.MaxValue) });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("free_memory_mib", NpgsqlDbType.Integer) { Value = (int)Math.Clamp(budgetMemoryMiB - heldMemoryMiB, int.MinValue, int.MaxValue) });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("free_disk_budget_gib", NpgsqlDbType.Integer) { Value = (int)Math.Clamp(budgetDiskGiB - heldDiskGiB, int.MinValue, int.MaxValue) });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("max_concurrent_jobs", NpgsqlDbType.Integer) { Value = node["max_concurrent_jobs"] as int? ?? 0 });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("held_jobs", NpgsqlDbType.Bigint) { Value = heldJobs });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_id", NpgsqlDbType.Uuid) { Value = (object?)jobId ?? DBNull.Value });

                    return await npgsqlCommand.ExecuteScalarAsync(cancellationToken) as bool?;
                }
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }
    }
}
