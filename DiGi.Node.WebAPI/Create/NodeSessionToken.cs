using System.Security.Cryptography;

namespace DiGi.Node.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the token of a new session of a machine: <see cref="DiGi.Node.Constants.TokenPrefix.Session"/> followed by 32 cryptographically random bytes as unpadded Base64url, the format of a personal access token (04 §2.5).
        /// <para>The token is held in the tray's memory only and never stored; only <see cref="Query.SessionTokenHash"/> of it is.</para>
        /// </summary>
        /// <returns>The session token.</returns>
        public static string NodeSessionToken()
        {
            byte[] bytes = RandomNumberGenerator.GetBytes(32);

            string base64Url = System.Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

            return DiGi.Node.Constants.TokenPrefix.Session + base64Url;
        }
    }
}
