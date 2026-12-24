using System.Collections.Generic;

namespace DiGi.Node.Runtime.Testing.Classes
{
    /// <summary>
    /// The content of the <c>map</c> output of a step. <see cref="Create.NodeStepTestMap(IEnumerable{string}?, IEnumerable{NodeStepTestMapRow}?)"/> makes one that keeps the rules.
    /// </summary>
    public class NodeStepTestMap
    {
        private readonly List<string> columns;
        private readonly List<NodeStepTestMapRow> nodeStepTestMapRows;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepTestMap"/> class.
        /// </summary>
        /// <param name="columns">The names of the value columns.</param>
        /// <param name="nodeStepTestMapRows">The rows.</param>
        public NodeStepTestMap(IEnumerable<string> columns, IEnumerable<NodeStepTestMapRow> nodeStepTestMapRows)
        {
            this.columns = [.. columns];
            this.nodeStepTestMapRows = [.. nodeStepTestMapRows];
        }

        /// <summary>
        /// Gets the names of the value columns.
        /// </summary>
        public IReadOnlyList<string> Columns => columns.AsReadOnly();

        /// <summary>
        /// Gets the rows.
        /// </summary>
        public IReadOnlyList<NodeStepTestMapRow> Rows => nodeStepTestMapRows.AsReadOnly();
    }
}
