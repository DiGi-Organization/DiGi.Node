using System;
using System.Text;

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Makes a text a machine sent storable in PostgreSQL: the character NUL is dropped, a surrogate without its pair becomes U+FFFD, and the text is cut to the given length without splitting a surrogate pair.
        /// <para>PostgreSQL refuses NUL in a text and the encoding refuses half a pair, so a text of a script would otherwise fail the whole change it travels with.</para>
        /// </summary>
        /// <param name="text">The text as it was sent, or null.</param>
        /// <param name="maximumLength">The largest number of UTF-16 characters to keep, or null to keep all.</param>
        /// <returns>The text that can be stored, or null when there is none.</returns>
        public static string? PostgreSQLText(this string? text, int? maximumLength = null)
        {
            if (text is null)
            {
                return null;
            }

            int length = maximumLength ?? int.MaxValue;

            StringBuilder stringBuilder = new(Math.Max(0, Math.Min(text.Length, length)));
            for (int i = 0; i < text.Length && stringBuilder.Length < length; i++)
            {
                char @char = text[i];
                if (@char == '\0')
                {
                    continue;
                }

                if (char.IsHighSurrogate(@char) && i + 1 < text.Length && char.IsLowSurrogate(text[i + 1]))
                {
                    if (stringBuilder.Length + 2 > length)
                    {
                        break;
                    }

                    stringBuilder.Append(@char).Append(text[++i]);
                    continue;
                }

                stringBuilder.Append(char.IsSurrogate(@char) ? '\uFFFD' : @char);
            }

            return stringBuilder.ToString();
        }
    }
}
