using DiGi.PostgreSQL.Classes;
using Npgsql;
using System;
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
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return Enums.NodeInsertOutcome.Undefined;
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.InsertNodePackageAsync(id, packageManifest, sha256, signature, nodeSignatureAlgorithm, content, contentPath, nodeUser, nodePackageCreator, source, commandTimeout, cancellationToken);
        }

        /// <summary>
        /// Creates a queued job and tells its creator.
        /// <para>A repeated request with the same request id and the same content answers the job made before; the same id with other content is a conflict. The limits <c>jobs.maxActive</c> and <c>jobs.maxPerHour</c> of the account are counted under a lock of the account. Nothing is created while the service is stopped or the settings cannot be read.</para>
        /// </summary>
        /// <param name="nodeJob">The job: id, account, package, target, machine, request id, input and raised memory limit.</param>
        /// <param name="nodeJobCreator">Who asked for the job.</param>
        /// <param name="preferredNodeId">The machine that may claim it alone for the head start, or null for no head start.</param>
        /// <param name="accessTokenId">The token that asked for the job, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request, and the job.</returns>
        public async Task<NodeJobInsertResult> InsertNodeJobAsync(DiGi.Node.Classes.NodeJob? nodeJob, DiGi.Node.Enums.NodeJobCreator nodeJobCreator, Guid? preferredNodeId, Guid? accessTokenId, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeJobInsertResult(Enums.NodeInsertOutcome.Undefined, null);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.InsertNodeJobAsync(nodeJob, nodeJobCreator, preferredNodeId, accessTokenId, commandTimeout, cancellationToken);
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
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the claim, and the job when one was given.</returns>
        public async Task<NodeClaimResult> ClaimNodeJobAsync(Guid nodeId, string? jobTokenHash, DiGi.Node.Interfaces.IUserDirectory? userDirectory, int minimumWindowsBuild, NodeStartupGrace? nodeStartupGrace = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            await using NpgsqlConnection? npgsqlConnection = DiGi.PostgreSQL.Create.NpgsqlConnection(ConnectionData);
            if (npgsqlConnection is null)
            {
                return new NodeClaimResult(Enums.NodeClaimOutcome.Undefined);
            }

            await npgsqlConnection.OpenAsync(cancellationToken);
            return await npgsqlConnection.ClaimNodeJobAsync(nodeId, jobTokenHash, userDirectory, minimumWindowsBuild, nodeStartupGrace, commandTimeout, cancellationToken);
        }
    }
}