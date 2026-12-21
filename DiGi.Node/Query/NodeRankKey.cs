namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Builds the sort key of one machine for one script; machines are ordered ascending by this key, so the smaller key is the better machine.
        /// <para>The key ranks in this order: a machine without a rank (no fit or undefined fit) comes last, then the default machine, then the fit of the script, then the availability, then the ownership, then the queue length and finally the speed.</para>
        /// </summary>
        /// <param name="nodeFit">The fit of the machine for the script; a machine that does not fit or has no fit gets no rank and comes last.</param>
        /// <param name="nodeStatus">The status of the machine; only an available machine can be the default one.</param>
        /// <param name="isDefault">The answer whether the machine is the default machine of the script.</param>
        /// <param name="isOwn">The answer whether the machine belongs to the current user; a foreign machine sorts later.</param>
        /// <param name="queuedJobs">The number of jobs queued on the machine; fewer jobs sort first.</param>
        /// <param name="speed">The speed score of the machine, or null when it has no score yet; a faster machine sorts first and a machine without a score sorts last among equals.</param>
        /// <returns>The sort key (NoRank, Default, Fit, Availability, Shared, Queued, Speed), ordered ascending.</returns>
        public static (int NoRank, int Default, int Fit, int Availability, int Shared, int Queued, long Speed) NodeRankKey(Enums.NodeFit nodeFit, Enums.NodeStatus nodeStatus, bool isDefault, bool isOwn, int queuedJobs, int? speed)
        {
            int noRank = nodeFit == Enums.NodeFit.DoesNotFit || nodeFit == Enums.NodeFit.Undefined ? 1 : 0;

            int defaultRank = isDefault && nodeStatus == Enums.NodeStatus.Available && noRank == 0 ? 0 : 1;

            int fit;
            switch (nodeFit)
            {
                case Enums.NodeFit.Fits:
                    fit = 0;
                    break;

                case Enums.NodeFit.BelowRecommended:
                    fit = 1;
                    break;

                default:
                    fit = 2;
                    break;
            }

            int availability;
            switch (nodeStatus)
            {
                case Enums.NodeStatus.Available:
                    availability = 0;
                    break;

                case Enums.NodeStatus.Busy:
                case Enums.NodeStatus.BusyConnectionDelayed:
                    availability = 1;
                    break;

                default:
                    availability = 2;
                    break;
            }

            int shared = isOwn ? 0 : 1;

            long speedRank = speed.HasValue ? -speed.Value : long.MaxValue;

            return (noRank, defaultRank, fit, availability, shared, queuedJobs, speedRank);
        }
    }
}