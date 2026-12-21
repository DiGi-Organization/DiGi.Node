using DiGi.Node.WebAPI.Classes;
using System.Security.Cryptography;
using System.Text;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Checks the <c>key</c> header of an operator route against the key of <c>NodeAdmin.json</c> (<c>Coding - WebAPI Simple Authorization.md</c>).
        /// <para>Fails closed: a missing configuration, <see cref="NodeAdminConfiguration.Enabled"/> off, a blank configured key and a blank or different supplied key all deny. <c>Enabled</c> off means "no key check configured", never "let everybody in". The comparison takes the same time whatever part of the key matches, and neither key is logged.</para>
        /// </summary>
        /// <param name="nodeAdminConfiguration">The configuration of the operator routes.</param>
        /// <param name="key">The value of the <c>key</c> header, or null when the request has none.</param>
        /// <returns>True only for an enabled configuration and an exact match of the key.</returns>
        public static bool IsAuthorized(this NodeAdminConfiguration? nodeAdminConfiguration, string? key)
        {
            if (nodeAdminConfiguration is null || !nodeAdminConfiguration.Enabled)
            {
                return false;
            }

            string? key_Configured = nodeAdminConfiguration.Key;
            if (string.IsNullOrWhiteSpace(key_Configured) || string.IsNullOrWhiteSpace(key))
            {
                return false;
            }

            return CryptographicOperations.FixedTimeEquals(Encoding.UTF8.GetBytes(key_Configured), Encoding.UTF8.GetBytes(key));
        }
    }
}
