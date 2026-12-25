using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.Interfaces;
using DiGi.Node.PostgreSQL;
using DiGi.Node.PostgreSQL.Classes;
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
    /// The activity feed of a signed-in account (<c>node/user/events</c>, 04 §6, 17 §7.3): the events it is told, the summary of its bell and the marking of events as read.
    /// <para>The feed accepts a session or a personal access token of the scope <c>node.read</c>, and a token never gets an event of severity Security (04 §6.1, D115). The summary and the marking accept a session only.</para>
    /// <para>The events are the caller's own rows, one per recipient, so another account's events are never in the answer.</para>
    /// </summary>
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [NodeDatabaseExceptionFilter]
    [Route("node/user/events")]
    public class NodeUserEventsController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodeServiceState nodeServiceState;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly IUserDirectory? userDirectory;

        private readonly DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager;

        private readonly DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore;

        private readonly DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore;

        private readonly DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator;
        private readonly NodeSweepState? nodeSweepState;
        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeUserEventsController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="userDirectory">The accounts of the platform; null on a host without the user extension.</param>
        /// <param name="securityKeyManager">The keys the user sessions are signed with; null on a host without the user extension.</param>
        /// <param name="tokenRevocationStore">The revoked user sessions; null on a host without the user extension.</param>
        /// <param name="sessionValidityStore">The time from which the sessions of an account are valid; null on a host without the user extension.</param>
        /// <param name="accessTokenValidator">The personal access tokens; null on a host without the user extension.</param>
        /// <param name="nodeSweepState">When the timer of the sweeps last ran, or null on a host without the timer.</param>
        /// <param name="timeProvider">The clock, or null for the system clock.</param>
        public NodeUserEventsController(
            NodeServiceState nodeServiceState,
            NodePostgreSQLConverter nodePostgreSQLConverter,
            IUserDirectory? userDirectory = null,
            DiGi.WebAPI.Classes.SecurityKeyManager? securityKeyManager = null,
            DiGi.WebAPI.Classes.TokenRevocationStore? tokenRevocationStore = null,
            DiGi.WebAPI.Classes.SessionValidityStore? sessionValidityStore = null,
            DiGi.WebAPI.Interfaces.IAccessTokenValidator? accessTokenValidator = null,
            NodeSweepState? nodeSweepState = null,
            TimeProvider? timeProvider = null)
        {
            this.nodeServiceState = nodeServiceState;
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.userDirectory = userDirectory;
            this.securityKeyManager = securityKeyManager;
            this.tokenRevocationStore = tokenRevocationStore;
            this.sessionValidityStore = sessionValidityStore;
            this.accessTokenValidator = accessTokenValidator;
            this.nodeSweepState = nodeSweepState;
            this.timeProvider = timeProvider ?? TimeProvider.System;
        }

        /// <summary>
        /// Lists the caller's events, newest first, with the cursor to ask for the newer ones and the one for the older ones (04 §6).
        /// <para>The cursor is the serial of an event, the microseconds since the epoch of its time. A token never gets an event of severity Security; the session of the same account does.</para>
        /// </summary>
        /// <param name="after">The serial after which events are listed, or nothing for the newest ones.</param>
        /// <param name="take">How many at most; 50 by default, never over 200.</param>
        /// <param name="nodeId">A machine, to list only the events about it.</param>
        /// <param name="jobId">A job, to list only the events about it.</param>
        /// <param name="category">A <see cref="NodeEventCategory"/> by name or number, to list only the events in it (17 §6).</param>
        /// <param name="before">The <c>OlderCursor</c> of a page, to list the events older than it with the same filters, or nothing for no upper end.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeEventsResult"/>; 400 for a negative cursor, a <c>before</c> that is no cursor or an unknown category; 401 without a session or a <c>node.read</c> token; 404 for a machine or a job the caller does not know; 503 when the service is off or the database does not answer.</returns>
        [HttpGet("", Name = $"{nameof(NodeUserEventsController)}_{nameof(GetAsync)}")]
        [NodeModelRead]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetAsync([FromQuery] long? after = null, [FromQuery] int? take = null, [FromQuery] Guid? nodeId = null, [FromQuery] Guid? jobId = null, [FromQuery] string? category = null, [FromQuery] string? before = null, CancellationToken cancellationToken = default)
        {
            (NodeUserResult? nodeUserResult, bool isSession) = await ReaderAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Unavailable();
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to see your events.");
            }

            if (after is < 0)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "after must be the serial of an event.");
            }

            if (before is not null && !DiGi.Node.Query.TryNodeEventCursor(before, out _, out _))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "before must be the older cursor of a page.");
            }

            NodeEventCategory? nodeEventCategory = null;
            if (category is not null)
            {
                if (!Enum.TryParse(category, true, out NodeEventCategory nodeEventCategory_Parsed) || nodeEventCategory_Parsed == NodeEventCategory.Undefined || !Enum.IsDefined(nodeEventCategory_Parsed))
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "category is not an event category.");
                }

                nodeEventCategory = nodeEventCategory_Parsed;
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            // A machine or a job that is not the caller's is answered as one that does not exist.
            if (nodeId is not null || jobId is not null)
            {
                bool? known = await nodePostgreSQLConverter.HasNodeEventSubjectAsync(nodeUser.UserId, nodeId, jobId, cancellationToken: cancellationToken);
                if (known is null)
                {
                    return Unavailable();
                }

                if (!known.Value)
                {
                    return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such machine or job.");
                }
            }

            CheckSweep();

            int count = Math.Clamp(take ?? DiGi.Node.Constants.Limit.DefaultTake, 1, DiGi.Node.Constants.Limit.MaxTake);

            // A token never gets a Security event: it tells about new countries, keys and tokens, which helps a thief and no calculation.
            NodeEventsResult? nodeEventsResult = await nodePostgreSQLConverter.NodeUserEventsAsync(nodeUser.UserId, after, count, nodeId, jobId, nodeEventCategory, !isSession, before, cancellationToken: cancellationToken);
            if (nodeEventsResult is null)
            {
                return Unavailable();
            }

            return Content(Core.Convert.ToSystem_String(nodeEventsResult)!, "application/json");
        }

        /// <summary>
        /// Gives what the bell of the page shows: how many events wait, whether a decision or a security event is among them, and whether the page should keep asking (04 §6, D62).
        /// </summary>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeEventSummaryResult"/>; 401 without a session; 503 when the service is off or the database does not answer.</returns>
        [HttpGet("summary", Name = $"{nameof(NodeUserEventsController)}_{nameof(SummaryAsync)}")]
        [NodeModelRead]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> SummaryAsync(CancellationToken cancellationToken = default)
        {
            NodeUserResult? nodeUserResult = await UserAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Unavailable();
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to see your events.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            CheckSweep();

            NodeEventSummaryResult? nodeEventSummaryResult = await nodePostgreSQLConverter.NodeEventSummaryAsync(nodeUser.UserId, cancellationToken: cancellationToken);
            if (nodeEventSummaryResult is null)
            {
                return Unavailable();
            }

            return Content(Core.Convert.ToSystem_String(nodeEventSummaryResult)!, "application/json");
        }

        /// <summary>
        /// Marks events of the caller as read, by their ids or up to a time (04 §6). An id that is not one of the caller's events is ignored. A decision stays in the banner until it is resolved.
        /// </summary>
        /// <param name="jsonObject">A <see cref="NodeEventReadRequest"/> with <c>Ids</c> (at most 200) or <c>UpTo</c>, not both.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with the <see cref="NodeEventSummaryResult"/> after the change; 400 without a JSON content type, for a body that does not match, for neither or both of <c>Ids</c> and <c>UpTo</c> or for too many ids; 401 without a session; 503 when the service is off or the database does not answer.</returns>
        [HttpPost("read", Name = $"{nameof(NodeUserEventsController)}_{nameof(ReadAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [RequestSizeLimit(DiGi.Node.Constants.Limit.InputJsonBytes)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> ReadAsync([FromBody] JsonObject? jsonObject, CancellationToken cancellationToken = default)
        {
            NodeUserResult? nodeUserResult = await UserAsync(cancellationToken);
            if (nodeUserResult is null)
            {
                return Unavailable();
            }

            if (nodeUserResult.NodeUser is not NodeUser nodeUser)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Sign in to mark events as read.");
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            JsonObject? jsonObject_Request = Query.RequestJsonObject(jsonObject, typeof(NodeEventReadRequest));
            if (jsonObject_Request is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body does not match the request.");
            }

            NodeEventReadRequest nodeEventReadRequest = new(jsonObject_Request);
            List<Guid>? ids = nodeEventReadRequest.Ids;
            bool hasIds = ids is not null && ids.Count != 0;
            if (hasIds == (nodeEventReadRequest.UpTo is not null))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "Give either ids or upTo.");
            }

            if (ids is not null && ids.Count > DiGi.Node.Constants.Limit.MaxTake)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"At most {DiGi.Node.Constants.Limit.MaxTake} ids at a time.");
            }

            NodeErrorContentResult? nodeErrorContentResult = await nodeServiceState.NodeServiceErrorAsync(nodePostgreSQLConverter, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            if (await nodePostgreSQLConverter.MarkNodeEventsReadAsync(nodeUser.UserId, ids, nodeEventReadRequest.UpTo, cancellationToken: cancellationToken) < 0)
            {
                return Unavailable();
            }

            NodeEventSummaryResult? nodeEventSummaryResult = await nodePostgreSQLConverter.NodeEventSummaryAsync(nodeUser.UserId, cancellationToken: cancellationToken);
            if (nodeEventSummaryResult is null)
            {
                return Unavailable();
            }

            return Content(Core.Convert.ToSystem_String(nodeEventSummaryResult)!, "application/json");
        }

        private static NodeErrorContentResult Unavailable()
        {
            return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
        }

        /// <summary>
        /// Resolves the caller of a read from a session or a token of the scope <c>node.read</c>, failing closed (04 §6.1), and tells which of the two it was.
        /// </summary>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer of the account read and whether the credential was a user session. The answer holds no account when there is no such credential; it is null when the account or the validity of its session cannot be read, or there is no user extension to ask.</returns>
        private async Task<(NodeUserResult? NodeUserResult, bool IsSession)> ReaderAsync(CancellationToken cancellationToken)
        {
            if (userDirectory is null)
            {
                return (null, false);
            }

            (string? email, bool isSession, bool isUnavailable) = await Query.UserEmailAsync(securityKeyManager, tokenRevocationStore, sessionValidityStore, accessTokenValidator, Request.Headers.Authorization, DiGi.WebAPI.Constants.AccessTokenScope.NodeRead, cancellationToken);
            if (isUnavailable)
            {
                return (null, false);
            }

            if (email is null)
            {
                return (new NodeUserResult((NodeUser?)null), false);
            }

            return (await userDirectory.TryGetUserAsync(email, cancellationToken: cancellationToken), isSession);
        }

        // A sweep that hangs cannot report itself, so the request that reads the events checks the time of its last run (17 §3.6). The
        // alarm is raised once; the sweep ends it when it finishes a run again.
        private void CheckSweep()
        {
            if (nodeSweepState.IsNodeSweepStalled(timeProvider.GetUtcNow()))
            {
                System.Text.Json.Nodes.JsonObject data_Alarm = new()
                {
                    ["alarm"] = "NodeSweepService has not finished a run for 15 minutes",
                    ["step"] = "sweep",
                };

                nodeServiceState.RaiseAlarm(DiGi.Node.Constants.AlarmKey.SweepStalled, NodeEventSeverity.Warning, data_Alarm);
            }
        }

        /// <summary>
        /// Resolves the caller of a route that takes the user session alone, failing closed (04 §6).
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
