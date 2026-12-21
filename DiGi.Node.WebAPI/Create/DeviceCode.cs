using System;
using System.Security.Cryptography;

namespace DiGi.Node.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the secret device code of a pairing: 32 cryptographically random bytes as unpadded Base64url (04 §2.1 rule 1).
        /// <para>The code is shown to the tray once and never stored; only <see cref="Query.DeviceCodeHash"/> of it is.</para>
        /// </summary>
        /// <returns>The device code.</returns>
        public static string DeviceCode()
        {
            byte[] bytes = RandomNumberGenerator.GetBytes(32);

            return System.Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');
        }
    }
}
