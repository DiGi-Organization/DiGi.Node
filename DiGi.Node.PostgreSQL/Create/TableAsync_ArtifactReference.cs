using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the table <c>node.artifact_ref</c> and its indexes where they are missing. It runs inside the transaction <see cref="TablesAsync"/> holds.
        /// <para>The foreign key keeps an artifact from being deleted while an account still refers to it, also when the reference is made at the same moment.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the command ran, false without a connection.</returns>
        public static async Task<bool> TableAsync_ArtifactReference(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string commandText = $@"
                CREATE TABLE IF NOT EXISTS {Constants.TableName.ArtifactReference} (
                    owner_user_id integer NOT NULL,
                    sha256 text NOT NULL REFERENCES {Constants.TableName.Artifact} (sha256),
                    media_type text,
                    file_name text,
                    workflow_id uuid,
                    role smallint NOT NULL,
                    expires_at timestamptz,
                    pinned boolean NOT NULL DEFAULT false,
                    released_at timestamptz,
                    PRIMARY KEY (owner_user_id, sha256)
                );

                ALTER TABLE {Constants.TableName.ArtifactReference} ADD COLUMN IF NOT EXISTS released_at timestamptz;

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.ArtifactReferenceArtifact} ON {Constants.TableName.ArtifactReference} (sha256);

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.ArtifactReferenceWorkflow} ON {Constants.TableName.ArtifactReference} (workflow_id) WHERE workflow_id IS NOT NULL;

                CREATE INDEX IF NOT EXISTS {Constants.IndexName.ArtifactReferenceExpiry} ON {Constants.TableName.ArtifactReference} (expires_at) WHERE NOT pinned;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
