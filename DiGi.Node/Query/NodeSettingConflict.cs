using DiGi.Node.Classes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Finds the first pair of settings that depend on each other and is broken by the given values.
        /// <para>Two pairs depend on each other, each written as (lower key, upper key): the value of the lower key must not be above the value of the upper key. The pairs are ('retention.outputDays', 'retention.jobDays') and ('workflows.maxRunning', 'jobs.maxActive'), checked in that order. A key that <paramref name="values"/> does not hold takes the DefaultValue of its definition from <see cref="Create.NodeSettingDefinitions()"/>. Equal values are allowed.</para>
        /// </summary>
        /// <param name="values">The effective values, mapped by setting key; a key it does not hold takes the default of its definition.</param>
        /// <returns>The two keys of the first broken pair, the lower one first, or null when no pair is broken or <paramref name="values"/> is null.</returns>
        public static List<string>? NodeSettingConflict(IReadOnlyDictionary<string, long>? values)
        {
            if (values is null)
            {
                return null;
            }

            List<Classes.NodeSettingDefinition> nodeSettingDefinitions = Create.NodeSettingDefinitions();

            (string LowerKey, string UpperKey)[] nodeSettingPairs =
            [
                ("retention.outputDays", "retention.jobDays"),
                ("workflows.maxRunning", "jobs.maxActive")
            ];

            foreach ((string lowerKey, string upperKey) in nodeSettingPairs)
            {
                long lowerValue;
                if (values.TryGetValue(lowerKey, out long lowerValue_Temp))
                {
                    lowerValue = lowerValue_Temp;
                }
                else
                {
                    Classes.NodeSettingDefinition? lowerNodeSettingDefinition = nodeSettingDefinitions.FirstOrDefault(x => string.Equals(x.Key, lowerKey, StringComparison.Ordinal));
                    lowerValue = lowerNodeSettingDefinition?.DefaultValue ?? 0;
                }

                long upperValue;
                if (values.TryGetValue(upperKey, out long upperValue_Temp))
                {
                    upperValue = upperValue_Temp;
                }
                else
                {
                    Classes.NodeSettingDefinition? upperNodeSettingDefinition = nodeSettingDefinitions.FirstOrDefault(x => string.Equals(x.Key, upperKey, StringComparison.Ordinal));
                    upperValue = upperNodeSettingDefinition?.DefaultValue ?? 0;
                }

                if (lowerValue > upperValue)
                {
                    return [lowerKey, upperKey];
                }
            }

            return null;
        }
    }
}