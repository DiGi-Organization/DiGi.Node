using DiGi.Node.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Stores what a heartbeat of a machine reports: the one UPDATE of 04 §3, which also carries <c>display_name</c> - the tray echoes the name the last answer held and clears it with null, where the machine name is used.
        /// <para>The columns the claim filters on are taken from the specification; a heartbeat without one keeps the stored values, as it does for the budget and the versions. The consent to shared jobs can only be withdrawn here, never given. A processor load or a processor share outside 0-100 is stored as null (04 §3.5).</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="node">The machine as it reports itself.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the machine was found and is not revoked.</returns>
        public static async Task<bool> UpdateNodeHeartbeatAsync(this NpgsqlConnection? npgsqlConnection, DiGi.Node.Classes.Node? node, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || node is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return false;
            }

            NodeSpecification? nodeSpecification = node.Specification;
            string? specification = nodeSpecification is null ? null : Core.Convert.ToSystem_String(nodeSpecification);
            NodeBudget? nodeBudget = node.Budget;

            string commandText = $@"
                UPDATE {Constants.TableName.Node} SET
                    app_version = COALESCE(@app_version, app_version),
                    worker_version = COALESCE(@worker_version, worker_version),
                    runtime_api = COALESCE(@runtime_api, runtime_api),
                    display_name = @display_name,
                    specification_at = CASE WHEN @specification IS NULL OR specification_hash IS NOT DISTINCT FROM @specification_hash THEN specification_at ELSE now() END,
                    specification = COALESCE(@specification, specification),
                    specification_hash = COALESCE(@specification_hash, specification_hash),
                    logical_processors = CASE WHEN @specification IS NULL THEN logical_processors ELSE @logical_processors END,
                    memory_mib = CASE WHEN @specification IS NULL THEN memory_mib ELSE @memory_mib END,
                    free_disk_gib = CASE WHEN @specification IS NULL THEN free_disk_gib ELSE @free_disk_gib END,
                    gpu_memory_mib = CASE WHEN @specification IS NULL THEN gpu_memory_mib ELSE @gpu_memory_mib END,
                    benchmark_multi_thread = CASE WHEN @specification IS NULL THEN benchmark_multi_thread ELSE @benchmark_multi_thread END,
                    os_build = CASE WHEN @specification IS NULL THEN os_build ELSE @os_build END,
                    budget_threads = CASE WHEN @has_budget THEN @budget_threads ELSE budget_threads END,
                    budget_memory_mib = CASE WHEN @has_budget THEN @budget_memory_mib ELSE budget_memory_mib END,
                    budget_disk_gib = CASE WHEN @has_budget THEN @budget_disk_gib ELSE budget_disk_gib END,
                    max_concurrent_jobs = CASE WHEN @has_budget THEN @max_concurrent_jobs ELSE max_concurrent_jobs END,
                    max_cpu_percent = @max_cpu_percent,
                    on_battery = @on_battery,
                    run_on_battery = @run_on_battery,
                    cpu_percent = @cpu_percent,
                    available_memory_mib = @available_memory_mib,
                    down_kbps = @down_kbps,
                    rtt_ms = @rtt_ms,
                    sandbox_ok = @sandbox_ok,
                    state = @state,
                    busy_reason = @busy_reason,
                    accept_shared_jobs = accept_shared_jobs AND @accept_shared_jobs,
                    owner_jobs_first = @owner_jobs_first,
                    last_seen_at = now()
                WHERE id = @id AND revoked_at IS NULL;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = node.Id });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("app_version", NpgsqlDbType.Text) { Value = (object?)node.AppVersion ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("worker_version", NpgsqlDbType.Text) { Value = (object?)node.WorkerVersion ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("display_name", NpgsqlDbType.Text) { Value = (object?)node.DisplayName ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("runtime_api", NpgsqlDbType.Integer) { Value = (object?)node.RuntimeApi ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("specification", NpgsqlDbType.Jsonb) { Value = (object?)specification ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("specification_hash", NpgsqlDbType.Text) { Value = (object?)DiGi.Node.Query.SpecificationHash(nodeSpecification) ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("logical_processors", NpgsqlDbType.Integer) { Value = (object?)nodeSpecification?.Cpu?.LogicalProcessors ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("memory_mib", NpgsqlDbType.Integer) { Value = (object?)nodeSpecification?.MemoryMiB ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("free_disk_gib", NpgsqlDbType.Integer) { Value = (object?)nodeSpecification?.FreeDiskGiB ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("gpu_memory_mib", NpgsqlDbType.Integer) { Value = (object?)nodeSpecification?.Gpus?.Where(x => x.Direct3D12 == true).Max(x => x.DedicatedMemoryMiB) ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("benchmark_multi_thread", NpgsqlDbType.Integer) { Value = (object?)nodeSpecification?.Benchmark?.MultiThread ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("os_build", NpgsqlDbType.Integer) { Value = (object?)nodeSpecification?.OsBuild ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("has_budget", NpgsqlDbType.Boolean) { Value = nodeBudget is not null });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("budget_threads", NpgsqlDbType.Integer) { Value = (object?)nodeBudget?.Threads ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("budget_memory_mib", NpgsqlDbType.Integer) { Value = (object?)nodeBudget?.MemoryMiB ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("budget_disk_gib", NpgsqlDbType.Integer) { Value = (object?)nodeBudget?.DiskGiB ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("max_concurrent_jobs", NpgsqlDbType.Integer) { Value = (object?)nodeBudget?.MaxConcurrentJobs ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("max_cpu_percent", NpgsqlDbType.Smallint) { Value = DiGi.Node.Query.CpuPercent(node.MaxCpuPercent) is int maxCpuPercent ? (short)maxCpuPercent : DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("on_battery", NpgsqlDbType.Boolean) { Value = (object?)node.OnBattery ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("run_on_battery", NpgsqlDbType.Boolean) { Value = (object?)node.RunOnBattery ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("cpu_percent", NpgsqlDbType.Smallint) { Value = DiGi.Node.Query.CpuPercent(node.CpuPercent) is int cpuPercent ? (short)cpuPercent : DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("available_memory_mib", NpgsqlDbType.Integer) { Value = (object?)node.AvailableMemoryMiB ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("down_kbps", NpgsqlDbType.Integer) { Value = (object?)node.DownKbps ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("rtt_ms", NpgsqlDbType.Integer) { Value = (object?)node.RttMs ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("sandbox_ok", NpgsqlDbType.Boolean) { Value = (object?)node.SandboxOk ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("state", NpgsqlDbType.Smallint) { Value = (short)node.State });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("busy_reason", NpgsqlDbType.Smallint) { Value = (short)node.BusyReason });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("accept_shared_jobs", NpgsqlDbType.Boolean) { Value = node.AcceptSharedJobs });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("owner_jobs_first", NpgsqlDbType.Boolean) { Value = node.OwnerJobsFirst });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
    }
}
