using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the jobs the machine must stop (04 §3): every job it holds whose stored state is <see cref="DiGi.Node.Enums.NodeJobStatus.CancelRequested"/>, with the reason the server recorded.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, or null.</param>
        /// <param name="nodeId">The identifier of the machine.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The jobs to stop with their reasons; an empty list when there is none, or null when the table is missing or without a connection.</returns>
        public static async Task<List<DiGi.Node.Classes.NodeJobCancellation>?> NodeJobCancellationsAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            string status_CancelRequested = ((int)NodeJobStatus.CancelRequested).ToString(CultureInfo.InvariantCulture);

            await using NpgsqlCommand npgsqlCommand = new($"SELECT id, reason FROM {Constants.TableName.Job} WHERE claimed_node_id = @node_id AND status = {status_CancelRequested};", npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = nodeId });

            try
            {
                List<DiGi.Node.Classes.NodeJobCancellation> nodeJobCancellations = [];
                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    nodeJobCancellations.Add(new DiGi.Node.Classes.NodeJobCancellation((Guid)npgsqlDataReader["id"], (NodeJobReason)(short)npgsqlDataReader["reason"]));
                }

                return nodeJobCancellations;
            }
            catch (PostgresException postgresException) when (postgresException.SqlState == PostgresErrorCodes.UndefinedTable)
            {
                return null;
            }
        }
    }
}
