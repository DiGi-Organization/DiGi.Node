using DiGi.Node.Classes;
using System;
using System.Linq;
using System.Security.Cryptography;

namespace DiGi.Node
{
    public static partial class Convert
    {
        /// <summary>
        /// Converts a public key to the parameters of an ECDSA P-256 key. Only the 91-byte SubjectPublicKeyInfo of an uncompressed P-256 point is accepted; whether the point lies on the curve is checked when the key is used.
        /// </summary>
        /// <param name="packageKey">The public key.</param>
        /// <returns>The parameters, or null when the text is not such a key.</returns>
        public static ECParameters? ToSystem_ECParameters(this PackageKey? packageKey)
        {
            if (string.IsNullOrWhiteSpace(packageKey?.PublicKey))
            {
                return null;
            }

            byte[] bytes;
            try
            {
                bytes = System.Convert.FromBase64String(packageKey!.PublicKey);
            }
            catch (FormatException)
            {
                return null;
            }

            // The fixed ASN.1 head of every P-256 SubjectPublicKeyInfo, up to and including the mark of an uncompressed point.
            byte[] prefix = System.Convert.FromBase64String("MFkwEwYHKoZIzj0CAQYIKoZIzj0DAQcDQgAE");
            if (bytes.Length != prefix.Length + 64 || !bytes.Take(prefix.Length).SequenceEqual(prefix))
            {
                return null;
            }

            return new ECParameters
            {
                Curve = ECCurve.NamedCurves.nistP256,
                Q = new ECPoint { X = [.. bytes.Skip(prefix.Length).Take(32)], Y = [.. bytes.Skip(prefix.Length + 32)] },
            };
        }
    }
}
