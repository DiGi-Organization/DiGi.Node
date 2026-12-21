using DiGi.Node.Classes;
using DiGi.Node.Enums;
using System.Collections.Generic;

namespace DiGi.Node
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the preferences that count while an account stored none: the defaults of the table in 17 §6, one per category.
        /// <para>The e-mail column is stored already (D40), so turning e-mail on needs no action of the user; "only for jobs longer than 30 minutes" is a rule of the sender, and the channel is on for jobs. Every call returns a fresh list.</para>
        /// </summary>
        /// <returns>The preferences, in the order of the categories.</returns>
        public static List<NodeNotificationPreference> NodeNotificationPreferences()
        {
            return
            [
                new NodeNotificationPreference(NodeEventCategory.Security, [NodeNotificationChannel.Bell, NodeNotificationChannel.Tray, NodeNotificationChannel.Email]),
                new NodeNotificationPreference(NodeEventCategory.Decisions, [NodeNotificationChannel.Bell, NodeNotificationChannel.Tray, NodeNotificationChannel.Email]),
                new NodeNotificationPreference(NodeEventCategory.Jobs, [NodeNotificationChannel.Bell, NodeNotificationChannel.Tray, NodeNotificationChannel.Email]),
                new NodeNotificationPreference(NodeEventCategory.Interruptions, [NodeNotificationChannel.Bell, NodeNotificationChannel.Tray]),
                new NodeNotificationPreference(NodeEventCategory.Machines, [NodeNotificationChannel.Bell, NodeNotificationChannel.Tray]),
                new NodeNotificationPreference(NodeEventCategory.Sharing, [NodeNotificationChannel.Bell, NodeNotificationChannel.Tray, NodeNotificationChannel.Email]),
                new NodeNotificationPreference(NodeEventCategory.Info, []),
                new NodeNotificationPreference(NodeEventCategory.Operator, [NodeNotificationChannel.Bell, NodeNotificationChannel.Email]),
            ];
        }
    }
}
