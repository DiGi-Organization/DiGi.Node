using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The settings routes of the operator (<c>node/admin/settings</c>, 24 §6): the list with the values for everybody and, for one account, its values, and the change of one value.
    /// <para>Operator only: the <c>key</c> header of <c>NodeAdmin.json</c> decides, and a user session, a personal access token or a machine session opens nothing here. They work while the node features are off or stopped, because the operator needs them then.</para>
    /// </summary>
    [ApiController]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/admin/settings")]
    public class NodeAdminSettingsController : DiGi.WebAPI.Classes.WebAPIController
    {
        private const int ReasonMaximumLength = 500;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeAdminConfiguration nodeAdminConfiguration;

        private readonly NodeSettingCache nodeSettingCache;

        private readonly IUserDirectory? userDirectory;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminSettingsController"/> class.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeAdminConfiguration">The key of the operator routes.</param>
        /// <param name="nodeSettingCache">The settings for everybody, kept in memory.</param>
        /// <param name="userDirectory">The accounts of the platform; null on a host without the user extension.</param>
        public NodeAdminSettingsController(
            NodePostgreSQLConverter nodePostgreSQLConverter,
            NodeAdminConfiguration nodeAdminConfiguration,
            NodeSettingCache nodeSettingCache,
            IUserDirectory? userDirectory = null)
        {
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeAdminConfiguration = nodeAdminConfiguration;
            this.nodeSettingCache = nodeSettingCache;
            this.userDirectory = userDirectory;
        }

        /// <summary>
        /// Lists every setting that a route can change, with its default, its range and the value for everybody and, with <paramref name="userId"/>, the values for that account and what it uses (24 §6).
        /// </summary>
        /// <param name="userId">The account whose values are wanted, or nothing for the values for everybody.</param>
        /// <param name="key">The operator key, in the header <c>key</c>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeSettingsResult"/>; 401 without the operator key; 404 for an account that does not exist; 503 when the database or the accounts do not answer.</returns>
        [HttpGet("", Name = $"{nameof(NodeAdminSettingsController)}_{nameof(GetAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetAsync([FromQuery] int? userId = null, [FromHeader(Name = "key")] string? key = null, CancellationToken cancellationToken = default)
        {
            if (!nodeAdminConfiguration.IsAuthorized(key))
            {
                return Denied();
            }

            NodeUser? nodeUser = null;
            if (userId is not null)
            {
                (nodeUser, NodeErrorContentResult? nodeErrorContentResult_User) = await AccountAsync(userId.Value, cancellationToken);
                if (nodeErrorContentResult_User is not null)
                {
                    return nodeErrorContentResult_User;
                }
            }

            List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(nodeUser?.UserId, cancellationToken: cancellationToken);
            List<NodeSettingUsage>? nodeSettingUsages = nodeUser is null ? [] : await nodePostgreSQLConverter.NodeSettingUsagesAsync(nodeUser.UserId, cancellationToken: cancellationToken);
            if (nodeSettingResults is null || nodeSettingUsages is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            return Content(Core.Convert.ToSystem_String(new NodeSettingsResult(Query.NodeSettingResultsSettable(nodeSettingResults), nodeSettingUsages))!, "application/json");
        }

        /// <summary>
        /// Sets one value for everybody or, with <c>UserId</c>, for one account, or resets it with <c>Value: null</c> (24 §6). A value outside the range, a pair of settings that would disagree and a missing reason are refused; a shorter retention starts after seven days (24 §7).
        /// </summary>
        /// <param name="jsonObject">The body, a <see cref="NodeAdminSettingRequest"/>; its <c>Value</c> must be there, and <c>null</c> resets.</param>
        /// <param name="key">The operator key, in the header <c>key</c>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with the <see cref="NodeSettingResult"/> as it counts now for the account or for everybody; 400 for an invalid body, a value outside the range (naming it), a missing reason or a level the setting does not have; 401 without the operator key; 404 for an unknown setting or account; 409 for values that would disagree (naming both); 503 when the database or the accounts do not answer.</returns>
        [HttpPost("", Name = $"{nameof(NodeAdminSettingsController)}_{nameof(PostAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status409Conflict)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> PostAsync([FromBody] JsonObject? jsonObject, [FromHeader(Name = "key")] string? key = null, CancellationToken cancellationToken = default)
        {
            if (!nodeAdminConfiguration.IsAuthorized(key))
            {
                return Denied();
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeAdminSettingRequest));
            if (jsonObject is null || jsonObject_Request is null || !jsonObject.ContainsKey(nameof(NodeAdminSettingRequest.Value)) || string.IsNullOrWhiteSpace(jsonObject_Request[nameof(NodeAdminSettingRequest.Key)]?.GetValue<string>()))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"The body must hold {nameof(NodeAdminSettingRequest.Key)} and {nameof(NodeAdminSettingRequest.Value)} (a whole number, or null to reset).");
            }

            NodeAdminSettingRequest nodeAdminSettingRequest = new(jsonObject_Request);

            NodeSettingDefinition? nodeSettingDefinition = DiGi.Node.Query.NodeSettingDefinition(nodeAdminSettingRequest.Key);
            if (nodeSettingDefinition is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such setting.");
            }

            NodeSettingSource nodeSettingSource = nodeAdminSettingRequest.UserId is null ? NodeSettingSource.Platform : NodeSettingSource.Account;
            if (nodeSettingDefinition.NodeSettingSources?.Contains(nodeSettingSource) != true)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"{nodeSettingDefinition.Key} cannot be set {(nodeSettingSource == NodeSettingSource.Platform ? "for everybody" : "for one account")}.");
            }

            string? reason = nodeAdminSettingRequest.Reason?.Trim();
            if (string.IsNullOrEmpty(reason) || reason.Length > ReasonMaximumLength)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"{nameof(NodeAdminSettingRequest.Reason)} is required, at most {ReasonMaximumLength} characters.");
            }

            NodeUser? nodeUser = null;
            if (nodeAdminSettingRequest.UserId is int userId)
            {
                (nodeUser, NodeErrorContentResult? nodeErrorContentResult_User) = await AccountAsync(userId, cancellationToken);
                if (nodeErrorContentResult_User is not null)
                {
                    return nodeErrorContentResult_User;
                }
            }

            NodeSettingChangeResult nodeSettingChangeResult = await nodePostgreSQLConverter.SetNodeSettingAsync(nodeSettingDefinition.Key, nodeSettingSource, nodeUser, nodeAdminSettingRequest.Value, reason, cancellationToken: cancellationToken);
            NodeErrorContentResult? nodeErrorContentResult = Create.NodeSettingErrorContentResult(nodeSettingDefinition, nodeSettingSource, nodeSettingChangeResult);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            // The change counts at once, not after the next renewal.
            await nodeSettingCache.RenewAsync(nodePostgreSQLConverter, cancellationToken);

            List<NodeSettingResult>? nodeSettingResults = await nodePostgreSQLConverter.NodeSettingResultsAsync(nodeUser?.UserId, cancellationToken: cancellationToken);
            NodeSettingResult? nodeSettingResult = nodeSettingResults?.Find(x => string.Equals(x.Key, nodeSettingDefinition.Key, System.StringComparison.Ordinal));
            if (nodeSettingResult is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            return Content(Core.Convert.ToSystem_String(nodeSettingResult)!, "application/json");
        }

        /// <summary>
        /// Looks an account up for a route of this controller.
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The account, or the refusal: 404 for an account that does not exist, 503 when the accounts cannot be read.</returns>
        private async Task<(NodeUser? NodeUser, NodeErrorContentResult? NodeErrorContentResult)> AccountAsync(int userId, CancellationToken cancellationToken)
        {
            if (userDirectory is null)
            {
                return (null, Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds));
            }

            NodeUser? nodeUser = await userDirectory.TryGetUserAsync(userId, cancellationToken: cancellationToken);
            if (nodeUser is not null)
            {
                return (nodeUser, null);
            }

            // An account that cannot be found is told apart from accounts that cannot be read.
            List<int>? userIds = await userDirectory.ExistingUserIdsAsync([userId], cancellationToken: cancellationToken);
            return userIds is null
                ? (null, Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds))
                : (null, Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such account."));
        }

        /// <summary>
        /// Answers a request without a valid operator key. The key that was sent is never logged.
        /// </summary>
        /// <returns>A 401.</returns>
        private NodeErrorContentResult Denied()
        {
            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: a request without a valid operator key was refused.", nameof(NodeAdminSettingsController));
            return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The operator key is missing or wrong.");
        }
    }
}
