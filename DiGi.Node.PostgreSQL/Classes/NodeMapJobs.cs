using DiGi.Node.Classes;
using DiGi.Node.Enums;
using System.Collections.Generic;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The finished jobs of a workflow's maps since the last answer, with what holds for the whole workflow.
    /// </summary>
    public class NodeMapJobs
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeMapJobs"/> class.
        /// </summary>
        /// <param name="packageMapValues">The values the steps of the workflow declare.</param>
        /// <param name="nodeMapCheck">What the server has said about them.</param>
        /// <param name="nodeMapJobs">The jobs, in the order of their numbers.</param>
        /// <param name="after">The number to ask with next.</param>
        /// <param name="hasMore">Whether more jobs wait than were asked for.</param>
        public NodeMapJobs(IReadOnlyList<PackageMapValue> packageMapValues, NodeMapCheck nodeMapCheck, IReadOnlyList<NodeMapJob> nodeMapJobs, long after, bool hasMore)
        {
            PackageMapValues = packageMapValues;
            Check = nodeMapCheck;
            Jobs = nodeMapJobs;
            After = after;
            HasMore = hasMore;
        }

        /// <summary>
        /// Gets the values the steps of the workflow declare.
        /// </summary>
        public IReadOnlyList<PackageMapValue> PackageMapValues { get; }

        /// <summary>
        /// Gets what the server has said about the values.
        /// </summary>
        public NodeMapCheck Check { get; }

        /// <summary>
        /// Gets the jobs, in the order of their numbers.
        /// </summary>
        public IReadOnlyList<NodeMapJob> Jobs { get; }

        /// <summary>
        /// Gets the number to ask with next.
        /// </summary>
        public long After { get; }

        /// <summary>
        /// Gets a value indicating whether more jobs wait than were asked for.
        /// </summary>
        public bool HasMore { get; }
    }
}
