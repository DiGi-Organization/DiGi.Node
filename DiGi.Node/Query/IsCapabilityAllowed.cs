namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether a package of a trust level may have a capability. This is the ceiling compiled into the tray: a server can ask for less, never for more.
        /// <para>Everything not named here is refused, so an unknown name, every <c>gis.write.*</c> and <see cref="Constants.Capability.NetworkAny"/> are.</para>
        /// </summary>
        /// <param name="capability">The capability, compared exactly.</param>
        /// <param name="packageTrust">The trust level of the package.</param>
        /// <returns>True when the capability is allowed; otherwise, false.</returns>
        public static bool IsCapabilityAllowed(string? capability, Enums.PackageTrust packageTrust)
        {
            return capability switch
            {
                Constants.Capability.GisRead or Constants.Capability.FilesReadUserPicked => packageTrust is Enums.PackageTrust.System or Enums.PackageTrust.User,
                Constants.Capability.Gpu or Constants.Capability.ProcessSpawn => packageTrust == Enums.PackageTrust.System,
                _ => false,
            };
        }
    }
}
