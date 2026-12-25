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
        /// Whether a job of an account is a step of a workflow. The engine gives such a job its input, so it cannot be run again by itself.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="jobId">The job.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True or false, or null when the account has no such job or without a connection.</returns>
        public static async Task<bool?> IsNodeJobOfWorkflowAsync(this NpgsqlConnection? npgsqlConnection, Guid jobId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            await using NpgsqlCommand npgsqlCommand = new($"SELECT workflow_id IS NOT NULL FROM {Constants.TableName.Job} WHERE id = @id AND user_id = @user_id;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = jobId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

            try
            {
                return await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is bool result ? result : null;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }
    }
}
