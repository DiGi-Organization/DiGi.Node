using DiGi.Node.Constants;
using System;
using System.Text;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// The text a machine signs to prove the key of its pairing request: the purpose and the device code, one per line.
        /// </summary>
        /// <param name="deviceCode">The device code of the pairing.</param>
        /// <returns>The UTF-8 bytes of the text, or null when a part is missing or holds a line break.</returns>
        public static byte[]? PairingSignatureBytes(string? deviceCode)
        {
            if (string.IsNullOrWhiteSpace(deviceCode) || deviceCode!.IndexOfAny(['\r', '\n']) >= 0)
            {
                return null;
            }

            return Encoding.UTF8.GetBytes(string.Join("\n", SignaturePurpose.Pairing, deviceCode));
        }
    }
}
