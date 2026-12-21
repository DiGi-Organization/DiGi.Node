using System;
using System.Security.Cryptography;
using System.Text;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// The identity of a device code in <c>node.pairing.device_code_hash</c>: the SHA-256 (hexadecimal) of the code text exactly as the tray received it. Only this is ever stored; the code itself exists in the answer and the tray's memory (04 §2.1 rule 1).
        /// </summary>
        /// <param name="deviceCode">The secret device code of a pairing.</param>
        /// <returns>The hash, lowercase hexadecimal, or null when the code is missing.</returns>
        public static string? DeviceCodeHash(string? deviceCode)
        {
            if (string.IsNullOrWhiteSpace(deviceCode))
            {
                return null;
            }

            return System.Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(deviceCode)));
        }
    }
}
