using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Creates a queued job and tells its creator.
        /// <para>A repeated request with the same request id and the same content answers the job made before; the same id with other content is a conflict. The limits <c>jobs.maxActive</c> and <c>jobs.maxPerHour</c> of the account are counted under a lock of the account. Nothing is created while the service is stopped or the settings cannot be read.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="nodeJob">The job: id, account, package, target, machine, request id, input and raised memory limit.</param>
        /// <param name="nodeJobCreator">Who asked for the job.</param>
        /// <param name="preferredNodeIds">The available machines in the server's ranking, the best first (04 §3.4, D57); the first that can claim the job right now gets the head start. Null or empty for no head start.</param>
        /// <param name="accessTokenId">The token that asked for the job, or null.</param>
        /// <param name="resumeFromJobId">The job "Run again" continues from (D102): its checkpoint is taken over when the package is the same. Null for a new job.</param>
        /// <param name="minimumWindowsBuild">The oldest Windows build that gets jobs, as the claim asks it, or null.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>What became of the request, and the job.</returns>
        public static async Task<NodeJobInsertResult> InsertNodeJobAsync(
            this NpgsqlConnection? npgsqlConnection,
            NodeJob? nodeJob,
            NodeJobCreator nodeJobCreator,
            IReadOnlyList<Guid>? preferredNodeIds,
            Guid? accessTokenId,
            Guid? resumeFromJobId = null,
            int? minimumWindowsBuild = null,
            int commandTimeout = 30,
            CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return new NodeJobInsertResult(NodeInsertOutcome.Undefined, null);
            }

            if (nodeJob is null || nodeJob.Id == Guid.Empty || nodeJob.UserId <= 0 || string.IsNullOrWhiteSpace(nodeJob.Email) || nodeJob.PackageId == Guid.Empty || nodeJobCreator == NodeJobCreator.Undefined
                || nodeJob.Target == NodeJobTarget.Undefined || (nodeJob.Target == NodeJobTarget.Node) != (nodeJob.NodeId is not null) || string.IsNullOrWhiteSpace(nodeJob.InputJson) || Encoding.UTF8.GetByteCount(nodeJob.InputJson) > 256 * 1024)
            {
                return new NodeJobInsertResult(NodeInsertOutcome.Invalid, null);
            }

            try
            {
                using JsonDocument jsonDocument = JsonDocument.Parse(nodeJob.InputJson);
            }
            catch (JsonException)
            {
                return new NodeJobInsertResult(NodeInsertOutcome.Invalid, null);
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return new NodeJobInsertResult(NodeInsertOutcome.Undefined, null);
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            await using (NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock_shared(hashtext(@service)); SELECT pg_advisory_xact_lock(hashtext(@account), @user_id);", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("service", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Service });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("account", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Account });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeJob.UserId });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            if (nodeJob.RequestId is Guid requestId)
            {
                string commandText_Request = $@"
                    SELECT id, package_id = @package_id AND target = @target AND node_id IS NOT DISTINCT FROM @node_id AND input = @input
                    FROM {Constants.TableName.Job}
                    WHERE user_id = @user_id AND request_id = @request_id;";

                await using NpgsqlCommand npgsqlCommand = new(commandText_Request, npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeJob.UserId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("request_id", NpgsqlDbType.Uuid) { Value = requestId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("package_id", NpgsqlDbType.Uuid) { Value = nodeJob.PackageId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("target", NpgsqlDbType.Smallint) { Value = (short)nodeJob.Target });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = (object?)nodeJob.NodeId ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("input", NpgsqlDbType.Jsonb) { Value = nodeJob.InputJson });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                if (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    return new NodeJobInsertResult(npgsqlDataReader.GetBoolean(1) ? NodeInsertOutcome.Repeated : NodeInsertOutcome.Conflict, npgsqlDataReader.GetGuid(0));
                }
            }

            List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(nodeJob.UserId, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            if (nodeSettingResults is null || await npgsqlConnection.IsNodeServiceStoppedAsync(commandTimeout, cancellationToken) != false)
            {
                return new NodeJobInsertResult(NodeInsertOutcome.Unavailable, null);
            }

            string commandText_Check = $@"
                SELECT
                    (SELECT count(*) FROM {Constants.TableName.Job} WHERE user_id = @user_id AND status < 10),
                    (SELECT count(*) FROM {Constants.TableName.Job} WHERE user_id = @user_id AND created_at > now() - interval '1 hour'),
                    EXISTS (SELECT 1 FROM {Constants.TableName.Package} WHERE id = @package_id AND disabled_at IS NULL AND (owner_user_id IS NULL OR owner_user_id = @user_id)),
                    EXISTS (SELECT 1 FROM {Constants.TableName.Package} WHERE id = @package_id AND (@memory_limit_mib IS NULL OR @memory_limit_mib <= COALESCE(memory_max_mib, memory_limit_mib))),
                    @node_id IS NULL OR EXISTS (SELECT 1 FROM {Constants.TableName.NodeAccess} a JOIN {Constants.TableName.Node} n ON n.id = a.node_id
                        WHERE a.node_id = @node_id AND a.user_id = @user_id AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL AND n.revoked_at IS NULL);";

            await using (NpgsqlCommand npgsqlCommand = new(commandText_Check, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeJob.UserId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("package_id", NpgsqlDbType.Uuid) { Value = nodeJob.PackageId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("memory_limit_mib", NpgsqlDbType.Integer) { Value = (object?)nodeJob.MemoryLimitMiB ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = (object?)nodeJob.NodeId ?? DBNull.Value });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                await npgsqlDataReader.ReadAsync(cancellationToken);

                if (!npgsqlDataReader.GetBoolean(2) || !npgsqlDataReader.GetBoolean(4))
                {
                    return new NodeJobInsertResult(NodeInsertOutcome.NotFound, null);
                }

                if (!npgsqlDataReader.GetBoolean(3))
                {
                    return new NodeJobInsertResult(NodeInsertOutcome.Invalid, null);
                }

                if (npgsqlDataReader.GetInt64(0) >= nodeSettingResults.First(x => x.Key == "jobs.maxActive").Value
                    || npgsqlDataReader.GetInt64(1) >= nodeSettingResults.First(x => x.Key == "jobs.maxPerHour").Value)
                {
                    return new NodeJobInsertResult(NodeInsertOutcome.LimitReached, null);
                }
            }

            string commandText = $@"
                INSERT INTO {Constants.TableName.Job} (id, user_id, email, package_id, target, node_id, request_id, created_by, access_token_id, input, status, memory_limit_mib, resume_from_job_id, checkpoint)
                VALUES (@id, @user_id, @email, @package_id, @target, @node_id,
                    @request_id, @created_by, @access_token_id, @input, @status, @memory_limit_mib, @resume_from_job_id,
                    (SELECT checkpoint FROM {Constants.TableName.Job} WHERE id = @resume_from_job_id AND user_id = @user_id AND package_id = @package_id));";

            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeJob.Id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = nodeJob.UserId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("email", NpgsqlDbType.Text) { Value = nodeJob.Email });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("package_id", NpgsqlDbType.Uuid) { Value = nodeJob.PackageId });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("target", NpgsqlDbType.Smallint) { Value = (short)nodeJob.Target });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("node_id", NpgsqlDbType.Uuid) { Value = (object?)nodeJob.NodeId ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("resume_from_job_id", NpgsqlDbType.Uuid) { Value = (object?)resumeFromJobId ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("request_id", NpgsqlDbType.Uuid) { Value = (object?)nodeJob.RequestId ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("created_by", NpgsqlDbType.Smallint) { Value = (short)nodeJobCreator });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("access_token_id", NpgsqlDbType.Uuid) { Value = (object?)accessTokenId ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("input", NpgsqlDbType.Jsonb) { Value = nodeJob.InputJson });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("status", NpgsqlDbType.Smallint) { Value = (short)NodeJobStatus.Queued });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("memory_limit_mib", NpgsqlDbType.Integer) { Value = (object?)nodeJob.MemoryLimitMiB ?? DBNull.Value });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            // The head start of D57: the first ranked machine the claim itself would give this job to, asked with the
            // claim's own conditions while the job is still invisible to everybody else.
            Guid? preferredNodeId = null;
            if (preferredNodeIds is not null)
            {
                foreach (Guid candidateNodeId in preferredNodeIds)
                {
                    if (await DiGi.Node.PostgreSQL.Query.HasClaimableNodeJobAsync(npgsqlConnection, candidateNodeId, minimumWindowsBuild, nodeJob.Id, commandTimeout, cancellationToken) == true)
                    {
                        preferredNodeId = candidateNodeId;
                        break;
                    }
                }
            }

            if (preferredNodeId is Guid nodeId_Preferred)
            {
                await using NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Job} SET preferred_node_id = @preferred_node_id, preferred_until = now() + @head_start WHERE id = @id;", npgsqlConnection, npgsqlTransaction);
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeJob.Id });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("preferred_node_id", NpgsqlDbType.Uuid) { Value = nodeId_Preferred });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("head_start", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.HeadStart });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            NodeEventActor nodeEventActor = nodeJobCreator switch
            {
                NodeJobCreator.Assistant => NodeEventActor.Assistant,
                NodeJobCreator.AccessToken => NodeEventActor.AccessToken,
                _ => NodeEventActor.User,
            };

            await npgsqlConnection.InsertNodeJobEventAsync([nodeJob.Id], NodeEventType.JobCreated, nodeJobCreator == NodeJobCreator.AccessToken ? NodeEventSeverity.Notice : NodeEventSeverity.Info, nodeEventActor, commandTimeout, cancellationToken);

            await npgsqlTransaction.CommitAsync(cancellationToken);
            return new NodeJobInsertResult(NodeInsertOutcome.Inserted, nodeJob.Id, preferredNodeId);
        }
    }
}
