using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Reads the stored answer of the AI permissions of a job or a workflow.
        /// </summary>
        /// <param name="json">The content of the column <c>permission</c>.</param>
        /// <returns>The record, or null when there is none or it cannot be read.</returns>
        public static DiGi.Node.Classes.NodeJobPermission? NodeJobPermission(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return null;
            }

            try
            {
                return JsonNode.Parse(json!) is JsonObject jsonObject ? new DiGi.Node.Classes.NodeJobPermission(jsonObject) : null;
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
