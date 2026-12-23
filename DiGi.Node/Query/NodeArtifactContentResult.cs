using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Reads the whole uncompressed content of an artifact once and gets its id, its size and the types of its elements, or the first rule it breaks (18 §4.1, §4.4).
        /// <para>The names of the types are read as text. No type is looked up and no object is made, so checking a hostile upload runs none of its code. The content is not kept: only a token that is longer than the buffer makes the buffer grow, up to a fixed limit.</para>
        /// </summary>
        /// <param name="stream">The uncompressed content from its start, which is left open. A failure to read it is thrown, because it says nothing about the content.</param>
        /// <param name="nodeArtifactKind">What the artifact holds. It is a part of the id.</param>
        /// <param name="typeNames">The full names of the types an element may have. Null or empty allows none.</param>
        /// <param name="typeNames_Closure">The full names of the types that may stand inside an element besides those of the elements, or null for no others. A generic type is allowed when its definition and every argument are.</param>
        /// <param name="maxContentBytes">The most bytes that are read.</param>
        /// <param name="maxElementCount">The most elements an artifact of objects may have.</param>
        /// <param name="cancellationToken">The cancellation token, asked before each read.</param>
        /// <returns>What was found; its message is null only when the content keeps every rule.</returns>
        public static Classes.NodeArtifactContentResult NodeArtifactContentResult(Stream? stream, Enums.NodeArtifactKind nodeArtifactKind, IEnumerable<string>? typeNames, IEnumerable<string>? typeNames_Closure, long maxContentBytes = Constants.Limit.ArtifactContentBytes, int maxElementCount = Constants.Limit.ArtifactElements, CancellationToken cancellationToken = default)
        {
            if (stream is null || !stream.CanRead)
            {
                return new Classes.NodeArtifactContentResult("The content is missing", null, 0, null, null);
            }

            if (nodeArtifactKind is not (Enums.NodeArtifactKind.Object or Enums.NodeArtifactKind.File))
            {
                return new Classes.NodeArtifactContentResult("The kind is missing or unknown", null, 0, null, null);
            }

            bool isObject = nodeArtifactKind == Enums.NodeArtifactKind.Object;
            HashSet<string> typeNames_Element = new(typeNames ?? [], StringComparer.Ordinal);
            HashSet<string> typeNames_All = new(typeNames_Element.Concat(typeNames_Closure ?? []), StringComparer.Ordinal);
            SortedSet<string> typeNames_Found = new(StringComparer.Ordinal);

            using IncrementalHash incrementalHash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
            incrementalHash.AppendData(Encoding.ASCII.GetBytes(isObject ? "digi-object\n" : "digi-file\n"));

            byte[] buffer = new byte[64 * 1024];
            int length = 0;
            long contentBytes = 0;
            int elementCount = 0;

            JsonReaderState jsonReaderState = default;

            // One entry for each open array or object: whether it is an object, and whether it has had a member.
            Stack<(bool IsObject, bool HasMember)> stack = new();
            bool isTypeNext = false;
            bool isRoot = true;

            try
            {
                while (true)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    int read = stream.Read(buffer, length, buffer.Length - length);
                    contentBytes += read;
                    if (contentBytes > maxContentBytes)
                    {
                        return new Classes.NodeArtifactContentResult("The content is larger than allowed", null, contentBytes, null, null);
                    }

                    incrementalHash.AppendData(buffer, length, read);
                    if (!isObject)
                    {
                        if (read == 0)
                        {
                            break;
                        }

                        continue;
                    }

                    length += read;
                    Utf8JsonReader utf8JsonReader = new(new ReadOnlySpan<byte>(buffer, 0, length), read == 0, jsonReaderState);
                    while (utf8JsonReader.Read())
                    {
                        JsonTokenType jsonTokenType = utf8JsonReader.TokenType;
                        if (isRoot)
                        {
                            if (jsonTokenType != JsonTokenType.StartArray)
                            {
                                return new Classes.NodeArtifactContentResult("The content is not a JSON array", null, contentBytes, null, null);
                            }

                            isRoot = false;
                            stack.Push((false, false));
                            continue;
                        }

                        if (isTypeNext)
                        {
                            isTypeNext = false;
                            string? typeName = jsonTokenType == JsonTokenType.String ? utf8JsonReader.GetString() : null;

                            // The names of the assemblies are not compared: the reader looks a type up in the files of its own package only.
                            List<string>? typeNames_Parts = TypeNames(typeName);

                            // The array and the object itself are open, so two entries mean an element.
                            bool isElement = stack.Count == 2;
                            if (typeNames_Parts is null || !(isElement ? typeNames_Element : typeNames_All).Contains(typeNames_Parts[0]) || !typeNames_Parts.Skip(1).All(typeNames_All.Contains))
                            {
                                return new Classes.NodeArtifactContentResult(isElement ? "An element has a type that is not allowed" : "An object inside an element has a type that is not allowed", null, contentBytes, null, null);
                            }

                            if (isElement)
                            {
                                typeNames_Found.Add(typeNames_Parts[0]);
                            }

                            continue;
                        }

                        switch (jsonTokenType)
                        {
                            case JsonTokenType.PropertyName:
                                bool isFirst = !stack.Pop().HasMember;
                                stack.Push((true, true));
                                if (utf8JsonReader.ValueTextEquals(Core.Constants.Serialization.PropertyName.Type))
                                {
                                    // This refuses a second one too, which another reader could prefer to the first.
                                    if (!isFirst)
                                    {
                                        return new Classes.NodeArtifactContentResult("The type of an object is not its first member, or is given twice", null, contentBytes, null, null);
                                    }

                                    isTypeNext = true;
                                }
                                else if (isFirst && stack.Count == 2)
                                {
                                    return new Classes.NodeArtifactContentResult("An element does not start with its type", null, contentBytes, null, null);
                                }

                                break;

                            case JsonTokenType.EndArray:
                                stack.Pop();
                                break;

                            case JsonTokenType.EndObject:
                                if (!stack.Pop().HasMember && stack.Count == 1)
                                {
                                    return new Classes.NodeArtifactContentResult("An element does not start with its type", null, contentBytes, null, null);
                                }

                                break;

                            default:
                                if (stack.Count == 1)
                                {
                                    if (jsonTokenType != JsonTokenType.StartObject)
                                    {
                                        return new Classes.NodeArtifactContentResult("An element is not an object", null, contentBytes, null, null);
                                    }

                                    elementCount++;
                                    if (elementCount > maxElementCount)
                                    {
                                        return new Classes.NodeArtifactContentResult("The content has more elements than allowed", null, contentBytes, null, null);
                                    }
                                }

                                if (jsonTokenType is JsonTokenType.StartObject or JsonTokenType.StartArray)
                                {
                                    stack.Push((jsonTokenType == JsonTokenType.StartObject, false));
                                }

                                break;
                        }
                    }

                    if (read == 0)
                    {
                        break;
                    }

                    jsonReaderState = utf8JsonReader.CurrentState;
                    int consumed = (int)utf8JsonReader.BytesConsumed;
                    length -= consumed;
                    Buffer.BlockCopy(buffer, consumed, buffer, 0, length);

                    if (length == buffer.Length)
                    {
                        if (buffer.Length >= Constants.Limit.ArtifactTokenBytes)
                        {
                            return new Classes.NodeArtifactContentResult("A single value of the content is larger than allowed", null, contentBytes, null, null);
                        }

                        Array.Resize(ref buffer, buffer.Length * 2);
                    }
                }
            }
            catch (JsonException)
            {
                return new Classes.NodeArtifactContentResult("The content is not valid JSON", null, contentBytes, null, null);
            }
            catch (InvalidOperationException)
            {
                // A name or a type that is not valid UTF-8.
                return new Classes.NodeArtifactContentResult("The content is not valid JSON", null, contentBytes, null, null);
            }
            catch (InvalidDataException)
            {
                return new Classes.NodeArtifactContentResult("The content cannot be unpacked", null, contentBytes, null, null);
            }

            string sha256 = BitConverter.ToString(incrementalHash.GetHashAndReset()).Replace("-", string.Empty).ToLowerInvariant();
            return new Classes.NodeArtifactContentResult(null, sha256, contentBytes, isObject ? elementCount : null, isObject ? typeNames_Found : null);
        }
    }
}
