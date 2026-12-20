using System.ComponentModel;

namespace DiGi.Node.Enums
{
    /// <summary>
    /// The algorithm of a signature. An unknown value is rejected, so a later algorithm is a new value and not a format change. Values are added, never renumbered.
    /// </summary>
    [Description("Node Signature Algorithm")]
    public enum NodeSignatureAlgorithm
    {
        /// <summary>
        /// Not declared; the signature is rejected.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// ECDSA P-256 with SHA-256, 64 bytes in IEEE P1363 encoding.
        /// </summary>
        [Description("EcdsaP256Sha256")] EcdsaP256Sha256 = 1,
    }
}
