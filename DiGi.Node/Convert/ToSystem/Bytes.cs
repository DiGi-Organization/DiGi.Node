using DiGi.Node.Classes;
using System.Text;

namespace DiGi.Node
{
    /// <summary>
    /// Provides the conversions of DiGi Node.
    /// </summary>
    public static partial class Convert
    {
        /// <summary>
        /// Converts a manifest to its canonical bytes, which are the file manifest.json and what is signed: canonical JSON as UTF-8 without a byte order mark.
        /// </summary>
        /// <param name="packageManifest">The manifest.</param>
        /// <returns>The bytes, or null when there is no manifest or it has no canonical form.</returns>
        public static byte[]? ToSystem_Bytes(this PackageManifest? packageManifest)
        {
            if (packageManifest is null)
            {
                return null;
            }

            StringBuilder stringBuilder = new();

            return stringBuilder.AppendCanonicalJson(packageManifest.ToJsonObject()) ? new UTF8Encoding(false).GetBytes(stringBuilder.ToString()) : null;
        }
    }
}
