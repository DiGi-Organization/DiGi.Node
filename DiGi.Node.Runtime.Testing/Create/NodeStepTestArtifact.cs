using DiGi.Core.Interfaces;
using DiGi.Node.Runtime.Testing.Classes;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace DiGi.Node.Runtime.Testing
{
    public static partial class Create
    {
        /// <summary>
        /// Makes an artifact of DiGi objects.
        /// </summary>
        /// <param name="serializableObjects">The objects. They are written as JSON now, so a later change of them does not reach the step.</param>
        /// <returns>The artifact, or null when there are none or one cannot be written.</returns>
        public static NodeStepTestArtifact? NodeStepTestArtifact(IEnumerable<ISerializableObject>? serializableObjects)
        {
            if (serializableObjects is null)
            {
                return null;
            }

            List<string> jsons = [];
            foreach (ISerializableObject serializableObject in serializableObjects)
            {
                if (Core.Convert.ToSystem_String(serializableObject) is not string json)
                {
                    return null;
                }

                jsons.Add(json);
            }

            return jsons.Count == 0 ? null : new NodeStepTestArtifact(System.Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(string.Concat("[", string.Join(',', jsons), "]")))), jsons);
        }

        /// <summary>
        /// Makes an artifact of a file, for example one of the folder <c>files</c> of the test repository. The step gets the file itself, so it must not write to it.
        /// </summary>
        /// <param name="path">The file.</param>
        /// <param name="mediaType">The media type the manifest declares.</param>
        /// <returns>The artifact, or null when there is no such file.</returns>
        public static NodeStepTestArtifact? NodeStepTestArtifact(string? path, string? mediaType)
        {
            if (!File.Exists(path))
            {
                return null;
            }

            using FileStream fileStream = new(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            return new NodeStepTestArtifact(System.Convert.ToHexStringLower(SHA256.HashData(fileStream)), Path.GetFullPath(path), Path.GetFileName(path), mediaType);
        }
    }
}
