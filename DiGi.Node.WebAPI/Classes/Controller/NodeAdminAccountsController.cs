using DiGi.Node.Classes;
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
    /// The operator routes about one account (<c>node/admin/accounts/{userId}/...</c>): "Disconnect all machines of this account" (04 §5.2, D104).
    /// <para>Operator only: the <c>key</c> header of <c>NodeAdmin.json</c> decides, and a user session, a personal access token, a machine session or a job token opens nothing here. The route works while the node features are off or stopped. It works for the operator's own account too. The action is logged with its reason, never with the key.</para>
    /// </summary>
    [ApiController]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/admin/accounts")]
    public class NodeAdminAccountsController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeAdminConfiguration nodeAdminConfiguration;

        private readonly NodeHeartbeatSignal nodeHeartbeatSignal;

        private readonly IUserDirectory? userDirectory;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminAccountsController"/> class.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeAdminConfiguration">The key of the operator routes.</param>
        /// <param name="nodeHeartbeatSignal">The signal that wakes a held heartbeat.</param>
        /// <param name="userDirectory">The accounts of the platform; null on a host without the user extension.</param>
        public NodeAdminAccountsController(NodePostgreSQLConverter nodePostgreSQLConverter, NodeAdminConfiguration nodeAdminConfiguration, NodeHeartbeatSignal nodeHeartbeatSignal, IUserDirectory? userDirectory = null)
        {
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeAdminConfiguration = nodeAdminConfiguration;
            this.nodeHeartbeatSignal = nodeHeartbeatSignal;
            this.userDirectory = userDirectory;
        }

        /// <summary>
        /// Disconnects all machines of one account (04 §5.2): its waiting and running jobs become <c>Canceled</c> with the reason <c>StoppedByOperator</c> in one step, so a result that arrives later is refused; the machines it owns are removed as in 04 §2.3, so each gets 401 at its next request and must be paired again; a machine another account owns as well, and a machine the account only had a grant on, lose only this account. Nothing else is deleted, and the other accounts' machines and jobs are untouched. The account gets one <c>Security</c> event with the numbers of machines and jobs.
        /// <para>The accounts are looked up in the user directory, as the settings route of the operator does: an account that does not exist answers 404 and a directory that cannot be read answers 503. A repeat answers 200 with zero counts, and the account is told again.</para>
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <param name="jsonObject">The body, a <see cref="NodeReasonRequest"/>; its reason is required.</param>
        /// <param name="key">The operator key, in the header <c>key</c>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeAdminActionResult"/> that counts the machines and the jobs ended; 400 for an invalid body or a missing, blank or too long reason; 401 without the operator key; 404 for an account that does not exist; 503 when the database or the accounts do not answer.</returns>
        [HttpPost("{userId:int}/disconnect", Name = $"{nameof(NodeAdminAccountsController)}_{nameof(DisconnectAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> DisconnectAsync([FromRoute] int userId, [FromBody] JsonObject? jsonObject, [FromHeader(Name = "key")] string? key = null, CancellationToken cancellationToken = default)
        {
            if (!nodeAdminConfiguration.IsAuthorized(key))
            {
                return Denied();
            }

            if (!Request.HasJsonContentType())
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON.");
            }

            string? reason = Query.NodeAdminReasonOfRequest(jsonObject);
            if (reason is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"{nameof(NodeReasonRequest.Reason)} is required, at most {Constants.Default.ReasonMaximumLength} characters, without control characters.");
            }

            (NodeUser? nodeUser, NodeErrorContentResult? nodeErrorContentResult) = await AccountAsync(userId, cancellationToken);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the operator disconnects account {UserId}; reason {Reason}", nameof(NodeAdminAccountsController), userId, reason);

            NodeDisconnectResult nodeDisconnectResult = await nodePostgreSQLConverter.DisconnectNodeAccountAsync(nodeUser, reason, cancellationToken: cancellationToken);
            if (nodeDisconnectResult.Outcome != NodeTransitionOutcome.Done)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            // The machines that held a job of the account stop the worker now, and a removed machine gets its 401 now.
            foreach (Guid nodeId in nodeDisconnectResult.NodeIds)
            {
                nodeHeartbeatSignal.Wake(nodeId);
            }

            return Content(Core.Convert.ToSystem_String(new NodeAdminActionResult(nodeDisconnectResult.NodeCount, nodeDisconnectResult.JobCount))!, "application/json");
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
            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: a request without a valid operator key was refused.", nameof(NodeAdminAccountsController));
            return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The operator key is missing or wrong.");
        }
    }
}
