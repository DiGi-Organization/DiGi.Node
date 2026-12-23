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
    /// The notification preferences of a signed-in account (<c>node/user/notifications/preferences</c>, 04 §6, 17 §6): where each category of events also goes, besides the feed, which keeps everything.
    /// <para>Both routes accept the user session alone. Security cannot be muted: its channels are always on, whatever is stored or sent.</para>
    /// </summary>
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [NodeDatabaseExceptionFilter]
    [Route("node/user/notifications/preferences")]
    public class NodeUserNotificationsController : DiGi.WebAPI.Classes.WebAPIController
    {
        private const int MaxCategories = 32;

        private const int MaxChannels = 16;

        private readonly NodeServiceState nodeServiceState;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly IUserDirectory? userDirectory;

        private readonly DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager;

        private readonly DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore;

        private readonly DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserNotificationsController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="userDirectory">The accounts of the platform; null on a host without the user extension.</param>
        /// <param name="securityKeyManager">The keys the user sessions are signed with; null on a host without the user extension.</param>
        /// <param name="tokenRevocationStore">The revoked user sessions; null on a host without the user extension.</param>
        /// <param name="sessionValidityStore">The time from which the sessions of an account are valid; null on a host without the user extension.</param>
        public NodeUserNotificationsController(
            NodeServiceState nodeServiceState,
            NodePostgreSQLConverter nodePostgreSQLConverter,
            IUserDirectory? userDirectory = null,
            DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager = null,
            DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore = null,
            DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore = null)
        {
            this.nodeServiceState = nodeServiceState;
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.userDirectory = userDirectory;
            this.securityKeyManager = securityKeyManager;
            this.tokenRevocationStore = tokenRevocationStore;
            this.sessionValidityStore = sessionValidityStore;
        }

        /// <summary>
        /// Gives where each category of events goes: the stored choices over the defaults of 17 §6, with the channels that cannot be muted on.
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeNotificationPreferenceSet"/>, one preference per category, the Operator one only for an account in <c>OperatorUserIds</c> (17 §6, D92); 401 without a session; 503 when the service is off or the database does not answer.</returns>
        [HttpGet("", Name = $"{nameof(NodeUserNotificationsController)}_{nameof(GetAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetAsync(CancellationToken cancellationToken = default)
        {
            NodeUserResult? nodeUserResult = await UserAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Unavailable();
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to see your notification preferences.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            List<NodeNotificationPreference>? nodeNotificationPreferences = await nodePostgreSQLConverter.NodeNotificationPreferencesAsync(nodeUser.UserId, cancellationToken: cancellationToken);
            if (nodeNotificationPreferences is null)
            {
                return Unavailable();
            }

            return Answer(nodeNotificationPreferences, IsOperator(nodeUser));
        }

        /// <summary>
        /// Stores where the categories given go; the categories not given keep what they had (04 §6).
        /// <para>Security keeps its channels whatever is sent; a channel stored earlier that this version has no name for stays (D63).</para>
        /// <para>The Operator category is stored for any account but answered only to an account in <c>OperatorUserIds</c> (17 §6, D92).</para>
        /// </summary>
        /// <param name="jsonObject">A <see cref="NodeNotificationPreferenceSet"/>, at most 32 categories of at most 16 channels each; a channel is its number.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with the <see cref="NodeNotificationPreferenceSet"/> after the change, the Operator one only for an account in <c>OperatorUserIds</c> (17 §6, D92); 400 without a JSON content type, for a body that does not match, for an unknown category or channel, a category given twice or too many; 401 without a session; 503 when the service is off or the database does not answer.</returns>
        [HttpPost("", Name = $"{nameof(NodeUserNotificationsController)}_{nameof(PostAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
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
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to change your notification preferences.");
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeNotificationPreferenceSet));
            if (jsonObject_Request is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body does not match the request.");
            }

            // The contract names a channel as an enum, which reads a number it has no name for as Undefined, so the numbers are checked before the contract is built.
            JsonArray? jsonArray_Preferences = jsonObject_Request[nameof(NodeNotificationPreferenceSet.NodeNotificationPreferences)] as JsonArray;
            HashSet<int> categories = [];
            foreach (JsonNode? jsonNode in jsonArray_Preferences ?? [])
            {
                if (jsonNode is not JsonObject jsonObject_Preference || jsonObject_Preference[nameof(NodeNotificationPreference.Category)] is not JsonValue jsonValue_Category || !jsonValue_Category.TryGetValue(out int category) || !Enum.IsDefined((NodeEventCategory)category) || category == (int)NodeEventCategory.Undefined || !categories.Add(category))
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Every preference needs its own, known category.");
                }

                JsonArray jsonArray_Channels = jsonObject_Preference[nameof(NodeNotificationPreference.Channels)] as JsonArray ?? [];
                if (jsonArray_Channels.Count > MaxChannels || jsonArray_Channels.Any(x => x is not JsonValue jsonValue_Channel || !jsonValue_Channel.TryGetValue(out int channel) || channel == (int)NodeNotificationChannel.Undefined || !Enum.IsDefined((NodeNotificationChannel)channel)))
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"A category has at most {MaxChannels} channels, each a known one.");
                }
            }

            if (categories.Count > MaxCategories)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"At most {MaxCategories} categories at a time.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            NodeNotificationPreferenceSet nodeNotificationPreferenceSet = new(jsonObject_Request);
            List<NodeNotificationPreference>? nodeNotificationPreferences = await nodePostgreSQLConverter.SetNodeNotificationPreferencesAsync(nodeUser.UserId, nodeNotificationPreferenceSet.NodeNotificationPreferences, cancellationToken: cancellationToken);
            if (nodeNotificationPreferences is null)
            {
                return Unavailable();
            }

            return Answer(nodeNotificationPreferences, IsOperator(nodeUser));
        }

        private static NodeErrorContentResult Unavailable()
        {
            return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
        }

        /// <summary>
        /// Answers the preferences as the contract can carry them for the account: a category or a channel this version has no name for stays in the database but is not sent, because the contract would show it as Undefined, and the Operator category is sent only to an account the settings name as an operator (17 §6, D92).
        /// </summary>
        /// <param name="nodeNotificationPreferences">The preferences that count for the account.</param>
        /// <param name="isOperator">Whether the account is one of the operators of <c>Node.json</c>.</param>
        /// <returns>The answer, 200 with a <see cref="NodeNotificationPreferenceSet"/>.</returns>
        private ContentResult Answer(List<NodeNotificationPreference> nodeNotificationPreferences, bool isOperator)
        {
            List<NodeNotificationPreference> nodeNotificationPreferences_Known = [.. nodeNotificationPreferences
                .Where(x => Enum.IsDefined(x.Category) && x.Category != NodeEventCategory.Undefined && (isOperator || x.Category != NodeEventCategory.Operator))
                .Select(x => new NodeNotificationPreference(x.Category, (x.Channels ?? []).Where(y => Enum.IsDefined(y) && y != NodeNotificationChannel.Undefined)))];

            return Content(Core.Convert.ToSystem_String(new NodeNotificationPreferenceSet(nodeNotificationPreferences_Known))!, "application/json");
        }

        /// <summary>
        /// Tells whether the account is one the settings name as an operator (17 §6, D92): only those are shown the Operator category.
        /// </summary>
        /// <param name="nodeUser">The account that asked.</param>
        /// <returns>True when <c>OperatorUserIds</c> of <c>Node.json</c> holds its id; a file without the list names nobody.</returns>
        private bool IsOperator(NodeUser nodeUser)
        {
            return nodeServiceState.NodeConfiguration.OperatorUserIds?.Contains(nodeUser.UserId) == true;
        }

        /// <summary>
        /// Resolves the caller from the user session alone, failing closed (04 §6).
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
