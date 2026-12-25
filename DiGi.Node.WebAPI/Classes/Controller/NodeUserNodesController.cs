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
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The machines of a signed-in account (<c>node/user/nodes</c>, 04 §2.3, D53, D58): removing one, choosing the account's default machine and clearing its dispute mark (07 §6).
    /// <para>Session only - a personal access token is refused - and removing a machine or clearing its mark needs a session its user signed in to with a password within the last hour (D53). A machine of another account answers 404, never 403 (04 §1).</para>
    /// </summary>
    [ApiController]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/user/nodes")]
    public class NodeUserNodesController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodeServiceState nodeServiceState;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeHeartbeatSignal nodeHeartbeatSignal;

        private readonly IUserDirectory? userDirectory;

        private readonly DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager;

        private readonly DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore;

        private readonly DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserNodesController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeHeartbeatSignal">The signal that wakes a held heartbeat.</param>
        /// <param name="userDirectory">The accounts of the platform; null on a host without the user extension.</param>
        /// <param name="securityKeyManager">The keys the user sessions are signed with; null on a host without the user extension.</param>
        /// <param name="tokenRevocationStore">The revoked user sessions; null on a host without the user extension.</param>
        /// <param name="sessionValidityStore">The time from which the sessions of an account are valid; null on a host without the user extension.</param>
        public NodeUserNodesController(NodeServiceState nodeServiceState, NodePostgreSQLConverter nodePostgreSQLConverter, NodeHeartbeatSignal nodeHeartbeatSignal, IUserDirectory? userDirectory = null, DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager = null, DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore = null, DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore = null)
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
        /// Removes a machine of the caller (04 §2.3): it is revoked, every grant on it ends, the queued and running jobs that name it are cancelled with reason <c>NodeDeleted</c>, and its next request gets 401. Jobs with a wider target stay queued for other machines. A repeat answers 200.
        /// </summary>
        /// <param name="id">The machine.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeIdResult"/>; 400 without an id; 401 without a session; 403 for a session that is not fresh; 404 for a machine the caller does not own; 503 when the service is off or the database does not answer.</returns>
        [HttpDelete("", Name = $"{nameof(NodeUserNodesController)}_{nameof(DeleteAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> DeleteAsync([FromQuery] Guid id, CancellationToken cancellationToken = default)
        {
            NodeUserResult? nodeUserResult = await UserAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to remove a machine.");
            }

            if (Query.NodeModelRefusal(Request.Headers) is NodeErrorContentResult nodeErrorContentResult_Model)
            {
                return nodeErrorContentResult_Model;
            }

            (System.Security.Claims.ClaimsPrincipal? claimsPrincipal, bool isUnavailable) = await Query.UserPrincipalAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, Request.Headers.Authorization, cancellationToken);
            if (isUnavailable)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (!DiGi.WebAPI.Query.IsSessionFresh(claimsPrincipal))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.SessionNotFresh, "Sign in with your password to remove a machine.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            if (id == Guid.Empty)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "id is required.");
            }

            // Any owner of the machine may remove it (15 §2); to everybody else it is not there.
            List<int>? ownerUserIds = await nodePostgreSQLConverter.NodeOwnerUserIdsAsync(id, cancellationToken: cancellationToken);
            if (ownerUserIds is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (!ownerUserIds.Contains(nodeUser.UserId))
            {
                // The removal ends the grant of its owner, so a repeat of it finds no active one and still answers 200.
                bool? removed = await nodePostgreSQLConverter.IsNodeRemovedFromOwnerAsync(id, nodeUser.UserId, cancellationToken: cancellationToken);
                if (removed is null)
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
                }

                if (!removed.Value)
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such machine.");
                }
            }

            bool? revoked = await nodePostgreSQLConverter.RevokeNodeAsync(id, NodeEventType.NodeRemoved, NodeEventSeverity.Security, NodeEventActor.User, NodeJobReason.NodeDeleted, cancellationToken: cancellationToken);
            if (revoked is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (!revoked.Value)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such machine.");
            }

            // A held heartbeat of the removed machine gets its 401 now.
            nodeHeartbeatSignal.Wake(id);

            return Content(Core.Convert.ToSystem_String(new NodeIdResult(id))!, "application/json");
        }

        /// <summary>
        /// Makes a machine the default machine of the caller, or stops (D58): the default machine comes first when a job that names no machine is given out. Setting one clears the account's previous default in the same transaction.
        /// </summary>
        /// <param name="id">The machine.</param>
        /// <param name="jsonObject">The body, a <see cref="NodeDefaultRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeIdResult"/>; 400 for an invalid body; 401 without a session; 404 for a machine the caller has no grant on; 503 when the service is off or the database does not answer.</returns>
        [HttpPost("{id:guid}/default", Name = $"{nameof(NodeUserNodesController)}_{nameof(SetDefaultAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> SetDefaultAsync(Guid id, [FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            NodeUserResult? nodeUserResult = await UserAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to change the default machine.");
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

            if (id == Guid.Empty)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "id is required.");
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeDefaultRequest));
            if (jsonObject_Request is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body does not match the request.");
            }

            NodeDefaultRequest nodeDefaultRequest = new(jsonObject_Request);

            bool? changed = await nodePostgreSQLConverter.SetNodeDefaultAsync(id, nodeUser.UserId, nodeDefaultRequest.IsDefault, cancellationToken: cancellationToken);
            if (changed is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (!changed.Value)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such machine.");
            }

            return Content(Core.Convert.ToSystem_String(new NodeIdResult(id))!, "application/json");
        }

        /// <summary>
        /// Clears the dispute mark of a machine of the caller and tells its owners (07 §6): the machine is chosen again by "any of my machines" and "any machine I can use". A machine without a mark answers 200 and nobody is told. The third mark within 30 days only the operator can clear.
        /// </summary>
        /// <param name="id">The machine.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeIdResult"/>; 400 for a body that is not JSON or without an id; 401 without a session; 403 for a session that is not fresh; 404 for a machine the caller does not own; 409 for a mark only the operator can clear; 503 when the service is off or the database does not answer.</returns>
        [HttpPost("{id:guid}/dispute/clear", Name = $"{nameof(NodeUserNodesController)}_{nameof(ClearDisputeAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> ClearDisputeAsync([FromRoute] Guid id, CancellationToken cancellationToken = default)
        {
            // Nothing is read from the body; the content type alone keeps a form of another site out.
            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            NodeUserResult? nodeUserResult = await UserAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to clear a dispute mark.");
            }

            if (Query.NodeModelRefusal(Request.Headers) is NodeErrorContentResult nodeErrorContentResult_Model)
            {
                return nodeErrorContentResult_Model;
            }

            (System.Security.Claims.ClaimsPrincipal? claimsPrincipal, bool isUnavailable) = await Query.UserPrincipalAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, Request.Headers.Authorization, cancellationToken);
            if (isUnavailable)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (!DiGi.WebAPI.Query.IsSessionFresh(claimsPrincipal))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.SessionNotFresh, "Sign in with your password to clear a dispute mark.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            if (id == Guid.Empty)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "id is required.");
            }

            NodeTransitionOutcome nodeTransitionOutcome = await nodePostgreSQLConverter.ClearNodeDisputeByOwnerAsync(id, nodeUser.UserId, cancellationToken: cancellationToken);
            switch (nodeTransitionOutcome)
            {
                case NodeTransitionOutcome.Done:
                    // The machine may take jobs for any machine again, so a held heartbeat looks now.
                    nodeHeartbeatSignal.Wake(id);
                    return Content(Core.Convert.ToSystem_String(new NodeIdResult(id))!, "application/json");

                case NodeTransitionOutcome.Repeated:
                    return Content(Core.Convert.ToSystem_String(new NodeIdResult(id))!, "application/json");

                case NodeTransitionOutcome.NotFound:
                    return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such machine.");

                case NodeTransitionOutcome.Conflict:
                    return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, $"The machine was marked more than {DiGi.Node.Constants.Limit.OwnerClearableDisputes} times within {DiGi.Node.Constants.Duration.DisputeWindow.TotalDays:0} days; only the operator can clear this mark.");

                default:
                    return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }
        }

        /// <summary>
        /// Resolves the caller of a route of this controller from the user session, failing closed (04 §6).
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
