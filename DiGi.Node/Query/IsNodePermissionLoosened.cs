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
        /// Says whether new permissions let a subject do anything more than the old ones, which needs a fresh session (19 §6). It
        /// compares the answers of every action for every script and machine a rule of either side names, and for any other.
        /// </summary>
        /// <param name="nodePermissionSettings_Old">The permissions in force; null when they cannot be read.</param>
        /// <param name="nodePermissionSettings_New">The new permissions.</param>
        /// <returns>True for a new allow or ask, a removed stricter rule, or a higher limit.</returns>
        public static bool IsNodePermissionLoosened(this NodePermissionSettings? nodePermissionSettings_Old, NodePermissionSettings? nodePermissionSettings_New)
        {
            if (nodePermissionSettings_New is null)
            {
                return false;
            }

            Classes.NodePermissionLimits nodePermissionLimits_Old = nodePermissionSettings_Old.NodePermissionLimits();
            Classes.NodePermissionLimits nodePermissionLimits_New = nodePermissionSettings_New.NodePermissionLimits();
            if (nodePermissionLimits_New.MaxActiveJobs > nodePermissionLimits_Old.MaxActiveJobs
                || nodePermissionLimits_New.MaxJobsPerHour > nodePermissionLimits_Old.MaxJobsPerHour
                || nodePermissionLimits_New.MaxRunningWorkflows > nodePermissionLimits_Old.MaxRunningWorkflows)
            {
                return true;
            }

            List<NodePermissionRule> nodePermissionRules = [.. nodePermissionSettings_Old?.Rules ?? [], .. nodePermissionSettings_New.Rules ?? []];

            // The empty pair stands for every script and machine no rule names.
            List<(string? Name, PackageTrust Trust)> packages = [(null, PackageTrust.Undefined), .. nodePermissionRules.Where(x => x.PackageName is not null).Select(x => (x.PackageName, x.PackageTrust)).Distinct()];
            List<Guid?> nodeIds = [null, .. nodePermissionRules.Where(x => x.NodeId is not null).Select(x => x.NodeId).Distinct()];

            foreach (NodePermissionAction nodePermissionAction in Enum.GetValues(typeof(NodePermissionAction)).Cast<NodePermissionAction>().Where(x => x != NodePermissionAction.Undefined))
            {
                foreach ((string? name, PackageTrust packageTrust) in packages)
                {
                    foreach (Guid? nodeId in nodeIds)
                    {
                        IEnumerable<Guid>? nodeIds_Temp = nodeId is Guid nodeId_Temp ? [nodeId_Temp] : null;
                        if (nodePermissionSettings_New.NodePermissionResult(nodePermissionAction, name, packageTrust, nodeIds_Temp).Permission
                            > nodePermissionSettings_Old.NodePermissionResult(nodePermissionAction, name, packageTrust, nodeIds_Temp).Permission)
                        {
                            return true;
                        }
                    }
                }
            }

            return false;
        }
    }
}
