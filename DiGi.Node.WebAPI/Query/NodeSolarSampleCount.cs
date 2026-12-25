using System;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets how many buildings of a machine the server solves again: 2 % of them, at least 5, and all of them when there are fewer (07 §6, D38).
        /// </summary>
        /// <param name="buildingCount">The number of buildings of the machine in the batch.</param>
        /// <returns>The size of the sample.</returns>
        public static int NodeSolarSampleCount(int buildingCount)
        {
            return Math.Max(0, Math.Min(buildingCount, Math.Max(5, (int)Math.Ceiling(buildingCount / 50.0))));
        }
    }
}
