using DiGi.Node.PostgreSQL.Interfaces;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// Reads the database <c>node_main</c>: machines, packages, jobs, events and settings.
    /// </summary>
    public partial class NodePostgreSQLConverter : INodePostgreSQLConverter
    {
        /// <summary>
        /// Gets the contract <see cref="DiGi.Node.Classes.Node"/> of the machine with the given identifier from <c>SELECT * FROM node.node</c>.
        /// </summary>
        /// <param name="nodeId">The identifier of the machine.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The contract of the machine, or null when there is no such machine, when the table is missing, or without a connection; a caller that cannot read it gives out nothing.</returns>
        public async Task<DiGi.Node.Classes.Node?> NodeAsync(Guid nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeAsync(npgsqlConnection, nodeId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the machines an account may use, that is the nodes whose access grant for the account is accepted and not revoked.
        /// </summary>
        /// <param name="userId">The identifier of the account whose usable machines are asked for.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The usable machines ordered by creation and identifier, an empty list when there is none or the table is missing, or null without a connection.</returns>
        public async Task<List<DiGi.Node.Classes.Node>?> NodesAsync(int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodesAsync(npgsqlConnection, userId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the job of the account from <c>node.job</c>; an account reads only its own jobs.
        /// </summary>
        /// <param name="jobId">The identifier of the job.</param>
        /// <param name="userId">The identifier of the account that owns the job.</param>
        /// <param name="graceEndsAt">The end of the grace after a start of the server, before which no claim reads as interrupted, or null.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The <see cref="DiGi.Node.Classes.NodeJob"/>, or null when there is none, when the account does not own it, when the table is missing, or without a connection.</returns>
        public async Task<DiGi.Node.Classes.NodeJob?> NodeJobAsync(Guid jobId, int userId, DateTimeOffset? graceEndsAt = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeJobAsync(npgsqlConnection, jobId, userId, graceEndsAt, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the jobs of one account, newest first.
        /// </summary>
        /// <param name="userId">The identifier of the account.</param>
        /// <param name="count">The maximum number of jobs to read.</param>
        /// <param name="graceEndsAt">The end of the grace after a start of the server, before which no claim reads as interrupted, or null.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The jobs, newest first; an empty list when there is none or the table is missing, or null when it could not be read or without a connection.</returns>
        public async Task<List<DiGi.Node.Classes.NodeJob>?> NodeJobsAsync(int userId, int count = 100, DateTimeOffset? graceEndsAt = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeJobsAsync(npgsqlConnection, userId, count, graceEndsAt, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the content of the ZIP of the package.
        /// </summary>
        /// <param name="packageId">The identifier of the package.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The content of the ZIP of the package, or null when it could not be read, when the package is missing, or without a connection; a caller that cannot read it gives out nothing.</returns>
        public async Task<byte[]?> NodePackageContentAsync(Guid packageId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodePackageContentAsync(npgsqlConnection, packageId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets every setting as it counts now, for an account or for everybody.
        /// <para>Without a stored value a setting has its default. Where the values of two levels break a pair of settings that depend on each other, the stricter value counts for both (24 §7 rule 3). A stored value outside its range is logged as an error.</para>
        /// </summary>
        /// <param name="userId">The account, or null for the values for everybody.</param>
        /// <param name="ahead">How far ahead to look, so that a change that still waits counts, or null for the values in effect now.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The settings, or null when the stored values could not be read or without a connection; a caller then deletes nothing and adds nothing.</returns>
        public async Task<List<DiGi.Node.Classes.NodeSettingResult>?> NodeSettingResultsAsync(int? userId, TimeSpan? ahead = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeSettingResultsAsync(npgsqlConnection, userId, ahead, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the answer whether the operator has stopped the whole service.
        /// </summary>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True or false, or null when it could not be read or without a connection; a caller that cannot read it gives out nothing.</returns>
        public async Task<bool?> IsNodeServiceStoppedAsync(int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.IsNodeServiceStoppedAsync(npgsqlConnection, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the pairing request with the given user code from <c>SELECT * FROM node.pairing</c>: the eight characters the user typed identify it.
        /// </summary>
        /// <param name="userCode">The eight characters shown in the tray and typed by the user.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The pairing request, or null when there is none, when the code is blank, when the table is missing, or without a connection; a caller that cannot read it gives out nothing.</returns>
        public async Task<DiGi.Node.Classes.NodePairing?> NodePairingByUserCodeAsync(string? userCode, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodePairingByUserCodeAsync(npgsqlConnection, userCode, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the pairing request with the given device code from <c>SELECT * FROM node.pairing</c>: the SHA-256 (hexadecimal) of the secret device code identifies it.
        /// </summary>
        /// <param name="deviceCodeHash">The SHA-256 (hexadecimal) of the secret device code; the identifier of the pairing row.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The pairing request, or null when there is none, when the code is blank, when the table is missing, or without a connection; a caller that cannot read it gives out nothing.</returns>
        public async Task<DiGi.Node.Classes.NodePairing?> NodePairingByDeviceCodeAsync(string? deviceCodeHash, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodePairingByDeviceCodeAsync(npgsqlConnection, deviceCodeHash, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the machine of a live session and the hash of the public key that signed it.
        /// <para>Deny by default: a session that has expired and a machine that is revoked both resolve to nothing, so the caller answers 401.</para>
        /// </summary>
        /// <param name="tokenHash">The hash of the session token the request carries.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The machine and the key hash, or null when the session is unknown or expired, the machine is revoked, the table is missing, or without a connection; a caller then refuses the request.</returns>
        public async Task<NodeSessionLookupResult?> NodeSessionAsync(string? tokenHash, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeSessionAsync(npgsqlConnection, tokenHash, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the key material of the machine with the given identifier: the key that signs its requests now, and the one that waits for its confirmation.
        /// <para>The contract <see cref="DiGi.Node.Classes.Node"/> deliberately carries no part of it.</para>
        /// </summary>
        /// <param name="nodeId">The identifier of the machine.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The key material of the machine, or null when there is no such machine, when the table is missing, or without a connection; a caller that cannot read it gives out nothing.</returns>
        public async Task<NodeKeyResult?> NodeKeyAsync(Guid nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeKeyAsync(npgsqlConnection, nodeId, commandTimeout, cancellationToken);
        }
    }
}