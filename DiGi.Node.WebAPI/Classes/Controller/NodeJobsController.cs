using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The jobs a machine runs (<c>node/jobs</c>, 04 §4): claim, start, progress, complete, fail, canceled, deliver, abandon and resume.
    /// <para>Every transition carries its <c>claimId</c>, is claim-checked and idempotent: a repeat answers 200 with the current state (04 §1). The routes of a job a machine already holds are never refused for an old tray - only the claim is (426, 04 §7). The kill switch hands out nothing (a claim answers 204) but a held job finishes.</para>
    /// </summary>
    [ApiController]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/jobs")]
    public class NodeJobsController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodeServiceState nodeServiceState;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeHeartbeatSignal nodeHeartbeatSignal;

        private readonly NodeWorkflowSignal nodeWorkflowSignal;

        private readonly IUserDirectory? userDirectory;

        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobsController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeHeartbeatSignal">The signal that wakes held heartbeats when a job returns to the queue.</param>
        /// <param name="nodeWorkflowSignal">The signal that a job ended, so its workflow goes on.</param>
        /// <param name="userDirectory">The accounts of the platform; null on a host without the user extension, and the claim then gives out nothing.</param>
        /// <param name="timeProvider">The clock.</param>
        public NodeJobsController(NodeServiceState nodeServiceState, NodePostgreSQLConverter nodePostgreSQLConverter, NodeHeartbeatSignal nodeHeartbeatSignal, NodeWorkflowSignal nodeWorkflowSignal, IUserDirectory? userDirectory = null, TimeProvider? timeProvider = null)
        {
            this.nodeServiceState = nodeServiceState;
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeHeartbeatSignal = nodeHeartbeatSignal;
            this.nodeWorkflowSignal = nodeWorkflowSignal;
            this.userDirectory = userDirectory;
            this.timeProvider = timeProvider ?? TimeProvider.System;
        }

        /// <summary>
        /// Claims the next job this machine may run now (04 §4). Several jobs per machine, as its budget allows; the tray claims again while it has room.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeJobClaimResult"/>; 204 when there is none or none fits, or the service is switched off; 401 without a session; 426 below the minimum version; 503 without the user directory or the database.</returns>
        [HttpPost("claim", Name = $"{nameof(NodeJobsController)}_{nameof(ClaimAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status426UpgradeRequired)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> ClaimAsync(CancellationToken cancellationToken = default)
        {
            NodeSessionIdentity? nodeSessionIdentity = await AuthenticateAsync(cancellationToken);
            if (nodeSessionIdentity is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "No session of a machine.");
            }

            IActionResult? gate = await GateAsync(nodeSessionIdentity, isClaim: true, cancellationToken);
            if (gate is not null)
            {
                return gate;
            }

            if (userDirectory is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(null, cancellationToken: cancellationToken);
            if (nodeSettingResults is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            int resumeWindowSeconds = checked(Setting(nodeSettingResults, "jobs.resumeWindowMinutes", 10) * 60);
            int resumeLimitSeconds = checked(Setting(nodeSettingResults, "jobs.resumeLimitHours", 24) * 3600);

            string jobToken = Create.NodeJobToken();
            NodeClaimResult nodeClaimResult = await nodePostgreSQLConverter.ClaimNodeJobAsync(nodeSessionIdentity.Node.Id, Query.JobTokenHash(jobToken), userDirectory, nodeServiceState.NodeConfiguration.MinimumWindowsBuild ?? 0, nodeServiceState.NodeStartupGrace, nodeServiceState.StorageState != NodeStorageState.Full, cancellationToken: cancellationToken);
            if (nodeClaimResult.Outcome == NodeClaimOutcome.Undefined)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (nodeClaimResult.Outcome != NodeClaimOutcome.Claimed || nodeClaimResult.NodeJob is not NodeJob nodeJob)
            {
                // No job, or the service is stopped: a claim that gives out nothing answers 204 (04 §4).
                return NoContent();
            }

            NodeJobClaimDetails? nodeJobClaimDetails = await nodePostgreSQLConverter.NodeJobClaimDetailsAsync(nodeJob.Id, nodeSessionIdentity.Node.Id, cancellationToken: cancellationToken);
            DateTimeOffset jobTokenExpiresAt = timeProvider.GetUtcNow() + DiGi.Node.Constants.Duration.JobToken;

            NodeJobClaimResult nodeJobClaimResult = new(
                nodeJob.Id,
                nodeJob.ClaimId ?? Guid.Empty,
                (int)DiGi.Node.Constants.Duration.Lease.TotalSeconds,
                resumeWindowSeconds,
                resumeLimitSeconds,
                nodeJobClaimDetails?.JobOwner,
                nodeJob.CheckpointJson,
                nodeJob.CheckpointSeq,
                nodeJob.Attempts,
                nodeJobClaimDetails?.Package,
                nodeJob.InputJson,
                nodeJobClaimDetails?.Capabilities,
                jobToken,
                jobTokenExpiresAt,
                nodeJobClaimDetails?.Execution,
                nodeJobClaimDetails?.Limits,
                nodeJobClaimDetails?.Reservation);

            return Content(Core.Convert.ToSystem_String(nodeJobClaimResult)!, "application/json");
        }

        /// <summary>
        /// Reports that the worker started, after the package was verified: <c>claimed → running</c> (04 §4).
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="jsonObject">The body, a <see cref="NodeJobRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeJobStateResult"/>; 401 without a session; 404 for another machine's job; 409 for a wrong claim or a job in another state.</returns>
        [HttpPost("{id:guid}/start", Name = $"{nameof(NodeJobsController)}_{nameof(StartAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> StartAsync(Guid id, [FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            NodeSessionIdentity? nodeSessionIdentity = await AuthenticateAsync(cancellationToken);
            if (nodeSessionIdentity is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "No session of a machine.");
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            if (ReadRequest(jsonObject, x => new NodeJobRequest(x), out _) is not NodeJobRequest nodeJobRequest)
            {
                return UnreadableRequestResult();
            }

            NodeTransitionResult nodeTransitionResult = await nodePostgreSQLConverter.StartNodeJobAsync(nodeSessionIdentity.Node.Id, id, nodeJobRequest.ClaimId, cancellationToken: cancellationToken);
            return await TransitionAsync(nodeTransitionResult, nodeSessionIdentity.Node.Id, id, nodeJobRequest.ClaimId, cancellationToken);
        }

        /// <summary>
        /// Reports progress of a running job and renews its lease (04 §4). An older <c>seq</c> or <c>checkpointSeq</c> is ignored; the answer says when the worker must stop.
        /// <para>A report sooner than 2 s after the last one answers 429 and changes nothing - the lease is then younger than that - and a checkpoint sooner than 30 s after the stored one is ignored. Neither limit holds for a job that waits for its worker to stop.</para>
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="jsonObject">The body, a <see cref="NodeJobProgressRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeJobProgressResult"/>; 400 for a body that cannot be read; 401 without a session; 404 for another machine's job; 409 for a wrong claim; 413 over 256 KiB of checkpoint; 429 for a report that came too soon.</returns>
        [HttpPost("{id:guid}/progress", Name = $"{nameof(NodeJobsController)}_{nameof(ProgressAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit((6 * DiGi.Node.Constants.Limit.CheckpointJsonBytes) + (128 * 1024))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        public async Task<IActionResult> ProgressAsync(Guid id, [FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            NodeSessionIdentity? nodeSessionIdentity = await AuthenticateAsync(cancellationToken);
            if (nodeSessionIdentity is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "No session of a machine.");
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            if (ReadRequest(jsonObject, x => new NodeJobProgressRequest(x), out _) is not NodeJobProgressRequest nodeJobProgressRequest)
            {
                return UnreadableRequestResult();
            }

            if (nodeJobProgressRequest.CheckpointJson is string checkpointJson && Encoding.UTF8.GetByteCount(checkpointJson) > DiGi.Node.Constants.Limit.CheckpointJsonBytes)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status413PayloadTooLarge, DiGi.Node.Constants.NodeErrorCode.PayloadTooLarge, "The checkpoint is over 256 KiB.");
            }

            // Progress is telemetry, so over-long lines are cut by the database layer rather than refused - losing the
            // lease renewal to a verbose script would end its job.
            NodeTransitionResult nodeTransitionResult = await nodePostgreSQLConverter.UpdateNodeJobProgressAsync(nodeSessionIdentity.Node.Id, id, nodeJobProgressRequest.ClaimId, nodeJobProgressRequest.Seq, nodeJobProgressRequest.Current, nodeJobProgressRequest.Total, nodeJobProgressRequest.Message, nodeJobProgressRequest.LogLines, nodeJobProgressRequest.CheckpointJson, nodeJobProgressRequest.CheckpointSeq, DiGi.Node.Constants.Duration.Progress, DiGi.Node.Constants.Duration.Checkpoint, cancellationToken: cancellationToken);
            if (nodeTransitionResult.Outcome is not (NodeTransitionOutcome.Done or NodeTransitionOutcome.Repeated))
            {
                return await TransitionAsync(nodeTransitionResult, nodeSessionIdentity.Node.Id, id, nodeJobProgressRequest.ClaimId, cancellationToken);
            }

            // A progress post counts as a heartbeat and carries the live load (04 §3.5).
            await nodePostgreSQLConverter.UpdateNodeLiveLoadAsync(nodeSessionIdentity.Node.Id, nodeJobProgressRequest.CpuPercent, nodeJobProgressRequest.AvailableMemoryMiB, cancellationToken: cancellationToken);

            // The progress response renews the job token (04 §4.2): a new secret replaces the old one while the
            // claim holds the job.
            string? jobToken = null;
            DateTimeOffset? jobTokenExpiresAt = null;
            if (nodeTransitionResult.Outcome == NodeTransitionOutcome.Done && !nodeTransitionResult.Cancel)
            {
                jobToken = Create.NodeJobToken();
                if (await nodePostgreSQLConverter.RenewNodeJobTokenAsync(id, nodeJobProgressRequest.ClaimId, Query.JobTokenHash(jobToken), cancellationToken: cancellationToken) == true)
                {
                    jobTokenExpiresAt = timeProvider.GetUtcNow() + DiGi.Node.Constants.Duration.JobToken;
                }
                else
                {
                    jobToken = null;
                }
            }

            return Content(Core.Convert.ToSystem_String(new NodeJobProgressResult(nodeTransitionResult.Cancel, nodeTransitionResult.NodeJobReason, (int)DiGi.Node.Constants.Duration.Lease.TotalSeconds, jobToken, jobTokenExpiresAt))!, "application/json");
        }

        /// <summary>
        /// Stores the result of a job and marks it succeeded (04 §4). Accepted from any claim while the job is not terminal, and for seven days after it expired; a repeat answers 200.
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="jsonObject">The body, a <see cref="NodeJobCompleteRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeJobStateResult"/>; 400 without a JSON result; 401 without a session; 404 for another machine's job; 409 when the result is not used; 413 over 1 MiB of result.</returns>
        [HttpPost("{id:guid}/complete", Name = $"{nameof(NodeJobsController)}_{nameof(CompleteAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit((6 * DiGi.Node.Constants.Limit.ResultJsonBytes) + (512 * 1024))]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        public async Task<IActionResult> CompleteAsync(Guid id, [FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            NodeSessionIdentity? nodeSessionIdentity = await AuthenticateAsync(cancellationToken);
            if (nodeSessionIdentity is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "No session of a machine.");
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            if (ReadRequest(jsonObject, x => new NodeJobCompleteRequest(x), out NodeJobMeasures? nodeJobMeasures) is not NodeJobCompleteRequest nodeJobCompleteRequest)
            {
                return UnreadableRequestResult();
            }

            if (nodeJobCompleteRequest.ResultJson is string resultJson && Encoding.UTF8.GetByteCount(resultJson) > DiGi.Node.Constants.Limit.ResultJsonBytes)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status413PayloadTooLarge, DiGi.Node.Constants.NodeErrorCode.PayloadTooLarge, "The result is over 1 MiB. Larger outputs are artifacts.");
            }

            string? directory = Query.ArtifactsDirectory(nodeServiceState.Directory, nodeServiceState.NodeConfiguration.ArtifactsDirectory);
            NodeTransitionResult nodeTransitionResult = await nodePostgreSQLConverter.CompleteNodeJobAsync(nodeSessionIdentity.Node.Id, id, nodeJobCompleteRequest.ClaimId, nodeJobCompleteRequest.ResultJson, nodeJobCompleteRequest.ActivityJson, nodeJobMeasures, (x, y) => Query.NodeJobMapRowCountAsync(directory, x, y), cancellationToken: cancellationToken);
            return await TransitionAsync(nodeTransitionResult, nodeSessionIdentity.Node.Id, id, nodeJobCompleteRequest.ClaimId, cancellationToken);
        }

        /// <summary>
        /// Marks a job as failed, with the type and message of its error (04 §4). No stack traces from user packages.
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="jsonObject">The body, a <see cref="NodeJobFailRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeJobStateResult"/>; 400 for a body that cannot be read; 401 without a session; 404 for another machine's job; 409 for a wrong claim; 413 over 4 KB of message.</returns>
        [HttpPost("{id:guid}/fail", Name = $"{nameof(NodeJobsController)}_{nameof(FailAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        public async Task<IActionResult> FailAsync(Guid id, [FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            NodeSessionIdentity? nodeSessionIdentity = await AuthenticateAsync(cancellationToken);
            if (nodeSessionIdentity is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "No session of a machine.");
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            if (ReadRequest(jsonObject, x => new NodeJobFailRequest(x), out NodeJobMeasures? nodeJobMeasures) is not NodeJobFailRequest nodeJobFailRequest)
            {
                return UnreadableRequestResult();
            }

            if (nodeJobFailRequest.Message is string message && Encoding.UTF8.GetByteCount(message) > DiGi.Node.Constants.Limit.ErrorMessageBytes)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status413PayloadTooLarge, DiGi.Node.Constants.NodeErrorCode.PayloadTooLarge, "The message must not exceed 4 KB.");
            }

            NodeTransitionResult nodeTransitionResult = await nodePostgreSQLConverter.FailNodeJobAsync(nodeSessionIdentity.Node.Id, id, nodeJobFailRequest.ClaimId, nodeJobFailRequest.Reason, nodeJobFailRequest.ErrorType, nodeJobFailRequest.Message, nodeJobFailRequest.ActivityJson, nodeJobMeasures, cancellationToken: cancellationToken);
            WakeWhenQueued(nodeTransitionResult);
            return await TransitionAsync(nodeTransitionResult, nodeSessionIdentity.Node.Id, id, nodeJobFailRequest.ClaimId, cancellationToken);
        }

        /// <summary>
        /// Acknowledges a cancellation, or reports one made at the machine (04 §4, 04 §5): <c>CancelRequested → Canceled</c>, or <c>→ Queued</c> when the reason is <c>HandedBack</c>.
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="jsonObject">The body, a <see cref="NodeJobCanceledRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeJobStateResult"/>; 401 without a session; 404 for another machine's job; 409 for a wrong claim.</returns>
        [HttpPost("{id:guid}/canceled", Name = $"{nameof(NodeJobsController)}_{nameof(CanceledAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> CanceledAsync(Guid id, [FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            NodeSessionIdentity? nodeSessionIdentity = await AuthenticateAsync(cancellationToken);
            if (nodeSessionIdentity is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "No session of a machine.");
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            if (ReadRequest(jsonObject, x => new NodeJobCanceledRequest(x), out NodeJobMeasures? nodeJobMeasures) is not NodeJobCanceledRequest nodeJobCanceledRequest)
            {
                return UnreadableRequestResult();
            }

            NodeTransitionResult nodeTransitionResult = await nodePostgreSQLConverter.AcknowledgeNodeJobCancellationAsync(nodeSessionIdentity.Node.Id, id, nodeJobCanceledRequest.ClaimId, nodeJobCanceledRequest.Reason, nodeJobMeasures, cancellationToken: cancellationToken);
            WakeWhenQueued(nodeTransitionResult);
            return await TransitionAsync(nodeTransitionResult, nodeSessionIdentity.Node.Id, id, nodeJobCanceledRequest.ClaimId, cancellationToken);
        }

        /// <summary>
        /// Asks for the delivery token that uploads the outputs of a job that finished while its lease was gone (04 §4.2, D20). Only the node that made the claim.
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="jsonObject">The body, a <see cref="NodeJobRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeJobDeliveryResult"/>; 401 without a session; 404 for another machine's job; 409 when a complete of that claim would be refused or the creator has no access any more.</returns>
        [HttpPost("{id:guid}/deliver", Name = $"{nameof(NodeJobsController)}_{nameof(DeliverAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> DeliverAsync(Guid id, [FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            NodeSessionIdentity? nodeSessionIdentity = await AuthenticateAsync(cancellationToken);
            if (nodeSessionIdentity is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "No session of a machine.");
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            if (ReadRequest(jsonObject, x => new NodeJobRequest(x), out _) is not NodeJobRequest nodeJobRequest)
            {
                return UnreadableRequestResult();
            }

            // The delivery token is issued exactly when a complete of that claim by this machine would be taken and
            // the creator still has active access to the machine (04 §4.2).
            string deliveryToken = Create.NodeJobToken();
            if (await nodePostgreSQLConverter.SetNodeJobDeliveryTokenAsync(id, nodeSessionIdentity.Node.Id, nodeJobRequest.ClaimId, Query.JobTokenHash(deliveryToken), timeProvider.GetUtcNow() + DiGi.Node.Constants.Duration.JobToken, cancellationToken: cancellationToken) != true)
            {
                return await TransitionAsync(new NodeTransitionResult(NodeTransitionOutcome.Conflict), nodeSessionIdentity.Node.Id, id, nodeJobRequest.ClaimId, cancellationToken);
            }

            return Content(Core.Convert.ToSystem_String(new NodeJobDeliveryResult(deliveryToken, (int)DiGi.Node.Constants.Duration.JobToken.TotalSeconds))!, "application/json");
        }

        /// <summary>
        /// Gives the job back for now or for good (04 §4, 16 §6.3): shutdown, sleep, exit, update, or a hand-back. The job becomes <c>Interrupted</c> at once, so nobody waits for the lease.
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="jsonObject">The body, a <see cref="NodeJobAbandonRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeJobStateResult"/>; 401 without a session; 404 for another machine's job; 409 for a wrong claim or a hand-back of a job that may not run again.</returns>
        [HttpPost("{id:guid}/abandon", Name = $"{nameof(NodeJobsController)}_{nameof(AbandonAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> AbandonAsync(Guid id, [FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            NodeSessionIdentity? nodeSessionIdentity = await AuthenticateAsync(cancellationToken);
            if (nodeSessionIdentity is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "No session of a machine.");
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            if (ReadRequest(jsonObject, x => new NodeJobAbandonRequest(x), out NodeJobMeasures? nodeJobMeasures) is not NodeJobAbandonRequest nodeJobAbandonRequest)
            {
                return UnreadableRequestResult();
            }

            NodeTransitionResult nodeTransitionResult = await nodePostgreSQLConverter.AbandonNodeJobAsync(nodeSessionIdentity.Node.Id, id, nodeJobAbandonRequest.ClaimId, nodeJobAbandonRequest.Reason, nodeJobAbandonRequest.WorkerAlive, nodeJobMeasures, cancellationToken: cancellationToken);
            WakeWhenQueued(nodeTransitionResult);
            return await TransitionAsync(nodeTransitionResult, nodeSessionIdentity.Node.Id, id, nodeJobAbandonRequest.ClaimId, cancellationToken);
        }

        /// <summary>
        /// Takes an interrupted job back (04 §4, D59): only the machine that held it, while no other has claimed it, up to the resume limit. With a gone worker the job counts a new attempt and answers its checkpoint.
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="jsonObject">The body, a <see cref="NodeJobResumeRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeJobResumeResult"/>; 401 without a session; 404 for another machine's job; 409 when it went elsewhere, was cancelled or the limit passed.</returns>
        [HttpPost("{id:guid}/resume", Name = $"{nameof(NodeJobsController)}_{nameof(ResumeAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        public async Task<IActionResult> ResumeAsync(Guid id, [FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            NodeSessionIdentity? nodeSessionIdentity = await AuthenticateAsync(cancellationToken);
            if (nodeSessionIdentity is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "No session of a machine.");
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            if (ReadRequest(jsonObject, x => new NodeJobResumeRequest(x), out _) is not NodeJobResumeRequest nodeJobResumeRequest)
            {
                return UnreadableRequestResult();
            }

            string jobToken = Create.NodeJobToken();
            NodeTransitionResult nodeTransitionResult = await nodePostgreSQLConverter.ResumeNodeJobAsync(nodeSessionIdentity.Node.Id, id, nodeJobResumeRequest.ClaimId, nodeJobResumeRequest.WorkerAlive, Query.JobTokenHash(jobToken), cancellationToken: cancellationToken);
            if (nodeTransitionResult.Outcome is not (NodeTransitionOutcome.Done or NodeTransitionOutcome.Repeated) || nodeTransitionResult.NodeJob is not NodeJob nodeJob)
            {
                return await TransitionAsync(nodeTransitionResult, nodeSessionIdentity.Node.Id, id, nodeJobResumeRequest.ClaimId, cancellationToken);
            }

            // A job that expired on this call, or waits for its worker to stop, is not taken back: a 200 would make
            // the tray run it again. The expiry itself stays committed.
            if (nodeJob.Status is not (NodeJobStatus.Claimed or NodeJobStatus.Running))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "The job cannot be taken back: it has ended or is being stopped.");
            }

            NodeJobResumeResult nodeJobResumeResult = new(
                nodeJob.ClaimId ?? nodeJobResumeRequest.ClaimId,
                (int)DiGi.Node.Constants.Duration.Lease.TotalSeconds,
                jobToken,
                timeProvider.GetUtcNow() + DiGi.Node.Constants.Duration.JobToken,
                nodeJob.CheckpointJson,
                nodeJob.CheckpointSeq,
                nodeJob.Attempts);

            return Content(Core.Convert.ToSystem_String(nodeJobResumeResult)!, "application/json");
        }

        /// <summary>
        /// Authenticates the request as a machine's session, refusing a pending key and a key past its rotation (04 §2.1 rule 6).
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The machine, or null when the request is refused.</returns>
        private async Task<NodeSessionIdentity?> AuthenticateAsync(CancellationToken cancellationToken)
        {
            NodeSessionIdentity? nodeSessionIdentity = await nodePostgreSQLConverter.NodeSessionIdentityAsync(Request.Headers.Authorization, cancellationToken: cancellationToken);
            if (nodeSessionIdentity is null || nodeSessionIdentity.IsPendingKey || Query.IsNodeKeyRotationDue(nodeSessionIdentity.Node))
            {
                return null;
            }

            return nodeSessionIdentity;
        }

        /// <summary>
        /// The gates before the claim: the version rule of 04 §7 and the state of the service. A held job's routes never see these.
        /// </summary>
        /// <param name="nodeSessionIdentity">The machine.</param>
        /// <param name="isClaim">True on the claim, the only route these gates cover.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer to send instead, or null to go on.</returns>
        private async Task<IActionResult?> GateAsync(NodeSessionIdentity nodeSessionIdentity, bool isClaim, CancellationToken cancellationToken)
        {
            if (!isClaim)
            {
                return null;
            }

            NodeConfiguration nodeConfiguration = nodeServiceState.NodeConfiguration;
            string? minimumVersion = Query.MinimumVersion(nodeConfiguration, timeProvider.GetUtcNow());
            if (minimumVersion is not null && !DiGi.Node.Query.IsVersionSupported(nodeSessionIdentity.Node.AppVersion, minimumVersion))
            {
                return Create.NodeUpdateRequiredContentResult(minimumVersion);
            }

            string? code = await nodeServiceState.NodeServiceCodeAsync(nodePostgreSQLConverter, cancellationToken);
            if (code == DiGi.Node.Constants.NodeErrorCode.NodeServiceDisabled)
            {
                // The kill switch or a stop of everything hands out nothing (04 §5).
                return NoContent();
            }

            if (code == DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            return null;
        }

        /// <summary>
        /// Reads one setting of the list, with the agreed value when nothing is stored.
        /// </summary>
        /// <param name="nodeSettingResults">The settings as they count now.</param>
        /// <param name="key">The setting.</param>
        /// <param name="fallback">The value when the key is not in the list.</param>
        /// <returns>The value.</returns>
        private static int Setting(List<NodeSettingResult> nodeSettingResults, string key, int fallback)
        {
            return nodeSettingResults.Find(x => x.Key == key) is NodeSettingResult nodeSettingResult ? (int)Math.Clamp(nodeSettingResult.Value, int.MinValue, int.MaxValue) : fallback;
        }

        /// <summary>
        /// Maps the outcome of a job transition to its answer: a repeat answers 200 with the current state (04 §1). A job another machine holds answers 404 - someone else's resource, never 403 - while a wrong claim on one's own job, or a claim the machine made and lost, answers 409, a lease lost.
        /// </summary>
        /// <param name="nodeTransitionResult">What became of the transition.</param>
        /// <param name="nodeId">The machine that asked.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim the machine named.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer.</returns>
        private async Task<IActionResult> TransitionAsync(NodeTransitionResult nodeTransitionResult, Guid nodeId, Guid jobId, Guid claimId, CancellationToken cancellationToken)
        {
            switch (nodeTransitionResult.Outcome)
            {
                case NodeTransitionOutcome.Undefined:
                    return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);

                case NodeTransitionOutcome.NotFound:
                    return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such job.");

                case NodeTransitionOutcome.Invalid:
                    return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The request is incomplete or a value is not allowed.");

                case NodeTransitionOutcome.TooEarly:
                    return Create.NodeErrorContentResult(StatusCodes.Status429TooManyRequests, DiGi.Node.Constants.NodeErrorCode.RateLimited, "The report came too soon after the last one.", retryAfterSeconds: (int)DiGi.Node.Constants.Duration.Progress.TotalSeconds);

                case NodeTransitionOutcome.Conflict:
                    if (await nodePostgreSQLConverter.NodeJobClaimNodeIdAsync(jobId, cancellationToken: cancellationToken) is Guid claimedNodeId && claimedNodeId != nodeId && !await nodePostgreSQLConverter.HasNodeJobClaimAsync(jobId, nodeId, claimId, cancellationToken: cancellationToken))
                    {
                        return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such job.");
                    }

                    return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "The job is in another state or the claim is not its current one.");

                default:
                    if (nodeTransitionResult.NodeJob is not NodeJob nodeJob)
                    {
                        return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
                    }

                    if ((int)nodeJob.Status >= 10)
                    {
                        nodeWorkflowSignal.SignalJob(nodeJob.Id);
                    }

                    return Content(Core.Convert.ToSystem_String(new NodeJobStateResult(nodeJob.Id, nodeJob.Status, nodeJob.Reason))!, "application/json");
            }
        }

        /// <summary>
        /// Reads the body of a job route. The measures are read apart, so they never refuse a call and no type the sender names is bound.
        /// </summary>
        /// <typeparam name="TRequest">The request of the route.</typeparam>
        /// <param name="jsonObject">The body, or null.</param>
        /// <param name="func">Builds the request from the body.</param>
        /// <param name="nodeJobMeasures">What the job used, or null.</param>
        /// <returns>The request, or null when a field of the body cannot be read, such as a claim that is not an id.</returns>
        private static TRequest? ReadRequest<TRequest>(JsonObject? jsonObject, Func<JsonObject?, TRequest> func, out NodeJobMeasures? nodeJobMeasures) where TRequest : class
        {
            nodeJobMeasures = null;

            try
            {
                if (jsonObject is not null && jsonObject.TryGetPropertyValue(nameof(NodeJobCompleteRequest.Measures), out JsonNode? jsonNode))
                {
                    nodeJobMeasures = Create.NodeJobMeasures(jsonNode);
                    jsonObject.Remove(nameof(NodeJobCompleteRequest.Measures));
                }

                return func(jsonObject);
            }
            catch (Exception exception) when (exception is InvalidOperationException or FormatException or ArgumentException or InvalidCastException or OverflowException)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: a body of a job route cannot be read: {Message}", nameof(NodeJobsController), exception.Message);
                return null;
            }
        }

        /// <summary>
        /// Answers a body that cannot be read.
        /// </summary>
        /// <returns>The 400 answer.</returns>
        private static NodeErrorContentResult UnreadableRequestResult()
        {
            return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "A field of the body cannot be read.");
        }

        /// <summary>
        /// Wakes the held heartbeats when a committed change put a job back into the queue (04 §3.3).
        /// </summary>
        /// <param name="nodeTransitionResult">What became of the transition.</param>
        private void WakeWhenQueued(NodeTransitionResult nodeTransitionResult)
        {
            if (nodeTransitionResult.Outcome == NodeTransitionOutcome.Done && nodeTransitionResult.NodeJob?.Status == NodeJobStatus.Queued)
            {
                nodeHeartbeatSignal.WakeAll();
            }
        }
    }
}
