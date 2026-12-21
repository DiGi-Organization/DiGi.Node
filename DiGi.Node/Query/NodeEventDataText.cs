using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Reads one value of the data of an event as text that is safe to put into a sentence.
        /// <para>The data of an event carries names chosen by others (a machine, a script), so the text has no control characters and is at most 100 characters long. Numbers are written with the invariant culture. A value that is not a string, a number or a boolean reads as missing.</para>
        /// </summary>
        /// <param name="jsonObject">The data of the event, or null.</param>
        /// <param name="key">The name of the value.</param>
        /// <returns>The text, or null when the data is null, the value is missing, empty or not a plain value.</returns>
        public static string? NodeEventDataText(this JsonObject? jsonObject, string? key)
        {
            if (jsonObject is null || key is null || !jsonObject.TryGetPropertyValue(key, out JsonNode? jsonNode) || jsonNode is not JsonValue jsonValue)
            {
                return null;
            }

            string? result;
            if (jsonValue.TryGetValue(out string? text))
            {
                result = text;
            }
            else if (jsonValue.TryGetValue(out bool flag))
            {
                result = flag ? "true" : "false";
            }
            else if (jsonValue.TryGetValue(out long integer))
            {
                result = integer.ToString(CultureInfo.InvariantCulture);
            }
            else if (jsonValue.TryGetValue(out double number))
            {
                result = number.ToString("0.##", CultureInfo.InvariantCulture);
            }
            else
            {
                return null;
            }

            if (result is null)
            {
                return null;
            }

            StringBuilder stringBuilder = new();
            foreach (char character in result)
            {
                stringBuilder.Append(char.IsControl(character) ? ' ' : character);
            }

            result = stringBuilder.ToString().Trim();
            if (result.Length > 100)
            {
                result = result.Substring(0, 97) + "...";
            }

            return result.Length == 0 ? null : result;
        }
    }
}
