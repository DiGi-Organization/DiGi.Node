using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Validates the input of a job against the parameter schema of a script package (a JSON Schema subset) and returns the problems as short English sentences.
        /// </summary>
        /// <param name="inputJson">The input of the job as JSON text.</param>
        /// <param name="parametersJson">The parameter schema of the package as JSON text.</param>
        /// <returns>The problems with the input; an empty list means the input is valid.</returns>
        public static List<string> ParameterErrors(string? inputJson, string? parametersJson)
        {
            List<string> strings = [];

            if (string.IsNullOrWhiteSpace(inputJson))
            {
                strings.Add("The input is not valid JSON.");
                return strings;
            }

            JsonDocument inputDocument;
            try
            {
                inputDocument = JsonDocument.Parse(inputJson!);
            }
            catch (JsonException)
            {
                strings.Add("The input is not valid JSON.");
                return strings;
            }

            using (inputDocument)
            {
                JsonElement inputRoot = inputDocument.RootElement;
                if (inputRoot.ValueKind != JsonValueKind.Object)
                {
                    strings.Add("The input must be a JSON object.");
                    return strings;
                }

                if (string.IsNullOrWhiteSpace(parametersJson))
                {
                    return strings;
                }

                JsonDocument parametersDocument;
                try
                {
                    parametersDocument = JsonDocument.Parse(parametersJson!);
                }
                catch (JsonException)
                {
                    strings.Add("The parameter schema of the package cannot be read.");
                    return strings;
                }

                using (parametersDocument)
                {
                    JsonElement schemaRoot = parametersDocument.RootElement;
                    if (schemaRoot.ValueKind != JsonValueKind.Object)
                    {
                        strings.Add("The parameter schema of the package cannot be read.");
                        return strings;
                    }

                    Queue<(JsonElement Schema, JsonElement Value, string Path)> queue = new();
                    queue.Enqueue((schemaRoot, inputRoot, string.Empty));

                    while (queue.Count > 0 && strings.Count < 20)
                    {
                        (JsonElement Schema, JsonElement Value, string Path) item = queue.Dequeue();
                        JsonElement schema = item.Schema;
                        JsonElement value = item.Value;
                        string path = item.Path;
                        string label = path.Length == 0 ? "input" : path;
                        string prefix = path.Length == 0 ? string.Empty : path + ".";

                        if (schema.ValueKind != JsonValueKind.Object)
                        {
                            continue;
                        }

                        List<string> typeNames = [];
                        if (schema.TryGetProperty("type", out JsonElement typeElement))
                        {
                            if (typeElement.ValueKind == JsonValueKind.String)
                            {
                                typeNames.Add(typeElement.GetString()!);
                            }
                            else if (typeElement.ValueKind == JsonValueKind.Array)
                            {
                                foreach (JsonElement typeEntry in typeElement.EnumerateArray())
                                {
                                    if (typeEntry.ValueKind == JsonValueKind.String)
                                    {
                                        typeNames.Add(typeEntry.GetString()!);
                                    }
                                }
                            }
                        }

                        bool typeMatches = typeNames.Count == 0;
                        foreach (string typeName in typeNames)
                        {
                            switch (typeName)
                            {
                                case "object":
                                    if (value.ValueKind == JsonValueKind.Object)
                                    {
                                        typeMatches = true;
                                    }
                                    break;

                                case "array":
                                    if (value.ValueKind == JsonValueKind.Array)
                                    {
                                        typeMatches = true;
                                    }
                                    break;

                                case "string":
                                    if (value.ValueKind == JsonValueKind.String)
                                    {
                                        typeMatches = true;
                                    }
                                    break;

                                case "number":
                                    if (value.ValueKind == JsonValueKind.Number)
                                    {
                                        typeMatches = true;
                                    }
                                    break;

                                case "integer":
                                    if (value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out double integerCandidate) && !double.IsInfinity(integerCandidate) && integerCandidate == Math.Floor(integerCandidate))
                                    {
                                        typeMatches = true;
                                    }
                                    break;

                                case "boolean":
                                    if (value.ValueKind is JsonValueKind.True or JsonValueKind.False)
                                    {
                                        typeMatches = true;
                                    }
                                    break;

                                case "null":
                                    if (value.ValueKind == JsonValueKind.Null)
                                    {
                                        typeMatches = true;
                                    }
                                    break;
                            }

                            if (typeMatches)
                            {
                                break;
                            }
                        }

                        if (!typeMatches)
                        {
                            List<string> typeDescriptions = [];
                            foreach (string typeName in typeNames)
                            {
                                switch (typeName)
                                {
                                    case "object":
                                        typeDescriptions.Add("a JSON object");
                                        break;

                                    case "array":
                                        typeDescriptions.Add("a JSON array");
                                        break;

                                    case "string":
                                        typeDescriptions.Add("a string");
                                        break;

                                    case "number":
                                        typeDescriptions.Add("a number");
                                        break;

                                    case "integer":
                                        typeDescriptions.Add("an integer");
                                        break;

                                    case "boolean":
                                        typeDescriptions.Add("a boolean");
                                        break;

                                    case "null":
                                        typeDescriptions.Add("null");
                                        break;

                                    default:
                                        typeDescriptions.Add("a value of type " + typeName);
                                        break;
                                }
                            }

                            strings.Add($"{label} must be {string.Join(" or ", typeDescriptions)}.");
                            continue;
                        }

                        if (schema.TryGetProperty("enum", out JsonElement enumElement) && enumElement.ValueKind == JsonValueKind.Array)
                        {
                            bool enumMatches = false;
                            foreach (JsonElement enumEntry in enumElement.EnumerateArray())
                            {
                                bool entryMatches = false;
                                if (value.ValueKind == JsonValueKind.Number && enumEntry.ValueKind == JsonValueKind.Number)
                                {
                                    entryMatches = value.TryGetDouble(out double valueNumber) && enumEntry.TryGetDouble(out double enumNumber) && valueNumber == enumNumber;
                                }
                                else if (value.ValueKind == JsonValueKind.String && enumEntry.ValueKind == JsonValueKind.String)
                                {
                                    entryMatches = string.Equals(value.GetString(), enumEntry.GetString(), StringComparison.Ordinal);
                                }
                                else if (value.ValueKind == enumEntry.ValueKind)
                                {
                                    entryMatches = string.Equals(value.GetRawText(), enumEntry.GetRawText(), StringComparison.Ordinal);
                                }

                                if (entryMatches)
                                {
                                    enumMatches = true;
                                    break;
                                }
                            }

                            if (!enumMatches)
                            {
                                strings.Add($"{label} must be one of the allowed values.");
                            }
                        }

                        if (value.ValueKind == JsonValueKind.Number)
                        {
                            if (!value.TryGetDouble(out double number))
                            {
                                continue;
                            }

                            if (schema.TryGetProperty("minimum", out JsonElement minimumElement) && minimumElement.ValueKind == JsonValueKind.Number && minimumElement.TryGetDouble(out double minimum) && number < minimum)
                            {
                                strings.Add($"{label} must be at least {minimum.ToString(CultureInfo.InvariantCulture)}.");
                            }

                            if (schema.TryGetProperty("maximum", out JsonElement maximumElement) && maximumElement.ValueKind == JsonValueKind.Number && maximumElement.TryGetDouble(out double maximum) && number > maximum)
                            {
                                strings.Add($"{label} must be at most {maximum.ToString(CultureInfo.InvariantCulture)}.");
                            }

                            if (schema.TryGetProperty("exclusiveMinimum", out JsonElement exclusiveMinimumElement) && exclusiveMinimumElement.ValueKind == JsonValueKind.Number && exclusiveMinimumElement.TryGetDouble(out double exclusiveMinimum) && number <= exclusiveMinimum)
                            {
                                strings.Add($"{label} must be more than {exclusiveMinimum.ToString(CultureInfo.InvariantCulture)}.");
                            }

                            if (schema.TryGetProperty("exclusiveMaximum", out JsonElement exclusiveMaximumElement) && exclusiveMaximumElement.ValueKind == JsonValueKind.Number && exclusiveMaximumElement.TryGetDouble(out double exclusiveMaximum) && number >= exclusiveMaximum)
                            {
                                strings.Add($"{label} must be less than {exclusiveMaximum.ToString(CultureInfo.InvariantCulture)}.");
                            }
                        }

                        if (value.ValueKind == JsonValueKind.String)
                        {
                            string text = value.GetString()!;

                            // JSON Schema counts characters, not the two UTF-16 units some of them take.
                            int length = text.Length;
                            foreach (char @char in text)
                            {
                                if (char.IsLowSurrogate(@char))
                                {
                                    length--;
                                }
                            }

                            if (schema.TryGetProperty("minLength", out JsonElement minLengthElement) && minLengthElement.ValueKind == JsonValueKind.Number && minLengthElement.TryGetDouble(out double minLength) && length < minLength)
                            {
                                strings.Add($"{label} must be at least {minLength.ToString(CultureInfo.InvariantCulture)} characters long.");
                            }

                            if (schema.TryGetProperty("maxLength", out JsonElement maxLengthElement) && maxLengthElement.ValueKind == JsonValueKind.Number && maxLengthElement.TryGetDouble(out double maxLength) && length > maxLength)
                            {
                                strings.Add($"{label} must be at most {maxLength.ToString(CultureInfo.InvariantCulture)} characters long.");
                            }
                        }

                        if (value.ValueKind == JsonValueKind.Object)
                        {
                            if (schema.TryGetProperty("required", out JsonElement requiredElement) && requiredElement.ValueKind == JsonValueKind.Array)
                            {
                                foreach (JsonElement requiredEntry in requiredElement.EnumerateArray())
                                {
                                    if (requiredEntry.ValueKind == JsonValueKind.String)
                                    {
                                        string name = requiredEntry.GetString()!;
                                        if (!value.TryGetProperty(name, out _))
                                        {
                                            strings.Add($"{prefix}{name} is required.");
                                        }
                                    }
                                }
                            }

                            bool hasProperties = schema.TryGetProperty("properties", out JsonElement propertiesElement) && propertiesElement.ValueKind == JsonValueKind.Object;
                            bool closed = schema.TryGetProperty("additionalProperties", out JsonElement additionalPropertiesElement) && additionalPropertiesElement.ValueKind == JsonValueKind.False;
                            foreach (JsonProperty property in value.EnumerateObject())
                            {
                                if (hasProperties && propertiesElement.TryGetProperty(property.Name, out JsonElement propertySchema))
                                {
                                    queue.Enqueue((propertySchema, property.Value, prefix + property.Name));
                                }
                                else if (closed)
                                {
                                    strings.Add($"{prefix}{property.Name} is not a parameter of this script.");
                                }
                            }
                        }

                        if (value.ValueKind == JsonValueKind.Array)
                        {
                            if (schema.TryGetProperty("minItems", out JsonElement minItemsElement) && minItemsElement.ValueKind == JsonValueKind.Number && minItemsElement.TryGetDouble(out double minItems) && value.GetArrayLength() < minItems)
                            {
                                strings.Add($"{label} must have at least {minItems.ToString(CultureInfo.InvariantCulture)} items.");
                            }

                            if (schema.TryGetProperty("maxItems", out JsonElement maxItemsElement) && maxItemsElement.ValueKind == JsonValueKind.Number && maxItemsElement.TryGetDouble(out double maxItems) && value.GetArrayLength() > maxItems)
                            {
                                strings.Add($"{label} must have at most {maxItems.ToString(CultureInfo.InvariantCulture)} items.");
                            }

                            if (schema.TryGetProperty("items", out JsonElement itemsElement))
                            {
                                int index = 0;
                                foreach (JsonElement arrayEntry in value.EnumerateArray())
                                {
                                    queue.Enqueue((itemsElement, arrayEntry, $"{label}[{index}]"));
                                    index++;
                                }
                            }
                        }
                    }
                }
            }

            // One value can add several problems, so the cap of the loop is applied to the answer too.
            if (strings.Count > 20)
            {
                strings.RemoveRange(20, strings.Count - 20);
            }

            return strings;
        }
    }
}