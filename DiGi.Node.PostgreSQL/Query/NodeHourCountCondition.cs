namespace DiGi.Node.PostgreSQL
{
    public static partial class Query
    {
        /// <summary>
        /// Gets the SQL that counts the jobs the account <c>@user_id</c> made in the last hour. A workflow counts as one, and the jobs it made do not (D87).
        /// </summary>
        /// <returns>The scalar query.</returns>
        public static string NodeHourCountCondition()
        {
            return $"(SELECT (SELECT count(*) FROM {Constants.TableName.Job} WHERE user_id = @user_id AND workflow_id IS NULL AND created_at > now() - interval '1 hour') + (SELECT count(*) FROM {Constants.TableName.Workflow} WHERE owner_user_id = @user_id AND created_at > now() - interval '1 hour'))";
        }
    }
}
