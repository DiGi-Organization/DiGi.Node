using DiGi.Node.PostgreSQL.Enums;

namespace DiGi.Node.PostgreSQL.Classes
{
    /// <summary>
    /// The answer to the raising of an operator alarm.
    /// </summary>
    public class NodeAlarmRaiseResult
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeAlarmRaiseResult"/> class.
        /// </summary>
        /// <param name="outcome">What became of the request.</param>
        /// <param name="eventCount">The number of events written, one for each account that is told.</param>
        public NodeAlarmRaiseResult(NodeTransitionOutcome outcome, int eventCount = 0)
        {
            Outcome = outcome;
            EventCount = eventCount;
        }

        /// <summary>
        /// Gets the number of events written, one for each account that is told.
        /// </summary>
        public int EventCount { get; }

        /// <summary>
        /// Gets what became of the request: <see cref="NodeTransitionOutcome.Done"/> when the alarm was raised, <see cref="NodeTransitionOutcome.Repeated"/> when an alarm with the key is open already, <see cref="NodeTransitionOutcome.Invalid"/> for a key, a severity or data that is not allowed, and <see cref="NodeTransitionOutcome.Undefined"/> without a connection or tables.
        /// </summary>
        public NodeTransitionOutcome Outcome { get; }
    }
}
