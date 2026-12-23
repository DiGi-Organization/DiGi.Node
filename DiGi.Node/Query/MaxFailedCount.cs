using DiGi.Node.Classes;
using System;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the number of elements of a mapped step that may fail before the workflow fails (D101). A share is rounded down, but allows at least one element.
        /// </summary>
        /// <param name="nodeWorkflowFailurePolicy">The policy of the step, or null for none.</param>
        /// <param name="elementCount">The number of elements of the step.</param>
        /// <returns>The number; 0 without a policy and for a policy that sets both limits or one out of range.</returns>
        public static int MaxFailedCount(this NodeWorkflowFailurePolicy? nodeWorkflowFailurePolicy, int elementCount)
        {
            if (nodeWorkflowFailurePolicy is null || elementCount <= 0)
            {
                return 0;
            }

            return (nodeWorkflowFailurePolicy.MaxFailed, nodeWorkflowFailurePolicy.MaxFailedPercent) switch
            {
                (int maxFailed, null) when maxFailed >= 0 => Math.Min(maxFailed, elementCount),
                (null, int maxFailedPercent) when maxFailedPercent is >= 1 and <= 100 => Math.Max(1, (int)((long)elementCount * maxFailedPercent / 100)),
                _ => 0,
            };
        }
    }
}
