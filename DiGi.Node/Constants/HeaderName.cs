namespace DiGi.Node.Constants
{
    /// <summary>
    /// The names of the headers of the node protocol.
    /// </summary>
    public static class HeaderName
    {
        /// <summary>
        /// The version of the tray application, on every request of a machine.
        /// </summary>
        public const string Version = "X-DiGi-Node-Version";

        /// <summary>
        /// The two-letter country code Cloudflare attaches to a request from its edge, the only country a request is ever given (04 §2.1 rule 2). Information for the owner, never a security control.
        /// </summary>
        public const string IpCountry = "CF-IPCountry";
    }
}
