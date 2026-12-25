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
        /// Stores a new saved setup of an account, unless the account holds as many as it may.
        /// <para>The count and the insert are one step under a lock of the account, so two at once cannot both take the last place.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="nodeRunSetup">The setup.</param>
        /// <param name="userId">The account.</param>
        /// <param name="countMax">The most setups an account may hold.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns><see cref="NodeInsertOutcome.Inserted"/>; <see cref="NodeInsertOutcome.LimitReached"/>; <see cref="NodeInsertOutcome.Conflict"/> when the account has a setup of that name; <see cref="NodeInsertOutcome.Unavailable"/> without a connection.</returns>
        public static async Task<NodeInsertOutcome> InsertNodeRunSetupAsync(this NpgsqlConnection? npgsqlConnection, NodeRunSetup? nodeRunSetup, int userId, long countMax, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || nodeRunSetup is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return NodeInsertOutcome.Unavailable;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            await using (NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock(hashtext(@name), @user_id);", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = Constants.TableName.RunSetup });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await using (NpgsqlCommand npgsqlCommand = new($"SELECT count(*) FROM {Constants.TableName.RunSetup} WHERE user_id = @user_id;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
                if (await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is long count && count >= countMax)
                {
                    return NodeInsertOutcome.LimitReached;
                }
            }

            string commandText = $@"
                INSERT INTO {Constants.TableName.RunSetup} (id, user_id, name, package_name, workflow_name, trust, version, parameters, target, node_id, shared_data_writer, last_job_id, last_workflow_id)
                VALUES (@id, @user_id, @name, @package_name, @workflow_name, @trust, @version, @parameters, @target, @node_id, @shared_data_writer, @last_job_id, @last_workflow_id)
                ON CONFLICT (user_id, name) DO NOTHING;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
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
                if (await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 0)
                {
                    return NodeInsertOutcome.Conflict;
                }
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);
            return NodeInsertOutcome.Inserted;
        }
    }
}
