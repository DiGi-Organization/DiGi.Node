using DiGi.Node.Enums;
using System.Collections.Generic;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the channels a category always reaches, which no preference can switch off (17 §1 rule 4 and §6).
        /// <para>Security reaches the bell, the tray and e-mail; a decision the bell and the tray; the alarms of the operator the bell. The feed is not a channel: it keeps everything.</para>
        /// </summary>
        /// <param name="nodeEventCategory">The category.</param>
        /// <returns>The channels in the order of their values; empty for a category that can be muted entirely.</returns>
        public static List<NodeNotificationChannel> NodeNotificationChannels(Enums.NodeEventCategory nodeEventCategory)
        {
            return nodeEventCategory switch
            {
                Enums.NodeEventCategory.Security => [NodeNotificationChannel.Bell, NodeNotificationChannel.Tray, NodeNotificationChannel.Email],
                Enums.NodeEventCategory.Decisions => [NodeNotificationChannel.Bell, NodeNotificationChannel.Tray],
                Enums.NodeEventCategory.Operator => [NodeNotificationChannel.Bell],
                _ => [],
            };
        }
    }
}
