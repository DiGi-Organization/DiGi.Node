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
        /// Answers why the node features cannot be used now, as a stable code: the kill switch of <c>Node.json</c> or a stored stop of everything (<see cref="DiGi.Node.Constants.NodeErrorCode.NodeServiceDisabled"/>), or a database that does not answer (<see cref="DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable"/>).
        /// <para>Routes under <c>node/user/</c> answer 503 with this code (D36, D93); the heartbeat answers 200 with it as its <c>Code</c>, because a machine keeps heartbeating while the service is off.</para>
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The code, or null when the node features are on.</returns>
        public static async Task<string?> NodeServiceCodeAsync(this NodeServiceState? nodeServiceState, NodePostgreSQLConverter? nodePostgreSQLConverter, CancellationToken cancellationToken = default)
        {
            if (nodeServiceState is null || !nodeServiceState.NodeConfiguration.Enabled)
            {
                return DiGi.Node.Constants.NodeErrorCode.NodeServiceDisabled;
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
                return DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable;
            }

            return stopped.Value ? DiGi.Node.Constants.NodeErrorCode.NodeServiceDisabled : null;
        }
    }
}
