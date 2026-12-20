using System;

namespace DiGi.Node
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the reservation of one job with the defaults filled in: one thread at least, as many as are free preferred, and one process.
        /// </summary>
        /// <param name="packageResources">The declared resources, or null when the package declares none.</param>
        /// <returns>The complete resources; no value is null.</returns>
        public static Classes.PackageResources PackageResources(Classes.PackageResources? packageResources)
        {
            return new Classes.PackageResources(Math.Max(1, packageResources?.MinThreads ?? 1), Math.Max(0, packageResources?.PreferredThreads ?? 0), Math.Max(1, packageResources?.Processes ?? 1));
        }
    }
}
