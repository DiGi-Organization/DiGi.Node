using System;
using System.Collections.Generic;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The files of the artifacts as the database part of a workflow needs them: it never opens one itself.
    /// </summary>
    public class NodeWorkflowFiles
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeWorkflowFiles"/> class.
        /// </summary>
        /// <param name="func_Exists">Tells whether the file of an artifact is there.</param>
        /// <param name="func_Place">Puts the file of an element at its place, given whether the element has a row already. It answers false when the file was there.</param>
        public NodeWorkflowFiles(Func<string, bool> func_Exists, Func<NodeWorkflowElement, bool, bool> func_Place)
        {
            Exists = func_Exists;
            Place = func_Place;
        }

        /// <summary>
        /// Gets the function that tells whether the file of an artifact is there.
        /// </summary>
        public Func<string, bool> Exists { get; }

        /// <summary>
        /// Gets the function that puts the file of an element at its place.
        /// </summary>
        public Func<NodeWorkflowElement, bool, bool> Place { get; }

        /// <summary>
        /// Gets the collections taken apart so far: the elements by the id of the collection, or null for one whose file is gone.
        /// </summary>
        public Dictionary<string, List<NodeWorkflowElement>?> Elements { get; } = new(StringComparer.Ordinal);
    }
}
