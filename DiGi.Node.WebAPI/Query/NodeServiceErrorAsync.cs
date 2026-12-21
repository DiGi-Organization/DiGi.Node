using DiGi.Node.Constants;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.WebAPI.Classes;
using Microsoft.AspNetCore.Http;
using Npgsql;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Answers why the node features cannot be used now: the kill switch of <c>Node.json</c>, a stored stop of everything, or a database that does not answer.
        /// <para>Every route under <c>node/user/</c> returns this answer when there is one (D36, D93).</para>
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The 503 answer, or null when the node features are on.</returns>
        public static async Task<NodeErrorContentResult?> NodeServiceErrorAsync(this NodeServiceState? nodeServiceState, NodePostgreSQLConverter? nodePostgreSQLConverter, CancellationToken cancellationToken = default)
        {
            if (nodeServiceState is null || !nodeServiceState.NodeConfiguration.Enabled)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, NodeErrorCode.NodeServiceDisabled, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            bool? stopped = null;
            try
            {
                if (nodePostgreSQLConverter is not null)
                {
                    stopped = await nodePostgreSQLConverter.IsNodeServiceStoppedAsync(cancellationToken: cancellationToken);
                }
            }
            catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
            {
                throw;
            }
            catch (Exception exception) when (exception is NpgsqlException or TimeoutException or OperationCanceledException)
            {
                Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the database did not answer ({Error}).", nameof(NodeServiceState), exception.GetType().Name);
            }

            if (stopped is null)
            {
                return Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            return stopped.Value ? Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, NodeErrorCode.NodeServiceDisabled, retryAfterSeconds: Constants.Default.RetryAfterSeconds) : null;
        }
    }
}
