using Npgsql;
using NpgsqlTypes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Counts the queued and the running standalone jobs and the running workflows AI models started (19 §3).
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The two numbers.</returns>
        public static async Task<(int Queued, int Running)> NodeAiJobCountsAsync(this NpgsqlConnection npgsqlConnection, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            string commandText = $@"
                SELECT
                    (SELECT count(*) FROM {Constants.TableName.Job} WHERE user_id = @user_id AND workflow_id IS NULL AND created_by IN (2, 3) AND status IN (1, 5))::integer,
                    (SELECT count(*) FROM {Constants.TableName.Job} WHERE user_id = @user_id AND workflow_id IS NULL AND created_by IN (2, 3) AND status IN (2, 3, 4))::integer
                        + (SELECT count(*) FROM {Constants.TableName.Workflow} WHERE owner_user_id = @user_id AND created_by IN (2, 3) AND status = 3)::integer;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            await npgsqlDataReader.ReadAsync(cancellationToken);

            return (npgsqlDataReader.GetInt32(0), npgsqlDataReader.GetInt32(1));
        }
    }
}
