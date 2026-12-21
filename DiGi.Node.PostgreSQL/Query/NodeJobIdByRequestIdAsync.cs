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
        /// Gets the id of the job an account already created with a request id, so a repeated request answers with the job it started instead of starting another one.
        /// <para>The lookup uses the unique index on <c>(user_id, request_id)</c> of the job table, so at most one job carries a given request id for a given account.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userId">The account that created the job.</param>
        /// <param name="requestId">The request id the account sent.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The id of the job, or null when no job of the account carries the request id, when the request id is empty, when the table is missing, or without a connection.</returns>
        public static async Task<Guid?> NodeJobIdByRequestIdAsync(this NpgsqlConnection? npgsqlConnection, int userId, Guid requestId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || requestId == Guid.Empty)
            {
                return null;
            }

            string commandText = $@"
                SELECT id
                FROM {Constants.TableName.Job}
                WHERE user_id = @user_id AND request_id = @request_id
                LIMIT 1;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("request_id", NpgsqlDbType.Uuid) { Value = requestId });

            try
            {
                object? scalar = await npgsqlCommand.ExecuteScalarAsync(cancellationToken);
                return scalar is Guid jobId ? jobId : null;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }
    }
}