using DiGi.Node.Classes;
using System;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the number of claims a job may take, after the cap of the trust level: 1 when the package is not idempotent, at most 5 for a system package and 3 for a user package.
        /// <para>The server sets <see cref="PackageExecution.Idempotent"/> for every step before it calls this, because a step is idempotent by construction.</para>
        /// </summary>
        /// <param name="packageExecution">The execution rules of the package, or null for a package that is not idempotent.</param>
        /// <param name="packageTrust">The trust level of the package.</param>
        /// <returns>The number of claims; 0 for an unknown trust level.</returns>
        public static int MaxAttempts(this PackageExecution? packageExecution, Enums.PackageTrust packageTrust)
        {
            int maximum = packageTrust switch
            {
                Enums.PackageTrust.System => 5,
                Enums.PackageTrust.User => 3,
                _ => 0,
            };

            if (maximum == 0)
            {
                return 0;
            }

            return packageExecution is null || !packageExecution.Idempotent ? 1 : Math.Min(maximum, Math.Max(1, packageExecution.MaxAttempts));
        }
    }
}
