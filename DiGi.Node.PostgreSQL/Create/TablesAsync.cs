using Npgsql;
using NpgsqlTypes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the tables and indexes of the schema <c>node</c> where they are missing. The database and the schema are made by the setup script.
        /// <para>A complete schema is found with one read and nothing is changed: <c>CREATE INDEX IF NOT EXISTS</c> locks its table even when the index exists, which would hold up every claim.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the tables exist, false without a connection.</returns>
        public static async Task<bool> TablesAsync(this NpgsqlConnection? npgsqlConnection, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return false;
            }

            string[] names =
            [
                Constants.TableName.Node,
                Constants.TableName.NodeAccess,
                Constants.TableName.Pairing,
                Constants.TableName.NodeSession,
                Constants.TableName.Package,
                Constants.TableName.Job,
                Constants.TableName.JobClaim,
                Constants.TableName.JobLog,
                Constants.TableName.Event,
                Constants.TableName.NotificationPreference,
                Constants.TableName.Setting,
                Constants.TableName.ServiceStop,
                Constants.TableName.OrphanedAccount,
                Constants.TableName.Alarm,
                Constants.TableName.Artifact,
                Constants.TableName.ArtifactReference,
                Constants.TableName.ArtifactUpload,
                Constants.TableName.Workflow,
                Constants.TableName.WorkflowStep,
                Constants.TableName.AiPermission,
                Constants.TableName.AiPause,
                Constants.TableName.AccessTokenNotice,
                "node." + Constants.IndexName.NodeUser,
                "node." + Constants.IndexName.NodeAccessUser,
                "node." + Constants.IndexName.NodeAccessNode,
                "node." + Constants.IndexName.NodeAccessDefault,
                "node." + Constants.IndexName.NodeSessionNode,
                "node." + Constants.IndexName.JobUser,
                "node." + Constants.IndexName.JobRequest,
                "node." + Constants.IndexName.JobClaimOrder,
                "node." + Constants.IndexName.JobLease,
                "node." + Constants.IndexName.JobHeld,
                "node." + Constants.IndexName.JobInterrupted,
                "node." + Constants.IndexName.JobAwaitingApproval,
                "node." + Constants.IndexName.JobPackage,
                "node." + Constants.IndexName.JobToken,
                "node." + Constants.IndexName.JobDeliveryToken,
                "node." + Constants.IndexName.JobAttempts,
                "node." + Constants.IndexName.JobClaimJob,
                "node." + Constants.IndexName.JobClaimNode,
                "node." + Constants.IndexName.EventRecipient,
                "node." + Constants.IndexName.EventUnread,
                "node." + Constants.IndexName.EventUnsent,
                "node." + Constants.IndexName.EventNode,
                "node." + Constants.IndexName.EventOpenDecision,
                "node." + Constants.IndexName.ServiceStopOpen,
                "node." + Constants.IndexName.AlarmOpen,
                "node." + Constants.IndexName.AlarmRaised,
                "node." + Constants.IndexName.JobWorkflow,
                "node." + Constants.IndexName.JobMemo,
                "node." + Constants.IndexName.JobMap,
                Constants.TableName.MapSerial,
                "node." + Constants.IndexName.ArtifactReferenceArtifact,
                "node." + Constants.IndexName.ArtifactReferenceWorkflow,
                "node." + Constants.IndexName.ArtifactReferenceExpiry,
                "node." + Constants.IndexName.ArtifactUploadUser,
                "node." + Constants.IndexName.ArtifactUploadUpdated,
                "node." + Constants.IndexName.WorkflowOwner,
                "node." + Constants.IndexName.WorkflowRequest,
                "node." + Constants.IndexName.WorkflowActive,
            ];

            bool isComplete;
            await using (NpgsqlCommand npgsqlCommand = new("SELECT bool_and(to_regclass(name) IS NOT NULL) FROM unnest(@names) AS name;", npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("names", NpgsqlDbType.Array | NpgsqlDbType.Text) { Value = names });

                isComplete = await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is true;
            }
            // A column added to an existing CREATE TABLE is part of the schema too: without this read a
            // complete schema would answer "complete" and the ADD COLUMN would never reach an existing
            // database. Only when both reads say complete is nothing written.
            if (isComplete)
            {
                await using (NpgsqlCommand npgsqlCommand = new("SELECT (SELECT count(*) FROM information_schema.columns WHERE (table_schema, table_name, column_name) IN (('node', 'pairing', 'hardware'), ('node', 'package', 'manifest_bytes'), ('node', 'job', 'step_id'), ('node', 'job', 'memo_key'), ('node', 'job', 'input_artifacts'), ('node', 'job', 'output_artifacts'), ('node', 'job', 'outputs'), ('node', 'job', 'element_index'), ('node', 'job', 'element_count'), ('node', 'job', 'reused_at'), ('node', 'job', 'map_rows'), ('node', 'job', 'map_serial'), ('node', 'workflow', 'input_artifacts'), ('node', 'workflow', 'stuck_since'), ('node', 'artifact_upload', 'committed_at'), ('node', 'workflow_step', 'outputs'), ('node', 'artifact_ref', 'released_at'), ('node', 'node', 'disputed_evidence'), ('node', 'node', 'disputed_history'), ('node', 'package', 'stopped_at'))) = 20;", npgsqlConnection))
                {
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    isComplete = await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is true;
                }
            }

            if (isComplete)
            {
                return true;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            await using (NpgsqlCommand npgsqlCommand = new("SELECT pg_advisory_xact_lock(hashtext(@name));", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("name", NpgsqlDbType.Text) { Value = Constants.AdvisoryLockName.Schema });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            if (!await npgsqlConnection.TableAsync_Node(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_NodeAccess(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_Pairing(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_NodeSession(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_Package(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_Job(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_JobClaim(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_JobLog(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_Event(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_NotificationPreference(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_Setting(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_ServiceStop(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_OrphanedAccount(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_Alarm(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_Artifact(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_ArtifactReference(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_ArtifactUpload(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_Workflow(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_WorkflowStep(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_AiPermission(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_AiPause(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_AccessTokenNotice(commandTimeout, cancellationToken))
            {
                return false;
            }

            if (!await npgsqlConnection.TableAsync_RunSetup(commandTimeout, cancellationToken))
            {
                return false;
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);
            return true;
        }
    }
}
