using Microsoft.AspNetCore.Http;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// The country a request came from: the two-letter code Cloudflare attached at its edge (<see cref="DiGi.Node.Constants.HeaderName.IpCountry"/>). It is shown to the owner of an account at a pairing (04 §2.1 rule 2) and is information only, never a security control; anything but two letters is ignored.
        /// </summary>
        /// <param name="httpRequest">The request. This value can be null.</param>
        /// <returns>The country code, uppercase, or null when the request carries none.</returns>
        public static string? IpCountry(HttpRequest? httpRequest)
        {
            string? value = httpRequest?.Headers[DiGi.Node.Constants.HeaderName.IpCountry].ToString();
            if (string.IsNullOrWhiteSpace(value) || value.Length != 2 || !char.IsAsciiLetter(value[0]) || !char.IsAsciiLetter(value[1]))
            {
                return null;
            }

            return value.ToUpperInvariant();
        }
    }
}
