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
    /// The workflow routes of a signed-in account (<c>node/user/workflows</c>, 18 §10): see what can be started, start a workflow, list and read the runs, and cancel one.
    /// <para>The reads accept a session or a personal access token of the scope <c>node.read</c>. Starting and cancelling accept a session only.</para>
    /// <para>Every workflow is its creator's: another account's is answered 404, as one that does not exist.</para>
    /// </summary>
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [NodeDatabaseExceptionFilter]
    [Route("node/user/workflows")]
    public class NodeUserWorkflowsController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodeServiceState nodeServiceState;

        private readonly TimeProvider timeProvider;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeAdminConfiguration nodeAdminConfiguration;

        private readonly NodeArtifactDisk nodeArtifactDisk;

        private readonly NodeHeartbeatSignal nodeHeartbeatSignal;

        private readonly NodeWorkflowSignal nodeWorkflowSignal;

        private readonly NodeServerStepQueue nodeServerStepQueue;

        private readonly IUserDirectory? userDirectory;

        private readonly DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager;

        private readonly DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore;

        private readonly DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore;

        private readonly DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserWorkflowsController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeAdminConfiguration">The release keys the definitions are signed with.</param>
        /// <param name="nodeArtifactDisk">The measure of the disk the artifacts lie on.</param>
        /// <param name="nodeHeartbeatSignal">The held heartbeats, woken when a job is cancelled.</param>
        /// <param name="nodeWorkflowSignal">The signal that starts the work on a new workflow.</param>
        /// <param name="nodeServerStepQueue">The steps the server itself runs.</param>
        /// <param name="timeProvider">The clock of the service.</param>
        /// <param name="userDirectory">The accounts of the platform; null on a host without the user extension.</param>
        /// <param name="securityKeyManager">The keys the user sessions are signed with; null on a host without the user extension.</param>
        /// <param name="tokenRevocationStore">The revoked user sessions; null on a host without the user extension.</param>
        /// <param name="sessionValidityStore">The time from which the sessions of an account are valid; null on a host without the user extension.</param>
        /// <param name="accessTokenValidator">The personal access tokens; null on a host without the user extension.</param>
        public NodeUserWorkflowsController(
            NodeServiceState nodeServiceState,
            NodePostgreSQLConverter nodePostgreSQLConverter,
            NodeAdminConfiguration nodeAdminConfiguration,
            NodeArtifactDisk nodeArtifactDisk,
            NodeHeartbeatSignal nodeHeartbeatSignal,
            NodeWorkflowSignal nodeWorkflowSignal,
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
            this.nodeAdminConfiguration = nodeAdminConfiguration;
            this.nodeArtifactDisk = nodeArtifactDisk;
            this.nodeHeartbeatSignal = nodeHeartbeatSignal;
            this.nodeWorkflowSignal = nodeWorkflowSignal;
            this.nodeServerStepQueue = nodeServerStepQueue;
            this.timeProvider = timeProvider;
            this.userDirectory = userDirectory;
            this.securityKeyManager = securityKeyManager;
            this.tokenRevocationStore = tokenRevocationStore;
            this.sessionValidityStore = sessionValidityStore;
            this.accessTokenValidator = accessTokenValidator;
        }

        /// <summary>
        /// Lists the workflows that can be started now, with the schema of their parameters.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeWorkflowDefinitionsResult"/>; 401 without a session or a <c>node.read</c> token; 503 when the service is off or the database does not answer.</returns>
        [HttpGet("definitions", Name = $"{nameof(NodeUserWorkflowsController)}_{nameof(GetDefinitionsAsync)}")]
        [NodeModelRead]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetDefinitionsAsync(CancellationToken cancellationToken = default)
        {
            NodeUserResult? nodeUserResult = await ReaderAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Unavailable();
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to see the workflows.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            List<(NodeWorkflow NodeWorkflow, string Sha256, Dictionary<string, NodePackage> NodePackages)>? definitions = await nodePostgreSQLConverter.NodeWorkflowDefinitionsAsync(nodeServiceState, nodeAdminConfiguration, nodeServerStepQueue.NodeServerSteps.Select(x => x.PackageManifest), cancellationToken);
            if (definitions is null)
            {
                return Unavailable();
            }

            List<string> trialWorkflows = [.. definitions.Where(x => x.NodeWorkflow.IsNodeWorkflowTrialable(nodeServerStepQueue.NodeServerSteps)).Select(x => $"{x.NodeWorkflow.Name}@{x.NodeWorkflow.Version}")];
            int? trialElementCount = null;
            if (trialWorkflows.Count != 0)
            {
                List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(nodeUser.UserId, cancellationToken: cancellationToken);
                if (nodeSettingResults is null)
                {
                    return Unavailable();
                }

                trialElementCount = (int)nodeSettingResults.First(x => x.Key == "trial.elements").Value;
            }

            return Content(Core.Convert.ToSystem_String(new NodeWorkflowDefinitionsResult(definitions.Select(x => x.NodeWorkflow), trialWorkflows, trialElementCount))!, "application/json");
        }

        /// <summary>
        /// Starts a workflow (18 §5.6). Everything that can be known now is checked now: the parameters, the artifacts, the size, the machine and the storage. Its first jobs follow within moments.
        /// <para>With <c>trial</c> only a few elements of the first mapped step run, and nothing is written to shared data (25 §3.3); 400 for a workflow without such a step. What the run is expected to need is estimated and stored with it (25 §3.2).</para>
        /// <para>A repeated <c>requestId</c> answers the workflow it already started. A request with the header <c>X-DiGi-Subject: Assistant</c> is recorded as made by the assistant (19 §7).</para>
        /// </summary>
        /// <param name="jsonObject">A <see cref="NodeWorkflowCreateRequest"/>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeWorkflowStateResult"/>; 400 for a request or parameters that do not fit; 401 without a session; 404 for a workflow, artifact or machine the caller cannot use; 409 for a reused <c>requestId</c>, too many elements or a full account; 429 when the account runs too much; 503 when the service is off, the disk is full or the database does not answer.</returns>
        [HttpPost("", Name = $"{nameof(NodeUserWorkflowsController)}_{nameof(PostAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit((6 * DiGi.Node.Constants.Limit.InputJsonBytes) + 4096)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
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
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to start a workflow.");
            }

            if (!Request.HasJsonContentType())
            {
                return Invalid("The body must be JSON.");
            }

            NodeJobCreator? nodeJobCreator = nodeRunCaller.CreatedBy;
            if (nodeJobCreator is null)
            {
                return Invalid($"The header {DiGi.Node.Constants.HeaderName.Subject} holds an unknown value.");
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeWorkflowCreateRequest), nameof(NodeWorkflowCreateRequest.ParametersJson));
            if (jsonObject_Request is null)
            {
                return Invalid("The body does not match the request.");
            }

            NodeWorkflowCreateRequest nodeWorkflowCreateRequest = new(jsonObject_Request);
            NodeJobTarget nodeJobTarget = nodeWorkflowCreateRequest.Target;
            if (string.IsNullOrWhiteSpace(nodeWorkflowCreateRequest.Name) || string.IsNullOrWhiteSpace(nodeWorkflowCreateRequest.Version) || nodeWorkflowCreateRequest.RequestId == Guid.Empty)
            {
                return Invalid("name, version and requestId are required.");
            }

            if (nodeJobTarget == NodeJobTarget.Undefined || !Enum.IsDefined(nodeJobTarget) || (nodeJobTarget == NodeJobTarget.Node) != (nodeWorkflowCreateRequest.NodeId is not null))
            {
                return Invalid("target must name a machine selection, and nodeId goes with the target Node only.");
            }

            string parametersJson = string.IsNullOrWhiteSpace(nodeWorkflowCreateRequest.ParametersJson) ? "{}" : nodeWorkflowCreateRequest.ParametersJson;
            if (System.Text.Encoding.UTF8.GetByteCount(parametersJson) > DiGi.Node.Constants.Limit.InputJsonBytes || !parametersJson.IsPostgreSQLJson())
            {
                return Invalid("The parameters are not valid JSON or too large.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            // First of all, so a click lost on a slow link gets its answer whatever changed since.
            if (await nodePostgreSQLConverter.NodeWorkflowIdByRequestIdAsync(nodeUser.UserId, nodeWorkflowCreateRequest.RequestId, nodeWorkflowCreateRequest.Name, nodeWorkflowCreateRequest.Version, parametersJson, nodeJobTarget, nodeWorkflowCreateRequest.NodeId, nodeWorkflowCreateRequest.Trial, cancellationToken: cancellationToken) is NodeWorkflowInsertResult nodeWorkflowInsertResult_Repeated)
            {
                return await InsertedAsync(nodeWorkflowInsertResult_Repeated, nodeUser.UserId, cancellationToken);
            }

            List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(nodeUser.UserId, cancellationToken: cancellationToken);
            if (nodeSettingResults is null)
            {
                return Unavailable();
            }

            NodeStorageState nodeStorageState = await nodePostgreSQLConverter.MeasureNodeStorageAsync(nodeServiceState, nodeArtifactDisk, nodeSettingResults, cancellationToken);
            if (nodeStorageState != NodeStorageState.Available)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, nodeStorageState == NodeStorageState.Undefined ? DiGi.Node.Constants.NodeErrorCode.ArtifactsUnavailable : DiGi.Node.Constants.NodeErrorCode.StorageFull, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            List<(NodeWorkflow NodeWorkflow, string Sha256, Dictionary<string, NodePackage> NodePackages)>? definitions = await nodePostgreSQLConverter.NodeWorkflowDefinitionsAsync(nodeServiceState, nodeAdminConfiguration, nodeServerStepQueue.NodeServerSteps.Select(x => x.PackageManifest), cancellationToken);
            if (definitions is null)
            {
                return Unavailable();
            }

            (NodeWorkflow? nodeWorkflow, string definitionSha256, Dictionary<string, NodePackage> nodePackages) = definitions.Find(x => x.NodeWorkflow.Name == nodeWorkflowCreateRequest.Name && x.NodeWorkflow.Version == nodeWorkflowCreateRequest.Version);
            if (nodeWorkflow is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such workflow.");
            }

            // A run of a saved setup starts only as the setup is, or when the user saw what differs (25 §6). Asked first, so what differs is said rather than the first refusal it causes.
            if (nodeWorkflowCreateRequest.SetupId is Guid setupId)
            {
                (NodeRunSetupResult? nodeRunSetupResult, IActionResult? refusal) = await nodePostgreSQLConverter.NodeRunSetupOfRunAsync(
                    nodeUser,
                    setupId,
                    null,
                    PackageTrust.System,
                    nodeWorkflow.Name,
                    nodeServiceState,
                    nodeAdminConfiguration,
                    nodeServerStepQueue.NodeServerSteps.Select(x => x.PackageManifest),
                    userDirectory,
                    cancellationToken);

                refusal ??= nodeRunSetupResult.NodeRunSetupRefusal(nodeWorkflow.Version, parametersJson, nodeJobTarget, nodeWorkflowCreateRequest.NodeId, nodeWorkflowCreateRequest.SetupConfirmed && nodeJobCreator.Value == DiGi.Node.Enums.NodeJobCreator.User);
                if (refusal is not null)
                {
                    return refusal;
                }
            }

            List<string> errors = DiGi.Node.Query.ParameterErrors(parametersJson, nodeWorkflow.ParametersJson);
            if (errors.Count != 0)
            {
                return Invalid(string.Join(" ", errors));
            }

            List<string> sha256s = nodeWorkflow.NodeWorkflowInputArtifactIds(parametersJson);
            Dictionary<string, NodeArtifactItem>? nodeArtifactItems = await nodePostgreSQLConverter.NodeArtifactItemsAsync(nodeUser.UserId, sha256s, cancellationToken: cancellationToken);
            if (nodeArtifactItems is null)
            {
                return Unavailable();
            }

            if (nodeArtifactItems.Count != sha256s.Count)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such artifact.");
            }

            Dictionary<string, PackageManifest> packageManifests = nodePackages.ToDictionary(x => x.Key, x => x.Value.Manifest!, StringComparer.Ordinal);
            errors = nodeWorkflow.NodeWorkflowInputErrors(packageManifests, parametersJson, nodeArtifactItems);
            if (errors.Count != 0)
            {
                return Invalid(string.Join(" ", errors));
            }

            // A trial takes a few elements of the first mapped step, which only a source that can pick them gives (25 §3.3).
            bool isTrial = nodeWorkflowCreateRequest.Trial;
            if (isTrial && !nodeWorkflow.IsNodeWorkflowTrialable(nodeServerStepQueue.NodeServerSteps))
            {
                return Invalid("This workflow has no trial: it has no mapped step over a source that can give a few elements.");
            }

            // What is known now need not wait for the step to be refused.
            long maxJobCount = nodeSettingResults.First(x => x.Key == "workflows.maxJobsPerStep").Value;
            if (nodeWorkflow.Steps!.Find(x => x.NodeWorkflowJobCount(x.NodeWorkflowElementCount(parametersJson, nodeArtifactItems) ?? 0) > maxJobCount) is NodeWorkflowStep nodeWorkflowStep_Large)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.FanOutLimitExceeded, $"The step '{nodeWorkflowStep_Large.Id}' would make {nodeWorkflowStep_Large.NodeWorkflowJobCount(nodeWorkflowStep_Large.NodeWorkflowElementCount(parametersJson, nodeArtifactItems) ?? 0)} jobs, and {maxJobCount} are allowed. Start it with fewer elements.");
            }

            if (nodeWorkflowCreateRequest.NodeId is Guid nodeId)
            {
                List<NodeUserMachineResult>? nodeUserMachineResults = await nodePostgreSQLConverter.NodeUserMachineResultsAsync(nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
                if (nodeUserMachineResults is null)
                {
                    return Unavailable();
                }

                if (nodeUserMachineResults.Find(x => x.Node.Id == nodeId) is not NodeUserMachineResult nodeUserMachineResult)
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such machine.");
                }

                // The steps of the server run on no machine.
                foreach (PackageManifest packageManifest in packageManifests.Values.Where(x => !DiGi.Node.Query.IsServerStepName(x.Name)))
                {
                    NodeFitResult nodeFitResult = nodeUserMachineResult.NodeFitResult(packageManifest);
                    if (nodeFitResult.NodeFit == NodeFit.DoesNotFit)
                    {
                        return Invalid($"The workflow does not fit this machine: {string.Join(" ", nodeFitResult.NodeFitItems?.Select(x => x.Message) ?? [])}");
                    }

                    if (!nodeUserMachineResult.IsNodePackageAllowed(packageManifest))
                    {
                        return Invalid("You may not run this workflow on this machine.");
                    }
                }
            }

            // Stored with the run, so its details can say what was expected. A trial has none: it is how the first one comes about.
            NodeRunEstimate? nodeRunEstimate = null;
            if (!isTrial)
            {
                List<NodeUserMachineResult>? nodeUserMachineResults_Estimate = await nodePostgreSQLConverter.NodeUserMachineResultsAsync(nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
                if (nodeUserMachineResults_Estimate is not null)
                {
                    DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
                    NodeStatusOptions nodeStatusOptions = nodeServiceState.NodeStatusOptions(nodeSettingResults, dateTimeOffset);
                    nodeRunEstimate = await Query.NodeRunEstimateOrNullAsync(x => nodePostgreSQLConverter.NodeRunEstimateAsync(
                        nodeUser.UserId,
                        nodeWorkflow,
                        packageManifests,
                        parametersJson,
                        nodeArtifactItems,
                        nodeServerStepQueue.NodeServerSteps,
                        y => nodeUserMachineResults_Estimate.NodeRunMachines(y, nodeJobTarget, nodeWorkflowCreateRequest.NodeId, nodeStatusOptions, nodeHeartbeatSignal, dateTimeOffset),
                        nodeJobCreator.Value != DiGi.Node.Enums.NodeJobCreator.User,
                        x), cancellationToken);
                }
            }

            NodeWorkflowRun nodeWorkflowRun = new(
                Guid.NewGuid(),
                nodeUser,
                nodeWorkflowCreateRequest.RequestId,
                nodeWorkflow,
                definitionSha256,
                parametersJson,
                nodeJobTarget,
                nodeWorkflowCreateRequest.NodeId,
                nodeJobCreator.Value,
                nodePackages.ToDictionary(x => x.Key, x => x.Value.Sha256!, StringComparer.Ordinal),
                isTrial,
                nodeRunEstimate);

            NodeAiRun? nodeAiRun = null;
            if (nodeJobCreator.Value != DiGi.Node.Enums.NodeJobCreator.User)
            {
                List<NodeUserMachineResult>? nodeUserMachineResults_Run = await nodePostgreSQLConverter.NodeUserMachineResultsAsync(nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
                if (nodeUserMachineResults_Run is null || userDirectory is null)
                {
                    return Unavailable();
                }

                // The steps of the server run on no machine; the storing one writes shared data for an account that may.
                List<PackageManifest> packageManifests_Machine = [.. packageManifests.Values.Where(x => !DiGi.Node.Query.IsServerStepName(x.Name))];
                bool isSharedData = !isTrial && packageManifests.Values.Any(x => x.Name == DiGi.Node.Constants.ServerStep.GISStoreSolarRadiation)
                    && await userDirectory.IsSharedDataWriterAsync(nodeUser.UserId, cancellationToken: cancellationToken);

                nodeAiRun = NodeAiRunOf(nodeJobCreator.Value, nodeRunCaller.AccessTokenIdentity, nodeWorkflowCreateRequest.Reason, nodeJobTarget, nodeWorkflowCreateRequest.NodeId, packageManifests_Machine, nodeUserMachineResults_Run, isSharedData);
            }

            NodeWorkflowInsertResult nodeWorkflowInsertResult = await nodePostgreSQLConverter.InsertNodeWorkflowAsync(nodeWorkflowRun, nodeWorkflow.NodeWorkflowReservedBytes(packageManifests, parametersJson, nodeArtifactItems), nodeAiRun, cancellationToken: cancellationToken);

            // The run of a saved setup is what its next one is compared with. A trial is not that run, and only the user's own counts.
            if (nodeWorkflowCreateRequest.SetupId is Guid setupId_Stored && !isTrial && nodeJobCreator.Value == DiGi.Node.Enums.NodeJobCreator.User && userDirectory is not null
                && nodeWorkflowInsertResult.Outcome == NodeInsertOutcome.Inserted && nodeWorkflowInsertResult.WorkflowId is Guid workflowId && nodeWorkflow.Version is string version)
            {
                await nodePostgreSQLConverter.SetNodeRunSetupRunAsync(setupId_Stored, nodeUser.UserId, null, workflowId, version, await userDirectory.IsSharedDataWriterAsync(nodeUser.UserId, cancellationToken: cancellationToken), cancellationToken: cancellationToken);
            }

            return await InsertedAsync(nodeWorkflowInsertResult, nodeUser.UserId, cancellationToken);
        }

        /// <summary>
        /// Lists the caller's workflows, newest first.
        /// </summary>
        /// <param name="state">A <see cref="NodeWorkflowStatus"/> to list only the workflows in it, or nothing for all.</param>
        /// <param name="take">How many at most; 50 by default, never over 200.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeWorkflowsResult"/>; 400 for an unknown state; 401 without a session or a <c>node.read</c> token; 503 when the service is off or the database does not answer.</returns>
        [HttpGet("", Name = $"{nameof(NodeUserWorkflowsController)}_{nameof(GetAsync)}")]
        [NodeModelRead]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetAsync([FromQuery] int? state = null, [FromQuery] int? take = null, CancellationToken cancellationToken = default)
        {
            NodeUserResult? nodeUserResult = await ReaderAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Unavailable();
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to see your workflows.");
            }

            NodeWorkflowStatus? nodeWorkflowStatus = state is null ? null : (NodeWorkflowStatus)state.Value;
            if (nodeWorkflowStatus is NodeWorkflowStatus nodeWorkflowStatus_Requested && (nodeWorkflowStatus_Requested == NodeWorkflowStatus.Undefined || !Enum.IsDefined(nodeWorkflowStatus_Requested)))
            {
                return Invalid("state is not a workflow state.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            int count = Math.Clamp(take ?? DiGi.Node.Constants.Limit.DefaultTake, 1, DiGi.Node.Constants.Limit.MaxTake);
            if (await nodePostgreSQLConverter.NodeWorkflowResultsAsync(nodeUser.UserId, count, nodeWorkflowStatus, cancellationToken: cancellationToken) is not List<NodeWorkflowResult> nodeWorkflowResults)
            {
                return Unavailable();
            }

            return Content(Core.Convert.ToSystem_String(new NodeWorkflowsResult(nodeWorkflowResults))!, "application/json");
        }

        /// <summary>
        /// Reads one of the caller's workflows with its steps, the elements that failed and, once it ended, its result.
        /// </summary>
        /// <param name="id">The workflow.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeWorkflowDetailsResult"/>; 401 without a session or a <c>node.read</c> token; 404 for a workflow that is not the caller's; 503 when the service is off or the database does not answer.</returns>
        [HttpGet("{id:guid}", Name = $"{nameof(NodeUserWorkflowsController)}_{nameof(GetByIdAsync)}")]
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
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to see your workflows.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            NodeWorkflowDetailsResult? nodeWorkflowDetailsResult = await nodePostgreSQLConverter.NodeWorkflowDetailsResultAsync(id, nodeUser.UserId, cancellationToken: cancellationToken);

            return nodeWorkflowDetailsResult is null ? NotFoundWorkflow() : Content(Core.Convert.ToSystem_String(nodeWorkflowDetailsResult)!, "application/json");
        }

        /// <summary>
        /// Reads the map values of the tiles of one of the caller's workflows that finished since the last answer (25 §5.2). For a session only, not for a token.
        /// </summary>
        /// <param name="id">The workflow.</param>
        /// <param name="value">The column of the value to read; the first declared one when omitted.</param>
        /// <param name="after">The number of the last answer; 0 for the first one.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeMapResult"/>; 400 for a value the workflow does not have; 401 without a session; 404 for a workflow that is not the caller's; 503 when the service is off or the database does not answer.</returns>
        [HttpGet("{id:guid}/map", Name = $"{nameof(NodeUserWorkflowsController)}_{nameof(GetMapAsync)}")]
        [NodeModelRead]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetMapAsync(Guid id, [FromQuery] string? value = null, [FromQuery] long after = 0, CancellationToken cancellationToken = default)
        {
            NodeUserResult? nodeUserResult = await UserAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Unavailable();
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to see your results.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            NodeMapJobs? nodeMapJobs = await nodePostgreSQLConverter.NodeMapJobsAsync(id, nodeUser.UserId, after, DiGi.Node.Constants.Limit.MapTiles, cancellationToken: cancellationToken);
            if (nodeMapJobs is null)
            {
                return NotFoundWorkflow();
            }

            string? column = value ?? (nodeMapJobs.PackageMapValues.Count == 0 ? null : nodeMapJobs.PackageMapValues[0].Column);
            if (value is not null && !nodeMapJobs.PackageMapValues.Any(x => x.Column == value))
            {
                return Invalid("The workflow has no such map value.");
            }

            string? directory = Query.ArtifactsDirectory(nodeServiceState.Directory, nodeServiceState.NodeConfiguration.ArtifactsDirectory);
            List<NodeMapTile> nodeMapTiles = [];
            foreach (NodeMapJob nodeMapJob in nodeMapJobs.Jobs)
            {
                List<string> columns = (nodeMapJob.NodeJobMap.PackageMap.Values ?? []).Select(x => x.Column!).ToList();
                if (column is null || !columns.Contains(column))
                {
                    continue;
                }

                // A job that succeeded answers with its file, which was checked when it finished; any other with the buildings it was to solve.
                List<NodeMapRow>? nodeMapRows = null;
                if (directory is not null && nodeMapJob.Status == NodeJobStatus.Succeeded)
                {
                    if (nodeMapJob.NodeJobMap.Sha256 is string sha256)
                    {
                        (nodeMapRows, _) = await Query.NodeMapFileRowsAsync(directory, sha256, columns, column, null, cancellationToken);
                    }
                }
                else if (directory is not null && await Query.NodeMapInputKeysAsync(directory, nodeMapJob.NodeJobMap.Sha256s_Input, cancellationToken) is HashSet<(int CountyId, string Reference)> keys)
                {
                    nodeMapRows = keys.OrderBy(x => x.CountyId).ThenBy(x => x.Reference, StringComparer.Ordinal).Select(x => new NodeMapRow(x.CountyId, x.Reference, null)).ToList();
                }

                nodeMapTiles.Add(new NodeMapTile(nodeMapJob.JobId, nodeMapJob.Status, nodeMapRows));
            }

            NodeMapResult nodeMapResult = new(nodeMapJobs.PackageMapValues, column, nodeMapJobs.Check, nodeMapTiles, nodeMapJobs.After, nodeMapJobs.HasMore);

            return Content(Core.Convert.ToSystem_String(nodeMapResult)!, "application/json");
        }

        /// <summary>
        /// Cancels one of the caller's workflows: waiting jobs end at once, running ones are asked to stop, and no new ones are made (18 §5.5).
        /// </summary>
        /// <param name="id">The workflow.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeWorkflowStateResult"/>; 400 without a JSON content type; 401 without a session; 404 for a workflow that is not the caller's; 409 for one that has ended; 503 when the service is off or the database does not answer.</returns>
        [HttpPost("{id:guid}/cancel", Name = $"{nameof(NodeUserWorkflowsController)}_{nameof(CancelAsync)}")]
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
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to cancel a workflow.");
            }

            if (!Request.HasJsonContentType())
            {
                return Invalid("The body must be JSON.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            if (nodeRunCaller.CreatedBy is null)
            {
                return Invalid($"The header {DiGi.Node.Constants.HeaderName.Subject} holds an unknown value.");
            }

            if (nodeRunCaller.CreatedBy != DiGi.Node.Enums.NodeJobCreator.User && await Query.NodeAiCancelRefusalAsync(nodePostgreSQLConverter, nodeRunCaller, nodeUser, id, true, cancellationToken) is NodeErrorContentResult nodeErrorContentResult_Model)
            {
                return nodeErrorContentResult_Model;
            }

            (NodeTransitionOutcome nodeTransitionOutcome, NodeWorkflowAdvanceResult? nodeWorkflowAdvanceResult) = await nodePostgreSQLConverter.CancelNodeWorkflowAsync(id, nodeUser.UserId, cancellationToken: cancellationToken);
            switch (nodeTransitionOutcome)
            {
                case NodeTransitionOutcome.Done:
                case NodeTransitionOutcome.Repeated:
                    foreach (Guid nodeId in nodeWorkflowAdvanceResult?.NodeIds ?? [])
                    {
                        nodeHeartbeatSignal.Wake(nodeId);
                    }

                    return Content(Core.Convert.ToSystem_String(new NodeWorkflowStateResult(id, NodeWorkflowStatus.Canceled, nodeWorkflowAdvanceResult?.Reason ?? NodeJobReason.User))!, "application/json");

                case NodeTransitionOutcome.NotFound:
                    return NotFoundWorkflow();

                case NodeTransitionOutcome.Conflict:
                    return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "The workflow has already ended.");

                default:
                    return Unavailable();
            }
        }

        /// <summary>
        /// Deletes one of the caller's ended workflows with its jobs, logs, results and files (05 §5, D95). It cannot be undone. A file another run of the account uses, or that the user uploaded, stays, and so does data a step stored in a shared table.
        /// </summary>
        /// <param name="id">The workflow.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200; 400 without an id; 401 without the user's session; 403 for an AI model; 404 for a workflow that is not the caller's; 409 while it, or one of its jobs, has not ended; 503 when the service is off or the data cannot be written.</returns>
        [HttpDelete("", Name = $"{nameof(NodeUserWorkflowsController)}_{nameof(DeleteAsync)}")]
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
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to delete a workflow.");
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

            if (id is not Guid id_Workflow || id_Workflow == Guid.Empty)
            {
                return Invalid("id is required.");
            }

            NodeTransitionOutcome nodeTransitionOutcome = await nodePostgreSQLConverter.DeleteNodeWorkflowAsync(id_Workflow, nodeUser.UserId, cancellationToken: cancellationToken);
            return nodeTransitionOutcome switch
            {
                NodeTransitionOutcome.Done => Ok(),
                NodeTransitionOutcome.NotFound => NotFoundWorkflow(),
                NodeTransitionOutcome.Conflict => Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "The workflow has not ended yet, or a machine is still stopping one of its jobs."),
                _ => Unavailable(),
            };
        }

        private static NodeErrorContentResult Unavailable()
        {
            return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
        }

        private static NodeErrorContentResult Invalid(string message)
        {
            return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, message);
        }

        private static NodeErrorContentResult NotFoundWorkflow()
        {
            return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such workflow.");
        }

        /// <summary>
        /// The user's Run for a workflow of an AI model that waits (19 §5). Everything is checked again.
        /// </summary>
        /// <param name="id">The workflow.</param>
        /// <param name="jsonObject">The body, a <see cref="NodeApprovalRequest"/>: another machine, and whether to always allow.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeWorkflowStateResult"/>; 401 without a session; 403 <c>NotForModels</c>, <c>AiPaused</c>, <c>AiDenied</c> or <c>SessionNotFresh</c>; 404; 409 when it does not wait; 429 at a limit.</returns>
        [HttpPost("{id:guid}/approve", Name = $"{nameof(NodeUserWorkflowsController)}_{nameof(ApproveAsync)}")]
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
                return Invalid("The body must be JSON.");
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeApprovalRequest));
            if (jsonObject_Request is null)
            {
                return Invalid("The body does not match the request.");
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

            NodeWorkflowDetailsResult? nodeWorkflowDetailsResult = await nodePostgreSQLConverter.NodeWorkflowDetailsResultAsync(id, nodeUser.UserId, cancellationToken: cancellationToken);
            if (nodeWorkflowDetailsResult?.NodeWorkflow is not NodeWorkflowResult nodeWorkflowResult)
            {
                return NotFoundWorkflow();
            }

            List<PackageManifest>? packageManifests = await nodePostgreSQLConverter.NodeWorkflowPackageManifestsAsync(id, cancellationToken: cancellationToken);
            List<NodeUserMachineResult>? nodeUserMachineResults = await nodePostgreSQLConverter.NodeUserMachineResultsAsync(nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
            if (packageManifests is null || nodeUserMachineResults is null || userDirectory is null)
            {
                return Unavailable();
            }

            NodeJobTarget nodeJobTarget = nodeApprovalRequest.NodeId is null ? nodeWorkflowResult.Target : NodeJobTarget.Node;
            Guid? nodeId = nodeApprovalRequest.NodeId ?? nodeWorkflowResult.NodeId;
            if (nodeId is Guid nodeId_Named)
            {
                if (nodeUserMachineResults.Find(x => x.Node.Id == nodeId_Named) is not NodeUserMachineResult nodeUserMachineResult)
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such machine.");
                }

                if (packageManifests.Any(x => nodeUserMachineResult.NodeFitResult(x).NodeFit == NodeFit.DoesNotFit || !nodeUserMachineResult.IsNodePackageAllowed(x)))
                {
                    return Invalid("The workflow cannot run on this machine.");
                }
            }

            // As when it was started: only a run with a storing step changes shared data, and a trial never does. The steps name it: a step of the server has no stored script, so it is not among the manifests.
            bool isSharedData = !nodeWorkflowResult.IsTrial && nodeWorkflowDetailsResult.Steps?.Exists(x => x.PackageName == DiGi.Node.Constants.ServerStep.GISStoreSolarRadiation) == true
                && await userDirectory.IsSharedDataWriterAsync(nodeUser.UserId, cancellationToken: cancellationToken);
            NodeAiRun nodeAiRun = NodeAiRunOf(DiGi.Node.Enums.NodeJobCreator.Assistant, null, null, nodeJobTarget, nodeId, packageManifests, nodeUserMachineResults, false);

            NodeAiOutcome nodeAiOutcome = await nodePostgreSQLConverter.ApproveNodeWorkflowAsync(id, nodeUser, nodeJobTarget, nodeId, packageManifests, nodeAiRun.NodeIds, isSharedData, nodeApprovalRequest.Always, cancellationToken: cancellationToken);
            if (Create.NodeAiOutcomeContentResult(nodeAiOutcome) is NodeErrorContentResult nodeErrorContentResult_Outcome)
            {
                return nodeErrorContentResult_Outcome;
            }

            nodeWorkflowSignal.Signal(id);

            return (await nodePostgreSQLConverter.NodeWorkflowDetailsResultAsync(id, nodeUser.UserId, cancellationToken: cancellationToken))?.NodeWorkflow is NodeWorkflowResult nodeWorkflowResult_Stored
                ? Content(Core.Convert.ToSystem_String(new NodeWorkflowStateResult(id, nodeWorkflowResult_Stored.Status, nodeWorkflowResult_Stored.Reason))!, "application/json")
                : Unavailable();
        }

        /// <summary>
        /// The user's Deny for a workflow of an AI model that waits (19 §5).
        /// </summary>
        /// <param name="id">The workflow.</param>
        /// <param name="jsonObject">An empty JSON object, so only a page of the same site can send it.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeWorkflowStateResult"/>; 401 without a session; 403 <c>NotForModels</c>; 404; 409 when it does not wait.</returns>
        [HttpPost("{id:guid}/deny", Name = $"{nameof(NodeUserWorkflowsController)}_{nameof(DenyAsync)}")]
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
                return Invalid("The body must be JSON.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            NodeAiOutcome nodeAiOutcome = await nodePostgreSQLConverter.DenyNodeWorkflowAsync(id, nodeUser.UserId, cancellationToken: cancellationToken);
            if (Create.NodeAiOutcomeContentResult(nodeAiOutcome) is NodeErrorContentResult nodeErrorContentResult_Outcome)
            {
                return nodeErrorContentResult_Outcome;
            }

            return Content(Core.Convert.ToSystem_String(new NodeWorkflowStateResult(id, NodeWorkflowStatus.Canceled, NodeJobReason.ApprovalDenied))!, "application/json");
        }

        /// <summary>
        /// The run of a workflow as the AI permissions need it: the machines it could go to, and whether they are all the account's own.
        /// </summary>
        private static NodeAiRun NodeAiRunOf(NodeJobCreator nodeJobCreator, DiGi.WebAPI.Classes.AccessTokenIdentity? accessTokenIdentity, string? reason, NodeJobTarget nodeJobTarget, Guid? nodeId, List<PackageManifest> packageManifests, List<NodeUserMachineResult> nodeUserMachineResults, bool isSharedData)
        {
            List<NodeUserMachineResult> nodeUserMachineResults_Possible = nodeJobTarget == NodeJobTarget.Node
                ? [.. nodeUserMachineResults.Where(x => x.Node.Id == nodeId)]
                : [.. nodeUserMachineResults.Where(x => (nodeJobTarget != NodeJobTarget.OwnNodes || x.Role == NodeAccessRole.Owner) && packageManifests.TrueForAll(y => x.IsNodePackageAllowed(y)))];

            bool isOwn = nodeJobTarget == NodeJobTarget.OwnNodes || (nodeJobTarget == NodeJobTarget.Node && nodeUserMachineResults_Possible.TrueForAll(x => x.Role == NodeAccessRole.Owner));

            return new NodeAiRun(nodeJobCreator, accessTokenIdentity?.Id, accessTokenIdentity?.Name, reason, isOwn ? NodePermissionAction.RunOnOwnMachines : NodePermissionAction.RunOnSharedMachines, packageManifests, nodeUserMachineResults_Possible.Select(x => x.Node.Id), isSharedData);
        }

        private Task<NodeRunCaller> CallerAsync(CancellationToken cancellationToken)
        {
            return Query.NodeRunCallerAsync(userDirectory, securityKeyManager, tokenRevocationStore, sessionValidityStore, accessTokenValidator, Request.Headers, cancellationToken);
        }

        private async Task<IActionResult> InsertedAsync(NodeWorkflowInsertResult nodeWorkflowInsertResult, int userId, CancellationToken cancellationToken)
        {
            switch (nodeWorkflowInsertResult.Outcome)
            {
                case NodeInsertOutcome.Inserted or NodeInsertOutcome.Repeated when nodeWorkflowInsertResult.WorkflowId is Guid workflowId:
                    if ((await nodePostgreSQLConverter.NodeWorkflowDetailsResultAsync(workflowId, userId, cancellationToken: cancellationToken))?.NodeWorkflow is not NodeWorkflowResult nodeWorkflowResult)
                    {
                        return Unavailable();
                    }

                    if (nodeWorkflowInsertResult.Outcome == NodeInsertOutcome.Inserted)
                    {
                        nodeWorkflowSignal.Signal(workflowId);
                    }

                    // A request that waits for the user's answer is accepted; none of its steps has started (19 §5).
                    return new ContentResult()
                    {
                        Content = Core.Convert.ToSystem_String(new NodeWorkflowStateResult(workflowId, nodeWorkflowResult.Status, nodeWorkflowResult.Reason))!,
                        ContentType = "application/json",
                        StatusCode = nodeWorkflowResult.Status == NodeWorkflowStatus.AwaitingApproval ? StatusCodes.Status202Accepted : StatusCodes.Status200OK,
                    };

                case NodeInsertOutcome.AiPaused:
                    return Create.NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.AiPaused, "All AI models are paused for this account.");

                case NodeInsertOutcome.AiDenied:
                    return Create.NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.AiDenied, "The AI permissions of the account deny this.");

                case NodeInsertOutcome.Conflict:
                    return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "requestId was already used for a different workflow.");

                case NodeInsertOutcome.NotFound:
                    return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such artifact.");

                case NodeInsertOutcome.Invalid:
                    return Invalid("The workflow is not valid.");

                case NodeInsertOutcome.QuotaExceeded:
                    return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.QuotaExceeded, "The stored files of the account would exceed their limit.");

                case NodeInsertOutcome.LimitReached:
                    return Create.NodeErrorContentResult(StatusCodes.Status429TooManyRequests, DiGi.Node.Constants.NodeErrorCode.RateLimited, "Too many workflows or jobs are running or were created in the last hour.", Constants.Default.RetryAfterSeconds);

                default:
                    return Unavailable();
            }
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
