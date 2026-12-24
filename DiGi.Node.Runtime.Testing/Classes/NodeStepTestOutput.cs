using DiGi.Core.Interfaces;

namespace DiGi.Node.Runtime.Testing.Classes
{
    /// <summary>
    /// One object or file a step added to an output, as it was at that moment.
    /// </summary>
    public class NodeStepTestOutput
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="NodeStepTestOutput"/> class.
        /// </summary>
        /// <param name="name">The name of the output.</param>
        /// <param name="serializableObject">The object read back from its JSON text, or null for a file.</param>
        /// <param name="fileName">The label of the file, or null for an object.</param>
        /// <param name="path">The copy of the file, or null for an object.</param>
        public NodeStepTestOutput(string name, ISerializableObject? serializableObject, string? fileName, string? path)
        {
            Name = name;
            SerializableObject = serializableObject;
            FileName = fileName;
            Path = path;
        }

        /// <summary>
        /// Gets the label of the file, or null for an object.
        /// </summary>
        public string? FileName { get; }

        /// <summary>
        /// Gets the name of the output.
        /// </summary>
        public string Name { get; }

        /// <summary>
        /// Gets the copy of the file, or null for an object. It is removed with the context.
        /// </summary>
        public string? Path { get; }

        /// <summary>
        /// Gets the object, or null for a file. It is read back from its JSON text, so what the text does not hold is missing here, as it is for the next step.
        /// </summary>
        public ISerializableObject? SerializableObject { get; }
    }
}
