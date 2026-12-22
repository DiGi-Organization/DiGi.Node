using System;
using System.Globalization;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Reads a cursor that <see cref="NodeEventCursor"/> gave: the time of the event it points at and its id.
        /// </summary>
        /// <param name="cursor">The cursor, or null.</param>
        /// <param name="createdAt">The time the event was written, in UTC.</param>
        /// <param name="id">The id of the event.</param>
        /// <returns>True for a cursor; false for null and for any other text.</returns>
        public static bool TryNodeEventCursor(string? cursor, out DateTimeOffset createdAt, out Guid id)
        {
            createdAt = default;
            id = Guid.Empty;

            string[]? values = cursor?.Split('.');
            if (values is null || values.Length != 2)
            {
                return false;
            }

            // NumberStyles.None takes digits alone, so a serial is never negative.
            DateTimeOffset epoch = new(1970, 1, 1, 0, 0, 0, TimeSpan.Zero);
            if (!long.TryParse(values[0], NumberStyles.None, CultureInfo.InvariantCulture, out long serial) || serial > (DateTimeOffset.MaxValue.UtcTicks - epoch.UtcTicks) / 10)
            {
                return false;
            }

            if (!Guid.TryParseExact(values[1], "N", out Guid id_Temp))
            {
                return false;
            }

            createdAt = epoch.AddTicks(serial * 10);
            id = id_Temp;
            return true;
        }
    }
}
