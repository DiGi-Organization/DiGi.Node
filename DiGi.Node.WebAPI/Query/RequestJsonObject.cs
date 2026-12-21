using DiGi.Core.Interfaces;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Rebuilds the body of a request against the contract it is read into, before anything is constructed from it (D1, 07 T9): only the members of the contract are kept, every nested object gets the type the contract declares - never one the sender names - every value must have the kind of its member, and no text may hold a control character.
        /// </summary>
        /// <param name="jsonObject">The body as it arrived, or null.</param>
        /// <param name="type">The contract the body is read into.</param>
        /// <param name="jsonTextName">The member that holds JSON text of its own, where line breaks and tabs are part of the text that was signed, or null.</param>
        /// <returns>The rebuilt body, empty for a null body; null when the body does not fit the contract.</returns>
        public static JsonObject? RequestJsonObject(JsonObject? jsonObject, Type? type, string? jsonTextName = null)
        {
            if (type is null)
            {
                return null;
            }

            if (jsonObject is null)
            {
                return [];
            }

            try
            {
                // Parsed from its own text, so every value below reads the same way however the body was built.
                if (JsonNode.Parse(jsonObject.ToJsonString()) is not JsonObject jsonObject_Parsed)
                {
                    return null;
                }

                JsonObject result = [];
                result[Core.Constants.Serialization.PropertyName.Type] = Core.Query.FullTypeName(type);

                foreach (FieldInfo fieldInfo in type.GetFields(BindingFlags.Instance | BindingFlags.NonPublic))
                {
                    string? name = fieldInfo.GetCustomAttribute<JsonPropertyNameAttribute>()?.Name;
                    if (name is null || !jsonObject_Parsed.TryGetPropertyValue(name, out JsonNode? jsonNode))
                    {
                        continue;
                    }

                    if (jsonNode is null)
                    {
                        result[name] = null;
                        continue;
                    }

                    Type type_Field = Nullable.GetUnderlyingType(fieldInfo.FieldType) ?? fieldInfo.FieldType;
                    JsonValueKind jsonValueKind = jsonNode.GetValueKind();

                    if (type_Field.IsGenericType && type_Field.GetGenericTypeDefinition() == typeof(List<>))
                    {
                        Type type_Item = type_Field.GetGenericArguments()[0];
                        if (jsonNode is not JsonArray jsonArray)
                        {
                            return null;
                        }

                        // A list of ids or of numbered values (an enum is sent as its number): every item must have that kind.
                        if (type_Item == typeof(Guid) || type_Item == typeof(int) || type_Item.IsEnum)
                        {
                            JsonArray jsonArray_Values = [];
                            foreach (JsonNode? jsonNode_Item in jsonArray)
                            {
                                if (jsonNode_Item is not JsonValue jsonValue_Item)
                                {
                                    return null;
                                }

                                JsonValueKind jsonValueKind_Item = jsonValue_Item.GetValueKind();
                                bool valid_Item = type_Item == typeof(Guid)
                                    ? jsonValueKind_Item == JsonValueKind.String && Guid.TryParse(jsonValue_Item.GetValue<string>(), out _)
                                    : jsonValueKind_Item == JsonValueKind.Number && int.TryParse(jsonValue_Item.ToJsonString(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out _);

                                if (!valid_Item)
                                {
                                    return null;
                                }

                                jsonArray_Values.Add(jsonValue_Item.DeepClone());
                            }

                            result[name] = jsonArray_Values;
                            continue;
                        }

                        if (!typeof(ISerializableObject).IsAssignableFrom(type_Item))
                        {
                            return null;
                        }

                        JsonArray jsonArray_Result = [];
                        foreach (JsonNode? jsonNode_Item in jsonArray)
                        {
                            if (jsonNode_Item is not JsonObject jsonObject_Item || RequestJsonObject(jsonObject_Item, type_Item) is not JsonObject jsonObject_Item_Result)
                            {
                                return null;
                            }

                            jsonArray_Result.Add((JsonNode)jsonObject_Item_Result);
                        }

                        result[name] = jsonArray_Result;
                    }
                    else if (typeof(ISerializableObject).IsAssignableFrom(type_Field))
                    {
                        if (jsonNode is not JsonObject jsonObject_Member || RequestJsonObject(jsonObject_Member, type_Field) is not JsonObject jsonObject_Member_Result)
                        {
                            return null;
                        }

                        result[name] = jsonObject_Member_Result;
                    }
                    else if (type_Field == typeof(string))
                    {
                        if (jsonValueKind != JsonValueKind.String)
                        {
                            return null;
                        }

                        string text = jsonNode.GetValue<string>();
                        if (name != jsonTextName && HasControlCharacters(text))
                        {
                            return null;
                        }

                        result[name] = text;
                    }
                    else if (type_Field == typeof(Guid))
                    {
                        if (jsonValueKind != JsonValueKind.String || !Guid.TryParse(jsonNode.GetValue<string>(), out Guid guid))
                        {
                            return null;
                        }

                        result[name] = JsonValue.Create(guid);
                    }
                    else
                    {
                        bool valid = false;
                        if (type_Field == typeof(bool))
                        {
                            valid = jsonValueKind is JsonValueKind.True or JsonValueKind.False;
                        }
                        else if (type_Field == typeof(int) || (type_Field.IsEnum && jsonValueKind == JsonValueKind.Number))
                        {
                            valid = jsonValueKind == JsonValueKind.Number && int.TryParse(jsonNode.ToJsonString(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out _);
                        }
                        else if (type_Field.IsEnum)
                        {
                            valid = jsonValueKind == JsonValueKind.String && !HasControlCharacters(jsonNode.GetValue<string>());
                        }
                        else if (type_Field == typeof(long))
                        {
                            valid = jsonValueKind == JsonValueKind.Number && long.TryParse(jsonNode.ToJsonString(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out _);
                        }
                        else if (type_Field == typeof(double))
                        {
                            valid = jsonValueKind == JsonValueKind.Number;
                        }
                        else if (type_Field == typeof(DateTimeOffset))
                        {
                            valid = jsonValueKind == JsonValueKind.String && DateTimeOffset.TryParse(jsonNode.GetValue<string>(), CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, out _);
                        }

                        // A member of a kind this method does not know is refused, not passed through.
                        if (!valid)
                        {
                            return null;
                        }

                        result[name] = jsonNode.DeepClone();
                    }
                }

                return result;
            }
            catch (Exception exception) when (exception is ArgumentException or InvalidOperationException or FormatException or JsonException)
            {
                // A repeated member name, a broken character or nesting that is too deep.
                return null;
            }
        }
    }
}
