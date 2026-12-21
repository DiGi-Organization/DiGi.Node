using DiGi.Node.Classes;
using System;
using System.Security.Cryptography;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Checks a signature of a machine: ECDSA P-256 with SHA-256 in IEEE P1363 encoding (64 bytes).
        /// </summary>
        /// <param name="publicKey">The public key of the machine, Base64 SubjectPublicKeyInfo.</param>
        /// <param name="bytes">The signed text, see for example <see cref="SessionSignatureBytes"/>.</param>
        /// <param name="signature">The signature, Base64.</param>
        /// <returns>True when the signature is valid; false for any missing or unreadable part.</returns>
        public static bool IsNodeSignatureValid(string? publicKey, byte[]? bytes, string? signature)
        {
            // The key check of the packages takes a key id; a machine has one key at a time, so any id matching on both sides serves.
            const string keyId = "node";

            return new PackageKey(keyId, publicKey).IsSignatureValid(bytes, new PackageSignature(Enums.NodeSignatureAlgorithm.EcdsaP256Sha256, keyId, signature));
        }
    }
}
