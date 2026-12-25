using DiGi.Node.Classes;
using DiGi.Node.Enums;
using System.Collections.Generic;
using System.Linq;

namespace DiGi.Node
{
    public static partial class Query
    {
        /// <summary>
        /// What differs between a saved setup and the last time it ran (the table of 25 §6). Any difference keeps the setup from starting at once.
        /// </summary>
        /// <param name="nodeRunSetup">The setup.</param>
        /// <param name="version_Newest">The newest enabled version of the script, or null when no version can run.</param>
        /// <param name="parametersSchemaJson">The parameter schema of that version.</param>
        /// <param name="machineMessage">Why the chosen machine cannot take the run, or null when it can or none is chosen.</param>
        /// <param name="artifactIds_Missing">The input files of the parameters that are no longer stored.</param>
        /// <param name="isSharedDataWriter">Whether the account may write shared data now; null for a script that writes none.</param>
        /// <returns>The differences in the order of the table; empty when the setup may start at once; null without a setup.</returns>
        public static List<NodeRunSetupDifference>? NodeRunSetupDifferences(this NodeRunSetup? nodeRunSetup, string? version_Newest, string? parametersSchemaJson, string? machineMessage, IEnumerable<string>? artifactIds_Missing, bool? isSharedDataWriter)
        {
            if (nodeRunSetup is null)
            {
                return null;
            }

            List<NodeRunSetupDifference> result = [];
            if (version_Newest is null)
            {
                result.Add(new NodeRunSetupDifference(NodeRunSetupChange.Unavailable, "No version of this script can be run now."));
                return result;
            }

            if (version_Newest != nodeRunSetup.Version)
            {
                result.Add(new NodeRunSetupDifference(NodeRunSetupChange.NewVersion, $"New version {version_Newest}, please check."));
            }

            List<string> errors = ParameterErrors(nodeRunSetup.ParametersJson, parametersSchemaJson);
            if (errors.Count != 0)
            {
                result.Add(new NodeRunSetupDifference(NodeRunSetupChange.Parameters, string.Join(" ", errors)));
            }

            if (machineMessage is not null)
            {
                result.Add(new NodeRunSetupDifference(NodeRunSetupChange.Machine, machineMessage));
            }

            List<string> artifactIds = artifactIds_Missing?.ToList() ?? [];
            if (artifactIds.Count != 0)
            {
                result.Add(new NodeRunSetupDifference(NodeRunSetupChange.InputFile, $"An input file is no longer stored: {string.Join(", ", artifactIds)}."));
            }

            if (isSharedDataWriter is bool isSharedDataWriter_Now && isSharedDataWriter_Now != nodeRunSetup.SharedDataWriter)
            {
                result.Add(new NodeRunSetupDifference(NodeRunSetupChange.SharedData, isSharedDataWriter_Now
                    ? "Your results can now be stored as shared data."
                    : "Your results can no longer be stored as shared data; they stay private."));
            }

            return result;
        }
    }
}
