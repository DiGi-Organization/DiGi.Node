using DiGi.Node.Classes;
using DiGi.Node.Enums;
using DiGi.Node.PostgreSQL.Classes;
using DiGi.Node.PostgreSQL.Enums;
using DiGi.Node.WebAPI.Classes;
using Microsoft.AspNetCore.Http;
using System.Globalization;

namespace DiGi.Node.WebAPI
{
    public static partial class Create
    {
        /// <summary>
        /// Creates the refusal for a change of a setting that was not stored, naming what is wrong: the range, the pair of settings that disagree, or the limit a user cannot loosen (24 §6, §7).
        /// </summary>
        /// <param name="nodeSettingDefinition">The setting that was changed.</param>
        /// <param name="nodeSettingSource">The level that was changed.</param>
        /// <param name="nodeSettingChangeResult">What became of the change.</param>
        /// <returns>The refusal, or null when the change was stored, alone or after the delay.</returns>
        public static NodeErrorContentResult? NodeSettingErrorContentResult(NodeSettingDefinition? nodeSettingDefinition, NodeSettingSource nodeSettingSource, NodeSettingChangeResult? nodeSettingChangeResult)
        {
            if (nodeSettingDefinition is null || nodeSettingChangeResult is null)
            {
                return NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }

            switch (nodeSettingChangeResult.Outcome)
            {
                case NodeSettingChangeOutcome.Stored:
                case NodeSettingChangeOutcome.Delayed:
                    return null;

                case NodeSettingChangeOutcome.OutOfRange:
                    long minimum = nodeSettingSource == NodeSettingSource.User ? nodeSettingDefinition.UserMinimum ?? nodeSettingDefinition.Minimum : nodeSettingDefinition.Minimum;
                    return NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, string.Create(CultureInfo.InvariantCulture, $"{nodeSettingDefinition.Key} must be between {minimum} and {nodeSettingDefinition.Maximum} {nodeSettingDefinition.Unit}."));

                case NodeSettingChangeOutcome.Conflict:
                    string key_1 = nodeSettingChangeResult.ConflictKeys?.Count > 0 ? nodeSettingChangeResult.ConflictKeys[0] : nodeSettingDefinition.Key!;
                    string key_2 = nodeSettingChangeResult.ConflictKeys?.Count > 1 ? nodeSettingChangeResult.ConflictKeys[1] : nodeSettingDefinition.Key!;
                    return NodeErrorContentResult(StatusCodes.Status409Conflict, DiGi.Node.Constants.NodeErrorCode.Conflict, $"{key_1} must not be above {key_2}. Both are checked together; change them in an order that keeps it so.");

                case NodeSettingChangeOutcome.NotAllowed:
                    return nodeSettingSource == NodeSettingSource.User
                        ? NodeErrorContentResult(StatusCodes.Status403Forbidden, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"{nodeSettingDefinition.Key} can only be made stricter than the limit that is allowed for the account.")
                        : NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, $"{nodeSettingDefinition.Key} cannot be set at this level.");

                case NodeSettingChangeOutcome.Invalid:
                    return NodeErrorContentResult(StatusCodes.Status400BadRequest, DiGi.Node.Constants.NodeErrorCode.InvalidRequest, "A reason is required for a change of the operator, and an account only for a value of one account.");

                default:
                    return NodeErrorContentResult(StatusCodes.Status503ServiceUnavailable, DiGi.Node.Constants.NodeErrorCode.DatabaseUnavailable, retryAfterSeconds: Constants.Default.RetryAfterSeconds);
            }
        }
    }
}
