using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the artifacts that the steps of one package made in a workflow, for example everything a server step of the workflow produced.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="packageName">The name of the package of the steps, of any version.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The artifacts, or null when they could not be read.</returns>
        public static async Task<HashSet<string>?> NodeWorkflowStepArtifactsAsync(this NpgsqlConnection? npgsqlConnection, Guid workflowId, string? packageName, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(packageName))
            {
                return null;
            }

            string commandText = $@"
                SELECT jsonb_array_elements_text(o.value)
                FROM {Constants.TableName.WorkflowStep} s CROSS JOIN LATERAL jsonb_each(s.outputs) o
                WHERE s.workflow_id = @workflow_id AND split_part(s.package_hash, '@', 1) = @package_name AND s.outputs IS NOT NULL;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = workflowId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("package_name", NpgsqlDbType.Text) { Value = packageName });

            HashSet<string> result = new(StringComparer.Ordinal);
            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            while (await npgsqlDataReader.ReadAsync(cancellationToken))
            {
                result.Add(npgsqlDataReader.GetString(0));
            }

            return result;
        }
    }
}
