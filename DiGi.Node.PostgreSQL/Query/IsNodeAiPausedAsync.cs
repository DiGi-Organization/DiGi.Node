using Npgsql;
using NpgsqlTypes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Says whether all AI models of an account are paused (19 §3).
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when paused.</returns>
        public static async Task<bool> IsNodeAiPausedAsync(this NpgsqlConnection npgsqlConnection, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlCommand npgsqlCommand = new($"SELECT EXISTS (SELECT 1 FROM {Constants.TableName.AiPause} WHERE user_id = @user_id);", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

            return await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is true;
        }
    }
}
