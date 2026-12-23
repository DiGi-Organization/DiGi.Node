namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the number of jobs a mapped step needs: one for each full or partial batch of elements. The caller compares it with <c>workflows.maxJobsPerStep</c> (D87).
        /// </summary>
        /// <param name="elementCount">The number of elements.</param>
        /// <param name="batchSize">The number of elements one job takes, or null for one.</param>
        /// <returns>The number of jobs, or null when a number is out of range.</returns>
        public static int? NodeJobCount(int elementCount, int? batchSize)
        {
            int size = batchSize ?? 1;
            if (elementCount < 0 || size < 1)
            {
                return null;
            }

            return elementCount == 0 ? 0 : ((elementCount - 1) / size) + 1;
        }
    }
}
