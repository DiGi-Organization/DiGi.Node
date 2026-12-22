using DiGi.Core.Interfaces;
using DiGi.Node.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Tries to read a document signed with a release key. Nothing of the document is read before its signature is valid. A field this version does not know is ignored, so an older tray can still read the index of the release that updates it.
        /// </summary>
        /// <typeparam name="T">The type of the document.</typeparam>
        /// <param name="nodeSignedContent">The document with its signature.</param>
        /// <param name="purpose">The purpose the signature must be made for, one of <see cref="Constants.SignaturePurpose"/>.</param>
        /// <param name="packageKeys">The release keys compiled into the application.</param>
        /// <param name="result">The document, or null when it is refused.</param>
        /// <returns>True when a trusted release key signed the document for this purpose and it can be read; otherwise, false.</returns>
        public static bool TryGetSignedContent<T>(this NodeSignedContent? nodeSignedContent, string? purpose, IEnumerable<PackageKey>? packageKeys, out T? result) where T : class, ISerializableObject
        {
            result = null;

            if (packageKeys is null || string.IsNullOrWhiteSpace(nodeSignedContent?.Content))
            {
                return false;
            }

            byte[] bytes;
            try
            {
                bytes = System.Convert.FromBase64String(nodeSignedContent!.Content);
            }
            catch (FormatException)
            {
                return false;
            }

            byte[]? bytes_Signed = PurposeSignatureBytes(purpose, bytes);
            PackageSignature? packageSignature = nodeSignedContent.Signature;
            if (bytes_Signed is null || !packageKeys.Any(x => x.IsSignatureValid(bytes_Signed, packageSignature)))
            {
                return false;
            }

            try
            {
                result = Core.Convert.ToDiGi<T>(Encoding.UTF8.GetString(bytes))?.FirstOrDefault();
            }
            catch (Exception)
            {
                // The reader throws a different type for each kind of damage, some wrapped by reflection. Whatever it is, the document cannot be read.
                result = null;
            }

            return result is not null;
        }
    }
}
