using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using System;
using System.Linq;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Says whether a script may run on a machine for the account that holds this grant (07 §3, 15 §4): an owner may run anything; a member may not use the files of the person at the machine, needs the owner's consent for own scripts and its own consent for a writing script.
        /// </summary>
        /// <param name="nodeUserMachineResult">The machine with the account's grant.</param>
        /// <param name="packageManifest">The script.</param>
        /// <returns>True when the claim could give such a job to the machine as far as the grant is concerned.</returns>
        public static bool IsNodePackageAllowed(this NodeUserMachineResult? nodeUserMachineResult, PackageManifest? packageManifest)
        {
            if (nodeUserMachineResult is null || packageManifest is null)
            {
                return false;
            }

            if (nodeUserMachineResult.Role == NodeAccessRole.Owner)
            {
                return true;
            }

            bool requiresWrite = packageManifest.Capabilities?.Any(x => x.StartsWith("gis.write.", StringComparison.Ordinal)) ?? false;
            bool readsPickedFiles = packageManifest.Capabilities?.Contains(DiGi.Node.Constants.Capability.FilesReadUserPicked) ?? false;

            return !readsPickedFiles
                && (packageManifest.Trust == PackageTrust.System || nodeUserMachineResult.AllowUserPackages)
                && (!requiresWrite || nodeUserMachineResult.AllowWrite);
        }
    }
}
