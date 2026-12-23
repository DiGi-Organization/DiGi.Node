using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads what a claim uploaded for the outputs of its job and compares it with the manifest: an output that takes one needs exactly one element, and a collection may be empty.
        /// <para>The same artifact twice under one name counts once, because a machine that lost an answer sends its output again.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim that uploaded the outputs.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The ids by the names of the outputs, or null for a job that runs no step; and what does not match, or null.</returns>
        public static async Task<(Dictionary<string, List<string>>? Outputs, string? Message)> NodeJobOutputsAsync(this NpgsqlConnection? npgsqlConnection, Guid jobId, Guid claimId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return (null, null);
            }

            string? manifestText;
            await using (NpgsqlCommand npgsqlCommand = new($"SELECT p.manifest::text FROM {Constants.TableName.Job} j JOIN {Constants.TableName.Package} p ON p.id = j.package_id WHERE j.id = @job_id AND (p.manifest ->> 'Kind')::integer = {(int)PackageKind.Step};", npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_id", NpgsqlDbType.Uuid) { Value = jobId });
                manifestText = await npgsqlCommand.ExecuteScalarAsync(cancellationToken) as string;
            }

            if (manifestText is null)
            {
                return (null, null);
            }

            string commandText = $@"
                SELECT u.output_name, u.sha256, a.kind, a.element_count
                FROM {Constants.TableName.ArtifactUpload} u JOIN {Constants.TableName.Artifact} a ON a.sha256 = u.sha256
                WHERE u.job_id = @job_id AND u.claim_id = @claim_id AND u.committed_at IS NOT NULL AND u.output_name IS NOT NULL
                ORDER BY u.committed_at, u.id;";

            Dictionary<string, List<string>> outputs = new(StringComparer.Ordinal);
            Dictionary<string, long> dictionary_ElementCount = new(StringComparer.Ordinal);
            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_id", NpgsqlDbType.Uuid) { Value = jobId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("claim_id", NpgsqlDbType.Uuid) { Value = claimId });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    string name = npgsqlDataReader.GetString(0);
                    string sha256 = npgsqlDataReader.GetString(1);
                    if (!outputs.TryGetValue(name, out List<string>? sha256s))
                    {
                        outputs[name] = sha256s = [];
                    }

                    if (!sha256s.Contains(sha256))
                    {
                        sha256s.Add(sha256);
                        dictionary_ElementCount[name] = dictionary_ElementCount.GetValueOrDefault(name) + (npgsqlDataReader.GetInt16(2) == (short)NodeArtifactKind.File ? 1 : npgsqlDataReader["element_count"] as int? ?? 0);
                    }
                }
            }

            List<PackagePort> packagePorts = new PackageManifest(JsonNode.Parse(manifestText) as JsonObject).Outputs ?? [];
            PackagePort? packagePort_Wrong = packagePorts.Find(x => x.Count == PackagePortCount.One && (x.Name is null || dictionary_ElementCount.GetValueOrDefault(x.Name) != 1));
            string? message = packagePort_Wrong is null ? null : $"The output '{packagePort_Wrong.Name}' must hold exactly one element.";

            return (outputs, message ?? (outputs.Keys.Any(x => !packagePorts.Exists(y => y.Name == x)) ? "An output is not declared by the package." : null));
        }
    }
}
