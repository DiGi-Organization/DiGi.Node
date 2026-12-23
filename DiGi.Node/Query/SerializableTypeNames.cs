using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the names that go into the type list of a manifest (18 §4.4): the public serializable types of the given assemblies and the simple types that may be arguments of a generic one.
        /// <para>For the packaging step and for the list of <c>server.upload</c>. The server itself never calls it, because it loads no package.</para>
        /// </summary>
        /// <param name="assemblies">The DiGi assemblies of the package.</param>
        /// <returns>The full names in ordinal order, each once; a generic type as its definition. Null without assemblies.</returns>
        public static List<string>? SerializableTypeNames(this IEnumerable<Assembly>? assemblies)
        {
            if (assemblies is null)
            {
                return null;
            }

            // The interface is compared by its name, so assemblies of another load context count as well.
            string typeName_Interface = typeof(Core.Interfaces.ISerializableObject).FullName!;

            SortedSet<string> result = new(StringComparer.Ordinal);
            foreach (Type type in assemblies.SelectMany(x => x.GetExportedTypes()))
            {
                if (type.FullName is string typeName && (string.Equals(typeName, typeName_Interface, StringComparison.Ordinal) || type.GetInterfaces().Any(x => string.Equals(x.FullName, typeName_Interface, StringComparison.Ordinal))))
                {
                    result.Add(typeName);
                }
            }

            foreach (Type type in new[] { typeof(bool), typeof(int), typeof(long), typeof(float), typeof(double), typeof(string), typeof(DateTime), typeof(Guid) })
            {
                result.Add(type.FullName!);
            }

            return [.. result];
        }
    }
}
