using DiGi.Node.Classes;
using DiGi.Node.Enums;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Says why permissions cannot be saved (19 §2 and §4).
        /// </summary>
        /// <param name="nodePermissionSettings">The permissions.</param>
        /// <param name="maxActiveJobs">The limit of the account on active jobs, which a subject cannot pass.</param>
        /// <param name="maxJobsPerHour">The limit of the account on new jobs in an hour.</param>
        /// <param name="maxRunningWorkflows">The limit of the account on running workflows.</param>
        /// <returns>The reason, or null when they can be saved.</returns>
        public static string? NodePermissionSettingsError(this NodePermissionSettings? nodePermissionSettings, long maxActiveJobs, long maxJobsPerHour, long maxRunningWorkflows)
        {
            if (nodePermissionSettings is null)
            {
                return "settings are required.";
            }

            if (nodePermissionSettings.Mode == NodePermissionMode.Undefined || !Enum.IsDefined(typeof(NodePermissionMode), nodePermissionSettings.Mode))
            {
                return "mode is not a mode.";
            }

            List<NodePermissionChoice> nodePermissionChoices = nodePermissionSettings.Choices ?? [];
            if (nodePermissionChoices.Any(x => !IsKnown(x.Action, x.Permission)) || nodePermissionChoices.Select(x => x.Action).Distinct().Count() != nodePermissionChoices.Count)
            {
                return "Each choice names one action once, with an answer.";
            }

            if (nodePermissionChoices.Any(x => x.Action == NodePermissionAction.Read && x.Permission == NodePermission.Ask))
            {
                return "Seeing is allowed or denied.";
            }

            List<NodePermissionRule> nodePermissionRules = nodePermissionSettings.Rules ?? [];
            if (nodePermissionRules.Count > Constants.Limit.AiRules)
            {
                return $"At most {Constants.Limit.AiRules} rules.";
            }

            foreach (NodePermissionRule nodePermissionRule in nodePermissionRules)
            {
                if (!IsKnown(nodePermissionRule.Action, nodePermissionRule.Permission) || nodePermissionRule.Action == NodePermissionAction.Read
                    || (nodePermissionRule.PackageName is null && nodePermissionRule.NodeId is null)
                    || (nodePermissionRule.PackageName is null) != (nodePermissionRule.PackageTrust == PackageTrust.Undefined))
                {
                    return "A rule has an action, an answer, and a script with its trust level, a machine, or both.";
                }
            }

            if (nodePermissionChoices.Any(x => x.Permission == NodePermission.Allow && !x.Action.IsNodePermissionAllowable())
                || nodePermissionRules.Any(x => x.Permission == NodePermission.Allow && !x.Action.IsNodePermissionAllowable()))
            {
                return "Changing shared data and running unsigned scripts cannot be allowed without asking.";
            }

            NodePermissionLimits? nodePermissionLimits = nodePermissionSettings.Limits;
            if (nodePermissionLimits is not null
                && (IsOver(nodePermissionLimits.MaxActiveJobs, maxActiveJobs) || IsOver(nodePermissionLimits.MaxJobsPerHour, maxJobsPerHour) || IsOver(nodePermissionLimits.MaxRunningWorkflows, maxRunningWorkflows)))
            {
                return "A limit is between 1 and the limit of the account.";
            }

            return null;

            static bool IsKnown(NodePermissionAction nodePermissionAction, NodePermission nodePermission)
            {
                return nodePermissionAction != NodePermissionAction.Undefined && Enum.IsDefined(typeof(NodePermissionAction), nodePermissionAction)
                    && nodePermission != NodePermission.Undefined && Enum.IsDefined(typeof(NodePermission), nodePermission);
            }

            static bool IsOver(int? value, long max)
            {
                return value is int value_Temp && (value_Temp < 1 || value_Temp > max);
            }
        }
    }
}
