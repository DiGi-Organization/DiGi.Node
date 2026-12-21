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
        /// Says whether an account knows the machine and the job a feed is filtered by (04 §6: an id that is not the caller's is answered as one that does not exist).
        /// <para>An account knows a machine through a grant on it, accepted or not, or through an event it was told about it - so the feed of a machine that was removed stays readable - and a job through one of its own jobs or an event about it.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="userId">The identifier of the account.</param>
        /// <param name="nodeId">The machine, or null when the feed is not filtered by one.</param>
        /// <param name="jobId">The job, or null when the feed is not filtered by one.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when every id given is known to the account, also when none is given; false when one is not; null when it could not be read or without a connection.</returns>
        public static async Task<bool?> HasNodeEventSubjectAsync(this NpgsqlConnection? npgsqlConnection, int userId, Guid? nodeId, Guid? jobId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT
                    (@node_id IS NULL OR EXISTS (SELECT 1 FROM {Constants.TableName.NodeAccess} WHERE user_id = @user_id AND node_id = @node_id)
                        OR EXISTS (SELECT 1 FROM {Constants.TableName.Event} WHERE recipient_user_id = @user_id AND node_id = @node_id))
                    AND (@job_id IS NULL OR EXISTS (SELECT 1 FROM {Constants.TableName.Job} WHERE user_id = @user_id AND id = @job_id)
                        OR EXISTS (SELECT 1 FROM {Constants.TableName.Event} WHERE recipient_user_id = @user_id AND job_id = @job_id));";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = (object?)nodeId ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_id", NpgsqlDbType.Uuid) { Value = (object?)jobId ?? DBNull.Value });

            try
            {
                return await npgsqlCommand.ExecuteScalarAsync(cancellationToken) as bool?;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }
    }
}
