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
        /// Says what the mode alone answers for an action, with no rule (19 §2 and §3).
        /// </summary>
        /// <param name="nodePermissionMode">The mode.</param>
        /// <param name="nodePermissionAction">The action.</param>
        /// <param name="nodePermissionChoices">The choices of the mode Custom; not read in another mode.</param>
        /// <returns>The answer; <see cref="NodePermission.Deny"/> for a mode or an action it does not know.</returns>
        public static NodePermission NodePermissionDefault(this NodePermissionMode nodePermissionMode, NodePermissionAction nodePermissionAction, IEnumerable<NodePermissionChoice>? nodePermissionChoices = null)
        {
            if (nodePermissionMode == NodePermissionMode.Undefined || !Enum.IsDefined(typeof(NodePermissionMode), nodePermissionMode)
                || nodePermissionAction == NodePermissionAction.Undefined || !Enum.IsDefined(typeof(NodePermissionAction), nodePermissionAction))
            {
                return NodePermission.Deny;
            }

            if (nodePermissionMode == NodePermissionMode.ReadOnly)
            {
                return nodePermissionAction == NodePermissionAction.Read ? NodePermission.Allow : NodePermission.Deny;
            }

            if (nodePermissionMode == NodePermissionMode.Custom && nodePermissionChoices?.FirstOrDefault(x => x.Action == nodePermissionAction) is NodePermissionChoice nodePermissionChoice)
            {
                if (nodePermissionChoice.Permission == NodePermission.Undefined || !Enum.IsDefined(typeof(NodePermission), nodePermissionChoice.Permission))
                {
                    return NodePermission.Deny;
                }

                return nodePermissionChoice.Permission == NodePermission.Allow && !nodePermissionAction.IsNodePermissionAllowable() ? NodePermission.Ask : nodePermissionChoice.Permission;
            }

            switch (nodePermissionAction)
            {
                case NodePermissionAction.Read:
                case NodePermissionAction.CancelOwnJob:
                    return NodePermission.Allow;

                case NodePermissionAction.RunOnOwnMachines:
                    return nodePermissionMode == NodePermissionMode.AutomaticOwnMachines ? NodePermission.Allow : NodePermission.Ask;

                case NodePermissionAction.RunOnSharedMachines:
                case NodePermissionAction.CancelOtherJob:
                    return NodePermission.Ask;

                default:
                    return NodePermission.Deny;
            }
        }
    }
}
