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
        /// Gets the id of the package stored for a content address, so a package published again is answered with the row it already has.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="sha256">The SHA-256 of the ZIP, lowercase hexadecimal.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The id, or null when no package has that hash, when the input is blank, when the table is missing, or without a connection.</returns>
        public static async Task<Guid?> NodePackageIdBySha256Async(this NpgsqlConnection? npgsqlConnection, string? sha256, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(sha256))
            {
                return null;
            }

            await using NpgsqlCommand npgsqlCommand = new($"SELECT id FROM {Constants.TableName.Package} WHERE sha256 = @sha256;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256", NpgsqlDbType.Text) { Value = sha256 });

            try
            {
                return await npgsqlCommand.ExecuteScalarAsync(cancellationToken) as Guid?;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }
    }
}
