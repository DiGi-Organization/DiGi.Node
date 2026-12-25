using DiGi.Node.Classes;
using DiGi.Node.Enums;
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
        /// Reads the saved setups of an account with their last run. What differs and the version a run would take are not read here: they come from the scripts, the machines and the files as they are now.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userId">The account.</param>
        /// <param name="id">One setup, or null for all of them.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The setups ordered by name; empty when there are none or the table does not exist yet; null without a connection.</returns>
        public static async Task<List<NodeRunSetupResult>?> NodeRunSetupResultsAsync(this NpgsqlConnection? npgsqlConnection, int userId, Guid? id = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT s.id, s.name, s.package_name, s.workflow_name, s.trust, s.version, s.parameters::text AS parameters, s.target, s.node_id,
                    s.shared_data_writer, s.last_job_id, s.last_workflow_id, s.created_at, s.updated_at,
                    j.status AS job_status, w.status AS workflow_status,
                    COALESCE(j.created_at, w.created_at) AS run_at, COALESCE(j.finished_at, w.finished_at) AS run_finished_at
                FROM {Constants.TableName.RunSetup} s
                LEFT JOIN {Constants.TableName.Job} j ON j.id = s.last_job_id AND j.user_id = s.user_id
                LEFT JOIN {Constants.TableName.Workflow} w ON w.id = s.last_workflow_id AND w.owner_user_id = s.user_id
                WHERE s.user_id = @user_id AND (@id IS NULL OR s.id = @id)
                ORDER BY s.name, s.id;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = (object?)id ?? DBNull.Value });

            List<NodeRunSetupResult> result = [];
            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    NodeRunSetup nodeRunSetup = new(
                        (Guid)npgsqlDataReader["id"],
                        (string)npgsqlDataReader["name"],
                        npgsqlDataReader["package_name"] as string,
                        npgsqlDataReader["workflow_name"] as string,
                        (PackageTrust)(short)npgsqlDataReader["trust"],
                        (string)npgsqlDataReader["version"],
                        (string)npgsqlDataReader["parameters"],
                        (NodeJobTarget)(short)npgsqlDataReader["target"],
                        npgsqlDataReader["node_id"] as Guid?,
                        (bool)npgsqlDataReader["shared_data_writer"],
                        npgsqlDataReader["last_job_id"] as Guid?,
                        npgsqlDataReader["last_workflow_id"] as Guid?,
                        new DateTimeOffset((DateTime)npgsqlDataReader["created_at"]),
                        new DateTimeOffset((DateTime)npgsqlDataReader["updated_at"]));

                    result.Add(new NodeRunSetupResult(
                        nodeRunSetup,
                        null,
                        null,
                        null,
                        npgsqlDataReader["run_at"] is DateTime runAt ? new DateTimeOffset(runAt) : null,
                        npgsqlDataReader["run_finished_at"] is DateTime runFinishedAt ? new DateTimeOffset(runFinishedAt) : null,
                        npgsqlDataReader["job_status"] is short jobStatus ? (NodeJobStatus)jobStatus : null,
                        npgsqlDataReader["workflow_status"] is short workflowStatus ? (NodeWorkflowStatus)workflowStatus : null));
                }
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return [];
            }

            return result;
        }
    }
}
