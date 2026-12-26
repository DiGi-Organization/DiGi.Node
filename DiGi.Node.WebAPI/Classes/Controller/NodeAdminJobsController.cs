using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// The jobs and workflows of every account for the operator (<c>node/admin/jobs</c>, 04, operator routes, D92). No input, result, log or error message is read, because each of them can quote data.
    /// <para>Operator only: the <c>key</c> header of <c>NodeAdmin.json</c> decides, and a user session, a personal access token, a machine session or a job token opens nothing here. The route works while the node features are off and while the service is stopped.</para>
    /// </summary>
    [ApiController]
    [NodeAdminKey]
    [NodeDatabaseExceptionFilter]
    [ApiExplorerSettings(IgnoreApi = false)]
    [Route("node/admin/jobs")]
    public class NodeAdminJobsController : DiGi.WebAPI.Classes.WebAPIController
    {
        private readonly NodeServiceState nodeServiceState;

        private readonly NodePostgreSQLConverter nodePostgreSQLConverter;

        private readonly NodeAdminConfiguration nodeAdminConfiguration;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAdminJobsController"/> class.
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="nodeAdminConfiguration">The key of the operator routes.</param>
        public NodeAdminJobsController(NodeServiceState nodeServiceState, NodePostgreSQLConverter nodePostgreSQLConverter, NodeAdminConfiguration nodeAdminConfiguration)
        {
            this.nodeServiceState = nodeServiceState;
            this.nodePostgreSQLConverter = nodePostgreSQLConverter;
            this.nodeAdminConfiguration = nodeAdminConfiguration;
        }

        /// <summary>
        /// Lists the jobs and the workflows of every account, newest first: account, script, machine, state, times and error type.
        /// </summary>
        /// <param name="state">Only jobs and workflows in this state, a <see cref="NodeJobStatus"/> number; the workflow states share the numbers, and a state no workflow has gives none.</param>
        /// <param name="nodeId">Only jobs and workflows of this machine.</param>
        /// <param name="take">The largest number of jobs, and of workflows, to return.</param>
        /// <param name="key">The operator key, in the header <c>key</c>.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>200 with a <see cref="NodeAdminJobsResult"/>; 400 for a state that is none; 401 without the operator key; 503 when the database does not answer.</returns>
        [HttpGet("", Name = $"{nameof(NodeAdminJobsController)}_{nameof(GetAsync)}")]
        [ApiExplorerSettings(IgnoreApi = false)]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
        public async Task<IActionResult> GetAsync([FromQuery] int? state = null, [FromQuery] Guid? nodeId = null, [FromQuery] int? take = null, [FromHeader(Name = "key")] string? key = null, CancellationToken cancellationToken = default)
        {
            if (!nodeAdminConfiguration.IsAuthorized(key))
            {
                // The key that was sent is never logged.
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Type}: a request without a valid operator key was refused.", nameof(NodeAdminJobsController));
                return Create.NodeErrorContentResult(StatusCodes.Status401Unauthorized, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The operator key is missing or wrong.");
            }

            NodeJobStatus? nodeJobStatus = state is null ? null : (NodeJobStatus)state.Value;
            if (nodeJobStatus is NodeJobStatus nodeJobStatus_Temp && (nodeJobStatus_Temp == NodeJobStatus.Undefined || !Enum.IsDefined(nodeJobStatus_Temp)))
            {
                return Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "The state is not a job state.");
            }

            int count = Math.Clamp(take ?? DiGi.Node.Constants.Limit.DefaultTake, 1, DiGi.Node.Constants.Limit.MaxTake);

            List<NodeAdminJob>? nodeAdminJobs = await nodePostgreSQLConverter.NodeAdminJobsAsync(nodeJobStatus, nodeId, count, nodeServiceState.NodeStartupGrace.EndsAt, cancellationToken: cancellationToken);

            // A state that only a job can have gives no workflow.
            NodeWorkflowStatus? nodeWorkflowStatus = state is null ? null : (NodeWorkflowStatus)state.Value;
            List<NodeAdminWorkflow>? nodeAdminWorkflows = nodeWorkflowStatus is NodeWorkflowStatus nodeWorkflowStatus_Temp && !Enum.IsDefined(nodeWorkflowStatus_Temp)
                ? []
                : await nodePostgreSQLConverter.NodeAdminWorkflowsAsync(nodeWorkflowStatus, nodeId, count, cancellationToken: cancellationToken);

            if (nodeAdminJobs is null || nodeAdminWorkflows is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            return Content(Core.Convert.ToSystem_String(new NodeAdminJobsResult(nodeAdminJobs, nodeAdminWorkflows))!, "application/json");
        }
    }
}
