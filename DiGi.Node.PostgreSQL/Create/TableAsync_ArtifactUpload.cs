using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the table <c>node.artifact_upload</c> and its indexes where they are missing. It runs inside the transaction <see cref="TablesAsync"/> holds.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the command ran, false without a connection.</returns>
        public static async Task<bool> TableAsync_ArtifactUpload(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string commandText = $@"
                CREATE TABLE IF NOT EXISTS {Constants.TableName.ArtifactUpload} (
                    id uuid PRIMARY KEY,
                    user_id integer NOT NULL,
                    job_id uuid,
                    claim_id uuid,
                    output_name text,
                    media_type text,
                    file_name text,
                    kind smallint NOT NULL,
                    sha256 text NOT NULL CHECK (sha256 ~ '^[0-9a-f]{{64}}$'),
                    parts jsonb NOT NULL DEFAULT '[]',
                    updated_at timestamptz NOT NULL DEFAULT now(),
                    committed_at timestamptz
                );

                ALTER TABLE {Constants.TableName.ArtifactUpload} ADD COLUMN IF NOT EXISTS committed_at timestamptz;

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.ArtifactUploadUser} ON {Constants.TableName.ArtifactUpload} (user_id);

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.ArtifactUploadUpdated} ON {Constants.TableName.ArtifactUpload} (updated_at);";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
