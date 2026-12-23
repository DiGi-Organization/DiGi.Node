using DiGi.Node.Classes;
using System;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets how many jobs a step makes for a number of elements: one for each batch.
        /// </summary>
        /// <param name="nodeWorkflowStep">The step.</param>
        /// <param name="elementCount">The number of elements.</param>
        /// <returns>The number of jobs.</returns>
        public static long NodeWorkflowJobCount(this NodeWorkflowStep? nodeWorkflowStep, long elementCount)
        {
            long batchSize = Math.Max(1, nodeWorkflowStep?.Map?.BatchSize ?? 1);

            return (elementCount + batchSize - 1) / batchSize;
        }
    }
}
