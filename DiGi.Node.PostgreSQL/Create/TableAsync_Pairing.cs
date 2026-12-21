using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the table <c>node.pairing</c> and its indexes where they are missing. It runs inside the transaction <see cref="TablesAsync"/> holds.
        /// <para>A database created before the column <c>hardware</c> gains it here.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the command ran, false without a connection.</returns>
        public static async Task<bool> TableAsync_Pairing(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string commandText = $@"
                CREATE TABLE IF NOT EXISTS {Constants.TableName.Pairing} (
                    device_code_hash text PRIMARY KEY,
                    user_code text NOT NULL UNIQUE,
                    machine_name text NOT NULL,
                    os_version text,
                    app_version text,
                    hardware jsonb,
                    request_ip_country text,
                    public_key text NOT NULL,
                    key_kind smallint NOT NULL,
                    expires_at timestamptz NOT NULL,
                    approved_user_id integer,
                    approved_email text,
                    approved_name text,
                    node_id uuid,
                    token_issued_at timestamptz
                );
                ALTER TABLE {Constants.TableName.Pairing} ADD COLUMN IF NOT EXISTS hardware jsonb;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
