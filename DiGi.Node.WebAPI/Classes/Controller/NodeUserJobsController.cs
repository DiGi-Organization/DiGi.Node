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
            NodeUserResult? nodeUserResult = await UserAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Unavailable();
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to run a script.");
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

            return await InsertAsync(nodeUser, nodeJobCreator.Value, nodeJobCreateRequest.PackageId, nodeJobTarget, nodeJobCreateRequest.NodeId, nodeJobCreateRequest.InputJson, nodeJobCreateRequest.RequestId, null, cancellationToken);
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

            return Content(Core.Convert.ToSystem_String(new NodeJobDetailsResult(nodeJob, logLines))!, "application/json");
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
            NodeUserResult? nodeUserResult = await UserAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Unavailable();
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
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
        /// Runs an expired, failed or cancelled job again with the same input, continuing from its checkpoint (04 §6).
        /// <para>When its version of the script is disabled, the answer is 409 with the newest one; sending that as <c>packageId</c> starts it from the beginning (D102).</para>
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

            return await InsertAsync(nodeUser, nodeJobCreator.Value, packageId, nodeJob.Target, nodeJob.NodeId, nodeJob.InputJson, nodeJobRerunRequest.RequestId, nodeJob.Id, cancellationToken);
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
        private async Task<IActionResult> InsertAsync(
            NodeUser nodeUser,
            NodeJobCreator nodeJobCreator,
            Guid packageId,
            NodeJobTarget nodeJobTarget,
            Guid? nodeId,
            string? inputJson,
            Guid? requestId,
            Guid? resumeFromJobId,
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

            if (!repeated)
            {
                NodePackage? nodePackage = await nodePostgreSQLConverter.NodePackageAsync(packageId, nodeUser.UserId, cancellationToken: cancellationToken);
                if (nodePackage is null)
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such script.");
                }

                PackageManifest? packageManifest = nodePackage.Manifest;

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

                // Files the user picks are on the user's own machine: never a machine somebody else owns (07 §3). Asked before
                // the machines the account may use are picked out, as those already leave such a machine out.
                if (packageManifest?.Capabilities?.Contains(DiGi.Node.Constants.Capability.FilesReadUserPicked) == true
                    && nodeUserMachineResults.Any(x => x.Role != NodeAccessRole.Owner && (nodeJobTarget == NodeJobTarget.AnyAccessibleNode || x.Node.Id == nodeId)))
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "A script that reads picked files runs on your own machines only.");
                }

                List<NodeUserMachineResult> nodeUserMachineResults_Possible;
                if (nodeJobTarget == NodeJobTarget.Node)
                {
                    NodeUserMachineResult? nodeUserMachineResult = nodeUserMachineResults.Find(x => x.Node.Id == nodeId);
                    if (nodeUserMachineResult is null)
                    {
                        return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such machine.");
                    }

                    NodeFitResult nodeFitResult = nodeUserMachineResult.NodeFitResult(packageManifest);
                    if (nodeFitResult.NodeFit == NodeFit.DoesNotFit)
                    {
                        return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"The script does not fit this machine: {string.Join(" ", nodeFitResult.NodeFitItems?.Select(x => x.Message) ?? [])}");
                    }

                    if (!nodeUserMachineResult.IsNodePackageAllowed(packageManifest))
                    {
                        return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "You may not run this script on this machine.");
                    }

                    nodeUserMachineResults_Possible = [nodeUserMachineResult];
                }
                else
                {
                    nodeUserMachineResults_Possible = [.. nodeUserMachineResults.Where(x => (nodeJobTarget != NodeJobTarget.OwnNodes || x.Role == NodeAccessRole.Owner) && x.IsNodePackageAllowed(packageManifest))];
                }

                nodeIds = [.. nodeUserMachineResults_Possible.Select(x => x.Node.Id)];

                // A head start exists only where the server chooses the machine (D57).
                if (nodeJobTarget != NodeJobTarget.Node)
                {
                    DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
                    preferredNodeIds = nodeUserMachineResults_Possible.PreferredNodeIds(packageManifest, nodeJobTarget, nodeServiceState.NodeStatusOptions(nodeSettingResults, dateTimeOffset), nodeHeartbeatSignal, dateTimeOffset);
                }
            }

            NodeJob nodeJob = new(Guid.NewGuid(), nodeUser.UserId, nodeUser.Email, packageId, null, nodeJobTarget, nodeId, requestId, null, null, inputJson, null, NodeJobStatus.Queued, NodeJobReason.Undefined, null, null, null, 0, null, 0, null, null, null, null, null, null, null, null, false);

            NodeJobInsertResult nodeJobInsertResult = await nodePostgreSQLConverter.InsertNodeJobAsync(nodeJob, nodeJobCreator, preferredNodeIds, null, resumeFromJobId, nodeServiceState.NodeConfiguration.MinimumWindowsBuild, cancellationToken: cancellationToken);
            switch (nodeJobInsertResult.Outcome)
            {
                case NodeInsertOutcome.Inserted:
                case NodeInsertOutcome.Repeated:
                    break;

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

            if (nodeJobInsertResult.Outcome == NodeInsertOutcome.Inserted)
            {
                Wake(nodeIds, nodeJobInsertResult.PreferredNodeId);
            }

            NodeJob? nodeJob_Stored = await nodePostgreSQLConverter.NodeJobAsync(nodeJobInsertResult.JobId ?? nodeJob.Id, nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
            if (nodeJob_Stored is null)
            {
                return Unavailable();
            }

            return Content(Core.Convert.ToSystem_String(nodeJob_Stored)!, "application/json");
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
