using DiGi.Node.WebAPI.Enums;

namespace DiGi.Node.WebAPI.Classes
{
    /// <summary>
    /// One value of a machine that the server's own solve does not confirm: the evidence of a dispute (07 §6).
    /// </summary>
    public class NodeSolarDifference
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeSolarDifference"/> class.
        /// </summary>
        /// <param name="countyId">The county part of the building.</param>
        /// <param name="reference">The reference of the building.</param>
        /// <param name="radius">The neighbour radius.</param>
        /// <param name="surfaceReference">The reference of the surface, or null for a value of the whole building.</param>
        /// <param name="nodeSolarQuantity">The quantity.</param>
        /// <param name="value_Node">The value of the machine.</param>
        /// <param name="value_Server">The value of the server.</param>
        /// <param name="limit">The limit that was passed.</param>
        public NodeSolarDifference(int countyId, string? reference, double radius, string? surfaceReference, NodeSolarQuantity nodeSolarQuantity, double? value_Node, double? value_Server, double limit)
        {
            CountyId = countyId;
            Reference = reference;
            Radius = radius;
            SurfaceReference = surfaceReference;
            Quantity = nodeSolarQuantity;
            Value_Node = value_Node;
            Value_Server = value_Server;
            Limit = limit;
        }

        /// <summary>
        /// Gets the county part of the building.
        /// </summary>
        public int CountyId { get; }

        /// <summary>
        /// Gets the limit that was passed.
        /// </summary>
        public double Limit { get; }

        /// <summary>
        /// Gets the quantity.
        /// </summary>
        public NodeSolarQuantity Quantity { get; }

        /// <summary>
        /// Gets the neighbour radius.
        /// </summary>
        public double Radius { get; }

        /// <summary>
        /// Gets the reference of the building.
        /// </summary>
        public string? Reference { get; }

        /// <summary>
        /// Gets the reference of the surface, or null for a value of the whole building.
        /// </summary>
        public string? SurfaceReference { get; }

        /// <summary>
        /// Gets the value of the machine.
        /// </summary>
        public double? Value_Node { get; }

        /// <summary>
        /// Gets the value of the server.
        /// </summary>
        public double? Value_Server { get; }
    }
}
