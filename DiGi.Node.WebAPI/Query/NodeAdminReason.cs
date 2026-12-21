namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the reason an operator gives for an action, ready to be logged: trimmed, and neither blank nor longer than <see cref="Constants.Default.ReasonMaximumLength"/> characters.
        /// </summary>
        /// <param name="reason">The reason as sent.</param>
        /// <returns>The trimmed reason, or null when it is missing, blank or too long.</returns>
        public static string? NodeAdminReason(string? reason)
        {
            string? result = reason?.Trim();
            return string.IsNullOrEmpty(result) || result.Length > Constants.Default.ReasonMaximumLength || HasControlCharacters(result) ? null : result;
        }
    }
}
