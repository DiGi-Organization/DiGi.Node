using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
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
    /// The settings routes of a signed-in account (<c>node/user/settings</c>, 24 §6): the values that count for it with their ranges and its use of the limits, and the change of its own values.
    /// <para>Session only: a personal access token is refused, and so is a request with <c>X-DiGi-Subject: Assistant</c>, with 403 <c>NotForModels</c>, because a model could otherwise loosen its own limits (24 §6). The change needs a session its user signed in to with a password within the last hour (a fresh session).</para>
    /// </summary>
    [ApiController]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/user/settings")]
    public class NodeUserSettingsController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodeServiceState nodeServiceState;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeSettingCache nodeSettingCache;

        private readonly IUserDirectory? userDirectory;

        private readonly DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager;

        private readonly DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore;

        private readonly DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserSettingsController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeSettingCache">The settings for everybody, kept in memory.</param>
        /// <param name="userDirectory">The accounts of the platform; null on a host without the user extension.</param>
        /// <param name="securityKeyManager">The keys the user sessions are signed with; null on a host without the user extension.</param>
        /// <param name="tokenRevocationStore">The revoked user sessions; null on a host without the user extension.</param>
        /// <param name="sessionValidityStore">The time from which the sessions of an account are valid; null on a host without the user extension.</param>
        public NodeUserSettingsController(
            NodeServiceState nodeServiceState,
            NodePostgreSQLConverter nodePostgreSQLConverter,
            NodeSettingCache nodeSettingCache,
            IUserDirectory? userDirectory = null,
            DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager = null,
            DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore = null,
            DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore = null)
        {
            this.nodeServiceState = nodeServiceState;
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeSettingCache = nodeSettingCache;
            this.userDirectory = userDirectory;
            this.securityKeyManager = securityKeyManager;
            this.tokenRevocationStore = tokenRevocationStore;
            this.sessionValidityStore = sessionValidityStore;
        }

        /// <summary>
        /// Gives the settings as they count for the caller with the range of each, the value of each level and the use of the limits that are counted (24 §3, §6). It names no other account.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeSettingsResult"/>; 400 for an unknown subject header; 401 without a session, also with a personal access token; 403 <c>NotForModels</c> for the assistant; 503 when the service is off or the database does not answer.</returns>
        [HttpGet("", Name = $"{nameof(NodeUserSettingsController)}_{nameof(GetAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetAsync(CancellationToken cancellationToken = default)
        {
            NodeUserResult? nodeUserResult = await UserAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to see your settings.");
            }

            NodeErrorContentResult? nodeErrorContentResult = SubjectError() ?? await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(nodeUser.UserId, cancellationToken: cancellationToken);
            List<NodeSettingUsage>? nodeSettingUsages = await nodePostgreSQLConverter.NodeSettingUsagesAsync(nodeUser.UserId, cancellationToken: cancellationToken);
            if (nodeSettingResults is null || nodeSettingUsages is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            return Content(Core.Convert.ToSystem_String(new NodeSettingsResult(Query.NodeSettingResultsSettable(nodeSettingResults), nodeSettingUsages))!, "application/json");
        }

        /// <summary>
        /// Sets one of the caller's own values, or resets it with <c>Value: null</c> (24 §6). A user can only make a limit stricter than the one allowed for the account; a free choice has a range and nothing above it. A shorter retention starts after seven days (24 §7).
        /// </summary>
        /// <param name="jsonObject">The body, a <see cref="NodeUserSettingRequest"/>; its <c>Value</c> must be there, and <c>null</c> resets. A body that names another account is refused.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with the <see cref="NodeSettingResult"/> as it counts now for the caller; 400 for an invalid body or a value outside the range (naming it); 401 without a session, also with a personal access token; 403 for the assistant (<c>NotForModels</c>), a session that is not fresh, a key the user may not set, another account's value or a looser limit; 404 for an unknown setting; 409 for values that would disagree (naming both); 503 when the service is off or the database does not answer.</returns>
        [HttpPost("", Name = $"{nameof(NodeUserSettingsController)}_{nameof(PostAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status403Forbidden)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> PostAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            NodeUserResult? nodeUserResult = await UserAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to change your settings.");
            }

            NodeErrorContentResult? nodeErrorContentResult = SubjectError();
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            (System.Security.Claims.ClaimsPrincipal? claimsPrincipal, bool isUnavailable) = await Query.UserPrincipalAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, Request.Headers.Authorization, cancellationToken);
            if (isUnavailable)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            if (!DiGi.WebAPI.Query.IsSessionFresh(claimsPrincipal))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.SessionNotFresh, "Sign in with your password to change a setting.");
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeUserSettingRequest));
            if (jsonObject is null || jsonObject_Request is null || !jsonObject.ContainsKey(nameof(NodeUserSettingRequest.Value)) || string.IsNullOrWhiteSpace(jsonObject_Request[nameof(NodeUserSettingRequest.Key)]?.GetValue<string>()))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"The body must hold {nameof(NodeUserSettingRequest.Key)} and {nameof(NodeUserSettingRequest.Value)} (a whole number, or null to reset).");
            }

            // There is no way to name another account in this request; a body that tries is refused, not ignored.
            if (jsonObject.Any(x => string.Equals(x.Key, "UserId", StringComparison.OrdinalIgnoreCase) || string.Equals(x.Key, "Email", StringComparison.OrdinalIgnoreCase)))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "You can only change your own values.");
            }

            NodeUserSettingRequest nodeUserSettingRequest = new(jsonObject_Request);

            NodeSettingDefinition? nodeSettingDefinition = DiGi.Node.Query.NodeSettingDefinition(nodeUserSettingRequest.Key);
            if (nodeSettingDefinition is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such setting.");
            }

            if (nodeSettingDefinition.NodeSettingSources?.Contains(NodeSettingSource.User) != true)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"{nodeSettingDefinition.Key} is not a setting you can change.");
            }

            NodeSettingChangeResult nodeSettingChangeResult = await nodePostgreSQLConverter.SetNodeSettingAsync(nodeSettingDefinition.Key, NodeSettingSource.User, nodeUser, nodeUserSettingRequest.Value, null, cancellationToken: cancellationToken);
            nodeErrorContentResult = Create.NodeSettingErrorContentResult(nodeSettingDefinition, NodeSettingSource.User, nodeSettingChangeResult);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            // A lower limit of the user counts at once, not after the next renewal.
            await nodeSettingCache.RenewAsync(nodePostgreSQLConverter, cancellationToken);

            List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(nodeUser.UserId, cancellationToken: cancellationToken);
            NodeSettingResult? nodeSettingResult = nodeSettingResults?.Find(x => string.Equals(x.Key, nodeSettingDefinition.Key, StringComparison.Ordinal));
            if (nodeSettingResult is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            return Content(Core.Convert.ToSystem_String(nodeSettingResult)!, "application/json");
        }

        /// <summary>
        /// Resolves the caller of a route of this controller from the user session, failing closed (04 §6). A personal access token is not a session and finds no account.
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
        /// Checks the subject header: these routes are closed to models (24 §6), so the assistant is refused, and a value this service does not know is not guessed.
        /// </summary>
        /// <returns>The refusal, or null for a request without the header.</returns>
        private NodeErrorContentResult? SubjectError()
        {
            string? subject = Request.Headers[DiGi.Node.Constants.HeaderName.Subject];
            if (string.IsNullOrWhiteSpace(subject))
            {
                return null;
            }

            return string.Equals(subject.Trim(), DiGi.Node.Constants.HeaderName.SubjectAssistant, StringComparison.OrdinalIgnoreCase)
                ? Create.NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.NotForModels, "A model cannot read or change these settings.")
                : Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"The header {DiGi.Node.Constants.HeaderName.Subject} holds an unknown value.");
        }
    }
}
