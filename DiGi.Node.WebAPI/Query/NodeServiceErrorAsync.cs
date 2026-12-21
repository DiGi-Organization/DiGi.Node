using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.WebAPI.Classes;
using Microsoft.AspNetCore.Http;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Answers why the node features cannot be used now: the kill switch of <c>Node.json</c>, a stored stop of everything, or a database that does not answer.
        /// <para>Every route under <c>node/user/</c> returns this answer when there is one (D36, D93). The heartbeat instead answers 200 with the code as its <c>Code</c> (<see cref="NodeServiceCodeAsync"/>).</para>
        /// </summary>
        /// <param name="nodeServiceState">The settings of the running service.</param>
        /// <param name="nodePostgreSQLConverter">The database of the service.</param>
        /// <param name="cancellationToken">The token that cancels the request.</param>
        /// <returns>The 503 answer, or null when the node features are on.</returns>
        public static async Task<NodeErrorContentResult?> NodeServiceErrorAsync(this NodeServiceState? nodeServiceState, NodePostgreSQLConverter? nodePostgreSQLConverter, CancellationToken cancellationToken = default)
        {
            string? code = await nodeServiceState.NodeServiceCodeAsync(nodePostgreSQLConverter, cancellationToken);
            return code is null ? null : Create.NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, code, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
        }
    }
}
