using DiGi.Node.Classes;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Stores the signed replacement of the consent of a machine to jobs of other accounts (04 §2.6, 15 §3.1).
        /// <para>The whole approval list is replaced: an approval whose <c>acceptedAt</c> is missing or is not the grant's current one is ignored (05 §2).</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection, outside a transaction.</param>
        /// <param name="nodeId">The machine that gives its consent.</param>
        /// <param name="nodeConsent">The consent: the sharing setting and the accounts approved at the machine.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>True when the consent was stored, false when the machine is missing or revoked, or null without a connection or tables, or on invalid input.</returns>
        public static async Task<bool?> SetNodeConsentAsync(this NpgsqlConnection? npgsqlConnection, Guid nodeId, DiGi.Node.Classes.NodeConsent? nodeConsent, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return null;
            }

            if (nodeId == Guid.Empty || nodeConsent is null)
            {
                return null;
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return null;
            }

            await using NpgsqlTransaction npgsqlTransaction = await npgsqlConnection.BeginTransactionAsync(cancellationToken);

            await using (NpgsqlCommand npgsqlCommand = new($"SELECT EXISTS (SELECT 1 FROM {Constants.TableName.Node} WHERE id = @id AND revoked_at IS NULL);", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });

                if (await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is not true)
                {
                    return false;
                }
            }

            await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.Node} SET accept_shared_jobs = @accept_shared_jobs WHERE id = @id;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("accept_shared_jobs", NpgsqlDbType.Boolean) { Value = nodeConsent.AcceptSharedJobs });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            await using (NpgsqlCommand npgsqlCommand = new($"UPDATE {Constants.TableName.NodeAccess} SET approved_at_node = NULL WHERE node_id = @id AND approved_at_node IS NOT NULL;", npgsqlConnection, npgsqlTransaction))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });
                await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
            }

            List<NodeAccessApproval>? nodeAccessApprovals = nodeConsent.NodeAccessApprovals;
            if (nodeAccessApprovals is not null)
            {
                string commandText_Approval = $@"UPDATE {Constants.TableName.NodeAccess} SET approved_at_node = now() WHERE id = @access_id AND node_id = @id AND accepted_at = @accepted_at AND revoked_at IS NULL;";

                foreach (NodeAccessApproval nodeAccessApproval in nodeAccessApprovals)
                {
                    if (nodeAccessApproval.AcceptedAt is not DateTimeOffset acceptedAt)
                    {
                        continue;
                    }

                    await using NpgsqlCommand npgsqlCommand = new(commandText_Approval, npgsqlConnection, npgsqlTransaction);
                    npgsqlCommand.CommandTimeout = commandTimeout;
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("access_id", NpgsqlDbType.Uuid) { Value = nodeAccessApproval.AccessId });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = nodeId });
                    npgsqlCommand.Parameters.Add(new NpgsqlParameter("accepted_at", NpgsqlDbType.TimestampTz) { Value = acceptedAt.ToUniversalTime() });
                    await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
                }
            }

            await npgsqlTransaction.CommitAsync(cancellationToken);
            return true;
        }
    }
}
