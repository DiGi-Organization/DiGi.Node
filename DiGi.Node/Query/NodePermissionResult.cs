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
        /// Answers whether an AI subject may do something: the one function of the page, the Assistant and the tokens (19 §4).
        /// Deny comes before ask and ask before allow: of the matching rules the strictest wins, and only when none matches does
        /// the mode decide. With several machines the strictest answer among them wins, so a request for "any machine" is allowed
        /// only when every machine it could go to is. A script DiGi has not signed also needs the answer of
        /// <see cref="NodePermissionAction.RunUnsignedScript"/>.
        /// </summary>
        /// <param name="nodePermissionSettings">The permissions of the subject; null when they cannot be read, which denies.</param>
        /// <param name="nodePermissionAction">The action.</param>
        /// <param name="packageName">The name of the script, or null when the action is about none.</param>
        /// <param name="packageTrust">The trust level of the script.</param>
        /// <param name="nodeIds">The machines the request could go to; null or none when no machine is involved.</param>
        /// <returns>The answer, with the rule that gave it.</returns>
        public static Classes.NodePermissionResult NodePermissionResult(this NodePermissionSettings? nodePermissionSettings, NodePermissionAction nodePermissionAction, string? packageName = null, PackageTrust packageTrust = PackageTrust.Undefined, IEnumerable<Guid>? nodeIds = null)
        {
            if (nodePermissionSettings is null)
            {
                return new Classes.NodePermissionResult(NodePermission.Deny, null);
            }

            List<NodePermissionRule>? nodePermissionRules = nodePermissionSettings.Rules;
            List<NodePermissionChoice>? nodePermissionChoices = nodePermissionSettings.Choices;
            NodePermissionMode nodePermissionMode = nodePermissionSettings.Mode;

            List<Guid?> nodeIds_Possible = nodeIds?.Select(x => (Guid?)x).ToList() ?? [];
            if (nodeIds_Possible.Count == 0)
            {
                nodeIds_Possible.Add(null);
            }

            List<NodePermissionAction> nodePermissionActions = [nodePermissionAction];
            if (packageName is not null && packageTrust != PackageTrust.System && (nodePermissionAction == NodePermissionAction.RunOnOwnMachines || nodePermissionAction == NodePermissionAction.RunOnSharedMachines))
            {
                nodePermissionActions.Add(NodePermissionAction.RunUnsignedScript);
            }

            NodePermission result = NodePermission.Allow;
            NodePermissionRule? nodePermissionRule_Result = null;
            foreach (NodePermissionAction nodePermissionAction_Temp in nodePermissionActions)
            {
                foreach (Guid? nodeId in nodeIds_Possible)
                {
                    NodePermission nodePermission = NodePermission.Deny;
                    NodePermissionRule? nodePermissionRule = null;

                    // A read only subject runs nothing, whatever the rules say.
                    List<NodePermissionRule> nodePermissionRules_Matching = nodePermissionMode == NodePermissionMode.ReadOnly || nodePermissionMode == NodePermissionMode.Undefined || !Enum.IsDefined(typeof(NodePermissionMode), nodePermissionMode)
                        ? []
                        : nodePermissionRules?.Where(x => x.Action == nodePermissionAction_Temp
                            && (x.PackageName is null || (string.Equals(x.PackageName, packageName, StringComparison.Ordinal) && x.PackageTrust == packageTrust))
                            && (x.NodeId is null || x.NodeId == nodeId)).ToList() ?? [];

                    if (nodePermissionRules_Matching.Count == 0)
                    {
                        nodePermission = nodePermissionMode.NodePermissionDefault(nodePermissionAction_Temp, nodePermissionChoices);
                    }
                    else
                    {
                        // An unknown answer counts as deny, so it sorts first.
                        nodePermissionRule = nodePermissionRules_Matching.OrderBy(x => Rank(x.Permission)).First();
                        nodePermission = Rank(nodePermissionRule.Permission) == 0 ? NodePermission.Deny : nodePermissionRule.Permission;
                        if (nodePermission == NodePermission.Allow && !nodePermissionAction_Temp.IsNodePermissionAllowable())
                        {
                            nodePermission = NodePermission.Ask;
                        }
                    }

                    if (nodePermission < result || (nodePermission == result && nodePermissionRule_Result is null))
                    {
                        result = nodePermission;
                        nodePermissionRule_Result = nodePermissionRule;
                    }
                }
            }

            return new Classes.NodePermissionResult(result, nodePermissionRule_Result);

            static int Rank(NodePermission nodePermission)
            {
                return nodePermission == NodePermission.Deny || nodePermission == NodePermission.Ask || nodePermission == NodePermission.Allow ? (int)nodePermission : 0;
            }
        }
    }
}
