using System;
using System.Collections.Generic;
using System.Text.Json;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Says whether a text is JSON that a <c>jsonb</c> column takes: it parses, no name or string value holds the character NUL or half a surrogate pair, and every number is finite.
        /// <para>PostgreSQL accepts less than a JSON parser does, so JSON a machine sent is checked here before it reaches a command.</para>
        /// </summary>
        /// <param name="json">The text, or null.</param>
        /// <returns>True when it can be stored as <c>jsonb</c>.</returns>
        public static bool IsPostgreSQLJson(this string? json)
        {
            if (json is null)
            {
                return false;
            }

            try
            {
                using JsonDocument jsonDocument = JsonDocument.Parse(json);

                Stack<JsonElement> jsonElements = new();
                jsonElements.Push(jsonDocument.RootElement);
                while (jsonElements.Count > 0)
                {
                    JsonElement jsonElement = jsonElements.Pop();
                    switch (jsonElement.ValueKind)
                    {
                        case JsonValueKind.Object:
                            foreach (JsonProperty jsonProperty in jsonElement.EnumerateObject())
                            {
                                if (jsonProperty.Name.Contains('\0'))
                                {
                                    return false;
                                }

                                jsonElements.Push(jsonProperty.Value);
                            }

                            break;

                        case JsonValueKind.Array:
                            foreach (JsonElement jsonElement_Item in jsonElement.EnumerateArray())
                            {
                                jsonElements.Push(jsonElement_Item);
                            }

                            break;

                        case JsonValueKind.String:
                            // GetString throws InvalidOperationException for half a surrogate pair.
                            if (jsonElement.GetString()?.Contains('\0') == true)
                            {
                                return false;
                            }

                            break;

                        case JsonValueKind.Number:
                            if (!jsonElement.TryGetDouble(out double value) || double.IsInfinity(value))
                            {
                                return false;
                            }

                            break;
                    }
                }

                return true;
            }
            catch (Exception exception) when (exception is JsonException or InvalidOperationException or ArgumentException)
            {
                return false;
            }
        }
    }
}
