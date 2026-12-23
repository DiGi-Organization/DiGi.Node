using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Puts the parameters of a workflow into the parameters of one of its steps: a text "$params.name" anywhere in them becomes the value of that parameter, as it was written.
        /// <para>A member whose parameter was not given is left out, so the schema of the package decides whether it may be missing; inside an array the value is null.</para>
        /// </summary>
        /// <param name="stepParametersJson">The parameters of the step in the definition, or null for none.</param>
        /// <param name="parametersJson">The values of the parameters of the workflow, or null for none.</param>
        /// <returns>The parameters of the step as a JSON object, or null when one of the two texts is not a JSON object.</returns>
        public static string? NodeWorkflowStepParametersJson(string? stepParametersJson, string? parametersJson)
        {
            const string prefix = "$params.";

            try
            {
                if (JsonNode.Parse(string.IsNullOrWhiteSpace(stepParametersJson) ? "{}" : stepParametersJson!) is not JsonObject result
                    || JsonNode.Parse(string.IsNullOrWhiteSpace(parametersJson) ? "{}" : parametersJson!) is not JsonObject jsonObject_Parameters)
                {
                    return null;
                }

                Queue<JsonNode> queue = new([result]);
                while (queue.Count > 0)
                {
                    JsonNode jsonNode = queue.Dequeue();
                    if (jsonNode is JsonObject jsonObject)
                    {
                        foreach (KeyValuePair<string, JsonNode?> keyValuePair in jsonObject.ToList())
                        {
                            if (keyValuePair.Value is JsonObject or JsonArray)
                            {
                                queue.Enqueue(keyValuePair.Value);
                            }
                            else if (Name(keyValuePair.Value) is string name)
                            {
                                if (jsonObject_Parameters.TryGetPropertyValue(name, out JsonNode? jsonNode_Value))
                                {
                                    jsonObject[keyValuePair.Key] = jsonNode_Value?.DeepClone();
                                }
                                else
                                {
                                    jsonObject.Remove(keyValuePair.Key);
                                }
                            }
                        }
                    }
                    else if (jsonNode is JsonArray jsonArray)
                    {
                        for (int i = 0; i < jsonArray.Count; i++)
                        {
                            if (jsonArray[i] is JsonObject or JsonArray)
                            {
                                queue.Enqueue(jsonArray[i]!);
                            }
                            else if (Name(jsonArray[i]) is string name)
                            {
                                jsonArray[i] = jsonObject_Parameters.TryGetPropertyValue(name, out JsonNode? jsonNode_Value) ? jsonNode_Value?.DeepClone() : null;
                            }
                        }
                    }
                }

                return result.ToJsonString();
            }
            catch (Exception exception) when (exception is JsonException or ArgumentException)
            {
                // A member given twice is found only when the object is read, and then as an ArgumentException.
                return null;
            }

            static string? Name(JsonNode? jsonNode)
            {
                return jsonNode?.GetValueKind() == JsonValueKind.String && jsonNode.GetValue<string>() is string text && text.StartsWith(prefix, StringComparison.Ordinal) ? text.Substring(prefix.Length) : null;
            }
        }
    }
}
