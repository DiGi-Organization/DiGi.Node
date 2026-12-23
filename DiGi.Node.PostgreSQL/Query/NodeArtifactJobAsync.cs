using DiGi.Node.PostgreSQL.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the job a token acts for at the artifact routes (04 §4.2).
        /// <para>A job token counts only while the job is claimed or running, its lease is alive and its creator has access to the machine. A delivery token counts where it is allowed, for the claim it was issued to.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="jobId">The job of the route.</param>
        /// <param name="tokenHash">The SHA-256 of the token.</param>
        /// <param name="isDeliveryAllowed">The answer whether a delivery token counts too, as for an upload.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The job, or null when the token does not count for it or without a connection.</returns>
        public static async Task<NodeArtifactJob?> NodeArtifactJobAsync(this NpgsqlConnection? npgsqlConnection, Guid jobId, string? tokenHash, bool isDeliveryAllowed, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || string.IsNullOrWhiteSpace(tokenHash))
            {
                return null;
            }

            // The rules of the delivery token stay in one place; its claim is not the current one of the job.
            bool isDelivery = isDeliveryAllowed && (await npgsqlConnection.NodeJobByDeliveryTokenAsync(tokenHash, commandTimeout, cancellationToken))?.Id == jobId;

            string commandText_Condition = isDelivery ? "j.delivery_token_hash = @hash" : $@"
                    j.job_token_hash = @hash
                    AND j.status IN ({(int)DiGi.Node.Enums.NodeJobStatus.Claimed}, {(int)DiGi.Node.Enums.NodeJobStatus.Running})
                    AND j.claimed_at >= now() - @lease
                    AND EXISTS (SELECT 1 FROM {Constants.TableName.NodeAccess} a WHERE a.node_id = j.claimed_node_id AND a.user_id = j.user_id AND a.accepted_at IS NOT NULL AND a.revoked_at IS NULL)";

            string commandText = $@"
                SELECT j.user_id, j.{(isDelivery ? "delivery_token_claim_id" : "claim_id")} AS claim_id, j.workflow_id, p.manifest
                FROM {Constants.TableName.Job} j JOIN {Constants.TableName.Package} p ON p.id = j.package_id
                WHERE j.id = @job_id AND {commandText_Condition};";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("job_id", NpgsqlDbType.Uuid) { Value = jobId });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("hash", NpgsqlDbType.Text) { Value = tokenHash });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("lease", NpgsqlDbType.Interval) { Value = DiGi.Node.Constants.Duration.Lease });

            await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
            if (!await npgsqlDataReader.ReadAsync(cancellationToken) || npgsqlDataReader["claim_id"] is not Guid claimId)
            {
                return null;
            }

            DiGi.Node.Classes.PackageManifest? packageManifest = npgsqlDataReader["manifest"] is string manifestText ? new DiGi.Node.Classes.PackageManifest(JsonNode.Parse(manifestText) as JsonObject) : null;
            return new NodeArtifactJob(jobId, (int)npgsqlDataReader["user_id"], claimId, npgsqlDataReader["workflow_id"] as Guid?, packageManifest);
        }
    }
}
