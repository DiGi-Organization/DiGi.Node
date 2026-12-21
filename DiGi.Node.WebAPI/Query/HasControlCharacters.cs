namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Says whether a text that came from outside holds a control character, which no name or message of the node protocol may (04 §2.1 rule 2). Such text is refused on arrival and stripped before it is logged.
        /// </summary>
        /// <param name="text">The text, or null.</param>
        /// <returns>True when the text holds a control character.</returns>
        public static bool HasControlCharacters(string? text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            foreach (char character in text)
            {
                if (char.IsControl(character))
                {
                    return true;
                }
            }

            return false;
        }
    }
}
