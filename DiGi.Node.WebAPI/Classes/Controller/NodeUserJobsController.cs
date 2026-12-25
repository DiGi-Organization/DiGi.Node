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
using System.Text;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The job routes of a signed-in account (<c>node/user/jobs</c>, 04 §6): run a script, list and read the jobs, cancel one and run one again.
    /// <para>The two reads accept a session or a personal access token of the scope <c>node.read</c>. The writes accept a session only: running with a token is the scope <c>node.run</c> of phase 3 (04 §6.1).</para>
    /// <para>Every job is the creator's: another account's job is answered 404, as one that does not exist.</para>
    /// </summary>
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [NodeDatabaseExceptionFilter]
    [Route("node/user/jobs")]
    public class NodeUserJobsController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodeServiceState nodeServiceState;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeHeartbeatSignal nodeHeartbeatSignal;

        private readonly NodeWorkflowSignal nodeWorkflowSignal;

        private readonly NodeAdminConfiguration nodeAdminConfiguration;

        private readonly NodeServerStepQueue nodeServerStepQueue;

        private readonly TimeProvider timeProvider;

        private readonly IUserDirectory? userDirectory;

        private readonly DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager;

        private readonly DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore;

        private readonly DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore;

        private readonly DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserJobsController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeHeartbeatSignal">The held heartbeats, woken when a job arrives or is cancelled.</param>
        /// <param name="nodeWorkflowSignal">The signal that a job ended, so its workflow goes on.</param>
        /// <param name="nodeAdminConfiguration">The keys of the system definitions, for the check of a saved setup.</param>
        /// <param name="nodeServerStepQueue">The steps the server itself runs, for the check of a saved setup.</param>
        /// <param name="timeProvider">The clock of the service.</param>
        /// <param name="userDirectory">The accounts of the platform; null on a host without the user extension.</param>
        /// <param name="securityKeyManager">The keys the user sessions are signed with; null on a host without the user extension.</param>
        /// <param name="tokenRevocationStore">The revoked user sessions; null on a host without the user extension.</param>
        /// <param name="sessionValidityStore">The time from which the sessions of an account are valid; null on a host without the user extension.</param>
        /// <param name="accessTokenValidator">The personal access tokens; null on a host without the user extension.</param>
        public NodeUserJobsController(
            NodeServiceState nodeServiceState,
            NodePostgreSQLConverter nodePostgreSQLConverter,
            NodeHeartbeatSignal nodeHeartbeatSignal,
            NodeWorkflowSignal nodeWorkflowSignal,
            NodeAdminConfiguration nodeAdminConfiguration,
            NodeServerStepQueue nodeServerStepQueue,
            TimeProvider timeProvider,
            IUserDirectory? userDirectory = null,
            DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager = null,
            DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore = null,
            DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore = null,
            DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator = null)
        {
            this.nodeServiceState = nodeServiceState;
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeHeartbeatSignal = nodeHeartbeatSignal;
            this.nodeWorkflowSignal = nodeWorkflowSignal;
            this.nodeAdminConfiguration = nodeAdminConfiguration;
            this.nodeServerStepQueue = nodeServerStepQueue;
            this.timeProvider = timeProvider;
            this.userDirectory = userDirectory;
            this.securityKeyManager = securityKeyManager;
            this.tokenRevocationStore = tokenRevocationStore;
            this.sessionValidityStore = sessionValidityStore;
            this.accessTokenValidator = accessTokenValidator;
        }

        /// <summary>
        /// Runs a script: creates a queued job, gives the best free machine a head start and wakes the machines that may take it (04 §6, D57).
        /// <para>A repeated <c>requestId</c> answers the job it already created, so a click lost on a slow link never runs twice. A request with the header <c>X-DiGi-Subject: Assistant</c> is recorded as made by the assistant (19 §7).</para>
        /// </summary>
        /// <param name="jsonObject">A <see cref="NodeJobCreateRequest"/>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with the <see cref="NodeJob"/>; 400 for a request or input that does not fit; 401 without a session; 404 for a script or machine the caller cannot use; 409 for a disabled script (with the newest version) or a reused <c>requestId</c>; 413 for an input over the limit; 429 when the account has too many jobs; 503 when the service is off or the database does not answer.</returns>
        [HttpPost("", Name = $"{nameof(NodeUserJobsController)}_{nameof(PostAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit((6 * DiGi.Node.Constants.Limit.InputJsonBytes) + 4096)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status413PayloadTooLarge)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> PostAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            NodeRunCaller nodeRunCaller = await CallerAsync(cancellationToken);
            if (nodeRunCaller.NodeUserResult is null)
            {
                return Unavailable();
            }

            if (nodeRunCaller.NodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to run a script.");
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            NodeJobCreator? nodeJobCreator = nodeRunCaller.CreatedBy;
            if (nodeJobCreator is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"The header {DiGi.Node.Constants.HeaderName.Subject} holds an unknown value.");
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeJobCreateRequest), nameof(NodeJobCreateRequest.InputJson));
            if (jsonObject_Request is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body does not match the request.");
            }

            NodeJobCreateRequest nodeJobCreateRequest = new(jsonObject_Request);

            NodeJobTarget nodeJobTarget = nodeJobCreateRequest.Target;
            if (nodeJobCreateRequest.PackageId == Guid.Empty || nodeJobCreateRequest.RequestId == Guid.Empty)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "packageId and requestId are required.");
            }

            if (nodeJobTarget == NodeJobTarget.Undefined || !Enum.IsDefined(nodeJobTarget) || (nodeJobTarget == NodeJobTarget.Node) != (nodeJobCreateRequest.NodeId is not null))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "target must name a machine selection, and nodeId goes with the target Node only.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            return await InsertAsync(
                nodeUser,
                nodeJobCreator.Value,
                nodeRunCaller.AccessTokenIdentity,
                nodeJobCreateRequest.Reason,
                nodeJobCreateRequest.PackageId,
                nodeJobTarget,
                nodeJobCreateRequest.NodeId,
                nodeJobCreateRequest.InputJson,
                nodeJobCreateRequest.RequestId,
                null,
                null,
                nodeJobCreateRequest.SetupId,
                nodeJobCreateRequest.SetupConfirmed && nodeJobCreator.Value == DiGi.Node.Enums.NodeJobCreator.User,
                cancellationToken);
        }

        /// <summary>
        /// Lists the caller's jobs, newest first, with their progress (04 §6).
        /// </summary>
        /// <param name="state">A <see cref="NodeJobStatus"/> to list only the jobs in it, or nothing for all.</param>
        /// <param name="take">How many at most; 50 by default, never over 200.</param>
        /// <param name="standalone">True to list only the jobs that belong to no workflow, as a page does that lists workflows of its own.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeJobsResult"/>; 400 for an unknown state; 401 without a session or a <c>node.read</c> token; 503 when the service is off or the database does not answer.</returns>
        [HttpGet("", Name = $"{nameof(NodeUserJobsController)}_{nameof(GetAsync)}")]
        [NodeModelRead]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetAsync([FromQuery] int? state = null, [FromQuery] int? take = null, [FromQuery] bool? standalone = null, CancellationToken cancellationToken = default)
        {
            NodeUserResult? nodeUserResult = await ReaderAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Unavailable();
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to see your jobs.");
            }

            NodeJobStatus? nodeJobStatus = state is null ? null : (NodeJobStatus)state.Value;
            if (nodeJobStatus is NodeJobStatus nodeJobStatus_Requested && (nodeJobStatus_Requested == NodeJobStatus.Undefined || !Enum.IsDefined(nodeJobStatus_Requested)))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "state is not a job state.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            int count = Math.Clamp(take ?? DiGi.Node.Constants.Limit.DefaultTake, 1, DiGi.Node.Constants.Limit.MaxTake);

            List<NodeJob>? nodeJobs = await nodePostgreSQLConverter.NodeJobsAsync(nodeUser.UserId, count, nodeServiceState.NodeStartupGrace.EndsAt, nodeJobStatus, standalone == true, cancellationToken: cancellationToken);
            if (nodeJobs is null)
            {
                return Unavailable();
            }

            return Content(Core.Convert.ToSystem_String(new NodeJobsResult(nodeJobs))!, "application/json");
        }

        /// <summary>
        /// Reads one of the caller's jobs with its last log lines and its result (04 §6).
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeJobDetailsResult"/>; 401 without a session or a <c>node.read</c> token; 404 for a job that is not the caller's; 503 when the service is off or the database does not answer.</returns>
        [HttpGet("{id:guid}", Name = $"{nameof(NodeUserJobsController)}_{nameof(GetByIdAsync)}")]
        [NodeModelRead]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            NodeUserResult? nodeUserResult = await ReaderAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Unavailable();
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to see your jobs.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            NodeJob? nodeJob = await nodePostgreSQLConverter.NodeJobAsync(id, nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
            if (nodeJob is null)
            {
                return NotFoundJob();
            }

            List<string>? logLines = await nodePostgreSQLConverter.NodeJobLogLinesAsync(id, cancellationToken: cancellationToken);
            if (logLines is null)
            {
                return Unavailable();
            }

            NodeMemoryRerun? nodeMemoryRerun = null;
            if (nodeJob.Status == NodeJobStatus.Failed && nodeJob.Reason == NodeJobReason.MemoryLimit && await nodePostgreSQLConverter.NodeJobWorkflowIdAsync(id, cancellationToken: cancellationToken) is null)
            {
                nodeMemoryRerun = await MemoryRerunAsync(nodeJob, nodeUser.UserId, cancellationToken);
            }

            NodeJobMeasures? nodeJobMeasures = await nodePostgreSQLConverter.NodeJobMeasuresAsync(id, cancellationToken: cancellationToken);

            return Content(Core.Convert.ToSystem_String(new NodeJobDetailsResult(nodeJob, logLines, nodeMemoryRerun, nodeJobMeasures))!, "application/json");
        }

        /// <summary>
        /// Cancels one of the caller's jobs: a queued or interrupted one ends at once, one a machine works on is asked to stop (04 §6).
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeJobStateResult"/>; 400 without a JSON content type; 401 without a session; 404 for a job that is not the caller's; 409 for a job that has ended; 503 when the service is off or the database does not answer.</returns>
        [HttpPost("{id:guid}/cancel", Name = $"{nameof(NodeUserJobsController)}_{nameof(CancelAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> CancelAsync(Guid id, CancellationToken cancellationToken = default)
        {
            NodeRunCaller nodeRunCaller = await CallerAsync(cancellationToken);
            if (nodeRunCaller.NodeUserResult is null)
            {
                return Unavailable();
            }

            if (nodeRunCaller.NodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to cancel a job.");
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            if (nodeRunCaller.CreatedBy is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"The header {DiGi.Node.Constants.HeaderName.Subject} holds an unknown value.");
            }

            if (nodeRunCaller.CreatedBy != DiGi.Node.Enums.NodeJobCreator.User && await Query.NodeAiCancelRefusalAsync(nodePostgreSQLConverter, nodeRunCaller, nodeUser, id, false, cancellationToken) is NodeErrorContentResult nodeErrorContentResult_Model)
            {
                return nodeErrorContentResult_Model;
            }

            NodeTransitionResult nodeTransitionResult = await nodePostgreSQLConverter.CancelNodeJobAsync(id, nodeUser.UserId, null, cancellationToken: cancellationToken);
            switch (nodeTransitionResult.Outcome)
            {
                case NodeTransitionOutcome.Done:
                case NodeTransitionOutcome.Repeated:
                    break;

                case NodeTransitionOutcome.NotFound:
                    return NotFoundJob();

                case NodeTransitionOutcome.Conflict:
                    return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "The job has already ended.");

                case NodeTransitionOutcome.Invalid:
                    return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The job cannot be cancelled.");

                default:
                    return Unavailable();
            }

            NodeJob? nodeJob = nodeTransitionResult.NodeJob ?? await nodePostgreSQLConverter.NodeJobAsync(id, nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
            if (nodeJob is null)
            {
                return Unavailable();
            }

            // The machine that holds the job learns it at once instead of at its next poll.
            if (nodeJob.ClaimedNodeId is Guid claimedNodeId)
            {
                nodeHeartbeatSignal.Wake(claimedNodeId);
            }

            if ((int)nodeJob.Status >= 10)
            {
                nodeWorkflowSignal.SignalJob(nodeJob.Id);
            }

            return Content(Core.Convert.ToSystem_String(new NodeJobStateResult(nodeJob.Id, nodeJob.Status, nodeJob.Reason))!, "application/json");
        }

        /// <summary>
        /// Deletes one of the caller's ended jobs with its log, its result and its files (05 §5, D95). It cannot be undone. A file another run of the account uses, or that the user uploaded, stays.
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200; 400 without an id; 401 without the user's session; 403 for an AI model; 404 for a job that is not the caller's; 409 for a job that has not ended, or that is part of a workflow; 503 when the service is off or the data cannot be written.</returns>
        [HttpDelete("", Name = $"{nameof(NodeUserJobsController)}_{nameof(DeleteAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> DeleteAsync([FromQuery] Guid? id = null, CancellationToken cancellationToken = default)
        {
            NodeUserResult? nodeUserResult = await UserAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Unavailable();
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to delete a job.");
            }

            if (Query.NodeModelRefusal(Request.Headers) is NodeErrorContentResult nodeErrorContentResult_Model)
            {
                return nodeErrorContentResult_Model;
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            if (id is not Guid id_Job || id_Job == Guid.Empty)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "id is required.");
            }

            NodeTransitionOutcome nodeTransitionOutcome = await nodePostgreSQLConverter.DeleteNodeJobAsync(id_Job, nodeUser.UserId, cancellationToken: cancellationToken);
            return nodeTransitionOutcome switch
            {
                NodeTransitionOutcome.Done => Ok(),
                NodeTransitionOutcome.NotFound => NotFoundJob(),
                NodeTransitionOutcome.Conflict => Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "The job has not ended yet. Cancel it first."),
                NodeTransitionOutcome.Invalid => Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "The job is part of a workflow. Delete the workflow."),
                _ => Unavailable(),
            };
        }

        /// <summary>
        /// Runs an expired, failed or cancelled job again with the same input, continuing from its checkpoint (04 §6).
        /// <para>When its version of the script is disabled, the answer is 409 with the newest one; sending that as <c>packageId</c> starts it from the beginning (D102).</para>
        /// <para>With <c>memoryLimitMiB</c> the new job may use more memory than the manifest's limit, up to its signed upper end; 400 above it, for a user's package, or when no machine gives a job that much (25 §2, D126). Without it the job keeps the limit it had, for the same package.</para>
        /// </summary>
        /// <param name="id">The job to run again.</param>
        /// <param name="jsonObject">A <see cref="NodeJobRerunRequest"/>, or an empty object.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with the new <see cref="NodeJob"/>; otherwise the answers of <see cref="PostAsync"/>, and 409 for a job that has not expired, failed or been cancelled.</returns>
        [HttpPost("{id:guid}/rerun", Name = $"{nameof(NodeUserJobsController)}_{nameof(RerunAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> RerunAsync(Guid id, [FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            NodeUserResult? nodeUserResult = await UserAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Unavailable();
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to run a job again.");
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            NodeJobCreator? nodeJobCreator = RequestNodeJobCreator();
            if (nodeJobCreator is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"The header {DiGi.Node.Constants.HeaderName.Subject} holds an unknown value.");
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeJobRerunRequest));
            if (jsonObject_Request is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body does not match the request.");
            }

            NodeJobRerunRequest nodeJobRerunRequest = new(jsonObject_Request);

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            NodeJob? nodeJob = await nodePostgreSQLConverter.NodeJobAsync(id, nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
            if (nodeJob is null)
            {
                return NotFoundJob();
            }

            if (nodeJob.Status is not (NodeJobStatus.Expired or NodeJobStatus.Failed or NodeJobStatus.Canceled))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "Only an expired, failed or cancelled job can be run again.");
            }

            Guid packageId = nodeJobRerunRequest.PackageId ?? nodeJob.PackageId;
            if (packageId != nodeJob.PackageId)
            {
                NodePackage? nodePackage_Job = await nodePostgreSQLConverter.NodePackageAsync(nodeJob.PackageId, nodeUser.UserId, cancellationToken: cancellationToken);
                NodePackage? nodePackage_Request = await nodePostgreSQLConverter.NodePackageAsync(packageId, nodeUser.UserId, cancellationToken: cancellationToken);
                if (nodePackage_Request is null)
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such script.");
                }

                if (!string.Equals(nodePackage_Job?.Manifest?.Name, nodePackage_Request.Manifest?.Name, StringComparison.Ordinal))
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "packageId must be a version of the same script.");
                }
            }

            int? memoryLimitMiB = nodeJobRerunRequest.MemoryLimitMiB ?? (packageId == nodeJob.PackageId ? nodeJob.MemoryLimitMiB : null);
            if (nodeJobRerunRequest.MemoryLimitMiB is int memoryMiB_Request)
            {
                NodePackage? nodePackage = await nodePostgreSQLConverter.NodePackageAsync(packageId, nodeUser.UserId, cancellationToken: cancellationToken);
                if (nodePackage is null)
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such script.");
                }

                PackageLimits? packageLimits = nodePackage.Manifest?.Limits;
                int? memoryMiB_Max = nodePackage.Manifest?.Trust == PackageTrust.System ? packageLimits?.MemoryMaxMiB : null;
                if (memoryMiB_Max is null)
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "This script cannot be given more memory.");
                }

                if (memoryMiB_Request < packageLimits!.MemoryMiB || memoryMiB_Request > memoryMiB_Max)
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"memoryLimitMiB must be from {packageLimits.MemoryMiB} to {memoryMiB_Max}.");
                }
            }

            return await InsertAsync(nodeUser, nodeJobCreator.Value, null, null, packageId, nodeJob.Target, nodeJob.NodeId, nodeJob.InputJson, nodeJobRerunRequest.RequestId, nodeJob.Id, memoryLimitMiB, null, false, cancellationToken);
        }

        // Whether a job that needed more memory than it had can be run again with more, on the machines the new job may go to.
        private async Task<NodeMemoryRerun?> MemoryRerunAsync(NodeJob nodeJob, int userId, CancellationToken cancellationToken)
        {
            NodePackage? nodePackage = await nodePostgreSQLConverter.NodePackageAsync(nodeJob.PackageId, userId, cancellationToken: cancellationToken);
            List<NodeUserMachineResult>? nodeUserMachineResults = await nodePostgreSQLConverter.NodeUserMachineResultsAsync(userId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
            if (nodePackage?.Manifest is not PackageManifest packageManifest || nodeUserMachineResults is null)
            {
                return null;
            }

            (List<NodeUserMachineResult> nodeUserMachineResults_Possible, _) = PossibleMachines(nodeUserMachineResults, packageManifest, nodeJob.Target, nodeJob.NodeId);

            return DiGi.Node.Create.NodeMemoryRerun(nodeJob.MemoryLimitMiB ?? packageManifest.Limits?.MemoryMiB ?? 0, packageManifest.Trust == PackageTrust.System ? packageManifest.Limits?.MemoryMaxMiB : null, nodeUserMachineResults_Possible.Select(x => x.Node.Budget?.MemoryMiB ?? 0));
        }

        private static NodeErrorContentResult NotFoundJob()
        {
            return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such job.");
        }

        private static NodeErrorContentResult Unavailable()
        {
            return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
        }

        /// <summary>
        /// Checks a new job against the script and the machines it may go to, stores it and wakes those machines.
        /// </summary>
        /// <summary>
        /// The user's Run for a job of an AI model that waits (19 §5). Everything is checked again, so an action that is now denied stays denied.
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="jsonObject">The body, a <see cref="NodeApprovalRequest"/>: another machine, and whether to always allow.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with the <see cref="NodeJob"/>; 401 without a session, also with a personal access token; 403 <c>NotForModels</c>, <c>AiPaused</c>, <c>AiDenied</c> or <c>SessionNotFresh</c>; 404 for no such job or machine; 409 when it does not wait; 429 at a limit.</returns>
        [HttpPost("{id:guid}/approve", Name = $"{nameof(NodeUserJobsController)}_{nameof(ApproveAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        public async Task<IActionResult> ApproveAsync(Guid id, [FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            (System.Security.Claims.ClaimsPrincipal? claimsPrincipal, bool isUnavailable) = await Query.UserPrincipalAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, Request.Headers.Authorization, cancellationToken);
            NodeUserResult? nodeUserResult = isUnavailable ? null : await UserAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Unavailable();
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to answer a request.");
            }

            if (Query.NodeModelRefusal(Request.Headers) is NodeErrorContentResult nodeErrorContentResult_Model)
            {
                return nodeErrorContentResult_Model;
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeApprovalRequest));
            if (jsonObject_Request is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body does not match the request.");
            }

            NodeApprovalRequest nodeApprovalRequest = new(jsonObject_Request);
            if (nodeApprovalRequest.Always && !DiGi.WebAPI.Query.IsSessionFresh(claimsPrincipal))
            {
                return Create.NodeAiOutcomeContentResult(NodeAiOutcome.SessionNotFresh)!;
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            NodeJob? nodeJob = await nodePostgreSQLConverter.NodeJobAsync(id, nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
            if (nodeJob is null)
            {
                return NotFoundJob();
            }

            PackageManifest? packageManifest = (await nodePostgreSQLConverter.NodePackageAsync(nodeJob.PackageId, nodeUser.UserId, cancellationToken: cancellationToken))?.Manifest;
            List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(null, cancellationToken: cancellationToken);
            List<NodeUserMachineResult>? nodeUserMachineResults = await nodePostgreSQLConverter.NodeUserMachineResultsAsync(nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
            if (packageManifest is null || nodeSettingResults is null || nodeUserMachineResults is null)
            {
                return Unavailable();
            }

            // The user may choose another machine in the card; the model cannot change anything.
            NodeJobTarget nodeJobTarget = nodeApprovalRequest.NodeId is null ? nodeJob.Target : NodeJobTarget.Node;
            Guid? nodeId = nodeApprovalRequest.NodeId ?? nodeJob.NodeId;
            (List<NodeUserMachineResult> nodeUserMachineResults_Possible, NodeErrorContentResult? nodeErrorContentResult_Machine) = PossibleMachines(nodeUserMachineResults, packageManifest, nodeJobTarget, nodeId);
            if (nodeErrorContentResult_Machine is not null)
            {
                return nodeErrorContentResult_Machine;
            }

            List<Guid> nodeIds = [.. nodeUserMachineResults_Possible.Select(x => x.Node.Id)];
            List<Guid> preferredNodeIds = [];
            if (nodeJobTarget != NodeJobTarget.Node)
            {
                DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
                preferredNodeIds = nodeUserMachineResults_Possible.PreferredNodeIds(packageManifest, nodeJobTarget, nodeServiceState.NodeStatusOptions(nodeSettingResults, dateTimeOffset), nodeHeartbeatSignal, dateTimeOffset);
            }

            (NodeAiOutcome nodeAiOutcome, Guid? preferredNodeId) = await nodePostgreSQLConverter.ApproveNodeJobAsync(id, nodeUser, nodeJobTarget, nodeId, packageManifest, nodeIds, preferredNodeIds, nodeApprovalRequest.Always, nodeServiceState.NodeConfiguration.MinimumWindowsBuild, cancellationToken: cancellationToken);
            if (Create.NodeAiOutcomeContentResult(nodeAiOutcome) is NodeErrorContentResult nodeErrorContentResult_Outcome)
            {
                return nodeErrorContentResult_Outcome;
            }

            if (nodeAiOutcome == NodeAiOutcome.Done)
            {
                Wake(nodeIds, preferredNodeId);
            }

            NodeJob? nodeJob_Stored = await nodePostgreSQLConverter.NodeJobAsync(id, nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);

            return nodeJob_Stored is null ? Unavailable() : Content(Core.Convert.ToSystem_String(nodeJob_Stored)!, "application/json");
        }

        /// <summary>
        /// The user's Deny for a job of an AI model that waits (19 §5).
        /// </summary>
        /// <param name="id">The job.</param>
        /// <param name="jsonObject">An empty JSON object, so only a page of the same site can send it.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with the <see cref="NodeJob"/>; 401 without a session; 403 <c>NotForModels</c>; 404; 409 when it does not wait.</returns>
        [HttpPost("{id:guid}/deny", Name = $"{nameof(NodeUserJobsController)}_{nameof(DenyAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        public async Task<IActionResult> DenyAsync(Guid id, [FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            NodeUserResult? nodeUserResult = await UserAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Unavailable();
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to answer a request.");
            }

            if (Query.NodeModelRefusal(Request.Headers) is NodeErrorContentResult nodeErrorContentResult_Model)
            {
                return nodeErrorContentResult_Model;
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            NodeAiOutcome nodeAiOutcome = await nodePostgreSQLConverter.DenyNodeJobAsync(id, nodeUser.UserId, cancellationToken: cancellationToken);
            if (Create.NodeAiOutcomeContentResult(nodeAiOutcome) is NodeErrorContentResult nodeErrorContentResult_Outcome)
            {
                return nodeErrorContentResult_Outcome;
            }

            NodeJob? nodeJob = await nodePostgreSQLConverter.NodeJobAsync(id, nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);

            return nodeJob is null ? Unavailable() : Content(Core.Convert.ToSystem_String(nodeJob)!, "application/json");
        }

        private async Task<IActionResult> InsertAsync(
            NodeUser nodeUser,
            NodeJobCreator nodeJobCreator,
            DiGi.WebAPI.Classes.AccessTokenIdentity? accessTokenIdentity,
            string? reason,
            Guid packageId,
            NodeJobTarget nodeJobTarget,
            Guid? nodeId,
            string? inputJson,
            Guid? requestId,
            Guid? resumeFromJobId,
            int? memoryLimitMiB,
            Guid? setupId,
            bool isSetupConfirmed,
            CancellationToken cancellationToken)
        {
            if (inputJson is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "inputJson is required.");
            }

            if (Encoding.UTF8.GetByteCount(inputJson) > DiGi.Node.Constants.Limit.InputJsonBytes)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status413PayloadTooLarge, DiGi.Node.Constants.NodeErrorCode.PayloadTooLarge, "The input is over the limit.");
            }

            if (!inputJson.IsPostgreSQLJson())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The input is not JSON the service can store.");
            }

            // A repeated request is answered by what it did the first time, whatever has changed since.
            bool repeated = requestId is Guid requestId_Known && await nodePostgreSQLConverter.NodeJobIdByRequestIdAsync(nodeUser.UserId, requestId_Known, cancellationToken: cancellationToken) is not null;

            List<Guid> nodeIds = [];
            List<Guid> preferredNodeIds = [];
            PackageManifest? packageManifest_Run = null;
            NodeRunEstimate? nodeRunEstimate = null;
            NodePermissionAction nodePermissionAction = nodeJobTarget == NodeJobTarget.OwnNodes ? NodePermissionAction.RunOnOwnMachines : NodePermissionAction.RunOnSharedMachines;

            if (!repeated)
            {
                NodePackage? nodePackage = await nodePostgreSQLConverter.NodePackageAsync(packageId, nodeUser.UserId, cancellationToken: cancellationToken);
                if (nodePackage is null)
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such script.");
                }

                PackageManifest? packageManifest = nodePackage.Manifest;

                // A run of a saved setup starts only as the setup is, or when the user saw what differs (25 §6). Asked first, so what differs is said rather than the first refusal it causes.
                if (setupId is Guid setupId_Run)
                {
                    (NodeRunSetupResult? nodeRunSetupResult, IActionResult? refusal) = await nodePostgreSQLConverter.NodeRunSetupOfRunAsync(
                        nodeUser,
                        setupId_Run,
                        packageManifest?.Name,
                        packageManifest?.Trust ?? PackageTrust.Undefined,
                        null,
                        nodeServiceState,
                        nodeAdminConfiguration,
                        nodeServerStepQueue.NodeServerSteps.Select(x => x.PackageManifest),
                        userDirectory,
                        cancellationToken);

                    refusal ??= nodeRunSetupResult.NodeRunSetupRefusal(packageManifest?.Version, inputJson, nodeJobTarget, nodeId, isSetupConfirmed);
                    if (refusal is not null)
                    {
                        return refusal;
                    }
                }

                if (nodePackage.DisabledAt is not null)
                {
                    Guid? packageId_Latest = await nodePostgreSQLConverter.NodePackageLatestIdAsync(packageManifest?.Name, nodeUser.UserId, cancellationToken: cancellationToken);
                    return new ContentResult()
                    {
                        Content = Core.Convert.ToSystem_String(new NodePackageDisabledResult(DiGi.Node.Constants.NodeErrorCode.PackageDisabled, "This version of the script is disabled.", packageId_Latest))!,
                        ContentType = "application/json",
                        StatusCode = StatusCodes.Status409Conflict,
                    };
                }

                List<string> parameterErrors = DiGi.Node.Query.ParameterErrors(inputJson, packageManifest?.ParametersJson);
                if (parameterErrors.Count != 0)
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, string.Join(" ", parameterErrors));
                }

                List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(null, cancellationToken: cancellationToken);
                List<NodeUserMachineResult>? nodeUserMachineResults = await nodePostgreSQLConverter.NodeUserMachineResultsAsync(nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
                if (nodeSettingResults is null || nodeUserMachineResults is null)
                {
                    return Unavailable();
                }

                packageManifest_Run = packageManifest;

                // Files the user picks are on the user's own machine: never a machine somebody else owns (07 §3). Asked before
                // the machines the account may use are picked out, as those already leave such a machine out.
                if (packageManifest?.Capabilities?.Contains(DiGi.Node.Constants.Capability.FilesReadUserPicked) == true
                    && nodeUserMachineResults.Any(x => x.Role != NodeAccessRole.Owner && (nodeJobTarget == NodeJobTarget.AnyAccessibleNode || x.Node.Id == nodeId)))
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "A script that reads picked files runs on your own machines only.");
                }

                (List<NodeUserMachineResult> nodeUserMachineResults_Possible, NodeErrorContentResult? nodeErrorContentResult_Machine) = PossibleMachines(nodeUserMachineResults, packageManifest, nodeJobTarget, nodeId);
                if (nodeErrorContentResult_Machine is not null)
                {
                    return nodeErrorContentResult_Machine;
                }

                if (memoryLimitMiB > packageManifest?.Limits?.MemoryMiB && !nodeUserMachineResults_Possible.Exists(x => x.Node.Budget?.MemoryMiB >= memoryLimitMiB))
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"No machine the job may go to gives a job {memoryLimitMiB} MiB. Raise the memory budget of one of them in DiGi Node.");
                }

                if (memoryLimitMiB > packageManifest?.Limits?.MemoryMiB)
                {
                    nodeUserMachineResults_Possible = [.. nodeUserMachineResults_Possible.Where(x => x.Node.Budget?.MemoryMiB >= memoryLimitMiB)];
                }

                if (nodeJobTarget == NodeJobTarget.Node && nodeUserMachineResults_Possible.TrueForAll(x => x.Role == NodeAccessRole.Owner))
                {
                    nodePermissionAction = NodePermissionAction.RunOnOwnMachines;
                }

                nodeIds = [.. nodeUserMachineResults_Possible.Select(x => x.Node.Id)];

                // What the run is expected to need, stored with it so the details can say "estimated, took" (25 §3.2). Without three finished jobs there is nothing to store.
                List<NodeRunMeasure>? nodeRunMeasures = await nodePostgreSQLConverter.NodeRunMeasuresAsync(nodeUser.UserId, packageManifest?.Name, packageManifest?.Version, cancellationToken: cancellationToken);
                if (nodeRunMeasures?.Count >= DiGi.Node.Constants.Estimate.MeasureCountMin)
                {
                    DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
                    List<NodeRunMachine> nodeRunMachines = nodeUserMachineResults_Possible.NodeRunMachines(packageManifest, nodeJobTarget, nodeId, nodeServiceState.NodeStatusOptions(nodeSettingResults, dateTimeOffset), nodeHeartbeatSignal, dateTimeOffset);
                    nodeRunEstimate = DiGi.Node.Query.NodeRunEstimate([new NodeRunStep(1, 1, null, nodeRunMeasures, nodeRunMachines)]);
                }

                // A head start exists only where the server chooses the machine (D57).
                if (nodeJobTarget != NodeJobTarget.Node)
                {
                    DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
                    preferredNodeIds = nodeUserMachineResults_Possible.PreferredNodeIds(packageManifest, nodeJobTarget, nodeServiceState.NodeStatusOptions(nodeSettingResults, dateTimeOffset), nodeHeartbeatSignal, dateTimeOffset);
                }
            }

            NodeJob nodeJob = new(Guid.NewGuid(), nodeUser.UserId, nodeUser.Email, packageId, null, nodeJobTarget, nodeId, requestId, null, null, inputJson, memoryLimitMiB, NodeJobStatus.Queued, NodeJobReason.Undefined, null, null, null, 0, null, 0, null, null, null, null, null, null, null, null, false, estimate: nodeRunEstimate);

            NodeAiRun? nodeAiRun = nodeJobCreator == DiGi.Node.Enums.NodeJobCreator.User
                ? null
                : new NodeAiRun(nodeJobCreator, accessTokenIdentity?.Id, accessTokenIdentity?.Name, reason, nodePermissionAction, packageManifest_Run is null ? null : [packageManifest_Run], nodeIds);

            NodeJobInsertResult nodeJobInsertResult = await nodePostgreSQLConverter.InsertNodeJobAsync(nodeJob, nodeJobCreator, preferredNodeIds, null, resumeFromJobId, nodeServiceState.NodeConfiguration.MinimumWindowsBuild, nodeAiRun, cancellationToken: cancellationToken);
            switch (nodeJobInsertResult.Outcome)
            {
                case NodeInsertOutcome.Inserted:
                case NodeInsertOutcome.Repeated:
                    break;

                case NodeInsertOutcome.AiPaused:
                    return Create.NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.AiPaused, "All AI models are paused for this account.");

                case NodeInsertOutcome.AiDenied:
                    return Create.NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.AiDenied, "The AI permissions of the account deny this.");

                case NodeInsertOutcome.Conflict:
                    return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "requestId was already used for a different job.");

                case NodeInsertOutcome.NotFound:
                    return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such script or machine.");

                case NodeInsertOutcome.Invalid:
                    return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The job is not valid.");

                case NodeInsertOutcome.LimitReached:
                    return Create.NodeErrorContentResult(StatusCodes.Status429TooManyRequests, DiGi.Node.Constants.NodeErrorCode.RateLimited, "Too many jobs are waiting, running or were created in the last hour.", Constants.Default.RetryAfterSeconds);

                default:
                    return Unavailable();
            }

            // The run of a saved setup is what its next one is compared with; only the user's own run counts, so a model changes nothing of the next click.
            if (setupId is Guid setupId_Stored && nodeJobCreator == DiGi.Node.Enums.NodeJobCreator.User && nodeJobInsertResult.Outcome == NodeInsertOutcome.Inserted
                && userDirectory is not null && packageManifest_Run?.Version is string version)
            {
                await nodePostgreSQLConverter.SetNodeRunSetupRunAsync(setupId_Stored, nodeUser.UserId, nodeJobInsertResult.JobId ?? nodeJob.Id, null, version, await userDirectory.IsSharedDataWriterAsync(nodeUser.UserId, cancellationToken: cancellationToken), cancellationToken: cancellationToken);
            }

            NodeJob? nodeJob_Stored = await nodePostgreSQLConverter.NodeJobAsync(nodeJobInsertResult.JobId ?? nodeJob.Id, nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
            if (nodeJob_Stored is null)
            {
                return Unavailable();
            }

            if (nodeJobInsertResult.Outcome == NodeInsertOutcome.Inserted && nodeJob_Stored.Status != NodeJobStatus.AwaitingApproval)
            {
                Wake(nodeIds, nodeJobInsertResult.PreferredNodeId);
            }

            // A request that waits for the user's answer is accepted and not yet a job a machine can take (19 §5).
            return new ContentResult()
            {
                Content = Core.Convert.ToSystem_String(nodeJob_Stored)!,
                ContentType = "application/json",
                StatusCode = nodeJob_Stored.Status == NodeJobStatus.AwaitingApproval ? StatusCodes.Status202Accepted : StatusCodes.Status200OK,
            };
        }

        /// <summary>
        /// Picks the machines a job of the target may go to, or says why the named machine cannot run it.
        /// </summary>
        private static (List<NodeUserMachineResult> NodeUserMachineResults, NodeErrorContentResult? NodeErrorContentResult) PossibleMachines(List<NodeUserMachineResult> nodeUserMachineResults, PackageManifest? packageManifest, NodeJobTarget nodeJobTarget, Guid? nodeId)
        {
            if (nodeJobTarget != NodeJobTarget.Node)
            {
                return ([.. nodeUserMachineResults.Where(x => (nodeJobTarget != NodeJobTarget.OwnNodes || x.Role == NodeAccessRole.Owner) && x.IsNodePackageAllowed(packageManifest))], null);
            }

            NodeUserMachineResult? nodeUserMachineResult = nodeUserMachineResults.Find(x => x.Node.Id == nodeId);
            if (nodeUserMachineResult is null)
            {
                return ([], Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such machine."));
            }

            NodeFitResult nodeFitResult = nodeUserMachineResult.NodeFitResult(packageManifest);
            if (nodeFitResult.NodeFit == NodeFit.DoesNotFit)
            {
                return ([], Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"The script does not fit this machine: {string.Join(" ", nodeFitResult.NodeFitItems?.Select(x => x.Message) ?? [])}"));
            }

            if (!nodeUserMachineResult.IsNodePackageAllowed(packageManifest))
            {
                return ([], Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "You may not run this script on this machine."));
            }

            return ([nodeUserMachineResult], null);
        }

        private Task<NodeRunCaller> CallerAsync(CancellationToken cancellationToken)
        {
            return Query.NodeRunCallerAsync(userDirectory, securityKeyManager, tokenRevocationStore, sessionValidityStore, accessTokenValidator, Request.Headers, cancellationToken);
        }

        /// <summary>
        /// Wakes the machine with the head start at once and the others when it ends; without one, all at once.
        /// </summary>
        private void Wake(List<Guid> nodeIds, Guid? preferredNodeId)
        {
            if (preferredNodeId is not Guid nodeId_Preferred)
            {
                foreach (Guid nodeId in nodeIds)
                {
                    nodeHeartbeatSignal.Wake(nodeId);
                }

                return;
            }

            nodeHeartbeatSignal.Wake(nodeId_Preferred);

            // Not awaited and not tied to the request, which is answered before the head start ends.
            _ = nodeHeartbeatSignal.WakeAfterAsync([.. nodeIds.Where(x => x != nodeId_Preferred)], DiGi.Node.Constants.Duration.HeadStart, timeProvider, CancellationToken.None);
        }

        /// <summary>
        /// Says who asks for a job from the request's subject header (19 §7); null for a value the service does not know.
        /// </summary>
        private NodeJobCreator? RequestNodeJobCreator()
        {
            string? subject = Request.Headers[DiGi.Node.Constants.HeaderName.Subject];
            if (string.IsNullOrEmpty(subject))
            {
                return DiGi.Node.Enums.NodeJobCreator.User;
            }

            return string.Equals(subject, DiGi.Node.Constants.HeaderName.SubjectAssistant, StringComparison.Ordinal) ? DiGi.Node.Enums.NodeJobCreator.Assistant : null;
        }

        /// <summary>
        /// Resolves the caller of a read from a session or a token of the scope <c>node.read</c>, failing closed (04 §6.1).
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer, holding no account when there is no such credential; null when the account or the validity of its session cannot be read, or there is no user extension to ask.</returns>
        private async Task<NodeUserResult?> ReaderAsync(CancellationToken cancellationToken)
        {
            if (userDirectory is null)
            {
                return null;
            }

            (string? email, _, bool isUnavailable) = await Query.UserEmailAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, accessTokenValidator, Request.Headers.Authorization, DiGi.WebAPI.Constants.AccessTokenScope.NodeRead, cancellationToken);
            if (isUnavailable)
            {
                return null;
            }

            if (email is null)
            {
                return new NodeUserResult((NodeUser?)null);
            }

            return await userDirectory.TryGetUserAsync(email, cancellationToken: cancellationToken);
        }

        /// <summary>
        /// Resolves the caller of a write from the user session alone, failing closed (04 §6).
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer, holding no account when there is no session for an existing account; null when the account or the validity of its session cannot be read, or there is no user extension to ask.</returns>
        private async Task<NodeUserResult?> UserAsync(CancellationToken cancellationToken)
        {
            if (userDirectory is null)
            {
                return null;
            }

            (string? email, bool isUnavailable) = await Query.SessionUserEmailAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, Request.Headers.Authorization, cancellationToken);
            if (isUnavailable)
            {
                return null;
            }

            if (email is null)
            {
                return new NodeUserResult((NodeUser?)null);
            }

            return await userDirectory.TryGetUserAsync(email, cancellationToken: cancellationToken);
        }
    }
}
