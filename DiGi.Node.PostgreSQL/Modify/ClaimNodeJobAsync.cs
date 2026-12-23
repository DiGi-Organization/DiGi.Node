using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Gives one waiting job to a machine, in the fairness order of its accounts (05 §4).
        /// <para>The user directory is asked before the transaction: a job of an account that no longer exists is never claimed, and a machine without an existing owner claims nothing. Inside one transaction the claim takes the lock of the service and the row of the machine, so two claims of one machine cannot book the same threads, and no claim is made while the service is stopped.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="nodeId">The machine.</param>
        /// <param name="jobTokenHash">The SHA-256 of the job token the machine will use for this claim.</param>
        /// <param name="userDirectory">The directory of the accounts.</param>
        /// <param name="minimumWindowsBuild">The oldest Windows build that may run jobs.</param>
        /// <param name="nodeStartupGrace">The grace after a start of the server, or null for none.</param>
        /// <param name="isStepAllowed">False while the disk of the artifacts is nearly full: no job of a step is given out then (18 §4.6).</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the claim, and the job when one was given.</returns>
        public static async Task<NodeClaimResult> ClaimNodeJobAsync(
            this NpgsqlConnection? npgsqlConnection,
            Guid nodeId,
            string? jobTokenHash,
            IUserDirectory? userDirectory,
            int minimumWindowsBuild,
            NodeStartupGrace? nodeStartupGrace = null,
            bool isStepAllowed = true,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || userDirectory is null || string.IsNullOrWhiteSpace(jobTokenHash))
            {
                return new NodeClaimResult(NodeClaimOutcome.Undefined);
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return new NodeClaimResult(NodeClaimOutcome.Undefined);
            }

            List<int> userIds_Access = [];
            string commandText_Access = $"SELECT user_id FROM {Constants.TableName.NodeAccess} WHERE node_id = @node_id AND accepted_at IS NOT NULL AND revoked_at IS NULL;";
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Access, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    userIds_Access.Add(npgsqlDataReader.GetInt32(0));
                }
            }

            // An unreadable directory is not a deleted account.
            List<int>? userIds = userIds_Access.Count == 0 ? [] : await userDirectory.ExistingUserIdsAsync(userIds_Access, commandTimeout, cancellationToken);
            if (userIds is null)
            {
                return new NodeClaimResult(NodeClaimOutcome.Unavailable);
            }

            // A failed sweep does not void the claim (05 §4).
            try
            {
                await npgsqlConnection.SweepNodeJobsAsync(userIds, nodeStartupGrace, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            }
            catch (NpgsqlException npgsqlException)
            {
                Serilog.Modify.Log(npgsqlException, "{Method}: the sweep before the claim of node {NodeId} failed", nameof(ClaimNodeJobAsync), nodeId);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            // Shared with other claims; "Stop now" takes it exclusively, so no claim slips past a stop.
            await using (NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock_shared(hashtext(@name));", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Service });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            bool? isStopped = await npgsqlConnection.IsNodeServiceStoppedAsync(commandTimeout, cancellationToken);
            if (isStopped != false)
            {
                return new NodeClaimResult(isStopped == true ? NodeClaimOutcome.ServiceStopped : NodeClaimOutcome.Unavailable);
            }

            // The lock of the machine is its own statement: a claim that waited for it must read the reservations afterwards.
            string commandText_Node = $@"
                SELECT *, created_at < now() - @any_machine_age AS is_old, user_id = ANY (@user_ids) AS has_owner_account,
                    EXISTS (SELECT 1 FROM {Constants.TableName.NodeAccess} a WHERE a.node_id = n.id AND a.role = 1 AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL AND a.user_id = ANY (@user_ids)) AS has_owner
                FROM {Constants.TableName.Node} n
                WHERE id = @node_id AND revoked_at IS NULL
                FOR UPDATE;";

            Dictionary<string, object> node = new(StringComparer.Ordinal);
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Node, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("any_machine_age", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.AnyMachineAge });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = userIds.ToArray() });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return new NodeClaimResult(NodeClaimOutcome.NodeNotFound);
                }

                for (int i = 0; i < npgsqlDataReader.FieldCount; i++)
                {
                    node[npgsqlDataReader.GetName(i)] = npgsqlDataReader.GetValue(i);
                }
            }

            if (!(bool)node["has_owner"])
            {
                return new NodeClaimResult(NodeClaimOutcome.OwnerDeleted);
            }

            if (node["sandbox_ok"] is not true || node["os_build"] is not int osBuild || osBuild < minimumWindowsBuild || node["specification"] is DBNull || node["runtime_api"] is not int runtimeApi
                || node["budget_threads"] is not int budgetThreads || node["budget_memory_mib"] is not int budgetMemoryMiB || node["budget_disk_gib"] is not int budgetDiskGiB)
            {
                return new NodeClaimResult(NodeClaimOutcome.NotReady);
            }

            string commandText_Held = $@"
                SELECT count(*), COALESCE(sum(reserved_threads), 0), COALESCE(sum(reserved_memory_mib), 0), COALESCE(sum(reserved_disk_gib), 0)
                FROM {Constants.TableName.Job}
                WHERE claimed_node_id = @node_id AND status IN (2, 3, 4);";

            long heldJobs;
            long heldThreads;
            long heldMemoryMiB;
            long heldDiskGiB;
            await using (NpgsqlCommand npgsqlCommand = new(commandText_Held, npgsqlConnection, npgsqlTransaction))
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

            string commandText = $@"
                WITH access AS (
                    SELECT a.user_id, a.role, a.allow_user_packages, a.allow_write, a.last_served_at,
                           @node_is_old AND a.accepted_at < now() - @any_machine_age AS any_machine
                    FROM {Constants.TableName.NodeAccess} a
                    WHERE a.node_id = @node_id
                      AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL
                      AND a.user_id = ANY (@user_ids)
                      AND (a.user_id = @paired_by_user_id OR (@accept_shared_jobs AND a.approved_at_node IS NOT NULL))),
                owner_waiting AS (
                    SELECT 1
                    FROM {Constants.TableName.Job} j
                    JOIN access a ON a.user_id = j.user_id AND a.role = 1
                    JOIN {Constants.TableName.Package} p ON p.id = j.package_id AND p.disabled_at IS NULL
                    WHERE @owner_jobs_first AND j.status = 1 AND j.node_id = @node_id
                      AND {DiGi.Node.PostgreSQL.Query.NodeFitCondition("@budget_threads", "@budget_memory_mib", "@budget_disk_gib")}
                    LIMIT 1),
                next AS (
                    SELECT j.id, j.claimed_node_id AS previous_node_id, j.interrupted_at AS previous_interrupted_at, p.min_threads, p.preferred_threads,
                           COALESCE(j.memory_limit_mib, p.memory_limit_mib) AS memory_limit_mib, p.min_free_disk_gib
                    FROM {Constants.TableName.Job} j
                    JOIN access a ON a.user_id = j.user_id
                    JOIN {Constants.TableName.Package} p ON p.id = j.package_id AND p.disabled_at IS NULL
                    WHERE j.status = 1
                      AND j.attempts < p.max_attempts
                      AND (j.node_id = @node_id
                           OR (j.target = 2 AND a.role = 1 AND a.any_machine AND NOT @node_disputed)
                           OR (j.target = 3 AND a.any_machine AND NOT @node_disputed))
                      AND (a.role = 1 OR NOT EXISTS (SELECT 1 FROM owner_waiting))
                      AND (j.preferred_node_id IS NULL OR j.preferred_node_id = @node_id OR j.preferred_until <= now())
                      AND {DiGi.Node.PostgreSQL.Query.NodeFitCondition("@free_threads", "@free_memory_mib", "@free_disk_budget_gib")}
                      AND (@max_concurrent_jobs = 0 OR @held_jobs < @max_concurrent_jobs)
                    ORDER BY (a.role = 1 AND @owner_jobs_first) DESC, a.last_served_at ASC NULLS FIRST,
                             (j.workflow_id IS NOT NULL) ASC,
                             j.claimed_at ASC NULLS FIRST, j.created_at ASC
                    LIMIT 1
                    FOR UPDATE OF j SKIP LOCKED),
                claimed AS (
                    UPDATE {Constants.TableName.Job} j
                    SET status = 2, claimed_node_id = @node_id, claim_id = @claim_id, claimed_at = now(),
                        attempts = j.attempts + 1, job_token_hash = @job_token_hash, reason = 0, interrupted_at = NULL, progress_seq = 0,
                        reserved_threads = GREATEST(next.min_threads, LEAST(@free_threads, COALESCE(NULLIF(next.preferred_threads, 0), @free_threads))),
                        reserved_memory_mib = next.memory_limit_mib,
                        reserved_disk_gib = COALESCE(next.min_free_disk_gib, 0)
                    FROM next WHERE j.id = next.id
                    RETURNING j.*, next.previous_node_id, next.previous_interrupted_at),
                history AS (
                    INSERT INTO {Constants.TableName.JobClaim} (id, job_id, node_id, claimed_at, granted_threads)
                    SELECT c.claim_id, c.id, @node_id, c.claimed_at, c.reserved_threads FROM claimed c),
                served AS (
                    UPDATE {Constants.TableName.NodeAccess} a
                    SET last_served_at = now()
                    FROM claimed c
                    WHERE a.node_id = @node_id AND a.user_id = c.user_id)
                SELECT * FROM claimed;";

            DiGi.Node.Classes.NodeJob? nodeJob = null;
            Guid? previousNodeId = null;
            bool wasInterrupted = false;

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("claim_id", NpgsqlDbType.Uuid) { Value = Guid.NewGuid() });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_token_hash", NpgsqlDbType.Text) { Value = jobTokenHash });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_ids", NpgsqlDbType.Array | NpgsqlDbType.Integer) { Value = userIds.ToArray() });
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

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    nodeJob = npgsqlDataReader.NodeJob();
                    previousNodeId = npgsqlDataReader["previous_node_id"] as Guid?;
                    wasInterrupted = npgsqlDataReader["previous_interrupted_at"] is not DBNull;
                }
            }

            if (nodeJob is null)
            {
                return new NodeClaimResult(NodeClaimOutcome.NoJob);
            }

            if (wasInterrupted)
            {
                await npgsqlConnection.InsertNodeJobEventAsync([nodeJob.Id], previousNodeId == nodeId ? NodeEventType.JobResumed : NodeEventType.JobMoved, NodeEventSeverity.Notice, NodeEventActor.System, commandTimeout, cancellationToken);
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);
            return new NodeClaimResult(NodeClaimOutcome.Claimed, nodeJob);
        }
    }
}
