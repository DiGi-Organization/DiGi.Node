using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the newest enabled version of each named script, the system ones and the account's own apart: the two may share a name.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="names">The names of the scripts.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The versions by name and trust; a script with no enabled version is missing; null without a connection.</returns>
        public static async Task<Dictionary<(string Name, PackageTrust Trust), NodePackage>?> NodePackagesNewestAsync(this NpgsqlConnection? npgsqlConnection, IEnumerable<string>? names, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || names is null)
            {
                return null;
            }

            Dictionary<(string Name, PackageTrust Trust), NodePackage> result = [];

            string[] names_Array = names.Distinct().ToArray();
            if (names_Array.Length == 0)
            {
                return result;
            }

            // Newest by the time of publishing, as a run of a disabled version is offered one (NodePackageLatestIdAsync).
            string commandText = $@"
                SELECT DISTINCT ON (p.name, p.owner_user_id) p.id, p.sha256, p.manifest, p.created_at, p.disabled_at, p.name, p.owner_user_id
                FROM {Constants.TableName.Package} p
                WHERE p.name = ANY (@names) AND p.disabled_at IS NULL AND (p.owner_user_id IS NULL OR p.owner_user_id = @user_id)
                ORDER BY p.name, p.owner_user_id, p.created_at DESC, p.id DESC;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("names", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = names_Array });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = userId });

            try
            {
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    if (Create.NodePackage(npgsqlDataReader) is NodePackage nodePackage)
                    {
                        result[((string)npgsqlDataReader["name"], npgsqlDataReader["owner_user_id"] is int ? PackageTrust.User : PackageTrust.System)] = nodePackage;
                    }
                }
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return result;
            }

            return result;
        }
    }
}
