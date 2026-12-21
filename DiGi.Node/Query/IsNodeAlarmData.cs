using System.Linq;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Says whether the data of an operator alarm is allowed to be stored and told (17 §3.6, D92): it carries the text of the alarm and the name of the machine or step, never a job's input, result or log.
        /// <para>The rule is by form, so a value that is not a name cannot hide in it: the data is a flat object, every value is a string of at most 200 characters, a number or a boolean, and the object holds a non-blank string <c>alarm</c> and is at most 4 KiB when written as JSON (the limit of the data of an event).</para>
        /// </summary>
        /// <param name="jsonObject">The data of the alarm, or null.</param>
        /// <returns>True when the data may be stored and told; false for null, a missing or blank <c>alarm</c>, a nested value or one that is too long, and an object over 4 KiB.</returns>
        public static bool IsNodeAlarmData(this JsonObject? jsonObject)
        {
            if (jsonObject is null || jsonObject.Count == 0 || jsonObject.ToJsonString().Length > 4096)
            {
                return false;
            }

            if (jsonObject["alarm"] is not JsonValue jsonValue_Alarm || !jsonValue_Alarm.TryGetValue(out string? alarm) || string.IsNullOrWhiteSpace(alarm))
            {
                return false;
            }

            return jsonObject.All(x => x.Value is JsonValue jsonValue && jsonValue.GetValueKind() switch
            {
                JsonValueKind.String => jsonValue.TryGetValue(out string? text) && text.Length <= 200,
                JsonValueKind.Number or JsonValueKind.True or JsonValueKind.False => true,
                _ => false,
            });
        }
    }
}
