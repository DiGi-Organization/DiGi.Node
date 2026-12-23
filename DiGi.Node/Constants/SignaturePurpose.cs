namespace DiGi.Node.Constants
{
    /// <summary>
    /// The first line of each text a machine or a release key signs, so a signature made for one purpose cannot be used for another.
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

        /// <summary>
        /// The index of a release, signed with a release key.
        /// </summary>
        public const string Release = "digi-node-release";

        /// <summary>
        /// The list of server keys, signed with a release key.
        /// </summary>
        public const string KeyList = "digi-node-keys";

        /// <summary>
        /// The definition of a system workflow, signed with a release key.
        /// </summary>
        public const string Workflow = "digi-node-workflow";
    }
}
