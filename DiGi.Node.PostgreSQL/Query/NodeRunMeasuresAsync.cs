using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads what the account's own finished jobs of a package and version measured, the newest first, at most 200 (25 §3.2). Another account's jobs are never read.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userId">The account.</param>
        /// <param name="name">The name of the package.</param>
        /// <param name="version">The version of the package.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The measures, or null without a connection.</returns>
        public static async Task<List<NodeRunMeasure>?> NodeRunMeasuresAsync(this NpgsqlConnection? npgsqlConnection, int userId, string? name, string? version, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(version))
            {
                return [];
            }

            string commandText = $@"
                SELECT c.cpu_seconds, c.speed_single, c.units, j.element_count, c.granted_threads, c.input_bytes, c.output_bytes
                FROM {Constants.TableName.Job} j
                JOIN {Constants.TableName.Package} p ON p.id = j.package_id
                JOIN {Constants.TableName.JobClaim} c ON c.job_id = j.id
                WHERE j.user_id = @user_id AND p.name = @name AND p.version = @version AND j.status = {(int)NodeJobStatus.Succeeded}
                  AND c.end_status = {(int)NodeJobStatus.Succeeded} AND c.cpu_seconds > 0 AND c.speed_single > 0 AND c.granted_threads > 0
                ORDER BY c.ended_at DESC
                LIMIT {DiGi.Node.Constants.Estimate.MeasureCountMax};";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = name });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("version", NpgsqlDbType.Text) { Value = version });

            try
            {
                List<NodeRunMeasure> result = [];

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    result.Add(new NodeRunMeasure(
                        (double)npgsqlDataReader["cpu_seconds"],
                        (int)npgsqlDataReader["speed_single"],
                        npgsqlDataReader["units"] as long?,
                        (int)npgsqlDataReader["element_count"],
                        (int)npgsqlDataReader["granted_threads"],
                        npgsqlDataReader["input_bytes"] as long?,
                        npgsqlDataReader["output_bytes"] as long?));
                }

                return result;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return [];
            }
        }
    }
}
