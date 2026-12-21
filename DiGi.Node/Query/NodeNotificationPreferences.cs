using DiGi.Node.Classes;
using DiGi.Node.Enums;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the preferences that count for an account: the stored ones over the defaults of 17 §6, with the channels that cannot be muted always on.
        /// <para>A category the account stored replaces its default; a category it did not store keeps the default. A channel the server does not know (D63) and a category the server does not know are kept as they were stored, never dropped. A channel listed twice counts once, and the channels are in the order of their values.</para>
        /// </summary>
        /// <param name="nodeNotificationPreferences">The stored preferences, or null for none.</param>
        /// <returns>One preference per default category, in the order of the defaults, then the stored ones of other categories in the order of their values.</returns>
        public static List<NodeNotificationPreference> NodeNotificationPreferences(IEnumerable<NodeNotificationPreference>? nodeNotificationPreferences)
        {
            Dictionary<Enums.NodeEventCategory, List<NodeNotificationChannel>> dictionary = [];
            foreach (NodeNotificationPreference nodeNotificationPreference in nodeNotificationPreferences ?? [])
            {
                if (nodeNotificationPreference is null || nodeNotificationPreference.Category == Enums.NodeEventCategory.Undefined)
                {
                    continue;
                }

                // The last one stored for a category counts.
                dictionary[nodeNotificationPreference.Category] = nodeNotificationPreference.Channels ?? [];
            }

            List<NodeNotificationPreference> result = [];
            foreach (NodeNotificationPreference nodeNotificationPreference_Default in Create.NodeNotificationPreferences())
            {
                dictionary.TryGetValue(nodeNotificationPreference_Default.Category, out List<NodeNotificationChannel>? nodeNotificationChannels);
                result.Add(new NodeNotificationPreference(nodeNotificationPreference_Default.Category, Channels(nodeNotificationPreference_Default.Category, nodeNotificationChannels ?? nodeNotificationPreference_Default.Channels)));
                dictionary.Remove(nodeNotificationPreference_Default.Category);
            }

            foreach (KeyValuePair<Enums.NodeEventCategory, List<NodeNotificationChannel>> keyValuePair in dictionary.OrderBy(x => (int)x.Key))
            {
                result.Add(new NodeNotificationPreference(keyValuePair.Key, Channels(keyValuePair.Key, keyValuePair.Value)));
            }

            return result;

            static List<NodeNotificationChannel> Channels(Enums.NodeEventCategory nodeEventCategory, IEnumerable<NodeNotificationChannel>? nodeNotificationChannels_Chosen)
            {
                return [.. (nodeNotificationChannels_Chosen ?? []).Where(x => x != NodeNotificationChannel.Undefined).Concat(NodeNotificationChannels(nodeEventCategory)).Distinct().OrderBy(x => (int)x)];
            }
        }
    }
}
