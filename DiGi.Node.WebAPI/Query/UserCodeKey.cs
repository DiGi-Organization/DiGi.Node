namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// The key a typed user code is looked up and counted by: the characters of <see cref="DiGi.Node.Constants.Default.UserCodeAlphabet"/> it holds, uppercased, so the hyphen and any spacing or case of the typing do not matter.
        /// </summary>
        /// <param name="userCode">The code as the caller typed it, or null.</param>
        /// <returns>The lookup key, or null when the code does not hold exactly <see cref="DiGi.Node.Constants.Default.UserCodeLength"/> characters of the alphabet.</returns>
        public static string? UserCodeKey(string? userCode)
        {
            if (string.IsNullOrWhiteSpace(userCode))
            {
                return null;
            }

            System.Text.StringBuilder stringBuilder = new(DiGi.Node.Constants.Default.UserCodeLength);
            foreach (char character in userCode)
            {
                if (DiGi.Node.Constants.Default.UserCodeAlphabet.Contains(char.ToUpperInvariant(character)))
                {
                    stringBuilder.Append(char.ToUpperInvariant(character));
                    if (stringBuilder.Length > DiGi.Node.Constants.Default.UserCodeLength)
                    {
                        return null;
                    }
                }
            }

            return stringBuilder.Length == DiGi.Node.Constants.Default.UserCodeLength ? stringBuilder.ToString() : null;
        }
    }
}
