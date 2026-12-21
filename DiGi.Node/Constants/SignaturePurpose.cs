namespace DiGi.Node.Constants
{
    /// <summary>
    /// The first line of each text a machine signs, so a signature made for one route cannot be used on another.
    /// </summary>
    public static class SignaturePurpose
    {
        /// <summary>
        /// Proving the key of a pairing request.
        /// </summary>
        public const string Pairing = "digi-node-pairing";

        /// <summary>
        /// Asking for a session.
        /// </summary>
        public const string Session = "digi-node-session";

        /// <summary>
        /// Rotating the key.
        /// </summary>
        public const string KeyRotation = "digi-node-rotate";

        /// <summary>
        /// Replacing the consent given at the machine.
        /// </summary>
        public const string Consent = "digi-node-consent";

        /// <summary>
        /// Removing the machine.
        /// </summary>
        public const string Removal = "digi-node-remove";
    }
}
