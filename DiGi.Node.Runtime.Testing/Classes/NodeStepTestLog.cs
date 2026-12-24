using DiGi.Node.Runtime.Enums;
using System.Collections.Generic;

namespace DiGi.Node.Runtime.Testing.Classes
{
    /// <summary>
    /// One line a step wrote to its log.
    /// </summary>
    public class NodeStepTestLog
    {
        private readonly List<object?> values;

        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepTestLog"/> class.
        /// </summary>
        /// <param name="nodeLogLevel">The level of the line.</param>
        /// <param name="template">The message template.</param>
        /// <param name="values">The values of the placeholders, in order.</param>
        public NodeStepTestLog(NodeLogLevel nodeLogLevel, string? template, IEnumerable<object?>? values)
        {
            NodeLogLevel = nodeLogLevel;
            Template = template;
            this.values = values is null ? [] : [.. values];
        }

        /// <summary>
        /// Gets the level of the line.
        /// </summary>
        public NodeLogLevel NodeLogLevel { get; }

        /// <summary>
        /// Gets the message template.
        /// </summary>
        public string? Template { get; }

        /// <summary>
        /// Gets the values of the placeholders, in order.
        /// </summary>
        public IReadOnlyList<object?> Values => values.AsReadOnly();
    }
}
