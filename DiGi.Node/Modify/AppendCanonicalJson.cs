using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Node
{
    /// <summary>
    /// Provides the methods that change an object of DiGi Node.
    /// </summary>
    public static partial class Modify
    {
        /// <summary>
        /// Appends the canonical form of a JSON node: keys in ordinal order at every level, no whitespace outside strings, object members without a value left out, whole numbers only.
        /// <para>Strings are escaped here and not by the serializer, whose escaping may change with its version. Only the quotation mark, the backslash and control characters are escaped.</para>
        /// </summary>
        /// <param name="stringBuilder">The text to append to.</param>
        /// <param name="jsonNode">The node; null is written as a JSON null.</param>
        /// <returns>True when the node was appended; false when it has no canonical form, and the text is then not usable.</returns>
        public static bool AppendCanonicalJson(this StringBuilder? stringBuilder, JsonNode? jsonNode)
        {
            if (stringBuilder is null)
            {
                return false;
            }

            if (jsonNode is null)
            {
                stringBuilder.Append("null");
                return true;
            }

            if (jsonNode is JsonObject jsonObject)
            {
                stringBuilder.Append('{');
                bool isFirst = true;
                foreach (KeyValuePair<string, JsonNode?> keyValuePair in jsonObject.Where(x => x.Value is not null).OrderBy(x => x.Key, StringComparer.Ordinal))
                {
                    if (!isFirst)
                    {
                        stringBuilder.Append(',');
                    }

                    isFirst = false;
                    if (!stringBuilder.AppendCanonicalJson(JsonValue.Create(keyValuePair.Key)))
                    {
                        return false;
                    }

                    stringBuilder.Append(':');
                    if (!stringBuilder.AppendCanonicalJson(keyValuePair.Value))
                    {
                        return false;
                    }
                }

                stringBuilder.Append('}');
                return true;
            }

            if (jsonNode is JsonArray jsonArray)
            {
                stringBuilder.Append('[');
                for (int i = 0; i < jsonArray.Count; i++)
                {
                    if (i > 0)
                    {
                        stringBuilder.Append(',');
                    }

                    if (!stringBuilder.AppendCanonicalJson(jsonArray[i]))
                    {
                        return false;
                    }
                }

                stringBuilder.Append(']');
                return true;
            }

            switch (jsonNode.GetValueKind())
            {
                case JsonValueKind.True:
                    stringBuilder.Append("true");
                    return true;

                case JsonValueKind.False:
                    stringBuilder.Append("false");
                    return true;

                case JsonValueKind.Number:
                    if (!long.TryParse(jsonNode.ToJsonString(), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out long number))
                    {
                        return false;
                    }

                    stringBuilder.Append(number.ToString(CultureInfo.InvariantCulture));
                    return true;

                case JsonValueKind.String:
                    string text = jsonNode.GetValue<string>();
                    stringBuilder.Append('"');
                    for (int i = 0; i < text.Length; i++)
                    {
                        char @char = text[i];
                        if (char.IsHighSurrogate(@char) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                        {
                            stringBuilder.Append(@char).Append(text[++i]);
                        }
                        else if (char.IsSurrogate(@char))
                        {
                            return false;
                        }
                        else if (@char is '"' or '\\')
                        {
                            stringBuilder.Append('\\').Append(@char);
                        }
                        else if (@char < ' ')
                        {
                            stringBuilder.Append("\\u").Append(((int)@char).ToString("x4", CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            stringBuilder.Append(@char);
                        }
                    }

                    stringBuilder.Append('"');
                    return true;

                default:
                    return false;
            }
        }
    }
}
