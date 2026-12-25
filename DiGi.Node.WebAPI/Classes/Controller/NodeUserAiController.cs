using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// What the AI models of an account may do with its machines, and the switch that pauses all of them (<c>node/user/ai</c>, 19 §6 and §7).
    /// <para>Session only: a personal access token is refused, and so is a request with <c>X-DiGi-Subject</c>, with 403 <c>NotForModels</c>, because a model must not change its own permissions. A change that allows more needs a session its user signed in to with a password within the last hour (a fresh session).</para>
    /// </summary>
    [ApiController]
    [NodeDatabaseExceptionFilter]
    [Route("node/user/ai")]
    public class NodeUserAiController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodeServiceState nodeServiceState;
        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;
        private readonly NodeHeartbeatSignal nodeHeartbeatSignal;
        private readonly IUserDirectory? userDirectory;
        private readonly DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager;
        private readonly DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore;
        private readonly DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserAiController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The state of the node service.</param>
        /// <param name="nodePostgreSQLConverter">The node database.</param>
        /// <param name="nodeHeartbeatSignal">The signal that wakes the machines.</param>
        /// <param name="userDirectory">The user directory; null on a host without the user extension.</param>
        /// <param name="securityKeyManager">The user extension's security key manager; null on a host without it.</param>
        /// <param name="tokenRevocationStore">The user extension's token revocation store; null on a host without it.</param>
        /// <param name="sessionValidityStore">The user extension's store of the time from which sessions are valid; null on a host without it.</param>
        public NodeUserAiController(
            NodeServiceState nodeServiceState,
            NodePostgreSQLConverter nodePostgreSQLConverter,
            NodeHeartbeatSignal nodeHeartbeatSignal,
            IUserDirectory? userDirectory = null,
            DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager = null,
            DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore = null,
            DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore = null)
        {
            this.nodeServiceState = nodeServiceState;
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeHeartbeatSignal = nodeHeartbeatSignal;
            this.userDirectory = userDirectory;
            this.securityKeyManager = securityKeyManager;
            this.tokenRevocationStore = tokenRevocationStore;
            this.sessionValidityStore = sessionValidityStore;
        }

        /// <summary>
        /// Gives the pause switch, the number of jobs AI models started, and the permissions of the Assistant and of every token that can start runs.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeAiPermissionsResult"/>; 401 without a session, also with a personal access token; 403 <c>NotForModels</c>; 503 when the service is off or the database does not answer.</returns>
        [HttpGet("permissions", Name = $"{nameof(NodeUserAiController)}_{nameof(GetPermissionsAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetPermissionsAsync(CancellationToken cancellationToken = default)
        {
            (NodeUser? nodeUser, NodeErrorContentResult? nodeErrorContentResult) = await CallerAsync(cancellationToken);
            if (nodeUser is null)
            {
                return nodeErrorContentResult!;
            }

            return await PermissionsAsync(nodeUser, cancellationToken);
        }

        /// <summary>
        /// Stores the permissions of one subject: the Assistant, or a token that can start runs (19 §3, §4).
        /// </summary>
        /// <param name="jsonObject">The body, a <see cref="NodeAiPermissionRequest"/>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeAiPermissionsResult"/>; 400 for settings that allow what cannot be allowed or raise a limit above the account's; 401 without a session; 403 <c>NotForModels</c> or <c>SessionNotFresh</c>; 404 for a token or a machine that is not the account's; 503.</returns>
        [HttpPost("permissions", Name = $"{nameof(NodeUserAiController)}_{nameof(PostPermissionsAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> PostPermissionsAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            (NodeUser? nodeUser, NodeErrorContentResult? nodeErrorContentResult) = await CallerAsync(cancellationToken);
            if (nodeUser is null)
            {
                return nodeErrorContentResult!;
            }

            if (!Request.HasJsonContentType())
            {
                return Invalid("The body must be JSON.");
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeAiPermissionRequest));
            if (jsonObject_Request is null)
            {
                return Invalid("The body does not match the request.");
            }

            NodeAiPermissionRequest nodeAiPermissionRequest = new(jsonObject_Request);

            string? tokenName = null;
            if (nodeAiPermissionRequest.Subject == NodePermissionSubject.AccessToken)
            {
                List<NodeAccessToken>? nodeAccessTokens = await userDirectory!.NodeAccessTokensAsync(nodeUser.UserId, cancellationToken: cancellationToken);
                if (nodeAccessTokens is null)
                {
                    return Create.NodeAiOutcomeContentResult(NodeAiOutcome.Undefined)!;
                }

                if (nodeAccessTokens.Find(x => x.Id == nodeAiPermissionRequest.AccessTokenId && x.Scope == DiGi.WebAPI.Constants.AccessTokenScope.NodeRun) is not NodeAccessToken nodeAccessToken)
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such token.");
                }

                tokenName = nodeAccessToken.Name;
            }

            (System.Security.Claims.ClaimsPrincipal? claimsPrincipal, bool isUnavailable) = await Query.UserPrincipalAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, Request.Headers.Authorization, cancellationToken);
            if (isUnavailable)
            {
                return Create.NodeAiOutcomeContentResult(NodeAiOutcome.Undefined)!;
            }

            (NodeAiOutcome nodeAiOutcome, string? error, List<Guid> nodeIds) = await nodePostgreSQLConverter.SetNodeAiPermissionAsync(nodeUser, nodeAiPermissionRequest.Subject, nodeAiPermissionRequest.AccessTokenId, tokenName, nodeAiPermissionRequest.Settings, DiGi.WebAPI.Query.IsSessionFresh(claimsPrincipal), nodeAiPermissionRequest.CancelJobs, cancellationToken: cancellationToken);
            if (Create.NodeAiOutcomeContentResult(nodeAiOutcome, error) is NodeErrorContentResult nodeErrorContentResult_Outcome)
            {
                return nodeErrorContentResult_Outcome;
            }

            Wake(nodeIds);

            return await PermissionsAsync(nodeUser, cancellationToken);
        }

        /// <summary>
        /// Pauses or resumes all AI models of the account (19 §3). Pausing ends the waiting requests; jobs that already exist go on unless they are to be cancelled.
        /// </summary>
        /// <param name="jsonObject">The body, a <see cref="NodeAiPauseRequest"/>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeAiPermissionsResult"/>; 400; 401 without a session; 403 <c>NotForModels</c>, or <c>SessionNotFresh</c> for a resume; 503.</returns>
        [HttpPost("pause", Name = $"{nameof(NodeUserAiController)}_{nameof(PauseAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> PauseAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            (NodeUser? nodeUser, NodeErrorContentResult? nodeErrorContentResult) = await CallerAsync(cancellationToken);
            if (nodeUser is null)
            {
                return nodeErrorContentResult!;
            }

            if (!Request.HasJsonContentType())
            {
                return Invalid("The body must be JSON.");
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeAiPauseRequest));
            if (jsonObject_Request is null)
            {
                return Invalid("The body does not match the request.");
            }

            NodeAiPauseRequest nodeAiPauseRequest = new(jsonObject_Request);
            if (nodeAiPauseRequest.Paused is not bool isPaused)
            {
                return Invalid("paused is required.");
            }

            (System.Security.Claims.ClaimsPrincipal? claimsPrincipal, bool isUnavailable) = await Query.UserPrincipalAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, Request.Headers.Authorization, cancellationToken);
            if (isUnavailable)
            {
                return Create.NodeAiOutcomeContentResult(NodeAiOutcome.Undefined)!;
            }

            (NodeAiOutcome nodeAiOutcome, List<Guid> nodeIds) = await nodePostgreSQLConverter.SetNodeAiPauseAsync(nodeUser.UserId, isPaused, nodeAiPauseRequest.CancelJobs, DiGi.WebAPI.Query.IsSessionFresh(claimsPrincipal), cancellationToken: cancellationToken);
            if (Create.NodeAiOutcomeContentResult(nodeAiOutcome) is NodeErrorContentResult nodeErrorContentResult_Outcome)
            {
                return nodeErrorContentResult_Outcome;
            }

            Wake(nodeIds);

            return await PermissionsAsync(nodeUser, cancellationToken);
        }

        private static NodeErrorContentResult Invalid(string message)
        {
            return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, message);
        }

        private async Task<(NodeUser? NodeUser, NodeErrorContentResult? NodeErrorContentResult)> CallerAsync(CancellationToken cancellationToken)
        {
            NodeUserResult? nodeUserResult = null;
            if (userDirectory is not null)
            {
                (string? email, bool isUnavailable) = await Query.SessionUserEmailAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, Request.Headers.Authorization, cancellationToken);
                if (!isUnavailable)
                {
                    nodeUserResult = email is null ? new NodeUserResult((NodeUser?)null) : await userDirectory.TryGetUserAsync(email, cancellationToken: cancellationToken);
                }
            }

            if (nodeUserResult is null)
            {
                return (null, Create.NodeAiOutcomeContentResult(NodeAiOutcome.Undefined));
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return (null, Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to see what AI models may do."));
            }

            if (Query.NodeModelRefusal(Request.Headers) is NodeErrorContentResult nodeErrorContentResult_Model)
            {
                return (null, nodeErrorContentResult_Model);
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);

            return nodeErrorContentResult is null ? (nodeUser, null) : (null, nodeErrorContentResult);
        }

        private async Task<IActionResult> PermissionsAsync(NodeUser nodeUser, CancellationToken cancellationToken)
        {
            bool? isPaused = await nodePostgreSQLConverter.IsNodeAiPausedAsync(nodeUser.UserId, cancellationToken: cancellationToken);
            (int Queued, int Running)? counts = await nodePostgreSQLConverter.NodeAiJobCountsAsync(nodeUser.UserId, cancellationToken: cancellationToken);
            List<NodeAccessToken>? nodeAccessTokens = await userDirectory!.NodeAccessTokensAsync(nodeUser.UserId, cancellationToken: cancellationToken);
            (NodePermissionSettings? Settings, DateTimeOffset? UpdatedAt)? assistant = await nodePostgreSQLConverter.NodeAiPermissionAsync(nodeUser.UserId, NodePermissionSubject.Assistant, null, cancellationToken: cancellationToken);
            if (isPaused is null || counts is null || nodeAccessTokens is null || assistant is null)
            {
                return Create.NodeAiOutcomeContentResult(NodeAiOutcome.Undefined)!;
            }

            List<NodeAiSubject> nodeAiSubjects = [new NodeAiSubject(NodePermissionSubject.Assistant, null, null, assistant.Value.Settings, assistant.Value.UpdatedAt)];
            foreach (NodeAccessToken nodeAccessToken in nodeAccessTokens)
            {
                // A token for reading only has no permissions: its scope lets it change nothing.
                if (nodeAccessToken.Scope != DiGi.WebAPI.Constants.AccessTokenScope.NodeRun)
                {
                    continue;
                }

                (NodePermissionSettings? Settings, DateTimeOffset? UpdatedAt)? token = await nodePostgreSQLConverter.NodeAiPermissionAsync(nodeUser.UserId, NodePermissionSubject.AccessToken, nodeAccessToken.Id, cancellationToken: cancellationToken);
                if (token is null)
                {
                    return Create.NodeAiOutcomeContentResult(NodeAiOutcome.Undefined)!;
                }

                nodeAiSubjects.Add(new NodeAiSubject(NodePermissionSubject.AccessToken, nodeAccessToken.Id, nodeAccessToken.Name, token.Value.Settings, token.Value.UpdatedAt));
            }

            return Content(Core.Convert.ToSystem_String(new NodeAiPermissionsResult(isPaused.Value, counts.Value.Queued, counts.Value.Running, nodeAiSubjects))!, "application/json");
        }

        private void Wake(List<Guid> nodeIds)
        {
            // The machine that holds a cancelled job learns it at once instead of at its next poll.
            foreach (Guid nodeId in nodeIds)
            {
                nodeHeartbeatSignal.Wake(nodeId);
            }
        }
    }
}
