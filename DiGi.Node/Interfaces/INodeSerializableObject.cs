using DiGi.Core.Interfaces;

namespace DiGi.Node.Interfaces
{
    /// <summary>
    /// Defines the contract of a DiGi Node object that can be written to and read from JSON.
    /// </summary>
    public interface INodeSerializableObject : INodeObject, ISerializableObject
    {
    }
}
