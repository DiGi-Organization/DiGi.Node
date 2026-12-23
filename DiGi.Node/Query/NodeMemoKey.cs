using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the key under which the outputs of a deterministic step are found again (18 §5.4): the SHA-256 over the package, its tools, the parameters in canonical form and the inputs by name. The caller looks it up for one account only.
        /// <para>Two texts of the same parameters give one key when they differ in white space or in the order of members. Numbers count as they are written, so 1 and 1.0 give two keys: the step then runs once more, and never gets a wrong result.</para>
        /// </summary>
        /// <param name="packageSha256">The SHA-256 of the package.</param>
        /// <param name="toolSha256s">The SHA-256 of each tool package, or null for none. Their order does not count.</param>
        /// <param name="parametersJson">The parameters of the step as JSON text, or null for none.</param>
        /// <param name="inputs">The ids of the artifacts of each input, in their order, or null for none.</param>
        /// <returns>The key as lower-case hexadecimal, or null when a part is missing or cannot be read. A step without a key always runs.</returns>
        public static string? NodeMemoKey(string? packageSha256, IEnumerable<string>? toolSha256s, string? parametersJson, IReadOnlyDictionary<string, IReadOnlyList<string>>? inputs)
        {
            if (string.IsNullOrWhiteSpace(packageSha256))
            {
                return null;
            }

            JsonObject jsonObject_Input = [];
            foreach (KeyValuePair<string, IReadOnlyList<string>> keyValuePair in inputs ?? new Dictionary<string, IReadOnlyList<string>>())
            {
                if (keyValuePair.Value is null || keyValuePair.Value.Any(string.IsNullOrWhiteSpace))
                {
                    return null;
                }

                jsonObject_Input[keyValuePair.Key] = new JsonArray([.. keyValuePair.Value.Select(x => (JsonNode?)JsonValue.Create(x))]);
            }

            StringBuilder stringBuilder = new();
            try
            {
                JsonArray jsonArray = [string.IsNullOrWhiteSpace(parametersJson) ? null : JsonNode.Parse(parametersJson!)];

                // The canonical form knows whole numbers only and leaves out null members. Each value therefore becomes a text
                // whose first letter is its kind, so no two different values become the same text.
                Queue<JsonNode> queue = new();
                queue.Enqueue(jsonArray);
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
                            else
                            {
                                jsonObject[keyValuePair.Key] = Text(keyValuePair.Value);
                            }
                        }
                    }
                    else if (jsonNode is JsonArray jsonArray_Temp)
                    {
                        for (int i = 0; i < jsonArray_Temp.Count; i++)
                        {
                            if (jsonArray_Temp[i] is JsonObject or JsonArray)
                            {
                                queue.Enqueue(jsonArray_Temp[i]!);
                            }
                            else
                            {
                                jsonArray_Temp[i] = Text(jsonArray_Temp[i]);
                            }
                        }
                    }
                }

                JsonObject jsonObject_Key = new()
                {
                    ["Package"] = packageSha256,
                    ["Tools"] = new JsonArray([.. (toolSha256s ?? []).OrderBy(x => x, StringComparer.Ordinal).Select(x => (JsonNode?)JsonValue.Create(x))]),
                    ["Parameters"] = jsonArray,
                    ["Inputs"] = jsonObject_Input,
                };

                if (!stringBuilder.AppendCanonicalJson(jsonObject_Key))
                {
                    return null;
                }
            }
            catch (Exception exception) when (exception is JsonException or ArgumentException)
            {
                // A member given twice is found only when the object is read, and then as an ArgumentException.
                return null;
            }

            using SHA256 sHA256 = SHA256.Create();
            return BitConverter.ToString(sHA256.ComputeHash(Encoding.UTF8.GetBytes(stringBuilder.ToString()))).Replace("-", string.Empty).ToLowerInvariant();

            static string Text(JsonNode? jsonNode)
            {
                return jsonNode?.GetValueKind() switch
                {
                    null => "null",
                    JsonValueKind.String => "s" + jsonNode.GetValue<string>(),
                    JsonValueKind.Number => "n" + jsonNode.ToJsonString(),
                    _ => "b" + jsonNode.ToJsonString(),
                };
            }
        }
    }
}
