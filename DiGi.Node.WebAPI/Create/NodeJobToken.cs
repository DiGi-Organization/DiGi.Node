using System.Security.Cryptography;

namespace DiGi.Node.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the token of one job or one delivery: <see cref="DiGi.Node.Constants.TokenPrefix.Job"/> followed by 32 cryptographically random bytes as unpadded Base64url (04 §4.2, D20).
        /// <para>The token is held by the worker and never stored; only <see cref="Query.JobTokenHash"/> of it is, on the job row.</para>
        /// </summary>
        /// <returns>The job token.</returns>
        public static string NodeJobToken()
        {
            byte[] bytes = RandomNumberGenerator.GetBytes(32);

            string base64Url = System.Convert.ToBase64String(bytes).TrimEnd('=').Replace('+', '-').Replace('/', '_');

            return DiGi.Node.Constants.TokenPrefix.Job + base64Url;
        }
    }
}
