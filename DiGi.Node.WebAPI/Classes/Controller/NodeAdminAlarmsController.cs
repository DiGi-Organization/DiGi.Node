using DiGi.Node.Classes;
using DiGi.Node.PostgreSQL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The alarms route of the operator (<c>node/admin/alarms</c>, 17 §3.6, D92): the alarms that are open and those of the last 90 days.
    /// <para>Operator only: the <c>key</c> header of <c>NodeAdmin.json</c> decides, and a user session, a personal access token, a machine session or a job token opens nothing here. The route works while the node features are off or stopped, because the operator needs it then. An alarm holds its text and the name of the machine or step, never a job's input, result or log.</para>
    /// </summary>
    [ApiController]
    [NodeAdminKey]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/admin/alarms")]
    public class NodeAdminAlarmsController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeAdminConfiguration nodeAdminConfiguration;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminAlarmsController"/> class.
        /// </summary>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeAdminConfiguration">The key of the operator routes.</param>
        public NodeAdminAlarmsController(NodePostgreSQLConverter nodePostgreSQLConverter, NodeAdminConfiguration nodeAdminConfiguration)
        {
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeAdminConfiguration = nodeAdminConfiguration;
        }

        /// <summary>
        /// Lists the alarms of the operator: the ones that are open, however old, and the ones that were over within the last 90 days, the newest raised first.
        /// </summary>
        /// <param name="key">The operator key, in the header <c>key</c>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeAlarmsResult"/>; 401 without the operator key; 503 when the database does not answer.</returns>
        [HttpGet("", Name = $"{nameof(NodeAdminAlarmsController)}_{nameof(GetAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetAsync([FromHeader(Name = "key")] string? key = null, CancellationToken cancellationToken = default)
        {
            if (!nodeAdminConfiguration.IsAuthorized(key))
            {
                // The key that was sent is never logged.
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: a request without a valid operator key was refused.", nameof(NodeAdminAlarmsController));
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The operator key is missing or wrong.");
            }

            List<NodeAlarm>? nodeAlarms = await nodePostgreSQLConverter.NodeAlarmsAsync(cancellationToken: cancellationToken);
            if (nodeAlarms is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            return Content(Core.Convert.ToSystem_String(new NodeAlarmsResult(nodeAlarms))!, "application/json");
        }
    }
}
