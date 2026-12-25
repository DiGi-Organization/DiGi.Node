using DiGi.Node.WebAPI.Classes;
using Microsoft.AspNetCore.Http;
using System;

namespace DiGi.Node.WebAPI
{
    public static partial class Query
    {
        /// <summary>
        /// Refuses a route that is closed to AI models when the request carries the subject header (19 §2): pairing, the machines,
        /// the settings, the permissions and the answers to requests.
        /// </summary>
        /// <param name="headerDictionary">The headers of the request.</param>
        /// <returns>403 <c>NotForModels</c> for the assistant, 400 for an unknown value, null without the header.</returns>
        public static NodeErrorContentResult? NodeModelRefusal(IHeaderDictionary headerDictionary)
        {
            string? subject = headerDictionary[DiGi.Node.Constants.HeaderName.Subject];
            if (string.IsNullOrEmpty(subject))
            {
                return null;
            }

            return string.Equals(subject, DiGi.Node.Constants.HeaderName.SubjectAssistant, StringComparison.Ordinal)
                ? Create.NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.NotForModels, "This is not open to an AI model.")
                : Create.NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"The header {DiGi.Node.Constants.HeaderName.Subject} holds an unknown value.");
        }
    }
}
