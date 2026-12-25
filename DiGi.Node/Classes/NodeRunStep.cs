using System.Collections.Generic;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One step that machines run, as the estimate reads it: its amount of work, the caller's measures of its package and the machines that may run it.
    /// </summary>
    public class NodeRunStep
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeRunStep"/> class.
        /// </summary>
        /// <param name="jobCount">The jobs the step makes, or null when they cannot be counted.</param>
        /// <param name="elementCount">The elements of the step, or null when they cannot be counted.</param>
        /// <param name="unitCount">The work in the step's own unit, or null when it is not counted.</param>
        /// <param name="measures">The caller's finished jobs of the same package and version, the newest first.</param>
        /// <param name="machines">The free machines that may run the step.</param>
        public NodeRunStep(int? jobCount, int? elementCount, long? unitCount, IReadOnlyList<NodeRunMeasure>? measures, IReadOnlyList<NodeRunMachine>? machines)
        {
            JobCount = jobCount;
            ElementCount = elementCount;
            UnitCount = unitCount;
            Measures = measures ?? [];
            Machines = machines ?? [];
        }

        /// <summary>
        /// Gets the jobs the step makes, or null when they cannot be counted.
        /// </summary>
        public int? JobCount { get; }

        /// <summary>
        /// Gets the elements of the step, or null when they cannot be counted.
        /// </summary>
        public int? ElementCount { get; }

        /// <summary>
        /// Gets the work in the step's own unit, or null when it is not counted.
        /// </summary>
        public long? UnitCount { get; }

        /// <summary>
        /// Gets the caller's finished jobs of the same package and version.
        /// </summary>
        public IReadOnlyList<NodeRunMeasure> Measures { get; }

        /// <summary>
        /// Gets the free machines that may run the step.
        /// </summary>
        public IReadOnlyList<NodeRunMachine> Machines { get; }
    }
}
