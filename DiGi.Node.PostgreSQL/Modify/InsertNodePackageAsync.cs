using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Adds a package, with the columns the claim filters on taken from its manifest. The signature is stored as given; checking it is the caller's duty.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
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
        /// <param name="manifestBytes">The manifest bytes exactly as received, which the manifest route serves (D6); the jsonb copy is for the claim's filters and is never signed over.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request: added, the same content already stored, the name and version taken, or an incomplete request.</returns>
        public static async Task<NodeInsertOutcome> InsertNodePackageAsync(
            this NpgsqlConnection? npgsqlConnection,
            Guid id,
            PackageManifest? packageManifest,
            string? sha256,
            byte[]? signature,
            NodeSignatureAlgorithm nodeSignatureAlgorithm,
            byte[]? content,
            string? contentPath,
            NodeUser? nodeUser,
            NodePackageCreator nodePackageCreator,
            string? source,
            byte[]? manifestBytes = null,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return NodeInsertOutcome.Undefined;
            }

            if (id == Guid.Empty || packageManifest is null || string.IsNullOrWhiteSpace(packageManifest.Name) || string.IsNullOrWhiteSpace(packageManifest.Version) || packageManifest.Limits?.MemoryMiB is not > 0
                || string.IsNullOrWhiteSpace(sha256) || signature is null || nodeSignatureAlgorithm == NodeSignatureAlgorithm.Undefined || (content is null) == (contentPath is null)
                || packageManifest.Trust == PackageTrust.Undefined || (packageManifest.Trust == PackageTrust.User) != (nodeUser is not null) || nodePackageCreator == NodePackageCreator.Undefined)
            {
                return NodeInsertOutcome.Invalid;
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return NodeInsertOutcome.Undefined;
            }

            // A step is idempotent by construction, so the server sets it before the attempts are counted (18 §3).
            PackageExecution? packageExecution = packageManifest.Kind == PackageKind.Step
                ? new PackageExecution(true, packageManifest.Execution?.Deterministic ?? false, packageManifest.Execution?.MaxAttempts ?? int.MaxValue, packageManifest.Execution?.Checkpoints ?? false)
                : packageManifest.Execution;

            MachineRequirement? machineRequirement = packageManifest.Requirements?.Minimum;

            string commandText = $@"
                INSERT INTO {Constants.TableName.Package} (id, sha256, name, version, owner_user_id, owner_email, trust, manifest, manifest_bytes, runtime_api, requires_write,
                    min_logical_processors, min_memory_mib, min_free_disk_gib, min_gpu_memory_mib, min_benchmark_multi_thread,
                    min_threads, preferred_threads, processes, memory_limit_mib, memory_max_mib, requires_gpu, allow_on_battery,
                    idempotent, max_attempts, signature, signature_algorithm, content, content_path, source, created_by)
                VALUES (@id, @sha256, @name, @version, @owner_user_id, @owner_email, @trust, @manifest, @manifest_bytes, @runtime_api, @requires_write,
                    @min_logical_processors, @min_memory_mib, @min_free_disk_gib, @min_gpu_memory_mib, @min_benchmark_multi_thread,
                    @min_threads, @preferred_threads, @processes, @memory_limit_mib, @memory_max_mib, @requires_gpu, @allow_on_battery,
                    @idempotent, @max_attempts, @signature, @signature_algorithm, @content, @content_path, @source, @created_by)
                ON CONFLICT DO NOTHING;";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("sha256", NpgsqlDbType.Text) { Value = sha256 });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = packageManifest.Name });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("version", NpgsqlDbType.Text) { Value = packageManifest.Version });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("owner_user_id", NpgsqlDbType.Integer) { Value = (object?)nodeUser?.UserId ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("owner_email", NpgsqlDbType.Text) { Value = (object?)nodeUser?.Email ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("trust", NpgsqlDbType.Smallint) { Value = (short)packageManifest.Trust });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("manifest", NpgsqlDbType.Jsonb) { Value = Core.Convert.ToSystem_String(packageManifest)! });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("manifest_bytes", NpgsqlDbType.Bytea) { Value = (object?)manifestBytes ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("runtime_api", NpgsqlDbType.Integer) { Value = packageManifest.RuntimeApi });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("requires_write", NpgsqlDbType.Boolean) { Value = packageManifest.Capabilities?.Any(x => x.StartsWith("gis.write.", StringComparison.Ordinal)) ?? false });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("min_logical_processors", NpgsqlDbType.Integer) { Value = (object?)machineRequirement?.LogicalProcessors ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("min_memory_mib", NpgsqlDbType.Integer) { Value = (object?)machineRequirement?.MemoryMiB ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("min_free_disk_gib", NpgsqlDbType.Integer) { Value = (object?)machineRequirement?.FreeDiskGiB ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("min_gpu_memory_mib", NpgsqlDbType.Integer) { Value = (object?)machineRequirement?.GpuMemoryMiB ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("min_benchmark_multi_thread", NpgsqlDbType.Integer) { Value = (object?)machineRequirement?.BenchmarkMultiThread ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("min_threads", NpgsqlDbType.Integer) { Value = packageManifest.Resources?.MinThreads ?? 1 });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("preferred_threads", NpgsqlDbType.Integer) { Value = packageManifest.Resources?.PreferredThreads ?? 0 });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("processes", NpgsqlDbType.Integer) { Value = packageManifest.Resources?.Processes ?? 1 });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("memory_limit_mib", NpgsqlDbType.Integer) { Value = packageManifest.Limits.MemoryMiB.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("memory_max_mib", NpgsqlDbType.Integer) { Value = (object?)packageManifest.Limits.MemoryMaxMiB ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("requires_gpu", NpgsqlDbType.Boolean) { Value = machineRequirement?.Gpu == true || machineRequirement?.GpuMemoryMiB is not null });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("allow_on_battery", NpgsqlDbType.Boolean) { Value = machineRequirement?.AllowOnBattery ?? true });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("idempotent", NpgsqlDbType.Boolean) { Value = packageExecution?.Idempotent ?? false });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("max_attempts", NpgsqlDbType.Integer) { Value = packageExecution.MaxAttempts(packageManifest.Trust) });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("signature", NpgsqlDbType.Bytea) { Value = signature });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("signature_algorithm", NpgsqlDbType.Smallint) { Value = (short)nodeSignatureAlgorithm });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("content", NpgsqlDbType.Bytea) { Value = (object?)content ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("content_path", NpgsqlDbType.Text) { Value = (object?)contentPath ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("source", NpgsqlDbType.Text) { Value = (object?)source ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("created_by", NpgsqlDbType.Smallint) { Value = (short)nodePackageCreator });

                if (await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken) == 1)
                {
                    return NodeInsertOutcome.Inserted;
                }
            }

            await using NpgsqlCommand npgsqlCommand_Stored = new($"SELECT EXISTS (SELECT 1 FROM {Constants.TableName.Package} WHERE sha256 = @sha256);", npgsqlConnection);
            npgsqlCommand_Stored.CommandTimeout = commandTimeout;
            npgsqlCommand_Stored.Parameters.Add(new NpgsqlParameter("sha256", NpgsqlDbType.Text) { Value = sha256 });

            return await npgsqlCommand_Stored.ExecuteScalarAsync(cancellationToken) is true ? NodeInsertOutcome.Repeated : NodeInsertOutcome.Conflict;
        }
    }
}
