using System;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Says whether the key of a machine is old enough that its sessions may open only the rotation routes: older than <see cref="DiGi.Node.Constants.Duration.KeyRotation"/> (04 §2.1 rule 6, enforced by the server, D37).
        /// </summary>
        /// <param name="node">The machine, or null.</param>
        /// <param name="dateTimeOffset">The present time; null reads the clock.</param>
        /// <returns>True when the key must be rotated first.</returns>
        public static bool IsNodeKeyRotationDue(DiGi.Node.Classes.Node? node, DateTimeOffset? dateTimeOffset = null)
        {
            if (node?.KeyCreatedAt is not DateTimeOffset keyCreatedAt)
            {
                return false;
            }

            return (dateTimeOffset ?? DateTimeOffset.UtcNow) - keyCreatedAt > DiGi.Node.Constants.Duration.KeyRotation;
        }
    }
}
