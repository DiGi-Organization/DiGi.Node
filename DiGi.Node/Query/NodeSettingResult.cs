using DiGi.Node.Classes;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the value of a setting that counts for an account, and the level it comes from.
        /// <para>The allowed value is the one of the operator for the account, else the one for everybody, else the default. The own value of the user can only tighten it, so the smaller one counts; a free choice replaces it. A value at a level the setting does not have is ignored, and one outside its range counts as the nearest end.</para>
        /// </summary>
        /// <param name="nodeSettingDefinition">The setting.</param>
        /// <param name="platformValue">The stored value for everybody, or null when there is none.</param>
        /// <param name="accountValue">The stored value of the operator for the account, or null when there is none.</param>
        /// <param name="userValue">The stored own value of the account, or null when there is none.</param>
        /// <returns>The result, or null when there is no setting.</returns>
        public static Classes.NodeSettingResult? NodeSettingResult(this NodeSettingDefinition? nodeSettingDefinition, long? platformValue, long? accountValue, long? userValue)
        {
            if (nodeSettingDefinition is null)
            {
                return null;
            }

            List<Enums.NodeSettingSource> nodeSettingSources = nodeSettingDefinition.NodeSettingSources ?? [];
            long minimum = nodeSettingDefinition.Minimum;
            long maximum = nodeSettingDefinition.Maximum;

            long value = nodeSettingDefinition.DefaultValue;
            Enums.NodeSettingSource nodeSettingSource = Enums.NodeSettingSource.Undefined;
            bool isOutOfRange = false;

            if (platformValue is long platformValue_Temp && nodeSettingSources.Contains(Enums.NodeSettingSource.Platform))
            {
                value = Math.Min(maximum, Math.Max(minimum, platformValue_Temp));
                nodeSettingSource = Enums.NodeSettingSource.Platform;
                isOutOfRange |= value != platformValue_Temp;
            }

            if (accountValue is long accountValue_Temp && nodeSettingSources.Contains(Enums.NodeSettingSource.Account))
            {
                value = Math.Min(maximum, Math.Max(minimum, accountValue_Temp));
                nodeSettingSource = Enums.NodeSettingSource.Account;
                isOutOfRange |= value != accountValue_Temp;
            }

            long allowed = value;

            if (userValue is long userValue_Temp && nodeSettingSources.Contains(Enums.NodeSettingSource.User))
            {
                long userValue_Clamped = Math.Min(maximum, Math.Max(nodeSettingDefinition.UserMinimum ?? minimum, userValue_Temp));
                isOutOfRange |= userValue_Clamped != userValue_Temp;

                if (nodeSettingDefinition.IsFreeChoice || userValue_Clamped < allowed)
                {
                    value = userValue_Clamped;
                    nodeSettingSource = Enums.NodeSettingSource.User;
                }
            }

            return new Classes.NodeSettingResult(
                nodeSettingDefinition.Key,
                value,
                nodeSettingSource,
                allowed,
                platformValue,
                accountValue,
                userValue,
                nodeSettingDefinition.DefaultValue,
                minimum,
                maximum,
                nodeSettingDefinition.UserMinimum,
                isOutOfRange,
                NodeSettingDescription(nodeSettingDefinition.Key),
                nodeSettingDefinition.Unit,
                nodeSettingSources);
        }

        /// <summary>
        /// Gets the value of a setting that counts for an account, and the level it comes from.
        /// </summary>
        /// <param name="key">The key of the setting.</param>
        /// <param name="platformValue">The stored value for everybody, or null when there is none.</param>
        /// <param name="accountValue">The stored value of the operator for the account, or null when there is none.</param>
        /// <param name="userValue">The stored own value of the account, or null when there is none.</param>
        /// <returns>The result, or null when no setting has the key.</returns>
        public static Classes.NodeSettingResult? NodeSettingResult(string? key, long? platformValue, long? accountValue, long? userValue)
        {
            return Create.NodeSettingDefinitions().FirstOrDefault(x => string.Equals(x.Key, key, StringComparison.Ordinal)).NodeSettingResult(platformValue, accountValue, userValue);
        }
    }
}
