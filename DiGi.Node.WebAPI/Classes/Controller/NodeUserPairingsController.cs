using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The approval page of a pairing (<c>node/user/pairings</c>, 04 §2): the signed-in user looks a code up and approves it, which creates the machine.
    /// <para>Session only - a personal access token is refused - and the approval needs a session its user signed in to with a password within the last hour (a fresh session, D53). The relay posts it as JSON, so it inherits the JSON-only CSRF defence.</para>
    /// </summary>
    [ApiController]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/user/pairings")]
    public class NodeUserPairingsController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodeServiceState nodeServiceState;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodePairingLimiter nodePairingLimiter;

        private readonly NodeHeartbeatSignal nodeHeartbeatSignal;

        private readonly IUserDirectory? userDirectory;

        private readonly DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager;

        private readonly DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore;

        private readonly DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore;

        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserPairingsController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodePairingLimiter">The counters of the pairing limits.</param>
        /// <param name="nodeHeartbeatSignal">The signal that wakes a held heartbeat.</param>
        /// <param name="userDirectory">The accounts of the platform; null on a host without the user extension.</param>
        /// <param name="securityKeyManager">The keys the user sessions are signed with; null on a host without the user extension.</param>
        /// <param name="tokenRevocationStore">The revoked user sessions; null on a host without the user extension.</param>
        /// <param name="sessionValidityStore">The time from which the sessions of an account are valid; null on a host without the user extension.</param>
        /// <param name="timeProvider">The clock.</param>
        public NodeUserPairingsController(
            NodeServiceState nodeServiceState,
            NodePostgreSQLConverter nodePostgreSQLConverter,
            NodePairingLimiter nodePairingLimiter,
            NodeHeartbeatSignal nodeHeartbeatSignal,
            IUserDirectory? userDirectory = null,
            DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager = null,
            DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore = null,
            DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore = null,
            TimeProvider? timeProvider = null)
        {
            this.nodeServiceState = nodeServiceState;
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodePairingLimiter = nodePairingLimiter;
            this.nodeHeartbeatSignal = nodeHeartbeatSignal;
            this.userDirectory = userDirectory;
            this.securityKeyManager = securityKeyManager;
            this.tokenRevocationStore = tokenRevocationStore;
            this.sessionValidityStore = sessionValidityStore;
            this.timeProvider = timeProvider ?? TimeProvider.System;
        }

        /// <summary>
        /// Shows the waiting pairing behind a user code: the machine name, the operating system and the country of the requesting address, so the user can answer "Is this your machine?" (04 §2.1 rule 2).
        /// </summary>
        /// <param name="userCode">The code shown in the tray, with or without its display hyphen.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodePairingLookupResult"/>; 400 without a code; 401 without a session; 404 for an unknown, expired or already used code; 503 when the service is off or the database does not answer.</returns>
        [HttpGet("", Name = $"{nameof(NodeUserPairingsController)}_{nameof(LookupAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> LookupAsync([FromQuery] string? userCode, CancellationToken cancellationToken = default)
        {
            NodeUserResult? nodeUserResult = await UserAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to look a pairing up.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            string? codeKey = Query.UserCodeKey(userCode);
            if (codeKey is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "userCode must hold the eight characters of a pairing code.");
            }

            if (nodePairingLimiter.IsCodeInvalid(codeKey))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such pairing.");
            }

            NodePairing? nodePairing = await nodePostgreSQLConverter.NodePairingByUserCodeAsync(codeKey, cancellationToken: cancellationToken);
            if (nodePairing is null || nodePairing.NodeId is not null || nodePairing.ApprovedUserId is not null || nodePairing.ExpiresAt is not DateTimeOffset expiresAt || expiresAt <= timeProvider.GetUtcNow())
            {
                nodePairingLimiter.RecordCodeFailure(codeKey);
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such pairing.");
            }

            return Content(Core.Convert.ToSystem_String(new NodePairingLookupResult(nodePairing.MachineName, nodePairing.OsVersion, nodePairing.RequestIpCountry))!, "application/json");
        }

        /// <summary>
        /// Approves a pairing for the signed-in account and creates the machine (04 §2), optionally taking the place of one of the account's machines (D118).
        /// </summary>
        /// <param name="jsonObject">The body, a <see cref="NodePairingApproveRequest"/> (D1).</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeIdResult"/>; 400 for an invalid body; 401 without a session; 403 for a session that is not fresh; 404 for an unknown code or a machine of another account; 409 at the machine limit or with a key that is taken; 429 in a lockout; 503 when the service is off or the database does not answer.</returns>
        [HttpPost("approve", Name = $"{nameof(NodeUserPairingsController)}_{nameof(ApproveAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status429TooManyRequests)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> ApproveAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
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
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to approve a pairing.");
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
                return Create.NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.SessionNotFresh, "Sign in with your password to approve a pairing.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            // The attempt is taken before the work, so approvals sent at the same time cannot all pass the lockout.
            TimeSpan? lockout = nodePairingLimiter.ReserveApproval(nodeUser.UserId);
            if (lockout is not null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status429TooManyRequests, DiGi.Node.Constants.NodeErrorCode.RateLimited, "Too many failed approvals. Try again later.", retryAfterSeconds: Math.Max(1, (int)lockout.Value.TotalSeconds));
            }

            try
            {
                return await ApproveReservedAsync(nodeUser, jsonObject, cancellationToken);
            }
            finally
            {
                nodePairingLimiter.ReleaseApproval(nodeUser.UserId);
            }
        }

        /// <summary>
        /// The approval itself, run while one attempt of the account is taken.
        /// </summary>
        /// <param name="nodeUser">The account that approves.</param>
        /// <param name="jsonObject">The body of the request.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer of <see cref="ApproveAsync"/>.</returns>
        private async Task<IActionResult> ApproveReservedAsync(NodeUser nodeUser, JsonObject? jsonObject, CancellationToken cancellationToken)
        {
            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodePairingApproveRequest));
            if (jsonObject_Request is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body does not match the request.");
            }

            NodePairingApproveRequest nodePairingApproveRequest = new(jsonObject_Request);
            if (nodePairingApproveRequest.Name is not null && (nodePairingApproveRequest.Name.Length == 0 || nodePairingApproveRequest.Name.Length > 100 || Query.HasControlCharacters(nodePairingApproveRequest.Name)))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "name must hold 1 to 100 characters without control characters.");
            }

            string? codeKey = Query.UserCodeKey(nodePairingApproveRequest.UserCode);
            if (codeKey is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "userCode must hold the eight characters of a pairing code.");
            }

            if (nodePairingLimiter.IsCodeInvalid(codeKey))
            {
                return await RefuseApprovalAsync(nodeUser, codeKey, cancellationToken);
            }

            NodePairing? nodePairing = await nodePostgreSQLConverter.NodePairingByUserCodeAsync(codeKey, cancellationToken: cancellationToken);
            if (nodePairing is null || nodePairing.NodeId is not null || nodePairing.ApprovedUserId is not null || nodePairing.ExpiresAt is not DateTimeOffset expiresAt || expiresAt <= timeProvider.GetUtcNow())
            {
                return await RefuseApprovalAsync(nodeUser, codeKey, cancellationToken);
            }

            NodeApproveResult nodeApproveResult = await nodePostgreSQLConverter.ApproveNodePairingAsync(nodePairing, nodeUser, nodePairingApproveRequest.Name, nodePairingApproveRequest.ReplaceNodeId, cancellationToken: cancellationToken);
            switch (nodeApproveResult.Outcome)
            {
                case NodeApproveOutcome.Approved:
                    // A held heartbeat of the replaced machine gets its 401 now.
                    if (nodePairingApproveRequest.ReplaceNodeId is Guid replaceNodeId)
                    {
                        nodeHeartbeatSignal.Wake(replaceNodeId);
                    }

                    return Content(Core.Convert.ToSystem_String(new NodeIdResult(nodeApproveResult.NodeId!.Value))!, "application/json");

                case NodeApproveOutcome.LimitReached:
                    return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "The account has the maximum number of machines. Remove one first, or replace one.");

                case NodeApproveOutcome.KeyTaken:
                    return Create.NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, "The key of that machine is already registered.");

                case NodeApproveOutcome.Invalid:
                    return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The pairing cannot be approved.");

                case NodeApproveOutcome.Unavailable:
                    return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);

                default:
                    // Unknown code, expired code, or a machine to replace that is not the caller's: all one 404
                    // (04 §2.2), and a failed approval counts towards the lockout.
                    return await RefuseApprovalAsync(nodeUser, codeKey, cancellationToken);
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

        /// <summary>
        /// Answers a failed approval: the code and the account are counted, and a lockout reached now raises its Security event before the 429 (04 §8).
        /// </summary>
        /// <param name="nodeUser">The account that tried to approve.</param>
        /// <param name="codeKey">The pairing code as typed, normalized.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>404 while the account may still approve, 429 from the failure that locked it out.</returns>
        private async Task<IActionResult> RefuseApprovalAsync(NodeUser nodeUser, string codeKey, CancellationToken cancellationToken)
        {
            nodePairingLimiter.RecordCodeFailure(codeKey);
            bool locked = nodePairingLimiter.RecordApprovalFailure(nodeUser.UserId);
            if (!locked)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such pairing.");
            }

            await nodePostgreSQLConverter.InsertNodeEventAsync(nodeUser, NodeEventType.PairingLocked, NodeEventSeverity.Security, NodeEventActor.System, new JsonObject { ["failedApprovals"] = DiGi.Node.Constants.Limit.PairingApprovalsPerAccountPerHour }, cancellationToken: cancellationToken);
            return Create.NodeErrorContentResult(StatusCodes.Status429TooManyRequests, DiGi.Node.Constants.NodeErrorCode.RateLimited, "Too many failed approvals. Try again later.", retryAfterSeconds: (int)DiGi.Node.Constants.Duration.PairingApprovalLockout.TotalSeconds);
        }
    }
}
