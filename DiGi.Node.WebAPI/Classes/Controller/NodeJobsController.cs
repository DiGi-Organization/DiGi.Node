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
using System.Linq;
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
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/jobs")]
    public class NodeJobsController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodeServiceState nodeServiceState;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly IUserDirectory? userDirectory;

        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeJobsController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="userDirectory">The accounts of the platform; null on a host without the user extension, and the claim then gives out nothing.</param>
        /// <param name="timeProvider">The clock.</param>
        public NodeJobsController(NodeServiceState nodeServiceState, NodePostgreSQLConverter nodePostgreSQLConverter, IUserDirectory? userDirectory = null, TimeProvider? timeProvider = null)
        {
            this.nodeServiceState = nodeServiceState;
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.userDirectory = userDirectory;
            this.timeProvider = timeProvider ?? TimeProvider.System;
        }

        /// <summary>
        /// Claims the next job this machine may run now (04 §4). Several jobs per machine, as its budget allows; the tray claims again while it has room.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeJobClaimResult"/>; 204 when there is none or none fits; 401 without a session; 426 below the minimum version; 503 without the user directory or the database.</returns>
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
            NodeClaimResult nodeClaimResult = await nodePostgreSQLConverter.ClaimNodeJobAsync(nodeSessionIdentity.Node.Id, Query.JobTokenHash(jobToken), userDirectory, nodeServiceState.NodeConfiguration.MinimumWindowsBuild ?? 0, nodeServiceState.NodeStartupGrace, cancellationToken: cancellationToken);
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

            NodeJobRequest nodeJobRequest = new(jsonObject);
            NodeTransitionResult nodeTransitionResult = await nodePostgreSQLConverter.StartNodeJobAsync(nodeSessionIdentity.Node.Id, id, nodeJobRequest.ClaimId, cancellationToken: cancellationToken);
            return await TransitionAsync(nodeTransitionResult, nodeSessionIdentity.Node.Id, id, cancellationToken);
        }

        /// <summary>
        /// Reports progress of a running job and renews its lease (04 §4). An older <c>seq</c> or <c>checkpointSeq</c> is ignored; the answer says when the worker must stop.
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="jsonObject">The body, a <see cref="NodeJobProgressRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeJobProgressResult"/>; 401 without a session; 404 for another machine's job; 409 for a wrong claim.</returns>
        [HttpPost("{id:guid}/progress", Name = $"{nameof(NodeJobsController)}_{nameof(ProgressAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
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

            NodeJobProgressRequest nodeJobProgressRequest = new(jsonObject);

            // The limits of 04 §4: 20 log lines of 500 characters. Progress is telemetry, so an over-long line is
            // cut rather than refused - losing the lease renewal to a verbose script would end its job.
            List<string> logLines = nodeJobProgressRequest.LogLines is null
                ? []
                : [.. nodeJobProgressRequest.LogLines.Take(DiGi.Node.Constants.Limit.ProgressLogLines).Select(x => x is null ? string.Empty : (x.Length > DiGi.Node.Constants.Limit.LogLineLength ? x[..DiGi.Node.Constants.Limit.LogLineLength] : x))];

            NodeTransitionResult nodeTransitionResult = await nodePostgreSQLConverter.UpdateNodeJobProgressAsync(nodeSessionIdentity.Node.Id, id, nodeJobProgressRequest.ClaimId, nodeJobProgressRequest.Seq, nodeJobProgressRequest.Current, nodeJobProgressRequest.Total, nodeJobProgressRequest.Message, logLines, nodeJobProgressRequest.CheckpointJson, nodeJobProgressRequest.CheckpointSeq, cancellationToken: cancellationToken);
            if (nodeTransitionResult.Outcome is NodeTransitionOutcome.NotFound or NodeTransitionOutcome.Conflict or NodeTransitionOutcome.Undefined)
            {
                return await TransitionAsync(nodeTransitionResult, nodeSessionIdentity.Node.Id, id, cancellationToken);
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
        /// <returns>200 with a <see cref="NodeJobStateResult"/>; 401 without a session; 404 for another machine's job; 409 when the result is not used; 413 over 1 MiB of result.</returns>
        [HttpPost("{id:guid}/complete", Name = $"{nameof(NodeJobsController)}_{nameof(CompleteAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.ResultJsonBytes + 64 * 1024)]
        [ProducesResponseType(StatusCodes.Status200OK)]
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

            NodeJobCompleteRequest nodeJobCompleteRequest = new(jsonObject);
            if (nodeJobCompleteRequest.ResultJson?.Length > DiGi.Node.Constants.Limit.ResultJsonBytes)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status413PayloadTooLarge, DiGi.Node.Constants.NodeErrorCode.PayloadTooLarge, "The result is over 1 MiB. Larger outputs are artifacts.");
            }

            NodeTransitionResult nodeTransitionResult = await nodePostgreSQLConverter.CompleteNodeJobAsync(nodeSessionIdentity.Node.Id, id, nodeJobCompleteRequest.ClaimId, nodeJobCompleteRequest.ResultJson, nodeJobCompleteRequest.ActivityJson, nodeJobCompleteRequest.Measures, cancellationToken: cancellationToken);
            return await TransitionAsync(nodeTransitionResult, nodeSessionIdentity.Node.Id, id, cancellationToken);
        }

        /// <summary>
        /// Marks a job as failed, with the type and message of its error (04 §4). No stack traces from user packages.
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="jsonObject">The body, a <see cref="NodeJobFailRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeJobStateResult"/>; 400 over 4 KB of message; 401 without a session; 404 for another machine's job; 409 for a wrong claim.</returns>
        [HttpPost("{id:guid}/fail", Name = $"{nameof(NodeJobsController)}_{nameof(FailAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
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

            NodeJobFailRequest nodeJobFailRequest = new(jsonObject);
            if (nodeJobFailRequest.Message?.Length > DiGi.Node.Constants.Limit.ErrorMessageBytes)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The message must not exceed 4 KB.");
            }

            NodeTransitionResult nodeTransitionResult = await nodePostgreSQLConverter.FailNodeJobAsync(nodeSessionIdentity.Node.Id, id, nodeJobFailRequest.ClaimId, nodeJobFailRequest.Reason, nodeJobFailRequest.ErrorType, nodeJobFailRequest.Message, nodeJobFailRequest.ActivityJson, nodeJobFailRequest.Measures, cancellationToken: cancellationToken);
            return await TransitionAsync(nodeTransitionResult, nodeSessionIdentity.Node.Id, id, cancellationToken);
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

            NodeJobCanceledRequest nodeJobCanceledRequest = new(jsonObject);
            NodeTransitionResult nodeTransitionResult = await nodePostgreSQLConverter.AcknowledgeNodeJobCancellationAsync(nodeSessionIdentity.Node.Id, id, nodeJobCanceledRequest.ClaimId, nodeJobCanceledRequest.Reason, nodeJobCanceledRequest.Measures, cancellationToken: cancellationToken);
            return await TransitionAsync(nodeTransitionResult, nodeSessionIdentity.Node.Id, id, cancellationToken);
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

            NodeJobRequest nodeJobRequest = new(jsonObject);

            // The delivery token is refused when a complete of that claim would be refused, and when the creator
            // has no active access to the machine any more (04 §4.2).
            NodeJobClaimDetails? nodeJobClaimDetails = await nodePostgreSQLConverter.NodeJobClaimDetailsAsync(id, nodeSessionIdentity.Node.Id, cancellationToken: cancellationToken);
            if (nodeJobClaimDetails?.JobOwner is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "The creator has no access to this machine any more.");
            }

            string deliveryToken = Create.NodeJobToken();
            if (await nodePostgreSQLConverter.SetNodeJobDeliveryTokenAsync(id, nodeJobRequest.ClaimId, Query.JobTokenHash(deliveryToken), timeProvider.GetUtcNow() + DiGi.Node.Constants.Duration.JobToken, cancellationToken: cancellationToken) != true)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "The claim is not the job's current one.");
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

            NodeJobAbandonRequest nodeJobAbandonRequest = new(jsonObject);
            NodeTransitionResult nodeTransitionResult = await nodePostgreSQLConverter.AbandonNodeJobAsync(nodeSessionIdentity.Node.Id, id, nodeJobAbandonRequest.ClaimId, nodeJobAbandonRequest.Reason, nodeJobAbandonRequest.WorkerAlive, nodeJobAbandonRequest.Measures, cancellationToken: cancellationToken);
            return await TransitionAsync(nodeTransitionResult, nodeSessionIdentity.Node.Id, id, cancellationToken);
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

            NodeJobResumeRequest nodeJobResumeRequest = new(jsonObject);

            string jobToken = Create.NodeJobToken();
            NodeTransitionResult nodeTransitionResult = await nodePostgreSQLConverter.ResumeNodeJobAsync(nodeSessionIdentity.Node.Id, id, nodeJobResumeRequest.ClaimId, nodeJobResumeRequest.WorkerAlive, Query.JobTokenHash(jobToken), cancellationToken: cancellationToken);
            if (nodeTransitionResult.Outcome is NodeTransitionOutcome.NotFound or NodeTransitionOutcome.Conflict or NodeTransitionOutcome.Undefined)
            {
                return await TransitionAsync(nodeTransitionResult, nodeSessionIdentity.Node.Id, id, cancellationToken);
            }

            if (nodeTransitionResult.NodeJob is not NodeJob nodeJob)
            {
                return await TransitionAsync(nodeTransitionResult, nodeSessionIdentity.Node.Id, id, cancellationToken);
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
            string? minimumVersion = nodeConfiguration.NextMinimumVersion is string nextMinimumVersion && nodeConfiguration.NextMinimumVersionAt is DateTimeOffset nextMinimumVersionAt && nextMinimumVersionAt <= timeProvider.GetUtcNow()
                ? nextMinimumVersion
                : nodeConfiguration.MinimumVersion;
            if (minimumVersion is not null && !DiGi.Node.Query.IsVersionSupported(nodeSessionIdentity.Node.AppVersion, minimumVersion))
            {
                return Create.NodeUpdateRequiredContentResult(minimumVersion);
            }

            string? code = await nodeServiceState.NodeServiceCodeAsync(nodePostgreSQLConverter, cancellationToken);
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
        /// Maps the outcome of a job transition to its answer: a repeat answers 200 with the current state (04 §1). A job another machine holds answers 404 - someone else's resource, never 403 - while a wrong claim on one's own job answers 409, a lease lost.
        /// </summary>
        /// <param name="nodeTransitionResult">What became of the transition.</param>
        /// <param name="nodeId">The machine that asked.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer.</returns>
        private async Task<IActionResult> TransitionAsync(NodeTransitionResult nodeTransitionResult, Guid nodeId, Guid jobId, CancellationToken cancellationToken)
        {
            switch (nodeTransitionResult.Outcome)
            {
                case NodeTransitionOutcome.Undefined:
                    return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);

                case NodeTransitionOutcome.NotFound:
                    return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such job.");

                case NodeTransitionOutcome.Conflict:
                    if (await nodePostgreSQLConverter.NodeJobClaimNodeIdAsync(jobId, cancellationToken: cancellationToken) is Guid claimedNodeId && claimedNodeId != nodeId)
                    {
                        return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such job.");
                    }

                    return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "The job is in another state or the claim is not its current one.");

                default:
                    if (nodeTransitionResult.NodeJob is not NodeJob nodeJob)
                    {
                        return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
                    }

                    return Content(Core.Convert.ToSystem_String(new NodeJobStateResult(nodeJob.Id, nodeJob.Status, nodeJob.Reason))!, "application/json");
            }
        }
    }
}
