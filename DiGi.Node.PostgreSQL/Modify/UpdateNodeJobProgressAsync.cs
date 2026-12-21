using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Stores what a machine reports about a running job and renews its lease (04 §4).
        /// <para>A report that is not newer than the stored one changes neither the progress nor the log, and an older checkpoint is ignored. The answer says when the worker must stop: a cancel or a hand-back waits, the operator stopped the job, or another machine finished it first.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="nodeId">The machine that holds the claim.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim of the machine.</param>
        /// <param name="seq">The number of this report within the claim, growing.</param>
        /// <param name="progressCurrent">How much is done, or null.</param>
        /// <param name="progressTotal">How much there is, or null.</param>
        /// <param name="progressMessage">A short text, or null.</param>
        /// <param name="logLines">The new lines of the log, at most 20 of 500 characters are kept, or null.</param>
        /// <param name="checkpointJson">A checkpoint of at most 256 KiB, or null.</param>
        /// <param name="checkpointSeq">The number of the checkpoint, growing over the whole job.</param>
        /// <param name="progressInterval">The shortest time between two reports of a claimed or running job; a sooner one changes nothing and answers <see cref="NodeTransitionOutcome.TooEarly"/>. Null for no limit.</param>
        /// <param name="checkpointInterval">The shortest time between two stored checkpoints of a claimed or running job; a sooner one is ignored. Null for no limit.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change, and the job after it.</returns>
        public static async Task<NodeTransitionResult> UpdateNodeJobProgressAsync(
            this NpgsqlConnection? npgsqlConnection,
            Guid nodeId,
            Guid jobId,
            Guid claimId,
            int seq,
            long? progressCurrent,
            long? progressTotal,
            string? progressMessage,
            IEnumerable<string>? logLines,
            string? checkpointJson,
            int checkpointSeq,
            TimeSpan? progressInterval = null,
            TimeSpan? checkpointInterval = null,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Undefined);
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Undefined);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            NodeJob? nodeJob = await npgsqlConnection.NodeJobForUpdateAsync(jobId, commandTimeout, cancellationToken);
            if (nodeJob is null)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.NotFound);
            }

            bool isCurrent = nodeJob.ClaimedNodeId == nodeId && nodeJob.ClaimId == claimId;
            if (!isCurrent)
            {
                // Another claim of this job finished it: the worker of this claim stops.
                await using NpgsqlCommand npgsqlCommand = new($"SELECT EXISTS (SELECT 1 FROM {Constants.TableName.JobClaim} WHERE id = @claim_id AND job_id = @id AND node_id = @node_id);", npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("claim_id", NpgsqlDbType.Uuid) { Value = claimId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });

                return nodeJob.Status == NodeJobStatus.Succeeded && await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is true
                    ? new NodeTransitionResult(NodeTransitionOutcome.Done, nodeJob, true, NodeJobReason.CompletedElsewhere)
                    : new NodeTransitionResult(NodeTransitionOutcome.Conflict, nodeJob);
            }

            if (nodeJob.Status == NodeJobStatus.Canceled)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Done, nodeJob, true, nodeJob.Reason);
            }

            if (nodeJob.Status is not (NodeJobStatus.Claimed or NodeJobStatus.Running or NodeJobStatus.CancelRequested))
            {
                return new NodeTransitionResult(NodeTransitionOutcome.Conflict, nodeJob);
            }

            // The shortest times of 04 §4 hold for a job at work. A job that waits for its worker to stop is never held
            // back: its last report carries the newest checkpoint (15 §5.1).
            bool isTooEarly_Progress = false;
            bool isTooEarly_Checkpoint = false;
            if (nodeJob.Status != NodeJobStatus.CancelRequested && (progressInterval is not null || checkpointInterval is not null))
            {
                await using NpgsqlCommand npgsqlCommand = new($"SELECT COALESCE(progress_seq > 0 AND claimed_at > now() - @progress_interval, false), COALESCE(checkpoint_at > now() - @checkpoint_interval, false) FROM {Constants.TableName.Job} WHERE id = @id;", npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("progress_interval", NpgsqlDbType.Interval) { Value = progressInterval ?? TimeSpan.Zero });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("checkpoint_interval", NpgsqlDbType.Interval) { Value = checkpointInterval ?? TimeSpan.Zero });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                await npgsqlDataReader.ReadAsync(cancellationToken);
                isTooEarly_Progress = progressInterval is not null && npgsqlDataReader.GetBoolean(0);
                isTooEarly_Checkpoint = checkpointInterval is not null && npgsqlDataReader.GetBoolean(1);
            }

            // The lease was renewed within the interval, so nothing is lost by changing nothing.
            if (isTooEarly_Progress)
            {
                return new NodeTransitionResult(NodeTransitionOutcome.TooEarly, nodeJob);
            }

            string? checkpoint = null;
            if (!isTooEarly_Checkpoint && checkpointJson is not null && Encoding.UTF8.GetByteCount(checkpointJson) <= DiGi.Node.Constants.Limit.CheckpointJsonBytes)
            {
                if (checkpointJson.IsPostgreSQLJson())
                {
                    checkpoint = checkpointJson;
                }
                else
                {
                    Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Method}: the checkpoint of job {JobId} is not JSON that can be stored and is ignored", nameof(UpdateNodeJobProgressAsync), jobId);
                }
            }

            string[] lines = logLines?.Where(x => x is not null).Take(DiGi.Node.Constants.Limit.ProgressLogLines).Select(x => x.PostgreSQLText(DiGi.Node.Constants.Limit.LogLineLength)!).ToArray() ?? [];

            // The lines are added only with a newer report, so a repeated post adds none. A job keeps its last 2,000 lines.
            string commandText = $@"
                INSERT INTO {Constants.TableName.JobLog} (job_id, seq, at, level, message)
                SELECT @id, COALESCE((SELECT max(seq) FROM {Constants.TableName.JobLog} WHERE job_id = @id), 0) + l.n, now(), 0, l.message
                FROM unnest(@lines) WITH ORDINALITY AS l (message, n)
                WHERE EXISTS (SELECT 1 FROM {Constants.TableName.Job} WHERE id = @id AND progress_seq < @seq);

                DELETE FROM {Constants.TableName.JobLog} WHERE job_id = @id AND seq <= (SELECT max(seq) FROM {Constants.TableName.JobLog} WHERE job_id = @id) - 2000;

                UPDATE {Constants.TableName.Job} SET
                    claimed_at = now(),
                    progress_current = CASE WHEN progress_seq < @seq THEN @progress_current ELSE progress_current END,
                    progress_total = CASE WHEN progress_seq < @seq THEN @progress_total ELSE progress_total END,
                    progress_message = CASE WHEN progress_seq < @seq THEN @progress_message ELSE progress_message END,
                    progress_seq = GREATEST(progress_seq, @seq),
                    checkpoint = CASE WHEN @checkpoint IS NOT NULL AND checkpoint_seq < @checkpoint_seq THEN @checkpoint ELSE checkpoint END,
                    checkpoint_at = CASE WHEN @checkpoint IS NOT NULL AND checkpoint_seq < @checkpoint_seq THEN now() ELSE checkpoint_at END,
                    checkpoint_seq = CASE WHEN @checkpoint IS NOT NULL THEN GREATEST(checkpoint_seq, @checkpoint_seq) ELSE checkpoint_seq END
                WHERE id = @id;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("seq", NpgsqlDbType.Integer) { Value = seq });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("lines", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = lines });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("progress_current", NpgsqlDbType.Bigint) { Value = (object?)progressCurrent ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("progress_total", NpgsqlDbType.Bigint) { Value = (object?)progressTotal ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("progress_message", NpgsqlDbType.Text) { Value = (object?)progressMessage.PostgreSQLText(DiGi.Node.Constants.Limit.LogLineLength) ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("checkpoint", NpgsqlDbType.Jsonb) { Value = (object?)checkpoint ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("checkpoint_seq", NpgsqlDbType.Integer) { Value = checkpointSeq });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            bool cancel = nodeJob.Status == NodeJobStatus.CancelRequested;

            NodeJob? nodeJob_Result = await npgsqlConnection.NodeJobForUpdateAsync(jobId, commandTimeout, cancellationToken);
            await npgsqlTransaction.CommitAsync(cancellationToken);
            return new NodeTransitionResult(NodeTransitionOutcome.Done, nodeJob_Result, cancel, cancel ? nodeJob.Reason : NodeJobReason.Undefined);
        }
    }
}
