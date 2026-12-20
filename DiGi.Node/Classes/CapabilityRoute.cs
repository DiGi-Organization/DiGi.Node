using DiGi.Core.Classes;
using DiGi.Node.Interfaces;
using System.Collections.Generic;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;

namespace DiGi.Node.Classes
{
    /// <summary>
    /// One API route a capability opens for a job.
    /// </summary>
    public class CapabilityRoute : SerializableObject, INodeSerializableObject
    {
        [JsonInclude, JsonPropertyName(nameof(Capability))]
        private readonly string? capability;

        [JsonInclude, JsonPropertyName(nameof(HttpMethod))]
        private readonly string? httpMethod;

        [JsonInclude, JsonPropertyName(nameof(RouteTemplate))]
        private readonly string? routeTemplate;

        [JsonInclude, JsonPropertyName(nameof(QueryNames))]
        private readonly List<string>? queryNames;

        [JsonInclude, JsonPropertyName(nameof(IsIdempotentWrite))]
        private readonly bool isIdempotentWrite;

        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilityRoute"/> class.
        /// </summary>
        /// <param name="capability">The capability.</param>
        /// <param name="httpMethod">The HTTP method.</param>
        /// <param name="routeTemplate">The route template, relative and in lower case; routes are compared without regard to case.</param>
        /// <param name="queryNames">The names of the allowed query parameters.</param>
        /// <param name="isIdempotentWrite">The answer whether the route writes and a repeat is harmless; false for every reading route.</param>
        public CapabilityRoute(string? capability, string? httpMethod, string? routeTemplate, IEnumerable<string>? queryNames, bool isIdempotentWrite)
            : base()
        {
            this.capability = capability;
            this.httpMethod = httpMethod;
            this.routeTemplate = routeTemplate;
            this.queryNames = queryNames is null ? null : [.. queryNames];
            this.isIdempotentWrite = isIdempotentWrite;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilityRoute"/> class as a copy of another instance.
        /// </summary>
        /// <param name="capabilityRoute">The instance to copy, or null for an empty instance.</param>
        public CapabilityRoute(CapabilityRoute? capabilityRoute)
            : base(capabilityRoute)
        {
            if (capabilityRoute is not null)
            {
                capability = capabilityRoute.capability;
                httpMethod = capabilityRoute.httpMethod;
                routeTemplate = capabilityRoute.routeTemplate;
                queryNames = capabilityRoute.queryNames is null ? null : [.. capabilityRoute.queryNames];
                isIdempotentWrite = capabilityRoute.isIdempotentWrite;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CapabilityRoute"/> class from its JSON representation.
        /// </summary>
        /// <param name="jsonObject">The JSON object to read.</param>
        public CapabilityRoute(JsonObject? jsonObject)
            : base(jsonObject)
        {
        }

        /// <summary>
        /// Gets the capability.
        /// </summary>
        [JsonIgnore]
        public string? Capability => capability;

        /// <summary>
        /// Gets the HTTP method.
        /// </summary>
        [JsonIgnore]
        public string? HttpMethod => httpMethod;

        /// <summary>
        /// Gets the route template, relative and in lower case; routes are compared without regard to case.
        /// </summary>
        [JsonIgnore]
        public string? RouteTemplate => routeTemplate;

        /// <summary>
        /// Gets the names of the allowed query parameters.
        /// </summary>
        [JsonIgnore]
        public List<string>? QueryNames => queryNames is null ? null : [.. queryNames];

        /// <summary>
        /// Gets the answer whether the route writes and a repeat is harmless; false for every reading route.
        /// </summary>
        [JsonIgnore]
        public bool IsIdempotentWrite => isIdempotentWrite;
    }
}
