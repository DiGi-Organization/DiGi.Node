using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Determines whether a text may name an input or output of a step, a step or a parameter of a workflow: a small letter, then letters and digits of ASCII. A name is a folder on the machine and a part of a binding, so nothing else is allowed.
        /// </summary>
        /// <param name="name">The name.</param>
        /// <returns>True when the name is allowed; otherwise, false.</returns>
        public static bool IsPortName(string? name)
        {
            return name is { Length: > 0 } && name[0] is >= 'a' and <= 'z' && name.All(x => x is (>= 'a' and <= 'z') or (>= 'A' and <= 'Z') or (>= '0' and <= '9'));
        }
    }
}
