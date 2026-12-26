using DiGi.Node.Classes;
using DiGi.Node.Enums;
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
    /// The machines of the service for the operator (<c>node/admin/nodes</c>, 04, operator routes, D92) and the clearing of a dispute mark (07 §6).
    /// <para>Operator only: the <c>key</c> header of <c>NodeAdmin.json</c> decides, and a user session, a personal access token, a machine session or a job token opens nothing here. The routes work while the node features are off and while the service is stopped.</para>
    /// </summary>
    [ApiController]
    [NodeAdminKey]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/admin/nodes")]
    public class NodeAdminNodesController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodeServiceState nodeServiceState;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeSettingCache nodeSettingCache;

        private readonly NodeAdminConfiguration nodeAdminConfiguration;

        private readonly NodeHeartbeatSignal nodeHeartbeatSignal;

        private readonly TimeProvider timeProvider;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminNodesController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeSettingCache">The settings for everybody, kept in memory.</param>
        /// <param name="nodeAdminConfiguration">The key of the operator routes.</param>
        /// <param name="nodeHeartbeatSignal">The held heartbeats, which count as hearing from a machine.</param>
        /// <param name="timeProvider">The clock of the service.</param>
        public NodeAdminNodesController(NodeServiceState nodeServiceState, NodePostgreSQLConverter nodePostgreSQLConverter, NodeSettingCache nodeSettingCache, NodeAdminConfiguration nodeAdminConfiguration, NodeHeartbeatSignal nodeHeartbeatSignal, TimeProvider timeProvider)
        {
            this.nodeServiceState = nodeServiceState;
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeSettingCache = nodeSettingCache;
            this.nodeAdminConfiguration = nodeAdminConfiguration;
            this.nodeHeartbeatSignal = nodeHeartbeatSignal;
            this.timeProvider = timeProvider;
        }

        /// <summary>
        /// Lists every machine that was not removed: its name, owners, derived status, tray version, the time it was last heard from, and the dispute mark with its evidence.
        /// </summary>
        /// <param name="key">The operator key, in the header <c>key</c>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeAdminNodesResult"/>; 401 without the operator key; 503 when the database does not answer.</returns>
        [HttpGet("", Name = $"{nameof(NodeAdminNodesController)}_{nameof(GetAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetAsync([FromHeader(Name = "key")] string? key = null, CancellationToken cancellationToken = default)
        {
            if (!nodeAdminConfiguration.IsAuthorized(key))
            {
                return Denied();
            }

            List<NodeSettingResult>? nodeSettingResults = await nodeSettingCache.NodeSettingResultsAsync(nodePostgreSQLConverter, cancellationToken);
            List<NodeAdminMachineResult>? nodeAdminMachineResults = await nodePostgreSQLConverter.NodeAdminMachineResultsAsync(nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);
            if (nodeSettingResults is null || nodeAdminMachineResults is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            DateTimeOffset dateTimeOffset = timeProvider.GetUtcNow();
            NodeStatusOptions nodeStatusOptions = nodeServiceState.NodeStatusOptions(nodeSettingResults, dateTimeOffset);

            List<NodeAdminNode> nodeAdminNodes = nodeAdminMachineResults.ConvertAll(x => new NodeAdminNode(
                x.Node.Id,
                x.Node.DisplayName ?? x.Node.MachineName,
                x.Owners,
                DiGi.Node.Query.NodeStatus(x.Node, x.NodeJobs, nodeStatusOptions, nodeHeartbeatSignal.IsHeld(x.Node.Id), dateTimeOffset),
                x.Node.AppVersion,
                x.Node.LastSeenAt,
                x.Node.DisputedAt,
                x.DisputedJobId,
                x.DisputeEvidenceJson));

            return Content(Core.Convert.ToSystem_String(new NodeAdminNodesResult(nodeAdminNodes))!, "application/json");
        }

        /// <summary>
        /// Clears the dispute mark of a machine, the third one within 30 days included, and tells its owners (07 §6). A machine without a mark answers 200 and nobody is told.
        /// </summary>
        /// <param name="id">The machine.</param>
        /// <param name="jsonObject">The body, a <see cref="NodeReasonRequest"/>.</param>
        /// <param name="key">The operator key, in the header <c>key</c>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeAdminActionResult"/> whose machine count is 1 when a mark was cleared; 400 without a usable reason; 401 without the operator key; 404 for no machine or a removed one; 503 when the database does not answer.</returns>
        [HttpPost("{id:guid}/dispute/clear", Name = $"{nameof(NodeAdminNodesController)}_{nameof(ClearDisputeAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> ClearDisputeAsync([FromRoute] Guid id, [FromBody] JsonObject? jsonObject, [FromHeader(Name = "key")] string? key = null, CancellationToken cancellationToken = default)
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

            NodeTransitionOutcome nodeTransitionOutcome = await nodePostgreSQLConverter.ClearNodeDisputeAsync(id, reason, cancellationToken: cancellationToken);
            switch (nodeTransitionOutcome)
            {
                case NodeTransitionOutcome.Done:
                    // An alarm that only the operator could answer is over with the mark.
                    nodeServiceState.CloseAlarm($"{DiGi.Node.Constants.AlarmKey.MachineDisputed}.{id:N}");

                    // The machine may take jobs for any machine again, so a held heartbeat looks now.
                    nodeHeartbeatSignal.Wake(id);
                    return Content(Core.Convert.ToSystem_String(new NodeAdminActionResult(1, 0))!, "application/json");

                case NodeTransitionOutcome.Repeated:
                    return Content(Core.Convert.ToSystem_String(new NodeAdminActionResult(0, 0))!, "application/json");

                case NodeTransitionOutcome.NotFound:
                    return Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such machine.");

                default:
                    return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }
        }

        /// <summary>
        /// Answers a request without a valid operator key. The key that was sent is never logged.
        /// </summary>
        /// <returns>A 401.</returns>
        private NodeErrorContentResult Denied()
        {
            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: a request without a valid operator key was refused.", nameof(NodeAdminNodesController));
            return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The operator key is missing or wrong.");
        }
    }
}
