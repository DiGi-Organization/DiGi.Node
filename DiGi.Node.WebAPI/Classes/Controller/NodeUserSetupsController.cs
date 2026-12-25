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
    /// The saved setups of an account (<c>node/user/setups</c>, 25 §6): a script or a workflow with its parameters and its machine choice under a name.
    /// <para>Reading accepts a session or a personal access token (04 §6.1). Creating, changing and deleting need the user's own session: a changed setup would make their next click start something else. A setup is started through the normal run routes.</para>
    /// </summary>
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [NodeDatabaseExceptionFilter]
    [Route("node/user/setups")]
    public class NodeUserSetupsController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodeServiceState nodeServiceState;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeAdminConfiguration nodeAdminConfiguration;

        private readonly NodeServerStepQueue nodeServerStepQueue;

        private readonly IUserDirectory? userDirectory;

        private readonly DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager;

        private readonly DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore;

        private readonly DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore;

        private readonly DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserSetupsController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeAdminConfiguration">The keys of the system definitions.</param>
        /// <param name="nodeServerStepQueue">The steps the server itself runs.</param>
        /// <param name="userDirectory">The accounts of the platform; null on a host without the user extension.</param>
        /// <param name="securityKeyManager">The keys the user sessions are signed with; null on a host without the user extension.</param>
        /// <param name="tokenRevocationStore">The revoked user sessions; null on a host without the user extension.</param>
        /// <param name="sessionValidityStore">The time from which the sessions of an account are valid; null on a host without the user extension.</param>
        /// <param name="accessTokenValidator">The personal access tokens; null on a host without the user extension.</param>
        public NodeUserSetupsController(
            NodeServiceState nodeServiceState,
            NodePostgreSQLConverter nodePostgreSQLConverter,
            NodeAdminConfiguration nodeAdminConfiguration,
            NodeServerStepQueue nodeServerStepQueue,
            IUserDirectory? userDirectory = null,
            DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager = null,
            DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore = null,
            DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore = null,
            DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator = null)
        {
            this.nodeServiceState = nodeServiceState;
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeAdminConfiguration = nodeAdminConfiguration;
            this.nodeServerStepQueue = nodeServerStepQueue;
            this.userDirectory = userDirectory;
            this.securityKeyManager = securityKeyManager;
            this.tokenRevocationStore = tokenRevocationStore;
            this.sessionValidityStore = sessionValidityStore;
            this.accessTokenValidator = accessTokenValidator;
        }

        /// <summary>
        /// Lists the saved setups of the caller, each with the version a run would take, what differs from the last time and the last run.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeRunSetupsResult"/> ordered by name; 401 without a session or a token; 403 for an AI model the account does not let see; 503 when the service is off or the data cannot be read.</returns>
        [HttpGet("", Name = $"{nameof(NodeUserSetupsController)}_{nameof(GetAsync)}")]
        [NodeModelRead]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetAsync(CancellationToken cancellationToken = default)
        {
            if (userDirectory is null)
            {
                return Unavailable();
            }

            (string? email, _, bool isUnavailable) = await Query.UserEmailAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, accessTokenValidator, Request.Headers.Authorization, DiGi.WebAPI.Constants.AccessTokenScope.NodeRead, cancellationToken);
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
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to see your setups.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            List<NodeRunSetupResult>? nodeRunSetupResults = await StatesAsync(nodeUser, null, cancellationToken);

            return nodeRunSetupResults is null ? Unavailable() : Content(Core.Convert.ToSystem_String(new NodeRunSetupsResult(nodeRunSetupResults))!, "application/json");
        }

        /// <summary>
        /// Saves a setup under a new name: a finished run of the caller, or a script or workflow with its parameters and its machine choice.
        /// </summary>
        /// <param name="jsonObject">A <see cref="NodeRunSetupRequest"/> with a name and one of <c>JobId</c>, <c>WorkflowId</c>, <c>PackageId</c> or <c>Workflow</c>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeRunSetupResult"/>; 400 for a request, a name or parameters that do not fit; 401 without the user's session; 403 for an AI model; 404 for a run, script, workflow or machine the caller cannot use; 409 for a name already used, a disabled script or over <c>setups.maxPerAccount</c>; 503 when the service is off or the data cannot be read.</returns>
        [HttpPost("", Name = $"{nameof(NodeUserSetupsController)}_{nameof(PostAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit((6 * DiGi.Node.Constants.Limit.InputJsonBytes) + 4096)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public Task<IActionResult> PostAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            return StoreAsync(null, jsonObject, cancellationToken);
        }

        /// <summary>
        /// Changes a setup of the caller: its name, what it runs, or both. A change of what it runs sends all of it again.
        /// </summary>
        /// <param name="id">The setup.</param>
        /// <param name="jsonObject">A <see cref="NodeRunSetupRequest"/> with what changes.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeRunSetupResult"/>; the refusals of <see cref="PostAsync"/>, with 404 also for a setup that is not the caller's.</returns>
        [HttpPost("{id:guid}/update", Name = $"{nameof(NodeUserSetupsController)}_{nameof(UpdateAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit((6 * DiGi.Node.Constants.Limit.InputJsonBytes) + 4096)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public Task<IActionResult> UpdateAsync(Guid id, [FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            return StoreAsync(id, jsonObject, cancellationToken);
        }

        /// <summary>
        /// Deletes a setup of the caller. Runs started from it stay.
        /// </summary>
        /// <param name="id">The setup.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200; 400 without an id; 401 without the user's session; 403 for an AI model; 404 for a setup that is not the caller's; 503 when the service is off or the data cannot be written.</returns>
        [HttpDelete("", Name = $"{nameof(NodeUserSetupsController)}_{nameof(DeleteAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> DeleteAsync([FromQuery] Guid? id = null, CancellationToken cancellationToken = default)
        {
            (NodeUser? nodeUser, IActionResult? refusal) = await OwnerAsync(cancellationToken);
            if (nodeUser is null)
            {
                return refusal!;
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            if (id is not Guid id_Setup || id_Setup == Guid.Empty)
            {
                return Invalid("id is required.");
            }

            bool? deleted = await nodePostgreSQLConverter.DeleteNodeRunSetupAsync(id_Setup, nodeUser.UserId, cancellationToken: cancellationToken);
            if (deleted is null)
            {
                return Unavailable();
            }

            return deleted.Value ? Ok() : NotFoundContent("There is no such setup.");
        }

        private async Task<IActionResult> StoreAsync(Guid? id, JsonObject? jsonObject, CancellationToken cancellationToken)
        {
            (NodeUser? nodeUser, IActionResult? refusal) = await OwnerAsync(cancellationToken);
            if (nodeUser is null)
            {
                return refusal!;
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            if (!Request.HasJsonContentType())
            {
                return Invalid("The body must be JSON.");
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeRunSetupRequest), nameof(NodeRunSetupRequest.ParametersJson));
            if (jsonObject_Request is null)
            {
                return Invalid("The body does not match the request.");
            }

            NodeRunSetupRequest nodeRunSetupRequest = new(jsonObject_Request);

            string? name = nodeRunSetupRequest.Name?.Trim();
            if (name is not null && (name.Length == 0 || name.EnumerateRunes().Count() > DiGi.Node.Constants.Limit.SetupNameLength))
            {
                return Invalid($"A name has 1 to {DiGi.Node.Constants.Limit.SetupNameLength} characters.");
            }

            bool isWorkflow = !string.IsNullOrWhiteSpace(nodeRunSetupRequest.Workflow);
            int sourceCount = (nodeRunSetupRequest.JobId is null ? 0 : 1) + (nodeRunSetupRequest.WorkflowId is null ? 0 : 1) + (nodeRunSetupRequest.PackageId is null ? 0 : 1) + (isWorkflow ? 1 : 0);
            bool hasContent = sourceCount != 0 || nodeRunSetupRequest.ParametersJson is not null || nodeRunSetupRequest.NodeId is not null || nodeRunSetupRequest.Target != NodeJobTarget.Undefined;
            if (sourceCount > 1 || (hasContent && sourceCount == 0) || (id is null && (sourceCount == 0 || name is null)) || (id is not null && !hasContent && name is null))
            {
                return Invalid("Give a name, and one of jobId, workflowId, packageId or workflow with version.");
            }

            NodeRunSetup? nodeRunSetup_Stored = null;
            if (id is Guid id_Stored)
            {
                List<NodeRunSetupResult>? nodeRunSetupResults = await nodePostgreSQLConverter.NodeRunSetupResultsAsync(nodeUser.UserId, id_Stored, cancellationToken: cancellationToken);
                if (nodeRunSetupResults is null)
                {
                    return Unavailable();
                }

                nodeRunSetup_Stored = nodeRunSetupResults.FirstOrDefault()?.NodeRunSetup;
                if (nodeRunSetup_Stored is null)
                {
                    return NotFoundContent("There is no such setup.");
                }
            }

            NodeRunSetup? nodeRunSetup;
            if (hasContent)
            {
                (NodeRunSetup? nodeRunSetup_Content, IActionResult? refusal_Content) = await ContentAsync(nodeUser, nodeRunSetupRequest, cancellationToken);
                if (nodeRunSetup_Content is null)
                {
                    return refusal_Content!;
                }

                // A run becomes the last run; new content of the same script keeps the one there was.
                bool isFromRun = nodeRunSetupRequest.JobId is not null || nodeRunSetupRequest.WorkflowId is not null;
                bool isSameScript = nodeRunSetup_Stored is not null && nodeRunSetup_Stored.PackageName == nodeRunSetup_Content.PackageName && nodeRunSetup_Stored.WorkflowName == nodeRunSetup_Content.WorkflowName && nodeRunSetup_Stored.Trust == nodeRunSetup_Content.Trust;

                nodeRunSetup = new(
                    nodeRunSetup_Stored?.Id ?? Guid.NewGuid(),
                    name ?? nodeRunSetup_Stored?.Name,
                    nodeRunSetup_Content.PackageName,
                    nodeRunSetup_Content.WorkflowName,
                    nodeRunSetup_Content.Trust,
                    nodeRunSetup_Content.Version,
                    nodeRunSetup_Content.ParametersJson,
                    nodeRunSetup_Content.Target,
                    nodeRunSetup_Content.NodeId,
                    nodeRunSetup_Content.SharedDataWriter,
                    isFromRun || !isSameScript ? nodeRunSetup_Content.LastJobId : nodeRunSetup_Stored!.LastJobId,
                    isFromRun || !isSameScript ? nodeRunSetup_Content.LastWorkflowId : nodeRunSetup_Stored!.LastWorkflowId,
                    nodeRunSetup_Content.CreatedAt,
                    nodeRunSetup_Content.UpdatedAt);
            }
            else
            {
                NodeRunSetup nodeRunSetup_Renamed = nodeRunSetup_Stored!;
                nodeRunSetup = new(
                    nodeRunSetup_Renamed.Id,
                    name,
                    nodeRunSetup_Renamed.PackageName,
                    nodeRunSetup_Renamed.WorkflowName,
                    nodeRunSetup_Renamed.Trust,
                    nodeRunSetup_Renamed.Version,
                    nodeRunSetup_Renamed.ParametersJson,
                    nodeRunSetup_Renamed.Target,
                    nodeRunSetup_Renamed.NodeId,
                    nodeRunSetup_Renamed.SharedDataWriter,
                    nodeRunSetup_Renamed.LastJobId,
                    nodeRunSetup_Renamed.LastWorkflowId,
                    nodeRunSetup_Renamed.CreatedAt,
                    nodeRunSetup_Renamed.UpdatedAt);
            }

            NodeInsertOutcome nodeInsertOutcome;
            if (id is null)
            {
                List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(nodeUser.UserId, cancellationToken: cancellationToken);
                if (nodeSettingResults is null)
                {
                    return Unavailable();
                }

                nodeInsertOutcome = await nodePostgreSQLConverter.InsertNodeRunSetupAsync(nodeRunSetup, nodeUser.UserId, nodeSettingResults.First(x => x.Key == "setups.maxPerAccount").Value, cancellationToken: cancellationToken);
            }
            else
            {
                nodeInsertOutcome = await nodePostgreSQLConverter.UpdateNodeRunSetupAsync(nodeRunSetup, nodeUser.UserId, cancellationToken: cancellationToken);
            }

            switch (nodeInsertOutcome)
            {
                case NodeInsertOutcome.Inserted:
                    break;

                case NodeInsertOutcome.Conflict:
                    return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "You already have a setup of this name.");

                case NodeInsertOutcome.LimitReached:
                    return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.QuotaExceeded, "You hold as many setups as an account may. Delete one first.");

                case NodeInsertOutcome.NotFound:
                    return NotFoundContent("There is no such setup.");

                default:
                    return Unavailable();
            }

            List<NodeRunSetupResult>? nodeRunSetupResults_Result = await StatesAsync(nodeUser, nodeRunSetup.Id, cancellationToken);

            return nodeRunSetupResults_Result?.FirstOrDefault() is NodeRunSetupResult nodeRunSetupResult
                ? Content(Core.Convert.ToSystem_String(nodeRunSetupResult)!, "application/json")
                : Unavailable();
        }

        /// <summary>
        /// What the request says a setup runs, checked as a run of it would be. The id and the name of the answer are not set.
        /// </summary>
        private async Task<(NodeRunSetup? NodeRunSetup, IActionResult? Refusal)> ContentAsync(NodeUser nodeUser, NodeRunSetupRequest nodeRunSetupRequest, CancellationToken cancellationToken)
        {
            string? packageName = null;
            string? workflowName = null;
            PackageTrust packageTrust = PackageTrust.System;
            string? version;
            string? parametersJson;
            NodeJobTarget nodeJobTarget;
            Guid? nodeId;
            Guid? lastJobId = null;
            Guid? lastWorkflowId = null;

            if (nodeRunSetupRequest.JobId is Guid jobId)
            {
                NodeJob? nodeJob = await nodePostgreSQLConverter.NodeJobAsync(jobId, nodeUser.UserId, cancellationToken: cancellationToken);
                if (nodeJob is null)
                {
                    return (null, NotFoundContent("There is no such job."));
                }

                NodePackage? nodePackage = await nodePostgreSQLConverter.NodePackageAsync(nodeJob.PackageId, nodeUser.UserId, cancellationToken: cancellationToken);
                if (nodePackage?.Manifest is not PackageManifest packageManifest)
                {
                    return (null, NotFoundContent("There is no such script."));
                }

                if (await nodePostgreSQLConverter.IsNodeJobOfWorkflowAsync(jobId, nodeUser.UserId, cancellationToken: cancellationToken) != false)
                {
                    return (null, Invalid("A step of a workflow cannot be saved. Save the workflow."));
                }

                (packageName, packageTrust, version, parametersJson, nodeJobTarget, nodeId, lastJobId) = (packageManifest.Name, packageManifest.Trust, packageManifest.Version, nodeJob.InputJson, nodeJob.Target, nodeJob.NodeId, jobId);
            }
            else if (nodeRunSetupRequest.WorkflowId is Guid workflowId)
            {
                NodeWorkflowDetailsResult? nodeWorkflowDetailsResult = await nodePostgreSQLConverter.NodeWorkflowDetailsResultAsync(workflowId, nodeUser.UserId, cancellationToken: cancellationToken);
                if (nodeWorkflowDetailsResult?.NodeWorkflow is not NodeWorkflowResult nodeWorkflowResult)
                {
                    return (null, NotFoundContent("There is no such workflow."));
                }

                // A trial is not the run a setup stands for.
                (workflowName, version, parametersJson, nodeJobTarget, nodeId, lastWorkflowId) = (nodeWorkflowResult.Name, nodeWorkflowResult.Version, nodeWorkflowDetailsResult.ParametersJson ?? "{}", nodeWorkflowResult.Target, nodeWorkflowResult.NodeId, nodeWorkflowResult.IsTrial ? null : workflowId);
            }
            else
            {
                nodeJobTarget = nodeRunSetupRequest.Target;
                nodeId = nodeRunSetupRequest.NodeId;
                if (nodeJobTarget == NodeJobTarget.Undefined || !Enum.IsDefined(nodeJobTarget) || (nodeJobTarget == NodeJobTarget.Node) != (nodeId is not null))
                {
                    return (null, Invalid("target must name a machine selection, and nodeId goes with the target Node only."));
                }

                parametersJson = string.IsNullOrWhiteSpace(nodeRunSetupRequest.ParametersJson) ? "{}" : nodeRunSetupRequest.ParametersJson;
                if (System.Text.Encoding.UTF8.GetByteCount(parametersJson) > DiGi.Node.Constants.Limit.InputJsonBytes || !parametersJson.IsPostgreSQLJson())
                {
                    return (null, Invalid("The parameters are not valid JSON or too large."));
                }

                string? parametersSchemaJson;
                if (nodeRunSetupRequest.PackageId is Guid packageId)
                {
                    NodePackage? nodePackage = await nodePostgreSQLConverter.NodePackageAsync(packageId, nodeUser.UserId, cancellationToken: cancellationToken);
                    if (nodePackage?.Manifest is not PackageManifest packageManifest)
                    {
                        return (null, NotFoundContent("There is no such script."));
                    }

                    if (nodePackage.DisabledAt is not null)
                    {
                        return (null, Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.PackageDisabled, "This version of the script is disabled."));
                    }

                    (packageName, packageTrust, version, parametersSchemaJson) = (packageManifest.Name, packageManifest.Trust, packageManifest.Version, packageManifest.ParametersJson);
                }
                else
                {
                    List<(NodeWorkflow NodeWorkflow, string Sha256, Dictionary<string, NodePackage> NodePackages)>? definitions = await nodePostgreSQLConverter.NodeWorkflowDefinitionsAsync(nodeServiceState, nodeAdminConfiguration, nodeServerStepQueue.NodeServerSteps.Select(x => x.PackageManifest), cancellationToken);
                    if (definitions is null)
                    {
                        return (null, Unavailable());
                    }

                    NodeWorkflow? nodeWorkflow = definitions.Find(x => x.NodeWorkflow.Name == nodeRunSetupRequest.Workflow && x.NodeWorkflow.Version == nodeRunSetupRequest.Version).NodeWorkflow;
                    if (nodeWorkflow is null)
                    {
                        return (null, NotFoundContent("There is no such workflow."));
                    }

                    (workflowName, version, parametersSchemaJson) = (nodeWorkflow.Name, nodeWorkflow.Version, nodeWorkflow.ParametersJson);
                }

                List<string> errors = DiGi.Node.Query.ParameterErrors(parametersJson, parametersSchemaJson);
                if (errors.Count != 0)
                {
                    return (null, Invalid(string.Join(" ", errors)));
                }

                if (nodeId is Guid nodeId_Machine)
                {
                    List<NodeUserMachineResult>? nodeUserMachineResults = await nodePostgreSQLConverter.NodeUserMachineResultsAsync(nodeUser.UserId, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
                    if (nodeUserMachineResults is null)
                    {
                        return (null, Unavailable());
                    }

                    if (!nodeUserMachineResults.Exists(x => x.Node.Id == nodeId_Machine))
                    {
                        return (null, NotFoundContent("There is no such machine."));
                    }
                }
            }

            bool isSharedDataWriter = await userDirectory!.IsSharedDataWriterAsync(nodeUser.UserId, cancellationToken: cancellationToken);

            return (new NodeRunSetup(Guid.Empty, null, packageName, workflowName, packageTrust, version, parametersJson, nodeJobTarget, nodeId, isSharedDataWriter, lastJobId, lastWorkflowId, default, default), null);
        }

        private async Task<List<NodeRunSetupResult>?> StatesAsync(NodeUser nodeUser, Guid? id, CancellationToken cancellationToken)
        {
            List<NodeRunSetupResult>? nodeRunSetupResults = await nodePostgreSQLConverter.NodeRunSetupResultsAsync(nodeUser.UserId, id, cancellationToken: cancellationToken);

            return nodeRunSetupResults is null
                ? null
                : await nodePostgreSQLConverter.NodeRunSetupStatesAsync(nodeUser, nodeRunSetupResults, nodeServiceState, nodeAdminConfiguration, nodeServerStepQueue.NodeServerSteps.Select(x => x.PackageManifest), userDirectory!, cancellationToken);
        }

        /// <summary>
        /// The user of a session, for the routes that change a setup: a token and the assistant cannot.
        /// </summary>
        private async Task<(NodeUser? NodeUser, IActionResult? Refusal)> OwnerAsync(CancellationToken cancellationToken)
        {
            if (userDirectory is null)
            {
                return (null, Unavailable());
            }

            (string? email, bool isUnavailable) = await Query.SessionUserEmailAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, Request.Headers.Authorization, cancellationToken);
            if (isUnavailable)
            {
                return (null, Unavailable());
            }

            NodeUserResult? nodeUserResult = email is null ? new NodeUserResult((NodeUser?)null) : await userDirectory.TryGetUserAsync(email, cancellationToken: cancellationToken);
            if (nodeUserResult is null)
            {
                return (null, Unavailable());
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return (null, Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to change your setups."));
            }

            return Query.NodeModelRefusal(Request.Headers) is NodeErrorContentResult nodeErrorContentResult_Model ? (null, nodeErrorContentResult_Model) : (nodeUser, null);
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
