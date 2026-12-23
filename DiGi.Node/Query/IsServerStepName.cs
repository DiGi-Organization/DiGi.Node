using System;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Tells whether a name belongs to a step that the server itself runs (18 §7).
        /// </summary>
        /// <param name="name">The name of a package or step.</param>
        /// <returns>True for the name of a server step, whether or not this release has it.</returns>
        public static bool IsServerStepName(string? name)
        {
            return name?.StartsWith(Constants.ServerStep.Prefix, StringComparison.OrdinalIgnoreCase) == true;
        }
    }
}
