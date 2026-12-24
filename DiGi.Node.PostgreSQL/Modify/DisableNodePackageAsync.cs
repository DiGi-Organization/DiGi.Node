using DiGi.Node.PostgreSQL.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Withdraws a package for the operator (05, the table <c>node.package</c>): it can no longer be queued or claimed, its waiting jobs are cancelled by the next pass of the sweep, and its running jobs finish. <see cref="StopNodePackageAsync"/> is the other way, which ends them too.
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="packageId">The package.</param>
        /// <param name="reason">Why the operator withdraws it.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns><see cref="NodeTransitionOutcome.Done"/> when the package was withdrawn, <see cref="NodeTransitionOutcome.Repeated"/> when it already was, <see cref="NodeTransitionOutcome.NotFound"/> for no such package, <see cref="NodeTransitionOutcome.Invalid"/> without a reason, <see cref="NodeTransitionOutcome.Undefined"/> without a database.</returns>
        public static async Task<NodeTransitionOutcome> DisableNodePackageAsync(this NpgsqlConnection? npgsqlConnection, Guid packageId, string? reason, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null)
            {
                return NodeTransitionOutcome.Undefined;
            }

            if (string.IsNullOrWhiteSpace(reason))
            {
                return NodeTransitionOutcome.Invalid;
            }

            if (!await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return NodeTransitionOutcome.Undefined;
            }

            // The row is locked first, so of two requests at once exactly one finds the package not yet withdrawn.
            string commandText = $@"
                UPDATE {Constants.TableName.Package} p SET disabled_at = COALESCE(p.disabled_at, now())
                FROM (SELECT id, disabled_at FROM {Constants.TableName.Package} WHERE id = @id FOR UPDATE) q
                WHERE p.id = q.id
                RETURNING q.disabled_at IS NULL;";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("id", NpgsqlDbType.Uuid) { Value = packageId });

            if (await npgsqlCommand.ExecuteScalarAsync(cancellationToken) is not bool isWithdrawn)
            {
                return NodeTransitionOutcome.NotFound;
            }

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Warning, "{Method}: the operator withdrew package {PackageId}, not withdrawn before {Withdrawn}; reason {Reason}", nameof(DisableNodePackageAsync), packageId, isWithdrawn, reason!);

            return isWithdrawn ? NodeTransitionOutcome.Done : NodeTransitionOutcome.Repeated;
        }
    }
}
