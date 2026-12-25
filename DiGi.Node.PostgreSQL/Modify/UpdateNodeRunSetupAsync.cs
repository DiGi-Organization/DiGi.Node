using DiGi.Node.Classes;
using DiGi.Node.PostgreSQL.Enums;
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
        /// Writes a changed saved setup of an account over the stored one.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="nodeRunSetup">The setup as it shall be.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns><see cref="NodeInsertOutcome.Inserted"/> when it was written; <see cref="NodeInsertOutcome.NotFound"/> when the account has no such setup; <see cref="NodeInsertOutcome.Conflict"/> when another one has that name; <see cref="NodeInsertOutcome.Unavailable"/> without a connection.</returns>
        public static async Task<NodeInsertOutcome> UpdateNodeRunSetupAsync(this NpgsqlConnection? npgsqlConnection, NodeRunSetup? nodeRunSetup, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || nodeRunSetup is null)
            {
                return NodeInsertOutcome.Unavailable;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.RunSetup}
                SET name = @name, package_name = @package_name, workflow_name = @workflow_name, trust = @trust, version = @version, parameters = @parameters,
                    target = @target, node_id = @node_id, shared_data_writer = @shared_data_writer, last_job_id = @last_job_id, last_workflow_id = @last_workflow_id, updated_at = now()
                WHERE id = @id AND user_id = @user_id;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeRunSetup.Id });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = nodeRunSetup.Name });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("package_name", NpgsqlDbType.Text) { Value = (object?)nodeRunSetup.PackageName ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_name", NpgsqlDbType.Text) { Value = (object?)nodeRunSetup.WorkflowName ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("trust", NpgsqlDbType.Smallint) { Value = (short)nodeRunSetup.Trust });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("version", NpgsqlDbType.Text) { Value = nodeRunSetup.Version });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("parameters", NpgsqlDbType.Jsonb) { Value = nodeRunSetup.ParametersJson });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("target", NpgsqlDbType.Smallint) { Value = (short)nodeRunSetup.Target });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = (object?)nodeRunSetup.NodeId ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("shared_data_writer", NpgsqlDbType.Boolean) { Value = nodeRunSetup.SharedDataWriter });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("last_job_id", NpgsqlDbType.Uuid) { Value = (object?)nodeRunSetup.LastJobId ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("last_workflow_id", NpgsqlDbType.Uuid) { Value = (object?)nodeRunSetup.LastWorkflowId ?? DBNull.Value });

            try
            {
                return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 0 ? NodeInsertOutcome.NotFound : NodeInsertOutcome.Inserted;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UniqueViolation)
            {
                return NodeInsertOutcome.Conflict;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return NodeInsertOutcome.NotFound;
            }
        }
    }
}
