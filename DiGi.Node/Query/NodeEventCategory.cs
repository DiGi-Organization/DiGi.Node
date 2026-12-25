using DiGi.Node.Enums;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the category of an event, the group it has in the feed and in the notification preferences (17 §6).
        /// <para>The severity decides first: a Security event is always <see cref="Enums.NodeEventCategory.Security"/>, so it cannot be put in a group that is muted, a Decision is <see cref="Enums.NodeEventCategory.Decisions"/> and an Info event is <see cref="Enums.NodeEventCategory.Info"/>. The alarm of the operator is <see cref="Enums.NodeEventCategory.Operator"/> whatever its severity. For the rest the type decides.</para>
        /// </summary>
        /// <param name="nodeEventType">What happened.</param>
        /// <param name="nodeEventSeverity">How loudly it is told.</param>
        /// <returns>The category, or <see cref="Enums.NodeEventCategory.Undefined"/> for an event of no type or of a type this version does not know.</returns>
        public static Enums.NodeEventCategory NodeEventCategory(NodeEventType nodeEventType, NodeEventSeverity nodeEventSeverity)
        {
            if (nodeEventType == NodeEventType.OperatorAlarm)
            {
                return Enums.NodeEventCategory.Operator;
            }

            switch (nodeEventSeverity)
            {
                case NodeEventSeverity.Security:
                    return Enums.NodeEventCategory.Security;

                case NodeEventSeverity.Decision:
                    return Enums.NodeEventCategory.Decisions;

                case NodeEventSeverity.Info:
                    return nodeEventType == NodeEventType.Undefined ? Enums.NodeEventCategory.Undefined : Enums.NodeEventCategory.Info;
            }

            switch (nodeEventType)
            {
                case NodeEventType.JobCreated:
                case NodeEventType.JobStarted:
                case NodeEventType.JobSucceeded:
                case NodeEventType.JobFailed:
                case NodeEventType.JobCanceled:
                case NodeEventType.JobExpired:
                case NodeEventType.JobFinishedLate:
                case NodeEventType.JobResultUnused:
                case NodeEventType.JobDeletionUpcoming:
                case NodeEventType.JobCannotStart:
                case NodeEventType.JobWaitingLong:
                case NodeEventType.WorkflowStarted:
                case NodeEventType.ApprovalRequested:
                case NodeEventType.CancelRequested:
                case NodeEventType.WorkflowSucceeded:
                case NodeEventType.WorkflowFailed:
                case NodeEventType.WorkflowCanceled:
                case NodeEventType.WorkflowStuck:
                case NodeEventType.ResultsKeptPrivate:
                    return Enums.NodeEventCategory.Jobs;

                case NodeEventType.JobInterrupted:
                case NodeEventType.JobResumed:
                case NodeEventType.JobMoved:
                case NodeEventType.JobHandedBack:
                    return Enums.NodeEventCategory.Interruptions;

                case NodeEventType.NodePaired:
                case NodeEventType.NodeRemoved:
                case NodeEventType.NodeReplaced:
                case NodeEventType.PairingFromNewCountry:
                case NodeEventType.NodeRenamed:
                case NodeEventType.NodeOfflineWithJob:
                case NodeEventType.NodeOffline:
                case NodeEventType.NodeReturned:
                case NodeEventType.NodeUnusedSoon:
                case NodeEventType.NodeUnused:
                case NodeEventType.NodeKeyDowngraded:
                case NodeEventType.NodeSessionFailures:
                case NodeEventType.NodeKeyRenewed:
                case NodeEventType.NodeUpdateAvailable:
                case NodeEventType.NodeUpdateRequired:
                case NodeEventType.NodeUpdated:
                case NodeEventType.NodeSandboxFailed:
                case NodeEventType.NodeSpecificationChanged:
                case NodeEventType.NodeKeyListStale:
                case NodeEventType.PairingLocked:
                case NodeEventType.AccountDisconnected:
                case NodeEventType.NodeDisputeCleared:
                case NodeEventType.NodeResultsDisputed:
                    return Enums.NodeEventCategory.Machines;

                // Limits and retention of the account are told as information; the tray is about the machine.
                case NodeEventType.SettingChanged:
                case NodeEventType.RetentionShortened:
                case NodeEventType.PermissionsLoosened:
                case NodeEventType.AccessTokenCreated:
                    return Enums.NodeEventCategory.Info;

                default:
                    return Enums.NodeEventCategory.Undefined;
            }
        }
    }
}
