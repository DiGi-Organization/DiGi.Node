using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL;
using DiGi.Node.PostgreSQL.Classes;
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
    /// What a run would need, before it is started (<c>node/user/estimates</c>, 25 §3.2). It accepts a session or a personal access token of the scope <c>node.run</c> (04 §6.1), creates nothing and promises nothing.
    /// <para>Only the caller's own finished jobs give the speed, and anything that is not the caller's is answered 404.</para>
    /// </summary>
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [NodeDatabaseExceptionFilter]
    [Route("node/user/estimates")]
    public class NodeUserEstimatesController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodeServiceState nodeServiceState;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeAdminConfiguration nodeAdminConfiguration;

        private readonly NodeHeartbeatSignal nodeHeartbeatSignal;

        private readonly NodeServerStepQueue nodeServerStepQueue;

        private readonly NodeEstimateLimiter nodeEstimateLimiter;

        private readonly TimeProvider timeProvider;

        private readonly IUserDirectory? userDirectory;

        private readonly DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager;

        private readonly DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore;

        private readonly DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore;

        private readonly DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserEstimatesController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeAdminConfiguration">The keys of the system definitions.</param>
        /// <param name="nodeHeartbeatSignal">The held heartbeats, to read which machines are connected.</param>
        /// <param name="nodeServerStepQueue">The steps the server itself runs.</param>
        /// <param name="nodeEstimateLimiter">The estimates of each account in the last hour.</param>
        /// <param name="timeProvider">The clock of the service.</param>
        /// <param name="userDirectory">The accounts of the platform; null on a host without the user extension.</param>
        /// <param name="securityKeyManager">The keys the user sessions are signed with; null on a host without the user extension.</param>
        /// <param name="tokenRevocationStore">The revoked user sessions; null on a host without the user extension.</param>
        /// <param name="sessionValidityStore">The time from which the sessions of an account are valid; null on a host without the user extension.</param>
        /// <param name="accessTokenValidator">The personal access tokens; null on a host without the user extension.</param>
        public NodeUserEstimatesController(
            NodeServiceState nodeServiceState,
            NodePostgreSQLConverter nodePostgreSQLConverter,
            NodeAdminConfiguration nodeAdminConfiguration,
            NodeHeartbeatSignal nodeHeartbeatSignal,
            NodeServerStepQueue nodeServerStepQueue,
            NodeEstimateLimiter nodeEstimateLimiter,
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
            this.nodeHeartbeatSignal = nodeHeartbeatSignal;
            this.nodeServerStepQueue = nodeServerStepQueue;
            this.nodeEstimateLimiter = nodeEstimateLimiter;
            this.timeProvider = timeProvider;
            this.userDirectory = userDirectory;
            this.securityKeyManager = securityKeyManager;
            this.tokenRevocationStore = tokenRevocationStore;
            this.sessionValidityStore = sessionValidityStore;
            this.accessTokenValidator = accessTokenValidator;
        }

        /// <summary>
        /// Estimates a run of a script or a workflow: the amount of work, the time as a range from the caller's own finished jobs, the free machines counted and the expected transfer (25 §3.2). A workflow's amount comes from the count of its source, which reads no model.
        /// </summary>
        /// <param name="jsonObject">A <see cref="NodeEstimateRequest"/>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeRunEstimate"/>, without a range when there are fewer than three finished jobs or no free machine; 400 for a request or parameters that do not fit; 401 without a session or a <c>node.run</c> token; 404 for a script, workflow, artifact or machine the caller cannot use; 409 for a disabled script; 429 over <c>estimates.maxPerHour</c>; 503 when the service is off or the data cannot be read.</returns>
        [HttpPost("", Name = $"{nameof(NodeUserEstimatesController)}_{nameof(PostAsync)}")]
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
            NodeRunCaller nodeRunCaller = await Query.NodeRunCallerAsync(userDirectory, securityKeyManager, tokenRevocationStore, sessionValidityStore, accessTokenValidator, Request.Headers, cancellationToken);
            if (nodeRunCaller.NodeUserResult is null)
            {
                return Unavailable();
            }

            if (nodeRunCaller.NodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to estimate a run.");
            }

            if (!Request.HasJsonContentType())
            {
                return Invalid("The body must be JSON.");
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeEstimateRequest), nameof(NodeEstimateRequest.ParametersJson));
            if (jsonObject_Request is null)
            {
                return Invalid("The body does not match the request.");
            }

            NodeEstimateRequest nodeEstimateRequest = new(jsonObject_Request);
            NodeJobTarget nodeJobTarget = nodeEstimateRequest.Target;
            bool isWorkflow = !string.IsNullOrWhiteSpace(nodeEstimateRequest.Workflow);
            if (isWorkflow == (nodeEstimateRequest.PackageId is not null) || (isWorkflow && string.IsNullOrWhiteSpace(nodeEstimateRequest.Version)))
            {
                return Invalid("Name either packageId, or workflow with version.");
            }

            if (nodeJobTarget == NodeJobTarget.Undefined || !Enum.IsDefined(nodeJobTarget) || (nodeJobTarget == NodeJobTarget.Node) != (nodeEstimateRequest.NodeId is not null))
            {
                return Invalid("target must name a machine selection, and nodeId goes with the target Node only.");
            }

            string parametersJson = string.IsNullOrWhiteSpace(nodeEstimateRequest.ParametersJson) ? "{}" : nodeEstimateRequest.ParametersJson;
            if (System.Text.Encoding.UTF8.GetByteCount(parametersJson) > DiGi.Node.Constants.Limit.InputJsonBytes || !parametersJson.IsPostgreSQLJson())
            {
                return Invalid("The parameters are not valid JSON or too large.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(nodeUser.UserId, cancellationToken: cancellationToken);
            List<NodeUserMachineResult>? nodeUserMachineResults = await nodePostgreSQLConverter.NodeUserMachineResultsAsync(nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
            if (nodeSettingResults is null || nodeUserMachineResults is null)
            {
                return Unavailable();
            }

            if (nodeEstimateRequest.NodeId is Guid nodeId && !nodeUserMachineResults.Exists(x => x.Node.Id == nodeId))
            {
                return NotFoundContent("There is no such machine.");
            }

            if (!nodeEstimateLimiter.TryEstimate(nodeUser.UserId, nodeSettingResults.First(x => x.Key == "estimates.maxPerHour").Value))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status429TooManyRequests, DiGi.Node.Constants.NodeErrorCode.RateLimited, "Too many estimates were asked for in the last hour.", Constants.Default.RetryAfterSeconds);
            }

            DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
            NodeStatusOptions nodeStatusOptions = nodeServiceState.NodeStatusOptions(nodeSettingResults, dateTimeOffset);
            List<NodeRunMachine> Machines(PackageManifest packageManifest)
            {
                return nodeUserMachineResults.NodeRunMachines(packageManifest, nodeJobTarget, nodeEstimateRequest.NodeId, nodeStatusOptions, nodeHeartbeatSignal, dateTimeOffset);
            }

            NodeRunEstimate? nodeRunEstimate;
            if (nodeEstimateRequest.PackageId is Guid packageId)
            {
                NodePackage? nodePackage = await nodePostgreSQLConverter.NodePackageAsync(packageId, nodeUser.UserId, cancellationToken: cancellationToken);
                if (nodePackage?.Manifest is not PackageManifest packageManifest)
                {
                    return NotFoundContent("There is no such script.");
                }

                if (nodePackage.DisabledAt is not null)
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.PackageDisabled, "This version of the script is disabled.");
                }

                List<NodeRunMeasure>? nodeRunMeasures = await nodePostgreSQLConverter.NodeRunMeasuresAsync(nodeUser.UserId, packageManifest.Name, packageManifest.Version, cancellationToken: cancellationToken);
                nodeRunEstimate = nodeRunMeasures is null ? null : DiGi.Node.Query.NodeRunEstimate([new NodeRunStep(1, 1, null, nodeRunMeasures, Machines(packageManifest))]);
            }
            else
            {
                List<(NodeWorkflow NodeWorkflow, string Sha256, Dictionary<string, NodePackage> NodePackages)>? definitions = await nodePostgreSQLConverter.NodeWorkflowDefinitionsAsync(nodeServiceState, nodeAdminConfiguration, nodeServerStepQueue.NodeServerSteps.Select(x => x.PackageManifest), cancellationToken);
                if (definitions is null)
                {
                    return Unavailable();
                }

                (NodeWorkflow? nodeWorkflow, _, Dictionary<string, NodePackage> nodePackages) = definitions.Find(x => x.NodeWorkflow.Name == nodeEstimateRequest.Workflow && x.NodeWorkflow.Version == nodeEstimateRequest.Version);
                if (nodeWorkflow is null)
                {
                    return NotFoundContent("There is no such workflow.");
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
                    return NotFoundContent("There is no such artifact.");
                }

                Dictionary<string, PackageManifest> packageManifests = nodePackages.ToDictionary(x => x.Key, x => x.Value.Manifest!, StringComparer.Ordinal);
                try
                {
                    nodeRunEstimate = await nodePostgreSQLConverter.NodeRunEstimateAsync(nodeUser.UserId, nodeWorkflow, packageManifests, parametersJson, nodeArtifactItems, nodeServerStepQueue.NodeServerSteps, Machines, true, cancellationToken);
                }
                catch (InvalidOperationException invalidOperationException)
                {
                    // A source that cannot read its data says so this way, as when it runs.
                    Serilog.Modify.Log(invalidOperationException, "{Type}: workflow {Name} could not be counted", nameof(NodeUserEstimatesController), nodeWorkflow.Name ?? string.Empty);
                    return Unavailable();
                }
            }

            return nodeRunEstimate is null ? Unavailable() : Content(Core.Convert.ToSystem_String(nodeRunEstimate)!, "application/json");
        }

        private static NodeErrorContentResult Invalid(string message)
        {
            return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, message);
        }

        private static NodeErrorContentResult NotFoundContent(string message)
        {
            return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, message);
        }

        private static NodeErrorContentResult Unavailable()
        {
            return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
        }
    }
}
