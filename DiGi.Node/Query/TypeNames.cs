using System;
using System.Collections.Generic;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Splits a type name as DiGi.Core writes it into the full names it consists of: the type itself, which is the definition for a generic type, and then every argument, also those of an argument.
        /// <para>The names of the assemblies are left out. The text is only read; no type is looked up. It is read without recursion, so a hostile name cannot exhaust the stack.</para>
        /// </summary>
        /// <param name="typeName">The type name, for example <c>A.B`1[[A.C,Assembly]],Assembly</c>.</param>
        /// <returns>The names, the type itself first, or null when the text is not such a name.</returns>
        public static List<string>? TypeNames(string? typeName)
        {
            if (string.IsNullOrWhiteSpace(typeName))
            {
                return null;
            }

            char[] separators = ['[', ']', ','];
            List<string> result = [];
            int depth = 0;
            int index = 0;
            while (true)
            {
                int end = typeName!.IndexOfAny(separators, index);
                end = end < 0 ? typeName.Length : end;
                string name = typeName.Substring(index, end - index);
                if (string.IsNullOrWhiteSpace(name) || char.IsWhiteSpace(name[0]) || char.IsWhiteSpace(name[name.Length - 1]))
                {
                    return null;
                }

                result.Add(name);
                index = end;

                if (index < typeName.Length && typeName[index] == '[')
                {
                    if (index + 1 >= typeName.Length || typeName[index + 1] != '[')
                    {
                        return null;
                    }

                    depth++;
                    index += 2;
                    continue;
                }

                // The end of a type: the name of its assembly, and then the end of every argument list that ends with it.
                while (true)
                {
                    if (index < typeName.Length && typeName[index] == ',')
                    {
                        end = typeName.IndexOfAny(['[', ']'], index);
                        index = end < 0 ? typeName.Length : end;
                    }

                    if (index == typeName.Length)
                    {
                        return depth == 0 ? result : null;
                    }

                    if (typeName[index] != ']' || depth == 0 || index + 1 >= typeName.Length)
                    {
                        return null;
                    }

                    if (typeName[index + 1] == ',')
                    {
                        if (index + 2 >= typeName.Length || typeName[index + 2] != '[')
                        {
                            return null;
                        }

                        index += 3;
                        break;
                    }

                    if (typeName[index + 1] != ']')
                    {
                        return null;
                    }

                    depth--;
                    index += 2;
                }
            }
        }
    }
}
