using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    public partial class NodePostgreSQLConverter
    {
        /// <summary>
        /// Ends what time has ended: claims whose lease ran out, resume windows, unanswered requests, jobs that cannot run and jobs that waited too long.
        /// </summary>
        /// <param name="userIds">The accounts whose jobs are swept, or null for all.</param>
        /// <param name="nodeStartupGrace">The grace after a start of the server, or null for none.</param>
        /// <param name="batchSize">The most rows one step takes.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What the pass changed, or null without a connection.</returns>
        public async Task<NodeSweepResult?> SweepNodeJobsAsync(IEnumerable<int>? userIds, NodeStartupGrace? nodeStartupGrace, int batchSize = 1000, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.SweepNodeJobsAsync(userIds, nodeStartupGrace, batchSize, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// "Stop now, everything": stores the stop and ends every job a machine holds or may take back.
        /// </summary>
        /// <param name="reason">Why the operator stops the service.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request, and the number of jobs it ended.</returns>
        public async Task<NodeStopResult> StopNodeServiceAsync(string? reason, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeStopResult(Enums.NodeTransitionOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.StopNodeServiceAsync(reason, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// "Stop now" of one package: withdraws it and ends each of its jobs that is not finished.
        /// </summary>
        /// <param name="packageId">The package.</param>
        /// <param name="reason">Why the operator stops it.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request, and the number of jobs it ended.</returns>
        public async Task<NodeStopResult> StopNodePackageAsync(Guid packageId, string? reason, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeStopResult(Enums.NodeTransitionOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.StopNodePackageAsync(packageId, reason, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Ends the stop of the whole service.
        /// </summary>
        /// <param name="reason">Why the operator turns the service on.</param>
        /// <param name="nodeStartupGrace">The grace that starts anew, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request.</returns>
        public async Task<NodeStopResult> ResumeNodeServiceAsync(string? reason, NodeStartupGrace? nodeStartupGrace, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeStopResult(Enums.NodeTransitionOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.ResumeNodeServiceAsync(reason, nodeStartupGrace, commandTimeout, cancellationToken);
        }
    }
}
