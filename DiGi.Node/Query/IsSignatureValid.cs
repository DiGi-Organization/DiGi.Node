using DiGi.Node.Classes;
using System;
using System.Security.Cryptography;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether a signature over some bytes was made with a key. The signature must be ECDSA P-256 with SHA-256 in IEEE P1363 encoding (64 bytes) and name the key.
        /// </summary>
        /// <param name="packageKey">The public key.</param>
        /// <param name="bytes">The signed bytes.</param>
        /// <param name="packageSignature">The signature.</param>
        /// <returns>True when the signature is valid; false otherwise, also for a missing value or an unusable key.</returns>
        public static bool IsSignatureValid(this PackageKey? packageKey, byte[]? bytes, PackageSignature? packageSignature)
        {
            if (bytes is null || packageSignature is null || packageSignature.Algorithm != Enums.NodeSignatureAlgorithm.EcdsaP256Sha256)
            {
                return false;
            }

            if (string.IsNullOrWhiteSpace(packageSignature.Value) || string.IsNullOrWhiteSpace(packageSignature.KeyId) || !string.Equals(packageSignature.KeyId, packageKey?.KeyId, StringComparison.Ordinal))
            {
                return false;
            }

            if (packageKey.ToSystem_ECParameters() is not ECParameters eCParameters)
            {
                return false;
            }

            try
            {
                byte[] signature = System.Convert.FromBase64String(packageSignature.Value);
                if (signature.Length != 64)
                {
                    return false;
                }

                using ECDsa eCDsa = ECDsa.Create(eCParameters);
                return eCDsa.VerifyData(bytes, signature, HashAlgorithmName.SHA256);
            }
            catch (Exception exception) when (exception is FormatException or CryptographicException or PlatformNotSupportedException)
            {
                // A point outside the curve throws PlatformNotSupportedException on .NET, not CryptographicException.
                return false;
            }
        }
    }
}
