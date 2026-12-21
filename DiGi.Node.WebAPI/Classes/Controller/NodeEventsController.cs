using DiGi.Node.Classes;
using DiGi.Node.PostgreSQL;
using DiGi.Node.PostgreSQL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The events about a machine, for its own tray (<c>node/events</c>, 04 §3 and §6, 17 §7.3): the toasts and the Activity list of the machine's window.
    /// <para>The heartbeat answers <c>eventSerial</c>; when it is higher than the one the tray holds, the tray asks here for what is new. It sees only the events about its own machine and no data: no other machine's event, no job input or result.</para>
    /// </summary>
    [ApiController]
    [ApiExplorerSettings(IgnoreApi = false)]
    [NodeDatabaseExceptionFilter]
    [Route("node/events")]
    public class NodeEventsController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeEventsController"/> class.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        public NodeEventsController(NodePostgreSQLConverter nodePostgreSQLConverter)
        {
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
        }

        /// <summary>
        /// Lists the events about the calling machine after a cursor, oldest first (04 §3).
        /// <para>The cursor of the answer is the serial to ask for next; the heartbeat's <c>eventSerial</c> is the same number, so a tray that holds the cursor is up to date until the heartbeat answers a higher one.</para>
        /// </summary>
        /// <param name="after">The serial after which events are listed, or nothing for all.</param>
        /// <param name="take">How many at most; 50 by default, never over 200. A page that is cut keeps every event of the serial it ends on.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeEventsResult"/>; 400 for a negative cursor; 401 without the session of a machine, with a pending key or a key that is due for its rotation; 503 when the database does not answer.</returns>
        [HttpGet("", Name = $"{nameof(NodeEventsController)}_{nameof(GetAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetAsync([FromQuery] long? after = null, [FromQuery] int? take = null, CancellationToken cancellationToken = default)
        {
            NodeSessionIdentity? nodeSessionIdentity = await nodePostgreSQLConverter.NodeSessionIdentityAsync(Request.Headers.Authorization, cancellationToken: cancellationToken);
            // A pending key, or a key past its rotation, opens only the rotation routes (D2), as on the job routes.
            if (nodeSessionIdentity is null || nodeSessionIdentity.IsPendingKey || Query.IsNodeKeyRotationDue(nodeSessionIdentity.Node))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidSignature, "No session of a machine.");
            }

            if (after is < 0)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "after must be the serial of an event.");
            }

            int count = Math.Clamp(take ?? DiGi.Node.Constants.Limit.DefaultTake, 1, DiGi.Node.Constants.Limit.MaxTake);

            NodeEventsResult? nodeEventsResult = await nodePostgreSQLConverter.NodeMachineEventsAsync(nodeSessionIdentity.Node.Id, after, count, cancellationToken: cancellationToken);
            if (nodeEventsResult is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            return Content(Core.Convert.ToSystem_String(nodeEventsResult)!, "application/json");
        }
    }
}
