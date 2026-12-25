namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// How much a source step would give a mapped step.
    /// </summary>
    public class NodeSourceCount
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSourceCount"/> class.
        /// </summary>
        /// <param name="elementCount">The elements of the output.</param>
        /// <param name="unitCount">The work of all of them in the unit of the step, for example buildings.</param>
        public NodeSourceCount(int elementCount, long unitCount)
        {
            ElementCount = elementCount;
            UnitCount = unitCount;
        }

        /// <summary>
        /// Gets the elements of the output.
        /// </summary>
        public int ElementCount { get; }

        /// <summary>
        /// Gets the work of all of them in the unit of the step.
        /// </summary>
        public long UnitCount { get; }
    }
}
