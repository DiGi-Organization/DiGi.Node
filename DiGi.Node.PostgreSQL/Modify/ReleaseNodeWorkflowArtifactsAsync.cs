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
        /// Gives a date to every artifact that no running workflow of its account uses any more: intermediate ones are kept a few days, results and uploads longer (18 §4.3).
        /// <para>While a workflow runs, the references of what it uses have no date. The timer calls this too, because an output may still arrive after its workflow ended.</para>
        /// </summary>
        /// <param name="npgsqlConnection">The open connection.</param>
        /// <param name="nodeSettingResults">The settings, for the time artifacts are kept.</param>
        /// <param name="userId">The account, or null for all.</param>
        /// <param name="commandTimeout">The timeout of a command in seconds.</param>
        /// <param name="cancellationToken">The cancellation token.</param>
        /// <returns>The number of artifacts that got a date, or null when nothing could be done.</returns>
        public static async Task<int?> ReleaseNodeWorkflowArtifactsAsync(this NpgsqlConnection? npgsqlConnection, List<NodeSettingResult>? nodeSettingResults, int? userId = null, int commandTimeout = 30, CancellationToken cancellationToken = default)
        {
            if (npgsqlConnection is null || nodeSettingResults is null)
            {
                return null;
            }

            string commandText = $@"
                WITH busy AS (
                    SELECT w.owner_user_id, unnest(w.input_artifacts) AS sha256
                    FROM {Constants.TableName.Workflow} w
                    WHERE w.status < 10 AND (@user_id IS NULL OR w.owner_user_id = @user_id)
                    UNION
                    SELECT w.owner_user_id, unnest(COALESCE(j.input_artifacts, '{{}}') || COALESCE(j.output_artifacts, '{{}}')) AS sha256
                    FROM {Constants.TableName.Workflow} w JOIN {Constants.TableName.Job} j ON j.workflow_id = w.id
                    WHERE w.status < 10 AND (@user_id IS NULL OR w.owner_user_id = @user_id)
                    UNION
                    SELECT w.owner_user_id, jsonb_array_elements_text(o.value) AS sha256
                    FROM {Constants.TableName.Workflow} w JOIN {Constants.TableName.WorkflowStep} s ON s.workflow_id = w.id CROSS JOIN LATERAL jsonb_each(s.outputs) o
                    WHERE w.status < 10 AND (@user_id IS NULL OR w.owner_user_id = @user_id))
                UPDATE {Constants.TableName.ArtifactReference} r
                SET released_at = now(), expires_at = now() + CASE WHEN r.role = {(int)NodeArtifactRole.Intermediate} THEN @intermediate ELSE @output END
                WHERE r.expires_at IS NULL AND (@user_id IS NULL OR r.owner_user_id = @user_id)
                  AND NOT EXISTS (SELECT 1 FROM busy b WHERE b.owner_user_id = r.owner_user_id AND b.sha256 = r.sha256)
                  AND NOT EXISTS (SELECT 1 FROM {Constants.TableName.Workflow} w WHERE w.id = r.workflow_id AND w.status < 10);";

            await using NpgsqlCommand npgsqlCommand = new(commandText, npgsqlConnection);
            npgsqlCommand.CommandTimeout = commandTimeout;
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("user_id", NpgsqlDbType.Integer) { Value = (object?)userId ?? DBNull.Value });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("intermediate", NpgsqlDbType.Interval) { Value = TimeSpan.FromDays(nodeSettingResults.First(x => x.Key == "retention.intermediateDays").Value) });
            npgsqlCommand.Parameters.Add(new NpgsqlParameter("output", NpgsqlDbType.Interval) { Value = TimeSpan.FromDays(nodeSettingResults.First(x => x.Key == "retention.outputDays").Value) });

            return await npgsqlCommand.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
