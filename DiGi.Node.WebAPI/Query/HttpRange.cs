using System;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Reads one byte range from a <c>Range</c> header, as an interrupted package download sends it (16 §8.4). Only the form <c>bytes=start-end</c> of one range is answered; anything else is refused, and a missing header is the whole file.
        /// </summary>
        /// <param name="rangeHeader">The value of the <c>Range</c> header, or null.</param>
        /// <param name="length">The length of the file.</param>
        /// <returns>The offset and length of the part, (0, length) without a header, or null when the range cannot be satisfied.</returns>
        public static (long Offset, long Length)? HttpRange(string? rangeHeader, long length)
        {
            if (string.IsNullOrWhiteSpace(rangeHeader))
            {
                return (0, length);
            }

            const string prefix = "bytes=";
            if (!rangeHeader.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            string value = rangeHeader[prefix.Length..].Trim();
            if (value.Contains(',', StringComparison.Ordinal))
            {
                return null;
            }

            string[] parts = value.Split('-');
            if (parts.Length != 2)
            {
                return null;
            }

            long start;
            long end;
            if (parts[0].Length == 0)
            {
                // A suffix range: the last N bytes.
                if (!long.TryParse(parts[1], out long suffix) || suffix <= 0)
                {
                    return null;
                }

                start = Math.Max(0, length - suffix);
                end = length - 1;
            }
            else
            {
                if (!long.TryParse(parts[0], out start) || start < 0)
                {
                    return null;
                }

                end = parts[1].Length == 0 ? length - 1 : (long.TryParse(parts[1], out long end_Value) ? end_Value : -1);
                if (end < 0)
                {
                    return null;
                }
            }

            if (start >= length || end < start)
            {
                return null;
            }

            return (start, Math.Min(end, length - 1) - start + 1);
        }
    }
}
