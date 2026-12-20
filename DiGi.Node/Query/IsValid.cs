using DiGi.Node.Classes;
using System;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether a key list still counts. This checks the time only: the caller has already checked the signature of the list and its serial.
        /// </summary>
        /// <param name="packageKeyList">The key list.</param>
        /// <param name="now">The current time.</param>
        /// <returns>True until the end of its validity; false without a list or without an end.</returns>
        public static bool IsValid(this PackageKeyList? packageKeyList, DateTimeOffset now)
        {
            return now <= packageKeyList?.ValidUntil;
        }
    }
}
