using DiGi.Node.Interfaces;

namespace DiGi.Node.WebAPI.Interfaces
{
    /// <summary>
    /// Defines the contract of an object of the DiGi Node web API that can be written to and read from JSON.
    /// </summary>
    public interface INodeWebAPISerializableObject : INodeWebAPIObject, INodeSerializableObject
    {
    }
}
