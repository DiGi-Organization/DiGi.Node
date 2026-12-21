using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets what the bell of an account shows (04 §6, D62): how many events wait, whether one of them pins the bell, and whether the page should keep asking.
        /// <para>An event waits while it is unread and of severity Warning, Decision or Security; a decision that has been resolved no longer waits. It pins the bell when it is a decision or a security event. The page keeps polling when the account has anything to report: an unread event of any severity, a machine, an invitation or a job - an account with none of them asks once per page load.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="userId">The identifier of the account.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The summary; zero events, nothing pinned and no polling when the table is missing; null without a connection.</returns>
        public static async Task<NodeEventSummaryResult?> NodeEventSummaryAsync(this NpgsqlConnection? npgsqlConnection, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT
                    (SELECT count(*) FROM {Constants.TableName.Event} WHERE recipient_user_id = @user_id AND read_at IS NULL AND severity >= @warning AND (severity <> @decision OR resolved_at IS NULL)) AS unread,
                    EXISTS (SELECT 1 FROM {Constants.TableName.Event} WHERE recipient_user_id = @user_id AND read_at IS NULL AND (severity = @security OR (severity = @decision AND resolved_at IS NULL))) AS pinned,
                    EXISTS (SELECT 1 FROM {Constants.TableName.Event} WHERE recipient_user_id = @user_id AND read_at IS NULL)
                        OR EXISTS (SELECT 1 FROM {Constants.TableName.NodeAccess} WHERE user_id = @user_id AND revoked_at IS NULL)
                        OR EXISTS (SELECT 1 FROM {Constants.TableName.Job} WHERE user_id = @user_id) AS poll;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("warning", NpgsqlDbType.Smallint) { Value = (short)NodeEventSeverity.Warning });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("decision", NpgsqlDbType.Smallint) { Value = (short)NodeEventSeverity.Decision });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("security", NpgsqlDbType.Smallint) { Value = (short)NodeEventSeverity.Security });

            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return new NodeEventSummaryResult(0, false, false);
                }

                return new NodeEventSummaryResult((int)(long)npgsqlDataReader["unread"], (bool)npgsqlDataReader["pinned"], (bool)npgsqlDataReader["poll"]);
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return new NodeEventSummaryResult(0, false, false);
            }
        }
    }
}
