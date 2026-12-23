using DiGi.Node.Classes;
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
        /// Reads system packages, the disabled ones too.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="keys">The packages, each by its SHA-256 or as name@version.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The packages found, or null without a connection.</returns>
        public static async Task<List<NodePackage>?> NodeSystemPackagesAsync(this NpgsqlConnection? npgsqlConnection, IEnumerable<string>? keys, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string commandText = $@"
                SELECT id, sha256, manifest, created_at, disabled_at
                FROM {Constants.TableName.Package}
                WHERE owner_user_id IS NULL AND trust = {(int)DiGi.Node.Enums.PackageTrust.System} AND (sha256 = ANY (@keys) OR name || '@' || version = ANY (@keys));";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("keys", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = (keys ?? []).ToArray() });

            List<NodePackage> result = [];

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            while (await npgsqlDataReader.ReadAsync(cancellationToken))
            {
                if (Create.NodePackage(npgsqlDataReader) is NodePackage nodePackage)
                {
                    result.Add(nodePackage);
                }
            }

            return result;
        }
    }
}
