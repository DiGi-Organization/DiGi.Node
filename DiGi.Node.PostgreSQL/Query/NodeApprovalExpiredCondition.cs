

namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// The condition that a waiting request of an AI model is older than the time its user gives an answer (24 §3): 24 hours,
        /// or the user's own choice from 1 to 72.
        /// </summary>
        /// <param name="userColumn">The column of the row that holds the account.</param>
        /// <param name="createdColumn">The column of the row that holds the moment it was made.</param>
        /// <returns>The condition.</returns>
        public static string NodeApprovalExpiredCondition(string userColumn, string createdColumn)
        {
            return $@"{createdColumn} < now() - make_interval(hours => LEAST(72, GREATEST(1, COALESCE((
                SELECT CASE WHEN s.effective_at <= now() THEN s.value ELSE s.previous_value END FROM {Constants.TableName.Setting} s
                WHERE s.key = 'ai.approvalHours' AND s.source = 3 AND s.user_id = {userColumn}), 24)))::integer)";
        }
    }
}
