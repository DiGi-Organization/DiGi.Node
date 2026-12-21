using System;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the serial of an event (04 §3): the microseconds since 1970-01-01 of the time it was written. The same number the heartbeat answers as <c>eventSerial</c> and the event routes take as <c>after</c>, so it only grows as events are written.
        /// </summary>
        /// <param name="createdAt">The time the event was written, or null.</param>
        /// <returns>The serial, or null when the time is unknown.</returns>
        public static long? NodeEventSerial(this DateTimeOffset? createdAt)
        {
            if (createdAt is null)
            {
                return null;
            }

            return (createdAt.Value.UtcTicks - new DateTimeOffset(1970, 1, 1, 0, 0, 0, TimeSpan.Zero).UtcTicks) / 10;
        }
    }
}
