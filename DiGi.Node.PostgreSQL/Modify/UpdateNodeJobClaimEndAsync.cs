using DiGi.Node.Classes;
using DiGi.Node.Enums;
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
        /// Writes how a claim ended into its history row, with what the job really used. A later end replaces an earlier one; a measure that is not given keeps its stored value.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="claimId">The claim of the machine.</param>
        /// <param name="nodeJobStatus">The status the job had when the claim ended.</param>
        /// <param name="nodeJobReason">Why it ended.</param>
        /// <param name="nodeJobMeasures">What the job used, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the claim was found.</returns>
        public static async Task<bool> UpdateNodeJobClaimEndAsync(this NpgsqlConnection? npgsqlConnection, Guid claimId, NodeJobStatus nodeJobStatus, NodeJobReason nodeJobReason, NodeJobMeasures? nodeJobMeasures, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string commandText = $@"
                UPDATE {Constants.TableName.JobClaim} SET
                    ended_at = now(),
                    end_status = @end_status,
                    reason = @reason,
                    peak_memory_mib = COALESCE(@peak_memory_mib, peak_memory_mib),
                    cpu_seconds = COALESCE(@cpu_seconds, cpu_seconds),
                    run_seconds = COALESCE(@run_seconds, run_seconds),
                    input_bytes = COALESCE(@input_bytes, input_bytes),
                    output_bytes = COALESCE(@output_bytes, output_bytes),
                    granted_threads = COALESCE(@granted_threads, granted_threads),
                    speed_single = COALESCE(@speed_single, speed_single),
                    units = COALESCE(@units, units)
                WHERE id = @id;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = claimId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("end_status", NpgsqlDbType.Smallint) { Value = (short)nodeJobStatus });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("reason", NpgsqlDbType.Smallint) { Value = (short)nodeJobReason });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("peak_memory_mib", NpgsqlDbType.Integer) { Value = (object?)nodeJobMeasures?.PeakMemoryMiB ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("cpu_seconds", NpgsqlDbType.Double) { Value = (object?)nodeJobMeasures?.CpuSeconds ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("run_seconds", NpgsqlDbType.Double) { Value = (object?)nodeJobMeasures?.RunSeconds ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("input_bytes", NpgsqlDbType.Bigint) { Value = (object?)nodeJobMeasures?.InputBytes ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("output_bytes", NpgsqlDbType.Bigint) { Value = (object?)nodeJobMeasures?.OutputBytes ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("granted_threads", NpgsqlDbType.Integer) { Value = (object?)nodeJobMeasures?.GrantedThreads ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("speed_single", NpgsqlDbType.Integer) { Value = (object?)nodeJobMeasures?.SpeedSingle ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("units", NpgsqlDbType.Bigint) { Value = (object?)nodeJobMeasures?.Units ?? DBNull.Value });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 1;
        }
    }
}
