using DiGi.GIS.PostgreSQL;
using DiGi.GIS.PostgreSQL.Classes;
using DiGi.GIS.PostgreSQL.Solar;
using DiGi.GIS.PostgreSQL.Solar.Enums;
using DiGi.Node.Classes;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// What a signed-in user can ask about stored results (<c>node/user/results</c>, 25 §9.2).
    /// </summary>
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [NodeDatabaseExceptionFilter]
    [Route("node/user/results")]
    public class NodeUserResultsController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly Building2DPostgreSQLConverter? building2DPostgreSQLConverter;
        private readonly BuildingModelPostgreSQLConverter? buildingModelPostgreSQLConverter;
        private readonly BuildingSolarRadiationPostgreSQLConverter? buildingSolarRadiationPostgreSQLConverter;
        private readonly EPWFilePostgreSQLConverter? ePWFilePostgreSQLConverter;
        private readonly NodeAdminConfiguration nodeAdminConfiguration;
        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;
        private readonly NodeResultOverviewCache nodeResultOverviewCache;
        private readonly NodeServerStepQueue nodeServerStepQueue;
        private readonly NodeServiceState nodeServiceState;
        private readonly DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager;
        private readonly DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore;
        private readonly DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore;
        private readonly IUserDirectory? userDirectory;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserResultsController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeAdminConfiguration">The release keys the workflow files are checked with.</param>
        /// <param name="nodeServerStepQueue">The queue of the server steps.</param>
        /// <param name="nodeResultOverviewCache">The comparisons made before.</param>
        /// <param name="userDirectory">The accounts, or null when the host has none.</param>
        /// <param name="securityKeyManager">The keys of the sessions.</param>
        /// <param name="tokenRevocationStore">The sessions that were signed out.</param>
        /// <param name="sessionValidityStore">The accounts whose sessions ended.</param>
        /// <param name="building2DPostgreSQLConverter">The buildings, or null when the server has no GIS data.</param>
        /// <param name="buildingModelPostgreSQLConverter">The building models, or null when the server has no GIS data.</param>
        /// <param name="buildingSolarRadiationPostgreSQLConverter">The stored results, or null when the server has no GIS data.</param>
        /// <param name="ePWFilePostgreSQLConverter">The weather files, or null when the server has no GIS data.</param>
        public NodeUserResultsController(
            NodeServiceState nodeServiceState,
            NodePostgreSQLConverter nodePostgreSQLConverter,
            NodeAdminConfiguration nodeAdminConfiguration,
            NodeServerStepQueue nodeServerStepQueue,
            NodeResultOverviewCache nodeResultOverviewCache,
            IUserDirectory? userDirectory = null,
            DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager = null,
            DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore = null,
            DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore = null,
            Building2DPostgreSQLConverter? building2DPostgreSQLConverter = null,
            BuildingModelPostgreSQLConverter? buildingModelPostgreSQLConverter = null,
            BuildingSolarRadiationPostgreSQLConverter? buildingSolarRadiationPostgreSQLConverter = null,
            EPWFilePostgreSQLConverter? ePWFilePostgreSQLConverter = null)
        {
            this.nodeServiceState = nodeServiceState;
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeAdminConfiguration = nodeAdminConfiguration;
            this.nodeServerStepQueue = nodeServerStepQueue;
            this.nodeResultOverviewCache = nodeResultOverviewCache;
            this.userDirectory = userDirectory;
            this.securityKeyManager = securityKeyManager;
            this.tokenRevocationStore = tokenRevocationStore;
            this.sessionValidityStore = sessionValidityStore;
            this.building2DPostgreSQLConverter = building2DPostgreSQLConverter;
            this.buildingModelPostgreSQLConverter = buildingModelPostgreSQLConverter;
            this.buildingSolarRadiationPostgreSQLConverter = buildingSolarRadiationPostgreSQLConverter;
            this.ePWFilePostgreSQLConverter = ePWFilePostgreSQLConverter;
        }

        /// <summary>
        /// Gets how the stored results of one county part compare with what a workflow would calculate them from today (25 §4.3).
        /// <para>The comparison is a server step: it waits in the queue of the server steps and is kept for an hour. Until it is made the answer is 202, and the same request asks again.</para>
        /// </summary>
        /// <param name="workflow">The name of the workflow.</param>
        /// <param name="countyId">The id of the county part, never its code.</param>
        /// <param name="parameters">The parameters of a run as JSON, without <c>countyIds</c>; empty for the defaults.</param>
        /// <param name="version">The version of the workflow; empty for the newest.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <c>NodeResultOverview</c>; 202 while the step waits; 400 for parameters the workflow does not take; 401 without a session; 404 for a workflow that does not exist or writes no such results; 429 when too many steps of the account wait; 503 when the service is off or cannot read its data.</returns>
        [HttpGet("overview", Name = $"{nameof(NodeUserResultsController)}_{nameof(GetOverviewAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status202Accepted)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetOverviewAsync([FromQuery] string? workflow = null, [FromQuery] int? countyId = null, [FromQuery] string? parameters = null, [FromQuery] string? version = null, CancellationToken cancellationToken = default)
        {
            if (userDirectory is null)
            {
                return Unavailable();
            }

            (string? email, bool isUnavailable) = await Query.SessionUserEmailAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, Request.Headers.Authorization, cancellationToken);
            if (isUnavailable)
            {
                return Unavailable();
            }

            NodeUserResult? nodeUserResult = email is null ? new NodeUserResult((NodeUser?)null) : await userDirectory.TryGetUserAsync(email, cancellationToken: cancellationToken);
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

            if (string.IsNullOrWhiteSpace(workflow) || countyId is null)
            {
                return Invalid("Name workflow and countyId.");
            }

            List<(NodeWorkflow NodeWorkflow, string Sha256, Dictionary<string, NodePackage> NodePackages)>? definitions = await nodePostgreSQLConverter.NodeWorkflowDefinitionsAsync(nodeServiceState, nodeAdminConfiguration, nodeServerStepQueue.NodeServerSteps.Select(x => x.PackageManifest), cancellationToken);
            if (definitions is null)
            {
                return Unavailable();
            }

            NodeWorkflow? nodeWorkflow = definitions
                .Select(x => x.NodeWorkflow)
                .Where(x => x.Name == workflow && (string.IsNullOrWhiteSpace(version) || x.Version == version))
                .OrderByDescending(x => Version.TryParse(x.Version, out Version? value) ? value : new Version())
                .FirstOrDefault();

            // Only a workflow that builds the tiles of buildings has results that can be compared.
            NodeWorkflowStep? nodeWorkflowStep = nodeWorkflow?.Steps?.Find(x => x.PackageName == DiGi.Node.Constants.ServerStep.GISBuildingTiles);
            if (nodeWorkflow is null || nodeWorkflowStep is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such workflow with results to compare.");
            }

            JsonObject? jsonObject = null;
            if (string.IsNullOrWhiteSpace(parameters))
            {
                jsonObject = [];
            }
            else if (Encoding.UTF8.GetByteCount(parameters) <= DiGi.Node.Constants.Limit.InputJsonBytes)
            {
                try
                {
                    jsonObject = JsonNode.Parse(parameters) as JsonObject;

                    // A name written twice is only found when the object is walked.
                    _ = jsonObject?.Count;
                }
                catch (Exception exception) when (exception is JsonException or ArgumentException)
                {
                    jsonObject = null;
                }
            }

            if (jsonObject is null)
            {
                return Invalid("The parameters are not a JSON object or too large.");
            }

            jsonObject["countyIds"] = new JsonArray(countyId.Value);
            string parametersJson = jsonObject.ToJsonString();

            List<string> errors = DiGi.Node.Query.ParameterErrors(parametersJson, nodeWorkflow.ParametersJson);
            if (errors.Count != 0)
            {
                return Invalid(string.Join(" ", errors));
            }

            // What the run would hand its tile step, so the overview compares with what the run would calculate.
            if (Create.NodeBuildingTilesParameters(DiGi.Node.Query.NodeWorkflowStepParametersJson(nodeWorkflowStep.ParametersJson, parametersJson) ?? "{}") is not NodeBuildingTilesParameters nodeBuildingTilesParameters)
            {
                return Invalid("The parameters are not taken by the workflow.");
            }

            string key = nodeBuildingTilesParameters.NodeResultOverviewKey(countyId.Value);
            if (await OverviewAsync(countyId.Value, key, nodeUser.UserId, cancellationToken) is IActionResult actionResult_Kept)
            {
                return actionResult_Kept;
            }

            string key_Item = string.Format(CultureInfo.InvariantCulture, "{0}/{1}/{2}", DiGi.Node.Constants.ServerStep.ResultOverview, nodeUser.UserId, key);
            if (nodeServerStepQueue.Find(key_Item, nodeUser.UserId) is NodeServerStepItem nodeServerStepItem_Known)
            {
                if (!nodeServerStepItem_Known.Completion.Task.IsCompleted)
                {
                    return Waiting();
                }

                nodeServerStepQueue.Forget(nodeServerStepItem_Known);

                // It may have ended since the comparison was looked for.
                if (await OverviewAsync(countyId.Value, key, nodeUser.UserId, cancellationToken) is IActionResult actionResult_Ended)
                {
                    return actionResult_Ended;
                }

                // A failure is told once. A success whose comparison is gone by now is made again.
                if (await nodeServerStepItem_Known.Completion.Task is IActionResult actionResult_Failed and not OkResult)
                {
                    return actionResult_Failed;
                }
            }

            if (building2DPostgreSQLConverter is null || buildingModelPostgreSQLConverter is null || buildingSolarRadiationPostgreSQLConverter is null || ePWFilePostgreSQLConverter is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, "The server has no GIS data.", Constants.Default.RetryAfterSeconds);
            }

            List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(null, cancellationToken: cancellationToken);
            if (nodeSettingResults is null)
            {
                return Unavailable();
            }

            // The work outlives the request, so it takes nothing of it: the controller and its token are gone by then.
            Building2DPostgreSQLConverter building2DPostgreSQLConverter_Work = building2DPostgreSQLConverter;
            BuildingModelPostgreSQLConverter buildingModelPostgreSQLConverter_Work = buildingModelPostgreSQLConverter;
            BuildingSolarRadiationPostgreSQLConverter buildingSolarRadiationPostgreSQLConverter_Work = buildingSolarRadiationPostgreSQLConverter;
            EPWFilePostgreSQLConverter ePWFilePostgreSQLConverter_Work = ePWFilePostgreSQLConverter;
            NodeResultOverviewCache nodeResultOverviewCache_Work = nodeResultOverviewCache;
            int countyId_Work = countyId.Value;
            async Task<IActionResult> CompareAsync(CancellationToken cancellationToken_Work)
            {
                List<Building2DCentroid> building2DCentroids = await building2DPostgreSQLConverter_Work.GetBuilding2DCentroidsByCountyIdAsync(countyId_Work, cancellationToken: cancellationToken_Work) ?? throw new InvalidOperationException("The buildings could not be read.");
                Dictionary<string, Dictionary<double, BuildingSolarRadiationState>> states = await building2DPostgreSQLConverter_Work.BuildingSolarRadiationStatesAsync(
                    buildingModelPostgreSQLConverter_Work,
                    buildingSolarRadiationPostgreSQLConverter_Work,
                    ePWFilePostgreSQLConverter_Work,
                    building2DCentroids,
                    countyId_Work,
                    nodeBuildingTilesParameters.Radii,
                    nodeBuildingTilesParameters.ReceiverCountMax,
                    GIS.Analytical.Solar.Constants.Default.SolarSolverVersion,
                    cancellationToken: cancellationToken_Work) ?? throw new InvalidOperationException("The stored results could not be compared.");

                nodeResultOverviewCache_Work.Set(key, states);
                return new OkResult();
            }

            NodeServerStepItem nodeServerStepItem = new(nodeUser.UserId, key_Item, DiGi.Node.Constants.ServerStep.ResultOverview, DiGi.Node.Constants.Duration.ResultOverview, CompareAsync);
            if (nodeServerStepQueue.Enqueue(nodeServerStepItem, nodeSettingResults.First(x => x.Key == "steps.maxWaiting").Value) is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status429TooManyRequests, DiGi.Node.Constants.NodeErrorCode.RateLimited, "Too many uploads and server steps of this account wait already. Try again later.", retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            return Waiting();
        }

        private static NodeErrorContentResult Invalid(string message)
        {
            return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, message);
        }

        private static NodeErrorContentResult Unavailable()
        {
            return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
        }

        private async Task<IActionResult?> OverviewAsync(int countyId, string key, int userId, CancellationToken cancellationToken)
        {
            if (!nodeResultOverviewCache.TryGet(key, out Dictionary<string, Dictionary<double, BuildingSolarRadiationState>>? states, out DateTimeOffset computedAt))
            {
                return null;
            }

            bool isSharedDataWriter = await userDirectory!.IsSharedDataWriterAsync(userId, cancellationToken: cancellationToken);
            return Content(Core.Convert.ToSystem_String(Create.NodeResultOverview(countyId, states, computedAt, isSharedDataWriter))!, "application/json");
        }

        private ContentResult Waiting()
        {
            Response.Headers.RetryAfter = Constants.Default.RetryAfterSeconds.ToString(CultureInfo.InvariantCulture);
            return new ContentResult() { StatusCode = StatusCodes.Status202Accepted };
        }
    }
}
