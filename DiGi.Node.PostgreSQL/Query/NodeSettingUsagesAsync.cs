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
        /// Gets what an account uses of the limits that are counted in the database, so nobody meets a limit by surprise (24 §3): the machines it owns, its queued and running jobs, and the jobs it created in the last hour.
        /// <para>The counts are those the limits are checked against when a machine is paired and a job is created.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>One usage per counted limit, keyed by the key of the setting that limits it, or null without a connection or when the counts could not be read.</returns>
        public static async Task<List<NodeSettingUsage>?> NodeSettingUsagesAsync(this NpgsqlConnection? npgsqlConnection, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT
                    (SELECT count(*)
                        FROM {Constants.TableName.NodeAccess} a
                        JOIN {Constants.TableName.Node} n ON n.id = a.node_id
                        WHERE a.user_id = @user_id AND a.role = 1 AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL AND n.revoked_at IS NULL),
                    (SELECT count(*) FROM {Constants.TableName.Job} WHERE user_id = @user_id AND status < 10),
                    (SELECT count(*) FROM {Constants.TableName.Job} WHERE user_id = @user_id AND created_at > now() - interval '1 hour');";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (!await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return null;
                }

                return
                [
                    new NodeSettingUsage("nodes.maxPerAccount", npgsqlDataReader.GetInt64(0)),
                    new NodeSettingUsage("jobs.maxActive", npgsqlDataReader.GetInt64(1)),
                    new NodeSettingUsage("jobs.maxPerHour", npgsqlDataReader.GetInt64(2)),
                ];
            }
            catch (PostgresException postgresException)
            {
                Serilog.Modify.Log(postgresException, "{Method}: the usage of the limits could not be read", nameof(NodeSettingUsagesAsync));
                return null;
            }
        }
    }
}
