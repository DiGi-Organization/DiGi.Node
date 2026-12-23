using System;
using System.Collections.Generic;
using System.Text.Json;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the ids of the artifacts a parameter of a workflow names: one id as a text, or several as an array of texts. An id may begin with "sha256:".
        /// </summary>
        /// <param name="parametersJson">The values of the parameters as a JSON object.</param>
        /// <param name="name">The name of the parameter.</param>
        /// <returns>The ids in their order, or null when the parameter is missing or holds anything else.</returns>
        public static List<string>? NodeWorkflowArtifactIds(string? parametersJson, string? name)
        {
            const string prefix = "sha256:";

            if (string.IsNullOrWhiteSpace(parametersJson) || string.IsNullOrWhiteSpace(name))
            {
                return null;
            }

            try
            {
                using JsonDocument jsonDocument = JsonDocument.Parse(parametersJson!);
                if (jsonDocument.RootElement.ValueKind != JsonValueKind.Object || !jsonDocument.RootElement.TryGetProperty(name!, out JsonElement jsonElement))
                {
                    return null;
                }

                List<JsonElement> jsonElements = jsonElement.ValueKind == JsonValueKind.Array ? [.. jsonElement.EnumerateArray()] : [jsonElement];

                List<string> result = [];
                foreach (JsonElement jsonElement_Item in jsonElements)
                {
                    if (jsonElement_Item.ValueKind != JsonValueKind.String)
                    {
                        return null;
                    }

                    string text = jsonElement_Item.GetString()!;
                    string sha256 = text.StartsWith(prefix, StringComparison.Ordinal) ? text.Substring(prefix.Length) : text;
                    if (!IsSha256(sha256))
                    {
                        return null;
                    }

                    result.Add(sha256);
                }

                return result;
            }
            catch (JsonException)
            {
                return null;
            }
        }
    }
}
