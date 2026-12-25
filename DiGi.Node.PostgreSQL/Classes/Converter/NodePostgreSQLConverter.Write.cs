using DiGi.PostgreSQL.Classes;
using Npgsql;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// Writes the database <c>node_main</c>: machines, packages, jobs, events and settings.
    /// </summary>
    public partial class NodePostgreSQLConverter
    {
        /// <summary>
        /// Adds a paired machine with the accepted owner row of the account that paired it, and tells that account.
        /// </summary>
        /// <param name="node">The machine: its id, account, kind of key and name.</param>
        /// <param name="publicKey">The public part of its key, SPKI Base64.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request: added, the key or the id already known, the account at its machine limit, or the settings unreadable.</returns>
        public async Task<Enums.NodeInsertOutcome> InsertNodeAsync(DiGi.Node.Classes.Node? node, string? publicKey, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return Enums.NodeInsertOutcome.Undefined;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.InsertNodeAsync(node, publicKey, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Adds a package, with the columns the claim filters on taken from its manifest. The signature is stored as given; checking it is the caller's duty.
        /// </summary>
        /// <param name="id">The id of the package.</param>
        /// <param name="packageManifest">The manifest.</param>
        /// <param name="sha256">The SHA-256 of the ZIP, the content address.</param>
        /// <param name="signature">The signature over the canonical manifest bytes.</param>
        /// <param name="nodeSignatureAlgorithm">The algorithm of the signature.</param>
        /// <param name="content">The ZIP, or null when it is stored as a file.</param>
        /// <param name="contentPath">The file of the ZIP in the package store, or null when the ZIP is stored here.</param>
        /// <param name="nodeUser">The account that owns a user package, or null for a system package.</param>
        /// <param name="nodePackageCreator">Who created the package.</param>
        /// <param name="source">The C# source of a user package, or null.</param>
        /// <param name="manifestBytes">The manifest bytes exactly as received, which the manifest route serves (D6).</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request: added, the same content already stored, the name and version taken, or an incomplete request.</returns>
        public async Task<Enums.NodeInsertOutcome> InsertNodePackageAsync(
            Guid id,
            DiGi.Node.Classes.PackageManifest? packageManifest,
            string? sha256,
            byte[]? signature,
            DiGi.Node.Enums.NodeSignatureAlgorithm nodeSignatureAlgorithm,
            byte[]? content,
            string? contentPath,
            DiGi.Node.Classes.NodeUser? nodeUser,
            DiGi.Node.Enums.NodePackageCreator nodePackageCreator,
            string? source,
            byte[]? manifestBytes = null,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return Enums.NodeInsertOutcome.Undefined;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.InsertNodePackageAsync(id, packageManifest, sha256, signature, nodeSignatureAlgorithm, content, contentPath, nodeUser, nodePackageCreator, source, manifestBytes, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Creates a queued job and tells its creator.
        /// <para>A repeated request with the same request id and the same content answers the job made before; the same id with other content is a conflict. The limits <c>jobs.maxActive</c> and <c>jobs.maxPerHour</c> of the account are counted under a lock of the account. Nothing is created while the service is stopped or the settings cannot be read.</para>
        /// </summary>
        /// <param name="nodeJob">The job: id, account, package, target, machine, request id, input and raised memory limit.</param>
        /// <param name="nodeJobCreator">Who asked for the job.</param>
        /// <param name="preferredNodeIds">The available machines in the server's ranking, the best first; the first that can claim the job gets the head start. Null or empty for no head start.</param>
        /// <param name="accessTokenId">The token that asked for the job, or null.</param>
        /// <param name="resumeFromJobId">The job "Run again" continues from, or null.</param>
        /// <param name="minimumWindowsBuild">The oldest Windows build that gets jobs, or null.</param>
        /// <param name="nodeAiRun">The run as the AI permissions need it, required when a model asks and refused when the user does, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request, and the job.</returns>
        public async Task<NodeJobInsertResult> InsertNodeJobAsync(
            DiGi.Node.Classes.NodeJob? nodeJob,
            DiGi.Node.Enums.NodeJobCreator nodeJobCreator,
            IReadOnlyList<Guid>? preferredNodeIds,
            Guid? accessTokenId,
            Guid? resumeFromJobId = null,
            int? minimumWindowsBuild = null,
            NodeAiRun? nodeAiRun = null,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeJobInsertResult(Enums.NodeInsertOutcome.Undefined, null);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.InsertNodeJobAsync(nodeJob, nodeJobCreator, preferredNodeIds, accessTokenId, resumeFromJobId, minimumWindowsBuild, nodeAiRun, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Stores what a heartbeat of a machine reports.
        /// <para>The columns the claim filters on are taken from the specification; a heartbeat without one keeps the stored values, as it does for the budget and the versions. The consent to shared jobs can only be withdrawn here, never given.</para>
        /// </summary>
        /// <param name="node">The machine as it reports itself.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the machine was found and is not revoked.</returns>
        public async Task<bool> UpdateNodeHeartbeatAsync(DiGi.Node.Classes.Node? node, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return false;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.UpdateNodeHeartbeatAsync(node, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Sets or resets the value of a setting at one level, with the rules of 24 §7.
        /// <para>A value outside the range is refused; a user can only tighten a limit; a pair of settings that depend on each other stays in order. A change that shortens a retention period starts after <see cref="DiGi.Node.Constants.Duration.RetentionDelay"/> and can be taken back until then. The change is logged, and the accounts it concerns are told.</para>
        /// </summary>
        /// <param name="key">The key of the setting.</param>
        /// <param name="nodeSettingSource">The level: everybody, one account set by the operator, or the own value of a user.</param>
        /// <param name="nodeUser">The account of an account or user value; null for everybody.</param>
        /// <param name="value">The value, or null to reset the level.</param>
        /// <param name="reason">The reason, required for a change of the operator.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change.</returns>
        public async Task<NodeSettingChangeResult> SetNodeSettingAsync(string? key, DiGi.Node.Enums.NodeSettingSource nodeSettingSource, DiGi.Node.Classes.NodeUser? nodeUser, long? value, string? reason, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeSettingChangeResult(Enums.NodeSettingChangeOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.SetNodeSettingAsync(key, nodeSettingSource, nodeUser, value, reason, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Removes the value of a setting at one level, so the next level or the default counts. A reset that shortens a retention period waits like any other change that does.
        /// </summary>
        /// <param name="key">The key of the setting.</param>
        /// <param name="nodeSettingSource">The level: everybody, one account set by the operator, or the own value of a user.</param>
        /// <param name="nodeUser">The account of an account or user value; null for everybody.</param>
        /// <param name="reason">The reason, required for a change of the operator.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the change.</returns>
        public async Task<NodeSettingChangeResult> ResetNodeSettingAsync(string? key, DiGi.Node.Enums.NodeSettingSource nodeSettingSource, DiGi.Node.Classes.NodeUser? nodeUser, string? reason, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeSettingChangeResult(Enums.NodeSettingChangeOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.ResetNodeSettingAsync(key, nodeSettingSource, nodeUser, reason, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Gives one waiting job to a machine, in the fairness order of its accounts.
        /// </summary>
        /// <param name="nodeId">The machine.</param>
        /// <param name="jobTokenHash">The SHA-256 of the job token the machine will use for this claim.</param>
        /// <param name="userDirectory">The directory of the accounts.</param>
        /// <param name="minimumWindowsBuild">The oldest Windows build that may run jobs.</param>
        /// <param name="nodeStartupGrace">The grace after a start of the server, or null for none.</param>
        /// <param name="isStepAllowed">False while the disk of the artifacts is nearly full: no job of a step is given out then (18 §4.6).</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the claim, and the job when one was given.</returns>
        public async Task<NodeClaimResult> ClaimNodeJobAsync(
            Guid nodeId,
            string? jobTokenHash,
            DiGi.Node.Interfaces.IUserDirectory? userDirectory,
            int minimumWindowsBuild,
            NodeStartupGrace? nodeStartupGrace = null,
            bool isStepAllowed = true,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeClaimResult(Enums.NodeClaimOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.ClaimNodeJobAsync(nodeId, jobTokenHash, userDirectory, minimumWindowsBuild, nodeStartupGrace, isStepAllowed, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Adds a pairing request: the codes, the reported machine with its hardware, and its public key. No event is recorded here; the approval tells the account.
        /// </summary>
        /// <param name="nodePairing">The pairing request: codes, machine, hardware, public key and expiry.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the row was added, false when the input is invalid or the device code is already known, or null without a connection or when the tables are missing.</returns>
        public async Task<bool?> InsertNodePairingAsync(DiGi.Node.Classes.NodePairing? nodePairing, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.InsertNodePairingAsync(nodePairing, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Marks a pairing as answered: the tray received its answer for the first time. Only the first answer counts.
        /// </summary>
        /// <param name="deviceCodeHash">The SHA-256 (hexadecimal) of the secret device code; the identifier of the pairing row.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the first answer was marked, false when the row is missing or was already marked, or null without a connection or when the tables are missing.</returns>
        public async Task<bool?> SetNodePairingTokenIssuedAsync(string? deviceCodeHash, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.SetNodePairingTokenIssuedAsync(deviceCodeHash, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Removes one pairing request, once it is answered or no longer wanted.
        /// </summary>
        /// <param name="deviceCodeHash">The SHA-256 (hexadecimal) of the secret device code; the identifier of the pairing row.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the row was removed, false when there was none, or null without a connection or when the tables are missing.</returns>
        public async Task<bool?> DeleteNodePairingAsync(string? deviceCodeHash, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.DeleteNodePairingAsync(deviceCodeHash, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Removes every pairing request that waits for a machine, once the machine has its first session. It runs at the first session of a machine.
        /// </summary>
        /// <param name="nodeId">The machine created for these pairings.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of rows removed, or -1 without a connection.</returns>
        public async Task<int> DeleteNodePairingsAsync(Guid nodeId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return -1;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.DeleteNodePairingsAsync(nodeId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Adds a session of a machine: the hash of the session token, the machine, and the hash of the public key that signs its requests.
        /// </summary>
        /// <param name="tokenHash">The hash of the session token the machine will carry.</param>
        /// <param name="nodeId">The machine the session belongs to.</param>
        /// <param name="keyPublicHash">The hash of the public key that signed the session.</param>
        /// <param name="expiresAt">When the session stops being valid.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the session was added, false when the token is already known, or null when the input is invalid, without a connection, or when the tables are missing.</returns>
        public async Task<bool?> InsertNodeSessionAsync(string? tokenHash, Guid nodeId, string? keyPublicHash, DateTimeOffset? expiresAt, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.InsertNodeSessionAsync(tokenHash, nodeId, keyPublicHash, expiresAt, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Records one event about a machine for each of its active owners, with the name of the machine. It is called outside a transaction, on its own connection.
        /// </summary>
        /// <param name="nodeId">The machine.</param>
        /// <param name="nodeEventType">What happened.</param>
        /// <param name="nodeEventSeverity">How loudly it is told.</param>
        /// <param name="nodeEventActor">Who caused it.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of events written, or -1 without a connection.</returns>
        public async Task<int> InsertNodeOwnerEventAsync(Guid nodeId, DiGi.Node.Enums.NodeEventType nodeEventType, DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity, DiGi.Node.Enums.NodeEventActor nodeEventActor, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return -1;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.InsertNodeOwnerEventAsync(nodeId, nodeEventType, nodeEventSeverity, nodeEventActor, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Records one event for one account. It is called outside a transaction, on its own connection.
        /// </summary>
        /// <param name="nodeUser">The account that is told.</param>
        /// <param name="nodeEventType">What happened.</param>
        /// <param name="nodeEventSeverity">How loudly it is told.</param>
        /// <param name="nodeEventActor">Who caused it.</param>
        /// <param name="data">The values of the message: names, counts and reasons, never a secret, an input or a result; or null.</param>
        /// <param name="commandTimeout">The timeout of the command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the event was written.</returns>
        public async Task<bool> InsertNodeEventAsync(DiGi.Node.Classes.NodeUser? nodeUser, DiGi.Node.Enums.NodeEventType nodeEventType, DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity, DiGi.Node.Enums.NodeEventActor nodeEventActor, System.Text.Json.Nodes.JsonObject? data, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return false;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.InsertNodeEventAsync(nodeUser, nodeEventType, nodeEventSeverity, nodeEventActor, data, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Registers the new key of a machine as pending, ready for its confirmation (04 §2.1 rule 6).
        /// <para>A repeat with the same key keeps its <c>pending_since</c> until it lapses, after which the waiting starts again; a different key replaces the pending one. A key that is already another machine's is refused.</para>
        /// </summary>
        /// <param name="nodeId">The machine that rotates its key.</param>
        /// <param name="newPublicKey">The public part of the new key, SPKI Base64.</param>
        /// <param name="newKeyKind">Where the new key is kept.</param>
        /// <param name="publicKey">The current key the rotation was signed with; when it is no longer the machine's key nothing is stored. Null does not compare.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the pending key was stored, false when the machine is missing or revoked, its current key has changed or the new key is taken, or null without a connection or tables, or on invalid input.</returns>
        public async Task<bool?> SetNodePendingKeyAsync(Guid nodeId, string? newPublicKey, DiGi.Node.Enums.NodeKeyKind newKeyKind, string? publicKey = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.SetNodePendingKeyAsync(nodeId, newPublicKey, newKeyKind, publicKey, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Confirms the pending key of a machine: the new key takes over, and the sessions of the old one end at once (05 §2).
        /// <para>Only the pending key of this machine that has not lapsed confirms. A rotation down from a TPM to a software key is told to the owners.</para>
        /// </summary>
        /// <param name="nodeId">The machine that rotates its key.</param>
        /// <param name="pendingPublicKey">The public part of the pending key, SPKI Base64; the one the machine signed its confirmation with.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the pending key was confirmed, false when nothing matched (the machine is gone, or the key is not its waiting one or its waiting has lapsed), or null without a connection or tables, or on invalid input.</returns>
        public async Task<bool?> ConfirmNodeKeyAsync(Guid nodeId, string? pendingPublicKey, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.ConfirmNodeKeyAsync(nodeId, pendingPublicKey, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Clears the pending key of every machine whose waiting has lapsed (04 §2.1 rule 6). No event is recorded.
        /// </summary>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of machines whose pending key was cleared, or -1 without a connection.</returns>
        public async Task<int> LapseNodePendingKeysAsync(int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return -1;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.LapseNodePendingKeysAsync(commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Disconnects every machine that has been unseen for too long (04 §2.1 rule 6): its key is unused, so the machine goes.
        /// <para>Each machine is removed with its own transaction, which tells its owners and ends its jobs.</para>
        /// </summary>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of machines disconnected, or -1 without a connection.</returns>
        public async Task<int> RevokeUnusedNodeKeysAsync(int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return -1;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.RevokeUnusedNodeKeysAsync(commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Removes a machine: it is revoked, its owners are told, every grant on it is revoked, its sessions end and its jobs are cancelled.
        /// <para>The removal is idempotent and a repeat answers 200 (04 §1): an already revoked machine is answered as revoked. The event for the owners is written before their grants are revoked, so it reaches every one of them.</para>
        /// </summary>
        /// <param name="nodeId">The machine.</param>
        /// <param name="nodeEventType">What happened, for the event of the owners.</param>
        /// <param name="nodeEventSeverity">How loudly it is told.</param>
        /// <param name="nodeEventActor">Who caused it.</param>
        /// <param name="nodeJobReason">Why the jobs of the machine end.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the machine is revoked after this call, false when there is no such machine, or null without a connection or tables.</returns>
        public async Task<bool?> RevokeNodeAsync(Guid nodeId, DiGi.Node.Enums.NodeEventType nodeEventType, DiGi.Node.Enums.NodeEventSeverity nodeEventSeverity, DiGi.Node.Enums.NodeEventActor nodeEventActor, DiGi.Node.Enums.NodeJobReason nodeJobReason, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.RevokeNodeAsync(nodeId, nodeEventType, nodeEventSeverity, nodeEventActor, nodeJobReason, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Clears the dispute mark of a machine for one of its owners and tells the owners.
        /// </summary>
        /// <param name="nodeId">The machine.</param>
        /// <param name="userId">The owner who clears the mark.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request.</returns>
        public async Task<Enums.NodeTransitionOutcome> ClearNodeDisputeByOwnerAsync(Guid nodeId, int userId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return Enums.NodeTransitionOutcome.Undefined;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.ClearNodeDisputeByOwnerAsync(nodeId, userId, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Makes one machine the default of an account, or takes that back.
        /// <para>The account must hold an active grant on the machine. An account has at most one default machine, so giving one takes the badge from another.</para>
        /// </summary>
        /// <param name="nodeId">The machine.</param>
        /// <param name="userId">The account that owns the grant.</param>
        /// <param name="isDefault">True to make the machine the default of the account, false to take it back.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the change was stored, false when the account holds no active grant on the machine, or null without a connection or tables.</returns>
        public async Task<bool?> SetNodeDefaultAsync(Guid nodeId, int userId, bool isDefault, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.SetNodeDefaultAsync(nodeId, userId, isDefault, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Stores the signed replacement of the consent of a machine to jobs of other accounts (04 §2.6, 15 §3.1).
        /// <para>The whole approval list is replaced: an approval whose <c>acceptedAt</c> is missing or is not the grant's current one is ignored (05 §2).</para>
        /// </summary>
        /// <param name="nodeId">The machine that gives its consent.</param>
        /// <param name="nodeConsent">The consent: the sharing setting and the accounts approved at the machine.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the consent was stored, false when the machine is missing or revoked, or null without a connection or tables, or on invalid input.</returns>
        public async Task<bool?> SetNodeConsentAsync(Guid nodeId, DiGi.Node.Classes.NodeConsent? nodeConsent, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.SetNodeConsentAsync(nodeId, nodeConsent, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Stores the delivery token of one claim of a job (the token of D20, 04 §4.2) on the row of <c>node.job</c>, so the upload of the outputs of that claim can be authenticated after its lease is gone.
        /// <para>The token is stored exactly when a <c>complete</c> of that claim by this machine would be taken and the creator has active access to the machine; a new token replaces the old one. The expiry of the token and the claim it was issued under are stored beside its hash.</para>
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="nodeId">The machine that asks; it must have made the claim.</param>
        /// <param name="claimId">The claim that asked for the token.</param>
        /// <param name="deliveryTokenHash">The SHA-256 of the delivery token.</param>
        /// <param name="expiresAt">The time the token expires, or null when no expiry is stored.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the token was stored; false when a result of that claim would not be taken, the creator has no access, or the job is gone; null when the input is invalid, without a connection, or when the tables are missing.</returns>
        public async Task<bool?> SetNodeJobDeliveryTokenAsync(Guid jobId, Guid nodeId, Guid claimId, string? deliveryTokenHash, DateTimeOffset? expiresAt, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.SetNodeJobDeliveryTokenAsync(jobId, nodeId, claimId, deliveryTokenHash, expiresAt, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Renews the job token of a running job, for the claim that holds it now.
        /// </summary>
        /// <param name="jobId">The job.</param>
        /// <param name="claimId">The claim that holds it.</param>
        /// <param name="jobTokenHash">The SHA-256 of the new token.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when it was renewed, false when the claim is not the job's current one, or null without a connection.</returns>
        public async Task<bool?> RenewNodeJobTokenAsync(Guid jobId, Guid claimId, string? jobTokenHash, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.RenewNodeJobTokenAsync(jobId, claimId, jobTokenHash, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Stores the live load a machine reports on its progress posts and marks it as seen again.
        /// </summary>
        /// <param name="nodeId">The machine.</param>
        /// <param name="cpuPercent">The processor use in percent, or null.</param>
        /// <param name="availableMemoryMiB">The free physical memory in MiB, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the machine was found and is not revoked, or null without a connection.</returns>
        public async Task<bool?> UpdateNodeLiveLoadAsync(Guid nodeId, int? cpuPercent, int? availableMemoryMiB, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return null;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.UpdateNodeLiveLoadAsync(nodeId, cpuPercent, availableMemoryMiB, commandTimeout, cancellationToken);
        }
    }
}