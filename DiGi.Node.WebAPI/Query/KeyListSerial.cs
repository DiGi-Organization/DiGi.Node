using DiGi.Node.Classes;
using System;
using System.Linq;
using System.Text;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the serial of the published list of server keys, which the heartbeat tells every machine. The signature is not checked here; a tray that fetches the list checks it.
        /// </summary>
        /// <param name="nodeSignedContent">The signed list, or null when none is published.</param>
        /// <returns>The serial, or 0 when there is no list or it cannot be read.</returns>
        public static int KeyListSerial(this NodeSignedContent? nodeSignedContent)
        {
            if (string.IsNullOrWhiteSpace(nodeSignedContent?.Content))
            {
                return 0;
            }

            try
            {
                return Core.Convert.ToDiGi<PackageKeyList>(Encoding.UTF8.GetString(System.Convert.FromBase64String(nodeSignedContent.Content)))?.FirstOrDefault()?.Serial ?? 0;
            }
            catch (Exception)
            {
                // The reader throws a different type for each kind of damage. A damaged list must not stop the heartbeats of every machine.
                return 0;
            }
        }
    }
}
