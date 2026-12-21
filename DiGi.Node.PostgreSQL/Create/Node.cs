using Npgsql;
using System;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Builds the contract <see cref="DiGi.Node.Classes.Node"/> from the current row of <c>SELECT * FROM node.node</c>. The contract carries no key.
        /// </summary>
        /// <param name="npgsqlDataReader">The reader positioned on the row, or null.</param>
        /// <returns>The contract of the current row, or null without a reader.</returns>
        public static DiGi.Node.Classes.Node? Node(this NpgsqlDataReader? npgsqlDataReader)
        {
            if (npgsqlDataReader is null)
            {
                return null;
            }

            string? specificationText = npgsqlDataReader["specification"] as string;

            DiGi.Node.Classes.NodeSpecification? nodeSpecification = specificationText is not null
                ? new DiGi.Node.Classes.NodeSpecification(System.Text.Json.Nodes.JsonNode.Parse(specificationText) as System.Text.Json.Nodes.JsonObject)
                : null;

            int? budgetThreads = npgsqlDataReader["budget_threads"] as int?;
            int? budgetMemoryMiB = npgsqlDataReader["budget_memory_mib"] as int?;
            int? budgetDiskGiB = npgsqlDataReader["budget_disk_gib"] as int?;
            int? maxConcurrentJobs = npgsqlDataReader["max_concurrent_jobs"] as int?;

            DiGi.Node.Classes.NodeBudget? nodeBudget = budgetThreads is not null || budgetMemoryMiB is not null || budgetDiskGiB is not null || maxConcurrentJobs is not null
                ? new DiGi.Node.Classes.NodeBudget(budgetThreads, budgetMemoryMiB, budgetDiskGiB, maxConcurrentJobs)
                : null;

            return new DiGi.Node.Classes.Node(
                (Guid)npgsqlDataReader["id"],
                (int)npgsqlDataReader["user_id"],
                (string)npgsqlDataReader["email"],
                (DiGi.Node.Enums.NodeKeyKind)(short)npgsqlDataReader["key_kind"],
                new DateTimeOffset((DateTime)npgsqlDataReader["key_created_at"]),
                (string)npgsqlDataReader["machine_name"],
                npgsqlDataReader["display_name"] as string,
                npgsqlDataReader["app_version"] as string,
                npgsqlDataReader["worker_version"] as string,
                npgsqlDataReader["runtime_api"] as int?,
                nodeSpecification,
                npgsqlDataReader["specification_at"] is DateTime specificationAtDateTime ? new DateTimeOffset(specificationAtDateTime) : null,
                nodeBudget,
                npgsqlDataReader["max_cpu_percent"] as short?,
                npgsqlDataReader["on_battery"] as bool?,
                npgsqlDataReader["run_on_battery"] as bool?,
                npgsqlDataReader["cpu_percent"] as short?,
                npgsqlDataReader["available_memory_mib"] as int?,
                npgsqlDataReader["down_kbps"] as int?,
                npgsqlDataReader["rtt_ms"] as int?,
                npgsqlDataReader["sandbox_ok"] as bool?,
                (DiGi.Node.Enums.NodeState)(short)npgsqlDataReader["state"],
                (DiGi.Node.Enums.NodeBusyReason)(short)npgsqlDataReader["busy_reason"],
                (bool)npgsqlDataReader["accept_shared_jobs"],
                (bool)npgsqlDataReader["owner_jobs_first"],
                npgsqlDataReader["last_seen_at"] is DateTime lastSeenAtDateTime ? new DateTimeOffset(lastSeenAtDateTime) : null,
                npgsqlDataReader["disputed_at"] is DateTime disputedAtDateTime ? new DateTimeOffset(disputedAtDateTime) : null,
                new DateTimeOffset((DateTime)npgsqlDataReader["created_at"]),
                npgsqlDataReader["revoked_at"] is DateTime revokedAtDateTime ? new DateTimeOffset(revokedAtDateTime) : null);
        }
    }
}