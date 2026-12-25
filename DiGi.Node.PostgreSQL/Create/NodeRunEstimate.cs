using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Reads the stored estimate of a job or a workflow.
        /// </summary>
        /// <param name="json">The content of the column <c>estimate</c>.</param>
        /// <returns>The estimate, or null when there is none or it cannot be read.</returns>
        public static DiGi.Node.Classes.NodeRunEstimate? NodeRunEstimate(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            try
            {
                return JsonNode.Parse(json!) is JsonObject jsonObject ? new DiGi.Node.Classes.NodeRunEstimate(jsonObject) : null;
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
