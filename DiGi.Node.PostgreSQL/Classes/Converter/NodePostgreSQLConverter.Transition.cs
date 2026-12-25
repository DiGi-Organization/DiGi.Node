using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.PostgreSQL.Classes;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// Moves the jobs of the database <c>node_main</c> through their states: start, progress, completion, failure, cancel, hand-back, acknowledgement, abandonment and resume.
    /// </summary>
    public partial class NodePostgreSQLConverter
    {
        /// <summary>
        /// Marks a claimed job as running, once its worker started, and renews its lease.
        /// </summary>
        /// <param name="nodeId">The machine that holds the claim.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim of the machine.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change, and the job after it.</returns>
        public async Task<NodeTransitionResult> StartNodeJobAsync(Guid nodeId, Guid jobId, Guid claimId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeTransitionResult(Enums.NodeTransitionOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.StartNodeJobAsync(npgsqlConnection, nodeId, jobId, claimId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Stores what a machine reports about a running job and renews its lease.
        /// <para>A report that is not newer than the stored one changes neither the progress nor the log, and an older checkpoint is ignored. The answer says when the worker must stop: a cancel or a hand-back waits, the operator stopped the job, or another machine finished it first.</para>
        /// </summary>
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
        /// <param name="progressInterval">The shortest time between two reports of a claimed or running job, or null for no limit.</param>
        /// <param name="checkpointInterval">The shortest time between two stored checkpoints of a claimed or running job, or null for no limit.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change, and the job after it.</returns>
        public async Task<NodeTransitionResult> UpdateNodeJobProgressAsync(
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
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeTransitionResult(Enums.NodeTransitionOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.UpdateNodeJobProgressAsync(npgsqlConnection, nodeId, jobId, claimId, seq, progressCurrent, progressTotal, progressMessage, logLines, checkpointJson, checkpointSeq, progressInterval, checkpointInterval, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Stores the result of a job and marks it succeeded.
        /// <para>A result is accepted from any claim of the job while the job is not terminal, and for seven days after it expired, which is marked as finished late. A repeated call of the same claim changes nothing. A canceled or failed job, and one that another claim finished, refuses it; the creator is told once that a result was not used.</para>
        /// </summary>
        /// <param name="nodeId">The machine that made the claim.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim of the machine.</param>
        /// <param name="resultJson">The result, JSON of at most 1 MiB.</param>
        /// <param name="activityJson">What the job read and wrote through the broker, or null.</param>
        /// <param name="nodeJobMeasures">What the job used, or null.</param>
        /// <param name="nodeJobMapReader">Reads the map file of a job whose package declares a map; without it such a job fails.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change, and the job after it.</returns>
        public async Task<NodeTransitionResult> CompleteNodeJobAsync(
            Guid nodeId,
            Guid jobId,
            Guid claimId,
            string? resultJson,
            string? activityJson,
            NodeJobMeasures? nodeJobMeasures,
            Func<NodeJobMap, CancellationToken, Task<(int RowCount, string? Message)>>? nodeJobMapReader = null,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeTransitionResult(Enums.NodeTransitionOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.CompleteNodeJobAsync(npgsqlConnection, nodeId, jobId, claimId, resultJson, activityJson, nodeJobMeasures, nodeJobMapReader, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Marks a job as failed, with the type and message of its error.
        /// </summary>
        /// <param name="nodeId">The machine that holds the claim.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim of the machine.</param>
        /// <param name="nodeJobReason">Why it failed, such as a crash or a time limit, or Undefined for an error of the script.</param>
        /// <param name="errorType">The type of the error, or null.</param>
        /// <param name="errorMessage">The message, at most 4,000 characters are kept, or null.</param>
        /// <param name="activityJson">What the job read and wrote through the broker, or null.</param>
        /// <param name="nodeJobMeasures">What the job used, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change, and the job after it.</returns>
        public async Task<NodeTransitionResult> FailNodeJobAsync(
            Guid nodeId,
            Guid jobId,
            Guid claimId,
            NodeJobReason nodeJobReason,
            string? errorType,
            string? errorMessage,
            string? activityJson,
            NodeJobMeasures? nodeJobMeasures,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeTransitionResult(Enums.NodeTransitionOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.FailNodeJobAsync(npgsqlConnection, nodeId, jobId, claimId, nodeJobReason, errorType, errorMessage, activityJson, nodeJobMeasures, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Cancels a job from the web: by its creator, or by an owner of the machine that holds it or that it names.
        /// <para>A waiting or interrupted job ends at once. A job with a live claim is asked to stop, and ends when its machine confirms or its lease runs out; a cancel wins over a hand-back in progress.</para>
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="userId">The account that cancels.</param>
        /// <param name="nodeId">The machine, when an owner cancels a job on it; null when the creator cancels.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change, and the job after it.</returns>
        public async Task<NodeTransitionResult> CancelNodeJobAsync(Guid jobId, int userId, Guid? nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeTransitionResult(Enums.NodeTransitionOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.CancelNodeJobAsync(npgsqlConnection, jobId, userId, nodeId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Asks a machine to give a job back to the queue, on the word of one of its owners on the web. Only a job that may run again, and that holds a part of the machine, can be handed back.
        /// </summary>
        /// <param name="nodeId">The machine that holds the job.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="userId">The owner who asks.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change, and the job after it.</returns>
        public async Task<NodeTransitionResult> HandBackNodeJobAsync(Guid? nodeId, Guid jobId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeTransitionResult(Enums.NodeTransitionOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.HandBackNodeJobAsync(npgsqlConnection, nodeId, jobId, userId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Records that a machine stopped the worker of a job: the confirmation of a cancel or a hand-back, or a cancel made at the machine.
        /// </summary>
        /// <param name="nodeId">The machine that holds the claim.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim of the machine.</param>
        /// <param name="nodeJobReason">Why the machine stopped it when nothing asked for it, such as at the machine.</param>
        /// <param name="nodeJobMeasures">What the job used, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change, and the job after it.</returns>
        public async Task<NodeTransitionResult> AcknowledgeNodeJobCancellationAsync(Guid nodeId, Guid jobId, Guid claimId, NodeJobReason nodeJobReason, NodeJobMeasures? nodeJobMeasures, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeTransitionResult(Enums.NodeTransitionOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.AcknowledgeNodeJobCancellationAsync(npgsqlConnection, nodeId, jobId, claimId, nodeJobReason, nodeJobMeasures, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Records that a machine gives up a job for now or for good: at a shutdown, sleep, exit or update, or to hand it back.
        /// <para>The job becomes interrupted at once, so its resume window starts without waiting for the lease. A job that may not run again and whose worker is gone expires at once. A hand-back returns a job that may run again to the queue without counting the attempt; a cancel in progress wins.</para>
        /// </summary>
        /// <param name="nodeId">The machine that holds the claim.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim of the machine.</param>
        /// <param name="nodeJobReason">Why the machine gives it up.</param>
        /// <param name="workerAlive">True when the worker still exists and can go on.</param>
        /// <param name="nodeJobMeasures">What the job used so far, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change, and the job after it.</returns>
        public async Task<NodeTransitionResult> AbandonNodeJobAsync(
            Guid nodeId,
            Guid jobId,
            Guid claimId,
            NodeJobReason nodeJobReason,
            bool workerAlive,
            NodeJobMeasures? nodeJobMeasures,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeTransitionResult(Enums.NodeTransitionOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.AbandonNodeJobAsync(npgsqlConnection, nodeId, jobId, claimId, nodeJobReason, workerAlive, nodeJobMeasures, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Lets the machine that held a job take it back.
        /// <para>With a live worker the claim stays and only its lease and token are new. Without one the job gets a new claim, counts an attempt and starts from its last checkpoint; a job that may not run again, or has no attempt left, expires instead. A repeat of the restart with the old claim answers the same new claim as long as it has not started. Nothing is taken back while the service is stopped, after the resume limit, or when another machine holds the job.</para>
        /// </summary>
        /// <param name="nodeId">The machine that held the job.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim it held.</param>
        /// <param name="workerAlive">True when the worker still exists and can go on.</param>
        /// <param name="jobTokenHash">The SHA-256 of the new job token.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change, and the job after it.</returns>
        public async Task<NodeTransitionResult> ResumeNodeJobAsync(Guid nodeId, Guid jobId, Guid claimId, bool workerAlive, string? jobTokenHash, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeTransitionResult(Enums.NodeTransitionOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Modify.ResumeNodeJobAsync(npgsqlConnection, nodeId, jobId, claimId, workerAlive, jobTokenHash, commandTimeout, cancellationToken);
        }
    }
}