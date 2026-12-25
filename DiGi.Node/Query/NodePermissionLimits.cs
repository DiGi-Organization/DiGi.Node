using DiGi.Node.Classes;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gives the limits in force for one AI subject: what the user changed, and the defaults for the rest (19 §4).
        /// </summary>
        /// <param name="nodePermissionSettings">The permissions of the subject.</param>
        /// <returns>The limits, each with a value.</returns>
        public static Classes.NodePermissionLimits NodePermissionLimits(this NodePermissionSettings? nodePermissionSettings)
        {
            Classes.NodePermissionLimits? nodePermissionLimits = nodePermissionSettings?.Limits;

            return new Classes.NodePermissionLimits(
                nodePermissionLimits?.MaxActiveJobs ?? Constants.Limit.AiActiveJobs,
                nodePermissionLimits?.MaxJobsPerHour ?? Constants.Limit.AiJobsPerHour,
                nodePermissionLimits?.MaxRunningWorkflows ?? Constants.Limit.AiRunningWorkflows);
        }
    }
}
