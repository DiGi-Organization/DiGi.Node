using DiGi.Node.Classes;
using System.Collections.Generic;

namespace DiGi.Node
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the table of the API routes each capability opens. It is compiled into the tray, so a new route needs a tray release.
        /// <para>The routes are exact, without wildcards, and each names its query parameters: the API ignores an unknown one silently. A capability that opens no route is not in the table. Every call returns a fresh list.</para>
        /// </summary>
        /// <returns>The routes.</returns>
        public static List<CapabilityRoute> CapabilityRoutes()
        {
            return
            [
                new CapabilityRoute(Constants.Capability.GisRead, "GET", "gis/buildingmodel/itemsbyreferences", ["references", "countyid", "limit"], false),
                new CapabilityRoute(Constants.Capability.GisRead, "GET", "gis/buildingmodel/itemsbycircle", ["x", "y", "radius", "diameter", "tolerance"], false),
                new CapabilityRoute(Constants.Capability.GisRead, "GET", "gis/building2d/centroidsbycountyid", ["countyid", "commandtimeout"], false),
                new CapabilityRoute(Constants.Capability.GisRead, "GET", "gis/administrativeareal2d/administrativeareal2dreferencesbyadministrativearealtype", ["administrativearealtype", "parentid", "uniquecode"], false),
                new CapabilityRoute(Constants.Capability.GisRead, "GET", "gis/epwfile/itembyid", ["id", "commandtimeout"], false),
                new CapabilityRoute(Constants.Capability.GisRead, "GET", "gis/epwfile/locations", ["commandtimeout"], false),
                new CapabilityRoute(Constants.Capability.GisRead, "GET", "gis/buildingsolarradiation/referencesbycountyid", ["countyid", "radius", "solverversion", "commandtimeout"], false),
            ];
        }
    }
}
