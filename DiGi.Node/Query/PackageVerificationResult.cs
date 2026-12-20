using DiGi.Node.Classes;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the answer whether a package may be loaded. The checks run in this order: the signature, the manifest, the files, the runtime API, the capabilities. A missing value is a refusal, never a skipped check.
        /// <para>The key decides the trust level: a release key signs system packages only, and a server key user packages only. Nothing of the manifest is read before its signature is valid.</para>
        /// <para>The manifest must be its own canonical form, so a field this version does not know is refused and not ignored.</para>
        /// </summary>
        /// <param name="bytes">The bytes of manifest.json as received.</param>
        /// <param name="packageSignature">The signature of these bytes.</param>
        /// <param name="stream">The package as a readable and seekable stream, which is left open. The caller extracts from this same stream, so the files cannot change after the check.</param>
        /// <param name="packageKeys">The release keys compiled into the application.</param>
        /// <param name="packageKeyList">The list of server keys, whose own signature and serial the caller has checked.</param>
        /// <param name="runtimeApi">The highest runtime API version the worker supports.</param>
        /// <param name="now">The current time.</param>
        /// <returns>The result; <see cref="Classes.PackageVerificationResult.Verified"/> is true only when every check passed.</returns>
        public static Classes.PackageVerificationResult PackageVerificationResult(byte[]? bytes, PackageSignature? packageSignature, Stream? stream, IEnumerable<PackageKey>? packageKeys, PackageKeyList? packageKeyList, int runtimeApi, DateTimeOffset now)
        {
            Enums.PackageTrust packageTrust = Enums.PackageTrust.Undefined;
            if (packageKeys?.Any(x => x.IsSignatureValid(bytes, packageSignature)) == true)
            {
                packageTrust = Enums.PackageTrust.System;
            }
            else if (packageKeyList.IsValid(now) && packageKeyList?.ServerKeys?.Any(x => x.IsSignatureValid(bytes, packageSignature)) == true)
            {
                packageTrust = Enums.PackageTrust.User;
            }

            PackageManifest? packageManifest = null;
            string? message = packageTrust == Enums.PackageTrust.Undefined ? "The signature is not valid, or its key is not trusted" : null;

            if (message is null)
            {
                try
                {
                    packageManifest = Core.Convert.ToDiGi<PackageManifest>(Encoding.UTF8.GetString(bytes!))?.FirstOrDefault();
                }
                catch (Exception)
                {
                    // The reader throws a different type for each kind of damage, some wrapped by reflection. Whatever it is, the manifest cannot be read and is refused below.
                    packageManifest = null;
                }

                byte[]? bytes_Canonical = packageManifest.ToSystem_Bytes();
                if (bytes_Canonical is null || !bytes_Canonical.SequenceEqual(bytes!))
                {
                    message = "The manifest is not canonical, or has a field this version does not know";
                }
                else if (packageManifest!.Trust != packageTrust)
                {
                    message = "The key may not sign for the stated trust level";
                }
            }

            message ??= packageManifest.RejectionMessage();
            message ??= packageManifest.RejectionMessage(bytes, stream);

            if (message is null && (packageManifest!.RuntimeApi < 1 || packageManifest.RuntimeApi > runtimeApi))
            {
                message = "The runtime API version is not supported";
            }

            if (message is null && packageManifest!.Capabilities?.Any(x => !IsCapabilityAllowed(x, packageTrust)) == true)
            {
                message = "A capability is not allowed for the trust level";
            }

            return message is null
                ? new Classes.PackageVerificationResult(true, Enums.NodeJobReason.Undefined, null, packageManifest)
                : new Classes.PackageVerificationResult(false, Enums.NodeJobReason.PackageRejected, message, null);
        }
    }
}
