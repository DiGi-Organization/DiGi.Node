using DiGi.Node.Classes;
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
        /// Reads the machines an account has an accepted grant on, with that grant, the queued jobs that name each and the jobs each holds.
        /// </summary>
        /// <param name="userId">The account.</param>
        /// <param name="graceEndsAt">The end of the startup grace, for the derived status of the held jobs.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The machines, oldest first; empty when there are none; null without a connection.</returns>
        public async Task<List<NodeUserMachineResult>?> NodeUserMachineResultsAsync(int userId, DateTimeOffset? graceEndsAt = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeUserMachineResultsAsync(npgsqlConnection, userId, graceEndsAt, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads the packages an account may run: the enabled system packages next to the ones the account owns.
        /// </summary>
        /// <param name="userId">The identifier of the account whose own packages are included next to the system packages.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The packages ordered by name, then created_at descending, then id, or an empty list when the table is missing; null without a connection.</returns>
        public async Task<List<NodePackage>?> NodePackagesAsync(int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodePackagesAsync(npgsqlConnection, userId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads the package with the given id that the account may see, disabled ones included.
        /// </summary>
        /// <param name="packageId">The id of the package.</param>
        /// <param name="userId">The account that asks for it.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The package, or null when the input is empty, when no row matches, when the table is missing, or without a connection.</returns>
        public async Task<NodePackage?> NodePackageAsync(Guid packageId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodePackageAsync(npgsqlConnection, packageId, userId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads the id of the newest enabled version of a script that the account may see.
        /// </summary>
        /// <param name="name">The name of the script.</param>
        /// <param name="userId">The user whose owned rows count alongside the rows owned by no user.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The id, or null when no enabled row matches, when the input is blank, when the table is missing, or without a connection.</returns>
        public async Task<Guid?> NodePackageLatestIdAsync(string? name, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodePackageLatestIdAsync(npgsqlConnection, name, userId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads the last log lines of a job, oldest first.
        /// </summary>
        /// <param name="jobId">The job whose log lines are read.</param>
        /// <param name="count">The number of log lines to read, at least 1.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The log lines, oldest first, or an empty list when the job is empty, when the input is unusable, when the table is missing; null without a connection.</returns>
        public async Task<List<string>?> NodeJobLogLinesAsync(Guid jobId, int count = 200, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeJobLogLinesAsync(npgsqlConnection, jobId, count, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads what the last ended claim of a job really used (25 §1). The caller has checked that the job is the account's own.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The measures, or null when no claim reported one or without a connection.</returns>
        public async Task<NodeJobMeasures?> NodeJobMeasuresAsync(Guid jobId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeJobMeasuresAsync(npgsqlConnection, jobId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Reads the id of the job an account already created with a request id, so a repeated request answers with the job it started instead of starting another one.
        /// </summary>
        /// <param name="userId">The account that created the job.</param>
        /// <param name="requestId">The request id the account sent.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The id of the job, or null when no job of the account carries the request id, when the request id is empty, when the table is missing, or without a connection.</returns>
        public async Task<Guid?> NodeJobIdByRequestIdAsync(int userId, Guid requestId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeJobIdByRequestIdAsync(npgsqlConnection, userId, requestId, commandTimeout, cancellationToken);
        }
    }
}