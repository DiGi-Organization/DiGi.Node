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
        /// Gets the jobs of one account, newest first, without their input, checkpoint and result.
        /// </summary>
        /// <param name="userId">The identifier of the account.</param>
        /// <param name="count">The maximum number of jobs to read.</param>
        /// <param name="graceEndsAt">The end of the grace after a start of the server, before which no claim reads as interrupted, or null.</param>
        /// <param name="nodeJobStatus">The status to keep, as it reads now; null keeps every job.</param>
        /// <param name="isStandalone">The answer whether only jobs that belong to no workflow are read.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The jobs, newest first; an empty list when there is none or the table is missing, or null when it could not be read or without a connection.</returns>
        public async Task<List<DiGi.Node.Classes.NodeJob>?> NodeJobsAsync(
            int userId,
            int count = 100,
            DateTimeOffset? graceEndsAt = null,
            DiGi.Node.Enums.NodeJobStatus? nodeJobStatus = null,
            bool isStandalone = false,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeJobsAsync(npgsqlConnection, userId, count, graceEndsAt, nodeJobStatus, isStandalone, commandTimeout, cancellationToken);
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
        /// Says whether the account owned the machine until its removal, as <c>DiGi.Node.PostgreSQL.Query.IsNodeRemovedFromOwnerAsync</c> documents it.
        /// </summary>
        /// <param name="nodeId">The identifier of the machine.</param>
        /// <param name="userId">The account.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the removal of the machine ended the owner grant of the account, false otherwise, or null when it could not be read.</returns>
        public async Task<bool?> IsNodeRemovedFromOwnerAsync(Guid nodeId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.IsNodeRemovedFromOwnerAsync(npgsqlConnection, nodeId, userId, commandTimeout, cancellationToken);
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

        /// <summary>
        /// Gets the jobs the machine must stop (04 §3, §5.1), as <c>DiGi.Node.PostgreSQL.Query.NodeJobCancellationsAsync</c> documents them.
        /// </summary>
        /// <param name="nodeId">The identifier of the machine.</param>
        /// <param name="nodeHeldJobs">The jobs the machine says it holds, or null.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The jobs to stop with their reasons; an empty list when there is none, or null when the table is missing or without a connection.</returns>
        public async Task<List<DiGi.Node.Classes.NodeJobCancellation>?> NodeJobCancellationsAsync(Guid nodeId, IEnumerable<DiGi.Node.Classes.NodeHeldJob>? nodeHeldJobs = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeJobCancellationsAsync(npgsqlConnection, nodeId, nodeHeldJobs, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the answer whether the machine could claim a job right now: the <c>jobAvailable</c> of the heartbeat (04 §3), an EXISTS form of the job selection of the claim (05 §4) in <c>DiGi.Node.PostgreSQL.Query.HasClaimableNodeJobAsync</c>, which documents the conditions it copies from the claim and those it cannot reproduce.
        /// </summary>
        /// <param name="nodeId">The identifier of the machine.</param>
        /// <param name="minimumWindowsBuild">The oldest Windows build that may run jobs, or null for no minimum.</param>
        /// <param name="isStepAllowed">False while the disk of the artifacts is nearly full: no job of a step is given out then (18 §4.6).</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when a job could be claimed now, false when none could (a machine that is gone or not ready included); null when the answer is unknown: the table is missing or without a connection.</returns>
        public async Task<bool?> HasClaimableNodeJobAsync(Guid nodeId, int? minimumWindowsBuild, bool isStepAllowed = true, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.HasClaimableNodeJobAsync(npgsqlConnection, nodeId, minimumWindowsBuild, null, isStepAllowed, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the serial of the events about the machine (04 §3): the microseconds since the epoch of the newest event, a number that only grows as events are written, so the tray refetches them when the server's is higher.
        /// </summary>
        /// <param name="nodeId">The identifier of the machine.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The serial, 0 when no event was written yet; null when the table is missing or without a connection.</returns>
        public async Task<long?> NodeEventSerialAsync(Guid nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeEventSerialAsync(npgsqlConnection, nodeId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the serial of the access grants of the machine (04 §3): the microseconds since the epoch of the newest change of any grant of the machine, revoked ones included, so a revocation counts.
        /// </summary>
        /// <param name="nodeId">The identifier of the machine.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The serial, 0 when no grant was written yet; null when the table is missing or without a connection.</returns>
        public async Task<long?> NodeAccessSerialAsync(Guid nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeAccessSerialAsync(npgsqlConnection, nodeId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the pieces of the answer to a claim of a job (04 §4.1) that the row of <c>node.job</c> does not carry, for the machine that holds the claim.
        /// <para>They are the package of the job, its execution rules, the limits and the reservation of the job, the job owner as the claiming machine sees it, and the capabilities of the manifest. A piece no row carries is null; the SHA-256 of the manifest and a per-job processor cap are never filled, because no row stores them.</para>
        /// </summary>
        /// <param name="jobId">The job the machine claimed.</param>
        /// <param name="nodeId">The machine that holds the claim; its access row gives the owner.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The details of the claim answer, or null when there is no such job, when an identifier is empty, when the table is missing, or without a connection.</returns>
        public async Task<NodeJobClaimDetails?> NodeJobClaimDetailsAsync(Guid jobId, Guid nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeJobClaimDetailsAsync(npgsqlConnection, jobId, nodeId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the job a live delivery token belongs to (the token of D20, 04 §4.2).
        /// <para>The hash matches the row, the result of the claim the token was issued under would still be taken, and the token has not expired.</para>
        /// </summary>
        /// <param name="deliveryTokenHash">The SHA-256 of the delivery token.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The job the token belongs to, or null when the token is unknown, expired or no longer bound to the claim of the job, when the hash is blank, when the table is missing, or without a connection.</returns>
        public async Task<DiGi.Node.Classes.NodeJob?> NodeJobByDeliveryTokenAsync(string? deliveryTokenHash, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeJobByDeliveryTokenAsync(npgsqlConnection, deliveryTokenHash, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the package with the given SHA-256 that a job of this machine needs (04 §4): only a package a live lease of the machine references.
        /// </summary>
        /// <param name="sha256">The SHA-256 of the package ZIP.</param>
        /// <param name="nodeId">The machine that must hold the lease.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The package, or null when no live lease of the machine references it, when the input is blank, when the table is missing, or without a connection.</returns>
        public async Task<DiGi.Node.Classes.NodePackage?> NodePackageForNodeBySha256Async(string? sha256, Guid nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodePackageForNodeBySha256Async(npgsqlConnection, sha256, nodeId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Says whether a machine made the given claim of a job, so a lost lease is told from somebody else's job.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="nodeId">The machine.</param>
        /// <param name="claimId">The claim.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the history of the job holds that claim of that machine; false when not, or without a connection.</returns>
        public async Task<bool> HasNodeJobClaimAsync(Guid jobId, Guid nodeId, Guid claimId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return false;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.HasNodeJobClaimAsync(npgsqlConnection, jobId, nodeId, claimId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the machine whose live claim holds a job now (04 §4.3): null for a terminal or unclaimed job, which is a state conflict for the caller instead of someone else's resource.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The machine that holds the live claim, or null when the job is terminal or has no claim.</returns>
        public async Task<Guid?> NodeJobClaimNodeIdAsync(Guid jobId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodeJobClaimNodeIdAsync(npgsqlConnection, jobId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gets the signed manifest of a package a machine holds a lease for (04 §4): the bytes exactly as they were received and the signature over them.
        /// </summary>
        /// <param name="sha256">The SHA-256 of the package ZIP.</param>
        /// <param name="nodeId">The machine that asks.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The manifest and its signature, or null without a live lease.</returns>
        public async Task<DiGi.Node.Classes.NodeSignedManifestResult?> NodePackageManifestAsync(string? sha256, Guid nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await DiGi.Node.PostgreSQL.Query.NodePackageManifestAsync(npgsqlConnection, sha256, nodeId, commandTimeout, cancellationToken);
        }
    }
}