using DiGi.Node.Classes;
using DiGi.Node.Enums;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Modify
    {
        /// <summary>
        /// Disables the system scripts that run as jobs and may no longer be queued (D102, 06 §5.1): an old version whose newer version of the same solver version was published more than <c>packages.oldVersionDays</c> ago, and every version made for another solver version than the server has.
        /// <para>The newest version of a script is never disabled by age, a user's own script never at all. The waiting jobs of a disabled script are canceled by the sweep; a running one finishes.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="solverVersion">The solver version the server checks results with, or null to leave the solver versions alone.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of versions disabled, or -1 without a connection.</returns>
        public static async Task<int> DisableOutdatedNodePackagesAsync(this NpgsqlConnection? npgsqlConnection, int? solverVersion, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || !await npgsqlConnection.TablesAsync(commandTimeout, cancellationToken))
            {
                return -1;
            }

            // Without readable settings no age rule is applied: a disabled version cannot be enabled again.
            List<NodeSettingResult>? nodeSettingResults = await npgsqlConnection.NodeSettingResultsAsync(null, commandTimeout: commandTimeout, cancellationToken: cancellationToken);
            long? oldVersionDays = nodeSettingResults?.First(x => x.Key == "packages.oldVersionDays").Value;

            string kinds = string.Join(", ", ((int)PackageKind.Step).ToString(System.Globalization.CultureInfo.InvariantCulture), ((int)PackageKind.Task).ToString(System.Globalization.CultureInfo.InvariantCulture));

            string commandText = $@"
                UPDATE {Constants.TableName.Package} p SET disabled_at = now()
                WHERE p.disabled_at IS NULL AND p.owner_user_id IS NULL AND (p.manifest ->> 'Kind')::int IN ({kinds})
                  AND ((@solver_version IS NOT NULL AND (p.manifest ->> 'SolverVersion')::int <> @solver_version)
                    OR (@age IS NOT NULL AND EXISTS (
                        SELECT 1 FROM {Constants.TableName.Package} q
                        WHERE q.name = p.name AND q.owner_user_id IS NULL AND q.disabled_at IS NULL
                          AND q.manifest ->> 'SolverVersion' IS NOT DISTINCT FROM p.manifest ->> 'SolverVersion'
                          AND q.created_at > p.created_at AND q.created_at < now() - @age)))
                RETURNING p.name, p.version;";

            List<(string Name, string Version)> rows = [];
            await using (NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection))
            {
                npgsqlCommand.CommandTimeout = commandTimeout;
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("solver_version", NpgsqlDbType.Integer) { Value = (object?)solverVersion ?? DBNull.Value });
                npgsqlCommand.Parameters.Add(new NpgsqlParameter("age", NpgsqlDbType.Interval) { Value = oldVersionDays is long days ? TimeSpan.FromDays(days) : DBNull.Value });

                await using NpgsqlDataReader npgsqlDataReader = await npgsqlCommand.ExecuteReaderAsync(cancellationToken);
                while (await npgsqlDataReader.ReadAsync(cancellationToken))
                {
                    rows.Add((npgsqlDataReader.GetString(0), npgsqlDataReader.GetString(1)));
                }
            }

            foreach ((string name, string version) in rows)
            {
                Serilog.Modify.Log("{Method}: the script {Name} {Version} is disabled", nameof(DisableOutdatedNodePackagesAsync), name, version);
            }

            return rows.Count;
        }
    }
}
