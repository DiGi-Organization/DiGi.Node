using System;
using System.Security.Cryptography;
using System.Text;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// The hash of a machine specification as the server stores and compares it (04 §3): the SHA-256 (uppercase hexadecimal) of its canonical JSON text. The tray computes the same value with this shared code, so its <c>specificationHash</c> can be compared with the stored one.
        /// </summary>
        /// <param name="nodeSpecification">The specification, or null.</param>
        /// <returns>The hash, uppercase hexadecimal, or null without a specification.</returns>
        public static string? SpecificationHash(Classes.NodeSpecification? nodeSpecification)
        {
            if (nodeSpecification is null)
            {
                return null;
            }

            using SHA256 sHA256 = SHA256.Create();

            // Uppercase hexadecimal without separators, the same text System.Convert.ToHexString writes on the newer targets.
            return BitConverter.ToString(sHA256.ComputeHash(Encoding.UTF8.GetBytes(Core.Convert.ToSystem_String(nodeSpecification)!))).Replace("-", string.Empty);
        }
    }
}
