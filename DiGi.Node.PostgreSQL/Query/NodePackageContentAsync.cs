using Npgsql;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the content of the ZIP of the package.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="packageId">The identifier of the package.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The content of the ZIP of the package, or null when it could not be read; a caller that cannot read it gives out nothing.</returns>
        public static async Task<byte[]?> NodePackageContentAsync(this NpgsqlConnection? npgsqlConnection, Guid packageId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            await using NpgsqlCommand npgsqlCommand = new($"SELECT content, content_path FROM {Constants.TableName.Package} WHERE id = @id;", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("@id", packageId));

            bool packageExists = false;
            string? contentPath = null;

            try
            {
                await using (NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken))
                {
                    if (await npgsqlDataReader.ReadAsync(cancellationToken))
                    {
                        packageExists = true;

                        if (!npgsqlDataReader.IsDBNull(0))
                        {
                            return (byte[])npgsqlDataReader.GetValue(0);
                        }

                        if (!npgsqlDataReader.IsDBNull(1))
                        {
                            contentPath = npgsqlDataReader.GetString(1);
                        }
                    }
                }
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }

            if (!packageExists)
            {
                return null;
            }

            if (contentPath is not null && File.Exists(contentPath))
            {
                return await File.ReadAllBytesAsync(contentPath, cancellationToken);
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Method}: the file of package {PackageId} is missing", nameof(NodePackageContentAsync), packageId);
            return null;
        }
    }
}