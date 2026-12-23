using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Tells whether the server may go on with a step of a workflow: the workflow has not ended and not everything is stopped.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The answer, or null when it is not known.</returns>
        public static async Task<bool?> IsNodeWorkflowActiveAsync(this NpgsqlConnection? npgsqlConnection, Guid workflowId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            await using (NpgsqlCommand npgsqlCommand = new($"SELECT EXISTS (SELECT 1 FROM {Constants.TableName.Workflow} WHERE id = @id AND status = {(int)NodeWorkflowStatus.Running});", npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = workflowId });
                if (await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is not true)
                {
                    return false;
                }
            }

            return !await npgsqlConnection.IsNodeServiceStoppedAsync(commandTimeout, cancellationToken);
        }
    }
}
