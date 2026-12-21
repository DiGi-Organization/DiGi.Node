using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the answer whether the operator has stopped the whole service.
        /// <para>A database that holds no tables yet has stopped nothing: every table is created at the first write, so a missing one reads as not stopped rather than as unreachable.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True or false, or null when it could not be read; a caller that cannot read it gives out nothing.</returns>
        public static async Task<bool?> IsNodeServiceStoppedAsync(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            await using NpgsqlCommand npgsqlCommand = new($"SELECT EXISTS (SELECT 1 FROM {Constants.TableName.ServiceStop} WHERE resumed_at IS NULL);", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            try
            {
                return await npgsqlCommand.ExecuteScalarAsync(cancellationToken) as bool?;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return false;
            }
        }
    }
}
