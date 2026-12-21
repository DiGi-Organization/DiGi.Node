using System.Security.Cryptography;

namespace DiGi.Node.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates a user code for a pairing: <see cref="DiGi.Node.Constants.Default.UserCodeLength"/> characters from <see cref="DiGi.Node.Constants.Default.UserCodeAlphabet"/>, drawn with a cryptographic random generator and shown as two groups of four (04 §2.1 rule 1).
        /// </summary>
        /// <returns>The user code, without the display hyphen.</returns>
        public static string UserCode()
        {
            const string alphabet = DiGi.Node.Constants.Default.UserCodeAlphabet;

            char[] characters = new char[DiGi.Node.Constants.Default.UserCodeLength];
            for (int i = 0; i < characters.Length; i++)
            {
                characters[i] = alphabet[RandomNumberGenerator.GetInt32(alphabet.Length)];
            }

            return new string(characters);
        }
    }
}
