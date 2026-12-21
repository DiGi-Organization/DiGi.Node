using Npgsql;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the table <c>node.alarm</c> and its indexes where they are missing. It runs inside the transaction <see cref="TablesAsync"/> holds.
        /// <para>One row per alarm (17 §3.6, D92): its key, how important it is, when it was raised and when it was over, and its data (the text and the name of the machine or step, never a job's input, result or log). A unique index allows one open alarm for each key, so an alarm that is open cannot be raised again.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the command ran, false without a connection.</returns>
        public static async Task<bool> TableAsync_Alarm(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string commandText = $@"
                CREATE TABLE IF NOT EXISTS {Constants.TableName.Alarm} (
                    id uuid PRIMARY KEY,
                    key text NOT NULL,
                    severity smallint NOT NULL,
                    raised_at timestamptz NOT NULL DEFAULT now(),
                    over_at timestamptz,
                    data jsonb
                );

                CREATE UNIQUE INDEX IF NOT EXISTS {Constants.IndexName.AlarmOpen} ON {Constants.TableName.Alarm} (key) WHERE over_at IS NULL;
                CREATE INDEX IF NOT EXISTS {Constants.IndexName.AlarmRaised} ON {Constants.TableName.Alarm} (raised_at DESC);";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;

            await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            return true;
        }
    }
}
