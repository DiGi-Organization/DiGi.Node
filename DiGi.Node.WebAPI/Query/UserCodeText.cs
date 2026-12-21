namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// The user code as it is shown and typed: two groups of four separated by a hyphen (04 §2.1 rule 1).
        /// </summary>
        /// <param name="userCode">The user code without its display hyphen, or null.</param>
        /// <returns>The code for display, or null when it does not hold exactly eight characters.</returns>
        public static string? UserCodeText(string? userCode)
        {
            if (userCode is null || userCode.Length != DiGi.Node.Constants.Default.UserCodeLength)
            {
                return null;
            }

            return userCode[..4] + "-" + userCode[4..];
        }
    }
}
