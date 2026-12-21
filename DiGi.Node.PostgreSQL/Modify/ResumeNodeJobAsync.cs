using DiGi.Node.Classes;
using DiGi.Node.Enums;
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
        /// Lets the machine that held a job take it back (16 §3, D59).
        /// <para>With a live worker the claim stays and only its lease and token are new. Without one the job gets a new claim, counts an attempt and starts from its last checkpoint; a job that may not run again, or has no attempt left, expires instead. A repeat of the restart with the old claim answers the same new claim as long as it has not started. Nothing is taken back while the service is stopped, after the resume limit, or when another machine holds the job.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="nodeId">The machine that held the job.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim it held.</param>
        /// <param name="workerAlive">True when the worker still exists and can go on.</param>
        /// <param name="jobTokenHash">The SHA-256 of the new job token.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change, and the job after it.</returns>
        public static async Task<NodeTransitionResult> ResumeNodeJobAsync(
            this NpgsqlConnection? npgsqlConnection,
            Guid nodeId,
            Guid jobId,
            Guid claimId,
            bool workerAlive,
            string? jobTokenHash,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Undefined);
            }

            if (string.IsNullOrWhiteSpace(jobTokenHash))
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Invalid);
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Undefined);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            await using (NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock_shared(hashtext(@name));", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Service });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(null, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            if (nodeSettingResults is null || await npgsqlConnection.IsNodeServiceStoppedAsync(commandTimeout, cancellationToken) != false)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Unavailable);
            }

            // The same lock of the machine as the claim takes, and in the same order: machine, then job.
            await using (NpgsqlCommand npgsqlCommand = new($"SELECT id FROM {Constants.TableName.Node} WHERE id = @id AND revoked_at IS NULL FOR UPDATE;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });

                if (await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is null)
                {
                    return new NodeTransitionResult(NodeTransitionOutcome.NotFound);
                }
            }

            NodeJob? nodeJob = await npgsqlConnection.NodeJobForUpdateAsync(jobId, commandTimeout, cancellationToken);
            if (nodeJob is null)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.NotFound);
            }

            string commandText_State = $@"
                SELECT
                    EXISTS (SELECT 1 FROM {Constants.TableName.NodeAccess} a WHERE a.node_id = @node_id AND a.user_id = j.user_id AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL),
                    COALESCE(j.interrupted_at >= now() - @resume_limit, false),
                    p.idempotent AND j.attempts < p.max_attempts,
                    COALESCE((SELECT resumed_from_claim_id = @claim_id FROM {Constants.TableName.JobClaim} c WHERE c.id = j.claim_id AND c.node_id = @node_id), false),
                    j.started_at IS NOT NULL
                FROM {Constants.TableName.Job} j
                JOIN {Constants.TableName.Package} p ON p.id = j.package_id
                WHERE j.id = @id;";

            bool hasAccess;
            bool isInTime;
            bool mayRunAgain;
            bool isRepeat;
            bool hasStarted;
            await using (NpgsqlCommand npgsqlCommand = new(commandText_State, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("claim_id", NpgsqlDbType.Uuid) { Value = claimId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("resume_limit", NpgsqlDbType.Interval) { Value = TimeSpan.FromHours(nodeSettingResults.First(x => x.Key == "jobs.resumeLimitHours").Value) });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                await npgsqlDataReader.ReadAsync(cancellationToken);
                hasAccess = npgsqlDataReader.GetBoolean(0);
                isInTime = npgsqlDataReader.GetBoolean(1);
                mayRunAgain = npgsqlDataReader.GetBoolean(2);
                isRepeat = npgsqlDataReader.GetBoolean(3);
                hasStarted = npgsqlDataReader.GetBoolean(4);
            }

            if (!hasAccess || nodeJob.ClaimedNodeId != nodeId)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Conflict, nodeJob);
            }

            if (nodeJob.ClaimId != claimId)
            {
                // The answer to an earlier restart got lost and the new claim has not started yet.
                if (workerAlive || !isRepeat || nodeJob.Status != NodeJobStatus.Claimed)
                {
                    return new NodeTransitionResult(NodeTransitionOutcome.Conflict, nodeJob);
                }

                await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Job} SET claimed_at = now(), job_token_hash = @job_token_hash WHERE id = @id;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_token_hash", NpgsqlDbType.Text) { Value = jobTokenHash });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                NodeJob? nodeJob_Repeated = await npgsqlConnection.NodeJobForUpdateAsync(jobId, commandTimeout, cancellationToken);
                await npgsqlTransaction.CommitAsync(cancellationToken);
                return new NodeTransitionResult(NodeTransitionOutcome.Repeated, nodeJob_Repeated);
            }

            if (nodeJob.Status == NodeJobStatus.CancelRequested)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Done, nodeJob, true, nodeJob.Reason);
            }

            bool isLeased = nodeJob.Status is NodeJobStatus.Claimed or NodeJobStatus.Running;
            if (!isLeased && !(nodeJob.Status is NodeJobStatus.Interrupted or NodeJobStatus.Queued && isInTime))
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Conflict, nodeJob);
            }

            if (workerAlive)
            {
                await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Job} SET status = @status, reason = 0, claimed_at = now(), interrupted_at = NULL, job_token_hash = @job_token_hash WHERE id = @id;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Smallint) { Value = (short)(hasStarted ? NodeJobStatus.Running : NodeJobStatus.Claimed) });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_token_hash", NpgsqlDbType.Text) { Value = jobTokenHash });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.JobClaim} SET ended_at = NULL, end_status = NULL, reason = NULL WHERE id = @id;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = claimId });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                if (!isLeased)
                {
                    await npgsqlConnection.InsertNodeJobEventAsync([jobId], NodeEventType.JobResumed, NodeEventSeverity.Notice, NodeEventActor.Node, commandTimeout, cancellationToken);
                }
            }
            else if (!mayRunAgain)
            {
                await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Job} SET status = 13, finished_at = now(), job_token_hash = NULL WHERE id = @id;", npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                await npgsqlConnection.UpdateNodeJobClaimEndAsync(claimId, NodeJobStatus.Expired, nodeJob.Reason, null, commandTimeout, cancellationToken);
                await npgsqlConnection.InsertNodeJobEventAsync([jobId], NodeEventType.JobExpired, NodeEventSeverity.Warning, NodeEventActor.Node, commandTimeout, cancellationToken);
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Method}: job {JobId} of node {NodeId} expired after {Attempts} attempts", nameof(ResumeNodeJobAsync), jobId, nodeId, nodeJob.Attempts);
            }
            else
            {
                Guid claimId_New = Guid.NewGuid();

                await npgsqlConnection.UpdateNodeJobClaimEndAsync(claimId, NodeJobStatus.Interrupted, nodeJob.Reason, null, commandTimeout, cancellationToken);

                string commandText = $@"
                    UPDATE {Constants.TableName.Job} SET status = 2, claim_id = @claim_id, claimed_at = now(), attempts = attempts + 1, reason = 0, interrupted_at = NULL, progress_seq = 0, job_token_hash = @job_token_hash WHERE id = @id;

                    INSERT INTO {Constants.TableName.JobClaim} (id, job_id, node_id, claimed_at, resumed_from_claim_id, granted_threads)
                    SELECT @claim_id, id, @node_id, claimed_at, @previous_claim_id, reserved_threads FROM {Constants.TableName.Job} WHERE id = @id;";

                await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("claim_id", NpgsqlDbType.Uuid) { Value = claimId_New });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("previous_claim_id", NpgsqlDbType.Uuid) { Value = claimId });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_token_hash", NpgsqlDbType.Text) { Value = jobTokenHash });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }

                await npgsqlConnection.InsertNodeJobEventAsync([jobId], NodeEventType.JobResumed, NodeEventSeverity.Notice, NodeEventActor.Node, commandTimeout, cancellationToken);
            }

            NodeJob? nodeJob_Result = await npgsqlConnection.NodeJobForUpdateAsync(jobId, commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);
            return new NodeTransitionResult(NodeTransitionOutcome.Done, nodeJob_Result);
        }
    }
}
