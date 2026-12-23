using System;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets how much room the server has left for artifacts (18 §4.6, D88).
        /// </summary>
        /// <param name="usedBytes">All stored artifacts and unfinished uploads together.</param>
        /// <param name="freeBytes">The free space of the disk of the artifact folder.</param>
        /// <param name="diskBytes">The size of that disk.</param>
        /// <param name="totalGB">The limit for all accounts together, <c>artifacts.totalGB</c>.</param>
        /// <param name="floorGB">The free space that always stays, <c>artifacts.floorGB</c>.</param>
        /// <param name="floorPercent">The same as a share of the disk, <c>artifacts.floorPercent</c>; the larger one counts.</param>
        /// <returns>The state. What lies exactly on a limit is still within it.</returns>
        public static Enums.NodeStorageState NodeStorageState(long usedBytes, long freeBytes, long diskBytes, long totalGB, long floorGB, long floorPercent)
        {
            if (usedBytes < 0 || freeBytes < 0 || diskBytes <= 0)
            {
                return Enums.NodeStorageState.Undefined;
            }

            double floorBytes = Math.Max(floorGB * (double)Constants.Limit.GigabyteBytes, diskBytes * (floorPercent / 100.0));
            if (freeBytes < floorBytes / 2)
            {
                return Enums.NodeStorageState.Full;
            }

            return usedBytes > totalGB * (double)Constants.Limit.GigabyteBytes || freeBytes < floorBytes ? Enums.NodeStorageState.Limited : Enums.NodeStorageState.Available;
        }
    }
}
