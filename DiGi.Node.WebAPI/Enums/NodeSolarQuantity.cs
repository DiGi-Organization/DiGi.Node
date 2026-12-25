using System.ComponentModel;

namespace DiGi.Node.WebAPI.Enums
{
    /// <summary>
    /// The quantities of a solar result that have their own limits in the server's check (07 §6.2, D100).
    /// </summary>
    [Description("Node Solar Quantity")]
    public enum NodeSolarQuantity
    {
        /// <summary>
        /// No quantity.
        /// </summary>
        [Description("Undefined")] Undefined = 0,

        /// <summary>
        /// The hourly shading factors of a surface, compared as they are stored: in steps of 1/255.
        /// </summary>
        [Description("Shading factor")] ShadingFactor = 1,

        /// <summary>
        /// The sky and ground visibility of a surface, 0 to 1.
        /// </summary>
        [Description("Visibility")] Visibility = 2,

        /// <summary>
        /// The irradiation, energy and area of a surface.
        /// </summary>
        [Description("Surface value")] SurfaceValue = 3,

        /// <summary>
        /// The energy of a building: the sum over its surfaces.
        /// </summary>
        [Description("Building energy")] BuildingEnergy = 4,

        /// <summary>
        /// Which surfaces there are and how many hours each has; they have to be exactly equal.
        /// </summary>
        [Description("Surface set")] SurfaceSet = 5,
    }
}
