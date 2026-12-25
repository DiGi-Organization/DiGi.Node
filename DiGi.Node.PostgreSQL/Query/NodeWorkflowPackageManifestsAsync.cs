using DiGi.Node.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the manifests of the scripts the steps of a workflow run on machines; the server's own steps have no stored script.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The manifests.</returns>
        public static async Task<List<PackageManifest>> NodeWorkflowPackageManifestsAsync(this NpgsqlConnection npgsqlConnection, Guid workflowId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            string commandText = $@"
                SELECT DISTINCT p.manifest::text FROM {Constants.TableName.WorkflowStep} s
                JOIN {Constants.TableName.Package} p ON p.sha256 = s.package_hash
                WHERE s.workflow_id = @id;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = workflowId });

            List<PackageManifest> result = [];
            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            while (await npgsqlDataReader.ReadAsync(cancellationToken))
            {
                if (JsonNode.Parse(npgsqlDataReader.GetString(0)) is JsonObject jsonObject)
                {
                    result.Add(new PackageManifest(jsonObject));
                }
            }

            return result;
        }
    }
}
