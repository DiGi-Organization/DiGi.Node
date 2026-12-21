using DiGi.Node.Classes;
using System;
using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the definition of a setting by its key.
        /// <para>The key is compared as it is written: keys are added, never renamed, and a different case is another key.</para>
        /// </summary>
        /// <param name="key">The key of the setting.</param>
        /// <returns>The definition, or null for an unknown key.</returns>
        public static Classes.NodeSettingDefinition? NodeSettingDefinition(string? key)
        {
            if (string.IsNullOrEmpty(key))
            {
                return null;
            }

            return Create.NodeSettingDefinitions().FirstOrDefault(x => string.Equals(x.Key, key, StringComparison.Ordinal));
        }
    }
}
