using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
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
        /// Reads what is needed to check the map file of a workflow's job: nothing for a job of no workflow and for a package that declares no map.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="outputs">The artifacts of its outputs by their names.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The map of the job, or null when there is nothing to check.</returns>
        public static async Task<NodeJobMap?> NodeJobMapAsync(this NpgsqlConnection? npgsqlConnection, Guid jobId, IReadOnlyDictionary<string, List<string>>? outputs, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || outputs is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT j.workflow_id, p.manifest::text, ARRAY(SELECT a.sha256 FROM {Constants.TableName.Artifact} a WHERE a.sha256 = ANY (j.input_artifacts) AND a.kind = {(int)NodeArtifactKind.Object} ORDER BY a.sha256)
                FROM {Constants.TableName.Job} j JOIN {Constants.TableName.Package} p ON p.id = j.package_id
                WHERE j.id = @job_id AND j.workflow_id IS NOT NULL AND (p.manifest ->> 'Map') IS NOT NULL;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_id", NpgsqlDbType.Uuid) { Value = jobId });

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            if (!await npgsqlDataReader.ReadAsync(cancellationToken))
            {
                return null;
            }

            if (new PackageManifest(JsonNode.Parse(npgsqlDataReader.GetString(1)) as JsonObject).Map is not PackageMap packageMap)
            {
                return null;
            }

            string? sha256 = packageMap.Output is string name && outputs.TryGetValue(name, out List<string>? sha256s) && sha256s.Count == 1 ? sha256s[0] : null;

            return new NodeJobMap(npgsqlDataReader.GetGuid(0), packageMap, sha256, npgsqlDataReader.GetFieldValue<string[]>(2));
        }
    }
}
