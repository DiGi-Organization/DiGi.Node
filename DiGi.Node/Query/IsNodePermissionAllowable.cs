using DiGi.Node.Enums;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Says whether an action can be allowed without asking. Changing shared data and running a script DiGi has not signed never can (19 §2).
        /// </summary>
        /// <param name="nodePermissionAction">The action.</param>
        /// <returns>False for those two and for no action.</returns>
        public static bool IsNodePermissionAllowable(this NodePermissionAction nodePermissionAction)
        {
            return nodePermissionAction != NodePermissionAction.Undefined
                && nodePermissionAction != NodePermissionAction.ChangeSharedData
                && nodePermissionAction != NodePermissionAction.RunUnsignedScript;
        }
    }
}
