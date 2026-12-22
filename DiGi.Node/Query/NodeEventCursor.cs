using System;
using System.Globalization;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the place of one event in the feed of an account, as the event route takes it in <c>before</c> to list the older ones (04 §6).
        /// <para>It holds the serial and the id, because several events of one transaction share their serial. A caller passes it back as it got it.</para>
        /// </summary>
        /// <param name="serial">The serial of the event (<see cref="NodeEventSerial"/>).</param>
        /// <param name="id">The id of the event.</param>
        /// <returns>The cursor.</returns>
        public static string NodeEventCursor(long serial, Guid id)
        {
            return string.Concat(serial.ToString(CultureInfo.InvariantCulture), ".", id.ToString("N"));
        }
    }
}
