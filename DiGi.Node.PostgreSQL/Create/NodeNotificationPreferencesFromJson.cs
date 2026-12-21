using DiGi.Node.Classes;
using DiGi.Node.Enums;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Create
    {
        /// <summary>
        /// Reads the preferences of <c>node.notification_preference.preferences</c>: an object whose names are the numbers of categories and whose values are arrays of the numbers of channels.
        /// <para>The numbers are kept as they are stored, also those this version of the server has no name for (D63): a stored channel is never dropped.</para>
        /// </summary>
        /// <param name="json">The stored text, or null.</param>
        /// <returns>The preferences, in the order they are stored; empty when the text is missing or does not have that shape.</returns>
        public static List<NodeNotificationPreference> NodeNotificationPreferencesFromJson(string? json)
        {
            List<NodeNotificationPreference> result = [];
            if (string.IsNullOrWhiteSpace(json))
            {
                return result;
            }

            try
            {
                if (JsonNode.Parse(json!) is not JsonObject jsonObject)
                {
                    return result;
                }

                foreach (KeyValuePair<string, JsonNode?> keyValuePair in jsonObject)
                {
                    if (!int.TryParse(keyValuePair.Key, NumberStyles.Integer, CultureInfo.InvariantCulture, out int category) || category == 0 || keyValuePair.Value is not JsonArray jsonArray)
                    {
                        continue;
                    }

                    List<NodeNotificationChannel> nodeNotificationChannels = [];
                    foreach (JsonNode? jsonNode in jsonArray)
                    {
                        if (jsonNode is JsonValue jsonValue && jsonValue.TryGetValue(out int channel))
                        {
                            nodeNotificationChannels.Add((NodeNotificationChannel)channel);
                        }
                    }

                    result.Add(new NodeNotificationPreference((NodeEventCategory)category, nodeNotificationChannels));
                }
            }
            catch (JsonException)
            {
                return [];
            }

            return result;
        }
    }
}
