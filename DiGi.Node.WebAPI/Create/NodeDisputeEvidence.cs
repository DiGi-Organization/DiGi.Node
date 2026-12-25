using DiGi.Node.WebAPI.Classes;
using System;
using System.Globalization;
using System.Linq;
using System.Text.Json.Nodes;

namespace DiGi.Node.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Writes down what the server's check found for one job, as it is added to the evidence of a disputed machine (07 §6).
        /// </summary>
        /// <param name="nodeSolarComparison">What the comparison of the machine found.</param>
        /// <param name="workflowId">The workflow.</param>
        /// <param name="jobId">The first job of the machine that differed.</param>
        /// <param name="solverVersion">The solver version of the check.</param>
        /// <returns>The entry: the job, the number of values that could not be confirmed, and the first of them with both values and the limit.</returns>
        public static JsonObject NodeDisputeEvidence(this NodeSolarComparison nodeSolarComparison, Guid workflowId, Guid jobId, int solverVersion)
        {
            return new JsonObject()
            {
                ["At"] = DateTimeOffset.UtcNow.ToString("o", CultureInfo.InvariantCulture),
                ["WorkflowId"] = workflowId.ToString(),
                ["JobId"] = jobId.ToString(),
                ["SolverVersion"] = solverVersion,
                ["RefusedCount"] = nodeSolarComparison.Count_Refused,
                ["ExceededCount"] = nodeSolarComparison.Counts_Exceeded.Values.Sum(),
                ["ComparedCount"] = nodeSolarComparison.Counts.Values.Sum(),
                ["Differences"] = new JsonArray([.. nodeSolarComparison.Differences.Select(x => (JsonNode)new JsonObject()
                {
                    ["CountyId"] = x.CountyId,
                    ["Reference"] = x.Reference,
                    ["Radius"] = x.Radius,
                    ["Surface"] = x.SurfaceReference,
                    ["Quantity"] = x.Quantity.ToString(),
                    ["Node"] = x.Value_Node is double value_Node && double.IsFinite(value_Node) ? value_Node : null,
                    ["Server"] = x.Value_Server is double value_Server && double.IsFinite(value_Server) ? value_Server : null,
                    ["Limit"] = x.Limit,
                })]),
            };
        }
    }
}
