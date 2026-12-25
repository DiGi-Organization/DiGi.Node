using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Numbers the finished jobs of a workflow's maps that have no number yet, so a caller can ask for what is new since a number.
        /// <para>The numbers are given by the reader and one reader at a time, so a later number is never seen before an earlier one, however the jobs finished.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of jobs numbered now.</returns>
        public static async Task<int> SetNodeJobMapSerialsAsync(this NpgsqlConnection? npgsqlConnection, Guid workflowId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return 0;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            await using (NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock(hashtext(@name));", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = string.Concat(Constants.AdvisoryLockName.MapSerial, workflowId.ToString("N")) });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            string commandText = $@"
                UPDATE {Constants.TableName.Job} j SET map_serial = nextval('{Constants.TableName.MapSerial}')
                FROM {Constants.TableName.Package} p
                WHERE p.id = j.package_id AND j.workflow_id = @workflow_id AND j.map_serial IS NULL AND j.status >= 10 AND (p.manifest ->> 'Map') IS NOT NULL;";

            int result;
            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("workflow_id", NpgsqlDbType.Uuid) { Value = workflowId });
                result = await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);
            return result;
        }
    }
}
