using System.Collections.Generic;

namespace DiGi.Node.Runtime.Testing.Classes
{
    /// <summary>
    /// One building in the <c>map</c> output of a step. Its key is <c>(CountyId, Reference)</c>, because a reference is unique only within a county part.
    /// </summary>
    public class NodeStepTestMapRow
    {
        private readonly List<double> values;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepTestMapRow"/> class.
        /// </summary>
        /// <param name="countyId">The id of the county part.</param>
        /// <param name="reference">The reference of the building.</param>
        /// <param name="values">The values, in the order of the columns.</param>
        public NodeStepTestMapRow(int countyId, string reference, params IEnumerable<double> values)
        {
            CountyId = countyId;
            Reference = reference;
            this.values = [.. values];
        }

        /// <summary>
        /// Gets the id of the county part.
        /// </summary>
        public int CountyId { get; }

        /// <summary>
        /// Gets the reference of the building.
        /// </summary>
        public string Reference { get; }

        /// <summary>
        /// Gets the values, in the order of the columns.
        /// </summary>
        public IReadOnlyList<double> Values => values.AsReadOnly();
    }
}
