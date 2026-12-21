using DiGi.Node.Classes;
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
        /// Gets the notification preferences that count for an account (17 §6): the stored ones over the defaults, with the channels that cannot be muted on.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="userId">The identifier of the account.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>One preference per category, see <see cref="DiGi.Node.Query.NodeNotificationPreferences"/>; the defaults when the account stored none or the table is missing; null without a connection.</returns>
        public static async Task<List<NodeNotificationPreference>?> NodeNotificationPreferencesAsync(this NpgsqlConnection? npgsqlConnection, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            await using NpgsqlCommand npgsqlCommand = new($"SELECT preferences::text FROM {Constants.TableName.NotificationPreference} WHERE user_id = @user_id;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

            try
            {
                string? json = await npgsqlCommand.ExecuteScalarAsync(cancellationToken) as string;
                return DiGi.Node.Query.NodeNotificationPreferences(Create.NodeNotificationPreferencesFromJson(json));
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return DiGi.Node.Query.NodeNotificationPreferences(null);
            }
        }
    }
}
