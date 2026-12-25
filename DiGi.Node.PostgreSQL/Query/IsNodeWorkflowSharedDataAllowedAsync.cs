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
        /// Says whether a workflow may write shared data as far as the AI permissions go (19 §2): a workflow of the user may; one of
        /// an AI model only when the permissions asked about shared data and the user answered Run.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when it may.</returns>
        public static async Task<bool> IsNodeWorkflowSharedDataAllowedAsync(this NpgsqlConnection npgsqlConnection, Guid workflowId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlCommand npgsqlCommand = new($"SELECT created_by = {(short)NodeJobCreator.User} OR COALESCE((permission ->> 'SharedData')::boolean AND (permission ->> 'Approved')::boolean, false) FROM {Constants.TableName.Workflow} WHERE id = @id;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = workflowId });

            return await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is true;
        }
    }
}
