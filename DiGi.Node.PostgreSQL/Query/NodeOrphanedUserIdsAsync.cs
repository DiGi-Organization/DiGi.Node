using Npgsql;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the missing accounts whose data is due for the next step: already released, to be deleted; or missing for longer than the grace, to be released.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="released">True for the accounts released by an earlier run, false for the ones whose grace has ended.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The account ids.</returns>
        public static async Task<int[]> NodeOrphanedUserIdsAsync(this NpgsqlConnection? npgsqlConnection, bool released, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return [];
            }

            string commandText = released
                ? $"SELECT user_id FROM {Constants.TableName.OrphanedAccount} WHERE released_at IS NOT NULL;"
                : $"SELECT user_id FROM {Constants.TableName.OrphanedAccount} WHERE released_at IS NULL AND orphaned_at < now() - @grace;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("grace", NpgsqlTypes.NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.OrphanGrace });

            List<int> result = [];
            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            while (await npgsqlDataReader.ReadAsync(cancellationToken))
            {
                result.Add(npgsqlDataReader.GetInt32(0));
            }

            return [.. result];
        }
    }
}
