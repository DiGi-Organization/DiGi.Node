using DiGi.Node.Classes;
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
    /// "Stop now" and its end (<c>node/admin/stop</c>, <c>node/admin/resume</c>, <c>node/admin/packages/{id}/stop</c>, 04 §5.1, D93).
    /// <para>Operator only: the <c>key</c> header of <c>NodeAdmin.json</c> decides, and a user session, a personal access token, a machine session or a job token opens nothing here. The routes work while the node features are off or stopped, because the operator needs them then. Every action is logged with its reason, never with the key.</para>
    /// </summary>
    [ApiController]
    [NodeAdminKey]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/admin")]
    public class NodeAdminStopController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeAdminConfiguration nodeAdminConfiguration;

        private readonly NodeHeartbeatSignal nodeHeartbeatSignal;

        private readonly NodeStartupGrace nodeStartupGrace;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminStopController"/> class.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeAdminConfiguration">The key of the operator routes.</param>
        /// <param name="nodeHeartbeatSignal">The signal that wakes a held heartbeat.</param>
        /// <param name="nodeStartupGrace">The grace after a start of the service, which an end of the stop starts anew.</param>
        public NodeAdminStopController(NodePostgreSQLConverter nodePostgreSQLConverter, NodeAdminConfiguration nodeAdminConfiguration, NodeHeartbeatSignal nodeHeartbeatSignal, NodeStartupGrace nodeStartupGrace)
        {
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeAdminConfiguration = nodeAdminConfiguration;
            this.nodeHeartbeatSignal = nodeHeartbeatSignal;
            this.nodeStartupGrace = nodeStartupGrace;
        }

        /// <summary>
        /// "Stop now, everything" (04 §5.1): stores the stop, so it survives a restart, and ends every <c>Claimed</c>, <c>Running</c>, <c>CancelRequested</c> and <c>Interrupted</c> job in one step as <c>Canceled</c> with the reason <c>StoppedByOperator</c>. A result that arrives later is refused with 409, a held heartbeat is answered at once, and the tray ends the worker without the grace period. Waiting jobs wait until the stop is ended. A repeat while the stop is open answers 200 and ends nothing.
        /// </summary>
        /// <param name="jsonObject">The body, a <see cref="NodeReasonRequest"/>; its reason is required.</param>
        /// <param name="key">The operator key, in the header <c>key</c>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeAdminActionResult"/> that counts the jobs ended; 400 for an invalid body or a missing, blank or too long reason; 401 without the operator key; 503 when the database does not answer.</returns>
        [HttpPost("stop", Name = $"{nameof(NodeAdminStopController)}_{nameof(StopAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> StopAsync([FromBody] JsonObject? jsonObject, [FromHeader(Name = "key")] string? key = null, CancellationToken cancellationToken = default)
        {
            if (!nodeAdminConfiguration.IsAuthorized(key))
            {
                return Denied();
            }

            (string? reason, NodeErrorContentResult? nodeErrorContentResult) = Reason(jsonObject);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the operator stops the service; reason {Reason}", nameof(NodeAdminStopController), reason!);

            NodeStopResult nodeStopResult = await nodePostgreSQLConverter.StopNodeServiceAsync(reason, cancellationToken: cancellationToken);
            NodeErrorContentResult? nodeErrorContentResult_Stop = Failure(nodeStopResult);
            if (nodeErrorContentResult_Stop is not null)
            {
                return nodeErrorContentResult_Stop;
            }

            // Every held heartbeat learns of the stop and of the cancels now, not at the end of its hold.
            nodeHeartbeatSignal.WakeAll();

            return Content(Core.Convert.ToSystem_String(new NodeAdminActionResult(0, nodeStopResult.JobCount))!, "application/json");
        }

        /// <summary>
        /// Ends the stop of everything (04 §5.1): waiting jobs can be claimed again, after the startup grace that starts anew. A repeat while nothing is stopped answers 200 and changes nothing.
        /// </summary>
        /// <param name="jsonObject">The body, a <see cref="NodeReasonRequest"/>; its reason is required.</param>
        /// <param name="key">The operator key, in the header <c>key</c>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeAdminActionResult"/>; 400 for an invalid body or a missing, blank or too long reason; 401 without the operator key; 503 when the database does not answer.</returns>
        [HttpPost("resume", Name = $"{nameof(NodeAdminStopController)}_{nameof(ResumeAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> ResumeAsync([FromBody] JsonObject? jsonObject, [FromHeader(Name = "key")] string? key = null, CancellationToken cancellationToken = default)
        {
            if (!nodeAdminConfiguration.IsAuthorized(key))
            {
                return Denied();
            }

            (string? reason, NodeErrorContentResult? nodeErrorContentResult) = Reason(jsonObject);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the operator ends the stop of the service; reason {Reason}", nameof(NodeAdminStopController), reason!);

            NodeStopResult nodeStopResult = await nodePostgreSQLConverter.ResumeNodeServiceAsync(reason, nodeStartupGrace, cancellationToken: cancellationToken);
            NodeErrorContentResult? nodeErrorContentResult_Resume = Failure(nodeStopResult);
            if (nodeErrorContentResult_Resume is not null)
            {
                return nodeErrorContentResult_Resume;
            }

            // A held heartbeat answers that the service is on again.
            nodeHeartbeatSignal.WakeAll();

            return Content(Core.Convert.ToSystem_String(new NodeAdminActionResult(0, 0))!, "application/json");
        }

        /// <summary>
        /// "Stop now, one package" (04 §5.1): withdraws the package and ends each of its jobs that is not finished, waiting ones included, in one step as <c>Canceled</c> with the reason <c>StoppedByOperator</c>. The jobs of other packages run on, and a result of an ended job is refused with 409. A repeat answers 200 and ends nothing.
        /// </summary>
        /// <param name="id">The package.</param>
        /// <param name="jsonObject">The body, a <see cref="NodeReasonRequest"/>; its reason is required.</param>
        /// <param name="key">The operator key, in the header <c>key</c>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeAdminActionResult"/> that counts the jobs ended; 400 for an invalid body or a missing, blank or too long reason; 401 without the operator key; 404 for a package that does not exist; 503 when the database does not answer.</returns>
        [HttpPost("packages/{id:guid}/stop", Name = $"{nameof(NodeAdminStopController)}_{nameof(StopPackageAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> StopPackageAsync([FromRoute] Guid id, [FromBody] JsonObject? jsonObject, [FromHeader(Name = "key")] string? key = null, CancellationToken cancellationToken = default)
        {
            if (!nodeAdminConfiguration.IsAuthorized(key))
            {
                return Denied();
            }

            (string? reason, NodeErrorContentResult? nodeErrorContentResult) = Reason(jsonObject);
            if (nodeErrorContentResult is not null)
            {
                return nodeErrorContentResult;
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: the operator stops package {PackageId}; reason {Reason}", nameof(NodeAdminStopController), id, reason!);

            NodeStopResult nodeStopResult = await nodePostgreSQLConverter.StopNodePackageAsync(id, reason, cancellationToken: cancellationToken);
            NodeErrorContentResult? nodeErrorContentResult_Stop = Failure(nodeStopResult);
            if (nodeErrorContentResult_Stop is not null)
            {
                return nodeErrorContentResult_Stop;
            }

            // A held heartbeat of a machine that ran one of the jobs gets its cancel now.
            nodeHeartbeatSignal.WakeAll();

            return Content(Core.Convert.ToSystem_String(new NodeAdminActionResult(0, nodeStopResult.JobCount))!, "application/json");
        }

        /// <summary>
        /// Reads the reason of an action out of its body.
        /// </summary>
        /// <param name="jsonObject">The body as it arrived.</param>
        /// <returns>The reason, or the refusal: 400 for a body that is not JSON or holds no usable reason.</returns>
        private (string? Reason, NodeErrorContentResult? NodeErrorContentResult) Reason(JsonObject? jsonObject)
        {
            if (!Request.HasJsonContentType())
            {
                return (null, Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The body must be JSON."));
            }

            string? reason = Query.NodeAdminReasonOfRequest(jsonObject);
            return reason is null
                ? (null, Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"{nameof(NodeReasonRequest.Reason)} is required, at most {Constants.Default.ReasonMaximumLength} characters, without control characters."))
                : (reason, null);
        }

        /// <summary>
        /// Turns the outcome of a stop that did not happen into its answer. A repeat is no failure (04 §1).
        /// </summary>
        /// <param name="nodeStopResult">What the database answered.</param>
        /// <returns>The answer for a refusal, or null when the stop is done or was already done.</returns>
        private static NodeErrorContentResult? Failure(NodeStopResult nodeStopResult)
        {
            return nodeStopResult.Outcome switch
            {
                NodeTransitionOutcome.Done or NodeTransitionOutcome.Repeated => null,
                NodeTransitionOutcome.NotFound => Create.NodeErrorContentResult(StatusCodes.Status404NotFound, DiGi.Node.Constants.NodeErrorCode.NotFound, "There is no such package."),
                NodeTransitionOutcome.Invalid => Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The reason is required."),
                _ => Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds),
            };
        }

        /// <summary>
        /// Answers a request without a valid operator key. The key that was sent is never logged.
        /// </summary>
        /// <returns>A 401.</returns>
        private NodeErrorContentResult Denied()
        {
            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: a request without a valid operator key was refused.", nameof(NodeAdminStopController));
            return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The operator key is missing or wrong.");
        }
    }
}
