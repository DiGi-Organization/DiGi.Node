using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Records the run the user started from a saved setup: it becomes the "last time" the next differences are measured against (25 §6).
        /// <para>Only a run of the user themself is recorded: what an AI model starts must not change what the user's next click does.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="id">The setup.</param>
        /// <param name="userId">The account.</param>
        /// <param name="jobId">The job, or null for a workflow.</param>
        /// <param name="workflowId">The workflow, or null for a job.</param>
        /// <param name="version">The version that was run.</param>
        /// <param name="sharedDataWriter">Whether the account could write shared data.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when it was recorded, false when the account has no such setup, null without a connection.</returns>
        public static async Task<bool?> SetNodeRunSetupRunAsync(
            this NpgsqlConnection? npgsqlConnection,
            Guid id,
            int userId,
            Guid? jobId,
            Guid? workflowId,
            string version,
            bool sharedDataWriter,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.RunSetup}
                SET last_job_id = @last_job_id, last_workflow_id = @last_workflow_id, version = @version, shared_data_writer = @shared_data_writer
                WHERE id = @id AND user_id = @user_id;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = id });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("last_job_id", NpgsqlDbType.Uuid) { Value = (object?)jobId ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("last_workflow_id", NpgsqlDbType.Uuid) { Value = (object?)workflowId ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("version", NpgsqlDbType.Text) { Value = version });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("shared_data_writer", NpgsqlDbType.Boolean) { Value = sharedDataWriter });

            try
            {
                return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) != 0;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return false;
            }
        }
    }
}
